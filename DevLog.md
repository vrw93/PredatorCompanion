# Development Log
May Some Information Not Work/Different To Other Predator Version
> [!WARNING]
> Test Only Concluded To PHN16S-71

## First Half[The OpenRGB SDK Dicovery]
- [x] Check OpenRGB Availability
- [x] Check OpenRGB Port
- [x] Check OpenRGB TCP Connection
- [x] Check OpenRGB Protocol Version
- [x] Check OpenRGB SDK
## Second Half[The SDK Testing]
- [x] Get Device/Controller Count
- [ ] Get Device/Controller Data
- [ ] Try To Change The RGB Color(Might Need To See How Acer Implemented It)

# Progress Statues
---
## First Half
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

2. OpenRGB Port

   OpenRGB In This Case Use Default ``6742`` Ports And Likely Use TCP Connection.

   Detail: Command For Port Checking
   > ``get-nettcpconnection -owningprocess 15512``
   
   Resulting:
   ```
   LocalAddress                        LocalPort RemoteAddress                       RemotePort State       AppliedSetting
    ------------                        --------- -------------                       ---------- -----       --------------
    127.0.0.1                           6742      127.0.0.1                           60481      Established Internet
    0.0.0.0                             6742      0.0.0.0                             0          Listen
   ```

3. OpenRGB TCP Connection
   
   OpenRGB Had Open Port ``6742`` And Indeed Use For SDK Connection The Test On [PC.CLI.OpenRGBTest](/src/PC.CLI/OpenRGBTest.cs) Show.

   ```
   dotnet run
   ========= Testing Begin ========
   ==== Testing TCP Connection ====
   Success Connecting To 127.0.0.1:6742
   ```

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
5. OpenRGB Server SDK Is Available And Accessed By localhost:6742 Or *:60481 For Remote.

   > [!NOTE]
   > On My Particular Predators PHN16S-71 It Used OpenRGB Protocol 3 Which Might Different To Other Predator Series

---
## Second Half
1. Getting Device Count
   From Here Things Get Easier Because TCP Connection Is Just Like Checking The Protocol Version The Difference Is The `Packet Id` Is Now `0`
   ```
   ====== Device Detail Info ======
   Device Count: 3
   ```
   From That We Got 3 Device My Prediction Is Keyboar, Back Logo, And Mode Key.

2. Getting Device Data
   Here Things Might Be Little Complicated