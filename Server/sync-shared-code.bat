@echo off
rem ============================================================================
rem Copy client-generated/shared C# code into GameServer\Shared so the server
rem compiles without linking any file from the Unity project.
rem
rem Run this after regenerating Protos or Luban config tables in the client.
rem Shared\Map\MapDataBinary.cs is maintained by the server project itself and
rem is NOT synced from the client.
rem ============================================================================
setlocal
set ROOT=%~dp0..
set SRC=%ROOT%\Client\Assets\HotFixScripts
set DST=%~dp0GameServer\Shared

call :copy "%SRC%\GameMain\Protos" "%DST%\Protos" *.cs
call :copy "%SRC%\GameMain\Config\Gen" "%DST%\Config\Gen" *.cs

call :copyfile "%SRC%\Framework\Localization\LanguageCfg.cs" "%DST%\Config\Gen"
call :copyfile "%SRC%\Framework\Config\BeanBase.cs" "%DST%\Config\Framework"
call :copyfile "%SRC%\Framework\Config\ITypeId.cs" "%DST%\Config\Framework"
call :copyfile "%SRC%\Framework\Config\ByteBuf.cs" "%DST%\Config\Framework"
call :copyfile "%SRC%\Framework\Config\StringUtil.cs" "%DST%\Config\Framework"
call :copyfile "%SRC%\Framework\Config\TableBase.cs" "%DST%\Config\Framework"

call :copyfile "%SRC%\GameMain\Map\MapData\MapBuildingTypeHelper.cs" "%DST%\Map"

echo Shared code synced to "%DST%".
exit /b 0

:copy
if not exist "%~2" mkdir "%~2"
robocopy "%~1" "%~2" %~3 /NJH /NJS /NP /NFL /NDL >nul
exit /b 0

:copyfile
if not exist "%~2" mkdir "%~2"
if exist "%~1" copy /Y "%~1" "%~2\" >nul
exit /b 0
