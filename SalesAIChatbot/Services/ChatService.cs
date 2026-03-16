using SalesAIChatbot.Data;
using Microsoft.EntityFrameworkCore;

namespace SalesAIChatbot.Services
{
    public class ChatService
    {
        private readonly MLModelService _mlModel;
        private readonly AppDbContext _context;

        public ChatService(MLModelService mlModel, AppDbContext context)
        {
            _mlModel = mlModel;
            _context = context;
        }


        public async Task<string> ProcessQuestion(string message)
        {
            message = message.ToLower();

            string intent = _mlModel.PredictIntent(message);

            var words = message.Split(" ", StringSplitOptions.RemoveEmptyEntries);

            // ---------------- USER QUERY ----------------
            if (intent == "UserQuery")
            {
                string username = words.FirstOrDefault(w =>
                    _context.Sales.Any(x => x.Username.ToLower() == w));

                if (username == null)
                    return "User not found.";

                var products = await _context.Sales
                    .Where(x => x.Username.ToLower() == username)
                    .Select(x => x.ProductName)
                    .Distinct()
                    .ToListAsync();

                return $"{username} bought {products.Count} products: {FormatList(products)}";
            }

            // ---------------- PRODUCT QUERY ----------------
            if (intent == "ProductQuery")
            {
                string product = words.Last();

                var users = await _context.Sales
                    .Where(x => x.ProductName.ToLower().Contains(product))
                    .Select(x => x.Username)
                    .Distinct()
                    .ToListAsync();

                if (users.Count == 0)
                    return $"No users found who bought {product}.";

                return $"{users.Count} users bought {product}: {FormatList(users)}";
            }

            // ---------------- LOCATION QUERY ----------------
            if (intent == "LocationQuery")
            {
                string location = words.Last();

                var purchases = await _context.Sales
                    .Where(x => x.Location.ToLower() == location)
                    .Select(x => x.ProductName)
                    .Distinct()
                    .ToListAsync();

                return $"{purchases.Count} purchases found in {location}: {FormatList(purchases)}";
            }

            // ---------------- PRICE QUERY ----------------
            if (intent == "PriceQuery")
            {
                var numberWord = words.FirstOrDefault(w => double.TryParse(w, out _));

                if (numberWord == null)
                    return "Please provide a valid price.";

                double price = double.Parse(numberWord);

                var products = await _context.Sales
                    .Where(x => x.Price > price)
                    .Select(x => x.ProductName)
                    .Distinct()
                    .ToListAsync();

                return $"{products.Count} purchases above ₹{price}: {FormatList(products)}";
            }

            // ---------------- DATE QUERY ----------------
            if (intent == "DateQuery")
            {
                var numberWord = words.FirstOrDefault(w => int.TryParse(w, out _));

                if (numberWord == null)
                    return "Please provide a valid year.";

                int year = int.Parse(numberWord);

                var products = await _context.Sales
                    .Where(x => x.PurchaseDate.Year > year)
                    .Select(x => x.ProductName)
                    .Distinct()
                    .ToListAsync();

                return $"{products.Count} purchases after {year}: {FormatList(products)}";
            }

            if (message.Contains("top selling") || message.Contains("most sold"))
            {
                var product = await _context.Sales
                    .GroupBy(x => x.ProductName)
                    .Select(g => new
                    {
                        Product = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(x => x.Count)
                    .FirstOrDefaultAsync();

                if (product == null)
                    return "No sales data available.";

                return $"Top selling product is {product.Product} with {product.Count} purchases.";
            }

            if (message.Contains("most active user") || message.Contains("top customer"))
            {
                var user = await _context.Sales
                    .GroupBy(x => x.Username)
                    .Select(g => new
                    {
                        User = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(x => x.Count)
                    .FirstOrDefaultAsync();

                if (user == null)
                    return "No users found.";

                return $"Most active user is {user.User} with {user.Count} purchases.";
            }

            if (message.Contains("recent purchases") || message.Contains("latest"))
            {
                var purchases = await _context.Sales
                    .OrderByDescending(x => x.PurchaseDate)
                    .Take(10)
                    .Select(x => $"{x.Username} bought {x.ProductName} on {x.PurchaseDate:yyyy-MM-dd}")
                    .ToListAsync();

                return "Recent purchases: " + FormatList(purchases);
            }

            return "Sorry, I couldn't understand your question.";
        }

        private string FormatList<T>(IEnumerable<T> list)
        {
            return string.Join(", ", list);
        }
    }



    
    }