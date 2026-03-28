namespace EtlProject

open System.IO
open System.Globalization
open Microsoft.Data.Sqlite

[<RequireQualifiedAccess>]
module Load =

    /// Monta uma linha CSV da saida principal
    let private outputRowToCsv (row: OutputRow) =
        $"{row.OrderId},{row.TotalAmount.ToString(CultureInfo.InvariantCulture)},{row.TotalTaxes.ToString(CultureInfo.InvariantCulture)}"

    /// Monta uma linha CSV da saida mensal
    let private monthlyOutputRowToCsv (row: MonthlyOutputRow) =
        $"{row.Year},{row.Month},{row.TotalAmount.ToString(CultureInfo.InvariantCulture)},{row.TotalTaxes.ToString(CultureInfo.InvariantCulture)}"

    /// Escreve output.csv
    let writeOutputCsv (path: string) (rows: OutputRow list) =
        let lines =
            "order_id,total_amount,total_taxes"
            :: (rows |> List.map outputRowToCsv)

        File.WriteAllLines(path, lines)

    /// Escreve monthly_output.csv
    let writeMonthlyOutputCsv (path: string) (rows: MonthlyOutputRow list) =
        let lines =
            "year,month,total_amount,total_taxes"
            :: (rows |> List.map monthlyOutputRowToCsv)

        File.WriteAllLines(path, lines)

    /// Cria a tabela principal
    let private createMainTable (connection: SqliteConnection) =
        use cmd = connection.CreateCommand()
        cmd.CommandText <-
            """
            CREATE TABLE IF NOT EXISTS output_orders (
                order_id INTEGER NOT NULL,
                total_amount TEXT NOT NULL,
                total_taxes TEXT NOT NULL
            );
            """
        cmd.ExecuteNonQuery() |> ignore

    /// Cria a tabela mensal
    let private createMonthlyTable (connection: SqliteConnection) =
        use cmd = connection.CreateCommand()
        cmd.CommandText <-
            """
            CREATE TABLE IF NOT EXISTS output_orders_monthly (
                year INTEGER NOT NULL,
                month INTEGER NOT NULL,
                total_amount TEXT NOT NULL,
                total_taxes TEXT NOT NULL
            );
            """
        cmd.ExecuteNonQuery() |> ignore

    /// Salva a saida principal no SQLite
    let writeOutputToSqlite (databasePath: string) (rows: OutputRow list) =
        let connectionString = $"Data Source={databasePath}"

        use connection = new SqliteConnection(connectionString)
        connection.Open()

        createMainTable connection

        use deleteCmd = connection.CreateCommand()
        deleteCmd.CommandText <- "DELETE FROM output_orders;"
        deleteCmd.ExecuteNonQuery() |> ignore

        for row in rows do
            use insertCmd = connection.CreateCommand()
            insertCmd.CommandText <-
                """
                INSERT INTO output_orders (order_id, total_amount, total_taxes)
                VALUES ($order_id, $total_amount, $total_taxes);
                """
            insertCmd.Parameters.AddWithValue("$order_id", row.OrderId) |> ignore
            insertCmd.Parameters.AddWithValue("$total_amount", row.TotalAmount.ToString(CultureInfo.InvariantCulture)) |> ignore
            insertCmd.Parameters.AddWithValue("$total_taxes", row.TotalTaxes.ToString(CultureInfo.InvariantCulture)) |> ignore
            insertCmd.ExecuteNonQuery() |> ignore

    /// Salva a saida mensal no SQLite
    let writeMonthlyOutputToSqlite (databasePath: string) (rows: MonthlyOutputRow list) =
        let connectionString = $"Data Source={databasePath}"

        use connection = new SqliteConnection(connectionString)
        connection.Open()

        createMonthlyTable connection

        use deleteCmd = connection.CreateCommand()
        deleteCmd.CommandText <- "DELETE FROM output_orders_monthly;"
        deleteCmd.ExecuteNonQuery() |> ignore

        for row in rows do
            use insertCmd = connection.CreateCommand()
            insertCmd.CommandText <-
                """
                INSERT INTO output_orders_monthly (year, month, total_amount, total_taxes)
                VALUES ($year, $month, $total_amount, $total_taxes);
                """
            insertCmd.Parameters.AddWithValue("$year", row.Year) |> ignore
            insertCmd.Parameters.AddWithValue("$month", row.Month) |> ignore
            insertCmd.Parameters.AddWithValue("$total_amount", row.TotalAmount.ToString(CultureInfo.InvariantCulture)) |> ignore
            insertCmd.Parameters.AddWithValue("$total_taxes", row.TotalTaxes.ToString(CultureInfo.InvariantCulture)) |> ignore
            insertCmd.ExecuteNonQuery() |> ignore
