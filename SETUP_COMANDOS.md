# Setup do Projeto ETL em F#

Este arquivo reune os comandos necessarios para criar e configurar o projeto em ordem correta.

## Sequencia completa

Se voce estiver fora da pasta do projeto:

```powershell
mkdir etl-fsharp
cd etl-fsharp
```

Dentro da pasta raiz do projeto:

```powershell
dotnet new sln -n EtlProject

mkdir -p src/EtlProject
mkdir -p tests/EtlProject.Tests
mkdir -p data
mkdir -p output

dotnet new console -lang "F#" -o src/EtlProject
dotnet new xunit -lang "F#" -o tests/EtlProject.Tests

dotnet sln EtlProject.sln add src/EtlProject/EtlProject.fsproj
dotnet sln EtlProject.sln add tests/EtlProject.Tests/EtlProject.Tests.fsproj

dotnet add tests/EtlProject.Tests/EtlProject.Tests.fsproj reference src/EtlProject/EtlProject.fsproj

dotnet add src/EtlProject/EtlProject.fsproj package Microsoft.Data.Sqlite

Remove-Item tests\EtlProject.Tests\Tests.fs
Remove-Item tests\EtlProject.Tests\Program.fs

dotnet test EtlProject.sln
```

## Pacotes de teste

Os comandos abaixo normalmente nao precisam ser executados, porque o template `dotnet new xunit` ja instala esses pacotes:

```powershell
dotnet add tests/EtlProject.Tests/EtlProject.Tests.fsproj package xunit
dotnet add tests/EtlProject.Tests/EtlProject.Tests.fsproj package xunit.runner.visualstudio
dotnet add tests/EtlProject.Tests/EtlProject.Tests.fsproj package Microsoft.NET.Test.Sdk
```

Se o relatorio exigir exatamente todos os comandos planejados, voce pode incluir esses tres ao final da configuracao, antes do `dotnet test EtlProject.sln`.

## Limpeza usada no projeto

No seu caso, os comandos que voce conseguiu executar para remover os arquivos padrao do projeto de testes foram estes:

```powershell
Remove-Item tests\EtlProject.Tests\Tests.fs
Remove-Item tests\EtlProject.Tests\Program.fs
```
