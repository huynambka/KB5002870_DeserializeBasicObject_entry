using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.WebPartPages;

internal class ClientSideWebPartHtmlDataProcessor
{
	private static Guid passThroughSafeHtmlKillSwitch = new Guid("{A8665D27-E53B-4ab4-ACFF-E40CD11179C0}");

	private static Guid processDataForLinkFixupKillSwitch = new Guid("{D8026D10-1D34-435b-90F9-EFDC3AA88AAD}");

	private static Guid reverseDataProcessingOrderKillSwitch = new Guid("{FED7EC6B-32A4-4A4F-B121-B6FD24CE5449}");

	internal static string ProcessData(string htmlWebPartData, List<string> links, bool processLinksForFixup, bool reInstateLinks)
	{
		string text = htmlWebPartData;
		if (!SPKillSwitch.IsActivated(reverseDataProcessingOrderKillSwitch, "10/27/2017", "Make sure SafeHTML runs after all other processing to help mitigate XSS issues."))
		{
			if (processLinksForFixup && !SPKillSwitch.IsActivated(processDataForLinkFixupKillSwitch, "01/08/2017", "Process the web part html data for LinkFixup"))
			{
				if (reInstateLinks && HttpContext.Current != null && HttpContext.Current.Items.Contains("WebPartDataOrigin") && (WebPartDataOrigin)HttpContext.Current.Items["WebPartDataOrigin"] != WebPartDataOrigin.FromDataBase)
				{
					return SPHtmlSanitizer.SanitizeHtml(text);
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					string processedHtml = null;
					LinkFixupHelper linkFixupHelper = new LinkFixupHelper();
					if (linkFixupHelper.TryProcessLinks(text, links, reInstateLinks, out processedHtml))
					{
						text = processedHtml;
					}
				}
			}
			if (!SPKillSwitch.IsActivated(passThroughSafeHtmlKillSwitch, "01/08/2017", "Pass the web part html data through SafeHtml"))
			{
				text = SPHtmlSanitizer.SanitizeHtml(text);
			}
		}
		else
		{
			if (!SPKillSwitch.IsActivated(passThroughSafeHtmlKillSwitch, "01/08/2017", "Pass the web part html data through SafeHtml"))
			{
				text = SPHtmlSanitizer.SanitizeHtml(htmlWebPartData);
			}
			if (processLinksForFixup && !SPKillSwitch.IsActivated(processDataForLinkFixupKillSwitch, "01/08/2017", "Process the web part html data for LinkFixup"))
			{
				if (reInstateLinks && HttpContext.Current != null && HttpContext.Current.Items.Contains("WebPartDataOrigin") && (WebPartDataOrigin)HttpContext.Current.Items["WebPartDataOrigin"] != WebPartDataOrigin.FromDataBase)
				{
					return text;
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					string processedHtml2 = null;
					LinkFixupHelper linkFixupHelper2 = new LinkFixupHelper();
					if (linkFixupHelper2.TryProcessLinks(text, links, reInstateLinks, out processedHtml2))
					{
						text = processedHtml2;
					}
				}
			}
		}
		return text;
	}
}
