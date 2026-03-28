namespace EtlProject.Tests

open System
open Xunit
open EtlProject

module TransformTests =

    let sampleOrders =
        [
            {
                Id = 1
                ClientId = 10
                OrderDate = DateTime(2024, 1, 10)
                Status = "complete"
                Origin = "O"
            }
            {
                Id = 2
                ClientId = 11
                OrderDate = DateTime(2024, 1, 20)
                Status = "pending"
                Origin = "O"
            }
            {
                Id = 3
                ClientId = 12
                OrderDate = DateTime(2024, 2, 2)
                Status = "complete"
                Origin = "P"
            }
            {
                Id = 4
                ClientId = 13
                OrderDate = DateTime(2024, 2, 15)
                Status = "Complete"
                Origin = " o "
            }
        ]

    let sampleItems =
        [
            {
                OrderId = 1
                ProductId = 100
                Quantity = 2
                Price = 10m
                Tax = 0.1m
            }
            {
                OrderId = 1
                ProductId = 101
                Quantity = 1
                Price = 20m
                Tax = 0.2m
            }
            {
                OrderId = 2
                ProductId = 102
                Quantity = 4
                Price = 5m
                Tax = 0.15m
            }
            {
                OrderId = 3
                ProductId = 103
                Quantity = 1
                Price = 100m
                Tax = 0.3m
            }
            {
                OrderId = 4
                ProductId = 104
                Quantity = 3
                Price = 15m
                Tax = 0.05m
            }
        ]

    [<Fact>]
    let joinOrdersAndItemsFilteredTest () =
        let joined =
            Transform.joinOrdersAndItems "complete" "O" sampleOrders sampleItems

        Assert.Equal(3, joined.Length)
        Assert.All(joined, fun (order, _) -> Assert.Contains(order.Id, [ 1; 4 ]))

    [<Fact>]
    let joinOrdersAndItemsEmptyTest () =
        let joined =
            Transform.joinOrdersAndItems "cancelled" "P" sampleOrders sampleItems

        Assert.Empty(joined)

    [<Fact>]
    let buildOutputRowsTest () =
        let result =
            Transform.buildOutputRows "complete" "O" sampleOrders sampleItems

        Assert.Equal(2, result.Length)

        let firstRow = result.[0]
        Assert.Equal(1, firstRow.OrderId)
        Assert.Equal(40m, firstRow.TotalAmount)
        Assert.Equal(6m, firstRow.TotalTaxes)

        let secondRow = result.[1]
        Assert.Equal(4, secondRow.OrderId)
        Assert.Equal(45m, secondRow.TotalAmount)
        Assert.Equal(2.25m, secondRow.TotalTaxes)

    [<Fact>]
    let buildOutputRowsEmptyTest () =
        let result =
            Transform.buildOutputRows "cancelled" "P" sampleOrders sampleItems

        Assert.Empty(result)

    [<Fact>]
    let buildMonthlyOutputRowsTest () =
        let result =
            Transform.buildMonthlyOutputRows "complete" "O" sampleOrders sampleItems

        Assert.Equal(2, result.Length)

        let januaryRow = result.[0]
        Assert.Equal(2024, januaryRow.Year)
        Assert.Equal(1, januaryRow.Month)
        Assert.Equal(40m, januaryRow.TotalAmount)
        Assert.Equal(6m, januaryRow.TotalTaxes)

        let februaryRow = result.[1]
        Assert.Equal(2024, februaryRow.Year)
        Assert.Equal(2, februaryRow.Month)
        Assert.Equal(45m, februaryRow.TotalAmount)
        Assert.Equal(2.25m, februaryRow.TotalTaxes)

    [<Fact>]
    let buildMonthlyOutputRowsEmptyTest () =
        let result =
            Transform.buildMonthlyOutputRows "complete" "O" [] []

        Assert.Empty(result)
