using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.ExchangeApi;

public interface IExchangeAuthHelper
{
	Task<string> GetServiceAssertedAppV1Token(string roles);

	Task<string> GetAppAssertedUserV1Token(string userPrincipalName, string puid, string[] scopes, string originalCallerAppId = null);
}
