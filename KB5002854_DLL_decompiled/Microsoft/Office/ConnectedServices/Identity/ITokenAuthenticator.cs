using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConnectedServices.Identity;

public interface ITokenAuthenticator
{
	BaseUser GetBaseUserFromToken(string userToken);

	BaseUser GetBaseUserFromToken(string userToken, string actorToken, byte[] actorCertificate);
}
