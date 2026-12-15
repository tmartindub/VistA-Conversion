[CmdletBinding()]
param(
    [Parameter(Mandatory)] [ValidateRange(1, 2147483647)] [int]$BroadRoleId,
    [Parameter(Mandatory)] [ValidateRange(1, 2147483647)] [int]$LimitedRoleId,
    [string]$CacheSession = 'C:\CacheDev\bin\Csession.exe',
    [string]$Instance = 'CACHEDEV',
    [string]$Namespace = 'TOU',
    [string]$OutputPath
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$publishedPath = Join-Path (Split-Path -Parent $PSScriptRoot) 'export\VistA-option-coverage.csv'
if ($BroadRoleId -eq $LimitedRoleId) {
    throw 'Select two distinct approved test roles.'
}
if ($OutputPath -and
    $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputPath) -ieq $publishedPath) {
    throw 'Choose a separate output file for the live audit.'
}

function Read-CacheAudit([string[]]$Commands, [string]$CompletionMarker) {
    $records = @($Commands | & $CacheSession $Instance -U $Namespace)
    if (-not ($records -contains $CompletionMarker)) {
        throw 'The TOU inventory did not return its completion marker. Check the installed menu routines and test account status.'
    }
    return $records
}

function Get-MenuPath(
    [int]$Start, [string]$StartPath, [hashtable]$Graph, [hashtable]$Catalog,
    [hashtable]$Access, [int[]]$Excluded = @()
) {
    $paths = @{}
    if ($Start -and -not $Catalog.ContainsKey($Start)) { return $paths }
    if ($Access -and $Start -and -not $Access[$Start]) { return $paths }

    $pending = [System.Collections.Generic.Queue[int]]::new()
    $paths[$Start] = $StartPath
    $pending.Enqueue($Start)
    while ($pending.Count) {
        $parent = $pending.Dequeue()
        if ($parent -and $Catalog[$parent].Type -ne 'M') { continue }
        foreach ($edge in $Graph[$parent]) {
            $child = $edge.Option
            if ($child -in $Excluded -or $paths.ContainsKey($child) -or -not $Catalog.ContainsKey($child)) { continue }
            if ($Access -and -not $Access[$child]) { continue }

            $path = if ($paths[$parent]) { "$($paths[$parent]),$($edge.Id)" } else { [string]$edge.Id }
            if ($Catalog[$child].Type -eq 'M' -and $path.Length -gt 900 -and $Access) { continue }
            $paths[$child] = $path
            $pending.Enqueue($child)
        }
    }
    return $paths
}

$inventoryCommands = @'
S U="^",DT=$$DT^XLFDT
S I=0 F  S I=$O(^DIC(19,I)) Q:'I  S N=$G(^DIC(19,I,0)) I $P(N,U)'="" W !,"OPT|",I,"|",$$CELL^ZVCMENU($P(N,U),80),"|",$$CELL^ZVCMENU($P(N,U,2),80),"|",$P(N,U,4)
S I=0 F  S I=$O(^DIC(19,I)) Q:'I  I $D(^DIC(19,I,10)) S E=0 F  S E=$O(^DIC(19,I,10,E)) Q:'E  S N=$G(^DIC(19,I,10,E,0)) I +N W !,"EDGE|",I,"|",E,"|",+N,"|",$$CELL^ZVCMENU($P(N,U,2),4)
W !,"END|inventory",!
H
'@
$catalog = @{}
$graph = @{}
$core = 0
foreach ($record in (Read-CacheAudit ($inventoryCommands -split '\r?\n') 'END|inventory')) {
    $fields = $record -split '\|'
    switch ($fields[0]) {
        'OPT' {
            $id = [int]$fields[1]
            $catalog[$id] = [pscustomobject]@{ Name = $fields[2]; Label = $fields[3]; Type = $fields[4] }
            if ($fields[2] -eq 'XUCORE') { $core = $id }
        }
        'EDGE' {
            $parent = [int]$fields[1]
            if (-not $graph.ContainsKey($parent)) { $graph[$parent] = [System.Collections.Generic.List[object]]::new() }
            $graph[$parent].Add([pscustomobject]@{ Id = [int]$fields[2]; Option = [int]$fields[3]; Synonym = $fields[4] })
        }
    }
}
if (-not $core -or -not $graph.ContainsKey($core)) {
    throw 'The installed XUCORE option or its menu edges could not be read.'
}

$roleResults = @{}
foreach ($role in 'Broad', 'Limited') {
    $roleId = if ($role -eq 'Broad') { $BroadRoleId } else { $LimitedRoleId }
    $roleCommands = @'
S U="^",DT=$$DT^XLFDT,DUZ=APPROVEDROLE
I +$$ACTIVE^XUSER(DUZ)'>0 W !,"END|inactive",! H
F G="P","S","C" S T=$$ROOT^ZVCMENU(G,.R,.L) I T="OK" W !,"ROOT|",G,"|",R
S E=0 F  S E=$$NEXTEDGE^ZVCMENU(0,E) Q:'E  S N=$$EDGENODE^ZVCMENU(0,E) I +N W !,"SECONDARY|",E,"|",+N
S I=0 F  S I=$O(^DIC(19,I)) Q:'I  S N=$G(^DIC(19,I,0)),T=$P(N,U,4) I $P(N,U)'="",T'="",T'="B",T'="S" S A=$$CHECK^ZVCMENU(I),B=+$$ACCESS^XQCHK(DUZ,I) W !,"ACCESS|",I,"|",A,"|",B
W !,"END|role",!
H
'@
    $commands = $roleCommands.Replace('APPROVEDROLE', [string]$roleId) -split '\r?\n'
    $roots = @{}
    $checks = @{}
    $states = @{}
    $secondary = [System.Collections.Generic.List[object]]::new()
    foreach ($record in (Read-CacheAudit $commands 'END|role')) {
        $fields = $record -split '\|'
        switch ($fields[0]) {
            'ROOT' { $roots[$fields[1]] = [int]$fields[2] }
            'SECONDARY' { $secondary.Add([pscustomobject]@{ Id = [int]$fields[1]; Option = [int]$fields[2] }) }
            'ACCESS' {
                $id = [int]$fields[1]
                $state = [int]$fields[2]
                $checks[$id] = $state -eq $id -and [int]$fields[3] -gt 0
                $states[$id] = switch ($state) {
                    -1 { 'Out of order' }
                    -2 { 'Lock restriction' }
                    -3 { 'Reverse lock restriction' }
                    -4 { 'Time restricted' }
                    -5 { 'Device restricted' }
                    default { if (-not $checks[$id]) { 'Kernel access denied' } }
                }
            }
        }
    }

    $expectedChecks = @($catalog.Values | Where-Object { $_.Type -notin '', 'B', 'S' }).Count
    if ($checks.Count -ne $expectedChecks) { throw 'The role audit did not return every applicable option.' }

    $roleGraph = $graph.Clone()
    $roleGraph[0] = $secondary
    $groups = @{}
    $coreAncestors = @{}
    foreach ($group in 'P', 'S', 'C') {
        if (-not $roots.ContainsKey($group)) { continue }
        $rootId = $roots[$group]
        # ROOT checks the real root's Kernel state before following its first edge.
        $rootChecks = $checks.Clone()
        if ($rootId) { $rootChecks[$rootId] = $true }
        $paths = Get-MenuPath $rootId '' $roleGraph $catalog $rootChecks
        $groups[$group] = $paths
        if ($paths.ContainsKey($core)) {
            $corePath = $paths[$core]
            $coreAncestors[$group] = @($paths.Keys | Where-Object {
                $_ -eq $core -or -not $paths[$_] -or $corePath.StartsWith("$($paths[$_]),")
            })
        }
    }
    $roleResults[$role] = [pscustomobject]@{ Checks = $checks; States = $states; Groups = $groups; CoreAncestors = $coreAncestors }
}

$published = @{}
foreach ($option in (Import-Csv -LiteralPath $publishedPath)) {
    $published[[int]$option.'Option IEN'] = $option
}

$scopeAliases = 'DENT','EN','FEE','FH','GECO','GECS','GMRA','IB','MCAR','NU','PDX','PROS','PRPF','RA',
    'ROES','RT','SR','SW','TIU','VMAS','VOL','YSM','YSU','LR'
$scopeNames = 'DG MANAGER MENU','ORMGR','ORDERS MENU','PRSA EMP MENU','PRCA MANAGER MENU',
    'GMTS COORDINATOR','GMTS ENHANCED USER','GMTS USER','PSJI MGR','LBRY MANAGER','PSNMGR',
    'PSO MANAGER','PRSA PAY MENU','PRSA PAY MGR','SDMGR','LBRY SER TECH MENU','PSJU MGR'

$options = @{}
foreach ($id in $catalog.Keys) {
    $item = $catalog[$id]
    $saved = $published[$id]
    $status = if ($saved -and $saved.'Formal option name' -eq $item.Name -and $saved.'Type code' -eq $item.Type) {
        $saved.'Desktop status'
    } else {
        'Unreconciled'
    }
    $row = [ordered]@{
        OptionIEN = $id
        Name = $item.Name
        Label = $item.Label
        Type = $item.Type
        DesktopStatus = $status
    }
    foreach ($role in 'Broad', 'Limited') {
        $row["$($role)Restriction"] = [string]$roleResults[$role].States[$id]
        foreach ($group in 'P', 'S', 'C') {
            $paths = $roleResults[$role].Groups[$group]
            $row["$role$group"] = if ($paths -and $paths.ContainsKey($id)) {
                if ($paths[$id]) { "$group/$($paths[$id])" } else { "$group/root" }
            } else { '' }
        }
    }
    $row.CoreBranches = ''
    $row.BroadCorePaths = ''
    $row.LimitedCorePaths = ''
    $options[$id] = [pscustomobject]$row
}

$coreOptions = [System.Collections.Generic.HashSet[int]]::new()
$coreReachable = [System.Collections.Generic.HashSet[int]]::new()
$branches = foreach ($edge in $graph[$core]) {
    $id = $edge.Option
    if (-not $catalog.ContainsKey($id)) { continue }
    $item = $catalog[$id]
    $allPaths = Get-MenuPath $id '' $graph $catalog $null $core
    $reachable = [System.Collections.Generic.HashSet[int]]::new()
    foreach ($child in $allPaths.Keys) {
        [void]$coreOptions.Add($child)
        $options[$child].CoreBranches = ($options[$child].CoreBranches, $item.Name |
            Where-Object { $_ }) -join ';'
    }
    foreach ($role in 'Broad', 'Limited') {
        $checks = $roleResults[$role].Checks
        foreach ($group in 'P', 'S', 'C') {
            $paths = $roleResults[$role].Groups[$group]
            $ancestors = $roleResults[$role].CoreAncestors[$group]
            if (-not $ancestors -or $id -in $ancestors -or -not $checks[$id]) { continue }
            $prefix = if ($paths[$core]) { "$($paths[$core]),$($edge.Id)" } else { [string]$edge.Id }
            $branchPaths = Get-MenuPath $id $prefix $graph $catalog $checks $ancestors
            foreach ($child in $branchPaths.Keys) {
                [void]$reachable.Add($child)
                [void]$coreReachable.Add($child)
                $column = $options[$child].PSObject.Properties["$($role)CorePaths"]
                $column.Value = ($column.Value, "$($item.Name)=$group/$($branchPaths[$child])" |
                    Where-Object { $_ }) -join ';'
            }
        }
    }
    $actions = @($reachable | ForEach-Object { $options[$_] } | Where-Object { $_.Type -notin '', 'M', 'B', 'S' })
    [pscustomobject]@{
        Synonym = $edge.Synonym
        Name = $item.Name
        Label = $item.Label
        Type = $item.Type
        UserListed = $edge.Synonym -in $scopeAliases -or $item.Name -in $scopeNames
        Installed = $allPaths.Count
        ReachableThroughCore = $reachable.Count
        ReachableActions = $actions.Count
        UnmappedActions = @($actions | Where-Object { $_.DesktopStatus -in 'Unmapped', 'Unreconciled' }).Count
        ScopedActions = @($actions | Where-Object { $_.DesktopStatus -like '*subset*' }).Count
    }
}

$rows = @($options.Values | Sort-Object OptionIEN)
if ($OutputPath) {
    $rows | Export-Csv -LiteralPath $OutputPath -NoTypeInformation -Encoding UTF8 -NoClobber
}

$coreActions = @($coreReachable | ForEach-Object { $options[$_] } | Where-Object { $_.Type -notin '', 'M', 'B', 'S' })
[pscustomobject]@{
    InstalledOptions = $rows.Count
    PublishedOptions = $published.Count
    ReconciledOptions = @($rows | Where-Object { $_.DesktopStatus -ne 'Unreconciled' }).Count
    OptionTypes = @($rows | Group-Object Type | Sort-Object Name | Select-Object Name, Count)
    CoreOptions = $coreOptions.Count
    CoreReachable = $coreReachable.Count
    CoreReachableActions = $coreActions.Count
    CoreUnmappedActions = @($coreActions | Where-Object { $_.DesktopStatus -in 'Unmapped', 'Unreconciled' }).Count
    CoreScopedActions = @($coreActions | Where-Object { $_.DesktopStatus -like '*subset*' }).Count
    CoreBranches = @($branches)
    Options = $rows
}
