using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CollaborationMailboxView : WebControl
{
	private const string ObjectName = "SP.UI.CollaborationMailbox.CollaborationMailboxControl";

	protected Panel MainPanel;

	[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		RegisterJavascript();
	}

	[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		MainPanel = new Panel();
		Controls.Add(MainPanel);
	}

	private void RegisterJavascript()
	{
		SPWeb web = SPContext.Current.Web;
		string text = "CollabMailboxInit_" + ClientID;
		string value = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(text, "SP.UI.CollabMailbox.js", "SP.UI.CollaborationMailbox.CollaborationMailboxControl");
		ScriptLink.RegisterOnDemand(Page, "SP.UI.CollabMailbox.js", false);
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(Page);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("function {0} () {{", text);
		stringBuilder.AppendFormat("var collabControl = new {0}($get('{1}'));", "SP.UI.CollaborationMailbox.CollaborationMailboxControl", SPHttpUtility.EcmaScriptStringLiteralEncode(MainPanel.ClientID));
		CollaborationMailboxStatus collaborationMailboxStatus = (CollaborationMailboxInternalService.IsWebLinked(web) ? CollaborationMailboxStatus.LoadShowOwaFrame : CollaborationMailboxStatus.LoadShowProvisionFrame);
		if (SPContext.Current.Web.Features[CollaborationMailboxFeatureReceiver.CollaborationMailboxFeatureId] == null)
		{
			collaborationMailboxStatus = CollaborationMailboxStatus.NotSiteOwner;
		}
		stringBuilder.AppendFormat("collabControl.initializeMailboxControl({0});", (int)collaborationMailboxStatus);
		stringBuilder.Append("}");
		stringBuilder.Append(value);
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), ClientID + GetType().Name, stringBuilder.ToString());
	}
}
