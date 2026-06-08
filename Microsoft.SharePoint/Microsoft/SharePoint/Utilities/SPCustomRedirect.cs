using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200203D RID: 8253
	public static class SPCustomRedirect
	{
		// Token: 0x0601450A RID: 83210 RVA: 0x007DCED8 File Offset: 0x007DB0D8
		public static void RegisterRedirectHandler(string key, ISPCustomRedirectHandler handler)
		{
			Dictionary<string, ISPCustomRedirectHandler> redirectHandlerDictionary = SPCustomRedirect.GetRedirectHandlerDictionary();
			redirectHandlerDictionary.Add(key, handler);
		}

		// Token: 0x0601450B RID: 83211 RVA: 0x007DCEF4 File Offset: 0x007DB0F4
		internal static string GetRedirectUrlFromCustomRedirectHandler(HttpRequest request)
		{
			string text = null;
			string value = SPRequestParameterUtility.GetValue<string>(request, "CustomRedirect");
			if (!string.IsNullOrEmpty(value))
			{
				text = SPCustomRedirect.GetUrlFromCustomRedirect(value);
			}
			return text;
		}

		// Token: 0x0601450C RID: 83212 RVA: 0x007DCF20 File Offset: 0x007DB120
		private static Dictionary<string, ISPCustomRedirectHandler> GetRedirectHandlerDictionary()
		{
			if (!HttpContext.Current.Items.Contains("CustomRedirectHandlers"))
			{
				HttpContext.Current.Items.Add("CustomRedirectHandlers", new Dictionary<string, ISPCustomRedirectHandler>());
			}
			return (Dictionary<string, ISPCustomRedirectHandler>)HttpContext.Current.Items["CustomRedirectHandlers"];
		}

		// Token: 0x0601450D RID: 83213 RVA: 0x007DCF78 File Offset: 0x007DB178
		private static string GetUrlFromCustomRedirect(string key)
		{
			ULS.SendTraceTag(2488264U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Trying to use URL redirect handler: '{0}'", new object[] { key });
			Dictionary<string, ISPCustomRedirectHandler> redirectHandlerDictionary = SPCustomRedirect.GetRedirectHandlerDictionary();
			string text = null;
			if (redirectHandlerDictionary != null && redirectHandlerDictionary.ContainsKey(key))
			{
				ISPCustomRedirectHandler ispcustomRedirectHandler = redirectHandlerDictionary[key];
				ULS.SendTraceTag(2488265U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "GetUrlFromCustomRedirect - URL redirect handler found for key: '{0}'", new object[] { key });
				text = ispcustomRedirectHandler.GetRedirectUrl(key);
			}
			return text;
		}

		// Token: 0x0400D4D4 RID: 54484
		private const string strCustomRedirect = "CustomRedirect";

		// Token: 0x0400D4D5 RID: 54485
		private const string strCustomRedirectHandlersKey = "CustomRedirectHandlers";
	}
}
