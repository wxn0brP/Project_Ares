@echo off
dotnet build
dotnet publish -r win-x64 -c Release --self-contained false /p:PublishSingleFile=true
start .\bin\Release\net8.0-windows\win-x64\publish
