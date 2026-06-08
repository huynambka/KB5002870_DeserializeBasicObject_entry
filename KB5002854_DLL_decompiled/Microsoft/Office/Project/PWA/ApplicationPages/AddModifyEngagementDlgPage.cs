using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class AddModifyEngagementDlgPage : PJDlgPage
{
	protected TextBox idStartDate;

	protected TextBox idFinishDate;

	protected DatePickerLink idDatePickerStartDate;

	protected DatePickerLink idDatePickerFinishDate;

	protected HtmlGenericControl idComments;

	protected HtmlGenericControl idCommentsContainer;

	protected TextBox idCommentEntry;

	protected HtmlTable idSaveErrorTxt;

	public bool IsAdd { get; private set; }

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.AddModifyEngagementDlg;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		IsAdd = true;
		string text = ((Control)(object)this).Page.Request["isAdd"];
		if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result))
		{
			IsAdd = Convert.ToBoolean(result);
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		AddClientIdReferences();
		idSaveErrorTxt.Style["display"] = (IsAdd ? null : "none");
		idCommentEntry.Style["display"] = (IsAdd ? null : "none");
		idCommentsContainer.Style["display"] = (IsAdd ? "none" : null);
		base.PJDlgPage_OnLoad(e);
	}

	protected void AddClientIdReferences()
	{
		AddClientIDReference(idStartDate);
		AddClientIDReference(idFinishDate);
		AddClientIDReference(idDatePickerStartDate);
		AddClientIDReference(idDatePickerFinishDate);
		AddClientIDReference(idComments);
		AddClientIDReference(idCommentEntry);
		AddClientIDReference(idCommentsContainer);
	}
}
