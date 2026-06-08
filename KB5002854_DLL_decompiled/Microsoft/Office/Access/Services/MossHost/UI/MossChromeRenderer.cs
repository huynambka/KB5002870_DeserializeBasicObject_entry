using System.Collections.Generic;
using System.Web.UI;
using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.MossHost.UI;

internal class MossChromeRenderer : ChromeRendererBase
{
	public MossChromeRenderer(ChromeRenderOptions renderOptions)
		: base(renderOptions)
	{
	}

	public override void Render(HtmlTextWriter writer)
	{
		writer.WriteBeginTag("div");
		writer.WriteAttribute("id", "inplacechromecontrol");
		writer.WriteAttribute("data-ms-control", "SP.UI.Controls.Navigation");
		SafeSPWeb web = Microsoft.Office.Access.Services.Host.MossHost.GetContextSite().Web;
		NavigationOptions navigationOptions = ChromeRendererBase.CreateNavigationOptions(web);
		navigationOptions.SettingsLinks = GetSettingsLinks();
		writer.WriteAttribute("data-ms-options", navigationOptions.ToJSON(), fEncode: true);
		writer.Write('>');
		writer.WriteEndTag("div");
	}

	private SettingsLink[] GetSettingsLinks()
	{
		List<SettingsLink> list = new List<SettingsLink>();
		if (base.RenderOptions.CanOpenInAccess)
		{
			list.Add(new SettingsLink
			{
				DisplayName = StringManager.GetString(StringManager.StringId.SiteMenu_OpenInAccess),
				OnClick = ChromeRendererBase.GetOpenInAccessLink()
			});
		}
		if (base.RenderOptions.ExportToSharePointAllowed)
		{
			list.Add(new SettingsLink
			{
				DisplayName = StringManager.GetString(StringManager.StringId.SiteMenu_ExportToSharePointList),
				OnClick = "Access.AccessApplication.showExportToSharePointListDialog(); return false;"
			});
		}
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessAppForOffice);
		if (accessFeature.IsFeatureFlighted() && base.RenderOptions.AppsForOfficeAllowed)
		{
			list.Add(new SettingsLink
			{
				DisplayName = StringManager.GetString(StringManager.StringId.SiteMenu_AppsForOffice),
				OnClick = "Access.AccessApplication.showAppForOfficeDialog(); return false;"
			});
		}
		return list.ToArray();
	}
}
