using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PJPromptDlgPage : PJDlgPage
{
	protected PWAButton idOkBtn;

	protected PWAButton idCancelBtn;

	protected HtmlContainerControl idDivDialog;

	protected HtmlTableRow idUserTextRow;

	protected override void OnInit(EventArgs e)
	{
		if (PJUtility.GetQSNumber(((Page)(object)this).Request, "DisplayUserTextRow") != 1)
		{
			idUserTextRow.Style.Add("display", "none");
		}
	}

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		AddClientIDReference(idDivDialog);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
	}
}
