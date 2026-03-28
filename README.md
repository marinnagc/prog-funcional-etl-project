# Relatorio do Projeto ETL em F#

## 1. Objetivo

O objetivo deste projeto foi implementar um processo ETL em F# para ler dois arquivos CSV de entrada, aplicar filtros e transformações sobre os dados e gerar saídas processadas para consulta posterior.

Os arquivos utilizados representam pedidos (`order.csv`) e itens de pedido (`order_item.csv`). A partir deles, o sistema gera:

- um arquivo CSV com a saida principal por pedido
- um arquivo CSV com a saida agrupada por mes
- um banco SQLite com os mesmos dados processados

## 2. Estrutura do projeto

O projeto foi organizado como uma solution .NET com dois projetos:

- `src/EtlProject`, que contem a implementção do ETL
- `tests/EtlProject.Tests`, que contem os testes automatizados

Dentro do projeto principal, o código foi separado em arquivos de acordo com a funcao de cada etapa:

- `Domain.fs`: definição dos records usados no projeto
- `Helpers.fs`: funções auxiliares de conversão e cálculo
- `Extract.fs`: leitura dos arquivos CSV e montagem dos records
- `Transform.fs`: aplicação dos filtros, join e agregações
- `Load.fs`: escrita dos arquivos de saída e gravação no SQLite
- `Program.fs`: execução principal do ETL

Essa separacao ajudou a manter o código mais organizado e facilitou a leitura e a manuteção.

## 3. Etapa de Extract

Na etapa de extract, o projeto le os arquivos `order.csv` e `order_item.csv` e ignora o cabecalho de cada um.

Depois disso, cada linha e convertida para um record do F#:

- `Order`
- `OrderItem`

Para essa conversao, foram usadas helper functions como `toInt`, `toDecimal` e `toDateTime`, centralizando a leitura e o tratamento dos campos.

## 4. Etapa de Transform

Na etapa de transform, os dados sao filtrados pelos campos `status` e `origin`.

Depois do filtro, o projeto realiza um inner join em F# entre pedidos e itens de pedido, usando o campo `order_id`.

A partir desse join, foram geradas duas saídas:

### 4.1. Saída principal

Para cada pedido, o sistema calcula:

- `total_amount`: soma de `quantity * price` para todos os itens do pedido
- `total_taxes`: soma do imposto pago em todos os itens

Nessa parte foram utilizadas operacoes funcionais como:

- `filter`
- `map`
- `fold`

### 4.2. Saída agrupada por mês

Também foi gerada uma segunda saída agrupando os resultados por ano e mês do pedido.

Essa tabela apresenta, para cada mês:

- soma do valor total dos pedidos
- soma total dos impostos

## 5. Etapa de Load

Na etapa de load, os resultados processados sao gravados em dois formatos:

- arquivos CSV
- banco de dados SQLite

Os arquivos gerados sao:

- `output/output.csv`
- `output/monthly_output.csv`
- `output/etl_output.db`

Foi necessário ajustar a formatação dos valores decimais para garantir que os arquivos CSV fossem gravados corretamente com ponto decimal, evitando quebra indevida de colunas.

## 6. Testes

Foram criados testes automatizados para as funções puras do projeto com xUnit.

Os testes foram separados em dois arquivos:

- `HelpersTests.fs`
- `TransformTests.fs`

Entre os comportamentos testados, estao:

- normalização de texto
- conversões de tipos
- cálculo de receita
- cálculo de impostos
- join entre pedidos e itens
- geração da saída principal
- geração da saída mensal
- casos em que os filtros nao retornam resultado

Os testes podem ser executados com o comando:

```powershell
dotnet test
```

## 7. Requisitos atendidos

### Requisitos obrigatórios

- projeto desenvolvido em F#
- uso de `map`, `filter` e `fold`
- funções para leitura e escrita de CSV
- uso de records para representar a entrada
- uso de helper functions para montar os records
- separacao do código em módulos e arquivos
- projeto organizado em .NET

### Requisitos opcionais atendidos

- salvamento da saida em banco de dados relacional (SQLite)
- realizacao do inner join em F#
- documentacao das funções com docstrings
- testes das funções puras

### Requisitos opcionais nao implementados

- leitura da entrada via HTTP
- saída mensal com média por mês e ano

## 8. Como executar

Para executar o projeto:

```powershell
dotnet run --project src/EtlProject/EtlProject.fsproj
```

Para executar os testes:

```powershell
dotnet test tests/EtlProject.Tests/EtlProject.Tests.fsproj
```

## 9. Uso de IA generativa

Foi utilizado apoio de IA generativa durante o desenvolvimento como ferramenta de apoio para tirar duvidas, revisar trechos de codigo e ajudar na organizacao do projeto. 

## 10. Consideracoes finais

O projeto permitiu aplicar conceitos importantes de programação funcional em um problema prático de ETL. A organizacao em modulos, o uso de records e a separacao entre etapas ajudaram a deixar a implementação mais clara.

Também foi importante testar as funções puras separadamente, pois isso ajudou a validar a lógica de transformação antes da geração dos arquivos finais.
