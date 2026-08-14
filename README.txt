To run web testing with swagger:
powershell command : "dotnet dev-certs https --trust"
powershell command : "dotnet run --launch-profile https"

Note : "Remember to check if package NSwag.AspNetCore is installed onto the csproj file and is used in the Program.cs file"

if NSwag is giving issues or other packages:
powershell command : "dotnet clean"
powershell command : "dotnet nuget locals all --clear"
powershell command : "dotnet restore"
powershell command : "dotnet build"
