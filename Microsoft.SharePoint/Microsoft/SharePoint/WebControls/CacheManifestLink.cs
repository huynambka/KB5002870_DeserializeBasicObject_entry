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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002258 RID: 8792
	[ToolboxData("<{0}:CacheManifestLink runat=\"server\" />")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CacheManifestLink : SPControl
	{
		// Token: 0x0601585E RID: 88158 RVA: 0x00843D94 File Offset: 0x00841F94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.fCacheManifestOn = false;
			if (!string.IsNullOrEmpty(this.ExpFeature))
			{
				ExpFeatureId expFeatureId;
				this.fCacheManifestOn = Enum.TryParse<ExpFeatureId>(this.ExpFeature, out expFeatureId) && ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, expFeatureId)) || (SPContext.Current == null && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(expFeatureId)));
			}
			this.fCacheManifestOn = this.fCacheManifestOn && !string.IsNullOrEmpty(this.src) && "GET" == this.Page.Request.HttpMethod && (!this.MDSAware || !DeltaPage.IsMDSUrl(this.Page.Request.Url.AbsolutePath)) && string.IsNullOrEmpty(this.Page.ClientQueryString);
			if (this.fCacheManifestOn)
			{
				string text;
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAspxRedirect))
				{
					text = SPUtility.MakeLayoutsUrlCore(SPControl.GetContextWeb(HttpContext.Current), this.src, null, true, false, Thread.CurrentThread.CurrentUICulture.LCID, 0);
				}
				else
				{
					text = SPUtility.MakeLayoutsUrl(this.src, null, false);
				}
				HtmlContainerControl htmlContainerControl = SPUtility.GetSPHtmlTag(this.Page);
				if (!string.IsNullOrEmpty(this.ManifestName))
				{
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ManifestName", this.ManifestName);
				}
				if (!string.IsNullOrEmpty(this.ExpFeature))
				{
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "ExpFeature", this.ExpFeature);
				}
				if ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MDSStartAppCache)) || (SPContext.Current == null && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MDSStartAppCache)))
				{
					ScriptManager current = ScriptManager.GetCurrent(this.Page);
					if (current != null && current.IsDebuggingEnabled)
					{
						text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "_DebugJs", 1);
					}
				}
				if (htmlContainerControl == null)
				{
					htmlContainerControl = this.Page.FindControl("SPHtmlTag") as HtmlContainerControl;
				}
				if (htmlContainerControl != null)
				{
					htmlContainerControl.Attributes["manifest"] = text;
				}
			}
		}

		// Token: 0x0601585F RID: 88159 RVA: 0x00843F90 File Offset: 0x00842190
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.fCacheManifestOn && this.ReloadOnUpdateReady)
			{
				if (this.Page.Form == null)
				{
					writer.AddAttribute("type", "text/javascript");
					writer.RenderBeginTag("script");
					writer.Write("\r\nvar g_appCache_cached=false; var g_ac=window.applicationCache;\r\nif(Boolean(g_ac)){\r\n  window.addEventListener('load',function(e){\r\n    g_ac.addEventListener('updateready',function(e){window.location.reload(true);},false);\r\n    g_ac.addEventListener('cached',function(e){g_appCache_cached=true;},false);\r\n    },false);\r\n}");
					writer.RenderEndTag();
					return;
				}
				SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "CacheManifestLink", "\r\nvar g_appCache_cached=false; var g_ac=window.applicationCache;\r\nif(Boolean(g_ac)){\r\n  window.addEventListener('load',function(e){\r\n    g_ac.addEventListener('updateready',function(e){window.location.reload(true);},false);\r\n    g_ac.addEventListener('cached',function(e){g_appCache_cached=true;},false);\r\n    },false);\r\n}");
			}
		}

		// Token: 0x17006633 RID: 26163
		// (get) Token: 0x06015860 RID: 88160 RVA: 0x00844002 File Offset: 0x00842202
		// (set) Token: 0x06015861 RID: 88161 RVA: 0x0084400A File Offset: 0x0084220A
		public string src { get; set; }

		// Token: 0x17006634 RID: 26164
		// (get) Token: 0x06015862 RID: 88162 RVA: 0x00844013 File Offset: 0x00842213
		// (set) Token: 0x06015863 RID: 88163 RVA: 0x0084401B File Offset: 0x0084221B
		public bool MDSAware { get; set; }

		// Token: 0x17006635 RID: 26165
		// (get) Token: 0x06015864 RID: 88164 RVA: 0x00844024 File Offset: 0x00842224
		// (set) Token: 0x06015865 RID: 88165 RVA: 0x0084402C File Offset: 0x0084222C
		public bool ReloadOnUpdateReady { get; set; }

		// Token: 0x17006636 RID: 26166
		// (get) Token: 0x06015866 RID: 88166 RVA: 0x00844035 File Offset: 0x00842235
		// (set) Token: 0x06015867 RID: 88167 RVA: 0x0084403D File Offset: 0x0084223D
		public string ManifestName { get; set; }

		// Token: 0x17006637 RID: 26167
		// (get) Token: 0x06015868 RID: 88168 RVA: 0x00844046 File Offset: 0x00842246
		// (set) Token: 0x06015869 RID: 88169 RVA: 0x0084404E File Offset: 0x0084224E
		public string ExpFeature { get; set; }

		// Token: 0x0400DEA4 RID: 56996
		private bool fCacheManifestOn;
	}
}
