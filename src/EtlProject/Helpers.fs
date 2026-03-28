namespace EtlProject

open System
open System.Globalization

[<RequireQualifiedAccess>]
module Helpers =

    /// Normaliza texto para comparacao
    let normalize (text: string) =
        text.Trim().ToLowerInvariant()

    /// Converte para int
    let toInt (text: string) =
        Int32.Parse(text.Trim(), CultureInfo.InvariantCulture)

    /// Converte para decimal
    let toDecimal (text: string) =
        Decimal.Parse(text.Trim(), CultureInfo.InvariantCulture)

    /// Converte para data
    let toDateTime (text: string) =
        DateTime.Parse(text.Trim(), CultureInfo.InvariantCulture)

    /// Separa uma linha CSV por virgula
    let splitCsvLine (line: string) =
        line.Split(',')
        |> Array.toList

    /// Calcula receita do item
    let itemRevenue (item: OrderItem) =
        decimal item.Quantity * item.Price

    /// Calcula imposto do item
    let itemTaxes (item: OrderItem) =
        itemRevenue item * item.Tax
