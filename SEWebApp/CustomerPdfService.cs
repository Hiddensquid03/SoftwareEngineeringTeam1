
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SEWebApp.Models;

namespace SEWebApp.Services
{
    public static class CustomerPdfService
    {
        public static byte[] Generate(
            CustomerNoticeViewModel report)
        {
            var comments = report.Comments
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.CustomerCommentId)
                .ToList();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.PageColor(Colors.White);

                    page.DefaultTextStyle(style =>
                        style.FontSize(10)
                             .FontColor("#1E293B"));

                    // ANDtr header
                    page.Header().Column(header =>
                    {
                        header.Item()
                            .Text("ANDtr")
                            .Bold()
                            .FontSize(24)
                            .FontColor("#153F73");

                        header.Item()
                            .Text("Medical Device Safety Platform")
                            .FontSize(9)
                            .FontColor("#64748B");

                        header.Item()
                            .PaddingTop(10)
                            .LineHorizontal(1)
                            .LineColor("#CBD5E1");
                    });

                    page.Content()
                        .PaddingVertical(18)
                        .Column(content =>
                        {
                            content.Spacing(14);

                            content.Item()
                                .Text("Medical Device Recall Report")
                                .Bold()
                                .FontSize(18)
                                .FontColor("#153F73");

                            // Device information
                            content.Item()
                                .Background("#EFF6FF")
                                .Padding(15)
                                .Column(info =>
                                {
                                    info.Spacing(7);

                                    info.Item().Text(
                                    $"Device: {report.Title}");

                                    info.Item().Text(
                                    $"Manufacturer: {report.Manufacturer}");

                                    info.Item().Text(
                                    $"Recall Number: {report.RecallNumber}");

                                    info.Item().Text(
                                    $"Report Created: {report.NoticeDate:dd MMMM yyyy}");

                                    info.Item().Text("Report Status: Sent");

                                    info.Item().Text(
                                    $"Total Comments: {comments.Count}");
                                });

                            // Device description
                            content.Item()
                                .Text("Device Description")
                                .Bold()
                                .FontSize(13)
                                .FontColor("#153F73");

                            content.Item()
                                .Text(report.Description);

                            // Employee findings
                            content.Item()
                                .Text("Employee Risk Assessment")
                                .Bold()
                                .FontSize(13)
                                .FontColor("#153F73");

                            content.Item()
                                .Background("#F8FAFC")
                                .Padding(12)
                                .Text(
                                    string.IsNullOrWhiteSpace(report.ReportText)
                                        ? "No employee findings available."
                                        : report.ReportText);

                            // Customer comments
                            content.Item()
                                .Text($"Customer Comments ({comments.Count})")
                                .Bold()
                                .FontSize(13)
                                .FontColor("#153F73");

                            if (comments.Count == 0)
                            {
                                content.Item()
                                    .Text("No customer comments available.");
                            }
                            else
                            {
                                foreach (var comment in comments)
                                {
                                    content.Item()
                                        .Border(1)
                                        .BorderColor("#CBD5E1")
                                        .Padding(12)
                                        .Column(commentBox =>
                                        {
                                            commentBox.Spacing(6);

                                            commentBox.Item()
                                            .Text(
                                                $"Comment #{comment.CustomerCommentId}")
                                            .Bold()
                                            .FontColor("#2563EB");

                                            commentBox.Item()
                                            .Text(comment.CommentText);

                                            commentBox.Item()
                                            .Text(
                                                comment.CreatedAt.ToLocalTime()
                                                    .ToString("dd MMM yyyy, HH:mm"))
                                            .FontSize(9)
                                            .FontColor("#64748B");
                                        });
                                }
                            }
                        });

                    // Page number
                    page.Footer()
                        .AlignRight()
                        .Text(text =>
                        {
                            text.Span("Page ");
                            text.CurrentPageNumber();
                            text.Span(" of ");
                            text.TotalPages();
                        });
                });
            });

            return document.GeneratePdf();
        }
    }
}
