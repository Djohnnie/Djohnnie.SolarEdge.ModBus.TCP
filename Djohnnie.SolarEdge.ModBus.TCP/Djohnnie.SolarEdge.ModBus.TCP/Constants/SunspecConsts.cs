using Djohnnie.SolarEdge.ModBus.TCP.Types;

namespace Djohnnie.SolarEdge.ModBus.TCP.Constants;

public static class SunspecConsts
{
    public const ushort C_Manufacturer = 40004;
    public const ushort C_Model = 40020;
    public const ushort C_Version = 40044;
    public const ushort C_SerialNumber = 40052;
    public const ushort C_DeviceAddress = 40068;

    public const ushort C_SunSpec_DID = 40069;
    public const ushort C_SunSpec_Length = 40070;
    public const ushort I_AC_Current = 40071;
    public const ushort I_AC_CurrentA = 40072;
    public const ushort I_AC_CurrentB = 40073;
    public const ushort I_AC_CurrentC = 40074;
    public const ushort I_AC_Current_SF = 40075;
    public const ushort I_AC_VoltageAB = 40076;
    public const ushort I_AC_VoltageBC = 40077;
    public const ushort I_AC_VoltageCA = 40078;
    public const ushort I_AC_VoltageAN = 40079;
    public const ushort I_AC_VoltageBN = 40080;
    public const ushort I_AC_VoltageCN = 40081;
    public const ushort I_AC_Voltage_SF = 40082;
    public const ushort I_AC_Power = 40083;
    public const ushort I_AC_Power_SF = 40084;
    public const ushort I_AC_Frequency = 40085;
    public const ushort I_AC_Frequency_SF = 40086;
    public const ushort I_AC_VA = 40087;
    public const ushort I_AC_VA_SF = 40088;
    public const ushort I_AC_VAR = 40089;
    public const ushort I_AC_VAR_SF = 40090;
    public const ushort I_AC_PF = 40091;
    public const ushort I_AC_PF_SF = 40092;
    public const ushort I_AC_Energy_WH = 40093;
    public const ushort I_AC_Energy_WH_SF = 40095;
    public const ushort I_DC_Current = 40096;
    public const ushort I_DC_Current_SF = 40097;
    public const ushort I_DC_Voltage = 40098;
    public const ushort I_DC_Voltage_SF = 40099;
    public const ushort I_DC_Power = 40100;
    public const ushort I_DC_Power_SF = 40101;
    public const ushort I_Temp_Sink = 40103;
    public const ushort I_Temp_SF = 40106;
    public const ushort I_Status = 40107;
    public const ushort I_Status_Vendor = 40108;

    public const ushort M1_AC_Power = 40206;
    public const ushort M1_AC_Power_SF = 40210;

    public const ushort ExportControlMode = 0xE000;
    public const ushort ExportControlLimitMode = 0xE001;
    public const ushort ExportControlSiteLimit = 0xE002;
    public const ushort ExternalProductionMaxPower = 0xE012;

    public const ushort AdvancedPwrControlEn = 0xF142;
    public const ushort ReactivePwrConfig = 0xF104;

    public const ushort Storage_Control_Mode = 0xE004;
    public const ushort Storage_AC_Charge_Policy = 0xE005;
    public const ushort Storage_AC_Charge_Limit = 0xE006;
    public const ushort Storage_Backup_Reserved_Setting = 0xE008;
    public const ushort Storage_Charge_Discharge_Default_Mode = 0xE00A;
    public const ushort Remote_Control_Command_Timeout = 0xE00B;
    public const ushort Remote_Control_Command_Mode = 0xE00D;
    public const ushort Remote_Control_Charge_Limit = 0xE00E;
    public const ushort Remote_Control_Command_Discharge_Limit = 0xE010;

    public const ushort Battery_1_Manufacturer_Name = 0xE100;
    public const ushort Battery_1_Model = 0xE110;
    public const ushort Battery_1_Firmware_Version = 0xE120;
    public const ushort Battery_1_Serial_Number = 0xE130;
    public const ushort Battery_1_Device_ID = 0xE140;
    public const ushort Battery_1_Rated_Energy = 0xE142;
    public const ushort Battery_1_Max_Charge_Continues_Power = 0xE144;
    public const ushort Battery_1_Max_Discharge_Continues_Power = 0xE146;
    public const ushort Battery_1_Max_Charge_Peak_Power = 0xE148;
    public const ushort Battery_1_Max_Discharge_Peak_Power = 0xE14A;
    public const ushort Battery_1_Average_Temperature = 0xE16C;
    public const ushort Battery_1_Max_Temperature = 0xE16E;
    public const ushort Battery_1_Instantaneous_Voltage = 0xE170;
    public const ushort Battery_1_Instantaneous_Current = 0xE172;
    public const ushort Battery_1_Instantaneous_Power = 0xE174;
    public const ushort Battery_1_Lifetime_Export_Energy_Counter = 0xE176;
    public const ushort Battery_1_Lifetime_Import_Energy_Counter = 0xE17A;
    public const ushort Battery_1_Max_Energy = 0xE17E;
    public const ushort Battery_1_Available_Energy = 0xE180;
    public const ushort Battery_1_State_of_Health = 0xE182;
    public const ushort Battery_1_State_of_Energy = 0xE184;
    public const ushort Battery_1_Status = 0xE186;
    public const ushort Battery_1_Status_Internal = 0xE188;

    public const ushort Battery_2_Manufacturer_Name = 0xE200;
    public const ushort Battery_2_Model = 0xE210;
    public const ushort Battery_2_Firmware_Version = 0xE220;
    public const ushort Battery_2_Serial_Number = 0xE230;
    public const ushort Battery_2_Device_ID = 0xE240;
    public const ushort Battery_2_Rated_Energy = 0xE242;
    public const ushort Battery_2_Max_Charge_Continues_Power = 0xE244;
    public const ushort Battery_2_Max_Discharge_Continues_Power = 0xE246;
    public const ushort Battery_2_Max_Charge_Peak_Power = 0xE248;
    public const ushort Battery_2_Max_Discharge_Peak_Power = 0xE24A;
    public const ushort Battery_2_Average_Temperature = 0xE26C;
    public const ushort Battery_2_Max_Temperature = 0xE26E;
    public const ushort Battery_2_Instantaneous_Voltage = 0xE270;
    public const ushort Battery_2_Instantaneous_Current = 0xE272;
    public const ushort Battery_2_Instantaneous_Power = 0xE274;
    public const ushort Battery_2_Lifetime_Export_Energy_Counter = 0xE276;
    public const ushort Battery_2_Lifetime_Import_Energy_Counter = 0xE27A;
    public const ushort Battery_2_Max_Energy = 0xE27E;
    public const ushort Battery_2_Available_Energy = 0xE280;
    public const ushort Battery_2_State_of_Health = 0xE282;
    public const ushort Battery_2_State_of_Energy = 0xE284;
    public const ushort Battery_2_Status = 0xE286;
    public const ushort Battery_2_Status_Internal = 0xE288;

    // Common Block header (Section 1)
    public const ushort SunSpec_ID = 40000;
    public const ushort Common_SunSpec_DID = 40002;
    public const ushort Common_SunSpec_Length = 40003;

    // Inverter model – additional temperature and event registers (Section 3)
    public const ushort I_Temp_Amb = 40104;
    public const ushort I_Temp_Module = 40105;
    public const ushort I_Event_1 = 40109;
    public const ushort I_Event_1_Vendor = 40111;
    public const ushort I_Event_2_Vendor = 40113;
    public const ushort I_Event_3_Vendor = 40115;
    public const ushort I_Event_4_Vendor = 40117;

    // MPPT Extension Model header (Section 4a)
    public const ushort MPPT_DID = 40255;
    public const ushort MPPT_Length = 40256;
    public const ushort MPPT_DCA_SF = 40257;
    public const ushort MPPT_DCV_SF = 40258;
    public const ushort MPPT_DCW_SF = 40259;
    public const ushort MPPT_DCWH_SF = 40260;
    public const ushort MPPT_Evt = 40261;
    public const ushort MPPT_N = 40263;
    public const ushort MPPT_TmsPer = 40264;

    // MPPT Synergy Unit 0 (Section 4b, base 40265)
    public const ushort MPPT_0_ID = 40265;
    public const ushort MPPT_0_IDStr = 40266;
    public const ushort MPPT_0_DCA = 40274;
    public const ushort MPPT_0_DCV = 40275;
    public const ushort MPPT_0_DCW = 40276;
    public const ushort MPPT_0_DCWH = 40278;
    public const ushort MPPT_0_Tms = 40280;
    public const ushort MPPT_0_Tmp = 40282;
    public const ushort MPPT_0_DCSt = 40283;
    public const ushort MPPT_0_DCEvt = 40284;

    // MPPT Synergy Unit 1 (Section 4b, base 40295)
    public const ushort MPPT_1_ID = 40295;
    public const ushort MPPT_1_IDStr = 40296;
    public const ushort MPPT_1_DCA = 40304;
    public const ushort MPPT_1_DCV = 40305;
    public const ushort MPPT_1_DCW = 40306;
    public const ushort MPPT_1_DCWH = 40308;
    public const ushort MPPT_1_Tms = 40310;
    public const ushort MPPT_1_Tmp = 40312;
    public const ushort MPPT_1_DCSt = 40313;
    public const ushort MPPT_1_DCEvt = 40314;

    // MPPT Synergy Unit 2 (Section 4b, base 40325)
    public const ushort MPPT_2_ID = 40325;
    public const ushort MPPT_2_IDStr = 40326;
    public const ushort MPPT_2_DCA = 40334;
    public const ushort MPPT_2_DCV = 40335;
    public const ushort MPPT_2_DCW = 40336;
    public const ushort MPPT_2_DCWH = 40338;
    public const ushort MPPT_2_Tms = 40340;
    public const ushort MPPT_2_Tmp = 40342;
    public const ushort MPPT_2_DCSt = 40343;
    public const ushort MPPT_2_DCEvt = 40344;

    // Section 9 – Global Dynamic Power Control (0xF000–0xF011)
    public const ushort GPC_Reactive_Power_Config = 0xF000;
    public const ushort GPC_Active_Power_Limit_Config = 0xF001;
    public const ushort GPC_Advanced_Power_Control_En = 0xF002;
    public const ushort GPC_Reactive_Power_Enable = 0xF003;
    public const ushort GPC_Active_Power_Limit_Enable = 0xF004;
    public const ushort GPC_Ramp_Rate_Config = 0xF005;
    public const ushort GPC_Shutdown_Ramp_Rate = 0xF006;
    public const ushort GPC_OverFreq_Droop_Rate = 0xF007;
    public const ushort GPC_Q_Max_Inductive = 0xF008;
    public const ushort GPC_Q_Max_Capacitive = 0xF009;
    public const ushort GPC_Ramp_Rate_Default = 0xF00A;
    public const ushort GPC_Ramp_Rate_Ref_Com = 0xF00B;
    public const ushort GPC_CommTimeOut = 0xF00C;
    public const ushort GPC_CommTimeOutVal = 0xF00D;
    public const ushort GPC_CosPhi = 0xF00E;
    public const ushort GPC_CosPhi_Dir = 0xF00F;
    public const ushort GPC_Q_SetPoint_pct = 0xF010;
    public const ushort GPC_Active_Power_Limit = 0xF011;

    // Section 10 – Global Control Block Commit / Restore (0xF100–0xF101)
    public const ushort PC_Commit = 0xF100;
    public const ushort PC_Restore = 0xF101;

    // Section 11 – Power Control Block Reference (0xF102–0xF113)
    // Note: 0xF104 is already mapped as ReactivePwrConfig (cos-phi setpoint).
    public const ushort PCB_Active_Power_Limit = 0xF102;
    public const ushort PCB_Reactive_Power_Config = 0xF103;
    public const ushort PCB_CosPhi_Dir = 0xF105;
    public const ushort PCB_Q_SetPoint_pct = 0xF106;
    public const ushort PCB_Ramp_Rate_Config = 0xF107;
    public const ushort PCB_Ramp_Rate_Default = 0xF108;
    public const ushort PCB_Ramp_Rate_Ref_Com = 0xF109;
    public const ushort PCB_CommTimeOut = 0xF10A;
    public const ushort PCB_CommTimeOutVal = 0xF10B;
    public const ushort PCB_Shutdown_Ramp_Rate = 0xF10C;
    public const ushort PCB_Advanced_Power_Control_En = 0xF10D;
    public const ushort PCB_Reactive_Power_Enable = 0xF10E;
    public const ushort PCB_Active_Power_Limit_Enable = 0xF10F;
    public const ushort PCB_OverFreq_Droop_Rate = 0xF110;
    public const ushort PCB_Q_Max_Inductive = 0xF111;
    public const ushort PCB_Q_Max_Capacitive = 0xF112;
    public const ushort PCB_Active_Power_Limit_Config = 0xF113;

    // Section 12 – Enhanced Dynamic Power Control (0xF300–0xF30E)
    public const ushort EDPC_Limit_Ctrl_Mode = 0xF300;
    public const ushort EDPC_MaxOut_W_Pct_SF = 0xF301;
    public const ushort EDPC_MaxOut_W_Pct = 0xF302;
    public const ushort EDPC_WOut_PF_Cos_Phi_SF = 0xF303;
    public const ushort EDPC_WOut_PF_Cos_Phi = 0xF304;
    public const ushort EDPC_VArOut_Pct_SF = 0xF305;
    public const ushort EDPC_VArOut_Pct = 0xF306;
    public const ushort EDPC_RmpUpTms = 0xF307;
    public const ushort EDPC_RmpDnTms = 0xF308;
    public const ushort EDPC_RmpUpTms_Def = 0xF309;
    public const ushort EDPC_RmpDnTms_Def = 0xF30A;
    public const ushort EDPC_CommTimeOut = 0xF30B;
    public const ushort EDPC_CommTimeOutRestorePct = 0xF30C;
    public const ushort EDPC_CosPhi_Dir = 0xF30D;
    public const ushort EDPC_Advanced_Power_Control_En = 0xF30E;

    // Section 17 – Grid Protection Commit / Restore (0xF600–0xF601)
    public const ushort GP_Commit = 0xF600;
    public const ushort GP_Restore = 0xF601;

    // Section 18 – Grid Protection Trip Limits (0xF602–0xF614)
    public const ushort GP_V_HV1 = 0xF602;
    public const ushort GP_V_HV1_Time = 0xF603;
    public const ushort GP_V_HV2 = 0xF604;
    public const ushort GP_V_HV2_Time = 0xF605;
    public const ushort GP_V_LV1 = 0xF606;
    public const ushort GP_V_LV1_Time = 0xF607;
    public const ushort GP_V_LV2 = 0xF608;
    public const ushort GP_V_LV2_Time = 0xF609;
    public const ushort GP_F_HF1 = 0xF60A;
    public const ushort GP_F_HF1_Time = 0xF60B;
    public const ushort GP_F_HF2 = 0xF60C;
    public const ushort GP_F_HF2_Time = 0xF60D;
    public const ushort GP_F_LF1 = 0xF60E;
    public const ushort GP_F_LF1_Time = 0xF60F;
    public const ushort GP_F_LF2 = 0xF610;
    public const ushort GP_F_LF2_Time = 0xF611;
    public const ushort GP_V_Reconnect = 0xF612;
    public const ushort GP_F_Reconnect = 0xF613;
    public const ushort GP_Reconnect_Time = 0xF614;


    public static Dictionary<ushort, SunspecDefinition> SunspecDefinitions = new()
    {
        { C_Manufacturer, new SunspecDefinition { Name = nameof(C_Manufacturer), Address = C_Manufacturer, Size = 16, Type = typeof(String32), Description = "Value Registered with SunSpec = \"SolarEdge\"" } },
        { C_Model, new SunspecDefinition { Name = nameof(C_Model), Address = C_Model, Size = 16, Type = typeof(String32), Description = "Is set to the appropriate inverter model, e.g. SE5000" } },
        { C_Version, new SunspecDefinition { Name = nameof(C_Version), Address = C_Version, Size = 8, Type = typeof(String16), Description = "Contains the CPU software version with leading zeroes, e.g. 0002.0611" } },
        { C_SerialNumber, new SunspecDefinition { Name = nameof(C_SerialNumber), Address = C_SerialNumber, Size = 16, Type = typeof(String32), Description = "Contains the inverter serial number" } },
        { C_DeviceAddress, new SunspecDefinition { Name = nameof(C_DeviceAddress), Address = C_DeviceAddress, Size = 1, Type = typeof(Types.UInt16), Description = "Is the device MODBUS ID" } },

        { C_SunSpec_DID, new SunspecDefinition { Name = nameof(C_SunSpec_DID), Address = C_SunSpec_DID, Size = 1, Type = typeof(Types.UInt16), Description = "101 = single phase, 102 = split phase, 103 = three phase" } },
        { C_SunSpec_Length, new SunspecDefinition { Name = nameof(C_SunSpec_Length), Address = C_SunSpec_Length, Size = 1, Type = typeof(Types.UInt16), Units = "Registers", Description = "50 = Length of model block" } },
        { I_AC_Current, new SunspecDefinition { Name = nameof(I_AC_Current), Address = I_AC_Current, Size = 1, Type = typeof(Types.UInt16), Units = "Amps", Description = "AC Total Current value", ScaleFactorAddress = I_AC_Current_SF } },
        { I_AC_CurrentA, new SunspecDefinition { Name = nameof(I_AC_CurrentA), Address = I_AC_CurrentA, Size = 1, Type = typeof(Types.UInt16), Units = "Amps", Description = "AC Phase A Total Current value", ScaleFactorAddress = I_AC_Current_SF } },
        { I_AC_CurrentB, new SunspecDefinition { Name = nameof(I_AC_CurrentB), Address = I_AC_CurrentB, Size = 1, Type = typeof(Types.UInt16), Units = "Amps", Description = "AC Phase B Total Current value", ScaleFactorAddress = I_AC_Current_SF } },
        { I_AC_CurrentC, new SunspecDefinition { Name = nameof(I_AC_CurrentC), Address = I_AC_CurrentC, Size = 1, Type = typeof(Types.UInt16), Units = "Amps", Description = "AC Phase C Total Current value", ScaleFactorAddress = I_AC_Current_SF } },
        { I_AC_Current_SF, new SunspecDefinition { Name = nameof(I_AC_Current_SF), Address = I_AC_Current_SF, Size = 1, Type = typeof(Types.Int16), Description = "AC Current scale factor" } },
        { I_AC_VoltageAB, new SunspecDefinition { Name = nameof(I_AC_VoltageAB), Address = I_AC_VoltageAB, Size = 1, Type = typeof(Types.UInt16), Units = "Volts", Description = "AC Voltage Phase AB value", ScaleFactorAddress = I_AC_Voltage_SF } },
        { I_AC_VoltageBC, new SunspecDefinition { Name = nameof(I_AC_VoltageBC), Address = I_AC_VoltageBC, Size = 1, Type = typeof(Types.UInt16), Units = "Volts", Description = "AC Voltage Phase BC value", ScaleFactorAddress = I_AC_Voltage_SF } },
        { I_AC_VoltageCA, new SunspecDefinition { Name = nameof(I_AC_VoltageCA), Address = I_AC_VoltageCA, Size = 1, Type = typeof(Types.UInt16), Units = "Volts", Description = "AC Voltage Phase CA value", ScaleFactorAddress = I_AC_Voltage_SF } },
        { I_AC_VoltageAN, new SunspecDefinition { Name = nameof(I_AC_VoltageAN), Address = I_AC_VoltageAN, Size = 1, Type = typeof(Types.UInt16), Units = "Volts", Description = "AC Voltage Phase A to N value", ScaleFactorAddress = I_AC_Voltage_SF } },
        { I_AC_VoltageBN, new SunspecDefinition { Name = nameof(I_AC_VoltageBN), Address = I_AC_VoltageBN, Size = 1, Type = typeof(Types.UInt16), Units = "Volts", Description = "AC Voltage Phase B to N value", ScaleFactorAddress = I_AC_Voltage_SF } },
        { I_AC_VoltageCN, new SunspecDefinition { Name = nameof(I_AC_VoltageCN), Address = I_AC_VoltageCN, Size = 1, Type = typeof(Types.UInt16), Units = "Volts", Description = "AC Voltage Phase C to N value", ScaleFactorAddress = I_AC_Voltage_SF } },
        { I_AC_Voltage_SF, new SunspecDefinition { Name = nameof(I_AC_Voltage_SF), Address = I_AC_Voltage_SF, Size = 1, Type = typeof(Types.Int16), Description = "AC Voltage scale factor" } },
        { I_AC_Power, new SunspecDefinition { Name = nameof(I_AC_Power), Address = I_AC_Power, Size = 1, Type = typeof(Types.Int16), Units = "Watts", Description = "AC Power value", ScaleFactorAddress = I_AC_Power_SF } },
        { I_AC_Power_SF, new SunspecDefinition { Name = nameof(I_AC_Power_SF), Address = I_AC_Power_SF, Size = 1, Type = typeof(Types.Int16), Description = "AC Power scale factor" } },
        { I_AC_Frequency, new SunspecDefinition { Name = nameof(I_AC_Frequency), Address = I_AC_Frequency, Size = 1, Type = typeof(Types.UInt16), Units = "Hertz", Description = "AC Frequency value", ScaleFactorAddress = I_AC_Frequency_SF } },
        { I_AC_Frequency_SF, new SunspecDefinition { Name = nameof(I_AC_Frequency_SF), Address = I_AC_Frequency_SF, Size = 1, Type = typeof(Types.Int16), Description = "AC Frequency scale factor" } },
        { I_AC_VA, new SunspecDefinition { Name = nameof(I_AC_VA), Address = I_AC_VA, Size = 1, Type = typeof(Types.Int16), Units = "VA", Description = "Apparent Power", ScaleFactorAddress = I_AC_VA_SF } },
        { I_AC_VA_SF, new SunspecDefinition { Name = nameof(I_AC_VA_SF), Address = I_AC_VA_SF, Size = 1, Type = typeof(Types.Int16), Description = "Apparent Power scale factor" } },
        { I_AC_VAR, new SunspecDefinition { Name = nameof(I_AC_VAR), Address = I_AC_VAR, Size = 1, Type = typeof(Types.Int16), Units = "VAR", Description = "Reactive Power", ScaleFactorAddress = I_AC_VAR_SF } },
        { I_AC_VAR_SF, new SunspecDefinition { Name = nameof(I_AC_VAR_SF), Address = I_AC_VAR_SF, Size = 1, Type = typeof(Types.Int16), Description = "Reactive Power scale factor" } },
        { I_AC_PF, new SunspecDefinition { Name = nameof(I_AC_PF), Address = I_AC_PF, Size = 1, Type = typeof(Types.Int16), Units = "%", Description = "Power Factor", ScaleFactorAddress = I_AC_PF_SF } },
        { I_AC_PF_SF, new SunspecDefinition { Name = nameof(I_AC_PF_SF), Address = I_AC_PF_SF, Size = 1, Type = typeof(Types.Int16), Description = "Power Factor scale factor" } },
        { I_AC_Energy_WH, new SunspecDefinition { Name = nameof(I_AC_Energy_WH), Address = I_AC_Energy_WH, Size = 2, Type = typeof(Acc32), Units = "Wh", Description = "AC Lifetime Energy production", ScaleFactorAddress = I_AC_Energy_WH_SF } },
        { I_AC_Energy_WH_SF, new SunspecDefinition { Name = nameof(I_AC_Energy_WH_SF), Address = I_AC_Energy_WH_SF, Size = 1, Type = typeof(Types.Int16), Description = "AC Lifetime Energy production scale factor" } },
        { I_DC_Current, new SunspecDefinition { Name = nameof(I_DC_Current), Address = I_DC_Current, Size = 1, Type = typeof(Types.UInt16), Units = "Amps", Description = "DC Current value", ScaleFactorAddress = I_DC_Current_SF } },
        { I_DC_Current_SF, new SunspecDefinition { Name = nameof(I_DC_Current_SF), Address = I_DC_Current_SF, Size = 1, Type = typeof(Types.Int16), Description = "DC Current scale factor" } },
        { I_DC_Voltage, new SunspecDefinition { Name = nameof(I_DC_Voltage), Address = I_DC_Voltage, Size = 1, Type = typeof(Types.UInt16), Units = "Volts", Description = "DC Voltage value", ScaleFactorAddress = I_DC_Voltage_SF } },
        { I_DC_Voltage_SF, new SunspecDefinition { Name = nameof(I_DC_Voltage_SF), Address = I_DC_Voltage_SF, Size = 1, Type = typeof(Types.Int16), Description = "DC Voltage scale factor" } },
        { I_DC_Power, new SunspecDefinition { Name = nameof(I_DC_Power), Address = I_DC_Power, Size = 1, Type = typeof(Types.Int16), Units = "Watts", Description = "DC Power value", ScaleFactorAddress = I_DC_Power_SF } },
        { I_DC_Power_SF, new SunspecDefinition { Name = nameof(I_DC_Power_SF), Address = I_DC_Power_SF, Size = 1, Type = typeof(Types.Int16), Description = "DC Power scale factor" } },
        { I_Temp_Sink, new SunspecDefinition { Name = nameof(I_Temp_Sink), Address = I_Temp_Sink, Size = 1, Type = typeof(Types.Int16), Units = "°C", Description = "Heat Sink Temperature", ScaleFactorAddress = I_Temp_SF } },
        { I_Temp_SF, new SunspecDefinition { Name = nameof(I_Temp_SF), Address = I_Temp_SF, Size = 1, Type = typeof(Types.Int16), Description = "Heat Sink Temperature scale factor" } },
        { I_Status, new SunspecDefinition { Name = nameof(I_Status), Address = I_Status, Size = 1, Type = typeof(Types.UInt16), Description = "Operating State" } },
        { I_Status_Vendor, new SunspecDefinition { Name = nameof(I_Status_Vendor), Address = I_Status_Vendor, Size = 1, Type = typeof(Types.UInt16), Description = "Vendor-defined operating state and error codes. For error description, meaning and troubleshooting, refer to the SolarEdge Installation Guide" } },

        { M1_AC_Power, new SunspecDefinition { Name = nameof(M1_AC_Power), Address = M1_AC_Power, Size = 1, Type = typeof(Types.Int16), Description = "Total Real Power (sum of active phases)", ScaleFactorAddress = M1_AC_Power_SF } },
        { M1_AC_Power_SF, new SunspecDefinition { Name = nameof(M1_AC_Power_SF), Address = M1_AC_Power_SF, Size = 1, Type = typeof(Types.Int16), Description = "AC Real Power Scale Factor" } },

        { ExportControlMode, new SunspecDefinition { Name = nameof(ExportControlMode), Address = ExportControlMode, Size = 1, Type = typeof(Types.UInt16), Description = "(0..11)" } },
        { ExportControlLimitMode, new SunspecDefinition { Name = nameof(ExportControlLimitMode), Address = ExportControlLimitMode, Size = 1, Type = typeof(Types.UInt16), Description = "(0..1)" } },
        { ExportControlSiteLimit, new SunspecDefinition { Name = nameof(ExportControlSiteLimit), Address = ExportControlSiteLimit, Size = 2, Type = typeof(Types.Float32), Description = "The site limit power in watts" } },
        { ExternalProductionMaxPower, new SunspecDefinition { Name = nameof(ExternalProductionMaxPower), Address = ExternalProductionMaxPower, Size = 2, Type = typeof(Types.Float32), Description = "The maximum power in watts of the external non-SolarEdge production for correct fallback calculation" } },

        { AdvancedPwrControlEn, new SunspecDefinition { Name = nameof(AdvancedPwrControlEn), Address = AdvancedPwrControlEn, Size = 2, Type = typeof(Types.UInt32), Description = "(0..1)" } },
        { ReactivePwrConfig, new SunspecDefinition { Name = nameof(ReactivePwrConfig), Address = ReactivePwrConfig, Size = 2, Type = typeof(Types.UInt32), Description = "(0..4)" } },
        
        { Storage_Control_Mode, new SunspecDefinition { Name = nameof(Storage_Control_Mode), Address = Storage_Control_Mode, Size = 1, Type = typeof(Types.UInt16), Description = "Storage Control Mode is used to set the StorEdge system operating mode (0..4)" } },
        { Storage_AC_Charge_Policy, new SunspecDefinition { Name = nameof(Storage_AC_Charge_Policy), Address = Storage_AC_Charge_Policy, Size = 1, Type = typeof(Types.UInt16), Description = "Storage AC Charge Policy is used to enable charging for AC and the limit of yearly AC charge (if applicable) (0..3)" } },
        { Storage_AC_Charge_Limit, new SunspecDefinition { Name = nameof(Storage_AC_Charge_Limit), Address = Storage_AC_Charge_Limit, Size = 2, Type = typeof(Types.Float32), Description = "Storage AC Charge Limit is used to set the AC charge limit according to the policy set in the previous register. Either fixed in kWh or percentage is set (e.g. 100KWh or 70%). Relevant only for Storage AC Charge Policy = 2 or 3." } },
        { Storage_Backup_Reserved_Setting, new SunspecDefinition { Name = nameof(Storage_Backup_Reserved_Setting), Address = Storage_Backup_Reserved_Setting, Size = 2, Type = typeof(Types.Float32), Description = "Storage Backup Reserved Setting sets the percentage of reserved battery SOE to be used for backup purposes. Relevant only for inverters with backup functionality." } },
        { Storage_Charge_Discharge_Default_Mode, new SunspecDefinition { Name = nameof(Storage_Charge_Discharge_Default_Mode), Address = Storage_Charge_Discharge_Default_Mode, Size = 1, Type = typeof(Types.UInt16), Description = "Storage Charge/Discharge default Mode sets the default mode of operation when Remote Control Command Timeout has expired. (0..7)" } },
        { Remote_Control_Command_Timeout, new SunspecDefinition { Name = nameof(Remote_Control_Command_Timeout), Address = Remote_Control_Command_Timeout, Size = 2, Type = typeof(Types.UInt32), Description = "Remote Control Command Timeout sets the operating timeframe for the charge/discharge command sets in Remote Control Command Mode register. When expired, it reverts to the default mode defined in Storage Charge/Discharge default Mode register." } },
        { Remote_Control_Command_Mode, new SunspecDefinition { Name = nameof(Remote_Control_Command_Mode), Address = Remote_Control_Command_Mode, Size = 1, Type = typeof(Types.UInt16), Description = "Remote Control Command Mode sets the operating mode during the defined time frame according to the selected Storage Charge/Discharge Mode (see Storage Charge/Discharge default Mode above for the different modes)" } },
        { Remote_Control_Charge_Limit, new SunspecDefinition { Name = nameof(Remote_Control_Charge_Limit), Address = Remote_Control_Charge_Limit, Size = 2, Type = typeof(Types.Float32), Description = "Remote Control Charge Limit sets the maximum charge limit. The default is the maximum battery charge power." } },
        { Remote_Control_Command_Discharge_Limit, new SunspecDefinition { Name = nameof(Remote_Control_Command_Discharge_Limit), Address = Remote_Control_Command_Discharge_Limit, Size = 2, Type = typeof(Types.Float32), Description = "Remote Control Charge Limit sets the maximum discharge limit. The default is the maximum battery discharge power." } },

        { Battery_1_Manufacturer_Name, new SunspecDefinition { Name = nameof(Battery_1_Manufacturer_Name), Address = Battery_1_Manufacturer_Name, Size = 16, Type = typeof(String32), Description = "Battery 1 Manufacturer Name" } },
        { Battery_1_Model, new SunspecDefinition { Name = nameof(Battery_1_Model), Address = Battery_1_Model, Size = 16, Type = typeof(String32), Description = "Battery 1 Model" } },
        { Battery_1_Firmware_Version, new SunspecDefinition { Name = nameof(Battery_1_Firmware_Version), Address = Battery_1_Firmware_Version, Size = 16, Type = typeof(String32), Description = "Battery 1 Firmware Version" } },
        { Battery_1_Serial_Number, new SunspecDefinition { Name = nameof(Battery_1_Serial_Number), Address = Battery_1_Serial_Number, Size = 16, Type = typeof(String32), Description = "Battery 1 Serial Number" } },
        { Battery_1_Device_ID, new SunspecDefinition { Name = nameof(Battery_1_Device_ID), Address = Battery_1_Device_ID, Size = 1, Type = typeof(Types.UInt16), Description = "Battery 1 Device ID" } },
        { Battery_1_Rated_Energy, new SunspecDefinition { Name = nameof(Battery_1_Rated_Energy), Address = Battery_1_Rated_Energy, Size = 2, Type = typeof(Float32), Units = "Wh", Description = "Battery 1 Rated Energy" } },
        { Battery_1_Max_Charge_Continues_Power, new SunspecDefinition { Name = nameof(Battery_1_Max_Charge_Continues_Power), Address = Battery_1_Max_Charge_Continues_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 1 Max Charge Continues Power" } },
        { Battery_1_Max_Discharge_Continues_Power, new SunspecDefinition { Name = nameof(Battery_1_Max_Discharge_Continues_Power), Address = Battery_1_Max_Discharge_Continues_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 1 Max Discharge Continues Power" } },
        { Battery_1_Max_Charge_Peak_Power, new SunspecDefinition { Name = nameof(Battery_1_Max_Charge_Peak_Power), Address = Battery_1_Max_Charge_Peak_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 1 Max Charge Peak Power" } },
        { Battery_1_Max_Discharge_Peak_Power, new SunspecDefinition { Name = nameof(Battery_1_Max_Discharge_Peak_Power), Address = Battery_1_Max_Discharge_Peak_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 1 Max Discharge Peak Power" } },
        { Battery_1_Average_Temperature, new SunspecDefinition { Name = nameof(Battery_1_Average_Temperature), Address = Battery_1_Average_Temperature, Size = 2, Type = typeof(Float32), Units = "°C", Description = "Battery 1 Average Temperature" } },
        { Battery_1_Max_Temperature, new SunspecDefinition { Name = nameof(Battery_1_Max_Temperature), Address = Battery_1_Max_Temperature, Size = 2, Type = typeof(Float32), Units = "°C", Description = "Battery 1 Max Temperature" } },
        { Battery_1_Instantaneous_Voltage, new SunspecDefinition { Name = nameof(Battery_1_Instantaneous_Voltage), Address = Battery_1_Instantaneous_Voltage, Size = 2, Type = typeof(Float32), Units = "Volts", Description = "Battery 1 Instantaneous Voltage" } },
        { Battery_1_Instantaneous_Current, new SunspecDefinition { Name = nameof(Battery_1_Instantaneous_Current), Address = Battery_1_Instantaneous_Current, Size = 2, Type = typeof(Float32), Units = "Amps", Description = "Battery 1 Instantaneous Current" } },
        { Battery_1_Instantaneous_Power, new SunspecDefinition { Name = nameof(Battery_1_Instantaneous_Power), Address = Battery_1_Instantaneous_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 1 Instantaneous Power" } },
        { Battery_1_Lifetime_Export_Energy_Counter, new SunspecDefinition { Name = nameof(Battery_1_Lifetime_Export_Energy_Counter), Address = Battery_1_Lifetime_Export_Energy_Counter, Size = 4, Type = typeof(Types.UInt64), Units = "Wh", Description = "Battery 1 Lifetime Export Energy Counter" } },
        { Battery_1_Lifetime_Import_Energy_Counter, new SunspecDefinition { Name = nameof(Battery_1_Lifetime_Import_Energy_Counter), Address = Battery_1_Lifetime_Import_Energy_Counter, Size = 4, Type = typeof(Types.UInt64), Units = "Wh", Description = "Battery 1 Lifetime Import Energy Counter" } },
        { Battery_1_Max_Energy, new SunspecDefinition { Name = nameof(Battery_1_Max_Energy), Address = Battery_1_Max_Energy, Size = 2, Type = typeof(Float32), Units = "Wh", Description = "Battery 1 Max Energy" } },
        { Battery_1_Available_Energy, new SunspecDefinition { Name = nameof(Battery_1_Available_Energy), Address = Battery_1_Available_Energy, Size = 2, Type = typeof(Float32), Units = "Wh", Description = "Battery 1 Available Energy" } },
        { Battery_1_State_of_Health, new SunspecDefinition { Name = nameof(Battery_1_State_of_Health), Address = Battery_1_State_of_Health, Size = 2, Type = typeof(Float32), Units = "%", Description = "Battery 1 State of Health (SOH)" } },
        { Battery_1_State_of_Energy, new SunspecDefinition { Name = nameof(Battery_1_State_of_Energy), Address = Battery_1_State_of_Energy, Size = 2, Type = typeof(Float32), Units = "%", Description = "Battery 1 State of Energy (SOE)" } },
        { Battery_1_Status, new SunspecDefinition { Name = nameof(Battery_1_Status), Address = Battery_1_Status, Size = 2, Type = typeof(Types.UInt32), Description = "Battery 1 Status" } },
        { Battery_1_Status_Internal, new SunspecDefinition { Name = nameof(Battery_1_Status_Internal), Address = Battery_1_Status_Internal, Size = 2, Type = typeof(Types.UInt32), Description = "Battery 1 Status Internal" } },

        { Battery_2_Manufacturer_Name, new SunspecDefinition { Name = nameof(Battery_2_Manufacturer_Name), Address = Battery_2_Manufacturer_Name, Size = 16, Type = typeof(String32), Description = "Battery 2 Manufacturer Name" } },
        { Battery_2_Model, new SunspecDefinition { Name = nameof(Battery_2_Model), Address = Battery_2_Model, Size = 16, Type = typeof(String32), Description = "Battery 2 Model" } },
        { Battery_2_Firmware_Version, new SunspecDefinition { Name = nameof(Battery_2_Firmware_Version), Address = Battery_2_Firmware_Version, Size = 16, Type = typeof(String32), Description = "Battery 2 Firmware Version" } },
        { Battery_2_Serial_Number, new SunspecDefinition { Name = nameof(Battery_2_Serial_Number), Address = Battery_2_Serial_Number, Size = 16, Type = typeof(String32), Description = "Battery 2 Serial Number" } },
        { Battery_2_Device_ID, new SunspecDefinition { Name = nameof(Battery_2_Device_ID), Address = Battery_2_Device_ID, Size = 1, Type = typeof(Types.UInt16), Description = "Battery 2 Device ID" } },
        { Battery_2_Rated_Energy, new SunspecDefinition { Name = nameof(Battery_2_Rated_Energy), Address = Battery_2_Rated_Energy, Size = 2, Type = typeof(Float32), Units = "Wh", Description = "Battery 2 Rated Energy" } },
        { Battery_2_Max_Charge_Continues_Power, new SunspecDefinition { Name = nameof(Battery_2_Max_Charge_Continues_Power), Address = Battery_2_Max_Charge_Continues_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 2 Max Charge Continues Power" } },
        { Battery_2_Max_Discharge_Continues_Power, new SunspecDefinition { Name = nameof(Battery_2_Max_Discharge_Continues_Power), Address = Battery_2_Max_Discharge_Continues_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 2 Max Discharge Continues Power" } },
        { Battery_2_Max_Charge_Peak_Power, new SunspecDefinition { Name = nameof(Battery_2_Max_Charge_Peak_Power), Address = Battery_2_Max_Charge_Peak_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 2 Max Charge Peak Power" } },
        { Battery_2_Max_Discharge_Peak_Power, new SunspecDefinition { Name = nameof(Battery_2_Max_Discharge_Peak_Power), Address = Battery_2_Max_Discharge_Peak_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 2 Max Discharge Peak Power" } },
        { Battery_2_Average_Temperature, new SunspecDefinition { Name = nameof(Battery_2_Average_Temperature), Address = Battery_2_Average_Temperature, Size = 2, Type = typeof(Float32), Units = "°C", Description = "Battery 2 Average Temperature" } },
        { Battery_2_Max_Temperature, new SunspecDefinition { Name = nameof(Battery_2_Max_Temperature), Address = Battery_2_Max_Temperature, Size = 2, Type = typeof(Float32), Units = "°C", Description = "Battery 2 Max Temperature" } },
        { Battery_2_Instantaneous_Voltage, new SunspecDefinition { Name = nameof(Battery_2_Instantaneous_Voltage), Address = Battery_2_Instantaneous_Voltage, Size = 2, Type = typeof(Float32), Units = "Volts", Description = "Battery 2 Instantaneous Voltage" } },
        { Battery_2_Instantaneous_Current, new SunspecDefinition { Name = nameof(Battery_2_Instantaneous_Current), Address = Battery_2_Instantaneous_Current, Size = 2, Type = typeof(Float32), Units = "Amps", Description = "Battery 2 Instantaneous Current" } },
        { Battery_2_Instantaneous_Power, new SunspecDefinition { Name = nameof(Battery_2_Instantaneous_Power), Address = Battery_2_Instantaneous_Power, Size = 2, Type = typeof(Float32), Units = "Watts", Description = "Battery 2 Instantaneous Power" } },
        { Battery_2_Lifetime_Export_Energy_Counter, new SunspecDefinition { Name = nameof(Battery_2_Lifetime_Export_Energy_Counter), Address = Battery_2_Lifetime_Export_Energy_Counter, Size = 4, Type = typeof(Types.UInt64), Units = "Wh", Description = "Battery 2 Lifetime Export Energy Counter" } },
        { Battery_2_Lifetime_Import_Energy_Counter, new SunspecDefinition { Name = nameof(Battery_2_Lifetime_Import_Energy_Counter), Address = Battery_2_Lifetime_Import_Energy_Counter, Size = 4, Type = typeof(Types.UInt64), Units = "Wh", Description = "Battery 2 Lifetime Import Energy Counter" } },
        { Battery_2_Max_Energy, new SunspecDefinition { Name = nameof(Battery_2_Max_Energy), Address = Battery_2_Max_Energy, Size = 2, Type = typeof(Float32), Units = "Wh", Description = "Battery 2 Max Energy" } },
        { Battery_2_Available_Energy, new SunspecDefinition { Name = nameof(Battery_2_Available_Energy), Address = Battery_2_Available_Energy, Size = 2, Type = typeof(Float32), Units = "Wh", Description = "Battery 2 Available Energy" } },
        { Battery_2_State_of_Health, new SunspecDefinition { Name = nameof(Battery_2_State_of_Health), Address = Battery_2_State_of_Health, Size = 2, Type = typeof(Float32), Units = "%", Description = "Battery 2 State of Health (SOH)" } },
        { Battery_2_State_of_Energy, new SunspecDefinition { Name = nameof(Battery_2_State_of_Energy), Address = Battery_2_State_of_Energy, Size = 2, Type = typeof(Float32), Units = "%", Description = "Battery 2 State of Energy (SOE)" } },
        { Battery_2_Status, new SunspecDefinition { Name = nameof(Battery_2_Status), Address = Battery_2_Status, Size = 2, Type = typeof(Types.UInt32), Description = "Battery 2 Status" } },
        { Battery_2_Status_Internal, new SunspecDefinition { Name = nameof(Battery_2_Status_Internal), Address = Battery_2_Status_Internal, Size = 2, Type = typeof(Types.UInt32), Description = "Battery 2 Status Internal" } },

        // Common Block header
        { SunSpec_ID, new SunspecDefinition { Name = nameof(SunSpec_ID), Address = SunSpec_ID, Size = 2, Type = typeof(Types.UInt32), Description = "SunSpec magic identifier (0x53756e53 = 'SunS')" } },
        { Common_SunSpec_DID, new SunspecDefinition { Name = nameof(Common_SunSpec_DID), Address = Common_SunSpec_DID, Size = 1, Type = typeof(Types.UInt16), Description = "Common model block identifier (1)" } },
        { Common_SunSpec_Length, new SunspecDefinition { Name = nameof(Common_SunSpec_Length), Address = Common_SunSpec_Length, Size = 1, Type = typeof(Types.UInt16), Units = "Registers", Description = "Length of common model block (65)" } },

        // Inverter – additional temperature registers
        { I_Temp_Amb, new SunspecDefinition { Name = nameof(I_Temp_Amb), Address = I_Temp_Amb, Size = 1, Type = typeof(Types.Int16), Units = "°C", Description = "Ambient temperature", ScaleFactorAddress = I_Temp_SF } },
        { I_Temp_Module, new SunspecDefinition { Name = nameof(I_Temp_Module), Address = I_Temp_Module, Size = 1, Type = typeof(Types.Int16), Units = "°C", Description = "Module temperature", ScaleFactorAddress = I_Temp_SF } },

        // Inverter – global and vendor event flags
        { I_Event_1, new SunspecDefinition { Name = nameof(I_Event_1), Address = I_Event_1, Size = 2, Type = typeof(Types.UInt32), Description = "Global event flags bitmask (see Section 5 of SunSpec spec)" } },
        { I_Event_1_Vendor, new SunspecDefinition { Name = nameof(I_Event_1_Vendor), Address = I_Event_1_Vendor, Size = 2, Type = typeof(Types.UInt32), Description = "Vendor-defined event flags 1" } },
        { I_Event_2_Vendor, new SunspecDefinition { Name = nameof(I_Event_2_Vendor), Address = I_Event_2_Vendor, Size = 2, Type = typeof(Types.UInt32), Description = "Vendor-defined event flags 2" } },
        { I_Event_3_Vendor, new SunspecDefinition { Name = nameof(I_Event_3_Vendor), Address = I_Event_3_Vendor, Size = 2, Type = typeof(Types.UInt32), Description = "Vendor-defined event flags 3" } },
        { I_Event_4_Vendor, new SunspecDefinition { Name = nameof(I_Event_4_Vendor), Address = I_Event_4_Vendor, Size = 2, Type = typeof(Types.UInt32), Description = "Vendor-defined event flags 4" } },

        // MPPT Extension Model header
        { MPPT_DID, new SunspecDefinition { Name = nameof(MPPT_DID), Address = MPPT_DID, Size = 1, Type = typeof(Types.UInt16), Description = "Multiple MPPT extension model ID (160)" } },
        { MPPT_Length, new SunspecDefinition { Name = nameof(MPPT_Length), Address = MPPT_Length, Size = 1, Type = typeof(Types.UInt16), Units = "Registers", Description = "Length of MPPT model block" } },
        { MPPT_DCA_SF, new SunspecDefinition { Name = nameof(MPPT_DCA_SF), Address = MPPT_DCA_SF, Size = 1, Type = typeof(Types.Int16), Description = "DC current scale factor" } },
        { MPPT_DCV_SF, new SunspecDefinition { Name = nameof(MPPT_DCV_SF), Address = MPPT_DCV_SF, Size = 1, Type = typeof(Types.Int16), Description = "DC voltage scale factor" } },
        { MPPT_DCW_SF, new SunspecDefinition { Name = nameof(MPPT_DCW_SF), Address = MPPT_DCW_SF, Size = 1, Type = typeof(Types.Int16), Description = "DC power scale factor" } },
        { MPPT_DCWH_SF, new SunspecDefinition { Name = nameof(MPPT_DCWH_SF), Address = MPPT_DCWH_SF, Size = 1, Type = typeof(Types.Int16), Description = "DC energy scale factor" } },
        { MPPT_Evt, new SunspecDefinition { Name = nameof(MPPT_Evt), Address = MPPT_Evt, Size = 2, Type = typeof(Types.UInt32), Description = "Global MPPT event flags" } },
        { MPPT_N, new SunspecDefinition { Name = nameof(MPPT_N), Address = MPPT_N, Size = 1, Type = typeof(Types.UInt16), Description = "Number of DC input modules" } },
        { MPPT_TmsPer, new SunspecDefinition { Name = nameof(MPPT_TmsPer), Address = MPPT_TmsPer, Size = 1, Type = typeof(Types.UInt16), Units = "s", Description = "Timestamp period" } },

        // MPPT Synergy Unit 0
        { MPPT_0_ID, new SunspecDefinition { Name = nameof(MPPT_0_ID), Address = MPPT_0_ID, Size = 1, Type = typeof(Types.UInt16), Description = "Synergy unit 0 input ID" } },
        { MPPT_0_IDStr, new SunspecDefinition { Name = nameof(MPPT_0_IDStr), Address = MPPT_0_IDStr, Size = 8, Type = typeof(String16), Description = "Synergy unit 0 input ID string" } },
        { MPPT_0_DCA, new SunspecDefinition { Name = nameof(MPPT_0_DCA), Address = MPPT_0_DCA, Size = 1, Type = typeof(Types.UInt16), Units = "A", Description = "Synergy unit 0 DC input current", ScaleFactorAddress = MPPT_DCA_SF } },
        { MPPT_0_DCV, new SunspecDefinition { Name = nameof(MPPT_0_DCV), Address = MPPT_0_DCV, Size = 1, Type = typeof(Types.UInt16), Units = "V", Description = "Synergy unit 0 DC input voltage", ScaleFactorAddress = MPPT_DCV_SF } },
        { MPPT_0_DCW, new SunspecDefinition { Name = nameof(MPPT_0_DCW), Address = MPPT_0_DCW, Size = 1, Type = typeof(Types.UInt16), Units = "W", Description = "Synergy unit 0 DC input power", ScaleFactorAddress = MPPT_DCW_SF } },
        { MPPT_0_DCWH, new SunspecDefinition { Name = nameof(MPPT_0_DCWH), Address = MPPT_0_DCWH, Size = 2, Type = typeof(Types.UInt32), Units = "Wh", Description = "Synergy unit 0 DC lifetime energy", ScaleFactorAddress = MPPT_DCWH_SF } },
        { MPPT_0_Tms, new SunspecDefinition { Name = nameof(MPPT_0_Tms), Address = MPPT_0_Tms, Size = 2, Type = typeof(Types.UInt32), Units = "s", Description = "Synergy unit 0 timestamp of last event" } },
        { MPPT_0_Tmp, new SunspecDefinition { Name = nameof(MPPT_0_Tmp), Address = MPPT_0_Tmp, Size = 1, Type = typeof(Types.Int16), Units = "°C", Description = "Synergy unit 0 temperature" } },
        { MPPT_0_DCSt, new SunspecDefinition { Name = nameof(MPPT_0_DCSt), Address = MPPT_0_DCSt, Size = 1, Type = typeof(Types.UInt16), Description = "Synergy unit 0 DC input status" } },
        { MPPT_0_DCEvt, new SunspecDefinition { Name = nameof(MPPT_0_DCEvt), Address = MPPT_0_DCEvt, Size = 2, Type = typeof(Types.UInt32), Description = "Synergy unit 0 DC input event flags" } },

        // MPPT Synergy Unit 1
        { MPPT_1_ID, new SunspecDefinition { Name = nameof(MPPT_1_ID), Address = MPPT_1_ID, Size = 1, Type = typeof(Types.UInt16), Description = "Synergy unit 1 input ID" } },
        { MPPT_1_IDStr, new SunspecDefinition { Name = nameof(MPPT_1_IDStr), Address = MPPT_1_IDStr, Size = 8, Type = typeof(String16), Description = "Synergy unit 1 input ID string" } },
        { MPPT_1_DCA, new SunspecDefinition { Name = nameof(MPPT_1_DCA), Address = MPPT_1_DCA, Size = 1, Type = typeof(Types.UInt16), Units = "A", Description = "Synergy unit 1 DC input current", ScaleFactorAddress = MPPT_DCA_SF } },
        { MPPT_1_DCV, new SunspecDefinition { Name = nameof(MPPT_1_DCV), Address = MPPT_1_DCV, Size = 1, Type = typeof(Types.UInt16), Units = "V", Description = "Synergy unit 1 DC input voltage", ScaleFactorAddress = MPPT_DCV_SF } },
        { MPPT_1_DCW, new SunspecDefinition { Name = nameof(MPPT_1_DCW), Address = MPPT_1_DCW, Size = 1, Type = typeof(Types.UInt16), Units = "W", Description = "Synergy unit 1 DC input power", ScaleFactorAddress = MPPT_DCW_SF } },
        { MPPT_1_DCWH, new SunspecDefinition { Name = nameof(MPPT_1_DCWH), Address = MPPT_1_DCWH, Size = 2, Type = typeof(Types.UInt32), Units = "Wh", Description = "Synergy unit 1 DC lifetime energy", ScaleFactorAddress = MPPT_DCWH_SF } },
        { MPPT_1_Tms, new SunspecDefinition { Name = nameof(MPPT_1_Tms), Address = MPPT_1_Tms, Size = 2, Type = typeof(Types.UInt32), Units = "s", Description = "Synergy unit 1 timestamp of last event" } },
        { MPPT_1_Tmp, new SunspecDefinition { Name = nameof(MPPT_1_Tmp), Address = MPPT_1_Tmp, Size = 1, Type = typeof(Types.Int16), Units = "°C", Description = "Synergy unit 1 temperature" } },
        { MPPT_1_DCSt, new SunspecDefinition { Name = nameof(MPPT_1_DCSt), Address = MPPT_1_DCSt, Size = 1, Type = typeof(Types.UInt16), Description = "Synergy unit 1 DC input status" } },
        { MPPT_1_DCEvt, new SunspecDefinition { Name = nameof(MPPT_1_DCEvt), Address = MPPT_1_DCEvt, Size = 2, Type = typeof(Types.UInt32), Description = "Synergy unit 1 DC input event flags" } },

        // MPPT Synergy Unit 2
        { MPPT_2_ID, new SunspecDefinition { Name = nameof(MPPT_2_ID), Address = MPPT_2_ID, Size = 1, Type = typeof(Types.UInt16), Description = "Synergy unit 2 input ID" } },
        { MPPT_2_IDStr, new SunspecDefinition { Name = nameof(MPPT_2_IDStr), Address = MPPT_2_IDStr, Size = 8, Type = typeof(String16), Description = "Synergy unit 2 input ID string" } },
        { MPPT_2_DCA, new SunspecDefinition { Name = nameof(MPPT_2_DCA), Address = MPPT_2_DCA, Size = 1, Type = typeof(Types.UInt16), Units = "A", Description = "Synergy unit 2 DC input current", ScaleFactorAddress = MPPT_DCA_SF } },
        { MPPT_2_DCV, new SunspecDefinition { Name = nameof(MPPT_2_DCV), Address = MPPT_2_DCV, Size = 1, Type = typeof(Types.UInt16), Units = "V", Description = "Synergy unit 2 DC input voltage", ScaleFactorAddress = MPPT_DCV_SF } },
        { MPPT_2_DCW, new SunspecDefinition { Name = nameof(MPPT_2_DCW), Address = MPPT_2_DCW, Size = 1, Type = typeof(Types.UInt16), Units = "W", Description = "Synergy unit 2 DC input power", ScaleFactorAddress = MPPT_DCW_SF } },
        { MPPT_2_DCWH, new SunspecDefinition { Name = nameof(MPPT_2_DCWH), Address = MPPT_2_DCWH, Size = 2, Type = typeof(Types.UInt32), Units = "Wh", Description = "Synergy unit 2 DC lifetime energy", ScaleFactorAddress = MPPT_DCWH_SF } },
        { MPPT_2_Tms, new SunspecDefinition { Name = nameof(MPPT_2_Tms), Address = MPPT_2_Tms, Size = 2, Type = typeof(Types.UInt32), Units = "s", Description = "Synergy unit 2 timestamp of last event" } },
        { MPPT_2_Tmp, new SunspecDefinition { Name = nameof(MPPT_2_Tmp), Address = MPPT_2_Tmp, Size = 1, Type = typeof(Types.Int16), Units = "°C", Description = "Synergy unit 2 temperature" } },
        { MPPT_2_DCSt, new SunspecDefinition { Name = nameof(MPPT_2_DCSt), Address = MPPT_2_DCSt, Size = 1, Type = typeof(Types.UInt16), Description = "Synergy unit 2 DC input status" } },
        { MPPT_2_DCEvt, new SunspecDefinition { Name = nameof(MPPT_2_DCEvt), Address = MPPT_2_DCEvt, Size = 2, Type = typeof(Types.UInt32), Description = "Synergy unit 2 DC input event flags" } },

        // Section 9 – Global Dynamic Power Control
        { GPC_Reactive_Power_Config, new SunspecDefinition { Name = nameof(GPC_Reactive_Power_Config), Address = GPC_Reactive_Power_Config, Size = 1, Type = typeof(Types.UInt16), Description = "Reactive power mode: 0=disabled, 1=cos(phi) fixed, 2=Q fixed, 3=cos(phi)(P), 4=Q(U)" } },
        { GPC_Active_Power_Limit_Config, new SunspecDefinition { Name = nameof(GPC_Active_Power_Limit_Config), Address = GPC_Active_Power_Limit_Config, Size = 1, Type = typeof(Types.UInt16), Description = "Active power limit mode: 0=disabled, 1=% of max, 2=% of rated" } },
        { GPC_Advanced_Power_Control_En, new SunspecDefinition { Name = nameof(GPC_Advanced_Power_Control_En), Address = GPC_Advanced_Power_Control_En, Size = 1, Type = typeof(Types.UInt16), Description = "Advanced power control enable: 0=disabled, 1=enabled" } },
        { GPC_Reactive_Power_Enable, new SunspecDefinition { Name = nameof(GPC_Reactive_Power_Enable), Address = GPC_Reactive_Power_Enable, Size = 1, Type = typeof(Types.UInt16), Description = "Reactive power control enable: 0=disabled, 1=enabled" } },
        { GPC_Active_Power_Limit_Enable, new SunspecDefinition { Name = nameof(GPC_Active_Power_Limit_Enable), Address = GPC_Active_Power_Limit_Enable, Size = 1, Type = typeof(Types.UInt16), Description = "Active power limit enable: 0=disabled, 1=enabled" } },
        { GPC_Ramp_Rate_Config, new SunspecDefinition { Name = nameof(GPC_Ramp_Rate_Config), Address = GPC_Ramp_Rate_Config, Size = 1, Type = typeof(Types.UInt16), Description = "Ramp rate mode: 0=disabled, 1=percentage per minute" } },
        { GPC_Shutdown_Ramp_Rate, new SunspecDefinition { Name = nameof(GPC_Shutdown_Ramp_Rate), Address = GPC_Shutdown_Ramp_Rate, Size = 1, Type = typeof(Types.UInt16), Units = "%", Description = "Shutdown ramp rate (0–100 %)" } },
        { GPC_OverFreq_Droop_Rate, new SunspecDefinition { Name = nameof(GPC_OverFreq_Droop_Rate), Address = GPC_OverFreq_Droop_Rate, Size = 1, Type = typeof(Types.UInt16), Description = "Over-frequency droop rate" } },
        { GPC_Q_Max_Inductive, new SunspecDefinition { Name = nameof(GPC_Q_Max_Inductive), Address = GPC_Q_Max_Inductive, Size = 1, Type = typeof(Types.Int16), Units = "% Smax", Description = "Maximum inductive reactive power (% of Smax)" } },
        { GPC_Q_Max_Capacitive, new SunspecDefinition { Name = nameof(GPC_Q_Max_Capacitive), Address = GPC_Q_Max_Capacitive, Size = 1, Type = typeof(Types.Int16), Units = "% Smax", Description = "Maximum capacitive reactive power (% of Smax)" } },
        { GPC_Ramp_Rate_Default, new SunspecDefinition { Name = nameof(GPC_Ramp_Rate_Default), Address = GPC_Ramp_Rate_Default, Size = 1, Type = typeof(Types.UInt16), Units = "% / min", Description = "Default ramp rate (% per minute)" } },
        { GPC_Ramp_Rate_Ref_Com, new SunspecDefinition { Name = nameof(GPC_Ramp_Rate_Ref_Com), Address = GPC_Ramp_Rate_Ref_Com, Size = 1, Type = typeof(Types.UInt16), Units = "% / min", Description = "Ramp rate reference for command change (% per minute)" } },
        { GPC_CommTimeOut, new SunspecDefinition { Name = nameof(GPC_CommTimeOut), Address = GPC_CommTimeOut, Size = 1, Type = typeof(Types.UInt16), Units = "s", Description = "Communication timeout in seconds (0=disabled)" } },
        { GPC_CommTimeOutVal, new SunspecDefinition { Name = nameof(GPC_CommTimeOutVal), Address = GPC_CommTimeOutVal, Size = 1, Type = typeof(Types.UInt16), Units = "%", Description = "Power limit applied on communication timeout (% of max)" } },
        { GPC_CosPhi, new SunspecDefinition { Name = nameof(GPC_CosPhi), Address = GPC_CosPhi, Size = 1, Type = typeof(Types.Int16), Description = "cos(phi) setpoint ×100 (e.g. 90 = cos(phi)=0.90)" } },
        { GPC_CosPhi_Dir, new SunspecDefinition { Name = nameof(GPC_CosPhi_Dir), Address = GPC_CosPhi_Dir, Size = 1, Type = typeof(Types.UInt16), Description = "cos(phi) direction: 0=lagging, 1=leading" } },
        { GPC_Q_SetPoint_pct, new SunspecDefinition { Name = nameof(GPC_Q_SetPoint_pct), Address = GPC_Q_SetPoint_pct, Size = 1, Type = typeof(Types.Int16), Units = "% Smax", Description = "Reactive power setpoint (% of Smax, negative=capacitive)" } },
        { GPC_Active_Power_Limit, new SunspecDefinition { Name = nameof(GPC_Active_Power_Limit), Address = GPC_Active_Power_Limit, Size = 1, Type = typeof(Types.UInt16), Units = "%", Description = "Active power limit setpoint (0–100 %)" } },

        // Section 10 – Global Control Block Commit / Restore
        { PC_Commit, new SunspecDefinition { Name = nameof(PC_Commit), Address = PC_Commit, Size = 1, Type = typeof(Types.UInt16), Description = "Write 1 to commit staged power control settings; auto-clears" } },
        { PC_Restore, new SunspecDefinition { Name = nameof(PC_Restore), Address = PC_Restore, Size = 1, Type = typeof(Types.UInt16), Description = "Write 1 to restore factory defaults; auto-clears" } },

        // Section 11 – Power Control Block Reference
        { PCB_Active_Power_Limit, new SunspecDefinition { Name = nameof(PCB_Active_Power_Limit), Address = PCB_Active_Power_Limit, Size = 1, Type = typeof(Types.UInt16), Units = "%", Description = "Active power limit (0–100 % of Smax)" } },
        { PCB_Reactive_Power_Config, new SunspecDefinition { Name = nameof(PCB_Reactive_Power_Config), Address = PCB_Reactive_Power_Config, Size = 1, Type = typeof(Types.UInt16), Description = "Reactive power mode: 0=off, 1=cos-phi fixed, 2=Q fixed, 3=cos-phi(P), 4=Q(U)" } },
        { PCB_CosPhi_Dir, new SunspecDefinition { Name = nameof(PCB_CosPhi_Dir), Address = PCB_CosPhi_Dir, Size = 1, Type = typeof(Types.UInt16), Description = "cos(phi) direction: 0=lagging, 1=leading" } },
        { PCB_Q_SetPoint_pct, new SunspecDefinition { Name = nameof(PCB_Q_SetPoint_pct), Address = PCB_Q_SetPoint_pct, Size = 1, Type = typeof(Types.Int16), Units = "% Smax", Description = "Reactive power Q setpoint (% of Smax)" } },
        { PCB_Ramp_Rate_Config, new SunspecDefinition { Name = nameof(PCB_Ramp_Rate_Config), Address = PCB_Ramp_Rate_Config, Size = 1, Type = typeof(Types.UInt16), Description = "Ramp rate mode: 0=off, 1=% per min" } },
        { PCB_Ramp_Rate_Default, new SunspecDefinition { Name = nameof(PCB_Ramp_Rate_Default), Address = PCB_Ramp_Rate_Default, Size = 1, Type = typeof(Types.UInt16), Units = "% / min", Description = "Default ramp rate (% per minute)" } },
        { PCB_Ramp_Rate_Ref_Com, new SunspecDefinition { Name = nameof(PCB_Ramp_Rate_Ref_Com), Address = PCB_Ramp_Rate_Ref_Com, Size = 1, Type = typeof(Types.UInt16), Units = "% / min", Description = "Ramp rate reference for command change" } },
        { PCB_CommTimeOut, new SunspecDefinition { Name = nameof(PCB_CommTimeOut), Address = PCB_CommTimeOut, Size = 1, Type = typeof(Types.UInt16), Units = "s", Description = "Communication timeout in seconds (0=disabled)" } },
        { PCB_CommTimeOutVal, new SunspecDefinition { Name = nameof(PCB_CommTimeOutVal), Address = PCB_CommTimeOutVal, Size = 1, Type = typeof(Types.UInt16), Units = "%", Description = "Power limit value on communication timeout (% of max)" } },
        { PCB_Shutdown_Ramp_Rate, new SunspecDefinition { Name = nameof(PCB_Shutdown_Ramp_Rate), Address = PCB_Shutdown_Ramp_Rate, Size = 1, Type = typeof(Types.UInt16), Units = "%", Description = "Shutdown ramp rate (0–100 %)" } },
        { PCB_Advanced_Power_Control_En, new SunspecDefinition { Name = nameof(PCB_Advanced_Power_Control_En), Address = PCB_Advanced_Power_Control_En, Size = 1, Type = typeof(Types.UInt16), Description = "Advanced power control enable: 0=disabled, 1=enabled" } },
        { PCB_Reactive_Power_Enable, new SunspecDefinition { Name = nameof(PCB_Reactive_Power_Enable), Address = PCB_Reactive_Power_Enable, Size = 1, Type = typeof(Types.UInt16), Description = "Reactive power control enable: 0=disabled, 1=enabled" } },
        { PCB_Active_Power_Limit_Enable, new SunspecDefinition { Name = nameof(PCB_Active_Power_Limit_Enable), Address = PCB_Active_Power_Limit_Enable, Size = 1, Type = typeof(Types.UInt16), Description = "Active power limit enable: 0=disabled, 1=enabled" } },
        { PCB_OverFreq_Droop_Rate, new SunspecDefinition { Name = nameof(PCB_OverFreq_Droop_Rate), Address = PCB_OverFreq_Droop_Rate, Size = 1, Type = typeof(Types.UInt16), Description = "Over-frequency droop rate" } },
        { PCB_Q_Max_Inductive, new SunspecDefinition { Name = nameof(PCB_Q_Max_Inductive), Address = PCB_Q_Max_Inductive, Size = 1, Type = typeof(Types.Int16), Units = "% Smax", Description = "Maximum inductive reactive power (% of Smax)" } },
        { PCB_Q_Max_Capacitive, new SunspecDefinition { Name = nameof(PCB_Q_Max_Capacitive), Address = PCB_Q_Max_Capacitive, Size = 1, Type = typeof(Types.Int16), Units = "% Smax", Description = "Maximum capacitive reactive power (% of Smax)" } },
        { PCB_Active_Power_Limit_Config, new SunspecDefinition { Name = nameof(PCB_Active_Power_Limit_Config), Address = PCB_Active_Power_Limit_Config, Size = 1, Type = typeof(Types.UInt16), Description = "Active power limit mode: 0=disabled, 1=% of max, 2=% of rated" } },

        // Section 12 – Enhanced Dynamic Power Control
        { EDPC_Limit_Ctrl_Mode, new SunspecDefinition { Name = nameof(EDPC_Limit_Ctrl_Mode), Address = EDPC_Limit_Ctrl_Mode, Size = 1, Type = typeof(Types.UInt16), Description = "Limit control mode bitmask: bit0=active power limit, bit1=reactive power, bit2=cos-phi fixed, bit3=Q fixed, bit5=ramp rate" } },
        { EDPC_MaxOut_W_Pct_SF, new SunspecDefinition { Name = nameof(EDPC_MaxOut_W_Pct_SF), Address = EDPC_MaxOut_W_Pct_SF, Size = 1, Type = typeof(Types.Int16), Description = "Active power limit (MaxOut_W_Pct) scale factor" } },
        { EDPC_MaxOut_W_Pct, new SunspecDefinition { Name = nameof(EDPC_MaxOut_W_Pct), Address = EDPC_MaxOut_W_Pct, Size = 1, Type = typeof(Types.UInt16), Units = "%", Description = "Active power limit (% of rated power)", ScaleFactorAddress = EDPC_MaxOut_W_Pct_SF } },
        { EDPC_WOut_PF_Cos_Phi_SF, new SunspecDefinition { Name = nameof(EDPC_WOut_PF_Cos_Phi_SF), Address = EDPC_WOut_PF_Cos_Phi_SF, Size = 1, Type = typeof(Types.Int16), Description = "cos(phi) scale factor" } },
        { EDPC_WOut_PF_Cos_Phi, new SunspecDefinition { Name = nameof(EDPC_WOut_PF_Cos_Phi), Address = EDPC_WOut_PF_Cos_Phi, Size = 1, Type = typeof(Types.Int16), Description = "cos(phi) value", ScaleFactorAddress = EDPC_WOut_PF_Cos_Phi_SF } },
        { EDPC_VArOut_Pct_SF, new SunspecDefinition { Name = nameof(EDPC_VArOut_Pct_SF), Address = EDPC_VArOut_Pct_SF, Size = 1, Type = typeof(Types.Int16), Description = "VAr setpoint scale factor" } },
        { EDPC_VArOut_Pct, new SunspecDefinition { Name = nameof(EDPC_VArOut_Pct), Address = EDPC_VArOut_Pct, Size = 1, Type = typeof(Types.Int16), Units = "% Smax", Description = "Reactive power VAr setpoint (% of Smax)", ScaleFactorAddress = EDPC_VArOut_Pct_SF } },
        { EDPC_RmpUpTms, new SunspecDefinition { Name = nameof(EDPC_RmpUpTms), Address = EDPC_RmpUpTms, Size = 1, Type = typeof(Types.UInt16), Units = "s", Description = "Ramp-up time in seconds" } },
        { EDPC_RmpDnTms, new SunspecDefinition { Name = nameof(EDPC_RmpDnTms), Address = EDPC_RmpDnTms, Size = 1, Type = typeof(Types.UInt16), Units = "s", Description = "Ramp-down time in seconds" } },
        { EDPC_RmpUpTms_Def, new SunspecDefinition { Name = nameof(EDPC_RmpUpTms_Def), Address = EDPC_RmpUpTms_Def, Size = 1, Type = typeof(Types.UInt16), Units = "s", Description = "Default ramp-up time in seconds" } },
        { EDPC_RmpDnTms_Def, new SunspecDefinition { Name = nameof(EDPC_RmpDnTms_Def), Address = EDPC_RmpDnTms_Def, Size = 1, Type = typeof(Types.UInt16), Units = "s", Description = "Default ramp-down time in seconds" } },
        { EDPC_CommTimeOut, new SunspecDefinition { Name = nameof(EDPC_CommTimeOut), Address = EDPC_CommTimeOut, Size = 1, Type = typeof(Types.UInt16), Units = "s", Description = "Communication timeout in seconds (0=disabled)" } },
        { EDPC_CommTimeOutRestorePct, new SunspecDefinition { Name = nameof(EDPC_CommTimeOutRestorePct), Address = EDPC_CommTimeOutRestorePct, Size = 1, Type = typeof(Types.UInt16), Units = "%", Description = "Power level restored after timeout (% of max)" } },
        { EDPC_CosPhi_Dir, new SunspecDefinition { Name = nameof(EDPC_CosPhi_Dir), Address = EDPC_CosPhi_Dir, Size = 1, Type = typeof(Types.UInt16), Description = "cos(phi) direction: 0=lagging, 1=leading" } },
        { EDPC_Advanced_Power_Control_En, new SunspecDefinition { Name = nameof(EDPC_Advanced_Power_Control_En), Address = EDPC_Advanced_Power_Control_En, Size = 1, Type = typeof(Types.UInt16), Description = "Advanced power control enable: 0=off, 1=on" } },

        // Section 17 – Grid Protection Commit / Restore
        { GP_Commit, new SunspecDefinition { Name = nameof(GP_Commit), Address = GP_Commit, Size = 1, Type = typeof(Types.UInt16), Description = "Write 1 to commit grid protection settings; auto-clears" } },
        { GP_Restore, new SunspecDefinition { Name = nameof(GP_Restore), Address = GP_Restore, Size = 1, Type = typeof(Types.UInt16), Description = "Write 1 to restore factory grid protection defaults; auto-clears" } },

        // Section 18 – Grid Protection Trip Limits
        { GP_V_HV1, new SunspecDefinition { Name = nameof(GP_V_HV1), Address = GP_V_HV1, Size = 1, Type = typeof(Types.UInt16), Units = "V×10", Description = "High voltage trip threshold 1" } },
        { GP_V_HV1_Time, new SunspecDefinition { Name = nameof(GP_V_HV1_Time), Address = GP_V_HV1_Time, Size = 1, Type = typeof(Types.UInt16), Units = "ms", Description = "High voltage trip 1 time delay" } },
        { GP_V_HV2, new SunspecDefinition { Name = nameof(GP_V_HV2), Address = GP_V_HV2, Size = 1, Type = typeof(Types.UInt16), Units = "V×10", Description = "High voltage trip threshold 2" } },
        { GP_V_HV2_Time, new SunspecDefinition { Name = nameof(GP_V_HV2_Time), Address = GP_V_HV2_Time, Size = 1, Type = typeof(Types.UInt16), Units = "ms", Description = "High voltage trip 2 time delay" } },
        { GP_V_LV1, new SunspecDefinition { Name = nameof(GP_V_LV1), Address = GP_V_LV1, Size = 1, Type = typeof(Types.UInt16), Units = "V×10", Description = "Low voltage trip threshold 1" } },
        { GP_V_LV1_Time, new SunspecDefinition { Name = nameof(GP_V_LV1_Time), Address = GP_V_LV1_Time, Size = 1, Type = typeof(Types.UInt16), Units = "ms", Description = "Low voltage trip 1 time delay" } },
        { GP_V_LV2, new SunspecDefinition { Name = nameof(GP_V_LV2), Address = GP_V_LV2, Size = 1, Type = typeof(Types.UInt16), Units = "V×10", Description = "Low voltage trip threshold 2" } },
        { GP_V_LV2_Time, new SunspecDefinition { Name = nameof(GP_V_LV2_Time), Address = GP_V_LV2_Time, Size = 1, Type = typeof(Types.UInt16), Units = "ms", Description = "Low voltage trip 2 time delay" } },
        { GP_F_HF1, new SunspecDefinition { Name = nameof(GP_F_HF1), Address = GP_F_HF1, Size = 1, Type = typeof(Types.UInt16), Units = "mHz", Description = "High frequency trip threshold 1" } },
        { GP_F_HF1_Time, new SunspecDefinition { Name = nameof(GP_F_HF1_Time), Address = GP_F_HF1_Time, Size = 1, Type = typeof(Types.UInt16), Units = "ms", Description = "High frequency trip 1 time delay" } },
        { GP_F_HF2, new SunspecDefinition { Name = nameof(GP_F_HF2), Address = GP_F_HF2, Size = 1, Type = typeof(Types.UInt16), Units = "mHz", Description = "High frequency trip threshold 2" } },
        { GP_F_HF2_Time, new SunspecDefinition { Name = nameof(GP_F_HF2_Time), Address = GP_F_HF2_Time, Size = 1, Type = typeof(Types.UInt16), Units = "ms", Description = "High frequency trip 2 time delay" } },
        { GP_F_LF1, new SunspecDefinition { Name = nameof(GP_F_LF1), Address = GP_F_LF1, Size = 1, Type = typeof(Types.UInt16), Units = "mHz", Description = "Low frequency trip threshold 1" } },
        { GP_F_LF1_Time, new SunspecDefinition { Name = nameof(GP_F_LF1_Time), Address = GP_F_LF1_Time, Size = 1, Type = typeof(Types.UInt16), Units = "ms", Description = "Low frequency trip 1 time delay" } },
        { GP_F_LF2, new SunspecDefinition { Name = nameof(GP_F_LF2), Address = GP_F_LF2, Size = 1, Type = typeof(Types.UInt16), Units = "mHz", Description = "Low frequency trip threshold 2" } },
        { GP_F_LF2_Time, new SunspecDefinition { Name = nameof(GP_F_LF2_Time), Address = GP_F_LF2_Time, Size = 1, Type = typeof(Types.UInt16), Units = "ms", Description = "Low frequency trip 2 time delay" } },
        { GP_V_Reconnect, new SunspecDefinition { Name = nameof(GP_V_Reconnect), Address = GP_V_Reconnect, Size = 1, Type = typeof(Types.UInt16), Units = "V×10", Description = "Reconnect voltage threshold" } },
        { GP_F_Reconnect, new SunspecDefinition { Name = nameof(GP_F_Reconnect), Address = GP_F_Reconnect, Size = 1, Type = typeof(Types.UInt16), Units = "mHz", Description = "Reconnect frequency threshold" } },
        { GP_Reconnect_Time, new SunspecDefinition { Name = nameof(GP_Reconnect_Time), Address = GP_Reconnect_Time, Size = 1, Type = typeof(Types.UInt16), Units = "ms", Description = "Reconnect time delay" } },

    };
}
