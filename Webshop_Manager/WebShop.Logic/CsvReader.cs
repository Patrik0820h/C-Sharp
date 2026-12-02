using Webshop.DTO;

namespace WebShop.Logic
{
    public class CsvReader
    {
        public List<Product> products = new List<Product>();
        public List<Customer> customers = new List<Customer>();
        public List<Order> orders = new List<Order>();
        public void Read()
        {
            if (!File.Exists("products.csv"))
            {
                Console.WriteLine("Nem talalhato a products.csv file");
                return;
            }
            using (StreamReader sr = new StreamReader("products.csv"))
            {

                sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    var sor = sr.ReadLine();

                    if (sor == null)
                    {
                        Console.WriteLine("A products.csv olvasasa kozben a sor null erteket kapott.");
                        break;
                    }

                    string[] bontott_sor = sor.Split(';');

                    if (bontott_sor.Length < 5)
                    {
                        Console.WriteLine("Hibas vagy hianyos CSV sor!");
                        continue;
                    }

                    if (bontott_sor.Any(string.IsNullOrWhiteSpace))
                    {
                        Console.WriteLine("Hianyzik egy kotelezo mezo!");
                        continue;
                    }

                    if (!decimal.TryParse(bontott_sor[4], out decimal result)) 
                    {
                        Console.WriteLine("Hibas decimal formatum!");
                        continue;
                    }

                    if (result < 0)
                    {
                        Console.WriteLine("Az ar csak pozitiv szam lehet!");
                        continue;
                    }

                    Product newproduct = new Product(bontott_sor[0], bontott_sor[1], bontott_sor[2], bontott_sor[3], result);
                    products.Add(newproduct);
                }
            }

            if (!File.Exists("orders.csv"))
            {
                Console.WriteLine("Nem talalhato a orders.csv file");
                return;
            }
            using (StreamReader sr = new StreamReader("orders.csv"))
            {

                sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    var sor = sr.ReadLine();

                    if (sor == null)
                    {
                        Console.WriteLine("A orders.csv olvasasa kozben a sor null erteket kapott.");
                        break;
                    }

                    string[] bontott_sor = sor.Split(';');

                    if (bontott_sor.Length < 8)
                    {
                        Console.WriteLine("Hibas vagy hianyos CSV sor!");
                        continue;
                    }

                    if (bontott_sor.Any(string.IsNullOrWhiteSpace))
                    {
                        Console.WriteLine("Hianyzik egy kotelezo mezo!");
                        continue;
                    }

                    Customer? customer = customers.FirstOrDefault(c => c.Email == bontott_sor[2]);

                    if (customer == null)
                    {
                        customer = new Customer(bontott_sor[2], bontott_sor[3], bontott_sor[4]);
                        customers.Add(customer);
                    }

                    if (!DateTime.TryParse(bontott_sor[1], out DateTime result))
                    {
                        Console.WriteLine("Hibas datumformatum!");
                        continue;
                    }

                    Order? order = orders.FirstOrDefault(o => o.OrderNumber == bontott_sor[0]);

                    if (order == null)
                    {
                        order = new Order(bontott_sor[0], result, customer);

                        orders.Add(order);
                        customer.Orders.Add(order);
                    }
                    else
                    {
                        if (order.OrderDate != result)
                        {
                            Console.WriteLine("Eltero datum tartozik ugyanahhoz a rendeleshez!");
                            continue;
                        }
                    }

                    Product? product = products.FirstOrDefault(p => p.ProductCode == bontott_sor[5]);

                    if (product == null)
                    {
                        Console.WriteLine("A termek nem talalhato!");
                        continue;
                    }

                    if (!int.TryParse(bontott_sor[6], out int result2))
                    {
                        Console.WriteLine("Nem megfelelo szam formatum!");
                        continue;
                    }

                    if (!decimal.TryParse(bontott_sor[7], out decimal result3))
                    {
                        Console.WriteLine("Nem megfelelo decimal formatum!");
                        continue;
                    }

                    if (result2 <= 0)
                    {
                        Console.WriteLine("A mennyiseg csak pozitiv egesz szam lehet!");
                        continue;
                    }

                    if (result3 < 0)
                    {
                        Console.WriteLine("Az ar csak pozitiv szam lehet!");
                        continue;
                    }

                    OrderItem neworderitem = new OrderItem(order, product, result2, result3);

                    order.Items.Add(neworderitem);
                }
            }
        }
    }
}