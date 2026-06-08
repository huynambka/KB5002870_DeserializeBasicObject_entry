using System;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002204 RID: 8708
	internal sealed class ActivityMonitorRender : IDeferredRenderWithControlledFlush, IDeferredRender
	{
		// Token: 0x170065B4 RID: 26036
		// (get) Token: 0x06015638 RID: 87608 RVA: 0x0083AA43 File Offset: 0x00838C43
		public DeferredRenderPriority Priority
		{
			get
			{
				return DeferredRenderPriority.Low;
			}
		}

		// Token: 0x06015639 RID: 87609 RVA: 0x0083AA4A File Offset: 0x00838C4A
		public bool SkipFlush()
		{
			return true;
		}

		// Token: 0x0601563A RID: 87610 RVA: 0x0083AA50 File Offset: 0x00838C50
		public void PostRender(HtmlTextWriter writer)
		{
			string urlForRequest = this.GetUrlForRequest();
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/javascript");
			writer.AddAttribute(HtmlTextWriterAttribute.Src, urlForRequest);
			writer.RenderBeginTag("script");
			writer.RenderEndTag();
		}

		// Token: 0x0601563B RID: 87611 RVA: 0x0083AA8C File Offset: 0x00838C8C
		private string GetUrlForRequest()
		{
			string text = SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl("activitymonitor.min.js", null, false), true);
			ULS.SendTraceTag(36714017U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Cache safe URL: '{0}'.", new object[] { text });
			text = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(text);
			ULS.SendTraceTag(36714018U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Cache safe CDN URL: '{0}'.", new object[] { text });
			return text;
		}

		// Token: 0x0400DDF2 RID: 56818
		private const string scriptName = "activitymonitor.min.js";
	}
}
