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
public class VersionHistoryButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Display.Manage.VersionHistory";

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.List == null || !base.List.EnableVersioning || base.ItemContext.FormContext.IsFolder)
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

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidIOVersions";
			}
			return base.ButtonID;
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
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextVersionHistory"));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/versions.gif");
			}
			if (string.IsNullOrEmpty(AccessKey))
			{
				AccessKey = SPResource.GetString("ButtonTextVersionHistoryAK");
			}
			if (string.IsNullOrEmpty(base.NavigateUrl))
			{
				base.NavigateUrl = "javascript:";
			}
			if (string.IsNullOrEmpty(base.OnClientClick))
			{
				string scriptLiteralToEncode = "list=" + base.ListIdForUrlKeyValue + "&FileName=" + SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileRef"]) + "&Id=" + SPHttpUtility.UrlKeyValueEncode(base.Item.ID.ToString(CultureInfo.InvariantCulture));
				base.OnClientClick = "javascript:CoreInvoke('NavigateToVersionsAspx','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "');return false;";
			}
			base.PermissionContext = PermissionContext.CurrentItem;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.ViewVersions;
			}
		}
	}
}
