using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.MossHost.UI;

public sealed class MossChromeControl : HtmlControl
{
	private ChromeRendererBase m_renderer;

	internal ChromeRendererBase Renderer => m_renderer;

	public MossChromeControl()
		: base("div")
	{
	}

	internal void PerfomOnLoad()
	{
		OnLoad(new EventArgs());
	}

	protected override void OnLoad(EventArgs e)
	{
		if (SharePointHelperMethods.IsSearchCrawlerRequest())
		{
			ULS.SendTraceTag(4331614u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "MossChromeControl.OnLoad: Search Crawler request detected. Aborting operation");
			return;
		}
		base.OnLoad(e);
		IHostPropertiesProvider hostProperties = new HostPropertiesProvider();
		ChromeRenderOptions renderOptions = GetRenderOptions(hostProperties);
		m_renderer = new MossChromeRenderer(renderOptions);
	}

	internal static ChromeRenderOptions GetRenderOptions(IHostPropertiesProvider hostProperties)
	{
		ChromeRenderOptions chromeRenderOptions = new ChromeRenderOptions();
		if (hostProperties.UserHasPrivileges(UserPrivileges.Author))
		{
			chromeRenderOptions.ExportToSharePointAllowed = true;
			if (!hostProperties.IsAppLocked())
			{
				chromeRenderOptions.CanOpenInAccess = true;
				if (hostProperties.UserIsAuthenticated())
				{
					chromeRenderOptions.AppsForOfficeAllowed = true;
				}
			}
		}
		return chromeRenderOptions;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFE, "MossChromeControl:Render");
		try
		{
			if (SharePointHelperMethods.IsSearchCrawlerRequest())
			{
				ULS.SendTraceTag(4478731u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "MossChromeControl.Render: Search Crawler request detected. Aborting operation");
			}
			else
			{
				m_renderer.Render(writer);
			}
		}
		catch (Exception errorDetails)
		{
			monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
			throw;
		}
	}
}
