using System.Data;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ResourcePickerEditor : EntityEditorWithPicker
{
	public override PickerEntity ValidateEntity(PickerEntity needsValidation)
	{
		if (base.PickerDialog.QueryControl is ResourceQueryControl resourceQueryControl && needsValidation != null)
		{
			string text = ResourcePickerDialog.DecodeString(needsValidation.Key);
			DataTable dataTable = resourceQueryControl.QueryDataTable(text, base.PickerDialog.ResultControl.PageSize);
			foreach (DataRow row in dataTable.Rows)
			{
				if ((string)row["Title"] == text)
				{
					return resourceQueryControl.GetEntity(row);
				}
			}
		}
		return needsValidation;
	}
}
