rd publish\bin /s /q
dotnet publish -c Release --sc -o publish\bin -r win-x64
@if not defined VisualStudioVersion (Pause)

