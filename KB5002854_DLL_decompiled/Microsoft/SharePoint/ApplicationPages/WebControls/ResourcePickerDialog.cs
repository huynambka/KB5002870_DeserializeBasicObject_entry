using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ResourcePickerDialog : PickerDialog
{
	internal const string DIALOG_IMAGE_FILENAME = "ppeople.gif";

	public ResourcePickerDialog()
		: base(new ResourceQueryControl(), new TableResultControl(), new ResourcePickerEditor())
	{
		base.Description = SPResource.GetString("ResourcePickerDialogDescription");
		base.DialogTitle = SPResource.GetString("ResourcePickerDialogTitle");
		base.EditorControl.DialogImage = "/" + SPUtility.ContextLayoutsFolder + "/images/ppeople.gif";
		base.EditorControl.PickerDialogType = typeof(ResourcePickerDialog);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPList targetResourceList = GetTargetResourceList();
		if (!targetResourceList.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems))
		{
			base.QueryControl.Enabled = false;
			base.ErrorMessage = SPResource.GetString("ResourcePickerDialogAccessDenied");
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPList targetResourceList = GetTargetResourceList();
		SPField fieldByInternalName = targetResourceList.Fields.GetFieldByInternalName("Title");
		SPField fieldByInternalName2 = targetResourceList.Fields.GetFieldByInternalName("ContentType");
		ArrayList columnDisplayNames = ((TableResultControl)base.ResultControl).ColumnDisplayNames;
		columnDisplayNames.Add(fieldByInternalName.Title);
		columnDisplayNames.Add(fieldByInternalName2.Title);
		ArrayList columnNames = ((TableResultControl)base.ResultControl).ColumnNames;
		columnNames.Add(fieldByInternalName.InternalName);
		columnNames.Add(fieldByInternalName2.InternalName);
		ArrayList columnWidths = ((TableResultControl)base.ResultControl).ColumnWidths;
		columnWidths.Add("50%");
		columnWidths.Add("50%");
		base.OnPreRender(e);
	}

	private SPList GetTargetResourceList()
	{
		return SPContext.Current.Web.Lists[new Guid(base.EditorControl.CustomProperty)];
	}

	internal static string EncodeString(string value)
	{
		return value.Replace(";", "{%3b}");
	}

	internal static string DecodeString(string value)
	{
		return value.Replace("{%3b}", ";");
	}
}
