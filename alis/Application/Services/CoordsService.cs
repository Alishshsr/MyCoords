using System.Globalization;
using alis.Data;
using alis.Dtos;
using alis.Models;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace alis.Application.Services
{
    public class CoordsService
    {
        private readonly ApplicationDbContext _context;

        public CoordsService(ApplicationDbContext context)
        {
            _context = context;
        }

      
        public async Task<Coords> AddAsync(CoordsDto dto)
        {
            var coords = new Coords
            {
                Id = Guid.NewGuid(),
                Accuracy = dto.Accuracy,
                Coordinates = new Point(dto.Longitude, dto.Latitude) { SRID = 4326 },
                CreatedAt = DateTime.UtcNow
            };

            await _context.Coords.AddAsync(coords);
            await _context.SaveChangesAsync();

            return coords;
        }

        public async Task<List<object>> GetAllAsync()
        {
            return await _context.Coords
                .OrderBy(c => c.CreatedAt)
                .Select(c => new
                {
                    latitude = c.Coordinates.Y,
                    longitude = c.Coordinates.X,
                    accuracy = c.Accuracy,
                    createdAt = c.CreatedAt
                })
                .ToListAsync<object>();
        }

        public async Task<List<object>> GetInBoundingBoxAsync(double minLat, double minLon, double maxLat, double maxLon)
        {
            var polygon = new Polygon(new LinearRing(new[]
            {
                new Coordinate(minLon, minLat),
                new Coordinate(minLon, maxLat),
                new Coordinate(maxLon, maxLat),
                new Coordinate(maxLon, minLat),
                new Coordinate(minLon, minLat)
            }))
            { SRID = 4326 };

            return await _context.Coords
                .Where(c => polygon.Contains(c.Coordinates))
                .OrderBy(c => c.CreatedAt)
                .Select(c => new
                {
                    lat = c.Coordinates.Y,
                    lon = c.Coordinates.X,
                    accuracy = c.Accuracy,
                    createdAt = c.CreatedAt
                })
                .ToListAsync<object>();
        }

        public async Task<int> ImportExcelAsync(Stream fileStream)
        {
            using var document = SpreadsheetDocument.Open(fileStream, false);
            var sheet = document.WorkbookPart.Workbook.Sheets.GetFirstChild<Sheet>();
            if (sheet == null) return 0;

            var worksheetPart = (WorksheetPart)document.WorkbookPart.GetPartById(sheet.Id);
            var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
            if (sheetData == null) return 0;

            var rows = sheetData.Elements<Row>().Skip(1); // пропускаем заголовок
            var coordsList = new List<Coords>();

            foreach (var row in rows)
            {
                var cells = row.Elements<Cell>().ToArray();
                if (cells.Length < 3) continue;

                if (!int.TryParse(GetCellValue(document, cells[2]), out int accuracy)) continue;

                if (!double.TryParse(GetCellValue(document, cells[0]), NumberStyles.Any, CultureInfo.InvariantCulture, out double latitude)) continue;
                if (!double.TryParse(GetCellValue(document, cells[1]), NumberStyles.Any, CultureInfo.InvariantCulture, out double longitude)) continue;

                coordsList.Add(new Coords
                {
                    Id = Guid.NewGuid(),
                    Coordinates = new Point(longitude, latitude) { SRID = 4326 },
                    Accuracy = accuracy,
                    CreatedAt = DateTime.UtcNow
                });
            }

            if (coordsList.Count > 0)
            {
                await _context.Coords.AddRangeAsync(coordsList);
                await _context.SaveChangesAsync();
            }

            return coordsList.Count;
        }

        private string GetCellValue(SpreadsheetDocument doc, Cell cell)
        {
            if (cell.CellValue == null) return "";
            string value = cell.CellValue.InnerText;

            if (cell.DataType != null && cell.DataType == CellValues.SharedString)
            {
                return doc.WorkbookPart.SharedStringTablePart.SharedStringTable
                    .Elements<SharedStringItem>()
                    .ElementAt(int.Parse(value)).InnerText;
            }

            return value;
        }
    }
}