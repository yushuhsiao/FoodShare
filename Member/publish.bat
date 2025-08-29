rd publish\bin /s /q
dotnet publish --os linux --arch x64 -c Release -o publish\bin
@if not defined VisualStudioVersion (Pause)
