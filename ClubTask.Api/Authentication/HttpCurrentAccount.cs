using System.Security.Claims;
using ClubTask.Application.Abstractions.Security;
using Microsoft.AspNetCore.Http;

namespace ClubTask.Api.Authentication;

public sealed class HttpCurrentAccount(IHttpContextAccessor httpContextAccessor)
    : ICurrentAccount
{
    public Guid? AccountId
    {
        get
        {
            var identity = httpContextAccessor.HttpContext?.User.Identities
                .FirstOrDefault(identity => identity.IsAuthenticated);

            if (identity is null)
                return null;

            var value = identity.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? identity.FindFirst("sub")?.Value;

            return Guid.TryParse(value, out var accountId) &&
                   accountId != Guid.Empty
                ? accountId
                : null;
        }
    }
}