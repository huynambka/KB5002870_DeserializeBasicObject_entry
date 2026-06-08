using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UnresolveButton : FormButton
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			CalltrackConfirmFields calltrackConfirmFields = new CalltrackConfirmFields(base.ListItem);
			string text = ((base.Web.CurrentUser == null) ? string.Empty : calltrackConfirmFields.GetResolveCommand(base.Web.CurrentUser.ID));
			if (text != "Unresolve")
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Visible)
		{
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("CTToolbarButtonMarkAsUnresolved"));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbmrkd.gif";
			}
			base.OnClientClick = "SubmitFormPost(\"" + base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/CalltrackMark.aspx") + "?List=" + base.ListId.ToString("B", CultureInfo.InstalledUICulture) + "&Cmd=Unresolve&ID=" + base.ItemId + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(RedirectUrl, allowHashParameter: true)) + "\")";
		}
	}
}
