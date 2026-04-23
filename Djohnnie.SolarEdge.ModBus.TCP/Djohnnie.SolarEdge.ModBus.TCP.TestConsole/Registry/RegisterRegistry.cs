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
    // Inverter – Common Block  (SunSpec model 1, registers 40004–40068)
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup InverterCommon = new(
        "Inverter – Common Block",
        "Manufacturer, model, firmware version, serial number and MODBUS device address",
        [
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
    // Inverter – AC/DC Measurements  (registers 40071–40108)
    // -------------------------------------------------------------------------
    public static readonly RegisterGroup AcMeasurements = new(
        "Inverter – AC / DC Measurements",
        "Real-time AC current, voltage, power, frequency, apparent/reactive power, energy, DC measurements, temperature and status",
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
            new(SunspecConsts.I_Temp_SF),
            new(SunspecConsts.I_Status),
            new(SunspecConsts.I_Status_Vendor),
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
            new(SunspecConsts.Battery_1_Status),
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
            new(SunspecConsts.Battery_2_Status),
            new(SunspecConsts.Battery_2_Status_Internal),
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
    ];
}
