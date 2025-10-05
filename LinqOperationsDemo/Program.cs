using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace LinqOperationsDemo
{
	internal static class Program
	{
		private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["retailproductdb"].ConnectionString;

		private static void Main()
		{
			Console.OutputEncoding = System.Text.Encoding.UTF8;
			bool createOnStart = string.Equals(ConfigurationManager.AppSettings["CreateAndSeedOnStart"], "true", StringComparison.OrdinalIgnoreCase);
			if (createOnStart)
			{
				try
				{
					EnsureDatabaseAndTable();
					SeedIfEmpty();
				}
				catch (Exception ex)
				{
					Console.ForegroundColor = ConsoleColor.Yellow;
					Console.WriteLine("Warning: Could not auto-create database. Details: " + ex.Message);
					Console.ResetColor();
				}
			}

			List<Product> products = LoadProductsFromDatabase();
			if (products.Count == 0)
			{
				products = GetInMemorySamples();
				Console.WriteLine("No rows in DB. Using in-memory sample data.\n");
			}

			RunLinqOperations(products);

			Console.WriteLine("\nPress any key to exit...");
			Console.ReadKey();
		}

		private static void RunLinqOperations(List<Product> products)
		{
			Console.WriteLine("===== Task 4: Method Syntax =====\n");

			Console.WriteLine("-- All Products --");
			products.ForEach(p => Console.WriteLine(p));

			Console.WriteLine("\n-- Price > 500 --");
			var expensive = products.Where(p => p.Price > 500m);
			foreach (var p in expensive) Console.WriteLine(p);

			Console.WriteLine("\n-- Category = Electronics --");
			var electronics = products.Where(p => string.Equals(p.Category, "Electronics", StringComparison.OrdinalIgnoreCase));
			foreach (var p in electronics) Console.WriteLine(p);

			Console.WriteLine("\n-- Sort by Name (Ascending) --");
			var sortedByName = products.OrderBy(p => p.Name);
			foreach (var p in sortedByName) Console.WriteLine(p);

			Console.WriteLine("\n-- Total Stock Quantity --");
			int totalStock = products.Sum(p => p.StockQuantity);
			Console.WriteLine(totalStock);

			Console.WriteLine("\n-- Most Expensive Product --");
			var maxPrice = products.Max(p => p.Price);
			var mostExpensive = products.First(p => p.Price == maxPrice);
			Console.WriteLine(mostExpensive);

			Console.WriteLine("\n===== Task 5: Query Syntax =====\n");

			Console.WriteLine("-- Only Product Names --");
			var onlyNames = from p in products select p.Name;
			foreach (var n in onlyNames) Console.WriteLine(n);

			Console.WriteLine("\n-- Group By Category --");
			var grouped = from p in products group p by p.Category into g select g;
			foreach (var g in grouped)
			{
				Console.WriteLine($"Category: {g.Key}");
				foreach (var p in g) Console.WriteLine("  " + p);
			}

			Console.WriteLine("\n-- Count in Each Category --");
			var counts = from p in products group p by p.Category into g select new { Category = g.Key, Count = g.Count() };
			foreach (var c in counts) Console.WriteLine($"{c.Category}: {c.Count}");

			Console.WriteLine("\n-- Average Price of All Products --");
			var avg = (from p in products select p.Price).Average();
			Console.WriteLine(avg.ToString("C"));
		}

		private static void EnsureDatabaseAndTable()
		{
			var csb = new SqlConnectionStringBuilder(ConnectionString);
			string databaseName = csb.InitialCatalog;
			string serverCs = new SqlConnectionStringBuilder(ConnectionString) { InitialCatalog = "master" }.ToString();

			try
			{
				using (var master = new SqlConnection(serverCs))
				{
					master.Open();
					using (var cmd = master.CreateCommand())
					{
						cmd.CommandText = "IF DB_ID(@dbname) IS NULL CREATE DATABASE [" + databaseName + "]";
						cmd.Parameters.AddWithValue("@dbname", databaseName);
						cmd.ExecuteNonQuery();
					}
				}
			}
			catch (SqlException ex)
			{
				throw new InvalidOperationException("Could not connect to SQL Server instance using connection string: '" + serverCs + "'. Ensure the instance is running and accessible.", ex);
			}

			using (var conn = new SqlConnection(ConnectionString))
			{
				conn.Open();
				using (var cmd = conn.CreateCommand())
				{
					cmd.CommandText =
						"IF OBJECT_ID('dbo.Products','U') IS NULL\n" +
						"CREATE TABLE dbo.Products(\n" +
						"\tProductId INT IDENTITY(1,1) PRIMARY KEY,\n" +
						"\tName NVARCHAR(100) NOT NULL,\n" +
						"\tCategory NVARCHAR(50) NOT NULL,\n" +
						"\tPrice DECIMAL(18,2) NOT NULL,\n" +
						"\tStockQuantity INT NOT NULL\n" +
						")";
					cmd.ExecuteNonQuery();
				}
			}
		}

		private static void SeedIfEmpty()
		{
			using (var conn = new SqlConnection(ConnectionString))
			{
				conn.Open();
				using (var check = conn.CreateCommand())
				{
					check.CommandText = "SELECT COUNT(1) FROM dbo.Products";
					int count = (int)check.ExecuteScalar();
					if (count > 0) return;
				}

				List<Product> samples = GetInMemorySamples();
				foreach (var p in samples)
				{
					using (var cmd = conn.CreateCommand())
					{
						cmd.CommandText = "INSERT INTO dbo.Products(Name,Category,Price,StockQuantity) VALUES(@n,@c,@pr,@s)";
						cmd.Parameters.AddWithValue("@n", p.Name);
						cmd.Parameters.AddWithValue("@c", p.Category);
						cmd.Parameters.AddWithValue("@pr", p.Price);
						cmd.Parameters.AddWithValue("@s", p.StockQuantity);
						cmd.ExecuteNonQuery();
					}
				}
			}
		}

		private static List<Product> LoadProductsFromDatabase()
		{
			var list = new List<Product>();
			using (var conn = new SqlConnection(ConnectionString))
			{
				conn.Open();
				using (var cmd = conn.CreateCommand())
				{
					cmd.CommandText = "SELECT ProductId, Name, Category, Price, StockQuantity FROM dbo.Products ORDER BY ProductId";
					using (var reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							list.Add(new Product
							{
								ProductId = reader.GetInt32(0),
								Name = reader.GetString(1),
								Category = reader.GetString(2),
								Price = reader.GetDecimal(3),
								StockQuantity = reader.GetInt32(4)
							});
						}
					}
				}
			}
			return list;
		}

		private static List<Product> GetInMemorySamples()
		{
			return new List<Product>
			{
				new Product { Name = "Laptop", Category = "Electronics", Price = 75000m, StockQuantity = 10 },
				new Product { Name = "Headphones", Category = "Electronics", Price = 2500m, StockQuantity = 45 },
				new Product { Name = "Office Chair", Category = "Furniture", Price = 7200m, StockQuantity = 15 },
				new Product { Name = "Notebook", Category = "Stationery", Price = 80m, StockQuantity = 500 },
				new Product { Name = "Water Bottle", Category = "Home", Price = 300m, StockQuantity = 150 },
				new Product { Name = "Smartphone", Category = "Electronics", Price = 52000m, StockQuantity = 20 }
			};
		}
	}
}