using Microsoft.VisualStudio.TestTools.UnitTesting;
using WebShop.Logic;

namespace WebShop.Tests
{
    [TestClass]
    public class WebShopTests
    {
        private string termekekFejlec = "ProductCode;ProductName;Category;Unit;ListPrice\n";
        private string rendelesekFejlec = "OrderNumber;OrderDate;Email;CustomerName;City;ProductCode;Quantity;UnitPrice\n";

        private string termekek = "P001;Logitech K120;Billentyuzetek;db;4990\n" + "P002;Samsung SSD 1TB;Hattertarak;db;28990\n";

        private CsvReader Beolvas(string termekSorok, string rendelesSorok)
        {
            File.WriteAllText("products.csv", termekekFejlec + termekSorok);
            File.WriteAllText("orders.csv", rendelesekFejlec + rendelesSorok);

            CsvReader reader = new CsvReader();
            reader.Read();
            return reader;
        }

        [TestMethod]
        public void CsvReader_ReadProducts()
        {
            CsvReader reader = Beolvas(termekek, "");

            Assert.AreEqual(2, reader.products.Count);
            Assert.AreEqual("P001", reader.products[0].ProductCode);
            Assert.AreEqual("Logitech K120", reader.products[0].ProductName);
            Assert.AreEqual("Hattertarak", reader.products[1].Category);
            Assert.AreEqual(28990m, reader.products[1].ListPrice);
        }

        [TestMethod]
        public void CsvReader_ReadOrders()
        {
            string rendelesek = "ORD001;2026-09-10;anna@email.hu;Kovacs Anna;Budapest;P001;2;4990\n";

            CsvReader reader = Beolvas(termekek, rendelesek);

            Assert.AreEqual(1, reader.orders.Count);
            Assert.AreEqual("ORD001", reader.orders[0].OrderNumber);
            Assert.AreEqual("anna@email.hu", reader.orders[0].Customer.Email);
            Assert.AreEqual(1, reader.orders[0].Items.Count);
            Assert.AreEqual(2, reader.orders[0].Items[0].Quantity);
        }

        [TestMethod]
        public void ImportService_GroupOrders()
        {
            string rendelesek = "ORD001;2026-09-10;anna@email.hu;Kovacs Anna;Budapest;P001;1;4990\n" + "ORD001;2026-09-10;anna@email.hu;Kovacs Anna;Budapest;P002;1;28990\n";

            CsvReader reader = Beolvas(termekek, rendelesek);

            Assert.AreEqual(1, reader.orders.Count);
            Assert.AreEqual(2, reader.orders[0].Items.Count);
        }

        [TestMethod]
        public void ImportService_GroupCustomers()
        {
            string rendelesek = "ORD001;2026-09-10;anna@email.hu;Kovacs Anna;Budapest;P001;1;4990\n" + "ORD002;2026-09-12;anna@email.hu;Kovacs Anna;Budapest;P002;1;28990\n";

            CsvReader reader = Beolvas(termekek, rendelesek);

            Assert.AreEqual(1, reader.customers.Count);
            Assert.AreEqual(2, reader.customers[0].Orders.Count);
            Assert.AreEqual(2, reader.orders.Count);
        }

        [TestMethod]
        public void ValidationService_InvalidQuantity()
        {
            string rendelesek = "ORD001;2026-09-10;anna@email.hu;Kovacs Anna;Budapest;P001;0;4990\n" + "ORD001;2026-09-10;anna@email.hu;Kovacs Anna;Budapest;P002;-1;28990\n";

            CsvReader reader = Beolvas(termekek, rendelesek);

            Assert.IsFalse(reader.orders[0].Items.Count > 0);
        }

        [TestMethod]
        public void ValidationService_UnknownProduct()
        {
            string rendelesek = "ORD001;2026-09-10;anna@email.hu;Kovacs Anna;Budapest;P999;1;4990\n" + "ORD001;2026-09-10;anna@email.hu;Kovacs Anna;Budapest;P001;1;4990\n";

            CsvReader reader = Beolvas(termekek, rendelesek);

            Assert.AreEqual(1, reader.orders[0].Items.Count);
            Assert.IsTrue(reader.orders[0].Items[0].Product.ProductCode == "P001");
            Assert.IsFalse(reader.orders[0].Items[0].Product.ProductCode == "P999");
        }
    }
}