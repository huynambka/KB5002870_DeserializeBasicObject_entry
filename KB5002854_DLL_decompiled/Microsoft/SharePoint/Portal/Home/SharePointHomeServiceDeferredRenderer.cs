using System;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Home;

internal class SharePointHomeServiceDeferredRenderer : ISharePointHomeDeferredRenderer, IDeferredRender
{
	private SharePointHomePageRequestProcessor pageRequestProcessor;

	public Page Page => pageRequestProcessor.Page;

	public DeferredRenderPriority Priority => (DeferredRenderPriority)5000;

	public SharePointHomeServiceDeferredRenderer(SharePointHomePageRequestProcessor pageRequestProcessor)
	{
		if (pageRequestProcessor == null)
		{
			throw new ArgumentNullException("pageRequestProcessor");
		}
		this.pageRequestProcessor = pageRequestProcessor;
	}

	public void PostRender(HtmlTextWriter writer)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomeServiceDeferredRenderer-PostRender", TaggingUtilities.ReserveTag(34091591u), TaggingUtilities.ReserveTag(34091592u), TaggingUtilities.ReserveTag(34091593u), (SPLogType)0);
		try
		{
			pageRequestProcessor.ProcessServiceRequest(writer);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34091594u), ex);
			ULS.SendTraceTag(34091595u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "An exception occured while deferred rendering Service Context: {0}", ex.Message);
		}
	}
}
