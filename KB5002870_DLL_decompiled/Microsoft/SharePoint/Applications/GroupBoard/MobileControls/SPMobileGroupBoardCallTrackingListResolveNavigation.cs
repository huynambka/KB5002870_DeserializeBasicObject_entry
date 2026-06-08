using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardCallTrackingListResolveNavigation : SPMobileCancelNavigation
{
	private string m_Command = string.Empty;

	protected string Command
	{
		get
		{
			if (string.IsNullOrEmpty(m_Command))
			{
				CalltrackConfirmFields calltrackConfirmFields = new CalltrackConfirmFields(ListItem);
				m_Command = calltrackConfirmFields.GetResolveCommand(Web.CurrentUser.ID);
			}
			return m_Command;
		}
	}

	internal string UnresolveCmdString => "Unresolve";

	public override string Text
	{
		get
		{
			if (!(Command == UnresolveCmdString))
			{
				return SPResource.GetString("CTToolbarButtonMarkAsResolved");
			}
			return SPResource.GetString("CTToolbarButtonMarkAsUnresolved");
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
		if (Command == UnresolveCmdString)
		{
			UpdateResolution(resolution: false, string.Empty, null);
		}
		else if (Web != null)
		{
			UpdateResolution(resolution: true, Web.CurrentUser, DateTime.Now);
		}
		base.OnClick(sender, e);
	}

	protected virtual void UpdateResolution(bool resolution, object user, object resolvedDate)
	{
		string fieldName = "Resolved";
		string fieldName2 = "ResolvedBy";
		string fieldName3 = "ResolvedDate";
		if (SPMobileUtility.IsValidField(Item, fieldName))
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			bool flag = Convert.ToBoolean(Item[fieldName], invariantCulture);
			if (flag != resolution)
			{
				Item[fieldName] = resolution;
				Item[fieldName2] = user;
				Item[fieldName3] = resolvedDate;
			}
			Item.Update();
		}
	}
}
