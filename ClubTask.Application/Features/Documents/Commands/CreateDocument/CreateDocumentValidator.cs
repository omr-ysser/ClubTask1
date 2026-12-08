using ClubTask.Domain.Enums;

namespace ClubTask.Application.Features.Documents.Commands.CreateDocument;

public sealed class CreateDocumentValidator
{
    public const int MaxFileBytes = 5 * 1024 * 1024;

    public string? Validate(
        CreateDocumentCommand command,
        out DocumentFileType? fileType,
        out string? contentType)
    {
        fileType = null;
        contentType = null;

        if (command.Content is not { Length: > 0 } content)
            return "Upload a file.";

        if (content.Length > MaxFileBytes)
            return "The file must be 5 MB or smaller.";

        fileType = DetectFileType(content);

        contentType = fileType switch
        {
            DocumentFileType.Png => "image/png",
            DocumentFileType.Jpeg => "image/jpeg",
            DocumentFileType.Webp => "image/webp",
            DocumentFileType.Pdf => "application/pdf",
            _ => null
        };

        return contentType is null
            ? "Upload a PNG, JPG, WEBP, or PDF file."
            : null;
    }

    private static DocumentFileType? DetectFileType(ReadOnlySpan<byte> content)
    {
        ReadOnlySpan<byte> pngSignature =
            [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

        ReadOnlySpan<byte> jpegSignature = [0xFF, 0xD8, 0xFF];

        if (content.StartsWith(pngSignature))
            return DocumentFileType.Png;

        if (content.StartsWith(jpegSignature))
            return DocumentFileType.Jpeg;

        if (content.Length >= 12 &&
            content[..4].SequenceEqual("RIFF"u8) &&
            content[8..12].SequenceEqual("WEBP"u8))
        {
            return DocumentFileType.Webp;
        }

        if (content.StartsWith("%PDF-"u8))
            return DocumentFileType.Pdf;

        return null;
    }
}