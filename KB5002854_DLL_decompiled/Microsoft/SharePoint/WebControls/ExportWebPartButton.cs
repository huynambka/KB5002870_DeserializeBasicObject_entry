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
public class ExportWebPartButton : FormButton
{
	private string m_command = "Ribbon.DocLibListForm.Edit.Actions.ExportWebPart";

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidIOExport";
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
		if (string.IsNullOrEmpty(base.Text))
		{
			base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextExportWebPart"));
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextExportWebPartAK");
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/tbsprsht.gif");
		}
		if (string.IsNullOrEmpty(base.NavigateUrl))
		{
			base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl("_vti_bin/expurlwp.aspx?FileName=") + SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileLeafRef"]);
		}
		base.PermissionContext = PermissionContext.CurrentItem;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.ViewListItems;
		}
	}
}
