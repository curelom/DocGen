using FastEndpoints;
using Microsoft.AspNetCore.Http;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.IO;
using DocGen.Shared;

namespace DocGen.ApiService;

public class GenerateSustainingFormRequest
{
    public SustainingDocument Doc { get; set; } = new();
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}

public class GenerateSustainingFormEndpoint : Endpoint<GenerateSustainingFormRequest>
{
    public override void Configure()
    {
        Post("/generate-sustaining-form");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Generates a sustaining form PDF.";
        });
    }

    public override async Task HandleAsync(GenerateSustainingFormRequest req, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        using (var writer = new PdfWriter(ms))
        using (var pdf = new PdfDocument(writer))
        using (var doc = new Document(pdf))
        {
            doc.Add(new Paragraph("Sustaining Form"));
            doc.Add(new Paragraph($"Name: {req.Name}"));
            doc.Add(new Paragraph($"Address: {req.Address}"));
            doc.Add(new Paragraph($"Details: {req.Details}"));
        }
        ms.Position = 0;
        HttpContext.Response.ContentType = "application/pdf";
        HttpContext.Response.Headers.ContentDisposition = "attachment; filename=sustaining-form.pdf";
        await HttpContext.Response.Body.WriteAsync(ms.ToArray(), ct);
    }
}