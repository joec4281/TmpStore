**2026-12-23**

Using `UNQLITE` and `SETARRAY` as the engine to store/read command output to/from memory slots, I have created;

* `tmpstore.unqlite.btm`
* `tmpstore.setarray.btm`

Review the comments in each `.btm` for issues and limitations.

Copy the file to `tmpstore.btm` once you've decided which one you want to use as the `tmpstore`.  
  
I use an `Alias` to run `tmpstore.btm`;
```powershell
which tmpstore
tmpstore is an alias : tmpstore.btm %1 %2
```
  
As with the plugin I created,    
no text is stored to a disk file,    
all text is stored in memory.  

**2026-12-18**

A plugin for Take Command Console that stores/reads command output to/from memory slots.

Use at your own risk.

No text is stored to a disk file,  
all text is stored in memory.

`TMPSTORE` allows the user to store the output from a TCC command to 1 of ten memory slots.

`@TMPREAD[]` allows the user to read the contents of any of the ten memory slots.

This would not have been possible without the callback function available in the TCC .NET Plugin SDK.

This is only for testing,  
not ready for production,  
use at your own risk.

`TMPVIEW.BTM` demonstrates how to use the command and the function.
  
```powershell
@SETLOCAL
@ECHO OFF
if isdir r:\temp set temp=r:\temp

if not plugin tmpstore plugin /l bin\Release\tmpstore.dll

iff not isplugin tmpstore then
  echo The tmpstore command is not available.
  quit 
endiff

pushd
cdd :system
tmpstore 0 dir /b

cdd :ProgramFilesX64
tmpstore 1 dir /b 
popd

tmpstore 2 echo This is a test

tmpstore 3 echo The ISO Date is: %_isodate

do kount=0 to 9
  echo TMPSTORE %kount: %@tmpread[%kount]
enddo 
ENDLOCAL
```
Partial output;  

```powershell
TMPSTORE 2: This is a test
TMPSTORE 3: The ISO Date is: 2026-12-18
TMPSTORE 4: Line1
Line2
Line3

Line5
TMPSTORE 5:
TMPSTORE 6:
TMPSTORE 7:
TMPSTORE 8:
TMPSTORE 9:
```
  
I'm still working on how to get this to work with a regular directory listing,  
so best to avoid using this to store the contents of a regular directory. 
```powershell
E:\...\TmpStore>tmpstore 0 dir r:\

E:\...\TmpStore>echo %@tmpread[0]
TCC: (Sys) The filename, directory name, or volume label syntax is incorrect.
 "E:\Documents\plugins\TmpStore\20261215
2026-12-18"
```
