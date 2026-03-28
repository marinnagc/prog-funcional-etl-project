namespace EtlProject

[<RequireQualifiedAccess>]
module Transform =

    /// Verifica se o pedido passa no filtro
    let private matchesFilters (status: string) (origin: string) (order: Order) =
        Helpers.normalize order.Status = Helpers.normalize status
        && Helpers.normalize order.Origin = Helpers.normalize origin

    /// Faz o join entre pedidos e itens
    let joinOrdersAndItems (status: string) (origin: string) (orders: Order list) (items: OrderItem list) =
        let validOrders =
            orders
            |> List.filter (matchesFilters status origin)

        validOrders
        |> List.collect (fun order ->
            items
            |> List.filter (fun item -> item.OrderId = order.Id)
            |> List.map (fun item -> order, item)
        )

    /// Gera a saida por pedido
    let buildOutputRows (status: string) (origin: string) (orders: Order list) (items: OrderItem list) =
        joinOrdersAndItems status origin orders items
        |> List.groupBy (fun (order, _) -> order.Id)
        |> List.map (fun (orderId, pairs) ->
            let orderItems = pairs |> List.map snd

            let totalAmount =
                orderItems
                |> List.map Helpers.itemRevenue
                |> List.fold (+) 0m

            let totalTaxes =
                orderItems
                |> List.map Helpers.itemTaxes
                |> List.fold (+) 0m

            {
                OrderId = orderId
                TotalAmount = totalAmount
                TotalTaxes = totalTaxes
            }
        )
        |> List.sortBy (fun row -> row.OrderId)

    /// Gera a saida agrupada por mes
    let buildMonthlyOutputRows (status: string) (origin: string) (orders: Order list) (items: OrderItem list) =
        joinOrdersAndItems status origin orders items
        |> List.groupBy (fun (order, _) -> order.OrderDate.Year, order.OrderDate.Month)
        |> List.map (fun ((year, month), pairs) ->
            let orderItems = pairs |> List.map snd

            let totalAmount =
                orderItems
                |> List.map Helpers.itemRevenue
                |> List.fold (+) 0m

            let totalTaxes =
                orderItems
                |> List.map Helpers.itemTaxes
                |> List.fold (+) 0m

            {
                Year = year
                Month = month
                TotalAmount = totalAmount
                TotalTaxes = totalTaxes
            }
        )
        |> List.sortBy (fun row -> row.Year, row.Month)
