using System;
using System.Web;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPAppContextTokenValue
{
	internal static string GetAppContextTokenValue(HttpContext context, string oAuthAppId, Uri endpointUrl)
	{
		string result = string.Empty;
		if (null != endpointUrl && !string.IsNullOrEmpty(oAuthAppId))
		{
			try
			{
				result = SPServerToAppServerAccessTokenManager.GetAccessToken(SPServiceContext.GetContext(context), oAuthAppId, endpointUrl, SPApplicationContextAccessTokenType.BrowserHostedAppToken);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680153u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get access token: {0}", ex.ToString());
			}
		}
		return result;
	}
}
