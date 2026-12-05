# Runtime Async w .NET 11 · demo v2

Trzy tryby w jednym projekcie pokazują zawieszenie, stos wywołań i alokacje. Do demonstracji użyłem [.NET SDK 11.0.100](https://dotnet.microsoft.com/en-us/download/dotnet/11.0) na macOS ARM64. Uruchom polecenia w katalogu z `Demo.csproj`.

## Zawieszenie i stos w Debug

```sh
dotnet --version
dotnet build Demo.csproj -t:Rebuild -c Debug -o ./out/debug/before
dotnet ./out/debug/before/Demo.dll --await
dotnet ./out/debug/before/Demo.dll --stack

dotnet build Demo.csproj -t:Rebuild -c Debug -p:Features=runtime-async=on -o ./out/debug/after
dotnet ./out/debug/after/Demo.dll --stack
```

W `--await` kontrolowane zadanie pozostaje nieukończone aż do `SetResult`. Po wznowieniu metoda zwraca `126,50`. W `--stack` gotowe zadania pozwalają pokazać bieżący łańcuch wywołań. Program wypisuje go osobno od śladu wyjątku.

## Alokacje w Release

```sh
dotnet build Demo.csproj -t:Rebuild -c Release -o ./out/release/before
dotnet ./out/release/before/Demo.dll --allocations

dotnet build Demo.csproj -t:Rebuild -c Release -p:Features=runtime-async=on -o ./out/release/after
dotnet ./out/release/after/Demo.dll --allocations
```

Na macOS ARM64 trzy próby po 200 000 wywołań dały **240 B/op** przed włączeniem i **80 B/op** po włączeniu Runtime Async. `GC.GetAllocatedBytesForCurrentThread()` mierzy alokacje na wątku wykonującym pętlę z gotowym wynikiem. Wynik może zależeć od platformy, SDK i kodu.

[Dokumentacja Runtime Async](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/runtime#runtime-async) · [Mikrobenchmarki Stephena Touba](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-11/)
