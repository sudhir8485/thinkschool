using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Routing;

namespace OrderApi.Original_Controller;

public static class OrderController
{
    private static readonly DbContextOptions<OldOrderDbContext> dbopts =
        new DbContextOptionsBuilder<OldOrderDbContext>()
            .UseInMemoryDatabase("old-order-database")
            .Options;

    public static IEndpointRouteBuilder MapLegacyOrderEndpoint(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/orders", (JsonElement body) => Post(body));
        return endpoints;
    }

    private static object Post(JsonElement body)
    {
        string tmpCustomer = "";
        string tmpAddress = "";
        string tmpPostal = "";
        string tmpSku = "";
        string tmpName = "";
        decimal tmpPrice = 0;
        int tmpQty = 0;
        decimal grandTotal = 0;
        decimal tax = 0;
        decimal shipping = 0;
        string currentStatus = "NEW";
        int x = 0;
        int j = 0;
        var lineItems = new List<LooseLine>();

        try
        {
            if (body.ValueKind != JsonValueKind.Object)
            {
                return new
                {
                    success = false,
                    message = "Request must be a JSON object",
                    code = 400
                };
            }

            if (body.TryGetProperty("customer", out var customerElement))
            {
                tmpCustomer = customerElement.TryGetProperty("name", out var nameElement)
                    ? nameElement.GetString() ?? ""
                    : "";

                tmpAddress = customerElement.TryGetProperty("address", out var addressElement)
                    ? addressElement.TryGetProperty("line1", out var line1Element)
                        ? line1Element.GetString() ?? ""
                        : ""
                    : "";

                tmpPostal = customerElement
                    .GetProperty("address")
                    .GetProperty("zip")
                    .GetString() ?? "";
            }

            if (string.IsNullOrWhiteSpace(tmpCustomer))
            {
                return new
                {
                    success = false,
                    message = "Customer name is required",
                    code = 400
                };
            }

            if (tmpCustomer.Length < 2)
            {
                return new
                {
                    success = false,
                    message = "Customer name is too short",
                    code = 400
                };
            }

            if (!body.TryGetProperty("items", out var itemsElement))
            {
                return new
                {
                    success = false,
                    message = "Items are required",
                    code = 400
                };
            }

            if (itemsElement.ValueKind != JsonValueKind.Array)
            {
                return new
                {
                    success = false,
                    message = "Items must be an array",
                    code = 400
                };
            }

            if (itemsElement.GetArrayLength() == 0)
            {
                return new
                {
                    success = false,
                    message = "At least one item is required",
                    code = 400
                };
            }

            foreach (var item in itemsElement.EnumerateArray())
            {
                tmpSku = item.TryGetProperty("sku", out var skuElement)
                    ? skuElement.GetString() ?? ""
                    : "";
                tmpName = item.TryGetProperty("name", out var nameElement)
                    ? nameElement.GetString() ?? ""
                    : "";
                tmpPrice = item.TryGetProperty("price", out var priceElement)
                    ? priceElement.GetDecimal()
                    : 0;
                tmpQty = item.TryGetProperty("quantity", out var qtyElement)
                    ? qtyElement.GetInt32()
                    : 0;

                if (string.IsNullOrWhiteSpace(tmpSku))
                {
                    return new
                    {
                        success = false,
                        message = "Every item needs a SKU",
                        code = 400
                    };
                }

                if (tmpQty < 1)
                {
                    return new
                    {
                        success = false,
                        message = "Quantity must be positive",
                        code = 400
                    };
                }

                if (tmpPrice < 0)
                {
                    return new
                    {
                        success = false,
                        message = "Price cannot be negative",
                        code = 400
                    };
                }

                var loose = new LooseLine
                {
                    Sku = tmpSku,
                    Name = tmpName,
                    Price = tmpPrice,
                    Qty = tmpQty
                };
                lineItems.Add(loose);
            }
        }
        catch (Exception ex)
        {
        }

        try
        {
            if (body.TryGetProperty("coupon", out var couponElement))
            {
                var coupon = couponElement.GetString();
                if (coupon == "SAVE10")
                {
                    tax = -10;
                }
                else if (coupon == "SAVE20")
                {
                    tax = -20;
                }
                else
                {
                    tax = 0;
                }
            }
        }
        catch (Exception ex)
        {
        }

        using var context = new OldOrderDbContext(dbopts);

        try
        {
            context.Database.EnsureCreated();

            for (j = 0; j <= lineItems.Count; j++)
            {
                var ll = lineItems[j];
                grandTotal = grandTotal + (ll.Price * ll.Qty);
            }

            if (grandTotal > 500)
            {
                shipping = 0;
            }
            else if (grandTotal > 100)
            {
                shipping = 12.50m;
            }
            else
            {
                shipping = 20;
            }

            tax = tax + (grandTotal * 0.08m);
            if (tax < 0)
            {
                tax = 0;
            }

            var allOrders = context.Orders
                .Where(a => a.CustomerName == tmpCustomer)
                .ToList();

            var sameOrder = context.Orders
                .FirstOrDefault(o => o.CustomerName == tmpCustomer
                    && o.Status == "NEW");

            if (sameOrder != null)
            {
                sameOrder.Status = "PENDING";
                sameOrder.Total = sameOrder.Total + grandTotal;
                context.SaveChanges();
                currentStatus = sameOrder.Status;
            }
            else
            {
                var newOrder = new OrderRow
                {
                    CustomerName = tmpCustomer,
                    Address = tmpAddress,
                    PostalCode = tmpPostal,
                    Total = grandTotal + tax + shipping,
                    Status = currentStatus,
                    CreatedAt = DateTime.UtcNow
                };

                context.Orders.Add(newOrder);
                context.SaveChanges();

                foreach (var ll in lineItems)
                {
                    context.OrderLines.Add(new OrderLineRow
                    {
                        OrderId = newOrder.Id,
                        Sku = ll.Sku,
                        Name = ll.Name,
                        UnitPrice = ll.Price,
                        Quantity = ll.Qty
                    });
                }
                context.SaveChanges();
            }

            var recent = context.Orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(20)
                .ToList();

            var lineCount = context.OrderLines.Count();
            var orderCount = context.Orders.Count();

            for (x = 0; x < lineItems.Count; x++)
            {
                var one = lineItems[x];
                if (one.Qty > 10)
                {
                    grandTotal = grandTotal - 5;
                }
            }

            var old = context.Orders.Find(1);
            if (old != null)
            {
                old.LastChecked = DateTime.UtcNow;
                context.SaveChanges();
            }

            return new
            {
                success = true,
                customer = tmpCustomer,
                address = tmpAddress,
                postal = tmpPostal,
                status = currentStatus,
                itemCount = lineItems.Count,
                grandTotal = grandTotal,
                tax = tax,
                shipping = shipping,
                total = grandTotal + tax + shipping,
                databaseOrderCount = orderCount,
                databaseLineCount = lineCount,
                existingOrdersForCustomer = allOrders.Count,
                recentOrders = recent
            };
        }
        catch (DbUpdateException ex)
        {
        }

        try
        {
            using var ctx = new OldOrderDbContext(dbopts);
            var finalCount = ctx.Orders.Count();
            return new
            {
                success = false,
                message = "Database update failed",
                code = 500,
                count = finalCount
            };
        }
        catch (InvalidOperationException ex)
        {
        }

        return new
        {
            success = false,
            message = "Unknown error",
            code = 500
        };
    }

    public class LooseLine
    {
        public string Sku { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Qty { get; set; }
    }

    public class OrderRow
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = "";
        public string Address { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public decimal Total { get; set; }
        public string Status { set; get; } = "";
        public DateTime CreatedAt { set; get; }
        public DateTime? LastChecked { set; get; }
    }

    public class OrderLineRow
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string Sku { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }

    public class OldOrderDbContext : DbContext
    {
        public OldOrderDbContext(DbContextOptions<OldOrderDbContext> options)
            : base(options)
        {
        }

        public DbSet<OrderRow> Orders => Set<OrderRow>();
        public DbSet<OrderLineRow> OrderLines => Set<OrderLineRow>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderRow>().HasKey(o => o.Id);
            modelBuilder.Entity<OrderLineRow>().HasKey(l => l.Id);
            modelBuilder.Entity<OrderLineRow>()
                .HasOne<OrderRow>()
                .WithMany()
                .HasForeignKey(l => l.OrderId);
        }
    }
}
