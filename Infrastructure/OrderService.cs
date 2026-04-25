using System;
using System.Data;
using Npgsql;

namespace Infrastructure;

public class OrderService
{
    const string connString = "Host=localhost;Database=exam-3;Username=postgres;Password=mansur211";
    public void GetOrderCountByCustomer()  
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select c.id, c.first_name, c.last_name, count(s.*)
                        from customers c
                        join orders s on s.customer_id = c.id
                        group by c.id
                        order by c.id";
        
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

    public void GetCustomerWithMaxOrders()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select c.id, c.first_name, c.last_name, count(s.*)
                        from customers c
                        join orders s on s.customer_id = c.id
                        group by c.id
                        order by c.id desc
                        limit 1";
        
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

    public void GetOrdersAboveAverageTotalPrice()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select c.id, c.first_name, c.last_name, sum(o.total_price) as total
                        from customers c
                        join orders o on o.customer_id = c.id
                        group by c.id
                        having sum(o.total_price) > (
	                    select avg(total_price) from orders)";
        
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

    public void GetOrdersByCustomer(int customerId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select * from orders
                        where customer_id = (
                            select id from customers
                            where id = {customerId}
                        )";
        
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

    public void GetNewOrdersSortedByDate()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select * from orders
                        where status in ('новый')
                        order by order_date";
        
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

    public void GetTotalOrderValueByCustomer()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select sum(o.total_price), c.*
from customers c
join orders o on o.customer_id = c.id
group by c.id
order by sum(o.total_price)";
        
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
