using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardCirculationListConfirmNavigation : SPMobileCancelNavigation
{
	private string m_Command = string.Empty;

	protected string Command
	{
		get
		{
			if (string.IsNullOrEmpty(m_Command))
			{
				CirculationConfirmFields circulationConfirmFields = new CirculationConfirmFields(ListItem);
				m_Command = circulationConfirmFields.GetConfirmCommand(Web.CurrentUser.ID);
			}
			return m_Command;
		}
	}

	internal string ConfirmCmdString => "Confirm";

	internal string DisconfirmCmdString => "Disconfirm";

	public override string Text
	{
		get
		{
			if (!(Command == DisconfirmCmdString))
			{
				return SPResource.GetString("CLToolbarButtonConfirm");
			}
			return SPResource.GetString("CLToolbarButtonDisconfirm");
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			if (!string.IsNullOrEmpty(Command))
			{
				return AllowEdit(ListItem);
			}
			return false;
		}
	}

	protected override void OnClick(object sender, EventArgs e)
	{
		UpdateConfirmation(Command);
		base.OnClick(sender, e);
	}

	protected virtual void UpdateConfirmation(string stCmd)
	{
		if (!string.IsNullOrEmpty(stCmd) && Web != null && Web.CurrentUser != null)
		{
			CirculationConfirmFields circulationConfirmFields = new CirculationConfirmFields(ListItem);
			if (stCmd == ConfirmCmdString)
			{
				circulationConfirmFields.Confirm(Web.CurrentUser);
			}
			else
			{
				circulationConfirmFields.Disconfirm(Web.CurrentUser);
			}
			ListItem.SystemUpdate();
		}
	}
}
