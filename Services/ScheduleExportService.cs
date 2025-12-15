using System.Globalization;
using System.IO;
using System.Text;
using LabWork25.Data;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace LabWork25.Services;

public class ScheduleExportService
{
    public async Task SaveScheduleCsvAsync(DateTime day, string cinemaName)
    {
        if (string.IsNullOrWhiteSpace(cinemaName))
        {
            return;
        }

        await using var db = new AppDbContext();

        var query =
            from s in db.Sessions
            join f in db.Films on s.FilmId equals f.FilmId
            join h in db.Halls on s.HallId equals h.HallId
            where h.Cinema == cinemaName && s.StartDate.Date == day.Date
            orderby f.Title, s.StartDate
            select new
            {
                FilmTitle = f.Title,
                StartTime = s.StartDate,
                HallNumber = h.HallNumber,
                s.Price
            };

        var sessions = await query.ToListAsync();
        if (sessions.Count == 0)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "CSV файлы|*.csv",
            FileName = $"schedule_{cinemaName}_{day:yyyyMMdd}.csv"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        var sb = new StringBuilder();

        sb.AppendLine("Название фильма;Время начала;Зал;Цена");

        foreach (var s in sessions)
        {
            var line =
                $"{s.FilmTitle};{s.StartTime:HH\\:mm};{s.HallNumber};{s.Price.ToString(CultureInfo.InvariantCulture)}";
            sb.AppendLine(line);
        }

        await File.WriteAllTextAsync(dialog.FileName, sb.ToString(), Encoding.UTF8);
    }

    public async Task SaveScheduleXlsxByDayAllCinemasAsync(DateTime day)
    {
        await using var db = new AppDbContext();

        var query =
            from s in db.Sessions
            join f in db.Films on s.FilmId equals f.FilmId
            join h in db.Halls on s.HallId equals h.HallId
            where s.StartDate.Date == day.Date
            orderby h.Cinema, f.Title, s.StartDate
            select new
            {
                Cinema = h.Cinema,
                FilmTitle = f.Title,
                StartTime = s.StartDate,
                HallNumber = h.HallNumber,
                s.Price
            };

        var sessions = await query.ToListAsync();
        if (sessions.Count == 0)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "Excel файлы|*.xlsx",
            FileName = $"schedule_all_{day:yyyyMMdd}.xlsx"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        using var wb = new XLWorkbook();

        foreach (var group in sessions.GroupBy(s => s.Cinema))
        {
            var sheetName = string.IsNullOrWhiteSpace(group.Key) ? "Кинотеатр" : group.Key;
            var ws = wb.Worksheets.Add(sheetName);

            ws.Cell(1, 1).Value = "Название фильма";
            ws.Cell(1, 2).Value = "Время начала";
            ws.Cell(1, 3).Value = "Зал";
            ws.Cell(1, 4).Value = "Цена";

            var row = 2;
            foreach (var s in group.OrderBy(x => x.FilmTitle).ThenBy(x => x.StartTime))
            {
                ws.Cell(row, 1).Value = s.FilmTitle;
                ws.Cell(row, 2).Value = s.StartTime.ToString("HH:mm");
                ws.Cell(row, 3).Value = s.HallNumber;
                ws.Cell(row, 4).Value = s.Price;
                row++;
            }

            ws.Columns().AdjustToContents();
        }

        wb.SaveAs(dialog.FileName);
    }

    public async Task SaveScheduleXlsxForCinemaAsync(DateTime day, string cinemaName)
    {
        if (string.IsNullOrWhiteSpace(cinemaName))
        {
            return;
        }

        await using var db = new AppDbContext();

        var query =
            from s in db.Sessions
            join f in db.Films on s.FilmId equals f.FilmId
            join h in db.Halls on s.HallId equals h.HallId
            where h.Cinema == cinemaName && s.StartDate.Date == day.Date
            orderby f.Title, s.StartDate
            select new
            {
                FilmTitle = f.Title,
                StartTime = s.StartDate,
                HallNumber = h.HallNumber,
                s.Price
            };

        var sessions = await query.ToListAsync();
        if (sessions.Count == 0)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "Excel файлы|*.xlsx",
            FileName = $"schedule_{cinemaName}_{day:yyyyMMdd}.xlsx"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(string.IsNullOrWhiteSpace(cinemaName) ? "Кинотеатр" : cinemaName);

        ws.Cell(1, 1).Value = "Название фильма";
        ws.Cell(1, 2).Value = "Время начала";
        ws.Cell(1, 3).Value = "Зал";
        ws.Cell(1, 4).Value = "Цена";

        var row = 2;
        foreach (var s in sessions)
        {
            ws.Cell(row, 1).Value = s.FilmTitle;
            ws.Cell(row, 2).Value = s.StartTime.ToString("HH:mm");
            ws.Cell(row, 3).Value = s.HallNumber;
            ws.Cell(row, 4).Value = s.Price;
            row++;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(dialog.FileName);
    }

    public async Task SaveScheduleHtmlForCinemaAsync(DateTime day, string cinemaName)
    {
        if (string.IsNullOrWhiteSpace(cinemaName))
        {
            return;
        }

        await using var db = new AppDbContext();

        var query =
            from s in db.Sessions
            join f in db.Films on s.FilmId equals f.FilmId
            join h in db.Halls on s.HallId equals h.HallId
            where h.Cinema == cinemaName && s.StartDate.Date == day.Date
            orderby f.Title, s.StartDate
            select new
            {
                FilmTitle = f.Title,
                StartTime = s.StartDate,
                HallNumber = h.HallNumber,
                s.Price
            };

        var sessions = await query.ToListAsync();
        if (sessions.Count == 0)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "HTML файлы|*.html",
            FileName = $"schedule_{cinemaName}_{day:yyyyMMdd}.html"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"ru\"><head><meta charset=\"utf-8\" />");
        sb.AppendLine($"<title>Расписание {cinemaName} на {day:dd.MM.yyyy}</title>");
        sb.AppendLine("</head><body>");
        sb.AppendLine($"<h2>Расписание на {day:dd.MM.yyyy}, {cinemaName}</h2>");
        sb.AppendLine("<table border=\"1\" cellspacing=\"0\" cellpadding=\"4\">");
        sb.AppendLine("<tr><th>Название фильма</th><th>Время начала</th><th>Зал</th><th>Цена</th></tr>");

        foreach (var s in sessions)
        {
            sb.AppendLine(
                $"<tr><td>{System.Net.WebUtility.HtmlEncode(s.FilmTitle)}</td><td>{s.StartTime:HH:mm}</td><td>{s.HallNumber}</td><td>{s.Price.ToString(CultureInfo.InvariantCulture)}</td></tr>");
        }

        sb.AppendLine("</table></body></html>");

        await File.WriteAllTextAsync(dialog.FileName, sb.ToString(), Encoding.UTF8);
    }
}


