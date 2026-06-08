using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.RecordsManagement.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class InPlaceRecordsRibbon : WebControl
{
	private const string preparePolicyRibbon = "\r\n            function loadPolicyRibbon()\r\n            {\r\n                var defd;\r\n                try\r\n                {\r\n                    defd = typeof(Policy.Ribbon.PolicyRibbonComponent);\r\n                }\r\n                catch (e)\r\n                {\r\n                    defd = 'undefined';\r\n                }\r\n                EnsureScript('SP.Publishing.Resources.resx', defd, null);\r\n                EnsureScript('SP.UI.Policy.Ribbon.js', defd, null);\r\n            }\r\n\r\n            function _spBodyOnLoad()\r\n            {\r\n                ExecuteOrDelayUntilScriptLoaded(loadPolicyRibbon, 'SP.Ribbon.js');\r\n            }";

	private DeclareRecordAction newDeclareRecordAction;

	public InPlaceRecordsRibbon()
	{
		Visible = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		newDeclareRecordAction = new DeclareRecordAction();
		Controls.Add(newDeclareRecordAction);
		Page.PreRenderComplete += Page_PreRenderComplete;
	}

	private void Page_PreRenderComplete(object sender, EventArgs e)
	{
		SPRibbon rb = null;
		if (Utility.HasDeclareRecordButton(Page, out rb))
		{
			newDeclareRecordAction.declareRecord = DeclareRecordAction.GetDeclareRecordInfo();
			bool flag;
			if (!newDeclareRecordAction.declareRecord.iprList)
			{
				((Ribbon)(object)rb).TrimById("Ribbon.Documents.Manage.DeclareRecord");
				((Ribbon)(object)rb).TrimById("Ribbon.ListItem.Manage.DeclareRecord");
				flag = false;
				newDeclareRecordAction.shouldRegisterClientData = false;
			}
			else
			{
				flag = true;
				newDeclareRecordAction.shouldRegisterClientData = true;
			}
			if (flag)
			{
				ScriptLink.RegisterOnDemand(Page, "SP.Publishing.Resources.resx", false);
				ScriptLink.RegisterOnDemand(Page, "SP.UI.Policy.Ribbon.js", false);
				SPPageContentManager.RegisterStartupScript(Page, typeof(InPlaceRecordsRibbon), "preparePolicyRibbon", "\r\n            function loadPolicyRibbon()\r\n            {\r\n                var defd;\r\n                try\r\n                {\r\n                    defd = typeof(Policy.Ribbon.PolicyRibbonComponent);\r\n                }\r\n                catch (e)\r\n                {\r\n                    defd = 'undefined';\r\n                }\r\n                EnsureScript('SP.Publishing.Resources.resx', defd, null);\r\n                EnsureScript('SP.UI.Policy.Ribbon.js', defd, null);\r\n            }\r\n\r\n            function _spBodyOnLoad()\r\n            {\r\n                ExecuteOrDelayUntilScriptLoaded(loadPolicyRibbon, 'SP.Ribbon.js');\r\n            }");
			}
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
	}
}
