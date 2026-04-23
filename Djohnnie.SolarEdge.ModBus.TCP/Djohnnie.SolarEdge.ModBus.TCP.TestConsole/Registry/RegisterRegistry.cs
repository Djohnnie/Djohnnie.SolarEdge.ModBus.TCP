using Djohnnie.SolarEdge.ModBus.TCP.Constants;
using Djohnnie.SolarEdge.ModBus.TCP.TestConsole.Enums;

namespace Djohnnie.SolarEdge.ModBus.TCP.TestConsole.Registry;

/// <summary>
/// Defines every register group shown in the main menu.
/// Metadata (name, description, units, data type) lives in SunspecConsts.SunspecDefinitions;
/// this registry only adds write-capability and enum-type annotations.
/// </summary>
public static class RegisterRegistry
{
    // -------------------------------------------------------------------------
    // Inverter – Common Block  (SunSpec model 1, registers 40000–40068)
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup InverterCommon = new(
        "Inverter – Common Block",
        "SunSpec magic ID, manufacturer, model, firmware version, serial number and MODBUS device address",
        [
            new(SunspecConsts.SunSpec_ID),
            new(SunspecConsts.Common_SunSpec_DID),
            new(SunspecConsts.Common_SunSpec_Length),
            new(SunspecConsts.C_Manufacturer),
            new(SunspecConsts.C_Model),
            new(SunspecConsts.C_Version),
            new(SunspecConsts.C_SerialNumber),
            new(SunspecConsts.C_DeviceAddress),
        ]);

    // -------------------------------------------------------------------------
    // SunSpec Model Header  (registers 40069–40070)
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup SunSpecModelHeader = new(
        "SunSpec Model Header",
        "SunSpec model identifier (DID) and block length",
        [
            new(SunspecConsts.C_SunSpec_DID),
            new(SunspecConsts.C_SunSpec_Length),
        ]);

    // -------------------------------------------------------------------------
    // Inverter – AC/DC Measurements  (registers 40071–40118)
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup AcMeasurements = new(
        "Inverter – AC / DC Measurements",
        "Real-time AC current, voltage, power, frequency, apparent/reactive power, energy, DC measurements, temperatures, status and event flags",
        [
            new(SunspecConsts.I_AC_Current),
            new(SunspecConsts.I_AC_CurrentA),
            new(SunspecConsts.I_AC_CurrentB),
            new(SunspecConsts.I_AC_CurrentC),
            new(SunspecConsts.I_AC_Current_SF),
            new(SunspecConsts.I_AC_VoltageAB),
            new(SunspecConsts.I_AC_VoltageBC),
            new(SunspecConsts.I_AC_VoltageCA),
            new(SunspecConsts.I_AC_VoltageAN),
            new(SunspecConsts.I_AC_VoltageBN),
            new(SunspecConsts.I_AC_VoltageCN),
            new(SunspecConsts.I_AC_Voltage_SF),
            new(SunspecConsts.I_AC_Power),
            new(SunspecConsts.I_AC_Power_SF),
            new(SunspecConsts.I_AC_Frequency),
            new(SunspecConsts.I_AC_Frequency_SF),
            new(SunspecConsts.I_AC_VA),
            new(SunspecConsts.I_AC_VA_SF),
            new(SunspecConsts.I_AC_VAR),
            new(SunspecConsts.I_AC_VAR_SF),
            new(SunspecConsts.I_AC_PF),
            new(SunspecConsts.I_AC_PF_SF),
            new(SunspecConsts.I_AC_Energy_WH),
            new(SunspecConsts.I_AC_Energy_WH_SF),
            new(SunspecConsts.I_DC_Current),
            new(SunspecConsts.I_DC_Current_SF),
            new(SunspecConsts.I_DC_Voltage),
            new(SunspecConsts.I_DC_Voltage_SF),
            new(SunspecConsts.I_DC_Power),
            new(SunspecConsts.I_DC_Power_SF),
            new(SunspecConsts.I_Temp_Sink),
            new(SunspecConsts.I_Temp_Amb),
            new(SunspecConsts.I_Temp_Module),
            new(SunspecConsts.I_Temp_SF),
            new(SunspecConsts.I_Status, enumType: typeof(InverterStatus)),
            new(SunspecConsts.I_Status_Vendor),
            new(SunspecConsts.I_Event_1),
            new(SunspecConsts.I_Event_1_Vendor),
            new(SunspecConsts.I_Event_2_Vendor),
            new(SunspecConsts.I_Event_3_Vendor),
            new(SunspecConsts.I_Event_4_Vendor),
        ]);

    // -------------------------------------------------------------------------
    // Meter 1 – AC Power  (registers 40206, 40210)
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup Meter1 = new(
        "Meter 1 – AC Power",
        "Total real power and scale factor from the first connected SolarEdge energy meter",
        [
            new(SunspecConsts.M1_AC_Power),
            new(SunspecConsts.M1_AC_Power_SF),
        ]);

    // -------------------------------------------------------------------------
    // Export Control  (0xE000–0xE012)  — read/write
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup ExportControl = new(
        "Export Control",
        "Site export limitation mode, limit value and external production max power",
        [
            new(SunspecConsts.ExportControlMode,         writable: true, WriteType.UShort, typeof(ExportControlMode)),
            new(SunspecConsts.ExportControlLimitMode,    writable: true, WriteType.UShort, typeof(ExportControlLimitMode)),
            new(SunspecConsts.ExportControlSiteLimit,    writable: true, WriteType.Float),
            new(SunspecConsts.ExternalProductionMaxPower,writable: true, WriteType.Float),
        ]);

    // -------------------------------------------------------------------------
    // Advanced Power Control  (0xF104, 0xF142)  — read/write
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup AdvancedPowerControl = new(
        "Advanced Power Control",
        "Enable/disable advanced power control and configure reactive power mode",
        [
            new(SunspecConsts.AdvancedPwrControlEn, writable: true, WriteType.UInt),
            new(SunspecConsts.ReactivePwrConfig,    writable: true, WriteType.UInt, typeof(ReactivePwrConfig)),
        ]);

    // -------------------------------------------------------------------------
    // Storage / Battery Control  (0xE004–0xE010)  — read/write
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup StorageControl = new(
        "Storage / Battery Control",
        "Storage operating mode, AC charge policy, backup reserve, remote-control charge/discharge limits and timeout",
        [
            new(SunspecConsts.Storage_Control_Mode,                  writable: true, WriteType.UShort, typeof(StorageControlMode)),
            new(SunspecConsts.Storage_AC_Charge_Policy,              writable: true, WriteType.UShort, typeof(StorageAcChargePolicy)),
            new(SunspecConsts.Storage_AC_Charge_Limit,               writable: true, WriteType.Float),
            new(SunspecConsts.Storage_Backup_Reserved_Setting,       writable: true, WriteType.Float),
            new(SunspecConsts.Storage_Charge_Discharge_Default_Mode, writable: true, WriteType.UShort, typeof(RemoteControlMode)),
            new(SunspecConsts.Remote_Control_Command_Timeout,        writable: true, WriteType.UInt),
            new(SunspecConsts.Remote_Control_Command_Mode,           writable: true, WriteType.UShort, typeof(RemoteControlMode)),
            new(SunspecConsts.Remote_Control_Charge_Limit,           writable: true, WriteType.Float),
            new(SunspecConsts.Remote_Control_Command_Discharge_Limit,writable: true, WriteType.Float),
        ]);

    // -------------------------------------------------------------------------
    // Battery 1  (0xE100–0xE188)  — read-only
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup Battery1 = new(
        "Battery 1",
        "Identification, static ratings, real-time measurements, energy counters and status for battery pack 1",
        [
            new(SunspecConsts.Battery_1_Manufacturer_Name),
            new(SunspecConsts.Battery_1_Model),
            new(SunspecConsts.Battery_1_Firmware_Version),
            new(SunspecConsts.Battery_1_Serial_Number),
            new(SunspecConsts.Battery_1_Device_ID),
            new(SunspecConsts.Battery_1_Rated_Energy),
            new(SunspecConsts.Battery_1_Max_Charge_Continues_Power),
            new(SunspecConsts.Battery_1_Max_Discharge_Continues_Power),
            new(SunspecConsts.Battery_1_Max_Charge_Peak_Power),
            new(SunspecConsts.Battery_1_Max_Discharge_Peak_Power),
            new(SunspecConsts.Battery_1_Average_Temperature),
            new(SunspecConsts.Battery_1_Max_Temperature),
            new(SunspecConsts.Battery_1_Instantaneous_Voltage),
            new(SunspecConsts.Battery_1_Instantaneous_Current),
            new(SunspecConsts.Battery_1_Instantaneous_Power),
            new(SunspecConsts.Battery_1_Lifetime_Export_Energy_Counter),
            new(SunspecConsts.Battery_1_Lifetime_Import_Energy_Counter),
            new(SunspecConsts.Battery_1_Max_Energy),
            new(SunspecConsts.Battery_1_Available_Energy),
            new(SunspecConsts.Battery_1_State_of_Health),
            new(SunspecConsts.Battery_1_State_of_Energy),
            new(SunspecConsts.Battery_1_Status, enumType: typeof(BatteryStatusFlags)),
            new(SunspecConsts.Battery_1_Status_Internal),
        ]);

    // -------------------------------------------------------------------------
    // Battery 2  (0xE200–0xE288)  — read-only
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup Battery2 = new(
        "Battery 2",
        "Identification, static ratings, real-time measurements, energy counters and status for battery pack 2",
        [
            new(SunspecConsts.Battery_2_Manufacturer_Name),
            new(SunspecConsts.Battery_2_Model),
            new(SunspecConsts.Battery_2_Firmware_Version),
            new(SunspecConsts.Battery_2_Serial_Number),
            new(SunspecConsts.Battery_2_Device_ID),
            new(SunspecConsts.Battery_2_Rated_Energy),
            new(SunspecConsts.Battery_2_Max_Charge_Continues_Power),
            new(SunspecConsts.Battery_2_Max_Discharge_Continues_Power),
            new(SunspecConsts.Battery_2_Max_Charge_Peak_Power),
            new(SunspecConsts.Battery_2_Max_Discharge_Peak_Power),
            new(SunspecConsts.Battery_2_Average_Temperature),
            new(SunspecConsts.Battery_2_Max_Temperature),
            new(SunspecConsts.Battery_2_Instantaneous_Voltage),
            new(SunspecConsts.Battery_2_Instantaneous_Current),
            new(SunspecConsts.Battery_2_Instantaneous_Power),
            new(SunspecConsts.Battery_2_Lifetime_Export_Energy_Counter),
            new(SunspecConsts.Battery_2_Lifetime_Import_Energy_Counter),
            new(SunspecConsts.Battery_2_Max_Energy),
            new(SunspecConsts.Battery_2_Available_Energy),
            new(SunspecConsts.Battery_2_State_of_Health),
            new(SunspecConsts.Battery_2_State_of_Energy),
            new(SunspecConsts.Battery_2_Status, enumType: typeof(BatteryStatusFlags)),
            new(SunspecConsts.Battery_2_Status_Internal),
        ]);

    // -------------------------------------------------------------------------
    // MPPT Extension Model  (registers 40255–40344)  — read-only
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup MpptExtension = new(
        "MPPT Extension",
        "Multiple-MPPT model header and per-Synergy-unit DC input measurements (current, voltage, power, energy, temperature, status)",
        [
            new(SunspecConsts.MPPT_DID),
            new(SunspecConsts.MPPT_Length),
            new(SunspecConsts.MPPT_DCA_SF),
            new(SunspecConsts.MPPT_DCV_SF),
            new(SunspecConsts.MPPT_DCW_SF),
            new(SunspecConsts.MPPT_DCWH_SF),
            new(SunspecConsts.MPPT_Evt),
            new(SunspecConsts.MPPT_N),
            new(SunspecConsts.MPPT_TmsPer),
            new(SunspecConsts.MPPT_0_ID),
            new(SunspecConsts.MPPT_0_IDStr),
            new(SunspecConsts.MPPT_0_DCA),
            new(SunspecConsts.MPPT_0_DCV),
            new(SunspecConsts.MPPT_0_DCW),
            new(SunspecConsts.MPPT_0_DCWH),
            new(SunspecConsts.MPPT_0_Tms),
            new(SunspecConsts.MPPT_0_Tmp),
            new(SunspecConsts.MPPT_0_DCSt, enumType: typeof(MpptDcInputStatus)),
            new(SunspecConsts.MPPT_0_DCEvt),
            new(SunspecConsts.MPPT_1_ID),
            new(SunspecConsts.MPPT_1_IDStr),
            new(SunspecConsts.MPPT_1_DCA),
            new(SunspecConsts.MPPT_1_DCV),
            new(SunspecConsts.MPPT_1_DCW),
            new(SunspecConsts.MPPT_1_DCWH),
            new(SunspecConsts.MPPT_1_Tms),
            new(SunspecConsts.MPPT_1_Tmp),
            new(SunspecConsts.MPPT_1_DCSt, enumType: typeof(MpptDcInputStatus)),
            new(SunspecConsts.MPPT_1_DCEvt),
            new(SunspecConsts.MPPT_2_ID),
            new(SunspecConsts.MPPT_2_IDStr),
            new(SunspecConsts.MPPT_2_DCA),
            new(SunspecConsts.MPPT_2_DCV),
            new(SunspecConsts.MPPT_2_DCW),
            new(SunspecConsts.MPPT_2_DCWH),
            new(SunspecConsts.MPPT_2_Tms),
            new(SunspecConsts.MPPT_2_Tmp),
            new(SunspecConsts.MPPT_2_DCSt, enumType: typeof(MpptDcInputStatus)),
            new(SunspecConsts.MPPT_2_DCEvt),
        ]);

    // -------------------------------------------------------------------------
    // Global Dynamic Power Control  (0xF000–0xF011)  — read/write
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup GlobalDynamicPowerControl = new(
        "Global Dynamic Power Control",
        "Reactive power mode, active power limit, cos(phi), Q setpoint, ramp rates and communication timeout",
        [
            new(SunspecConsts.GPC_Reactive_Power_Config,       writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_Active_Power_Limit_Config,   writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_Advanced_Power_Control_En,   writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_Reactive_Power_Enable,       writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_Active_Power_Limit_Enable,   writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_Ramp_Rate_Config,            writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_Shutdown_Ramp_Rate,          writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_OverFreq_Droop_Rate,         writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_Q_Max_Inductive,             writable: true, WriteType.Short),
            new(SunspecConsts.GPC_Q_Max_Capacitive,            writable: true, WriteType.Short),
            new(SunspecConsts.GPC_Ramp_Rate_Default,           writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_Ramp_Rate_Ref_Com,           writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_CommTimeOut,                 writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_CommTimeOutVal,              writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_CosPhi,                      writable: true, WriteType.Short),
            new(SunspecConsts.GPC_CosPhi_Dir,                  writable: true, WriteType.UShort),
            new(SunspecConsts.GPC_Q_SetPoint_pct,              writable: true, WriteType.Short),
            new(SunspecConsts.GPC_Active_Power_Limit,          writable: true, WriteType.UShort),
        ]);

    // -------------------------------------------------------------------------
    // Power Control Commit / Restore  (0xF100–0xF101)  — write-only
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup PowerControlCommitRestore = new(
        "Power Control – Commit / Restore",
        "Commit staged global power control settings to non-volatile memory or restore factory defaults",
        [
            new(SunspecConsts.PC_Commit,  writable: true, WriteType.UShort),
            new(SunspecConsts.PC_Restore, writable: true, WriteType.UShort),
        ]);

    // -------------------------------------------------------------------------
    // Power Control Block Reference  (0xF102–0xF113)  — read/write
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup PowerControlBlock = new(
        "Power Control Block Reference",
        "Non-volatile reference copy of active power limit, reactive power mode, ramp rates, cos(phi), Q setpoint and communication timeout",
        [
            new(SunspecConsts.PCB_Active_Power_Limit,        writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_Reactive_Power_Config,     writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_CosPhi_Dir,                writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_Q_SetPoint_pct,            writable: true, WriteType.Short),
            new(SunspecConsts.PCB_Ramp_Rate_Config,          writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_Ramp_Rate_Default,         writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_Ramp_Rate_Ref_Com,         writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_CommTimeOut,               writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_CommTimeOutVal,            writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_Shutdown_Ramp_Rate,        writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_Advanced_Power_Control_En, writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_Reactive_Power_Enable,     writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_Active_Power_Limit_Enable, writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_OverFreq_Droop_Rate,       writable: true, WriteType.UShort),
            new(SunspecConsts.PCB_Q_Max_Inductive,           writable: true, WriteType.Short),
            new(SunspecConsts.PCB_Q_Max_Capacitive,          writable: true, WriteType.Short),
            new(SunspecConsts.PCB_Active_Power_Limit_Config, writable: true, WriteType.UShort),
        ]);

    // -------------------------------------------------------------------------
    // Enhanced Dynamic Power Control  (0xF300–0xF30E)  — read/write
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup EnhancedDynamicPowerControl = new(
        "Enhanced Dynamic Power Control",
        "Fine-grained power limit, cos(phi) and VAr control with per-command ramp times and communication timeout",
        [
            new(SunspecConsts.EDPC_Limit_Ctrl_Mode,           writable: true, WriteType.UShort),
            new(SunspecConsts.EDPC_MaxOut_W_Pct_SF),
            new(SunspecConsts.EDPC_MaxOut_W_Pct,              writable: true, WriteType.UShort),
            new(SunspecConsts.EDPC_WOut_PF_Cos_Phi_SF),
            new(SunspecConsts.EDPC_WOut_PF_Cos_Phi,           writable: true, WriteType.Short),
            new(SunspecConsts.EDPC_VArOut_Pct_SF),
            new(SunspecConsts.EDPC_VArOut_Pct,                writable: true, WriteType.Short),
            new(SunspecConsts.EDPC_RmpUpTms,                  writable: true, WriteType.UShort),
            new(SunspecConsts.EDPC_RmpDnTms,                  writable: true, WriteType.UShort),
            new(SunspecConsts.EDPC_RmpUpTms_Def,              writable: true, WriteType.UShort),
            new(SunspecConsts.EDPC_RmpDnTms_Def,              writable: true, WriteType.UShort),
            new(SunspecConsts.EDPC_CommTimeOut,               writable: true, WriteType.UShort),
            new(SunspecConsts.EDPC_CommTimeOutRestorePct,      writable: true, WriteType.UShort),
            new(SunspecConsts.EDPC_CosPhi_Dir,                writable: true, WriteType.UShort),
            new(SunspecConsts.EDPC_Advanced_Power_Control_En, writable: true, WriteType.UShort),
        ]);

    // -------------------------------------------------------------------------
    // Grid Protection Commit / Restore  (0xF600–0xF601)  — write-only
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup GridProtectionCommitRestore = new(
        "Grid Protection – Commit / Restore",
        "Commit staged grid protection trip limits to non-volatile memory or restore factory defaults",
        [
            new(SunspecConsts.GP_Commit,  writable: true, WriteType.UShort),
            new(SunspecConsts.GP_Restore, writable: true, WriteType.UShort),
        ]);

    // -------------------------------------------------------------------------
    // Grid Protection Trip Limits  (0xF602–0xF614)  — read/write
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup GridProtectionTripLimits = new(
        "Grid Protection Trip Limits",
        "Over/under voltage and frequency trip thresholds with time delays, and reconnect voltage/frequency/time settings",
        [
            new(SunspecConsts.GP_V_HV1,          writable: true, WriteType.UShort),
            new(SunspecConsts.GP_V_HV1_Time,      writable: true, WriteType.UShort),
            new(SunspecConsts.GP_V_HV2,           writable: true, WriteType.UShort),
            new(SunspecConsts.GP_V_HV2_Time,      writable: true, WriteType.UShort),
            new(SunspecConsts.GP_V_LV1,           writable: true, WriteType.UShort),
            new(SunspecConsts.GP_V_LV1_Time,      writable: true, WriteType.UShort),
            new(SunspecConsts.GP_V_LV2,           writable: true, WriteType.UShort),
            new(SunspecConsts.GP_V_LV2_Time,      writable: true, WriteType.UShort),
            new(SunspecConsts.GP_F_HF1,           writable: true, WriteType.UShort),
            new(SunspecConsts.GP_F_HF1_Time,      writable: true, WriteType.UShort),
            new(SunspecConsts.GP_F_HF2,           writable: true, WriteType.UShort),
            new(SunspecConsts.GP_F_HF2_Time,      writable: true, WriteType.UShort),
            new(SunspecConsts.GP_F_LF1,           writable: true, WriteType.UShort),
            new(SunspecConsts.GP_F_LF1_Time,      writable: true, WriteType.UShort),
            new(SunspecConsts.GP_F_LF2,           writable: true, WriteType.UShort),
            new(SunspecConsts.GP_F_LF2_Time,      writable: true, WriteType.UShort),
            new(SunspecConsts.GP_V_Reconnect,     writable: true, WriteType.UShort),
            new(SunspecConsts.GP_F_Reconnect,     writable: true, WriteType.UShort),
            new(SunspecConsts.GP_Reconnect_Time,  writable: true, WriteType.UShort),
        ]);

    // -------------------------------------------------------------------------
    // Master list — declared last so all group fields are already initialised
    // -------------------------------------------------------------------------
    public static readonly IReadOnlyList<RegisterGroup> Groups =
    [
        InverterCommon,
        SunSpecModelHeader,
        AcMeasurements,
        Meter1,
        ExportControl,
        AdvancedPowerControl,
        StorageControl,
        Battery1,
        Battery2,
        MpptExtension,
        GlobalDynamicPowerControl,
        PowerControlCommitRestore,
        PowerControlBlock,
        EnhancedDynamicPowerControl,
        GridProtectionCommitRestore,
        GridProtectionTripLimits,
    ];
}
