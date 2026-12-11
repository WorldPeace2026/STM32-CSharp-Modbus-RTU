# 🔌 STM32-CSharp-Modbus-RTU — 工业级 C# 上位机主站与 STM32 从站 Modbus-RTU 通信全栈实践

[![Master](https://img.shields.io/badge/Master-C%23%20WinForms%20(.NET)-512BD4?style=flat-square&logo=dotnet)](https://github.com/WorldPeace2026/STM32-CSharp-Modbus-RTU)
[![Slave](https://img.shields.io/badge/Slave-STM32F103%20(HAL%20%2B%20ADC%20%2B%20UART)-03234B?style=flat-square&logo=stmicroelectronics)](https://github.com/WorldPeace2026/STM32-CSharp-Modbus-RTU)
[![Protocol](https://img.shields.io/badge/Protocol-Modbus--RTU%20(0x03%20%2F%200x06%20%2B%20CRC16)-0A66C2?style=flat-square)](https://github.com/WorldPeace2026/STM32-CSharp-Modbus-RTU)
[![Simulation](https://img.shields.io/badge/Co--Simulation-Proteus%208%20%2B%20Virtual%20COM-2EA44F?style=flat-square)](https://github.com/WorldPeace2026/STM32-CSharp-Modbus-RTU)

本项目完整实现了工业自动化现场最经典的 **“PC 上位机主站（Master） + MCU 嵌入式从站（Slave）” Modbus-RTU 串行总线闭环系统**，涵盖 **C# WinForms 串口监控主站**、**STM32F103 数据采集与寄存器映射从站固件** 以及 **Proteus 硬件联合仿真电路**。

---

## 🔄 主从通信系统架构

```mermaid
sequenceDiagram
    participant Master as C# WinForms 上位机主站<br/>(查表法 CRC16 + 帧静默超时定界)
    participant Bus as RS232 / UART 串行总线<br/>(Modbus-RTU 二进制帧)
    participant Slave as STM32F103 从站 (Addr=0x01)<br/>(0xA001 多项式 CRC16 + 保持寄存器组)
    participant IO as 板载外设<br/>(12-bit ADC 电压 & 按键 GPIO)

    IO->>Slave: 1. 实时刷新 ADC 采样电压(IEEE-754 Float)与消抖按键状态至 40001..40005
    Master->>Bus: 2. 下发 0x03 读保持寄存器 / 0x06 写单寄存器请求帧 [Addr][Func][RegHi][RegLo][Cnt/Val][CRCLo][CRCHi]
    Bus->>Slave: 3. UART 中断逐字节接收并校验从站地址与 CRC-16
    Slave-->>Bus: 4. 组装大端序寄存器数据 + 小端序 CRC-16 应答帧
    Bus-->>Master: 5. 4ms 帧间静默定时器判定帧结束 -> CRC-16 核验 -> UI 十六进制报文与寄存器数值解析展示
```

---

## ✨ 核心工程亮点

### 1. C# WinForms 上位机主站（`master-csharp/`）
- **帧间静默超时定界（Silent-Interval Framing）**：基于定时器追踪接收缓冲区指针增量，当连续静默周期未收到新字节时判定一帧完整的 Modbus-RTU 报文接收完毕，有效防止串口分片断帧。
- **双字节高低位查表法 `CRC-16`（`CRC_Check.cs`）**：预计算 256 项 `TabModBusCrcH / TabModBusCrcL` 查表数组，实现 `O(N)` 零位运算开销的高速帧校验。
- **功能码编解码与可视化调试**：完整支持 **`0x03`（读多个保持寄存器）** 与 **`0x06`（预置单个保持寄存器）** 请求构造、原始 Hex 报文抓包展示与寄存器物理值解析。

### 2. STM32F103 下位机从站（`slave-stm32/`）
- **`IEEE-754` 32 位浮点数跨寄存器联合体映射**：利用 C 语言 `union { float f; uint16_t u16[2]; }` 将 `ADC1` 自校准 12 位模拟电压（`0 ~ 3.30 V`）无损拆分为两个 16 位保持寄存器（`40001` 低字、`40002` 高字）。
- **多项式 `0xA001` 位移法 `CRC-16` 校验**：在资源受限的 MCU 侧采用零查表 Flash 占用的移位异或算法校验请求帧并封装应答帧，对地址不符、帧长 `< 5 Bytes` 或 CRC 校验异常的干扰帧静默丢弃。
- **仿真与真机时钟兼容优化**：针对 Proteus Cortex-M3 仿真模型 PLL 倍频时钟偏差问题，显式配置 `8 MHz HSI` 直驱总线以确保 UART 波特率零误码。

---

## 📋 从站保持寄存器映射表（Slave ID = `0x01`）

| 寄存器偏移 | Modbus 地址 | 读写权限 | 数据类型 | 物理含义说明 |
| :--- | :--- | :--- | :--- | :--- |
| `Modbus_register[0]` | `40001` | `R` | `uint16` (`Float Lo`) | `ADC1` 实时采样电压（IEEE-754 单精度浮点数低 16 位） |
| `Modbus_register[1]` | `40002` | `R` | `uint16` (`Float Hi`) | `ADC1` 实时采样电压（IEEE-754 单精度浮点数高 16 位） |
| `Modbus_register[2]` | `40003` | `R` | `uint16` (`0 / 1`) | `KEY0 (PA4)` 20ms 消抖数字输入状态 |
| `Modbus_register[3]` | `40004` | `R` | `uint16` (`0 / 1`) | `KEY1 (PA5)` 20ms 消抖数字输入状态 |
| `Modbus_register[4]` | `40005` | `R` | `uint16` (`0 / 1`) | `KEY2 (PA6)` 20ms 消抖数字输入状态 |
| `Modbus_register[5..9]` | `40006 ~ 40010` | `R / W` | `uint16` | 上位机 `0x06` 功能码远程控制与参数下发保持寄存器 |

---

## 📂 目录结构

```text
├── master-csharp/                 # C# WinForms Modbus-RTU 上位机主站源码
│   ├── CRC_Check.cs               # 查表法 Modbus CRC-16 校验模块
│   ├── Form1.cs / Form1.Designer.cs # 串口管理、静默帧定界与 0x03/0x06 解析界面
│   └── MODBUS_RTU.sln             # Visual Studio 解决方案
├── slave-stm32/                   # STM32F103 HAL 库 Modbus-RTU 从站固件
│   ├── Inc/ & Src/                # main.c (CRC16 / 0x03 / 0x06 / ADC+GPIO 采集)
│   ├── Drivers/                   # STM32F1xx HAL & CMSIS 驱动
│   ├── MDK-ARM/                   # Keil MDK-ARM v5 工程文件
│   └── usart_Modbus_test.ioc      # STM32CubeMX 外设配置文件
└── simulation/
    └── USART_Modbus_Clean.pdsprj  # Proteus 8 硬件电路与 COMPIM 串口联合仿真工程
```

---

## 🚀 快速联调步骤

1. **下位机编译**：使用 **Keil uVision 5** 打开 `slave-stm32/MDK-ARM/usart_Modbus_test.uvprojx` 编译生成 `.hex`，烧录至 STM32 开发板或在 `simulation/USART_Modbus_Clean.pdsprj` 中加载运行。
2. **上位机启动**：使用 **Visual Studio 2022** 打开 `master-csharp/MODBUS_RTU.sln` 编译运行。
3. **串口连接**：通过 USB-TTL（或虚拟串口对 `COM1 <-> COM2` 连接 Proteus `COMPIM`）配置相同波特率（如 `9600 8N1`），即可在上位机发起 `0x03` 轮询读取电压/按键状态及 `0x06` 寄存器写入测试。
