@echo off
rem NAGA v1.1.6 - NVIDIA (Xbox Series S)
echo ================================================================
echo  AVISO: as configuracoes vem no padrao. A configuracao do dev fica no
echo  launcher, em Desempenho. Esta NAO e a versao final e pode ter bugs.
echo.
echo  NOTICE: the settings come at their defaults. The dev's settings are
echo  in the launcher, under Performance. This is NOT the final version
echo  and may have bugs.
echo ================================================================
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0bin\launch-naga.ps1" -SeriesS %*
pause
