namespace EtlProject

/// Representa um pedido do arquivo order.csv
type Order = {
    Id: int
    ClientId: int
    OrderDate: System.DateTime
    Status: string
    Origin: string
}

/// Representa um item do arquivo order_item.csv
type OrderItem = {
    OrderId: int
    ProductId: int
    Quantity: int
    Price: decimal
    Tax: decimal
}

/// Representa uma linha da saída principal
type OutputRow = {
    OrderId: int
    TotalAmount: decimal
    TotalTaxes: decimal
}

/// Representa a saída agregada por mês
type MonthlyOutputRow = {
    Year: int
    Month: int
    TotalAmount: decimal
    TotalTaxes: decimal
}