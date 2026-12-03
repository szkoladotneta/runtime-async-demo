# Runtime Async w .NET 11

To demo z odcinka Szkoły Dotneta. `RunAsync` wywołuje `FindAsync`, a ta metoda wywołuje `LoadAsync`. W `LoadAsync` pobieram bieżący stos przez `new StackTrace()`. Potem rzucam wyjątek i odczytuję jego stos z `Exception.StackTrace`.

## Uruchom oba przebiegi

Zainstaluj [.NET SDK 11.0.100](https://dotnet.microsoft.com/en-us/download/dotnet/11.0) i otwórz terminal w katalogu z `RuntimeAsyncDemo.csproj`.

```sh
dotnet --version
dotnet build -t:Rebuild -c Debug -o ./out/before
dotnet ./out/before/RuntimeAsyncDemo.dll

dotnet build -t:Rebuild -c Debug -p:Features=runtime-async=on -o ./out/after
dotnet ./out/after/RuntimeAsyncDemo.dll
```

W obu przebiegach kompilujesz ten sam `Program.cs` w trybie Debug. W drugim poleceniu `dotnet build` dochodzi `-p:Features=runtime-async=on`.

| Odczyt | Pierwszy przebieg | Z Runtime Async |
|---|---:|---:|
| `new StackTrace()` w trakcie działania metody | 13 ramek | 5 ramek |
| `Exception.StackTrace` w `catch` | 4 ramki | 4 ramki |

Takie wyniki otrzymałem na macOS ARM64 z SDK 11.0.100. `Task.CompletedTask` pozwala tu obejrzeć wszystkie trzy metody na stosie podczas jednego odczytu. Jeśli zmienisz kod, konfigurację lub SDK, liczba ramek może się zmienić.

[Dokumentacja Runtime Async w Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/runtime#runtime-async)
