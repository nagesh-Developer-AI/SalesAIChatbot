using OfficeOpenXml;
using SalesAIChatbot.Data;
using SalesAIChatbot.Models;

namespace SalesAIChatbot.Services
{
    public class ExcelService
    {
        private readonly AppDbContext _context;

        public ExcelService(AppDbContext context)
        {
            _context = context;
        }

        public void ImportExcel(string filePath)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(new FileInfo(filePath));

            var sheet = package.Workbook.Worksheets[0];

            int rows = sheet.Dimension.Rows;

            for (int i = 2; i <= rows; i++)
            {
                var data = new SalesData
                {
                    Username = sheet.Cells[i, 1].Text,
                    ProductName = sheet.Cells[i, 2].Text,
                    Category = sheet.Cells[i, 3].Text,

                    PurchaseDate = DateTime.Parse(sheet.Cells[i, 4].Text),

                    Price = double.Parse(sheet.Cells[i, 5].Text),

                    Location = sheet.Cells[i, 6].Text
                };
                _context.Sales.Add(data);
            }

            _context.SaveChanges();
        }
    }
}