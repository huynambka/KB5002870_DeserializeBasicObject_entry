using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal sealed class ActivityMonitorRender : IDeferredRenderWithControlledFlush, IDeferredRender
{
	private const string scriptName = "activitymonitor.min.js";

	public DeferredRenderPriority Priority => DeferredRenderPriority.Low;

	public bool SkipFlush()
	{
		return true;
	}

	public void PostRender(HtmlTextWriter writer)
	{
		string urlForRequest = GetUrlForRequest();
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/javascript");
		writer.AddAttribute(HtmlTextWriterAttribute.Src, urlForRequest);
		writer.RenderBeginTag("script");
		writer.RenderEndTag();
	}

	private string GetUrlForRequest()
	{
		string text = SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl("activitymonitor.min.js", null, localizable: false), allowHashParameter: true);
		ULS.SendTraceTag(36714017u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Cache safe URL: '{0}'.", text);
		text = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(text);
		ULS.SendTraceTag(36714018u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Cache safe CDN URL: '{0}'.", text);
		return text;
	}
}
