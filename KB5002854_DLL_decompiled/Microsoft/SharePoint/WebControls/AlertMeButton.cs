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
public class AlertMeButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Display.Manage.Alert";

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidSubscribeButton";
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
		base.OnLoad(e);
		if (base.List.HasExternalDataSource)
		{
			base.Visible = false;
			return;
		}
		if (string.IsNullOrEmpty(base.Text))
		{
			base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextAlertMe"));
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/alertme.png");
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextAlertMeAK");
		}
		if (string.IsNullOrEmpty(base.NavigateUrl))
		{
			string urlToEncode = (SPRibbon.ToolbarRibbonAdapterDataRenderingOnly ? SPRibbon.OriginalServerRelativeRequestUrl : RedirectUrl);
			string keyOrValueToEncode = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
			base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/SubNew.aspx?List=") + base.ListIdForUrlKeyValue + "&ID=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true));
		}
		base.PermissionContext = PermissionContext.CurrentSite;
		base.PermissionMode = PermissionMode.Any;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.CreateAlerts;
		}
	}
}
