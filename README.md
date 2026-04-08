# Benchmarks

Coleção de benchmarks em .NET utilizando [BenchmarkDotNet](https://github.com/dotnet/BenchmarkDotNet).

## Como executar

1. Clone o repositório:

   ```bash
   git clone https://github.com/EnzoFNG/Benchmarks.git
   ```

2. Navegue até o diretório do benchmark desejado dentro de `src/`:

   ```bash
   cd src/<NomeDoBenchmark>
   ```

3. Execute em modo Release:

   ```bash
   dotnet run -c Release
   ```

Os resultados serão gerados na pasta `BenchmarkDotNet.Artifacts` dentro do projeto executado.