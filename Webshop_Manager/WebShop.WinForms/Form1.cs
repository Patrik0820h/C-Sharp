using MySql.Data.MySqlClient;

namespace WebShop.WinForms
{
    public partial class Form1 : Form
    {
        private string connString = "server=localhost;uid=root;database=WebshopManager;port=3306";

        private List<CategoryRow> categories = new List<CategoryRow>();
        private List<ProductRow> products = new List<ProductRow>();
        private List<CustomerRow> customers = new List<CustomerRow>();
        private List<OrderRow> orders = new List<OrderRow>();
        private List<OrderItemRow> orderItems = new List<OrderItemRow>();

        private string aktualisTabla = "";

        public Form1()
        {
            InitializeComponent();
            dgvAdatok.ReadOnly = true;
            dgvAdatok.AllowUserToAddRows = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            if (categories.Count == 0)
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM Categories", conn))
                    {
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                CategoryRow c = new CategoryRow();
                                c.CategoryID = dr.GetInt32("CategoryID");
                                c.CategoryName = dr.GetString("CategoryName");
                                categories.Add(c);
                            }
                        }
                    }
                }
            }
            aktualisTabla = "Categories";
            Megjelenit();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            if (products.Count == 0)
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM Products", conn))
                    {
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ProductRow p = new ProductRow();
                                p.ProductID = dr.GetInt32("ProductID");
                                p.ProductCode = dr.GetString("ProductCode");
                                p.ProductName = dr.GetString("ProductName");
                                p.CategoryID = dr.GetInt32("CategoryID");
                                p.Unit = dr.GetString("Unit");
                                p.ListPrice = dr.GetDecimal("ListPrice");
                                products.Add(p);
                            }
                        }
                    }
                }
            }
            aktualisTabla = "Products";
            Megjelenit();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            if (customers.Count == 0)
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM Customers", conn))
                    {
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                CustomerRow c = new CustomerRow();
                                c.CustomerID = dr.GetInt32("CustomerID");
                                c.Email = dr.GetString("Email");
                                c.CustomerName = dr.GetString("CustomerName");
                                c.City = dr.GetString("City");
                                customers.Add(c);
                            }
                        }
                    }
                }
            }
            aktualisTabla = "Customers";
            Megjelenit();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            if (orders.Count == 0)
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM Orders", conn))
                    {
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                OrderRow o = new OrderRow();
                                o.OrderID = dr.GetInt32("OrderID");
                                o.OrderNumber = dr.GetString("OrderNumber");
                                o.OrderDate = dr.GetDateTime("OrderDate");
                                o.CustomerID = dr.GetInt32("CustomerID");
                                o.Status = dr.GetString("Status");
                                orders.Add(o);
                            }
                        }
                    }
                }
            }
            aktualisTabla = "Orders";
            Megjelenit();
        }

        private void btnOrderItems_Click(object sender, EventArgs e)
        {
            if (orderItems.Count == 0)
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM OrderItems", conn))
                    {
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                OrderItemRow oi = new OrderItemRow();
                                oi.OrderID = dr.GetInt32("OrderID");
                                oi.ProductID = dr.GetInt32("ProductID");
                                oi.Quantity = dr.GetInt32("Quantity");
                                oi.UnitPrice = dr.GetDecimal("UnitPrice");
                                orderItems.Add(oi);
                            }
                        }
                    }
                }
            }
            aktualisTabla = "OrderItems";
            Megjelenit();
        }

        private void txtKereses_TextChanged(object sender, EventArgs e)
        {
            Megjelenit();
        }

        private void btnKilepes_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Megjelenit()
        {
            string szoveg = txtKereses.Text.ToLower();

            if (aktualisTabla == "Categories")
            {
                List<CategoryRow> talalatok = new List<CategoryRow>();
                foreach (CategoryRow c in categories)
                {
                    if (c.CategoryID.ToString().Contains(szoveg) || c.CategoryName.ToLower().Contains(szoveg))
                    {
                        talalatok.Add(c);
                    }
                }
                dgvAdatok.DataSource = talalatok;
            }
            else if (aktualisTabla == "Products")
            {
                List<ProductRow> talalatok = new List<ProductRow>();
                foreach (ProductRow p in products)
                {
                    if (p.ProductCode.ToLower().Contains(szoveg) || p.ProductName.ToLower().Contains(szoveg) || p.Unit.ToLower().Contains(szoveg) || p.ListPrice.ToString().Contains(szoveg))
                    {
                        talalatok.Add(p);
                    }
                }
                dgvAdatok.DataSource = talalatok;
            }
            else if (aktualisTabla == "Customers")
            {
                List<CustomerRow> talalatok = new List<CustomerRow>();
                foreach (CustomerRow c in customers)
                {
                    if (c.Email.ToLower().Contains(szoveg) || c.CustomerName.ToLower().Contains(szoveg) || c.City.ToLower().Contains(szoveg))
                    {
                        talalatok.Add(c);
                    }
                }
                dgvAdatok.DataSource = talalatok;
            }
            else if (aktualisTabla == "Orders")
            {
                List<OrderRow> talalatok = new List<OrderRow>();
                foreach (OrderRow o in orders)
                {
                    if (o.OrderNumber.ToLower().Contains(szoveg) || o.OrderDate.ToString("yyyy.MM.dd").Contains(szoveg) || o.Status.ToLower().Contains(szoveg))
                    {
                        talalatok.Add(o);
                    }
                }
                dgvAdatok.DataSource = talalatok;
            }
            else if (aktualisTabla == "OrderItems")
            {
                List<OrderItemRow> talalatok = new List<OrderItemRow>();
                foreach (OrderItemRow oi in orderItems)
                {
                    if (oi.OrderID.ToString().Contains(szoveg) || oi.ProductID.ToString().Contains(szoveg) || oi.Quantity.ToString().Contains(szoveg) || oi.UnitPrice.ToString().Contains(szoveg))
                    {
                        talalatok.Add(oi);
                    }
                }
                dgvAdatok.DataSource = talalatok;
            }
        }
    }
}