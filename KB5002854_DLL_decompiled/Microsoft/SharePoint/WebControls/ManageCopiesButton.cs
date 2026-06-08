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
public class ManageCopiesButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Display.Manage.ManageCopies";

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			SPListTemplateType baseTemplate = base.List.BaseTemplate;
			if (!base.ItemContext.FormContext.IsFolder && (baseTemplate == SPListTemplateType.DocumentLibrary || baseTemplate == SPListTemplateType.PictureLibrary || baseTemplate == SPListTemplateType.DataConnectionLibrary || baseTemplate == SPListTemplateType.XMLForm) && !base.List.HasExternalDataSource)
			{
				return base.Visible;
			}
			return false;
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!base.List.HasExternalDataSource)
		{
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextManageCopies"));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/manageCopies.gif");
			}
			if (string.IsNullOrEmpty(AccessKey))
			{
				AccessKey = SPResource.GetString("ButtonTextManageCopiesAK");
			}
			if (string.IsNullOrEmpty(base.NavigateUrl))
			{
				base.NavigateUrl = "javascript:";
			}
			if (string.IsNullOrEmpty(base.OnClientClick) && !base.InDesign)
			{
				base.OnClientClick = "javascript:CoreInvoke('NavigateToManageCopiesPage','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Url) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileRef"])) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)base.Item["FSObjType"]) + "');return false;";
			}
			base.PermissionContext = PermissionContext.CurrentFolder;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.EditListItems;
			}
		}
		base.OnLoad(e);
	}
}
