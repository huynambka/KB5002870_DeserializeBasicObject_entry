using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000D6C RID: 3436
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class ResourcePickerDialog : PickerDialog
	{
		// Token: 0x0600942E RID: 37934 RVA: 0x003F9B8C File Offset: 0x003F7D8C
		public ResourcePickerDialog()
			: base(new ResourceQueryControl(), new TableResultControl(), new ResourcePickerEditor())
		{
			base.Description = SPResource.GetString("ResourcePickerDialogDescription", new object[0]);
			base.DialogTitle = SPResource.GetString("ResourcePickerDialogTitle", new object[0]);
			base.EditorControl.DialogImage = "/" + SPUtility.ContextLayoutsFolder + "/images/ppeople.gif";
			base.EditorControl.PickerDialogType = typeof(ResourcePickerDialog);
		}

		// Token: 0x0600942F RID: 37935 RVA: 0x003F9C10 File Offset: 0x003F7E10
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			SPList targetResourceList = this.GetTargetResourceList();
			if (!targetResourceList.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems))
			{
				base.QueryControl.Enabled = false;
				base.ErrorMessage = SPResource.GetString("ResourcePickerDialogAccessDenied", new object[0]);
			}
		}

		// Token: 0x06009430 RID: 37936 RVA: 0x003F9C58 File Offset: 0x003F7E58
		protected override void OnPreRender(EventArgs e)
		{
			SPList targetResourceList = this.GetTargetResourceList();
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

		// Token: 0x06009431 RID: 37937 RVA: 0x003F9D1A File Offset: 0x003F7F1A
		private SPList GetTargetResourceList()
		{
			return SPContext.Current.Web.Lists[new Guid(base.EditorControl.CustomProperty)];
		}

		// Token: 0x06009432 RID: 37938 RVA: 0x003F9D40 File Offset: 0x003F7F40
		internal static string EncodeString(string value)
		{
			return value.Replace(";", "{%3b}");
		}

		// Token: 0x06009433 RID: 37939 RVA: 0x003F9D52 File Offset: 0x003F7F52
		internal static string DecodeString(string value)
		{
			return value.Replace("{%3b}", ";");
		}

		// Token: 0x04005262 RID: 21090
		internal const string DIALOG_IMAGE_FILENAME = "ppeople.gif";
	}
}
