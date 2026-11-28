# Todo
## First Half
- [x] Check OpenRGB Availability
- [ ] Check OpenRGB Port
- [ ] Check OpenRGB TCP Connection
- [ ] Check OpenRGB SDK & Protocol Version

# Progress Statues
1. OpenRGB Availability
    The OpenRGB Is Available Started By ```AcerLightingService``` And Likely Is Use To Control The RGB, Though Is It Available Across All Predator Series Or Just Some Still Unknown.
   Detail:
   Command For Checking OpenRGB Appereance
   > ```Get-Process openrgb```

   And Resulting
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
   Resulting
   ```
    ProcessId      : 15512
    Name           : OpenRGB.exe
    ExecutablePath :
    CommandLine    :
    LaunchedBy     : AcerLightingService
    Owner          :
    CreationDate   : 28/11/2026 20:55:19
   ```
