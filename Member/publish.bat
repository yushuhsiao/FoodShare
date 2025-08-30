rd ..\publish\Member /s /q
dotnet publish --os linux --arch x64 -c Release -o ..\publish\Member
@if not defined VisualStudioVersion (Pause)
