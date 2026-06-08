using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PersonalTaskDlgPage : PJDlgPage
{
	protected Guid _tsUID;

	protected HtmlSelect idTSLineClassDropdown;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SelectTaskDlg;
		}
	}

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		_tsUID = Guid.Empty;
		if (base.PjContext.Request["tsUID"] != null)
		{
			_tsUID = new Guid(base.PjContext.Request["tsUID"]);
		}
		idTSLineClassDropdown.DataSource = TimeSheetLineClassifications.Load(base.PjContext);
		idTSLineClassDropdown.DataTextField = "TS_LINE_CLASS_NAME";
		idTSLineClassDropdown.DataValueField = "TS_LINE_CLASS_UID";
		idTSLineClassDropdown.DataBind();
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("shell.js"), false);
	}
}
