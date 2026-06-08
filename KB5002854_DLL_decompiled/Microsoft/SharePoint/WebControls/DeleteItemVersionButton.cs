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
public class DeleteItemVersionButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Display.Manage.DeleteItemVersion";

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidIODeleteItemVersion";
			}
			return base.ButtonID;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (string.IsNullOrEmpty(base.Text))
		{
			base.Text = SPHttpUtility.NoEncode(SPResource.GetString("DeleteThisVersion"));
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/delitem.gif");
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("DeleteThisVersionAK");
		}
		if (string.IsNullOrEmpty(base.OnClientClick))
		{
			if (base.Web.Site.WebApplication.RecycleBinEnabled && !((SPListItem)base.Item).ListItems.HasExternalDataSource)
			{
				base.OnClientClick = "return DeleteItemVersionConfirmation(1);";
			}
			else
			{
				base.OnClientClick = "return DeleteItemVersionConfirmation(0);";
			}
		}
		base.PermissionContext = PermissionContext.CurrentItem;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.DeleteVersions;
		}
	}

	protected override void OnClick(EventArgs e)
	{
		DeleteItemVersion();
	}

	protected virtual void DeleteItemVersion()
	{
		if (base.ItemContext != null && !base.ItemContext.IsCurrentItemVersion)
		{
			bool flag = base.ItemContext.File != null && (base.ItemContext.ListItem == null || base.ItemContext.File.InDocumentLibrary);
			bool flag2 = base.ItemContext.List.ParentWeb.Site.WebApplication.RecycleBinEnabled && !((SPListItem)base.Item).ListItems.HasExternalDataSource;
			if (flag)
			{
				if (flag2)
				{
					base.ItemContext.File.Versions.GetVersionFromID(base.ItemContext.ItemVersion).Recycle();
				}
				else
				{
					base.ItemContext.File.Versions.GetVersionFromID(base.ItemContext.ItemVersion).Delete();
				}
			}
			else if (flag2)
			{
				base.ItemContext.ListItem.Versions.GetVersionFromID(base.ItemContext.ItemVersion).Recycle();
			}
			else
			{
				base.ItemContext.ListItem.Versions.GetVersionFromID(base.ItemContext.ItemVersion).Delete();
			}
		}
		string text;
		if (base.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
		{
			text = SPResourcePath.GetDecodedUrlOrDefault(base.ListItem.File.ServerRelativePath);
		}
		else
		{
			string defaultViewUrl = base.List.DefaultViewUrl;
			text = base.Web.Site.MakeFullUrl(base.List.ParentWebUrl) + "/" + SPUtility.ContextLayoutsFolder + "/versions.aspx?list=" + base.ListIdForUrlKeyValue + "&FileName=" + SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileRef"]) + "&Id=" + SPHttpUtility.UrlKeyValueEncode(base.Item.ID.ToString(CultureInfo.InvariantCulture)) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(base.List.ParentWeb.Site.MakeFullUrl(defaultViewUrl));
			if (SPRequestParameterUtility.HasParameter(Context.Request, "IsDlg"))
			{
				text += "&IsDlg=1";
			}
		}
		Context.Response.Redirect(text);
	}
}
