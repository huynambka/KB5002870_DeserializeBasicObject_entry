using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200220E RID: 8718
	public abstract class BaseModuleLink : SPControl, IModuleLinkForCSP
	{
		// Token: 0x170065C6 RID: 26054
		// (get) Token: 0x06015676 RID: 87670 RVA: 0x0083B307 File Offset: 0x00839507
		// (set) Token: 0x06015677 RID: 87671 RVA: 0x0083B30F File Offset: 0x0083950F
		public string ManifestName { get; set; }

		// Token: 0x170065C7 RID: 26055
		// (get) Token: 0x06015678 RID: 87672 RVA: 0x0083B318 File Offset: 0x00839518
		// (set) Token: 0x06015679 RID: 87673 RVA: 0x0083B320 File Offset: 0x00839520
		public string ScenarioName { get; set; }

		// Token: 0x170065C8 RID: 26056
		// (get) Token: 0x0601567A RID: 87674 RVA: 0x0083B32C File Offset: 0x0083952C
		public bool BypassManifestCache
		{
			get
			{
				bool flag = false;
				if (!flag)
				{
					flag = SPBaseManifest.UsingRedirectCookie;
				}
				return flag;
			}
		}

		// Token: 0x170065C9 RID: 26057
		// (get) Token: 0x0601567B RID: 87675 RVA: 0x0083B345 File Offset: 0x00839545
		// (set) Token: 0x0601567C RID: 87676 RVA: 0x0083B34D File Offset: 0x0083954D
		public string CSPNonce { get; set; }

		// Token: 0x0601567D RID: 87677 RVA: 0x0083B356 File Offset: 0x00839556
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
		}

		// Token: 0x0601567E RID: 87678 RVA: 0x0083B358 File Offset: 0x00839558
		protected virtual void LoadManifest()
		{
		}

		// Token: 0x0601567F RID: 87679 RVA: 0x0083B35A File Offset: 0x0083955A
		protected string GetRequireJSPath()
		{
			if (!string.IsNullOrEmpty(this.requirePath))
			{
				return SPUrlUtility.CombineUrl(this.baseUrl, this.requirePath);
			}
			return ScriptLink.GetScriptUrl(this.Page, "require.js", false);
		}

		// Token: 0x06015680 RID: 87680 RVA: 0x0083B38C File Offset: 0x0083958C
		protected override void Render(HtmlTextWriter writer)
		{
		}

		// Token: 0x06015681 RID: 87681 RVA: 0x0083B564 File Offset: 0x00839764
		internal static string GetLoaderContextScriptBlock(SPResourceManifest manifest, string manifestName, string scenarioName, bool usingRedirectCookie)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			var anon = new
			{
				buildNumber = ((manifest != null) ? manifest.BuildNumber : string.Empty),
				manifestName = manifestName,
				scenarioName = scenarioName,
				usingRedirectCookie = usingRedirectCookie
			};
			return string.Format(CultureInfo.InvariantCulture, "window[\"_spModuleLink\"]={0};", new object[] { javaScriptSerializer.Serialize(anon) });
		}

		// Token: 0x06015682 RID: 87682 RVA: 0x0083B5B4 File Offset: 0x008397B4
		internal static string GetScriptUrl(SPResourceManifest manifest, string scriptPath)
		{
			if (manifest.Cdns != null || SPBaseManifest.UsingRedirectCookie)
			{
				return scriptPath;
			}
			string text = scriptPath;
			if (!string.IsNullOrEmpty(manifest.ScriptPath))
			{
				scriptPath = SPUrlUtility.CombineUrl(manifest.ScriptPath, scriptPath);
			}
			scriptPath = ScriptLink.GetScriptUrl(scriptPath, false);
			string text2 = manifest.DefaultBaseUri.ToString();
			if (SPKillSwitch.IsActivated(BaseModuleLink.FixOnPremSideBySide, "12/05/2017", "FixOnPremSideBySide"))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					scriptPath = scriptPath.Substring(text2.Length);
				}
			}
			else
			{
				int num = scriptPath.IndexOf(text, StringComparison.OrdinalIgnoreCase);
				if (string.IsNullOrEmpty(text2))
				{
					manifest.DefaultBaseUri = new Uri(scriptPath.Substring(0, num), UriKind.Relative);
				}
				scriptPath = scriptPath.Substring(num);
			}
			return scriptPath;
		}

		// Token: 0x06015683 RID: 87683 RVA: 0x0083B664 File Offset: 0x00839864
		protected virtual void RenderPreconnectLink(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.baseUrl) && writer != null)
			{
				Uri uri;
				if (Uri.TryCreate(this.baseUrl, UriKind.RelativeOrAbsolute, out uri) && uri.IsAbsoluteUri)
				{
					writer.AddAttribute("rel", "preconnect");
					writer.AddAttribute("href", uri.Scheme + "://" + uri.Host);
					writer.AddAttribute("crossorigin", null);
					writer.RenderBeginTag(HtmlTextWriterTag.Link);
					writer.RenderEndTag();
					return;
				}
				ULS.SendTraceTag(34928098U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Error encountered when creating uri from baseUrl {0}.", new object[] { this.baseUrl });
			}
		}

		// Token: 0x0400DE00 RID: 56832
		private const string LoaderContextScriptBlockFormat = "window[\"_spModuleLink\"]={0};";

		// Token: 0x0400DE01 RID: 56833
		protected string baseUrl;

		// Token: 0x0400DE02 RID: 56834
		protected string loaderContextScriptBlock = string.Empty;

		// Token: 0x0400DE03 RID: 56835
		protected string requirePath;

		// Token: 0x0400DE04 RID: 56836
		private static readonly Guid FixOnPremSideBySide = new Guid("71355ABE-F476-4949-9B82-EFED50E6F062");
	}
}
