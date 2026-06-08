using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConnectedServices.Identity;

public interface ICompactTokenAuthAdapter
{
	BaseUser GetBaseUserFromContext(HttpContext context, out AuthResult result, string configIdentifier);

	BaseUser GetBaseUserFromContext(HttpContextBase context, out AuthResult result, string configIdentifier);

	BaseUser GetBaseUserFromToken(string configIdentifier, string userToken, out AuthResult result);

	BaseUser GetBaseUserFromToken(string userConfig, string userToken, string actorConfig, string actorToken, byte[] actorCertificate, out AuthResult result);
}
