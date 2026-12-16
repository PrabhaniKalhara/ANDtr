using ANDtrSafetyMvc.Models;
using System.Text;

namespace ANDtrSafetyMvc.Services;

/// <summary>A small dependency-free PDF writer for printable review summaries.</summary>
public sealed class SimplePdfReportService : IPdfReportService
{
    public byte[] CreateReviewReport(Review review)
    {
        var lines = new List<string>
        {
            "AND SAFETY PORTAL - RISK REVIEW REPORT",
            "",
            $"Review: {review.Title}",
            $"Owner: {review.Employee?.FullName ?? "Employee"}",
            $"Created: {review.CreatedAt.ToLocalTime():yyyy-MM-dd HH:mm}",
            $"Status: {review.Status}",
            $"Description: {review.Description ?? "-"}",
            "",
            "SELECTED SAFETY NOTICES"
        };

        foreach (var item in review.Items.OrderBy(i => i.Notice?.NoticeNumber))
        {
            var notice = item.Notice;
            if (notice is null) continue;
            lines.Add("------------------------------------------------------------");
            lines.Add($"{notice.NoticeNumber} | {notice.Title}");
            lines.Add($"Device: {notice.DeviceName} | Manufacturer: {notice.Manufacturer}");
            lines.Add($"Type: {notice.DeviceType} | Severity: {notice.SeverityClass} | Risk review: {item.RiskLevel}");
            lines.Add($"Published: {notice.DatePublished:yyyy-MM-dd} | Problem: {notice.ProblemType}");
            lines.AddRange(Wrap("Summary: " + notice.Summary, 92));
            lines.AddRange(Wrap("Safety information: " + notice.SafetyInformation, 92));
            lines.AddRange(Wrap("Recommended action: " + notice.RecommendedAction, 92));
            lines.Add("Comments:");
            if (!item.Comments.Any()) lines.Add("  No comments.");
            foreach (var comment in item.Comments.OrderBy(c => c.CreatedAt))
            {
                var editMark = comment.IsEdited ? " (edited)" : string.Empty;
                lines.AddRange(Wrap($"  [{comment.CommentType}] {comment.Author?.FullName ?? "User"} - {comment.CreatedAt.ToLocalTime():yyyy-MM-dd HH:mm}{editMark}: {comment.CommentText}", 88));
            }
        }
        lines.Add("");
        lines.Add($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
        lines.Add("This report contains the notices and discussion saved in this risk review.");
        return BuildPdf(lines);
    }

    private static IEnumerable<string> Wrap(string text, int width)
    {
        text = ToAscii(text);
        if (text.Length <= width) { yield return text; yield break; }
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var current = new StringBuilder();
        foreach (var word in words)
        {
            if (current.Length > 0 && current.Length + word.Length + 1 > width)
            {
                yield return current.ToString();
                current.Clear();
            }
            if (current.Length > 0) current.Append(' ');
            current.Append(word);
        }
        if (current.Length > 0) yield return current.ToString();
    }

    private static byte[] BuildPdf(List<string> input)
    {
        const int linesPerPage = 49;
        var pages = input.Chunk(linesPerPage).Select(c => c.ToArray()).ToList();
        if (pages.Count == 0) pages.Add(Array.Empty<string>());
        var fontObjectId = 3 + pages.Count * 2;
        var objects = new List<string>();
        objects.Add("<< /Type /Catalog /Pages 2 0 R >>");
        var kids = string.Join(" ", Enumerable.Range(0, pages.Count).Select(i => $"{3 + i * 2} 0 R"));
        objects.Add($"<< /Type /Pages /Kids [{kids}] /Count {pages.Count} >>");

        for (var i = 0; i < pages.Count; i++)
        {
            var pageId = 3 + i * 2;
            var contentId = pageId + 1;
            var content = new StringBuilder("BT\n/F1 9 Tf\n50 790 Td\n12 TL\n");
            foreach (var line in pages[i])
                content.Append('(').Append(EscapePdf(ToAscii(line))).Append(") Tj\nT*\n");
            content.Append("ET");
            var contentBytes = Encoding.ASCII.GetBytes(content.ToString());
            objects.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 842] /Resources << /Font << /F1 {fontObjectId} 0 R >> >> /Contents {contentId} 0 R >>");
            objects.Add($"<< /Length {contentBytes.Length} >>\nstream\n{content}\nendstream");
        }
        objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");

        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Encoding.ASCII, 1024, leaveOpen: true);
        writer.NewLine = "\n";
        writer.Write("%PDF-1.4\n");
        writer.Flush();
        var offsets = new List<long> { 0 };
        for (var i = 0; i < objects.Count; i++)
        {
            writer.Flush();
            offsets.Add(stream.Position);
            writer.Write($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
            writer.Flush();
        }
        var xrefPosition = stream.Position;
        writer.Write($"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1)) writer.Write($"{offset:0000000000} 00000 n \n");
        writer.Write($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPosition}\n%%EOF");
        writer.Flush();
        return stream.ToArray();
    }

    private static string EscapePdf(string value) => value.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    private static string ToAscii(string value) => new(value.Select(c => c is >= ' ' and <= '~' ? c : '?').ToArray());
}
