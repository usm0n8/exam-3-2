using System;
using System.Data;
using System.Data.Common;
using Npgsql;

namespace Infrastructure;

public class ProductService
{
    const string connString = "Host=localhost;Database=exam-3;Username=postgres;Password=mansur211";
    public void GetProductsByCategory(string category)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select * from products
                        where category = '{category}'";
        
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

    public void GetUniqueManufacturers()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select distinct(manufacturer) from products";
        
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
