rd ..\publish\Vision /s /q
dotnet publish -c Release -o ..\publish\Vision -r win-x64
@if not defined VisualStudioVersion (Pause)
