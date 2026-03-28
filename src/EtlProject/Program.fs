namespace EtlProject

open System
open System.IO

module Program =

    /// Resolve caminho padrao do projeto
    let private getPath (relativePath: string) =
        let pathFromCurrent = Path.Combine(Environment.CurrentDirectory, relativePath)

        if File.Exists(pathFromCurrent) || Directory.Exists(pathFromCurrent) then
            pathFromCurrent
        else
            Path.Combine(AppContext.BaseDirectory, relativePath)

    /// Executa o ETL
    [<EntryPoint>]
    let main argv =
        try
            let ordersSource =
                if argv.Length > 0 then argv.[0]
                else getPath "data/order.csv"

            let orderItemsSource =
                if argv.Length > 1 then argv.[1]
                else getPath "data/order_item.csv"

            let status =
                if argv.Length > 2 then argv.[2]
                else "complete"

            let origin =
                if argv.Length > 3 then argv.[3]
                else "O"

            let outputDir =
                if argv.Length > 4 then argv.[4]
                else getPath "output"

            Directory.CreateDirectory(outputDir) |> ignore

            let outputPath = Path.Combine(outputDir, "output.csv")
            let monthlyOutputPath = Path.Combine(outputDir, "monthly_output.csv")
            let databasePath = Path.Combine(outputDir, "etl_output.db")

            let orders = Extract.readOrders ordersSource
            let items = Extract.readOrderItems orderItemsSource

            let outputRows = Transform.buildOutputRows status origin orders items
            let monthlyRows = Transform.buildMonthlyOutputRows status origin orders items

            Load.writeOutputCsv outputPath outputRows
            Load.writeMonthlyOutputCsv monthlyOutputPath monthlyRows
            Load.writeOutputToSqlite databasePath outputRows
            Load.writeMonthlyOutputToSqlite databasePath monthlyRows

            printfn "ETL executado com sucesso."
            printfn "Arquivo principal: %s" outputPath
            printfn "Arquivo mensal: %s" monthlyOutputPath
            printfn "Banco: %s" databasePath

            0
        with ex ->
            printfn "Erro ao executar ETL: %s" ex.Message
            1
