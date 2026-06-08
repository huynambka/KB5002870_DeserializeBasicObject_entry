using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WizardControl : UserControl
{
	public static bool IsWizardPage(Page page)
	{
		bool flag = page.Request["IsWizard"] == "1";
		ULS.SendTraceTag(4285155u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "IsWizardMode - [WizardMode={0}]", flag);
		return flag;
	}

	public static void RegisterWizardIntegrationScript(Page page, string clientId)
	{
		ULS.SendTraceTag(4285184u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "RegisterWizardIntegrationScript - beginning wizard script registration.");
		((Control)(object)SPRibbon.GetCurrent(page)).Visible = false;
		ScriptLink.RegisterScriptAfterUI(page, PJUtility.PWALibraryPath("ps.wizard.js"), false);
		SPPageContentManager.RegisterStartupScript(page, page.GetType(), clientId + "_wizardStageInit", "window.wizardIntegrator = new ProjectServer.WizardIntegrator(); window.isWizard = true; if(window.InitializeWizardIntegration) { InitializeWizardIntegration(); }");
		ULS.SendTraceTag(4285185u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "RegisterWizardIntegrationScript - wizard script registration complete.");
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.EnableScriptGlobalization = true;
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("shell.js"), false);
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("ps.wizard.js"), false);
		JsApiManager.RegisterJsApiScript(Page, Context);
		JsApiManager.RegisterApiOfType(ClientApi.CreateProjectWizard, Page);
		SPPageContentManager.RegisterStartupScript((Control)this, GetType(), "PWAWizard_HideTitleBar", "CSSUtil.AddClass(document.body, 'pwa-wizard');");
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
	}
}
