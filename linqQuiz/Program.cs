using LINQ1;

namespace linqQuiz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region p1
            //var avgPriceByCategory2 = Product.GroupBy(p => p.CategoryID).Select(g => new
            //  {
            //     CategoryID = g.Key,
            //     AvgPrice = g.Average(x => x.UnitPrice)
            // }).OrderByDescending(x => x.AvgPrice);
            #endregion

            #region p2

            //var topSeafood2 = Product
            //    .Where(p => p.Category == "Seafood")
            //    .OrderByDescending(p => p.UnitPrice)
            //    .Take(5);
            #endregion

            #region p3
            //var customerTotals2 = Customer.GroupJoin(Orders,
            //   c => c.CustomerID,
            //  o => o.CustomerID,
            //  (c, os) => new
            //    {
            //        c.CustomerID,
            //        TotalAmount = os
            //    .SelectMany(o => o.OrderDetails)
            //    .Sum(od => od.UnitPrice * od.Quantity)
            //     }).OrderByDescending(x => x.TotalAmount);

            #endregion

            #region p4
            //var outOfStock2 = Product.Where(p => p.UnitsInStock == 0)
            //.OrderBy(p => p.ProductName)
            //.Select(p => p.ProductName);

            #endregion

            #region p5
            //var frequentCustomers2 = Order.GroupBy(o => o.CustomerID)
            //.Where(g => g.Count() > 10)
            //.Select(g => g.Key);

            #endregion

            #region p6
            //var condiments2 = Product.Where(p => p.Category.CategoryName == "Condiments");
            #endregion

            #region p7

            //var startsWithC2 = Product.Where(p => p.ProductName.StartsWith("C"));
            #endregion

            #region p8
           

            //var bigSpenders = Customer.Where(c => c.Orders.Any(o => o.Total > 300));
            #endregion
        }
    }
}
