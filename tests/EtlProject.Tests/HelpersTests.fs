namespace EtlProject.Tests

open System
open Xunit
open EtlProject

module HelpersTests =

    [<Fact>]
    let normalizeTest () =
        let result = Helpers.normalize "  ComPlete  "
        Assert.Equal("complete", result)

    [<Fact>]
    let toIntTest () =
        let result = Helpers.toInt " 42 "
        Assert.Equal(42, result)

    [<Fact>]
    let toDecimalTest () =
        let result = Helpers.toDecimal " 12.50 "
        Assert.Equal(12.50m, result)

    [<Fact>]
    let toDateTimeTest () =
        let result = Helpers.toDateTime "2024-01-10"
        Assert.Equal(DateTime(2024, 1, 10), result)

    [<Fact>]
    let splitCsvLineTest () =
        let result = Helpers.splitCsvLine "1,2,3"
        Assert.Equal<string list>([ "1"; "2"; "3" ], result)

    [<Fact>]
    let itemRevenueTest () =
        let item =
            {
                OrderId = 1
                ProductId = 100
                Quantity = 3
                Price = 12.5m
                Tax = 0.1m
            }

        let result = Helpers.itemRevenue item
        Assert.Equal(37.5m, result)

    [<Fact>]
    let itemTaxesTest () =
        let item =
            {
                OrderId = 1
                ProductId = 100
                Quantity = 2
                Price = 50m
                Tax = 0.1m
            }

        let result = Helpers.itemTaxes item
        Assert.Equal(10m, result)
