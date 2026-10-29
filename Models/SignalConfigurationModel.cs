using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Device_Config_Tool.Models
{
    public class SignalConfigurationModel
    {
        // Device Info
        public string? DevID { get; set; }
        public string? DevName { get; set; }
        public string? SerialNo { get; set; }
        public string? SwVer { get; set; }
        public string? HwVer { get; set; }
        public DateOnly? FlashDt { get; set; }
        public string? DevicePartNo { get; set; }
        public string? CustomerName { get; set; }
        public string? TestIdType { get; set; }
        public string? TestId { get; set; }
        public string? SensorModel { get; set; }
        public string? CalibrationDate { get; set; }
        public bool Calibration { get; set; }
        public bool ReportToPendrive { get; set; }
        public bool SoftwareUpdate { get; set; }
        public string? ExtServer { get; set; }
        public string? ElpisServer { get; set; }
        public string? DevIP { get; set; }
        public string? DevPort { get; set; }
        public string? DevGateway { get; set; }
        public string? RTCTime { get; set; }
        public string? PostingTime { get; set; }
        public string? PPR { get; set; }
        // TCP Parameters
        public string? ServerIP { get; set; }
        public string? ServerPort { get; set; }
        // MQTT Parameters
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? ServerIpUrl { get; set; }
        public string? Port { get; set; }
        public string? TopicName { get; set; }
        //RTU selection
        public string? WifiUsername { get; set; }
        public string? WifiPassword { get; set; }
        public string? SatcomPostTime { get; set; }
        public string? SatcomMinStr { get; set; }
        public string? FourGPost { get; set; }
        public string? FourGMinStr { get; set; }
        public string? SetOffSetValue { get; set; }
        // Protocol Selection
        public string? Protocol { get; set; }
        public string? ModbusProtocol { get; set; }
        public string? SlaveID { get; set; }
        public string? Parity { get; set; }
        public string? BaudRate { get; set; }
        public string? DataBit { get; set; }
        public string? StopBit { get; set; }
        public string? ModbusServerIP { get; set; }
        public string? ModbusPortNo { get; set; }
        public int ChkMode { get; set; }
        // Modbus PLC polling
        public string? ModbusInterval { get; set; }
        public string? PlcCount { get; set; }

        /// <summary>
        /// The four PLCs the device can poll. Always four entries, however many the operator has
        /// chosen: PlcCount says how many of them are in use, and only those are sent.
        /// </summary>
        public PlcConfiguration[] Plcs { get; set; } =
            { new PlcConfiguration(), new PlcConfiguration(), new PlcConfiguration(), new PlcConfiguration() };
        //Elapsed config selection
        public string? ChannelSelection { get; set; }
        public string? BuzzTime { get; set; }
        public string? ElapsedTime { get; set; }
        public string? NonBuzzStTime { get; set; }
        public string? NonBuzzEndTime { get; set; }
        public string? ContinousBuzz { get; set; }
        public string? BuzzTimeCold { get; set; }
        public string? ElapsedTimeCold { get; set; }
        public string? NonBuzzStCold { get; set; }
        public string? NonBuzzEndCold { get; set; }
        public string? ContinousBuzzCold { get; set; }
        public string? CycleCount { get; set; }
        public string? ScanInterval { get; set; }
        public string? TestStandard { get; set; }
        public string? LogOption { get; set; }
        public bool MenuDriven { get; set; }
        // Device
        public string? DeviceName { get; set; }
        public string? DeviceID { get; set; }
        // Connectivity
        public string? LocalIP { get; set; }
        public string? RemoteIP { get; set; }
        public string? LocalGateway { get; set; }
        public string? LocalNetmask { get; set; }
        public string? RemotePort { get; set; }
        public string? VasProtocol { get; set; }
        // ADC
        public string? Frequency { get; set; }
        public string? IntervalMSec { get; set; }
        public string? DurationMSec { get; set; }
        public string? Channels { get; set; }
        public string? AcqusitionTrigger { get; set; }
        public string? AcqusitionCant { get; set; }
        //modConfig
        public string? RS232_Enable { get; set; }
        public string? RS232_Name { get; set; }
        public string? RS232_BaudRate { get; set; }
        public string? RS232_Parity { get; set; }
        public string? RS232_DataBit { get; set; }
        public string? RS232_StopBit { get; set; }
        //temp
        public string? RS485_Enable { get; set; }
        public string? RS485_Name { get; set; }
        public string? RS485_BaudRate { get; set; }
        public string? RS485_Parity { get; set; }
        public string? RS485_DataBit { get; set; }
        public string? RS485_StopBit { get; set; }
        //ADC Test
        public string? SignalZero { get; set; }
        public string? SignalOne { get; set; }
        public string? SignalTwo { get; set; }
        public string? SignalThree { get; set; }
        public string? GainZero { get; set; }
        public string? GainOne { get; set; }
        public string? GainTwo { get; set; }
        public string? GainThree { get; set; }
        public string? OffsetZero { get; set; }
        public string? OffsetOne { get; set; }
        public string? OffsetTwo { get; set; }
        public string? OffsetThree { get; set; }
        public string? VoltageMax { get; set; }
        public string? VoltageMin { get; set; }
        public string? GainMax { get; set; }
        public string? GainMin { get; set; }
        public string? RmsCalculation { get; set; }
        //SignalsList
        public string? SignalLists { get; set; }
        public string? SignalList1 { get; set; }
        public string? SignalList2 { get; set; }
        public string? SignalList3 { get; set; }
        public string? SignalList4 { get; set; }
        public string? SignalList5 { get; set; }
        public string? SignalList6 { get; set; }
        public string? SignalList7 { get; set; }
        public string? SignalList8 { get; set; }
        public string? SignalList9 { get; set; }
        public string? SignalList10 { get; set; }
    }

    /// <summary>One PLC the device polls over Modbus.</summary>
    public class PlcConfiguration
    {
        /// <summary>How many function-code entries one PLC can hold.</summary>
        public const int MaxEntries = 4;

        public string? SlaveId { get; set; }

        /// <summary>
        /// The reads this PLC performs. Each entry is one function code with its own start address
        /// and register count, so a PLC can poll several areas - inputs, outputs and registers - in
        /// the same cycle. Entries left blank are not sent.
        /// </summary>
        public PlcEntry[] Entries { get; set; } =
            { new PlcEntry(), new PlcEntry(), new PlcEntry(), new PlcEntry() };

        /// <summary>
        /// What the device says about this PLC: ON, OFF, EXC, WAIT or "-". Reported by the device
        /// only - the firmware ignores it if it is sent back in a save packet.
        /// </summary>
        public string? Status { get; set; }

    }

    /// <summary>One read a PLC performs: a function code, where it starts and how much it covers.</summary>
    public class PlcEntry
    {
        public string? FunctionCode { get; set; }
        public string? StartAddress { get; set; }
        public string? RegisterCount { get; set; }

        public bool HasValues =>
            !string.IsNullOrWhiteSpace(FunctionCode)
            || !string.IsNullOrWhiteSpace(StartAddress)
            || !string.IsNullOrWhiteSpace(RegisterCount);
    }
}
