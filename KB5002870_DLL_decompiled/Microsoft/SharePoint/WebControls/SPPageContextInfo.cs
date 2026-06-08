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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPPageContextInfo : SPControl
{
	public interface IContextInfo
	{
		void InitFarmProperties(SPWeb web, bool includeODBSettings, bool emitNavigationInfo, int recycleBinCount);
	}

	private bool SPListNextFeatureEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext);

	private bool SiteHubNextFeatureEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SiteHubNext);

	private static readonly Guid FixDuplicatedPageContextInfoKillSwitch = new Guid("EF1DBE7E-1B16-45A1-8B37-DB2BA0C5FE9F");

	private static readonly Guid IncludeODBSettingsForMySiteWebTemplate = new Guid("DA632048-9573-4A67-A074-FE0C6D2E817E");

	private static readonly Guid EmitNavigationInfoToClassicKillSwitch = new Guid("8495A9EF-0CCC-44BE-A104-993BE853978F");

	private static readonly Guid CheckUserPermissionWhenEmitNavigationInfo = new Guid("E216840B-8AE5-4821-B2FD-F6CDA3032F35");

	public static string Script
	{
		get
		{
			SPWeb sPWeb = (SPContext.IsCurrentContextInitialized ? SPContext.Current.Web : null);
			bool flag = false;
			flag = (SPKillSwitch.IsActivated(CheckUserPermissionWhenEmitNavigationInfo, "07/03/2017", "maker sure user has open web permission when emitting navigationInfo") ? (!SPKillSwitch.IsActivated(EmitNavigationInfoToClassicKillSwitch, "05/25/2017", "EmitNavigationInfoToClassicKillSwitch") && sPWeb != null && sPWeb.CurrentUser != null) : (!SPKillSwitch.IsActivated(EmitNavigationInfoToClassicKillSwitch, "05/25/2017", "EmitNavigationInfoToClassicKillSwitch") && sPWeb != null && sPWeb.CurrentUser != null && sPWeb.DoesUserHavePermissions(SPBasePermissions.Open) && SPThreadContext.Items["WOPINoEmitNavInfo"] == null));
			bool includeODBSettings = false;
			if (!SPKillSwitch.IsActivated(IncludeODBSettingsForMySiteWebTemplate, "07/13/2017", "Include ODB settings if the current web is a MySite"))
			{
				includeODBSettings = sPWeb != null && sPWeb.DoesUserHavePermissions(SPBasePermissions.Open) && sPWeb.WebTemplateId == 21;
			}
			return GetPageContextInfoJs(includeODBSettings, flag);
		}
	}

	internal bool EmitNavigationInfo { get; set; }

	internal int RecycleBinItemCount { get; set; }

	public bool IncludeOneDriveForBusinessSettings { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Page != null && !DeltaPage.IsStartPage)
		{
			Page.Items[typeof(SPPageContextInfo)] = this;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static SPPageContextInfo GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(SPPageContextInfo)] as SPPageContextInfo;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Page != null && Page.Form != null && (SPKillSwitch.IsActivated(FixDuplicatedPageContextInfoKillSwitch, "07/22/2017", "fix double page context info") || (!SPListNextFeatureEnabled && !SiteHubNextFeatureEnabled)))
		{
			ScriptManager.RegisterStartupScript(this, GetType(), GetType().Name, GetPageContextInfoJs(IncludeOneDriveForBusinessSettings, EmitNavigationInfo, RecycleBinItemCount), addScriptTags: true);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		if (Page.Form != null && !SPListNextFeatureEnabled && !SiteHubNextFeatureEnabled)
		{
			return;
		}
		writer.AddAttribute("type", "text/javascript");
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			CSPHelpers.AddCSPNonceAttribute(writer);
		}
		else
		{
			string value = SPThreadContext.Items[DeltaPage.s_CSPKey] as string;
			if (!string.IsNullOrEmpty(value))
			{
				writer.AddAttribute("nonce", value);
			}
		}
		writer.RenderBeginTag("script");
		writer.Write(GetPageContextInfoJs(IncludeOneDriveForBusinessSettings, EmitNavigationInfo, RecycleBinItemCount));
		writer.RenderEndTag();
	}

	internal static string GetPageContextInfoJs(bool includeODBSettings, bool emitNavigationInfo, int recycleBinItemCount = -1)
	{
		if (SPContext.Current != null)
		{
			StringBuilder stringBuilder = new StringBuilder("var _spPageContextInfo=", 2048);
			bool pageContextInfoJson = GetPageContextInfoJson(stringBuilder, includeODBSettings, emitNavigationInfo, recycleBinItemCount);
			if (SPKillSwitch.IsActivated(ScriptLink.UseSPPageContextInfoKillSwitch, "01/25/2017", "UseSPPageContextInfoKillSwitch") || pageContextInfoJson)
			{
				stringBuilder.Append(";_spPageContextInfo.updateFormDigestPageLoaded=new Date();_spPageContextInfo.clientServerTimeDelta=new Date(_spPageContextInfo.serverTime)-new Date();if(typeof(define)=='function'){define('SPPageContextInfo',[],function(){return _spPageContextInfo;});}");
				return stringBuilder.ToString();
			}
		}
		return string.Empty;
	}

	internal static bool GetPageContextInfoJson(StringBuilder sb, bool includeODBSettings, bool emitNavigationInfo, int recycleBinCount)
	{
		bool result = false;
		if (SPContext.Current != null)
		{
			ULS.SendTraceTag(19261215u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPPageContextInfo: Serializing Context Info");
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			if (!(CompMgrRoot.CreateInstance("Microsoft.SharePoint.Context.ContextInfo") is IContextInfo contextInfo))
			{
				sb.Append("\"\"");
				ULS.SendTraceTag(19261217u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "SPPageContextInfo:    Component Manager returned null");
			}
			else
			{
				contextInfo.InitFarmProperties(SPContext.Current.Web, includeODBSettings, emitNavigationInfo, recycleBinCount);
				javaScriptSerializer.Serialize(contextInfo, sb);
				result = true;
			}
		}
		else
		{
			sb.Append("\"\"");
			ULS.SendTraceTag(20255764u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "SPPageContextInfo: SPContext is null");
		}
		return result;
	}
}
