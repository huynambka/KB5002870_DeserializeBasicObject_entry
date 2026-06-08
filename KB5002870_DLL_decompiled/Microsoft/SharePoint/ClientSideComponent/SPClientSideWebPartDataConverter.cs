using System;
using System.IO;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

internal static class SPClientSideWebPartDataConverter
{
	internal const string WebPartAttributeName = "data-sp-webpart";

	internal const string WebPartDataAttributeName = "data-sp-webpartdata";

	internal const string WebPartHtmlPropertiesAttributeName = "data-sp-htmlproperties";

	internal const string WebPartComponentIdAttributeName = "data-sp-componentid";

	internal const string WebPartDataVersionAttributeName = "data-sp-webpartdataversion";

	internal static string ToHtml(SPWebPartData webPartData)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPClientSideWebPartDataConverter.ToHtml", TaggingUtilities.ReserveTag(21291791u), TaggingUtilities.ReserveTag(21291792u), TaggingUtilities.ReserveTag(21291793u));
		using (new SPMonitoredScope("SPClientSideWebPartDataConverter.ToHtml", TraceSeverity.Medium, new SPExecutionTimeCounter()))
		{
			if (webPartData == null)
			{
				throw new ArgumentNullException("webPartData");
			}
			string text = null;
			try
			{
				text = JsonConvert.SerializeObject((object)webPartData);
				StringBuilder stringBuilder = new StringBuilder((int)Math.Ceiling(1.5 * (double)text.Length));
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder), null);
				htmlTextWriter.NewLine = string.Empty;
				using (HtmlTextWriter htmlWriter = htmlTextWriter)
				{
					RenderHtml(webPartData, text, htmlWriter);
				}
				sPReliabilityMonitor.Success();
				return stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21291794u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[SPClientSideWebPartDataConverter::ToHtml] Failed to convert web part data to html. Error = {0}, Web part data = {1}.", ex.ToString(), (!string.IsNullOrWhiteSpace(text)) ? text : "NULL");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21291795u), ex);
				return null;
			}
		}
	}

	private static void RenderHtml(SPWebPartData webPartData, string webPartDataJson, HtmlTextWriter htmlWriter)
	{
		htmlWriter.AddAttribute("data-sp-webpart", null);
		htmlWriter.AddAttribute("data-sp-webpartdataversion", "1.0");
		htmlWriter.AddAttribute("data-sp-webpartdata", webPartDataJson, fEndode: true);
		htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
		htmlWriter.AddAttribute("data-sp-componentid", null);
		htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
		htmlWriter.Write(webPartData.Id);
		htmlWriter.RenderEndTag();
		htmlWriter.AddAttribute("data-sp-htmlproperties", null);
		htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
		htmlWriter.RenderEndTag();
		htmlWriter.RenderEndTag();
	}
}
