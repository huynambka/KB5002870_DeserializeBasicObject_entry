using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x020010BA RID: 4282
	internal class ClientSideWebPartHtmlDataProcessor
	{
		// Token: 0x0600AC7A RID: 44154 RVA: 0x00456978 File Offset: 0x00454B78
		internal static string ProcessData(string htmlWebPartData, List<string> links, bool processLinksForFixup, bool reInstateLinks)
		{
			string text = htmlWebPartData;
			if (!SPKillSwitch.IsActivated(ClientSideWebPartHtmlDataProcessor.reverseDataProcessingOrderKillSwitch, "10/27/2017", "Make sure SafeHTML runs after all other processing to help mitigate XSS issues."))
			{
				if (processLinksForFixup && !SPKillSwitch.IsActivated(ClientSideWebPartHtmlDataProcessor.processDataForLinkFixupKillSwitch, "01/08/2017", "Process the web part html data for LinkFixup"))
				{
					if (reInstateLinks && HttpContext.Current != null && HttpContext.Current.Items.Contains("WebPartDataOrigin"))
					{
						WebPartDataOrigin webPartDataOrigin = (WebPartDataOrigin)HttpContext.Current.Items["WebPartDataOrigin"];
						if (webPartDataOrigin != WebPartDataOrigin.FromDataBase)
						{
							return SPHtmlSanitizer.SanitizeHtml(text);
						}
					}
					if (!string.IsNullOrWhiteSpace(text))
					{
						string text2 = null;
						LinkFixupHelper linkFixupHelper = new LinkFixupHelper();
						if (linkFixupHelper.TryProcessLinks(text, links, reInstateLinks, out text2))
						{
							text = text2;
						}
					}
				}
				if (!SPKillSwitch.IsActivated(ClientSideWebPartHtmlDataProcessor.passThroughSafeHtmlKillSwitch, "01/08/2017", "Pass the web part html data through SafeHtml"))
				{
					text = SPHtmlSanitizer.SanitizeHtml(text);
				}
			}
			else
			{
				if (!SPKillSwitch.IsActivated(ClientSideWebPartHtmlDataProcessor.passThroughSafeHtmlKillSwitch, "01/08/2017", "Pass the web part html data through SafeHtml"))
				{
					text = SPHtmlSanitizer.SanitizeHtml(htmlWebPartData);
				}
				if (processLinksForFixup && !SPKillSwitch.IsActivated(ClientSideWebPartHtmlDataProcessor.processDataForLinkFixupKillSwitch, "01/08/2017", "Process the web part html data for LinkFixup"))
				{
					if (reInstateLinks && HttpContext.Current != null && HttpContext.Current.Items.Contains("WebPartDataOrigin"))
					{
						WebPartDataOrigin webPartDataOrigin2 = (WebPartDataOrigin)HttpContext.Current.Items["WebPartDataOrigin"];
						if (webPartDataOrigin2 != WebPartDataOrigin.FromDataBase)
						{
							return text;
						}
					}
					if (!string.IsNullOrWhiteSpace(text))
					{
						string text3 = null;
						LinkFixupHelper linkFixupHelper2 = new LinkFixupHelper();
						if (linkFixupHelper2.TryProcessLinks(text, links, reInstateLinks, out text3))
						{
							text = text3;
						}
					}
				}
			}
			return text;
		}

		// Token: 0x0400630D RID: 25357
		private static Guid passThroughSafeHtmlKillSwitch = new Guid("{A8665D27-E53B-4ab4-ACFF-E40CD11179C0}");

		// Token: 0x0400630E RID: 25358
		private static Guid processDataForLinkFixupKillSwitch = new Guid("{D8026D10-1D34-435b-90F9-EFDC3AA88AAD}");

		// Token: 0x0400630F RID: 25359
		private static Guid reverseDataProcessingOrderKillSwitch = new Guid("{FED7EC6B-32A4-4A4F-B121-B6FD24CE5449}");
	}
}
