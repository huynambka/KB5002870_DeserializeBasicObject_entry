using System.IdentityModel.Tokens;

namespace Microsoft.Office.Server.Search.WebServices.Authentication;

public interface IEvoValidationParametersAccessor
{
	TokenValidationParameters GetValidationParameters();

	string GetValidIssuer(string realm);
}
