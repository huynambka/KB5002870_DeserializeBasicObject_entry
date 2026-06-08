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
public class ManagePermissionsButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Display.Manage.ManagePermissions";

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidIOPermissions";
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
		if (string.IsNullOrEmpty(base.OnClientClick))
		{
			string text;
			if (!base.InDesign && base.ListItem != null && !string.IsNullOrEmpty(base.ListItem.RecurrenceID))
			{
				if (base.ListItem.IsInstanceId || base.ListItem.IsExceptionId || base.ListItem.IsDeletedExceptionId)
				{
					base.Visible = false;
					return;
				}
				text = base.ListItem.RecurrenceID;
			}
			else
			{
				text = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
				if (SPUtility.IsExceptionID(text) || SPUtility.IsInstanceID(text))
				{
					base.Visible = false;
					return;
				}
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				string format = "javascript:EnsureScriptFunc('sharing.js', 'DisplaySharedWithDialog', function () {{ DisplaySharedWithDialogCore('{0}','{1}','{2}',{3},{4},'{5}','{6}');}});return false;";
				base.OnClientClick = string.Format(CultureInfo.InvariantCulture, format, SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)), base.ListIdForUrlKeyValue, SPHttpUtility.UrlKeyValueEncode(text), "false", "false", (int)base.ListItem.FileSystemObjectType, base.ListItem.ContentType);
			}
			else
			{
				base.OnClientClick = "javascript:CoreInvoke('NavigateToManagePermsPageEx','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)) + "','" + base.ListIdForUrlKeyValue + "', " + SPHttpUtility.UrlKeyValueEncode(text) + ", " + (base.ItemContext.IsPopUI ? "true" : "false") + ");return false;";
			}
		}
		if (string.IsNullOrEmpty(base.Text))
		{
			base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextManagePermissions"));
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/manageperm.gif");
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextManagePermissionsAK");
		}
		if (string.IsNullOrEmpty(base.NavigateUrl))
		{
			base.NavigateUrl = "javascript:";
		}
		base.PermissionContext = PermissionContext.CurrentItem;
		base.PermissionMode = PermissionMode.Any;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				base.Permissions = SPBasePermissions.ViewPages;
			}
			else
			{
				base.Permissions = SPBasePermissions.EnumeratePermissions;
			}
		}
	}
}
