using Djohnnie.SolarEdge.ModBus.TCP;
using Djohnnie.SolarEdge.ModBus.TCP.Constants;
using Djohnnie.SolarEdge.ModBus.TCP.Model;
using Djohnnie.SolarEdge.ModBus.TCP.TestConsole.Registry;
using Djohnnie.SolarEdge.ModBus.TCP.Types;
using Spectre.Console;
using System.Reflection;

namespace Djohnnie.SolarEdge.ModBus.TCP.TestConsole;

/// <summary>
/// Spectre.Console interactive shell for the SolarEdge MODBUS TCP library.
/// Navigates register groups via nested selection menus and supports both
/// reading (single or all) and writing (with enum or numeric prompts).
/// </summary>
public sealed class AppShell
{
    private static readonly MethodInfo _readMethod =
        typeof(IModbusClient).GetMethod(nameof(IModbusClient.ReadHoldingRegistersAsync))!;

    private readonly string _ip;
    private readonly int _port;
    private ModbusClient? _client;
    private SolarEdgeClient? _sdkClient;

    public AppShell(string ip, int port)
    {
        _ip = ip;
        _port = port;
    }

    // =========================================================================
    // Entry point
    // =========================================================================

    public async Task RunAsync()
    {
        ShowBanner();

        if (!await ConnectAsync())
        {
            AnsiConsole.MarkupLine("[red]Could not connect. Exiting.[/]");
            return;
        }

        await MainMenuLoopAsync();

        _client?.Disconnect();
        _client?.Dispose();
        _sdkClient = null;
        AnsiConsole.MarkupLine("\n[dim]Disconnected. Goodbye![/]");
    }

    // =========================================================================
    // Connection
    // =========================================================================

    private async Task<bool> ConnectAsync()
    {
        _client = new ModbusClient(_ip, _port);

        bool success = false;

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync($"Connecting to [yellow]{_ip}:{_port}[/]…", async ctx =>
            {
                try
                {
                    await _client.ConnectAsync();
                    ctx.Status("[green]Connected![/]");
                    _sdkClient = new SolarEdgeClient(_client!, new BatchReader(_client!));
                    success = true;
                }
                catch (Exception ex)
                {
                    ctx.Status($"[red]Failed: {ex.Message}[/]");
                }
            });

        if (success)
            AnsiConsole.MarkupLine($"[green]✓[/] Connected to [yellow]{_ip}:{_port}[/]\n");
        else
            AnsiConsole.MarkupLine($"[red]✗[/] Could not reach [yellow]{_ip}:{_port}[/]\n");

        return success;
    }

    // =========================================================================
    // Main menu
    // =========================================================================

    private async Task MainMenuLoopAsync()
    {
        while (true)
        {
            AnsiConsole.Write(new Rule("[bold]Main Menu[/]").RuleStyle("grey").LeftJustified());

            const string sdkEntry = "SDK Data Models  [dim]⚡[/]";

            var choices = RegisterRegistry.Groups
                .Select(g => $"{g.Name}  [dim]{(g.HasWritable ? "R/W" : "R")}[/]")
                .Prepend(sdkEntry)
                .Append("[dim]Exit[/]")
                .ToList();

            var selection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select a [green]menu[/] to explore:")
                    .PageSize(14)
                    .HighlightStyle(Style.Parse("green bold"))
                    .AddChoices(choices));

            if (selection.StartsWith("[dim]Exit[/]"))
                break;

            if (selection == sdkEntry)
            {
                await SdkMenuLoopAsync();
                continue;
            }

            // Offset by 1 because we prepended the SDK entry.
            var index = choices.IndexOf(selection) - 1;
            var group = RegisterRegistry.Groups[index];
            await GroupMenuLoopAsync(group);
        }
    }

    // =========================================================================
    // Group submenu
    // =========================================================================

    private async Task GroupMenuLoopAsync(RegisterGroup group)
    {
        while (true)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule($"[bold]{Markup.Escape(group.Name)}[/]").RuleStyle("blue").LeftJustified());
            AnsiConsole.MarkupLine($"[dim]{Markup.Escape(group.Description)}[/]\n");

            var options = new List<string> { "Read all registers", "Read a specific register" };
            if (group.HasWritable)
                options.Add("Write a register");
            options.Add("< Back");

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("What would you like to do?")
                    .HighlightStyle(Style.Parse("blue bold"))
                    .AddChoices(options));

            switch (choice)
            {
                case "Read all registers":
                    await ReadAllRegistersAsync(group);
                    break;
                case "Read a specific register":
                    await ReadSingleRegisterAsync(group);
                    break;
                case "Write a register":
                    await WriteRegisterAsync(group);
                    break;
                default:
                    return;
            }
        }
    }

    // =========================================================================
    // Read – all registers in the group
    // =========================================================================

    private async Task ReadAllRegistersAsync(RegisterGroup group)
    {
        AnsiConsole.WriteLine();
        var results = new List<(RegisterEntry Entry, ModbusType? Value, string? Error)>();

        // Collect definitions for this group, then read in optimised batches.
        var definitions = group.Entries
            .Select(e => GetDefinition(e))
            .Where(d => d is not null)
            .Select(d => d!)
            .ToList();

        BatchResult? batchResult = null;

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("blue"))
            .StartAsync($"Reading {group.Entries.Count} register(s) in batches…", async ctx =>
            {
                var reader = new BatchReader(_client!);
                batchResult = await reader.ReadBatchAsync(definitions);
            });

        foreach (var entry in group.Entries)
        {
            var def = GetDefinition(entry);
            if (def is null)
            {
                results.Add((entry, null, "No definition found"));
                continue;
            }

            if (batchResult!.TryGet<ModbusType>(def.Address, out var value))
                results.Add((entry, value, null));
            else
                results.Add((entry, null, batchResult.GetError(def.Address)?.Message ?? "Not returned"));
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderStyle(Style.Parse("grey"))
            .AddColumn(new TableColumn("[bold]Address[/]").Centered())
            .AddColumn(new TableColumn("[bold]Name[/]"))
            .AddColumn(new TableColumn("[bold]Value[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Units[/]").Centered())
            .AddColumn(new TableColumn("[bold]Description[/]"));

        foreach (var (entry, value, error) in results)
        {
            var def = GetDefinition(entry);
            var addrHex = $"0x{entry.Address:X4}";
            var name = def?.Name ?? "?";
            var units = def?.Units ?? "";
            var desc = TruncateDescription(def?.Description ?? "");

            if (error is not null)
            {
                table.AddRow(
                    $"[grey]{addrHex}[/]",
                    $"[grey]{Markup.Escape(name)}[/]",
                    $"[red]{Markup.Escape(error)}[/]",
                    "",
                    "");
            }
            else
            {
                var displayValue = FormatValue(value, entry);
                var isNa = displayValue == "(N/A)";
                table.AddRow(
                    $"[grey]{addrHex}[/]",
                    Markup.Escape(name),
                    isNa ? $"[dim]{Markup.Escape(displayValue)}[/]" : $"[yellow]{Markup.Escape(displayValue)}[/]",
                    $"[dim]{Markup.Escape(units)}[/]",
                    $"[dim]{Markup.Escape(desc)}[/]");

                if (!isNa &&
                    def?.ScaleFactorAddress is ushort sfAddr &&
                    batchResult!.TryGet<ModbusType>(sfAddr, out var sfVal) &&
                    ComputeScaledValue(value, sfVal) is double scaled)
                {
                    table.AddRow(
                        "",
                        $"[dim]  └ Scaled[/]",
                        $"[cyan]{Markup.Escape(scaled.ToString("G6"))}[/]",
                        $"[dim]{Markup.Escape(units)}[/]",
                        "");
                }
            }
        }

        AnsiConsole.Write(table);
        PressAnyKey();
    }

    // =========================================================================
    // Read – single register
    // =========================================================================

    private async Task ReadSingleRegisterAsync(RegisterGroup group)
    {
        AnsiConsole.WriteLine();
        var entry = PromptSelectRegister("Select the register to [green]read[/]:", group, writableOnly: false);
        if (entry is null) return;

        ModbusType? result = null;
        string? error = null;

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync("Reading…", async _ =>
            {
                try { result = await ExecuteReadAsync(entry); }
                catch (Exception ex) { error = ex.Message; }
            });

        var def = GetDefinition(entry);

        AnsiConsole.WriteLine();
        if (error is not null)
        {
            AnsiConsole.Write(new Panel($"[red]{Markup.Escape(error)}[/]")
                .Header($"[red]Error – {Markup.Escape(def?.Name ?? "?")}[/]")
                .BorderStyle(Style.Parse("red")));
        }
        else
        {
            var lines = new List<string>
            {
                $"[bold]Address:[/] [yellow]0x{entry.Address:X4}[/]  ([dim]{entry.Address}[/])",
                $"[bold]Value:[/]   [green]{Markup.Escape(FormatValue(result, entry))}[/]" +
                    (string.IsNullOrEmpty(def?.Units) ? "" : $"  [dim]{Markup.Escape(def.Units)}[/]"),
            };
            if (!string.IsNullOrEmpty(def?.Description))
                lines.Add($"\n[dim]{Markup.Escape(def.Description)}[/]");

            AnsiConsole.Write(new Panel(string.Join("\n", lines))
                .Header($"[bold]{Markup.Escape(def?.Name ?? "?")}[/]")
                .BorderStyle(Style.Parse("green")));
        }

        PressAnyKey();
    }

    // =========================================================================
    // Write – single register
    // =========================================================================

    private async Task WriteRegisterAsync(RegisterGroup group)
    {
        AnsiConsole.WriteLine();
        var entry = PromptSelectRegister("Select the register to [yellow]write[/]:", group, writableOnly: true);
        if (entry is null) return;

        var def = GetDefinition(entry);
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"Writing [bold]{Markup.Escape(def?.Name ?? "?")}[/]  " +
            $"[grey](0x{entry.Address:X4}  {(string.IsNullOrEmpty(def?.Units) ? "" : Markup.Escape(def.Units))})[/]");

        if (!string.IsNullOrEmpty(def?.Description))
            AnsiConsole.MarkupLine($"[dim]{Markup.Escape(def.Description)}[/]");
        AnsiConsole.WriteLine();

        object? writeValue = null;

        if (entry.EnumType is not null)
        {
            // Show selectable enum choices
            var enumValues = Enum.GetValues(entry.EnumType).Cast<object>().ToList();
            var labels = enumValues.Select(v => $"{(int)v}  {v}").ToList();

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select a [yellow]value[/]:")
                    .HighlightStyle(Style.Parse("yellow bold"))
                    .AddChoices(labels));

            var rawInt = int.Parse(selected.Split(' ')[0].Trim());
            writeValue = entry.WriteAs switch
            {
                WriteType.UShort => (object)(ushort)rawInt,
                WriteType.Short  => (object)(short)rawInt,
                WriteType.UInt => (object)(uint)rawInt,
                WriteType.Float => (object)(float)rawInt,
                _ => (object)(ushort)rawInt
            };
        }
        else
        {
            var prompt = entry.WriteAs switch
            {
                WriteType.UShort => new TextPrompt<string>("Enter [yellow]UInt16[/] value (0–65535):")
                    .Validate(s => ushort.TryParse(s, out _)
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Please enter a whole number between 0 and 65535.[/]")),
                WriteType.Short => new TextPrompt<string>("Enter [yellow]Int16[/] value (-32768–32767):")
                    .Validate(s => short.TryParse(s, out _)
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Please enter a signed whole number between -32768 and 32767.[/]")),
                WriteType.UInt => new TextPrompt<string>("Enter [yellow]UInt32[/] value:")
                    .Validate(s => uint.TryParse(s, out _)
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Please enter a non-negative whole number.[/]")),
                _ => new TextPrompt<string>("Enter [yellow]Float32[/] value:")
                    .Validate(s => float.TryParse(s, System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out _)
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Please enter a valid decimal number (e.g. 1500 or 0.5).[/]")),
            };

            var raw = AnsiConsole.Prompt(prompt);
            writeValue = entry.WriteAs switch
            {
                WriteType.UShort => (object)ushort.Parse(raw),
                WriteType.Short  => (object)short.Parse(raw),
                WriteType.UInt => (object)uint.Parse(raw),
                _ => (object)float.Parse(raw, System.Globalization.CultureInfo.InvariantCulture),
            };
        }

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"About to write [yellow]{Markup.Escape(writeValue!.ToString()!)}[/] " +
            $"to [bold]{Markup.Escape(def?.Name ?? "?")}[/]  [grey](0x{entry.Address:X4})[/]");

        if (!AnsiConsole.Confirm("Confirm write?", defaultValue: false))
        {
            AnsiConsole.MarkupLine("[dim]Write cancelled.[/]");
            return;
        }

        string? error = null;

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("yellow"))
            .StartAsync("Writing…", async _ =>
            {
                try { await ExecuteWriteAsync(entry, writeValue); }
                catch (Exception ex) { error = ex.Message; }
            });

        if (error is not null)
            AnsiConsole.MarkupLine($"\n[red]✗ Write failed:[/] {Markup.Escape(error)}");
        else
            AnsiConsole.MarkupLine($"\n[green]✓ Write successful.[/]");

        PressAnyKey();
    }

    // =========================================================================
    // SDK Data Models menu
    // =========================================================================

    private async Task SdkMenuLoopAsync()
    {
        while (true)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule("[bold]SDK Data Models[/]").RuleStyle("green").LeftJustified());
            AnsiConsole.MarkupLine("[dim]Reads typed model data via SolarEdgeClient — scale factors applied internally.[/]\n");

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select a [green]model[/] to fetch:")
                    .HighlightStyle(Style.Parse("green bold"))
                    .AddChoices(
                        "Inverter Common Data",
                        "Inverter Measurements",
                        "Meter Data",
                        "Battery 1 Data",
                        "Battery 2 Data",
                        "< Back"));

            switch (choice)
            {
                case "Inverter Common Data":    await ShowInverterCommonDataAsync();    break;
                case "Inverter Measurements":   await ShowInverterMeasurementsAsync();  break;
                case "Meter Data":              await ShowMeterDataAsync();             break;
                case "Battery 1 Data":          await ShowBatteryDataAsync(1);          break;
                case "Battery 2 Data":          await ShowBatteryDataAsync(2);          break;
                default:                        return;
            }
        }
    }

    private async Task ShowInverterCommonDataAsync()
    {
        InverterCommonData? data = null;

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync("Reading Inverter Common Data…", async _ =>
                data = await _sdkClient!.GetInverterCommonDataAsync());

        PrintModelTable("Inverter Common Data", data!.HasErrors, new[]
        {
            ("SunSpec ID",     data.SunSpecId?.ToString("X8") ?? NullLabel, ""),
            ("Manufacturer",   data.Manufacturer ?? NullLabel, ""),
            ("Model",          data.Model ?? NullLabel, ""),
            ("Version",        data.Version ?? NullLabel, ""),
            ("Serial Number",  data.SerialNumber ?? NullLabel, ""),
            ("Device Address", data.DeviceAddress?.ToString() ?? NullLabel, ""),
        });
    }

    private async Task ShowInverterMeasurementsAsync()
    {
        InverterMeasurements? data = null;

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync("Reading Inverter Measurements…", async _ =>
                data = await _sdkClient!.GetInverterMeasurementsAsync());

        PrintModelTable("Inverter Measurements", data!.HasErrors, new[]
        {
            ("AC Current",           FormatNullable(data.AcCurrentA),      "A"),
            ("AC Current Phase A",   FormatNullable(data.AcCurrentPhaseA), "A"),
            ("AC Current Phase B",   FormatNullable(data.AcCurrentPhaseB), "A"),
            ("AC Current Phase C",   FormatNullable(data.AcCurrentPhaseC), "A"),
            ("AC Voltage A-B",       FormatNullable(data.AcVoltageAB),     "V"),
            ("AC Voltage B-C",       FormatNullable(data.AcVoltageBC),     "V"),
            ("AC Voltage C-A",       FormatNullable(data.AcVoltageCA),     "V"),
            ("AC Voltage A-N",       FormatNullable(data.AcVoltageAN),     "V"),
            ("AC Voltage B-N",       FormatNullable(data.AcVoltageBN),     "V"),
            ("AC Voltage C-N",       FormatNullable(data.AcVoltageCN),     "V"),
            ("AC Power",             FormatNullable(data.AcPowerW),        "W"),
            ("AC Frequency",         FormatNullable(data.AcFrequencyHz),   "Hz"),
            ("Apparent Power",       FormatNullable(data.ApparentPowerVA), "VA"),
            ("Reactive Power",       FormatNullable(data.ReactivePowerVAR),"VAR"),
            ("Power Factor",         FormatNullable(data.PowerFactor),     "%"),
            ("Lifetime Energy",      FormatNullable(data.LifetimeEnergyWh),"Wh"),
            ("DC Current",           FormatNullable(data.DcCurrentA),      "A"),
            ("DC Voltage",           FormatNullable(data.DcVoltageV),      "V"),
            ("DC Power",             FormatNullable(data.DcPowerW),        "W"),
            ("Heat Sink Temp",       FormatNullable(data.HeatSinkTemperatureC), "°C"),
            ("Ambient Temp",         FormatNullable(data.AmbientTemperatureC),  "°C"),
            ("Module Temp",          FormatNullable(data.ModuleTemperatureC),   "°C"),
            ("Status",               data.Status?.ToString() ?? NullLabel,        ""),
            ("Vendor Status",        data.VendorStatus?.ToString("X4") ?? NullLabel, ""),
        });
    }

    private async Task ShowMeterDataAsync()
    {
        MeterData? data = null;

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync("Reading Meter Data…", async _ =>
                data = await _sdkClient!.GetMeterDataAsync());

        PrintModelTable("Meter Data", data!.HasErrors, new[]
        {
            ("AC Power", FormatNullable(data.AcPowerW), "W"),
        });
    }

    private async Task ShowBatteryDataAsync(int batteryIndex)
    {
        BatteryData? data = null;

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync($"Reading Battery {batteryIndex} Data…", async _ =>
                data = await _sdkClient!.GetBatteryDataAsync(batteryIndex));

        PrintModelTable($"Battery {batteryIndex} Data", data!.HasErrors, new[]
        {
            ("Manufacturer",             data.ManufacturerName ?? NullLabel,                 ""),
            ("Model",                    data.Model ?? NullLabel,                             ""),
            ("Firmware Version",         data.FirmwareVersion ?? NullLabel,                   ""),
            ("Serial Number",            data.SerialNumber ?? NullLabel,                      ""),
            ("Device ID",                data.DeviceId?.ToString() ?? NullLabel,              ""),
            ("Rated Energy",             FormatNullable(data.RatedEnergyWh),                  "Wh"),
            ("Max Charge Power (cont.)", FormatNullable(data.MaxChargeContinuousPowerW),      "W"),
            ("Max Discharge Power (c.)", FormatNullable(data.MaxDischargeContinuousPowerW),   "W"),
            ("Max Charge Power (peak)",  FormatNullable(data.MaxChargePeakPowerW),            "W"),
            ("Max Discharge Power (p.)", FormatNullable(data.MaxDischargePeakPowerW),         "W"),
            ("Average Temperature",      FormatNullable(data.AverageTemperatureC),            "°C"),
            ("Max Temperature",          FormatNullable(data.MaxTemperatureC),                "°C"),
            ("Voltage",                  FormatNullable(data.InstantaneousVoltageV),          "V"),
            ("Current",                  FormatNullable(data.InstantaneousCurrentA),          "A"),
            ("Power",                    FormatNullable(data.InstantaneousPowerW),            "W"),
            ("Lifetime Export Energy",   data.LifetimeExportEnergyWh?.ToString() ?? NullLabel,"Wh"),
            ("Lifetime Import Energy",   data.LifetimeImportEnergyWh?.ToString() ?? NullLabel,"Wh"),
            ("Max Energy",               FormatNullable(data.MaxEnergyWh),                    "Wh"),
            ("Available Energy",         FormatNullable(data.AvailableEnergyWh),              "Wh"),
            ("State of Health",          FormatNullable(data.StateOfHealthPct),               "%"),
            ("State of Energy",          FormatNullable(data.StateOfEnergyPct),               "%"),
            ("Status",                   data.Status?.ToString("X8") ?? NullLabel,            ""),
            ("Status Internal",          data.StatusInternal?.ToString("X8") ?? NullLabel,    ""),
        });
    }

    // =========================================================================
    // SDK display helpers
    // =========================================================================

    private const string NullLabel = "[dim]—[/]";

    private static string FormatNullable(float? v)
        => v is null ? NullLabel : v.Value.ToString("G6");

    private static string FormatNullable(double? v)
        => v is null ? NullLabel : v.Value.ToString("G10");

    private void PrintModelTable(
        string title,
        bool hasErrors,
        IEnumerable<(string Property, string Value, string Units)> rows)
    {
        AnsiConsole.WriteLine();

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderStyle(Style.Parse("grey"))
            .Title($"[bold]{Markup.Escape(title)}[/]")
            .AddColumn(new TableColumn("[bold]Property[/]"))
            .AddColumn(new TableColumn("[bold]Value[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Units[/]").Centered());

        foreach (var (prop, value, units) in rows)
        {
            var isNull = value == NullLabel;
            table.AddRow(
                Markup.Escape(prop),
                isNull ? NullLabel : $"[yellow]{Markup.Escape(value)}[/]",
                string.IsNullOrEmpty(units) ? "" : $"[dim]{Markup.Escape(units)}[/]");
        }

        AnsiConsole.Write(table);

        if (hasErrors)
            AnsiConsole.MarkupLine("[yellow]⚠  Some registers could not be read (HasErrors = true). Null values above indicate missing data.[/]");
        else
            AnsiConsole.MarkupLine("[green]✓  All registers read successfully.[/]");

        PressAnyKey();
    }

    // =========================================================================
    // MODBUS execution helpers
    // =========================================================================

    private async Task<ModbusType?> ExecuteReadAsync(RegisterEntry entry)
    {
        var def = GetDefinition(entry)
            ?? throw new InvalidOperationException($"No SunSpec definition found for address 0x{entry.Address:X4}.");

        var method = _readMethod.MakeGenericMethod(def.Type);
        var task = (Task)method.Invoke(_client!, [entry.Address, CancellationToken.None])!;
        await task.ConfigureAwait(false);
        return (ModbusType?)((dynamic)task).Result;
    }

    private async Task ExecuteWriteAsync(RegisterEntry entry, object value)
    {
        switch (entry.WriteAs)
        {
            case WriteType.UShort:
                await _client!.WriteSingleRegisterAsync(entry.Address, (ushort)value);
                break;
            case WriteType.Short:
                await _client!.WriteSingleRegisterAsync(entry.Address, (ushort)(short)value);
                break;
            case WriteType.UInt:
                await _client!.WriteSingleRegisterAsync(entry.Address, (uint)value);
                break;
            case WriteType.Float:
                await _client!.WriteSingleRegisterAsync(entry.Address, (float)value);
                break;
        }
    }

    // =========================================================================
    // UI helpers
    // =========================================================================

    private static RegisterEntry? PromptSelectRegister(string title, RegisterGroup group, bool writableOnly)
    {
        var entries = writableOnly ? group.Entries.Where(e => e.Writable).ToList() : group.Entries.ToList();
        var labels = entries.Select(e =>
        {
            var def = GetDefinition(e);
            var suffix = (e.Writable && !writableOnly) ? " [dim](R/W)[/]" : "";
            var units = string.IsNullOrEmpty(def?.Units) ? "" : $" [dim][[{Markup.Escape(def.Units)}]][/]";
            var desc = def?.Description ?? "";
            if (desc.Length > 50) desc = desc[..47] + "…";
            var descPart = string.IsNullOrEmpty(desc) ? "" : $"  [grey]{Markup.Escape(desc)}[/]";
            return $"[grey]0x{e.Address:X4}[/]  {Markup.Escape(def?.Name ?? "?")}{units}{suffix}{descPart}";
        }).Append("< Cancel").ToList();

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title(title)
                .PageSize(14)
                .HighlightStyle(Style.Parse("green bold"))
                .AddChoices(labels));

        if (selected == "< Cancel") return null;

        var idx = labels.IndexOf(selected);
        return entries[idx];
    }

    private static SunspecDefinition? GetDefinition(RegisterEntry entry) =>
        SunspecConsts.SunspecDefinitions.TryGetValue(entry.Address, out var def) ? def : null;

    private static string FormatValue(ModbusType? value, RegisterEntry? entry = null)
    {
        if (value is null || value.IsNotImplemented) return "(N/A)";
        var raw = value.ToString() ?? "(N/A)";

        if (entry?.EnumType is { } enumType && ulong.TryParse(raw, out var numeric))
        {
            try
            {
                var enumVal = Enum.ToObject(enumType, numeric);
                var label = enumVal.ToString()!;
                return Attribute.IsDefined(enumType, typeof(FlagsAttribute))
                    ? $"{label} (0x{numeric:X})"
                    : $"{label} ({numeric})";
            }
            catch { /* fall through to raw */ }
        }

        return raw;
    }

    private static string TruncateDescription(string desc, int maxLen = 60) =>
        desc.Length <= maxLen ? desc : desc[..maxLen].TrimEnd() + "…";

    private static double? ComputeScaledValue(ModbusType? raw, ModbusType? sf)
    {
        if (raw is null || raw.IsNotImplemented) return null;
        if (sf is not Djohnnie.SolarEdge.ModBus.TCP.Types.Int16 sfI16 || sfI16.IsNotImplemented) return null;
        double rawNum = raw switch
        {
            Djohnnie.SolarEdge.ModBus.TCP.Types.Int16 i16   => i16.Value,
            Djohnnie.SolarEdge.ModBus.TCP.Types.UInt16 u16  => u16.Value,
            Djohnnie.SolarEdge.ModBus.TCP.Types.Int32 i32   => i32.Value,
            Djohnnie.SolarEdge.ModBus.TCP.Types.UInt32 u32  => u32.Value,
            Djohnnie.SolarEdge.ModBus.TCP.Types.UInt64 u64  => (double)u64.Value,
            Djohnnie.SolarEdge.ModBus.TCP.Types.Acc32 a32   => a32.Value,
            _ => double.NaN
        };
        if (double.IsNaN(rawNum)) return null;
        return rawNum * Math.Pow(10, sfI16.Value);
    }

    private void PressAnyKey()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[dim]Press any key to continue…[/]");
        Console.ReadKey(intercept: true);
        ShowBanner();
    }

    // =========================================================================
    // Banner
    // =========================================================================

    private void ShowBanner()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(
            new FigletText("SolarEdge MODBUS")
                .Color(Color.Gold1));

        AnsiConsole.Write(new Rule("[bold]MODBUS TCP Interactive Console[/]").RuleStyle("grey"));
        AnsiConsole.MarkupLine($"  Target: [yellow]{_ip}:{_port}[/]  |  " +
            $"Library: [dim]Djohnnie.SolarEdge.ModBus.TCP[/]");
        AnsiConsole.Write(new Rule().RuleStyle("grey"));
        AnsiConsole.WriteLine();
    }
}
