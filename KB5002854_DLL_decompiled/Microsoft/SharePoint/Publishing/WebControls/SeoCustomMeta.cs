using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[MdsCompliant(IsCompliant = true)]
internal sealed class SeoCustomMeta : WebControl
{
	private string customMeta;

	protected override void OnPreRender(EventArgs args)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SeoCustomMeta.OnPreRender", 5u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(0) });
		try
		{
			using SeoSettings seoSettings = SeoSettingsFactory.CreateSeoSettings(SPContext.Current.Site, SPContext.Current);
			if (seoSettings.IncludeCustomMetaTag)
			{
				customMeta = seoSettings.CustomMetaTag;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void Render(HtmlTextWriter writer)
	{
		if (customMeta != null)
		{
			writer.Write(customMeta);
		}
	}
}
