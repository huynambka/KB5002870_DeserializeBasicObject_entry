using System;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:CacheManifestLink runat=\"server\" />")]
public class CacheManifestLink : SPControl
{
	private bool fCacheManifestOn;

	public string src { get; set; }

	public bool MDSAware { get; set; }

	public bool ReloadOnUpdateReady { get; set; }

	public string ManifestName { get; set; }

	public string ExpFeature { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		fCacheManifestOn = false;
		if (!string.IsNullOrEmpty(ExpFeature))
		{
			fCacheManifestOn = Enum.TryParse<ExpFeatureId>(ExpFeature, out var result) && ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, result)) || (SPContext.Current == null && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(result)));
		}
		fCacheManifestOn = fCacheManifestOn && !string.IsNullOrEmpty(src) && "GET" == Page.Request.HttpMethod && (!MDSAware || !DeltaPage.IsMDSUrl(Page.Request.Url.AbsolutePath)) && string.IsNullOrEmpty(Page.ClientQueryString);
		if (!fCacheManifestOn)
		{
			return;
		}
		string text = null;
		text = ((SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAspxRedirect)) ? SPUtility.MakeLayoutsUrl(src, null, localizable: false) : SPUtility.MakeLayoutsUrlCore(SPControl.GetContextWeb(HttpContext.Current), src, null, webRelative: true, localizable: false, Thread.CurrentThread.CurrentUICulture.LCID));
		HtmlContainerControl htmlContainerControl = SPUtility.GetSPHtmlTag(Page);
		if (!string.IsNullOrEmpty(ManifestName))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ManifestName", ManifestName);
		}
		if (!string.IsNullOrEmpty(ExpFeature))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ExpFeature", ExpFeature);
		}
		if ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MDSStartAppCache)) || (SPContext.Current == null && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MDSStartAppCache)))
		{
			ScriptManager current = ScriptManager.GetCurrent(Page);
			if (current != null && current.IsDebuggingEnabled)
			{
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "_DebugJs", 1);
			}
		}
		if (htmlContainerControl == null)
		{
			htmlContainerControl = Page.FindControl("SPHtmlTag") as HtmlContainerControl;
		}
		if (htmlContainerControl != null)
		{
			htmlContainerControl.Attributes["manifest"] = text;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (fCacheManifestOn && ReloadOnUpdateReady)
		{
			if (Page.Form == null)
			{
				writer.AddAttribute("type", "text/javascript");
				writer.RenderBeginTag("script");
				writer.Write("\r\nvar g_appCache_cached=false; var g_ac=window.applicationCache;\r\nif(Boolean(g_ac)){\r\n  window.addEventListener('load',function(e){\r\n    g_ac.addEventListener('updateready',function(e){window.location.reload(true);},false);\r\n    g_ac.addEventListener('cached',function(e){g_appCache_cached=true;},false);\r\n    },false);\r\n}");
				writer.RenderEndTag();
			}
			else
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "CacheManifestLink", "\r\nvar g_appCache_cached=false; var g_ac=window.applicationCache;\r\nif(Boolean(g_ac)){\r\n  window.addEventListener('load',function(e){\r\n    g_ac.addEventListener('updateready',function(e){window.location.reload(true);},false);\r\n    g_ac.addEventListener('cached',function(e){g_appCache_cached=true;},false);\r\n    },false);\r\n}");
			}
		}
	}
}
