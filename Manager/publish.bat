rd ..\publish\Manager /s /q
dotnet publish --os linux --arch x64 -c Release -o ..\publish\Manager
@if not defined VisualStudioVersion (Pause)
