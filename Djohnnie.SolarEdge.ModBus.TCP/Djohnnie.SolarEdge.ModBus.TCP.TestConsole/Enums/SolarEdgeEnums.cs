namespace Djohnnie.SolarEdge.ModBus.TCP.TestConsole.Enums;

/// <summary>
/// Controls the StorEdge system operating mode (register Storage_Control_Mode, 0xE004).
/// </summary>
public enum StorageControlMode
{
    Disabled = 0,
    MaximizeSelfConsumption = 1,
    TimeOfUse = 2,
    BackupOnly = 3,
    RemoteControl = 4
}

/// <summary>
/// Enables or limits yearly AC charging (register Storage_AC_Charge_Policy, 0xE005).
/// </summary>
public enum StorageAcChargePolicy
{
    Disabled = 0,
    AlwaysAllowed = 1,
    FixedEnergyLimitKwh = 2,
    PercentageLimit = 3
}

/// <summary>
/// Storage charge/discharge operating mode used in both default mode and remote-control mode
/// (registers Storage_Charge_Discharge_Default_Mode 0xE00A and Remote_Control_Command_Mode 0xE00D).
/// </summary>
public enum RemoteControlMode
{
    Off = 0,
    ChargeExcessPvPowerOnly = 1,
    ChargeFromPvFirstBeforeAc = 2,
    ChargeFromPvPlusAcMaxBattery = 3,
    MaximizeExportDischargeBattery = 4,
    DischargeToMeetLoadsNoGridExport = 5,
    MaximizeSelfConsumption = 7
}

/// <summary>
/// Export control operating mode (register ExportControlMode, 0xE000).
/// </summary>
public enum ExportControlMode
{
    Disabled = 0,
    DirectExportLimitation = 1,
    IndirectExportLimitation = 2,
    ProductionLimitation = 4
}

/// <summary>
/// Whether the export site limit is expressed in W or % (register ExportControlLimitMode, 0xE001).
/// </summary>
public enum ExportControlLimitMode
{
    TotalActivePowerInWatts = 0,
    PercentageOfMaximumActivePower = 1
}

/// <summary>
/// Reactive power control mode (register ReactivePwrConfig, 0xF104).
/// </summary>
public enum ReactivePwrConfig
{
    FixedCosPhi = 0,
    FixedQ = 1,
    CosPhiP = 2,
    QU = 3,
    QP = 4
}
