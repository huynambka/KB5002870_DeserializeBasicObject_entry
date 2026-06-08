using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.Util;

public static class AuthenticationChecker
{
	private static readonly AuthenticatorInfo[] Authenticators = new AuthenticatorInfo[1] { AuthenticatorInfo.Msa };

	public static bool IsUserAuthenticated(HttpContextBase context)
	{
		bool result = false;
		MsoSpHttpUtility.ExecuteWithSoftAuthDisabled(context, delegate
		{
			AuthenticatorInfo[] authenticators = Authenticators;
			for (int i = 0; i < authenticators.Length; i++)
			{
				BaseUser baseUserFromContext = authenticators[i].Authenticator.GetBaseUserFromContext(context.ApplicationInstance.Context);
				if (baseUserFromContext != null && baseUserFromContext.IsAuthenticated)
				{
					result = true;
					break;
				}
			}
			return result;
		});
		return result;
	}
}
