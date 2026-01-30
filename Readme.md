https://github.com/matkoch/custom-msbuild-task
https://www.youtube.com/watch?v=8qt0D_eG-_g

Debug Build Task

Rider -> Edit Configuration
Add .Net Executable

Exe path = C:/Program Files/dotnet/sdk/8.0.406/MSBuild.dll
Program Arguments = /t:Rebuild /bl /p:TargetFramework=net8.0
Working Directory = C:/Repositories/MsBuild.Tasks/TestConsole
Runtime = .Net/.NetCore

Before launch - remove all