using System;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConnectedServices.Identity;

public class CompactTokenAuthAdapterBase : ICompactTokenAuthAdapter
{
	public BaseUser GetBaseUserFromContext(HttpContext context, out AuthResult result, string configIdentifier)
	{
		throw new NotImplementedException();
	}

	public BaseUser GetBaseUserFromContext(HttpContextBase context, out AuthResult result, string configIdentifier)
	{
		throw new NotImplementedException();
	}

	public BaseUser GetBaseUserFromToken(string configIdentifier, string userToken, out AuthResult result)
	{
		throw new NotImplementedException();
	}

	public BaseUser GetBaseUserFromToken(string userConfig, string userToken, string actorConfig, string actorToken, byte[] actorCertificate, out AuthResult result)
	{
		throw new NotImplementedException();
	}
}
