namespace ClubTask.Application.Abstractions.Security;

public interface ICurrentAccount
{
    Guid? AccountId { get; }
}