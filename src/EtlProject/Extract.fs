namespace EtlProject

open System.IO

[<RequireQualifiedAccess>]
module Extract =

    /// Monta um pedido a partir de uma linha
    let private parseOrder (line: string) =
        match Helpers.splitCsvLine line with
        | [ id; clientId; orderDate; status; origin ] ->
            {
                Id = Helpers.toInt id
                ClientId = Helpers.toInt clientId
                OrderDate = Helpers.toDateTime orderDate
                Status = status.Trim()
                Origin = origin.Trim()
            }
        | _ ->
            failwith $"Linha invalida em order.csv: {line}"

    /// Monta um item de pedido a partir de uma linha
    let private parseOrderItem (line: string) =
        match Helpers.splitCsvLine line with
        | [ orderId; productId; quantity; price; tax ] ->
            {
                OrderId = Helpers.toInt orderId
                ProductId = Helpers.toInt productId
                Quantity = Helpers.toInt quantity
                Price = Helpers.toDecimal price
                Tax = Helpers.toDecimal tax
            }
        | _ ->
            failwith $"Linha invalida em order_item.csv: {line}"

    /// Le um CSV ignorando o cabecalho
    let private readCsvLines (path: string) =
        File.ReadAllLines(path)
        |> Array.skip 1
        |> Array.toList

    /// Le os pedidos
    let readOrders (source: string) =
        readCsvLines source
        |> List.map parseOrder

    /// Le os itens de pedido
    let readOrderItems (source: string) =
        readCsvLines source
        |> List.map parseOrderItem
