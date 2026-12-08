namespace ClubTask.Application.Features.Documents.Commands.DeleteDocumentImage;

public enum DeleteDocumentImageStatus
{
    Deleted,
    InvalidId,
    NotFound,
    NotAnImage,
    LinkedToClub
}