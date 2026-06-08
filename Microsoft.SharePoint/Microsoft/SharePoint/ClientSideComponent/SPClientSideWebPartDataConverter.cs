using System;
using System.IO;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010BB RID: 4283
	internal static class SPClientSideWebPartDataConverter
	{
		// Token: 0x0600AC7D RID: 44157 RVA: 0x00456B14 File Offset: 0x00454D14
		internal static string ToHtml(SPWebPartData webPartData)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPClientSideWebPartDataConverter.ToHtml", TaggingUtilities.ReserveTag(21291791U), TaggingUtilities.ReserveTag(21291792U), TaggingUtilities.ReserveTag(21291793U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("SPClientSideWebPartDataConverter.ToHtml", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter()
				}))
				{
					if (webPartData == null)
					{
						throw new ArgumentNullException("webPartData");
					}
					string text = null;
					try
					{
						text = JsonConvert.SerializeObject(webPartData);
						StringBuilder stringBuilder = new StringBuilder((int)Math.Ceiling(1.5 * (double)text.Length));
						using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder), null)
						{
							NewLine = string.Empty
						})
						{
							SPClientSideWebPartDataConverter.RenderHtml(webPartData, text, htmlTextWriter);
						}
						spreliabilityMonitor.Success(null);
						text2 = stringBuilder.ToString();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(21291794U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[SPClientSideWebPartDataConverter::ToHtml] Failed to convert web part data to html. Error = {0}, Web part data = {1}.", new object[]
						{
							ex.ToString(),
							(!string.IsNullOrWhiteSpace(text)) ? text : "NULL"
						});
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21291795U), ex, null);
						text2 = null;
					}
				}
			}
			return text2;
		}

		// Token: 0x0600AC7E RID: 44158 RVA: 0x00456C88 File Offset: 0x00454E88
		private static void RenderHtml(SPWebPartData webPartData, string webPartDataJson, HtmlTextWriter htmlWriter)
		{
			htmlWriter.AddAttribute("data-sp-webpart", null);
			htmlWriter.AddAttribute("data-sp-webpartdataversion", "1.0");
			htmlWriter.AddAttribute("data-sp-webpartdata", webPartDataJson, true);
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

		// Token: 0x04006310 RID: 25360
		internal const string WebPartAttributeName = "data-sp-webpart";

		// Token: 0x04006311 RID: 25361
		internal const string WebPartDataAttributeName = "data-sp-webpartdata";

		// Token: 0x04006312 RID: 25362
		internal const string WebPartHtmlPropertiesAttributeName = "data-sp-htmlproperties";

		// Token: 0x04006313 RID: 25363
		internal const string WebPartComponentIdAttributeName = "data-sp-componentid";

		// Token: 0x04006314 RID: 25364
		internal const string WebPartDataVersionAttributeName = "data-sp-webpartdataversion";
	}
}
