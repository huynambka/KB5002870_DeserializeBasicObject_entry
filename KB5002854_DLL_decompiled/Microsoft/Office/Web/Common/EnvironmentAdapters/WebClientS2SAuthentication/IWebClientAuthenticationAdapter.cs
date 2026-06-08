using System.Net;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters.WebClientS2SAuthentication;

public interface IWebClientAuthenticationAdapter
{
	ICredentials GetWebClientCredentials(string nameId, string upn);

	ICredentials GetWebClientCredentials(string nameId, string upn, IBaseUser baseUser);
}
