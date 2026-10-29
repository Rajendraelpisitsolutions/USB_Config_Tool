# Device Configuration Software

Windows tool for configuring Elpis IoT gateways over USB. It reads a device's settings over a
serial link, shows them on one screen, and writes them back in a single packet.

Built with .NET 6 and Windows Forms. Version 1.1.0.

## What it does

Plug a device in and the tool finds it, asks it for its configuration, and fills the tabs. Change
what you need, press **Update**, and everything goes back to the device in one save. The console
prints the handshake, the packet that went out, how many chunks it took and the device's
acknowledgement, so a failed save can be read rather than guessed at.

| Tab | Covers |
| --- | --- |
| Device Info | Identity, firmware and hardware versions, flash date |
| Device Config | IP, port, gateway, RTC, posting time, PPR, software update flag |
| Network Config | TCP, MQTT, WiFi or SATCOM, with the fields each protocol needs |
| Modbus Config | RTU and TCP parameters, and the PLC poll list |
| ElapsedTime | Buzzer and elapsed-time windows |
| Application, VAS, N58, Signal | Per-product settings |
| Logging | What the device reports while connected |

## PLC configuration

The Modbus tab configures up to four PLCs. Each one is a Modbus slave read across four memory
areas, every area with its own start address and register count:

| Area | Function code | Start address | Registers |
| --- | --- | --- | --- |
| X inputs | 02 | 101025 | 378 |
| Y outputs | 01 | 001281 | 378 |
| M bits | 01 | 002049 | 4096 |
| D registers | 03 | 404097 | 4096 |

The function code belongs to the area and is shown read-only. Start address and register count are
yours to set. A status light per PLC follows what the device reports — green when the PLC answers,
red when it does not, orange on an exception, grey when it has not been read yet.

### On the wire

One key per PLC, named by its slave id, holding that PLC's four reads in area order:

```
Interval_ms>200
PLC_Count>2
PLC1>02:101025:378;01:001281:378;01:002049:4096;03:404097:4096
PLC2>02:101025:378;01:001281:378;01:002049:4096;03:404097:4096
```

The number in the key is the slave id, which is unique, so the key says which PLC the values belong
to. Groups are positional — first X, then Y, M, D — and an area a PLC does not read sends an empty
group, keeping every other read in its own slot. Fields are colon separated because the packet
separates its own `Key>Value` pairs with commas.

Four PLCs cost 6 keys and 259 bytes, against 58 keys and 1139 bytes for a key per value. At 64
bytes every 300 ms that is five pieces instead of eighteen.

The device reports its status separately and the tool never sends it back:

```
PLC1_Status>ON   PLC2_Status>OFF   PLC3_Status>EXC   PLC4_Status>-
#PMLED$  ->  #PMLED;<count>;<PLC1>,<PLC2>,<PLC3>,<PLC4>$
```

## Per-device settings

Four keys in `App.config`, all looked up by `DevID`, `Device_ID` or the USB product id. A device
with no entry gets the default behaviour, so adding one never disturbs the others.

```xml
<!-- The page opened from the About link -->
<add key="Url_ET3100_2418_003"   value="https://elpis.elpisitsolutions.com/home" />

<!-- The picture shown beside the device information -->
<add key="Image_ET3100_2418_003" value="Images\mdaq_lite_eg6281.png" />

<!-- The tabs this device shows. Hidden tabs give their width back to the rest.
     Device Info is always shown. -->
<add key="Tabs_ET3100_2418_003"  value="DeviceConfig,Network,Modbus,Logging,Update" />

<!-- Parameters to leave out. The label beside a hidden field goes with it and the row closes up. -->
<add key="HideFields_ET3100_2418_003" value="edit_PPR,txt_SatcomPostTime" />
```

Images live in `Images/` and ship with the build automatically — drop a file in, reference it by
name, done.

## Building

```
dotnet build -c Release
```

For a copy that runs on a machine without .NET installed:

```
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o <folder>
```

## Layout

```
Config/     one control per tab, plus DeviceFieldVisibility for the per-device hiding
Service/    USB_communication (discovery, handshake, parsing) and USBUtility (port helpers)
Models/     the configuration the tool reads and writes
Images/     per-device pictures, shipped with the build
Login/      sign-in
```

## Notes for the firmware side

The PLC block form — `PLC<slaveId>>fn:start:registers;…` with four positional groups — is this
tool's proposal and needs confirming before a build goes to a device in the field. The tool still
*reads* the older per-value keys (`PLC1_E1_FnCode` and the rest), so a device on older firmware
still displays correctly, but saves now go out in the block form only.
