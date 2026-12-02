using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using WebShop.Logic;

namespace WebShop.Logic
{
    public class DatabaseService
    {
        public void DropService(string connString)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string[] dropQueries =
                    {
                        "DROP TABLE IF EXISTS OrderItems;",
                        "DROP TABLE IF EXISTS Orders;",
                        "DROP TABLE IF EXISTS Products;",
                        "DROP TABLE IF EXISTS Customers;",
                        "DROP TABLE IF EXISTS Categories;"
                    };

                    foreach (string query in dropQueries)
                    {
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
        }
        public void ImportService(string connString)
        {
			try
			{
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    // create scripts
                    string createCategories = "CREATE TABLE IF NOT EXISTS Categories(CategoryID INT AUTO_INCREMENT PRIMARY KEY, CategoryName VARCHAR(100) NOT NULL UNIQUE);";
                    using (MySqlCommand cmd = new MySqlCommand(createCategories, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string createProducts = "CREATE TABLE IF NOT EXISTS Products(ProductID INT AUTO_INCREMENT PRIMARY KEY, ProductCode VARCHAR(20) NOT NULL UNIQUE, ProductName VARCHAR(150) NOT NULL, CategoryID INT NOT NULL, Unit VARCHAR(20) NOT NULL, ListPrice DECIMAL(12,2) NOT NULL CHECK(ListPrice >= 0), FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID));";
                    using (MySqlCommand cmd = new MySqlCommand(createProducts, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string createCustomers = "CREATE TABLE IF NOT EXISTS Customers(CustomerID INT AUTO_INCREMENT PRIMARY KEY, Email VARCHAR(150) NOT NULL UNIQUE, CustomerName VARCHAR(150) NOT NULL, City VARCHAR(100) NOT NULL);";
                    using (MySqlCommand cmd = new MySqlCommand(createCustomers, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string createOrders = "CREATE TABLE IF NOT EXISTS Orders(OrderID INT AUTO_INCREMENT PRIMARY KEY, OrderNumber VARCHAR(20) NOT NULL UNIQUE, OrderDate DATE NOT NULL, CustomerID INT NOT NULL, Status VARCHAR(20) NOT NULL DEFAULT 'New' CHECK (Status IN ('New', 'Processing', 'Shipped', 'Completed', 'Cancelled')), FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID));";
                    using (MySqlCommand cmd = new MySqlCommand(createOrders, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string createOrderItems = "CREATE TABLE IF NOT EXISTS OrderItems(OrderID INT NOT NULL, ProductID INT NOT NULL, Quantity INT NOT NULL CHECK (Quantity > 0), UnitPrice DECIMAL(12,2) NOT NULL CHECK (UnitPrice >= 0), PRIMARY KEY (OrderID, ProductID), FOREIGN KEY (OrderID) REFERENCES Orders(OrderID), FOREIGN KEY (ProductID) REFERENCES Products(ProductID));";
                    using (MySqlCommand cmd = new MySqlCommand(createOrderItems, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // insert scripts

                    var reader = new CsvReader();
                    reader.Read();

                    string[] Statuszok = { "New", "Processing", "Shipped", "Completed", "Cancelled" };
                    Random rnd = new Random();

                    string insertCategories = "INSERT IGNORE INTO Categories (CategoryName) VALUES (@CategoryName)";
                    using (MySqlCommand cmd = new MySqlCommand(insertCategories, conn))
                    {
                        foreach (var product in reader.products)
                        {
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@CategoryName", product.Category);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    string insertProducts = "INSERT INTO Products (ProductCode, ProductName, CategoryID, Unit, ListPrice) VALUES (@ProductCode, @ProductName, @CategoryID, @Unit, @ListPrice)";
                    string selectCategoryID = "SELECT CategoryID FROM Categories WHERE CategoryName = @CategoryName";
                    using (MySqlCommand selectcmd = new MySqlCommand(selectCategoryID, conn))
                    {
                        using (MySqlCommand cmd = new MySqlCommand(insertProducts, conn))
                        {
                            foreach (var product in reader.products)
                            {
                                selectcmd.Parameters.Clear();
                                selectcmd.Parameters.AddWithValue("@CategoryName", product.Category);
                                int categoryId = Convert.ToInt32(selectcmd.ExecuteScalar());

                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@ProductCode", product.ProductCode);
                                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                                cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                                cmd.Parameters.AddWithValue("@Unit", product.Unit);
                                cmd.Parameters.AddWithValue("@ListPrice", product.ListPrice);

                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    string insertCustomers = "INSERT INTO Customers (Email, CustomerName, City) VALUES (@Email, @CustomerName, @City)";
                    using (MySqlCommand cmd = new MySqlCommand(insertCustomers, conn))
                    {
                        foreach (var customer in reader.customers)
                        {
                            cmd.Parameters.Clear();

                            cmd.Parameters.AddWithValue("@Email", customer.Email);
                            cmd.Parameters.AddWithValue("@CustomerName", customer.CustomerName);
                            cmd.Parameters.AddWithValue("@City", customer.City);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    string insertOrders = "INSERT INTO Orders (OrderNumber, OrderDate, CustomerID, Status) VALUES (@OrderNumber, @OrderDate, @CustomerID, @Status)";
                    string selectCustomerID = "SELECT CustomerID FROM Customers WHERE Email = @Email";
                    using (MySqlCommand selectcmd = new MySqlCommand(selectCustomerID, conn))
                    {
                        using (MySqlCommand cmd = new MySqlCommand(insertOrders, conn))
                        {
                            foreach (var order in reader.orders)
                            {
                                selectcmd.Parameters.Clear();
                                selectcmd.Parameters.AddWithValue("@Email", order.Customer.Email);
                                int customerid = Convert.ToInt32(selectcmd.ExecuteScalar());

                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@OrderNumber", order.OrderNumber);
                                cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                                cmd.Parameters.AddWithValue("@CustomerID", customerid);
                                cmd.Parameters.AddWithValue("@Status", Statuszok[rnd.Next(Statuszok.Length)]);

                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    string insertOrderItems = "INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice) VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice)";
                    string selectOrderID = "SELECT OrderID FROM Orders WHERE OrderNumber = @OrderNumber";
                    string selectProductID = "SELECT ProductID FROM Products WHERE ProductCode = @ProductCode";
                    using (MySqlCommand selectorder = new MySqlCommand(selectOrderID, conn))
                    {
                        using (MySqlCommand selectproduct = new MySqlCommand(selectProductID, conn))
                        {
                            using (MySqlCommand cmd = new MySqlCommand(insertOrderItems, conn))
                            {
                                foreach (var order in reader.orders)
                                {
                                    selectorder.Parameters.Clear();
                                    selectorder.Parameters.AddWithValue("@OrderNumber", order.OrderNumber);
                                    int orderid = Convert.ToInt32(selectorder.ExecuteScalar());

                                    foreach (var item in order.Items)
                                    {
                                        selectproduct.Parameters.Clear();
                                        selectproduct.Parameters.AddWithValue("@ProductCode", item.Product.ProductCode);
                                        int productid = Convert.ToInt32(selectproduct.ExecuteScalar());

                                        cmd.Parameters.Clear();
                                        cmd.Parameters.AddWithValue("@OrderID", orderid);
                                        cmd.Parameters.AddWithValue("@ProductID", productid);
                                        cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                        cmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);

                                        cmd.ExecuteNonQuery();
                                    }
                                }
                                
                            }
                        }
                    }
                }
            }
			catch (Exception ex)
			{
                Console.WriteLine("Database error:" + ex.Message);
				throw;
			}
        }
        public List<int> ImportEredmenyek(string connString)
        {
            List<int> eredmenyek = new List<int>();
            string[] tablak = { "Categories", "Products", "Customers", "Orders", "OrderItems" };

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                foreach (var tabla in tablak)
                {
                    string query = "SELECT COUNT(*) FROM " + tabla;
                    using (MySqlCommand cmd = new MySqlCommand(query,conn))
                    {
                        int szam = Convert.ToInt32(cmd.ExecuteScalar());
                        eredmenyek.Add(szam);
                    }
                }
            }

            return eredmenyek;
        }

        public List<string> ArStatisztika(string connString)
        {
            List<string> adatok = new List<string>();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string legdragabb = "SELECT p.ProductName, c.CategoryName, CONCAT(ROUND(p.ListPrice, 0), ' Ft') AS ListPrice FROM Products p LEFT JOIN Categories c ON p.CategoryID = c.CategoryID ORDER BY p.ListPrice DESC LIMIT 1";
                string legolcsobb = "SELECT p.ProductName, c.CategoryName, CONCAT(ROUND(p.ListPrice, 0), ' Ft') AS ListPrice FROM Products p LEFT JOIN Categories c ON p.CategoryID = c.CategoryID ORDER BY p.ListPrice ASC LIMIT 1";
                string atlagar = "SELECT CONCAT(ROUND(AVG(ListPrice), 0), ' Ft') AS ListPrice FROM Products";

                using (MySqlCommand cmd = new MySqlCommand(legdragabb, conn))
                {
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        dr.Read();
                        adatok.Add(dr["ProductName"].ToString());
                        adatok.Add(dr["CategoryName"].ToString());
                        adatok.Add(dr["ListPrice"].ToString());
                    }
                }

                using (MySqlCommand cmd = new MySqlCommand(legolcsobb, conn))
                {
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        dr.Read();
                        adatok.Add(dr["ProductName"].ToString());
                        adatok.Add(dr["CategoryName"].ToString());
                        adatok.Add(dr["ListPrice"].ToString());
                    }
                }

                using (MySqlCommand cmd = new MySqlCommand(atlagar, conn))
                {
                    adatok.Add(cmd.ExecuteScalar().ToString());
                }
            }

            return adatok;
        }

        public List<string> Rendelesi_statisztika(string connString)
        {
            List<string> adatok = new List<string>();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string legnagyobbrendeles = "SELECT o.OrderNumber, c.CustomerName, DATE_FORMAT(o.OrderDate, '%Y.%m.%d') AS OrderDate, CONCAT(ROUND(SUM(oi.Quantity*oi.UnitPrice), 0), ' Ft') AS Vegosszeg FROM Orders o LEFT JOIN Customers c ON o.CustomerID = c.CustomerID LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID GROUP BY o.OrderNumber ORDER BY SUM(oi.Quantity*oi.UnitPrice) DESC LIMIT 1";
                string legkissebb = "SELECT o.OrderNumber, c.CustomerName, DATE_FORMAT(o.OrderDate, '%Y.%m.%d') AS OrderDate, CONCAT(ROUND(SUM(oi.Quantity*oi.UnitPrice), 0), ' Ft') AS Vegosszeg FROM Orders o LEFT JOIN Customers c ON o.CustomerID = c.CustomerID LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID GROUP BY o.OrderNumber ORDER BY SUM(oi.Quantity*oi.UnitPrice) ASC LIMIT 1";
                string atlagrendeles = "SELECT CONCAT(ROUND(AVG(osszeg), 0), ' Ft') AS atlag FROM (SELECT SUM(Quantity * UnitPrice) AS osszeg FROM OrderItems GROUP BY OrderID) as rendelesek";

                using (MySqlCommand cmd = new MySqlCommand(legnagyobbrendeles, conn))
                {
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        dr.Read();
                        adatok.Add(dr["OrderNumber"].ToString());
                        adatok.Add(dr["CustomerName"].ToString());
                        adatok.Add(dr["OrderDate"].ToString());
                        adatok.Add(dr["Vegosszeg"].ToString());
                    }
                }
                using (MySqlCommand cmd = new MySqlCommand(legkissebb, conn))
                {
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        dr.Read();
                        adatok.Add(dr["OrderNumber"].ToString());
                        adatok.Add(dr["CustomerName"].ToString());
                        adatok.Add(dr["OrderDate"].ToString());
                        adatok.Add(dr["Vegosszeg"].ToString());
                    }
                }
                using (MySqlCommand cmd = new MySqlCommand(atlagrendeles, conn))
                {
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        dr.Read();
                        adatok.Add(dr["atlag"].ToString());
                    }
                }
            }

            return adatok;
        }

        public List<string[]> VasarloiOsszesites(string connString)
        {
            List<string[]> adatok = new List<string[]>();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string query = "SELECT c.CustomerName, c.City, COUNT(DISTINCT o.OrderID) AS rendelesek, CONCAT(ROUND(SUM(oi.Quantity*oi.UnitPrice), 0), ' Ft') AS Osszesen FROM Customers c LEFT JOIN Orders o ON c.CustomerID = o.CustomerID LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID GROUP BY c.CustomerID ORDER BY rendelesek DESC";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            adatok.Add(new string[] { dr["CustomerName"].ToString(), dr["City"].ToString(), dr["rendelesek"].ToString(), dr["Osszesen"].ToString() });
                        }
                    }
                }
            }

            return adatok;
        }

        public List<string[]> TermekSzures(string connString, int min, int max, int rendezes)
        {
            List<string[]> adatok = new List<string[]>();

            string irany = rendezes == 2 ? "DESC" : "ASC";

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string query = "SELECT p.ProductCode, p.ProductName, c.CategoryName, ROUND(p.ListPrice, 0) AS Ar FROM Products p LEFT JOIN Categories c ON p.CategoryID = c.CategoryID WHERE p.ListPrice BETWEEN @Min AND @Max ORDER BY p.ListPrice " + irany;

                using (MySqlCommand cmd = new MySqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@Min", min);
                    cmd.Parameters.AddWithValue("@Max", max);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while(dr.Read())
                        {
                            adatok.Add(new string[] { dr["ProductCode"].ToString(), dr["ProductName"].ToString(), dr["CategoryName"].ToString(), dr["Ar"].ToString() });
                        }
                    }
                }
            }
            return adatok;
        }

        public string[]? VasarloAdatok(string connString, string email)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string query = "SELECT c.CustomerName, c.City, CONCAT(ROUND(SUM(oi.Quantity * oi.UnitPrice), 0), ' Ft') AS Osszes FROM Customers c LEFT JOIN Orders o ON c.CustomerID = o.CustomerID LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID WHERE c.Email = @Email GROUP BY c.CustomerID";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            return null;
                        }
                        return new string[] { dr["CustomerName"].ToString(), dr["City"].ToString(), dr["Osszes"].ToString() };
                    }
                }
            }
        }

        public List<string[]> VasarloRendelesei(string connString, string email)
        {
            List<string[]> adatok = new List<string[]>();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string query = "SELECT o.OrderNumber, DATE_FORMAT(o.OrderDate, '%Y.%m.%d.') AS Datum, COUNT(*) AS Termekek, CONCAT(ROUND(SUM(oi.Quantity * oi.UnitPrice), 0), ' Ft') AS Vegosszeg FROM Orders o JOIN Customers c ON o.CustomerID = c.CustomerID JOIN OrderItems oi ON o.OrderID = oi.OrderID WHERE c.Email = @Email GROUP BY o.OrderID ORDER BY o.OrderDate";

                using (MySqlCommand cmd = new MySqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            adatok.Add(new string[] { dr["OrderNumber"].ToString(), dr["Datum"].ToString(), dr["Termekek"].ToString(), dr["Vegosszeg"].ToString() });
                        }
                    }
                }
            }
            return adatok;
        }

        public List<string> WebshopStatisztika(string connString)
        {
            List<string> adatok = new List<string>();

            string[] lekerdezesek =
            {
                "SELECT COUNT(*) FROM Orders",
                "SELECT COUNT(*) FROM OrderItems",
                "SELECT ROUND(SUM(Quantity * UnitPrice)) FROM OrderItems",
                "SELECT ROUND(SUM(Quantity * UnitPrice) / COUNT(DISTINCT OrderID)) FROM OrderItems",
                "SELECT p.ProductName FROM OrderItems oi JOIN Products p ON oi.ProductID = p.ProductID GROUP BY p.ProductID ORDER BY SUM(oi.Quantity) DESC LIMIT 1",
                "SELECT SUM(Quantity) FROM OrderItems GROUP BY ProductID ORDER BY SUM(Quantity) DESC LIMIT 1",
                "SELECT c.CustomerName FROM Customers c JOIN Orders o ON c.CustomerID = o.CustomerID GROUP BY c.CustomerID ORDER BY COUNT(*) DESC LIMIT 1",
                "SELECT COUNT(*) FROM Orders GROUP BY CustomerID ORDER BY COUNT(*) DESC LIMIT 1"
            };

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                foreach (string query in lekerdezesek)
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        adatok.Add(cmd.ExecuteScalar().ToString());
                    }
                }
            }

            return adatok;
        }
    }
}
