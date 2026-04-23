# Djohnnie.SolarEdge.ModBus.TCP
Implementation of the SolarEdge ModBus TCP over Ethernet specification in .NET

---

## MODBUS Register Mappings

> **Sources:**
> - *SunSpec Implementation Technical Note – SunSpec Logging in SolarEdge Inverters*
> - *Power Control Open Protocol for SolarEdge Inverters – Technical Note v1.3*

All addresses use **Big Endian** format (most-significant value stored first).  
Scale factor fields use the formula: `ActualValue = RegisterValue x 10 ^ ScaleFactor`

---

## Table of Contents

### SunSpec Register Mappings

1. [Common Model Block](#1-common-model-block)
2. [Inverter Device Status Values](#2-inverter-device-status-values)
3. [Inverter Model Register Mappings](#3-inverter-model-register-mappings)
4. [Multiple MPPT Extension Model (ID 160)](#4-multiple-mppt-extension-model-id-160)
5. [Global Event Flags](#5-global-event-flags)
6. [Meter Event Flags](#6-meter-event-flags)
7. [Meter Base Addresses](#7-meter-base-addresses)
8. [Meter Register Mappings](#8-meter-register-mappings)

### Power Control Register Mappings

9. [Global Dynamic Power Control Block](#9-global-dynamic-power-control-block)
10. [Global Control Block – Commit and Restore](#10-global-control-block--commit-and-restore)
11. [Power Control Block Reference Table](#11-power-control-block-reference-table)
12. [Enhanced Dynamic Power Control Block](#12-enhanced-dynamic-power-control-block)
13. [Export Limit Control Block](#13-export-limit-control-block)
14. [StorEdge Global Control Block](#14-storedge-global-control-block)
15. [Battery 1 Status and Information Block](#15-battery-1-status-and-information-block)
16. [Battery 2 Status and Information Block](#16-battery-2-status-and-information-block)
17. [Grid Protection – Commit and Restore](#17-grid-protection--commit-and-restore)
18. [Grid Protection Trip Limits](#18-grid-protection-trip-limits)

---

## 1. Common Model Block

The Common Model Block is located at address **40001** (0-indexed: 40000).  
Registers are identical across all SolarEdge devices.

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | Description |
|---|---|---|---|---|---|
| 40001 | 0x9C40 | C_SunSpec_ID | 2 | uint32 | SunSpec identifier: 0x53756e53 ('SunS') |
| 40003 | 0x9C42 | C_SunSpec_DID | 1 | uint16 | SunSpec common model ID: 0x0001 |
| 40004 | 0x9C43 | C_SunSpec_Length | 1 | uint16 | Length of SunSpec block: 65 |
| 40005 | 0x9C44 | C_Manufacturer | 16 | String | Manufacturer name (e.g. 'SolarEdge') |
| 40021 | 0x9C54 | C_Model | 16 | String | Model name |
| 40037 | 0x9C64 | C_Version | 8 | String | Firmware version |
| 40045 | 0x9C6C | C_SerialNumber | 16 | String | Serial number |
| 40061 | 0x9C7C | C_DeviceAddress | 1 | uint16 | MODBUS device address |

## 2. Inverter Device Status Values

The `I_Status` register contains one of the following integer values:

| Value | Status |
|---|---|
| 1 | Off |
| 2 | Sleeping (auto-shutdown) |
| 3 | Grid Monitoring / Wake-Up |
| 4 | Inverter is ON and producing power |
| 5 | Production (curtailed) |
| 6 | Shutting down |
| 7 | Fault |
| 8 | Maintenance / Setup |

## 3. Inverter Model Register Mappings

Base address: **40069** (0x9C84). The block starts after the Common Model Block.

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | Units | Description |
|---|---|---|---|---|---|---|
| 40069 | 0x9C84 | C_SunSpec_DID | 1 | uint16 |  | SunSpec Device ID (101=1P, 102=2P, 103=3P) |
| 40070 | 0x9C85 | C_SunSpec_Length | 1 | uint16 |  | Length of model block |
| 40071 | 0x9C86 | I_AC_Current | 1 | uint16 | A | AC total current |
| 40072 | 0x9C87 | I_AC_CurrentA | 1 | uint16 | A | AC phase A current |
| 40073 | 0x9C88 | I_AC_CurrentB | 1 | uint16 | A | AC phase B current |
| 40074 | 0x9C89 | I_AC_CurrentC | 1 | uint16 | A | AC phase C current |
| 40075 | 0x9C8A | I_AC_Current_SF | 1 | int16 |  | AC current scale factor |
| 40076 | 0x9C8B | I_AC_VoltageAB | 1 | uint16 | V | AC voltage AB |
| 40077 | 0x9C8C | I_AC_VoltageBC | 1 | uint16 | V | AC voltage BC |
| 40078 | 0x9C8D | I_AC_VoltageCA | 1 | uint16 | V | AC voltage CA |
| 40079 | 0x9C8E | I_AC_VoltageAN | 1 | uint16 | V | AC voltage A-N |
| 40080 | 0x9C8F | I_AC_VoltageBN | 1 | uint16 | V | AC voltage B-N |
| 40081 | 0x9C90 | I_AC_VoltageCN | 1 | uint16 | V | AC voltage C-N |
| 40082 | 0x9C91 | I_AC_Voltage_SF | 1 | int16 |  | AC voltage scale factor |
| 40083 | 0x9C92 | I_AC_Power | 1 | int16 | W | AC power output |
| 40084 | 0x9C93 | I_AC_Power_SF | 1 | int16 |  | AC power scale factor |
| 40085 | 0x9C94 | I_AC_Frequency | 1 | uint16 | Hz | AC frequency |
| 40086 | 0x9C95 | I_AC_Frequency_SF | 1 | int16 |  | AC frequency scale factor |
| 40087 | 0x9C96 | I_AC_VA | 1 | int16 | VA | Apparent power |
| 40088 | 0x9C97 | I_AC_VA_SF | 1 | int16 |  | Apparent power scale factor |
| 40089 | 0x9C98 | I_AC_VAR | 1 | int16 | VAR | Reactive power |
| 40090 | 0x9C99 | I_AC_VAR_SF | 1 | int16 |  | Reactive power scale factor |
| 40091 | 0x9C9A | I_AC_PF | 1 | int16 | % | Power factor |
| 40092 | 0x9C9B | I_AC_PF_SF | 1 | int16 |  | Power factor scale factor |
| 40093 | 0x9C9C | I_AC_Energy_WH | 2 | uint32 | Wh | Lifetime AC energy production |
| 40095 | 0x9C9E | I_AC_Energy_WH_SF | 1 | uint16 |  | AC energy scale factor |
| 40096 | 0x9C9F | I_DC_Current | 1 | uint16 | A | DC current |
| 40097 | 0x9CA0 | I_DC_Current_SF | 1 | int16 |  | DC current scale factor |
| 40098 | 0x9CA1 | I_DC_Voltage | 1 | uint16 | V | DC voltage |
| 40099 | 0x9CA2 | I_DC_Voltage_SF | 1 | int16 |  | DC voltage scale factor |
| 40100 | 0x9CA3 | I_DC_Power | 1 | int16 | W | DC power |
| 40101 | 0x9CA4 | I_DC_Power_SF | 1 | int16 |  | DC power scale factor |
| 40102 | 0x9CA5 | I_Temp_Sink | 1 | int16 | C | Heat sink temperature |
| 40103 | 0x9CA6 | I_Temp_Amb | 1 | int16 | C | Ambient temperature |
| 40104 | 0x9CA7 | I_Temp_Module | 1 | int16 | C | Module temperature |
| 40105 | 0x9CA8 | I_Temp_SF | 1 | int16 |  | Temperature scale factor |
| 40106 | 0x9CA9 | I_Status | 1 | uint16 |  | Operating status (see Section 2) |
| 40107 | 0x9CAA | I_Status_Vendor | 1 | uint16 |  | Vendor-specific status code |
| 40108 | 0x9CAB | I_Event_1 | 2 | uint32 |  | Global event flags (see Section 5) |
| 40110 | 0x9CAD | I_Event_1_Vendor | 2 | uint32 |  | Vendor event flags |
| 40112 | 0x9CAF | I_Event_2_Vendor | 2 | uint32 |  | Vendor event flags 2 |
| 40114 | 0x9CB1 | I_Event_3_Vendor | 2 | uint32 |  | Vendor event flags 3 |
| 40116 | 0x9CB3 | I_Event_4_Vendor | 2 | uint32 |  | Vendor event flags 4 |

## 4. Multiple MPPT Extension Model (ID 160)

Each SolarEdge inverter can report up to 3 DC string (Synergy) units.
The Synergy Unit registers start at different base offsets within the model block.

### 4a. Model Block Header

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | Description |
|---|---|---|---|---|---|
| 40255 | 0x9D3E | DID | 1 | uint16 | Model ID: 160 |
| 40256 | 0x9D3F | Length | 1 | uint16 | Length of model block |
| 40257 | 0x9D40 | DCA_SF | 1 | int16 | DC current scale factor |
| 40258 | 0x9D41 | DCV_SF | 1 | int16 | DC voltage scale factor |
| 40259 | 0x9D42 | DCW_SF | 1 | int16 | DC power scale factor |
| 40260 | 0x9D43 | DCWH_SF | 1 | int16 | DC energy scale factor |
| 40261 | 0x9D44 | Evt | 2 | uint32 | Global event flags |
| 40263 | 0x9D46 | N | 1 | uint16 | Number of modules |
| 40264 | 0x9D47 | TmsPer | 1 | uint16 | Timestamp period |

### 4b. Synergy Unit 0 (Base: 40265 / 0x9D48)

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | Description |
|---|---|---|---|---|---|
| 40265 | 0x9D48 | ID | 1 | uint16 | Input ID (unit 0 identifier) |
| 40266 | 0x9D49 | IDStr | 8 | String | Input ID string |
| 40274 | 0x9D51 | DCA | 1 | uint16 | DC input current |
| 40275 | 0x9D52 | DCV | 1 | uint16 | DC input voltage |
| 40276 | 0x9D53 | DCW | 1 | uint16 | DC input power |
| 40278 | 0x9D55 | DCWH | 2 | uint32 | DC lifetime energy |
| 40280 | 0x9D57 | Tms | 2 | uint32 | Timestamp of last event |
| 40282 | 0x9D59 | Tmp | 1 | int16 | Temperature |
| 40283 | 0x9D5A | DCSt | 1 | uint16 | DC input status |
| 40284 | 0x9D5B | DCEvt | 2 | uint32 | DC input event flags |

### 4b. Synergy Unit 1 (Base: 40295 / 0x9D66)

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | Description |
|---|---|---|---|---|---|
| 40295 | 0x9D66 | ID | 1 | uint16 | Input ID (unit 1 identifier) |
| 40296 | 0x9D67 | IDStr | 8 | String | Input ID string |
| 40304 | 0x9D6F | DCA | 1 | uint16 | DC input current |
| 40305 | 0x9D70 | DCV | 1 | uint16 | DC input voltage |
| 40306 | 0x9D71 | DCW | 1 | uint16 | DC input power |
| 40308 | 0x9D73 | DCWH | 2 | uint32 | DC lifetime energy |
| 40310 | 0x9D75 | Tms | 2 | uint32 | Timestamp of last event |
| 40312 | 0x9D77 | Tmp | 1 | int16 | Temperature |
| 40313 | 0x9D78 | DCSt | 1 | uint16 | DC input status |
| 40314 | 0x9D79 | DCEvt | 2 | uint32 | DC input event flags |

### 4b. Synergy Unit 2 (Base: 40325 / 0x9D84)

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | Description |
|---|---|---|---|---|---|
| 40325 | 0x9D84 | ID | 1 | uint16 | Input ID (unit 2 identifier) |
| 40326 | 0x9D85 | IDStr | 8 | String | Input ID string |
| 40334 | 0x9D8D | DCA | 1 | uint16 | DC input current |
| 40335 | 0x9D8E | DCV | 1 | uint16 | DC input voltage |
| 40336 | 0x9D8F | DCW | 1 | uint16 | DC input power |
| 40338 | 0x9D91 | DCWH | 2 | uint32 | DC lifetime energy |
| 40340 | 0x9D93 | Tms | 2 | uint32 | Timestamp of last event |
| 40342 | 0x9D95 | Tmp | 1 | int16 | Temperature |
| 40343 | 0x9D96 | DCSt | 1 | uint16 | DC input status |
| 40344 | 0x9D97 | DCEvt | 2 | uint32 | DC input event flags |

## 5. Global Event Flags

These bit flags are reported in the `I_Event_1` register.

| Bit | Flag Name | Description |
|---|---|---|
| 0 | Ground Fault | Ground fault detected |
| 1 | DC Over Voltage | DC over-voltage condition |
| 2 | AC Disconnect | AC disconnect open |
| 3 | DC Disconnect | DC disconnect open |
| 4 | Grid Disconnect | Grid disconnected |
| 5 | Cabinet Open | Cabinet door open |
| 6 | Manual Shutdown | Manual shutdown active |
| 7 | Over Temperature | Over temperature condition |
| 8 | Frequency Above Limit | AC frequency above limit |
| 9 | Frequency Under Limit | AC frequency below limit |
| 10 | AC Voltage Above Limit | AC voltage above limit |
| 11 | AC Voltage Under Limit | AC voltage below limit |
| 12 | Blown String Fuse On Input | Blown string fuse |
| 13 | Under Temperature | Under temperature condition |
| 14 | Generic Memory Or Comm Error | Generic memory or comms error |
| 15 | Hardware Test Failure | Hardware test failure |

## 6. Meter Event Flags

Bit flags reported in meter event registers.

| Bit | Flag Name | Description |
|---|---|---|
| 0 | Power Failure | Power failure |
| 1 | Under Voltage | Under voltage |
| 2 | Low PF | Low power factor |
| 3 | Over Current | Over current |
| 4 | AC Over Voltage | AC over-voltage |
| 5 | AC Under Voltage | AC under-voltage |
| 6 | Missing Sensor | Sensor not detected |
| 7 | Reserved 7 | Reserved |
| 8 | Reserved 8 | Reserved |
| 9 | Reserved 9 | Reserved |
| 10 | Reserved 10 | Reserved |
| 11 | Reserved 11 | Reserved |
| 12 | Reserved 12 | Reserved |
| 13 | Reserved 13 | Reserved |
| 14 | Reserved 14 | Reserved |
| 15 | OTA Update | OTA update active |

## 7. Meter Base Addresses

Up to 3 meters can be connected. Each meter block starts at a different base address.

| Meter | Base Address (Dec) | Base Address (Hex) |
|---|---|---|
| Meter 1 | 40121 | 0x9CB8 |
| Meter 2 | 40295 | 0x9D66 |
| Meter 3 | 40469 | 0x9E14 |

## 8. Meter Register Mappings

Offsets below are relative to each meter's base address. Add the meter's base address to each offset to get the absolute address.

| Offset (Dec) | Offset (Hex) | Register | Size (Words) | Data Type | Units | Description |
|---|---|---|---|---|---|---|
| 0 | 0x0000 | C_SunSpec_DID | 1 | uint16 |  | SunSpec Device ID (201/202/203) |
| 1 | 0x0001 | C_SunSpec_Length | 1 | uint16 |  | Block length |
| 2 | 0x0002 | M_AC_Current | 1 | int16 | A | Total AC current |
| 3 | 0x0003 | M_AC_CurrentA | 1 | int16 | A | Phase A AC current |
| 4 | 0x0004 | M_AC_CurrentB | 1 | int16 | A | Phase B AC current |
| 5 | 0x0005 | M_AC_CurrentC | 1 | int16 | A | Phase C AC current |
| 6 | 0x0006 | M_AC_Current_SF | 1 | int16 |  | AC current scale factor |
| 7 | 0x0007 | M_AC_Voltage_LN | 1 | int16 | V | Line-to-neutral AC voltage (avg) |
| 8 | 0x0008 | M_AC_Voltage_AN | 1 | int16 | V | Phase A to neutral voltage |
| 9 | 0x0009 | M_AC_Voltage_BN | 1 | int16 | V | Phase B to neutral voltage |
| 10 | 0x000A | M_AC_Voltage_CN | 1 | int16 | V | Phase C to neutral voltage |
| 11 | 0x000B | M_AC_Voltage_LL | 1 | int16 | V | Line-to-line AC voltage (avg) |
| 12 | 0x000C | M_AC_Voltage_AB | 1 | int16 | V | Phase A to B voltage |
| 13 | 0x000D | M_AC_Voltage_BC | 1 | int16 | V | Phase B to C voltage |
| 14 | 0x000E | M_AC_Voltage_CA | 1 | int16 | V | Phase C to A voltage |
| 15 | 0x000F | M_AC_Voltage_SF | 1 | int16 |  | AC voltage scale factor |
| 16 | 0x0010 | M_AC_Frequency | 1 | int16 | Hz | AC frequency |
| 17 | 0x0011 | M_AC_Frequency_SF | 1 | int16 |  | Frequency scale factor |
| 18 | 0x0012 | M_AC_Power | 1 | int16 | W | Total real power |
| 19 | 0x0013 | M_AC_Power_A | 1 | int16 | W | Phase A real power |
| 20 | 0x0014 | M_AC_Power_B | 1 | int16 | W | Phase B real power |
| 21 | 0x0015 | M_AC_Power_C | 1 | int16 | W | Phase C real power |
| 22 | 0x0016 | M_AC_Power_SF | 1 | int16 |  | Real power scale factor |
| 23 | 0x0017 | M_AC_VA | 1 | int16 | VA | Total apparent power |
| 24 | 0x0018 | M_AC_VA_A | 1 | int16 | VA | Phase A apparent power |
| 25 | 0x0019 | M_AC_VA_B | 1 | int16 | VA | Phase B apparent power |
| 26 | 0x001A | M_AC_VA_C | 1 | int16 | VA | Phase C apparent power |
| 27 | 0x001B | M_AC_VA_SF | 1 | int16 |  | Apparent power scale factor |
| 28 | 0x001C | M_AC_VAR | 1 | int16 | VAR | Total reactive power |
| 29 | 0x001D | M_AC_VAR_A | 1 | int16 | VAR | Phase A reactive power |
| 30 | 0x001E | M_AC_VAR_B | 1 | int16 | VAR | Phase B reactive power |
| 31 | 0x001F | M_AC_VAR_C | 1 | int16 | VAR | Phase C reactive power |
| 32 | 0x0020 | M_AC_VAR_SF | 1 | int16 |  | Reactive power scale factor |
| 33 | 0x0021 | M_AC_PF | 1 | int16 | % | Average power factor |
| 34 | 0x0022 | M_AC_PF_A | 1 | int16 | % | Phase A power factor |
| 35 | 0x0023 | M_AC_PF_B | 1 | int16 | % | Phase B power factor |
| 36 | 0x0024 | M_AC_PF_C | 1 | int16 | % | Phase C power factor |
| 37 | 0x0025 | M_AC_PF_SF | 1 | int16 |  | Power factor scale factor |
| 38 | 0x0026 | M_Exported | 2 | uint32 | Wh | Total exported energy |
| 40 | 0x0028 | M_Exported_A | 2 | uint32 | Wh | Phase A exported energy |
| 42 | 0x002A | M_Exported_B | 2 | uint32 | Wh | Phase B exported energy |
| 44 | 0x002C | M_Exported_C | 2 | uint32 | Wh | Phase C exported energy |
| 46 | 0x002E | M_Imported | 2 | uint32 | Wh | Total imported energy |
| 48 | 0x0030 | M_Imported_A | 2 | uint32 | Wh | Phase A imported energy |
| 50 | 0x0032 | M_Imported_B | 2 | uint32 | Wh | Phase B imported energy |
| 52 | 0x0034 | M_Imported_C | 2 | uint32 | Wh | Phase C imported energy |
| 54 | 0x0036 | M_Energy_W_SF | 1 | int16 |  | Energy scale factor |

---

## Power Control Register Mappings

The following sections document the Power Control registers. These use **Function Code 3** (Read Holding Registers) and **Function Code 16** (Write Multiple Registers). Settings only take effect after writing to the corresponding Commit register.

> **Note:** Some registers have **mirror addresses** (indicated in the Mirror column). Both addresses point to the same physical register. When a mirror is available, the primary address refers to the SunSpec/SolarEdge model block and the mirror to the alternative register map.

## 9. Global Dynamic Power Control Block

Base address: **0xF000** (61440). Contains global limit/enable flags for dynamic power control.

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|
| 61440 | 0xF000 | Reactive_Power_Config | 1 | uint16 | R/W | Reactive power control mode: 0=disabled, 1=cos(phi) fixed, 2=Q fixed, 3=cos(phi)(P), 4=Q(U) |
| 61441 | 0xF001 | Active_Power_Limit_Config | 1 | uint16 | R/W | Active power limit mode: 0=disabled, 1=% of maximum, 2=% of rated power |
| 61442 | 0xF002 | Advanced_Power_Control_En | 1 | uint16 | R/W | Enable advanced power control: 0=disabled, 1=enabled |
| 61443 | 0xF003 | Reactive_Power_Enable | 1 | uint16 | R/W | Reactive power control enable: 0=disabled, 1=enabled |
| 61444 | 0xF004 | Active_Power_Limit_Enable | 1 | uint16 | R/W | Active power limit enable: 0=disabled, 1=enabled |
| 61445 | 0xF005 | Ramp_Rate_Config | 1 | uint16 | R/W | Ramp rate mode: 0=disabled, 1=percentage per minute |
| 61446 | 0xF006 | Shutdown_Ramp_Rate | 1 | uint16 | R/W | Shutdown ramp rate (0-100 %) |
| 61447 | 0xF007 | OverFreq_Droop_Rate | 1 | uint16 | R/W | Over-frequency droop rate |
| 61448 | 0xF008 | Q_Max_Inductive | 1 | int16 | R/W | Maximum inductive reactive power (% of Smax) |
| 61449 | 0xF009 | Q_Max_Capacitive | 1 | int16 | R/W | Maximum capacitive reactive power (% of Smax) |
| 61450 | 0xF00A | Ramp_Rate_Default | 1 | uint16 | R/W | Default ramp rate (% per minute) |
| 61451 | 0xF00B | Ramp_Rate_Ref_Com | 1 | uint16 | R/W | Ramp rate reference for command change (% per minute) |
| 61452 | 0xF00C | CommTimeOut | 1 | uint16 | R/W | Communication timeout in seconds (0=disabled) |
| 61453 | 0xF00D | CommTimeOutVal | 1 | uint16 | R/W | Power limit applied on communication timeout (% of max) |
| 61454 | 0xF00E | CosPhi | 1 | int16 | R/W | Cosine phi setpoint x100 (e.g. 90 = cos(phi)=0.90) |
| 61455 | 0xF00F | CosPhi_Dir | 1 | uint16 | R/W | Cosine phi direction: 0=lagging, 1=leading |
| 61456 | 0xF010 | Q_SetPoint_pct | 1 | int16 | R/W | Reactive power setpoint (% of Smax, negative=capacitive) |
| 61457 | 0xF011 | Active_Power_Limit | 1 | uint16 | R/W | Active power limit setpoint (0-100 %) |

## 10. Global Control Block – Commit and Restore

Base address: **0xF100** (61696). Write to these registers to commit or restore settings.

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|
| 61696 | 0xF100 | Commit | 1 | uint16 | R/W | Write 1 to commit staged power control settings; auto-clears |
| 61697 | 0xF101 | Restore | 1 | uint16 | R/W | Write 1 to restore factory defaults; auto-clears |

## 11. Power Control Block Reference Table

Base address: **0xF102** (61698). Full power control parameter block.

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|
| 61698 | 0xF102 | Active_Power_Limit | 1 | uint16 | R/W | Active power limit (0-100 %) |
| 61699 | 0xF103 | Reactive_Power_Config | 1 | uint16 | R/W | Reactive power mode (0=off, 1=cos-phi fixed, 2=Q fixed, 3=cos-phi(P), 4=Q(U)) |
| 61700 | 0xF104 | CosPhi | 1 | int16 | R/W | cos(phi) setpoint x100 |
| 61701 | 0xF105 | CosPhi_Dir | 1 | uint16 | R/W | cos(phi) direction: 0=lagging, 1=leading |
| 61702 | 0xF106 | Q_SetPoint_pct | 1 | int16 | R/W | Q setpoint (% of Smax) |
| 61703 | 0xF107 | Ramp_Rate_Config | 1 | uint16 | R/W | Ramp rate config (0=off, 1=% per min) |
| 61704 | 0xF108 | Ramp_Rate_Default | 1 | uint16 | R/W | Default ramp rate (% per minute) |
| 61705 | 0xF109 | Ramp_Rate_Ref_Com | 1 | uint16 | R/W | Ramp rate reference for command change |
| 61706 | 0xF10A | CommTimeOut | 1 | uint16 | R/W | Comms timeout in seconds (0=disabled) |
| 61707 | 0xF10B | CommTimeOutVal | 1 | uint16 | R/W | Power limit value on timeout (% of max) |
| 61708 | 0xF10C | Shutdown_Ramp_Rate | 1 | uint16 | R/W | Shutdown ramp rate (0-100 %) |
| 61709 | 0xF10D | Advanced_Power_Control_En | 1 | uint16 | R/W | Advanced power control enable |
| 61710 | 0xF10E | Reactive_Power_Enable | 1 | uint16 | R/W | Reactive power enable |
| 61711 | 0xF10F | Active_Power_Limit_Enable | 1 | uint16 | R/W | Active power limit enable |
| 61712 | 0xF110 | OverFreq_Droop_Rate | 1 | uint16 | R/W | Over-frequency droop rate |
| 61713 | 0xF111 | Q_Max_Inductive | 1 | int16 | R/W | Maximum inductive reactive power (% of Smax) |
| 61714 | 0xF112 | Q_Max_Capacitive | 1 | int16 | R/W | Maximum capacitive reactive power (% of Smax) |
| 61715 | 0xF113 | Active_Power_Limit_Config | 1 | uint16 | R/W | Active power limit mode |

## 12. Enhanced Dynamic Power Control Block

Base address: **0xF300** (62208). Provides time-stamped dynamic power control with ramp-time and advanced features.

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|
| 62208 | 0xF300 | Limit_Ctrl_Mode | 1 | uint16 | R/W | Limit control mode bitmask (see note below) |
| 62209 | 0xF301 | MaxOut_W_Pct_SF | 1 | int16 | R | MaxOut_W_Pct scale factor |
| 62210 | 0xF302 | MaxOut_W_Pct | 1 | uint16 | R/W | Active power limit (% of rated) |
| 62211 | 0xF303 | WOut_PF_Cos_Phi_SF | 1 | int16 | R | cos(phi) scale factor |
| 62212 | 0xF304 | WOut_PF_Cos_Phi | 1 | int16 | R/W | cos(phi) value |
| 62213 | 0xF305 | VArOut_Pct_SF | 1 | int16 | R | VAr setpoint scale factor |
| 62214 | 0xF306 | VArOut_Pct | 1 | int16 | R/W | VAr setpoint (% of Smax) |
| 62215 | 0xF307 | RmpUpTms | 1 | uint16 | R/W | Ramp-up time in seconds |
| 62216 | 0xF308 | RmpDnTms | 1 | uint16 | R/W | Ramp-down time in seconds |
| 62217 | 0xF309 | RmpUpTms_Def | 1 | uint16 | R/W | Default ramp-up time (seconds) |
| 62218 | 0xF30A | RmpDnTms_Def | 1 | uint16 | R/W | Default ramp-down time (seconds) |
| 62219 | 0xF30B | CommTimeOut | 1 | uint16 | R/W | Communication timeout (seconds, 0=disabled) |
| 62220 | 0xF30C | CommTimeOutRestorePct | 1 | uint16 | R/W | Power level restored after timeout (% of max) |
| 62221 | 0xF30D | CosPhi_Dir | 1 | uint16 | R/W | cos(phi) direction: 0=lagging, 1=leading |
| 62222 | 0xF30E | Advanced_Power_Control_En | 1 | uint16 | R/W | Advanced power control enable: 0=off, 1=on |

**Limit_Ctrl_Mode bitmask:**

| Bit | Meaning |
|---|---|
| 0 | Active power limit enabled |
| 1 | Reactive power control enabled |
| 2 | cos(phi) fixed |
| 3 | Q fixed (%) |
| 4 | Reserved |
| 5 | Ramp rate enabled |

## 13. Export Limit Control Block

Primary base: **0xE000** (57344) | Mirror base: **0xF700** (63232).  
Controls active export power limit to the grid.

| Address (Dec) | Address (Hex) | Mirror (Dec) | Mirror (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|---|---|
| 57344 | 0xE000 | 63232 | 0xF700 | Export_Control_Mode | 1 | uint16 | R/W | Export control mode (see table below) |
| 57345 | 0xE001 | 63233 | 0xF701 | Export_Control_LimitMode | 1 | uint16 | R/W | Limit mode: 0=soft limit, 1=hard limit |
| 57346 | 0xE002 | 63234 | 0xF702 | Export_Control_SF | 1 | int16 | R | Export limit scale factor |
| 57347 | 0xE003 | 63235 | 0xF703 | Export_Control_Limit | 1 | int16 | R/W | Export power limit value (applied using SF above) |

**Export_Control_Mode values:**

| Value | Mode |
|---|---|
| 0 | Disabled |
| 1 | Limit inverter production (W) |
| 2 | Limit production to % of rated power |
| 3 | Limit production to % of measured max |
| 4 | Limit grid export (W) |
| 5 | Limit grid export to % of rated power |
| 6 | Limit grid export to % of measured max |

## 14. StorEdge Global Control Block

Primary base: **0xE004** (57348) | Mirror base: **0xF704** (63236).  
Controls battery storage system behaviour.

| Address (Dec) | Address (Hex) | Mirror (Dec) | Mirror (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|---|---|
| 57348 | 0xE004 | 63236 | 0xF704 | Storage_Control_Mode | 1 | uint16 | R/W | Storage control mode: 0=disabled, 1=maximize self-consumption, 2=time-of-use, 3=backup only, 4=remote control |
| 57349 | 0xE005 | 63237 | 0xF705 | Storage_ACBatteryCharger | 1 | uint16 | R/W | AC charging enable: 0=disabled, 1=enabled |
| 57350 | 0xE006 | 63238 | 0xF706 | Storage_BackupReserved | 1 | uint16 | R/W | Backup reserved capacity (% of battery) |
| 57351 | 0xE007 | 63239 | 0xF707 | Storage_ChargeLimit | 1 | uint16 | R/W | Battery charge limit in remote control mode (W) |
| 57352 | 0xE008 | 63240 | 0xF708 | Storage_DischargeLimit | 1 | uint16 | R/W | Battery discharge limit in remote control mode (W) |
| 57353 | 0xE009 | 63241 | 0xF709 | Storage_ChargingSF | 1 | int16 | R | Charge/discharge limit scale factor |
| 57354 | 0xE00A | 63242 | 0xF70A | Storage_Status | 1 | uint16 | R | Storage status: 0=off, 1=empty, 3=sleeping, 4=charging, 5=discharging, 7=standby |
| 57355 | 0xE00B | 63243 | 0xF70B | Storage_StatusInt | 1 | uint16 | R | Internal storage status code |
| 57356 | 0xE00C | 63244 | 0xF70C | Storage_MaxEnergy | 1 | uint16 | R | Maximum energy capacity (Wh) |
| 57357 | 0xE00D | 63245 | 0xF70D | Storage_AvailEnergy | 1 | uint16 | R | Available energy (Wh) |
| 57358 | 0xE00E | 63246 | 0xF70E | Storage_AvailEnergyMisc | 1 | uint16 | R | Available energy (miscellaneous units) |
| 57359 | 0xE00F | 63247 | 0xF70F | Storage_CommandMode | 1 | uint16 | R/W | Remote command mode: 0=charge, 1=discharge, 7=auto (maximize self-consumption) |
| 57360 | 0xE010 | 63248 | 0xF710 | Storage_ChargeCommand | 1 | uint16 | R/W | Charge power command (W) in remote control mode |
| 57361 | 0xE011 | 63249 | 0xF711 | Storage_DischargeCommand | 1 | uint16 | R/W | Discharge power command (W) in remote control mode |

## 15. Battery 1 Status and Information Block

Primary base: **0xE100** (57600) | Mirror base: **0xF500** (62720).  
Read-only battery monitoring registers.

| Address (Dec) | Address (Hex) | Mirror (Dec) | Mirror (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|---|---|
| 57600 | 0xE100 | 62720 | 0xF500 | Batt_Manufacturer_Name | 16 | String | R | Battery manufacturer name |
| 57616 | 0xE110 | 62736 | 0xF510 | Batt_Model_Name | 16 | String | R | Battery model name |
| 57632 | 0xE120 | 62752 | 0xF520 | Batt_Firmware_Version | 16 | String | R | Battery firmware version |
| 57648 | 0xE130 | 62768 | 0xF530 | Batt_Serial_Number | 16 | String | R | Battery serial number |
| 57664 | 0xE140 | 62784 | 0xF540 | Batt_DeviceID | 1 | uint16 | R | Battery device ID |
| 57665 | 0xE141 | 62785 | 0xF541 | Batt_Reserved | 1 | uint16 | R | Reserved |
| 57666 | 0xE142 | 62786 | 0xF542 | Batt_Rated_Energy | 2 | float32 | R | Rated energy capacity (Wh) |
| 57668 | 0xE144 | 62788 | 0xF544 | Batt_Max_Charge_Continuous_Power | 2 | float32 | R | Maximum continuous charge power (W) |
| 57670 | 0xE146 | 62790 | 0xF546 | Batt_Max_Discharge_Continuous_Power | 2 | float32 | R | Maximum continuous discharge power (W) |
| 57672 | 0xE148 | 62792 | 0xF548 | Batt_Max_Charge_Peak_Power | 2 | float32 | R | Maximum peak charge power (W) |
| 57674 | 0xE14A | 62794 | 0xF54A | Batt_Max_Discharge_Peak_Power | 2 | float32 | R | Maximum peak discharge power (W) |
| 57708 | 0xE16C | 62828 | 0xF56C | Batt_Avg_Temperature | 2 | float32 | R | Average battery temperature (deg C) |
| 57710 | 0xE16E | 62830 | 0xF56E | Batt_Max_Temperature | 2 | float32 | R | Maximum battery temperature (deg C) |
| 57712 | 0xE170 | 62832 | 0xF570 | Batt_Voltage | 2 | float32 | R | Instantaneous battery voltage (V) |
| 57714 | 0xE172 | 62834 | 0xF572 | Batt_Current | 2 | float32 | R | Instantaneous battery current (A) – positive=charging |
| 57716 | 0xE174 | 62836 | 0xF574 | Batt_Power | 2 | float32 | R | Instantaneous battery power (W) – positive=charging |
| 57718 | 0xE176 | 62838 | 0xF576 | Batt_Lifetime_Export_Energy | 4 | uint64 | R | Lifetime exported energy (Wh) |
| 57722 | 0xE17A | 62842 | 0xF57A | Batt_Lifetime_Import_Energy | 4 | uint64 | R | Lifetime imported energy (Wh) |
| 57726 | 0xE17E | 62846 | 0xF57E | Batt_Max_Energy | 2 | float32 | R | Maximum energy capacity (Wh) |
| 57728 | 0xE180 | 62848 | 0xF580 | Batt_Available_Energy | 2 | float32 | R | Available energy (Wh) |
| 57730 | 0xE182 | 62850 | 0xF582 | Batt_SoH | 2 | float32 | R | State of health (%) |
| 57732 | 0xE184 | 62852 | 0xF584 | Batt_SoE | 2 | float32 | R | State of energy / SoC (%) |
| 57734 | 0xE186 | 62854 | 0xF586 | Batt_Status | 2 | uint32 | R | Battery status bitmask |
| 57736 | 0xE188 | 62856 | 0xF588 | Batt_Status_Internal | 2 | uint32 | R | Internal status bitmask |
| 57738 | 0xE18A | 62858 | 0xF58A | Batt_Events_Log | 8 | uint16[8] | R | Event log |
| 57746 | 0xE192 | 62866 | 0xF592 | Batt_Events_Log_Internal | 8 | uint16[8] | R | Internal event log |

## 16. Battery 2 Status and Information Block

Base address: **0xE200** (57856). Same register layout as Battery 1 but no mirror address.  
Only present on systems with two battery units.

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|
| 57856 | 0xE200 | Batt_Manufacturer_Name | 16 | String | R | Battery manufacturer name |
| 57872 | 0xE210 | Batt_Model_Name | 16 | String | R | Battery model name |
| 57888 | 0xE220 | Batt_Firmware_Version | 16 | String | R | Battery firmware version |
| 57904 | 0xE230 | Batt_Serial_Number | 16 | String | R | Battery serial number |
| 57920 | 0xE240 | Batt_DeviceID | 1 | uint16 | R | Battery device ID |
| 57921 | 0xE241 | Batt_Reserved | 1 | uint16 | R | Reserved |
| 57922 | 0xE242 | Batt_Rated_Energy | 2 | float32 | R | Rated energy capacity (Wh) |
| 57924 | 0xE244 | Batt_Max_Charge_Continuous_Power | 2 | float32 | R | Maximum continuous charge power (W) |
| 57926 | 0xE246 | Batt_Max_Discharge_Continuous_Power | 2 | float32 | R | Maximum continuous discharge power (W) |
| 57928 | 0xE248 | Batt_Max_Charge_Peak_Power | 2 | float32 | R | Maximum peak charge power (W) |
| 57930 | 0xE24A | Batt_Max_Discharge_Peak_Power | 2 | float32 | R | Maximum peak discharge power (W) |
| 57964 | 0xE26C | Batt_Avg_Temperature | 2 | float32 | R | Average battery temperature (deg C) |
| 57966 | 0xE26E | Batt_Max_Temperature | 2 | float32 | R | Maximum battery temperature (deg C) |
| 57968 | 0xE270 | Batt_Voltage | 2 | float32 | R | Instantaneous battery voltage (V) |
| 57970 | 0xE272 | Batt_Current | 2 | float32 | R | Instantaneous battery current (A) |
| 57972 | 0xE274 | Batt_Power | 2 | float32 | R | Instantaneous battery power (W) |
| 57974 | 0xE276 | Batt_Lifetime_Export_Energy | 4 | uint64 | R | Lifetime exported energy (Wh) |
| 57978 | 0xE27A | Batt_Lifetime_Import_Energy | 4 | uint64 | R | Lifetime imported energy (Wh) |
| 57982 | 0xE27E | Batt_Max_Energy | 2 | float32 | R | Maximum energy capacity (Wh) |
| 57984 | 0xE280 | Batt_Available_Energy | 2 | float32 | R | Available energy (Wh) |
| 57986 | 0xE282 | Batt_SoH | 2 | float32 | R | State of health (%) |
| 57988 | 0xE284 | Batt_SoE | 2 | float32 | R | State of energy / SoC (%) |
| 57990 | 0xE286 | Batt_Status | 2 | uint32 | R | Battery status bitmask |
| 57992 | 0xE288 | Batt_Status_Internal | 2 | uint32 | R | Internal status bitmask |
| 57994 | 0xE28A | Batt_Events_Log | 8 | uint16[8] | R | Event log |
| 58002 | 0xE292 | Batt_Events_Log_Internal | 8 | uint16[8] | R | Internal event log |

## 17. Grid Protection – Commit and Restore

Base address: **0xF600** (63488). Write to these registers to commit or restore grid protection trip limits.

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|
| 62976 | 0xF600 | GP_Commit | 1 | uint16 | R/W | Write 1 to commit grid protection settings; auto-clears |
| 62977 | 0xF601 | GP_Restore | 1 | uint16 | R/W | Write 1 to restore factory grid protection defaults; auto-clears |

## 18. Grid Protection Trip Limits

Base address: **0xF602** (63490). Configures voltage/frequency trip thresholds.  
All registers are R/W unless otherwise stated.

| Address (Dec) | Address (Hex) | Register | Size (Words) | Data Type | R/W | Description |
|---|---|---|---|---|---|---|
| 62978 | 0xF602 | GP_V_HV1 | 1 | uint16 | R/W | High voltage trip threshold 1 (V x10) |
| 62979 | 0xF603 | GP_V_HV1_Time | 1 | uint16 | R/W | High voltage trip 1 time delay (ms) |
| 62980 | 0xF604 | GP_V_HV2 | 1 | uint16 | R/W | High voltage trip threshold 2 (V x10) |
| 62981 | 0xF605 | GP_V_HV2_Time | 1 | uint16 | R/W | High voltage trip 2 time delay (ms) |
| 62982 | 0xF606 | GP_V_LV1 | 1 | uint16 | R/W | Low voltage trip threshold 1 (V x10) |
| 62983 | 0xF607 | GP_V_LV1_Time | 1 | uint16 | R/W | Low voltage trip 1 time delay (ms) |
| 62984 | 0xF608 | GP_V_LV2 | 1 | uint16 | R/W | Low voltage trip threshold 2 (V x10) |
| 62985 | 0xF609 | GP_V_LV2_Time | 1 | uint16 | R/W | Low voltage trip 2 time delay (ms) |
| 62986 | 0xF60A | GP_F_HF1 | 1 | uint16 | R/W | High frequency trip threshold 1 (mHz) |
| 62987 | 0xF60B | GP_F_HF1_Time | 1 | uint16 | R/W | High frequency trip 1 time delay (ms) |
| 62988 | 0xF60C | GP_F_HF2 | 1 | uint16 | R/W | High frequency trip threshold 2 (mHz) |
| 62989 | 0xF60D | GP_F_HF2_Time | 1 | uint16 | R/W | High frequency trip 2 time delay (ms) |
| 62990 | 0xF60E | GP_F_LF1 | 1 | uint16 | R/W | Low frequency trip threshold 1 (mHz) |
| 62991 | 0xF60F | GP_F_LF1_Time | 1 | uint16 | R/W | Low frequency trip 1 time delay (ms) |
| 62992 | 0xF610 | GP_F_LF2 | 1 | uint16 | R/W | Low frequency trip threshold 2 (mHz) |
| 62993 | 0xF611 | GP_F_LF2_Time | 1 | uint16 | R/W | Low frequency trip 2 time delay (ms) |
| 62994 | 0xF612 | GP_V_Reconnect | 1 | uint16 | R/W | Reconnect voltage threshold (V x10) |
| 62995 | 0xF613 | GP_F_Reconnect | 1 | uint16 | R/W | Reconnect frequency (mHz) |
| 62996 | 0xF614 | GP_Reconnect_Time | 1 | uint16 | R/W | Reconnect time delay (ms) |

---

*This document was generated from the official SolarEdge SunSpec Implementation Technical Note and the Power Control Open Protocol for SolarEdge Inverters Technical Note v1.3.*
