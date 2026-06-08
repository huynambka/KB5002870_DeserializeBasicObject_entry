using System;
using System.Web;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020016D2 RID: 5842
	internal class SPAppContextTokenValue
	{
		// Token: 0x0600EDA6 RID: 60838 RVA: 0x005D1D60 File Offset: 0x005CFF60
		internal static string GetAppContextTokenValue(HttpContext context, string oAuthAppId, Uri endpointUrl)
		{
			string text = string.Empty;
			if (null != endpointUrl && !string.IsNullOrEmpty(oAuthAppId))
			{
				try
				{
					text = SPServerToAppServerAccessTokenManager.GetAccessToken(SPServiceContext.GetContext(context), oAuthAppId, endpointUrl, SPApplicationContextAccessTokenType.BrowserHostedAppToken);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1680153U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get access token: {0}", new object[] { ex.ToString() });
				}
			}
			return text;
		}
	}
}
