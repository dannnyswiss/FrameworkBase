using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Linq;
using Base.BoundedContextCustomers;
using Base.BoundedContextOrders;
using Base.Classes;
using Base.Data;
using Base.SalesBoundedContext;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Base.Test
{
    /// <summary>Runs the data layer against a LocalDB database that each test creates afresh.</summary>
    [TestClass]
    public class ContextTests
    {
        private int _customerId;

        [TestInitialize]
        public void CreateDatabase()
        {
            Database.SetInitializer(new DropCreateDatabaseAlways<DatabaseInitializationContext>());
            using (var context = new DatabaseInitializationContext())
            {
                context.Database.Initialize(force: true);
            }

            using (var context = new SalesContext())
            {
                var customer = new Customer { FirstName = "Dan", LastName = "Swiss" };
                context.Customers.Add(customer);
                context.SaveChanges();
                _customerId = customer.Id;
            }
        }

        [ClassCleanup]
        public static void RemoveDatabase()
        {
            using (var context = new DatabaseInitializationContext())
            {
                context.Database.Delete();
            }
        }

        [TestMethod]
        public void The_returns_context_reads_the_same_customer_table()
        {
            using (var context = new ReturnsContext())
            {
                Assert.AreEqual("Dan Swiss", context.Customers.Single().FullName);
            }
        }

        [TestMethod]
        public void The_sales_context_knows_more_than_three_entities()
        {
            using (var context = new SalesContext())
            {
                var objects = ((IObjectContextAdapter)context).ObjectContext;

                Assert.IsTrue(objects.MetadataWorkspace.GetItems<EntityType>(DataSpace.CSpace).Count > 3);
            }
        }

        [TestMethod]
        public void A_change_made_in_one_context_is_seen_in_another()
        {
            using (var context = new SalesContext())
            {
                context.Customers.Find(_customerId).FirstName = "Daniel";
                context.SaveChanges();
            }

            using (var context = new ReturnsContext())
            {
                Assert.AreEqual("Daniel Swiss", context.Customers.Single().FullName);
            }
        }

        [TestMethod]
        public void A_customer_can_be_found_by_id()
        {
            using (var unitOfWork = new UnitOfWorkCustomer())
            using (var repository = new CustomerRepository(unitOfWork))
            {
                Assert.AreEqual("Swiss", repository.Find(_customerId)?.LastName);
                Assert.IsNull(repository.Find(_customerId + 100));
            }
        }

        [TestMethod]
        public void An_order_can_be_saved_and_found_by_id()
        {
            int orderId;
            using (var context = new OrderContext())
            {
                var order = new Order { Name = "First", OrderDate = DateTime.Today, ModifiedDate = DateTime.Today, CustomerId = _customerId };
                context.Orders.Add(order);
                context.SaveChanges();
                orderId = order.Id;
            }

            using (var repository = new OrderRepository())
            {
                Assert.AreEqual("First", repository.Find(orderId)?.Name);
            }
        }

        [TestMethod]
        public void A_shipping_address_can_be_saved()
        {
            using (var context = new DatabaseInitializationContext())
            {
                context.ShippingAddresses.Add(new ShippingAddress { City = "Kansas City", CustomerId = _customerId });

                Assert.AreEqual(1, context.SaveChanges());
            }
        }
    }
}
