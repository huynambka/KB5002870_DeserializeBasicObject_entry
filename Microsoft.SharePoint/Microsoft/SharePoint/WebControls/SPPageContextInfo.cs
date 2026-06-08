using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200230B RID: 8971
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPPageContextInfo : SPControl
	{
		// Token: 0x06016050 RID: 90192 RVA: 0x0086BBA8 File Offset: 0x00869DA8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null && !DeltaPage.IsStartPage)
			{
				this.Page.Items[typeof(SPPageContextInfo)] = this;
			}
		}

		// Token: 0x06016051 RID: 90193 RVA: 0x0086BBDB File Offset: 0x00869DDB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SPPageContextInfo GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SPPageContextInfo)] as SPPageContextInfo;
		}

		// Token: 0x06016052 RID: 90194 RVA: 0x0086BBFC File Offset: 0x00869DFC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && this.Page.Form != null && (SPKillSwitch.IsActivated(SPPageContextInfo.FixDuplicatedPageContextInfoKillSwitch, "07/22/2017", "fix double page context info") || (!this.SPListNextFeatureEnabled && !this.SiteHubNextFeatureEnabled)))
			{
				ScriptManager.RegisterStartupScript(this, base.GetType(), base.GetType().Name, SPPageContextInfo.GetPageContextInfoJs(this.IncludeOneDriveForBusinessSettings, this.EmitNavigationInfo, this.RecycleBinItemCount), true);
			}
		}

		// Token: 0x06016053 RID: 90195 RVA: 0x0086BC7C File Offset: 0x00869E7C
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			if (this.Page.Form == null || this.SPListNextFeatureEnabled || this.SiteHubNextFeatureEnabled)
			{
				writer.AddAttribute("type", "text/javascript");
				if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
				{
					CSPHelpers.AddCSPNonceAttribute(writer);
				}
				else
				{
					string text = SPThreadContext.Items[DeltaPage.s_CSPKey] as string;
					if (!string.IsNullOrEmpty(text))
					{
						writer.AddAttribute("nonce", text);
					}
				}
				writer.RenderBeginTag("script");
				writer.Write(SPPageContextInfo.GetPageContextInfoJs(this.IncludeOneDriveForBusinessSettings, this.EmitNavigationInfo, this.RecycleBinItemCount));
				writer.RenderEndTag();
			}
		}

		// Token: 0x1700690F RID: 26895
		// (get) Token: 0x06016054 RID: 90196 RVA: 0x0086BD38 File Offset: 0x00869F38
		public static string Script
		{
			get
			{
				SPWeb spweb = (SPContext.IsCurrentContextInitialized ? SPContext.Current.Web : null);
				bool flag;
				if (!SPKillSwitch.IsActivated(SPPageContextInfo.CheckUserPermissionWhenEmitNavigationInfo, "07/03/2017", "maker sure user has open web permission when emitting navigationInfo"))
				{
					flag = !SPKillSwitch.IsActivated(SPPageContextInfo.EmitNavigationInfoToClassicKillSwitch, "05/25/2017", "EmitNavigationInfoToClassicKillSwitch") && spweb != null && spweb.CurrentUser != null && spweb.DoesUserHavePermissions(SPBasePermissions.Open) && SPThreadContext.Items["WOPINoEmitNavInfo"] == null;
				}
				else
				{
					flag = !SPKillSwitch.IsActivated(SPPageContextInfo.EmitNavigationInfoToClassicKillSwitch, "05/25/2017", "EmitNavigationInfoToClassicKillSwitch") && spweb != null && spweb.CurrentUser != null;
				}
				bool flag2 = false;
				if (!SPKillSwitch.IsActivated(SPPageContextInfo.IncludeODBSettingsForMySiteWebTemplate, "07/13/2017", "Include ODB settings if the current web is a MySite"))
				{
					flag2 = spweb != null && spweb.DoesUserHavePermissions(SPBasePermissions.Open) && spweb.WebTemplateId == 21;
				}
				return SPPageContextInfo.GetPageContextInfoJs(flag2, flag, -1);
			}
		}

		// Token: 0x17006910 RID: 26896
		// (get) Token: 0x06016055 RID: 90197 RVA: 0x0086BE21 File Offset: 0x0086A021
		// (set) Token: 0x06016056 RID: 90198 RVA: 0x0086BE29 File Offset: 0x0086A029
		internal bool EmitNavigationInfo { get; set; }

		// Token: 0x17006911 RID: 26897
		// (get) Token: 0x06016057 RID: 90199 RVA: 0x0086BE32 File Offset: 0x0086A032
		// (set) Token: 0x06016058 RID: 90200 RVA: 0x0086BE3A File Offset: 0x0086A03A
		internal int RecycleBinItemCount { get; set; }

		// Token: 0x06016059 RID: 90201 RVA: 0x0086BE44 File Offset: 0x0086A044
		internal static string GetPageContextInfoJs(bool includeODBSettings, bool emitNavigationInfo, int recycleBinItemCount = -1)
		{
			if (SPContext.Current != null)
			{
				StringBuilder stringBuilder = new StringBuilder("var _spPageContextInfo=", 2048);
				bool pageContextInfoJson = SPPageContextInfo.GetPageContextInfoJson(stringBuilder, includeODBSettings, emitNavigationInfo, recycleBinItemCount);
				if (SPKillSwitch.IsActivated(ScriptLink.UseSPPageContextInfoKillSwitch, "01/25/2017", "UseSPPageContextInfoKillSwitch") || pageContextInfoJson)
				{
					stringBuilder.Append(";_spPageContextInfo.updateFormDigestPageLoaded=new Date();_spPageContextInfo.clientServerTimeDelta=new Date(_spPageContextInfo.serverTime)-new Date();if(typeof(define)=='function'){define('SPPageContextInfo',[],function(){return _spPageContextInfo;});}");
					return stringBuilder.ToString();
				}
			}
			return string.Empty;
		}

		// Token: 0x0601605A RID: 90202 RVA: 0x0086BEA4 File Offset: 0x0086A0A4
		internal static bool GetPageContextInfoJson(StringBuilder sb, bool includeODBSettings, bool emitNavigationInfo, int recycleBinCount)
		{
			bool flag = false;
			if (SPContext.Current != null)
			{
				ULS.SendTraceTag(19261215U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPPageContextInfo: Serializing Context Info");
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				SPPageContextInfo.IContextInfo contextInfo = CompMgrRoot.CreateInstance("Microsoft.SharePoint.Context.ContextInfo") as SPPageContextInfo.IContextInfo;
				if (contextInfo == null)
				{
					sb.Append("\"\"");
					ULS.SendTraceTag(19261217U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "SPPageContextInfo:    Component Manager returned null");
				}
				else
				{
					contextInfo.InitFarmProperties(SPContext.Current.Web, includeODBSettings, emitNavigationInfo, recycleBinCount);
					javaScriptSerializer.Serialize(contextInfo, sb);
					flag = true;
				}
			}
			else
			{
				sb.Append("\"\"");
				ULS.SendTraceTag(20255764U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "SPPageContextInfo: SPContext is null");
			}
			return flag;
		}

		// Token: 0x17006912 RID: 26898
		// (get) Token: 0x0601605B RID: 90203 RVA: 0x0086BF4F File Offset: 0x0086A14F
		// (set) Token: 0x0601605C RID: 90204 RVA: 0x0086BF57 File Offset: 0x0086A157
		public bool IncludeOneDriveForBusinessSettings { get; set; }

		// Token: 0x0400E1E0 RID: 57824
		private bool SPListNextFeatureEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext);

		// Token: 0x0400E1E1 RID: 57825
		private bool SiteHubNextFeatureEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SiteHubNext);

		// Token: 0x0400E1E2 RID: 57826
		private static readonly Guid FixDuplicatedPageContextInfoKillSwitch = new Guid("EF1DBE7E-1B16-45A1-8B37-DB2BA0C5FE9F");

		// Token: 0x0400E1E3 RID: 57827
		private static readonly Guid IncludeODBSettingsForMySiteWebTemplate = new Guid("DA632048-9573-4A67-A074-FE0C6D2E817E");

		// Token: 0x0400E1E4 RID: 57828
		private static readonly Guid EmitNavigationInfoToClassicKillSwitch = new Guid("8495A9EF-0CCC-44BE-A104-993BE853978F");

		// Token: 0x0400E1E5 RID: 57829
		private static readonly Guid CheckUserPermissionWhenEmitNavigationInfo = new Guid("E216840B-8AE5-4821-B2FD-F6CDA3032F35");

		// Token: 0x0200230C RID: 8972
		public interface IContextInfo
		{
			// Token: 0x0601605F RID: 90207
			void InitFarmProperties(SPWeb web, bool includeODBSettings, bool emitNavigationInfo, int recycleBinCount);
		}
	}
}
