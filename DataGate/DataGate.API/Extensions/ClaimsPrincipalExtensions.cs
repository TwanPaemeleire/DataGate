using System.Security.Claims;

namespace DataGate.API.Extensions;
public static class ClaimsPrincipalExtensions
{
    public static Guid GetOrganisationId(this ClaimsPrincipal user)
    {
        var organisationId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if(organisationId == null)
        {
            throw new InvalidOperationException("Organisation ID claim is missing.");
        }
        if(!Guid.TryParse(organisationId, out var organisationGuid))
        {
            throw new InvalidOperationException("Invalid organisation ID format.");
        }
        return organisationGuid;
    }
}