using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SmtCommentsDialog : UnsecuredLayoutsPageBase
{
	private const string TitleQstr = "title";

	protected Literal dialogTitle;

	protected Literal dialogDescription;

	protected Image commentIcon;

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnLoad(EventArgs e)
	{
		if (!((Page)this).IsPostBack)
		{
			if (((Page)this).Request.QueryString == null)
			{
				return;
			}
			string text = ((Page)this).Request.QueryString["title"];
			if (!string.IsNullOrEmpty(text))
			{
				dialogTitle.Text = SPHttpUtility.NoEncode(Resources.GetString(text));
				if (text.Equals("SmtCheckIn") || text.Equals("SmtSubmitApproval"))
				{
					dialogDescription.Text = SPHttpUtility.NoEncode(Resources.GetString("SmtCheckinComments"));
				}
				else
				{
					dialogDescription.Text = SPHttpUtility.NoEncode(Resources.GetString("SmtApproveComments"));
				}
			}
			commentIcon.ImageUrl = "/_layouts/images/actionssettings.gif";
			MasterPage master = ((Control)(object)this).Page.Master;
			DialogMaster val = (DialogMaster)(object)((master is DialogMaster) ? master : null);
			if (val != null)
			{
				Button okButton = val.OkButton;
				okButton.Attributes.Add("onclick", "SmtCommentsOkButton_Click(); return false;");
				okButton.UseSubmitBehavior = false;
			}
		}
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
	}
}
