using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200355F RID: 13663
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class EntityPickerDialog : PickerDialog
	{
		// Token: 0x0601FCB8 RID: 130232 RVA: 0x00B030CB File Offset: 0x00B012CB
		public EntityPickerDialog()
			: base(new EntityQueryControl(), new TableResultControl(), new EntityPicker())
		{
		}

		// Token: 0x1700A356 RID: 41814
		// (get) Token: 0x0601FCB9 RID: 130233 RVA: 0x00B030E2 File Offset: 0x00B012E2
		internal EntityPickerExtendedData EntityPickerExtendedData
		{
			get
			{
				return ((EntityPicker)base.EditorControl).EntityPickerExtendedData;
			}
		}

		// Token: 0x0601FCBA RID: 130234 RVA: 0x00B030F4 File Offset: 0x00B012F4
		protected override void OnLoad(EventArgs e)
		{
			base.DialogTitle = SPResource.GetString("BusinessDataEntityPicker_PickerDialogTitle", new object[0]);
			base.OnLoad(e);
		}

		// Token: 0x0601FCBB RID: 130235 RVA: 0x00B03114 File Offset: 0x00B01314
		protected override void OnPreRender(EventArgs e)
		{
			ArrayList columnDisplayNames = ((TableResultControl)base.ResultControl).ColumnDisplayNames;
			columnDisplayNames.Add(SPResource.GetString("BusinessDataEntityPicker_PickerDialogColumnDisplayName_Application", new object[0]));
			columnDisplayNames.Add(SPResource.GetString("BusinessDataEntityPicker_PickerDialogColumnDisplayName_BusinessDataType", new object[0]));
			ArrayList columnNames = ((TableResultControl)base.ResultControl).ColumnNames;
			columnNames.Add("ColLobSystemInstanceName");
			columnNames.Add("ColEntityName");
			ArrayList columnWidths = ((TableResultControl)base.ResultControl).ColumnWidths;
			columnWidths.Add("40%");
			columnWidths.Add("60%");
			base.OnPreRender(e);
		}

		// Token: 0x04019F6C RID: 106348
		internal const string ColNameLobSystemInstanceName = "ColLobSystemInstanceName";

		// Token: 0x04019F6D RID: 106349
		internal const string ColNameEntityName = "ColEntityName";
	}
}
