build:
	dotnet build -c Release

run: build
	./bin/Release/Mods/mod/mfds-csharp