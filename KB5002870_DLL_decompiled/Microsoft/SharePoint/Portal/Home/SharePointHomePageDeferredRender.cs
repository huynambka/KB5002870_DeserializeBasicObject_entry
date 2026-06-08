using System;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Home;

internal class SharePointHomePageDeferredRender : ISharePointHomeDeferredRenderer, IDeferredRender
{
	private SharePointHomePageRequestProcessor pageRequestProcessor;

	public Page Page => pageRequestProcessor.Page;

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	public SharePointHomePageDeferredRender(SharePointHomePageRequestProcessor pageRequestProcessor)
	{
		if (pageRequestProcessor == null)
		{
			throw new ArgumentNullException("pageRequestProcessor");
		}
		this.pageRequestProcessor = pageRequestProcessor;
	}

	public void PostRender(HtmlTextWriter writer)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageDeferredRender-PostRender", TaggingUtilities.ReserveTag(19739413u), TaggingUtilities.ReserveTag(19739414u), TaggingUtilities.ReserveTag(19739415u), (SPLogType)0);
		try
		{
			pageRequestProcessor.ProcessPageRequest(writer);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739416u), ex);
			ULS.SendTraceTag(19739417u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "An exception occured while deferred rendering SharePointHomePage: {0}", ex.Message);
		}
	}
}
