using System;
using System.Data;
using Npgsql;

namespace Infrastructure;

public class CustomerService
{
    const string connString = "Host=localhost;Database=exam-3;Username=postgres;Password=mansur211";
    public void GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select * from customers where registration_date between '{startDate}' and '{endDate}'";
        
        using var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
        using var ds = new DataSet();
        adapter.Fill(ds);

        var table = ds.Tables[0];
        
        foreach (DataColumn col in table.Columns)
        {
            System.Console.Write($"{col.ColumnName}\t");
        }

        System.Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                System.Console.Write($"{item}\t");
            }
            System.Console.WriteLine();
        }
    }
}
