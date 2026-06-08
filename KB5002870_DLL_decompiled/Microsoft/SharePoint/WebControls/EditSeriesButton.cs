using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EditSeriesButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Display.Manage.EditSeries";

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidDispSeries";
			}
			return base.ButtonID;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.Visible = false;
		base.OnLoad(e);
		if (string.IsNullOrEmpty(base.OnClientClick) && base.List != null)
		{
			string rawID;
			if (!base.InDesign && base.ListItem != null && !string.IsNullOrEmpty(base.ListItem.RecurrenceID))
			{
				if (!base.ListItem.IsInstanceId && !base.ListItem.IsExceptionId)
				{
					return;
				}
				rawID = base.ListItem.RecurrenceID;
			}
			else
			{
				rawID = base.ItemId.ToString(CultureInfo.InvariantCulture);
				if (!SPUtility.IsExceptionID(rawID) && !SPUtility.IsInstanceID(rawID))
				{
					return;
				}
			}
			base.Visible = true;
			string iD = SPUtility.GetID(rawID, SPUtility.SPItemIdType.MasterSeriesId);
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextEditSeries"));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/recurrence.gif");
			}
			if (string.IsNullOrEmpty(AccessKey))
			{
				AccessKey = SPResource.GetString("ButtonTextEditSeriesAK");
			}
			string keyOrValueToEncode = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			string text = 6.ToString(CultureInfo.InvariantCulture);
			string fullOrRelativeUrl = base.Web.Url + "/" + SPUtility.ContextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&PageType=" + text;
			base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl(fullOrRelativeUrl) + "&ID=" + SPHttpUtility.UrlKeyValueEncode(iD) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(RedirectUrl, allowHashParameter: true));
		}
		base.PermissionContext = PermissionContext.CurrentItem;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.EditListItems;
		}
	}
}
