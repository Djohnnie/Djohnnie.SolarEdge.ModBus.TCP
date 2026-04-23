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

/// <summary>
/// Inverter operating status (register I_Status, 0x9CA9).
/// Values 1–8 as defined in the SunSpec SolarEdge implementation technical note.
/// </summary>
public enum InverterStatus
{
    Off = 1,
    Sleeping = 2,
    GridMonitoringWakeUp = 3,
    ProducingPower = 4,
    ProductionCurtailed = 5,
    ShuttingDown = 6,
    Fault = 7,
    MaintenanceSetup = 8
}

/// <summary>
/// DC input operating state for a single Synergy (MPPT) unit
/// (registers MPPT_0_DCSt / MPPT_1_DCSt / MPPT_2_DCSt).
/// Values follow the SunSpec Model 160 DCSt field definition.
/// </summary>
public enum MpptDcInputStatus
{
    Off = 1,
    Sleeping = 2,
    Starting = 3,
    Mppt = 4,
    Throttled = 5,
    ShuttingDown = 6,
    Fault = 7,
    Standby = 8
}

/// <summary>
/// Battery status bitmask (registers Battery_1_Status 0xE186 / Battery_2_Status 0xE286).
/// Each bit represents an independent status condition; multiple bits may be set simultaneously.
/// </summary>
[Flags]
public enum BatteryStatusFlags : uint
{
    None = 0,
    Off = 1 << 0,
    Standby = 1 << 1,
    Init = 1 << 2,
    Charge = 1 << 3,
    Discharge = 1 << 4,
    FullyCharged = 1 << 5,
    Waiting = 1 << 6,
    Idle = 1 << 8,
    ProtectiveStandby = 1 << 9
}
