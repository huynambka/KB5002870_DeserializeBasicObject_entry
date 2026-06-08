using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CheckInCheckOutButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Display.Manage.CheckIn";

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ItemContext.FormContext.IsFolder || base.List == null || base.List.BaseType != SPBaseType.DocumentLibrary || base.List.BaseTemplate == SPListTemplateType.ListTemplateCatalog || base.List.BaseTemplate == SPListTemplateType.SolutionCatalog || base.List.BaseTemplate == SPListTemplateType.WebPartCatalog || base.List.BaseTemplate == SPListTemplateType.WebTemplateCatalog || SPUtility.IsLockedAsReadOnly(base.Item, base.Web))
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
	public override string RibbonCommand
	{
		get
		{
			return m_command;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_command = value;
			ViewState["RibbonCommand"] = value;
		}
	}

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				if (!SPUtility.IsCheckedOut(base.Item))
				{
					return "diidIOCheckOut";
				}
				return "diidIOCheckIn";
			}
			return base.ButtonID;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Visible)
		{
			return;
		}
		string text = (string)base.Item["FileRef"];
		if (!SPUtility.IsCheckedOut(base.Item))
		{
			RibbonCommand = "Ribbon.ListForm.Display.Manage.CheckOut";
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextCheckOut"));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/checkout.gif");
			}
			if (string.IsNullOrEmpty(AccessKey))
			{
				AccessKey = SPResource.GetString("ButtonTextCheckOutAK");
			}
			string text2 = "";
			if (base.List != null && base.List.BaseTemplate != SPListTemplateType.PictureLibrary && base.Web.UIVersion < 15 && base.ListItem != null && !base.ListItem.IsNew && base.ListItem.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
			{
				text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.MapToControl(base.Web, text, "") + ".3");
			}
			if (string.IsNullOrEmpty(base.NavigateUrl))
			{
				base.NavigateUrl = "javascript:";
			}
			base.OnClientClick = "javascript:CoreInvoke('CheckoutDocument', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "','" + text2 + "');";
		}
		else
		{
			RibbonCommand = "Ribbon.ListForm.Display.Manage.CheckIn";
			base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextCheckIn"));
			base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/checkin.gif";
			AccessKey = SPResource.GetString("ButtonTextCheckInAK");
			base.NavigateUrl = "javascript:";
			base.OnClientClick = "javascript:CoreInvoke('NavigateToCheckinAspx','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)) + "','FileName=" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileRef"])) + "&List=" + base.ListIdForUrlKeyValue + "');return false;";
		}
		base.PermissionContext = PermissionContext.CurrentItem;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.EditListItems;
		}
	}
}
