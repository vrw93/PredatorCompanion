# Development Log
May Some Information Not Work/Different To Other Predator Version
> [!WARNING]
> Test Only Concluded To PHN16S-71

## First Half[The OpenRGB SDK Discovery]
- [x] [Check OpenRGB Availability](#OpenRGB-Avail)
- [x] [Check OpenRGB Port](#OpenRGB-Port)
- [x] [Check OpenRGB TCP Connection](#OpenRGB-TCPConnect)
- [x] [Check OpenRGB Protocol Version](#OpenRGB-SDKVer)
- [x] [Check OpenRGB SDK](#OpenRGB-SDK)
## Second Half[The SDK Testing]
- [x] [Get Device/Controller Count](#OpenRGB-DCount)
- [x] [Get Device/Controller Data](#OpenRGB-DData)
- [x] [Try To Change The RGB Color](#OpenRGB-CColor)
- [x] [Test Simple Animation](#OpenRGB-Anim)
## [Third Half[The Core]](#Third-Half)
- [~] Build Core Program
- [~] Make Send Packet Helper
- [~] Make Simple RGB Engine
- [~] Make Simple Interface Using CLI
- [ ] Make Custom RGB Animation
## Fourth Half[The UI]
- [ ] Make GUI

# Progress Statues
---
## First Half
<a name="OpenRGB-Avail"></a>
1. OpenRGB Availability


   The OpenRGB Is Available Started By ```AcerLightingService``` And Likely Is Use To Control The RGB, Though Is It Available Across All Predator Series Or Just Some Still Unknown.

   Detail: Command For Checking OpenRGB Appereance
   > ```Get-Process openrgb```

   And Resulting:
   ```
   NPM(K)    PM(M)      WS(M)     CPU(s)      Id  SI ProcessName
   ------    -----      -----     ------      --  -- -----------
       22     6,87      20,15       0,00   15512   1 OpenRGB
   ```
   Checking The Parrent/More Information
    >     Get-CimInstance Win32_Process | Where-Object { $_.Name -like "*OpenRGB*" } | Select-Object `
    >     ProcessId,
    >     Name,
    >     ExecutablePath,
    >     CommandLine,
    >     @{Name="LaunchedBy";Expression={(Get-Process -Id $_.ParentProcessId -ErrorAction SilentlyContinue).Name}},
    >     @{Name="Owner";Expression={($_ | Invoke-CimMethod -MethodName GetOwner).User}},
    >     CreationDate | Format-List
   Resulting:
   ```
    ProcessId      : 15512
    Name           : OpenRGB.exe
    ExecutablePath :
    CommandLine    :
    LaunchedBy     : AcerLightingService
    Owner          :
    CreationDate   : 28/11/2026 20:55:19
   ```

<a name="OpenRGB-Port"></a>
2. OpenRGB Port

   OpenRGB In This Case Use Default `6742` Ports And Likely Use TCP Connection.

   Detail: Command For Port Checking
   > `get-nettcpconnection -owningprocess 15512`
   
   Resulting:
   ```
   LocalAddress                        LocalPort RemoteAddress                       RemotePort State       AppliedSetting
    ------------                        --------- -------------                       ---------- -----       --------------
    127.0.0.1                           6742      127.0.0.1                           60481      Established Internet
    0.0.0.0                             6742      0.0.0.0                             0          Listen
   ```

<a name="OpenRGB-TCPConnect"></a>
3. OpenRGB TCP Connection
   
   OpenRGB Had Open Port `6742` And Indeed Use For SDK Connection The Test On [PC.CLI.OpenRGBTest](/src/PC.CLI/OpenRGBTest.cs) Show.

   ```
   dotnet run
   ========= Testing Begin ========
   ==== Testing TCP Connection ====
   Success Connecting To 127.0.0.1:6742
   ```

<a name="OpenRGB-SDKVer"></a>
4. OpenRGB SDK Procotol Version
   After Some Tinkering, I Found On [Docs](https://github.com/CalcProgrammer1/OpenRGB/blob/master/Documentation/OpenRGBSDK.md) That There Are Specific Header For OpenRGB And That is 16 Byte Of Data
   | Size | Format       | Name        | Description         |
   | ---- | ------------ | ----------- | ------------------- |
   | 4    | char[4]      | pkt_magic   | Magic value, "ORGB" |
   | 4    | unsigned int | pkt_dev_id  | Device ID           |
   | 4    | unsigned int | pkt_id      | Packet ID           |
   | 4    | unsigned int | pkt_size    | Packet Size         |

   Its My First Time Using TCP/IP, I Found That I Need To Use Buffer And BinaryPrimitive To Change Humman Text To Native "Computer Text", The Documentation Say Size Is 4 So Im Assuming I Need 32 Bit One.
   According To [DotNet Docs](https://learn.microsoft.com/en-us/dotnet/api/system.buffers.binary.binaryprimitives?view=net-11.0), I Can Use ``WriteInt32LittleEndian(Span<Byte>, Int32)`` For It.
   For SDK Protocol Version The [Docs](https://github.com/CalcProgrammer1/OpenRGB/blob/master/Documentation/OpenRGBSDK.md) ~Also Mention That The Response Will 4 Byte Long of UnasignInt~ Turns Out The Server Did Response 4 Byte Of Data But Also 16 Byte Of Header SO It Should Be 20 Byte Of Buffer.
   After Updating The [PC.CLI.OpenRGBTest](/src/PC.CLI/OpenRGBTest.cs) Its Show:
   ```
   > dotnet run
   ========= Testing Begin ========
   ==== Testing TCP Connection ====
   Success Connecting To 127.0.0.1:6742
   ===== Protocols HandShake =====
   Protocols Version: 3
   ```
   Which Mean We Need To Use SDK Version 3 And Prove That The TCP Is Use For SDK Handshake.
<a name="OpenRGB-SDK"></a>
5. OpenRGB Server SDK Is Available And Accessed By localhost:6742 Or *:60481 For Remote.

> [!NOTE]
> On My Particular Predators PHN16S-71 It Used OpenRGB Protocol 3 Which Might Different To Other Predator Series

---
## Second Half
<a name="OpenRGB-DCount"></a>
1. Getting Device Count
   From Here Things Get Easier Because TCP Connection Is Just Like Checking The Protocol Version The Difference Is The `Packet Id` Is Now `0`
   ```
   ====== Device Detail Info ======
   Device Count: 3
   ```
   From That We Got 3 Device My Prediction Is Keyboar, Back Logo, And Mode Key.

<a name="OpenRGB-DData"></a>
2. Getting Device Data
   Here Things Might Be Little Complicated.
   - Getting Device Meta Data & Modes
     After Some Tinkering With C# And OpenRGB SDK I Found Some Good Information. [Click To See The Code](/src/PC.CLI/OpenRGBTest.cs).
     ```
      dotnet run
      ========= Testing Begin ========
      ==== Testing TCP Connection ====
      Success Connecting To 127.0.0.1:6742
      ===== Protocols HandShake ======
      Protocols Version: 3
      ====== Device Detail Info ======
      Device Count: 3
      
      ====== Reading Device 0 ========
      Device Type: 5
      Name : AcerHIDKeyboard Device
      Vendor : acer
      Description : acer HID Keyboard Device
      Number Of Mode: 10
      Active Mode : 5
      ============= Modes ================
      ==== Mode 0 ====
      Mode Name : Direct
      NumColor:0
      Skiping 0 Color Mode Current Pointer -> 141
      ==== Mode 1 ====
      Mode Name : STATIC
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 2 ====
      Mode Name : BREATHING
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 3 ====
      Mode Name : NEON
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 4 ====
      Mode Name : OPMODE
      NumColor:1
      Color: 0, 174, 199
      ==== Mode 5 ====
      Mode Name : WAVE
      NumColor:1
      Color: 0, 174, 199
      ==== Mode 6 ====
      Mode Name : SHIFTING
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 7 ====
      Mode Name : ZOOM
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 8 ====
      Mode Name : METEOR
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 9 ====
      Mode Name : TWINKLING
      NumColor:1
      Color: 0, 0, 0
      
      ====== Reading Device 1 ========
      Device Type: 11
      Name : AcerHIDModeKeyLED Device
      Vendor : acer
      Description : acer HID Mode Key LED Device
      Number Of Mode: 5
      Active Mode : 4
      ============= Modes ================
      ==== Mode 0 ====
      Mode Name : Direct
      NumColor:0
      Skiping 0 Color Mode Current Pointer -> 147
      ==== Mode 1 ====
      Mode Name : STATIC
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 2 ====
      Mode Name : BREATHING
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 3 ====
      Mode Name : NEON
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 4 ====
      Mode Name : OPMODE
      NumColor:1
      Color: 0, 174, 199
      
      ====== Reading Device 2 ========
      Device Type: 11
      Name : AcerHIDCoverLogoLED Device
      Vendor : acer
      Description : acer HID Cover Logo LED Device
      Number Of Mode: 5
      Active Mode : 3
      ============= Modes ================
      ==== Mode 0 ====
      Mode Name : Direct
      NumColor:0
      Skiping 0 Color Mode Current Pointer -> 151
      ==== Mode 1 ====
      Mode Name : STATIC
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 2 ====
      Mode Name : BREATHING
      NumColor:1
      Color: 0, 0, 0
      ==== Mode 3 ====
      Mode Name : NEON
      NumColor:1
      Color: 100, 63, 255
      ==== Mode 4 ====
      Mode Name : OPMODE
      NumColor:1
      Color: 0, 174, 199
     ```
     That Mean My Prediction Are Correct Also Found Factory Preset Animation But The Most Important One Is Direct Mode. Direct Mode Is Use To Control The Value Of Color For Each Led Indiviually WIthout Relying On Pre-made Animation.
   - Getting Zone & Leds
      After Tinkering Around I Found That The 4 Zone Keyboard Is Only 1 Zone But 4 Leds, [Click To See The Code](/src/PC.CLI/OpenRGBTest.cs).
      ```
      ============= Zones =============
      Total Zone: 1
      Name: Keyboard Backlight zone
      Type : 1
      Led Min : 4
      Led Max : 4
      Led Count : 4
      Matrix : 0
      =============== Leds =============
      Total Leds: 4
      Name: Keyboard Backlight zone 1
      Name: Keyboard Backlight zone 2
      Name: Keyboard Backlight zone 3
      Name: Keyboard Backlight zone 4
      ```
      And Other Only Had 1 Zone 1 Led
      ```
      ============= Zones =============
      Total Zone: 1
      Name: Cover Logo LED
      Type : 0
      Led Min : 1
      Led Max : 1
      Led Count : 1
      Matrix : 0
      =============== Leds =============
      Total Leds: 1
      Name: Cover Logo LED 1
      ```
      ```
      ============= Zones =============
      Total Zone: 1
      Name: Mode Key LED
      Type : 0
      Led Min : 1
      Led Max : 1
      Led Count : 1
      Matrix : 0
      =============== Leds =============
      Total Leds: 1
      Name: Mode Key LED 1
      ```

<a name="OpenRGB-CColor"></a>
3. Change Color
   After Looking On [OpenRGB Source Code](https://github.com/CalcProgrammer1/OpenRGB/blob/master/RGBController/RGBController.cpp) Looks Like We Need To Called Packet Id `1100` To Called `SetCutommode()`
   ```C
   void RGBController::SetCustomMode()
   {
      /*-----------------------------------------------------*\
      | Search the Controller's mode list for a suitable      |
      | per-LED custom mode in the following order:           |
      | 1.    Direct                                          |
      | 2.    Custom                                          |
      | 3.    Static                                          |
      \*-----------------------------------------------------*/
      #define NUM_CUSTOM_MODE_NAMES 3

      const std::string custom_mode_names[] =
      {
         "Direct",
         "Custom",
         "Static"
      };

      for(unsigned int custom_mode_idx = 0; custom_mode_idx < NUM_CUSTOM_MODE_NAMES; custom_mode_idx++)
      {
         for(unsigned int mode_idx = 0; mode_idx < modes.size(); mode_idx++)
         {
               if((modes[mode_idx].name == custom_mode_names[custom_mode_idx])
               && ((modes[mode_idx].color_mode == MODE_COLORS_PER_LED)
               || (modes[mode_idx].color_mode == MODE_COLORS_MODE_SPECIFIC)))
               {
                  SetActiveMode(mode_idx);
                  UpdateMode();
                  return;
               }
         }
      }
   }
   ```
   After That We Can Called Packet Id `1050` For Multiple Led Update And `1052` For Single Led Update.
   The Payload For Color Is 4 Byte Of Color Data 0-2 Is RGB In Order And 1 Byte Of Padding/Empty Byte.
   ```C#
   payload2[6] = 0; //red
   payload2[7] = 255; //green
   payload2[8] = 0; //blue
   ```
   The Result Is Great The Color On Keyboard And Cover Is Changeable ~But Mode Key Is Not, Still Unkown Why~ (Resolve By It Self IDK How). [See The Code](/src/PC.CLI/OpenRGBTest.cs).

<a name="OpenRGB-Anim"></a>
4. Animation
   After Some Testing The Pooling Rate[Update Rate] Is Max At 200ms More Than That Then OpenRGB Server Make Something Weird. Moreover On Some Scenario PredatorSense Is Interupting The Direct Mode And Change It Something Else, We Need To Somehow Limit PredatorSense. [See The Code](/src/PC.CLI/OpenRGBTest.cs).
   ```C#
   //Animation
   Console.WriteLine("==== Testing Simple Led Animation ====");

   int multipler = 0;
   for(int i = 0; i < 50; i++)
   {
      byte[] payload3 = new byte[22];
      BinaryPrimitives.WriteInt32LittleEndian(payload3.AsSpan(0, 4), payload3.Length);
      BinaryPrimitives.WriteInt16LittleEndian(payload3.AsSpan(4, 2), 4);

      int _offset = 6;
      for(int a = 0; a < 4; a++)
      {
         payload3[_offset] = 0;
         payload3[_offset + 1] = 0;
         payload3[_offset + 2] = 0;
         _offset += 4;
      }

      if (multipler > 3)
         multipler = 0;

      int colorOffset = 6 + (4 * multipler);

      if (colorOffset > 18)
         colorOffset = 6;

      payload3[colorOffset] = 255;
      payload3[colorOffset + 2] = 255;

      SendPacket(_deviceId, 1050, payload3);
      Console.WriteLine($"Color Offset: {colorOffset}");
      Console.WriteLine($"Multipler: {multipler}");
      multipler++;

      Thread.Sleep(200);
   }

   byte[] payload4 = new byte[22];
   BinaryPrimitives.WriteInt32LittleEndian(payload4.AsSpan(0, 4), payload4.Length);
   BinaryPrimitives.WriteInt16LittleEndian(payload4.AsSpan(4, 2), 4);

   int offset = 6;

   for(int i = 0; i < 4; i++)
   {
      payload4[offset] = 255;
      payload4[offset + 2] = 255;
      offset += 4;
   }

   SendPacket(_deviceId, 1050, payload4);
   ```

<a name="Third-Half"></a>
## Third Half
Building The Apps.
Firstly I Want To Make It CLI Only For The First Built So I Can Check Everything Is Running Like It Should Be Then After That Then I Will Built A GUI For It. Before Even Making The Interface I Want To Make Core API Etc First.


Current Apps Structure:
> [!IMPORTANT]
> Subject To Change.

```
PredatorCompanions/
├── Core
│   └── Models
│       └── RgbColor
├── API.RGB
│   └── ORGBLightConnectionHandler
│   └── ORGBClient
│   └── ORGBDeviceHandler
├── Module.RGB
│   └── Animation Engine
│   └── Color Engine
├── Apps
    └── CLI
```

1. Module.RGB Engine
   I Want To Make It Only As RGB Animation, Thats Mean It Need Loop So I Need To Search How To Eficiently Loop This. I Found That The Efficient & Correct Way Is Using [`Periodic Timer`](https://learn.microsoft.com/en-us/dotnet/api/system.threading.periodictimer?view=net-11.0) Its A Async Class So I Need To Learn How [Async](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/) Work In C# Dotnet.
   After  Learning That I Came Up With Simple [RGB Engine](src/PC.Modules.RGB/Engine.cs) That Cyle Through A Array Of Color Buffer.

2. Now Lets Make The Engine Actually Update The Leds.
   In My Mind I Would Make A Function Helper Name UpdateLedHandler So Modules Doesn't Know About How The TCP Packet Is Send To ORGB Server It Just Know To Called UpdateLedHandler. But I Realize That It Might Be Better If I Add Constructor To [Engine.cs](src/PC.Modules.RGB/Engine.cs) And New `ORGClient` And `ORGBDeviceHandler` As Entry Point For The Other Classes.
   Now I Just Notice That We Still Didn't Had `RGBColor Codecs`, And I Also Forget To Insert Stackalloc Change Notice From Before Using Plain Byte. Basicly I Came Across StackAlloc When I Trying To Search How To Use Array Efficiently Becase Array Is A Heap AKA Objects So It Caught GC And Found [StackAlloc](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/stackalloc).
   Im Adding New `DecodeRgbColors` function to ORGBDeviceHandler To Decode The RgbColor Class Into ORGB Byte Format.


   Current Code For Engine.cs
   ```C#
   using System;
   using PC.Core.Models;
   using PC.API.RGB;

   namespace PC.Modules.RGB;

   public class RgbEngine
   {
      private ORGBClient client;

      public RgbEngine(ORGBClient _client)
      {
         client = _client;
      }

      public async Task wave(int ledLen, float speed)
      {
         using var timer = new PeriodicTimer(TimeSpan.FromSeconds(speed));

         RgbColor[] colorBuffer =
         {
               new(255,0,0),
               new(0,255,0),
               new(0,0,255),
               new(255,0,255)
         };

         var leds = new RgbColor[ledLen];
         int step = 0;
         while(true)
         {
               for(int i = 0; i < ledLen; i++)
               {
                  int idx = (i + step) % colorBuffer.Length;

                  leds[i] = colorBuffer[idx];
                  //Console.WriteLine($"[{i}] ({leds[i].R},{leds[i].G},{leds[i].B})");
               }

               Console.WriteLine($"Step = {step}");
               step = (step + 1) % colorBuffer.Length;
               client.DeviceHandler.UpdateLeds(0, leds);
               await timer.WaitForNextTickAsync();
         }
      }
   }
   ```
   Now I Just Need To Add More Animation & Customization.
   I Change The Engine Architecture Instead Of Making Bunch Of Function Now I Divide It To 2. The Animation It Self And The Color.