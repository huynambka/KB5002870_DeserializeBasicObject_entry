using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000D6D RID: 3437
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class ResourcePickerEditor : EntityEditorWithPicker
	{
		// Token: 0x06009434 RID: 37940 RVA: 0x003F9D64 File Offset: 0x003F7F64
		public override PickerEntity ValidateEntity(PickerEntity needsValidation)
		{
			ResourceQueryControl resourceQueryControl = base.PickerDialog.QueryControl as ResourceQueryControl;
			if (resourceQueryControl != null && needsValidation != null)
			{
				string text = ResourcePickerDialog.DecodeString(needsValidation.Key);
				DataTable dataTable = resourceQueryControl.QueryDataTable(text, base.PickerDialog.ResultControl.PageSize);
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if ((string)dataRow["Title"] == text)
					{
						return resourceQueryControl.GetEntity(dataRow);
					}
				}
				return needsValidation;
			}
			return needsValidation;
		}
	}
}
