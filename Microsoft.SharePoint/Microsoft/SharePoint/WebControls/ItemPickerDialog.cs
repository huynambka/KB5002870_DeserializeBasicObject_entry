using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003568 RID: 13672
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ItemPickerDialog : PickerDialog
	{
		// Token: 0x1700A369 RID: 41833
		// (get) Token: 0x0601FD0A RID: 130314 RVA: 0x00B067E1 File Offset: 0x00B049E1
		internal string EntityNamespace
		{
			get
			{
				return ((ItemPicker)base.EditorControl).EntityNamespace;
			}
		}

		// Token: 0x1700A36A RID: 41834
		// (get) Token: 0x0601FD0B RID: 130315 RVA: 0x00B067F3 File Offset: 0x00B049F3
		internal string EntityName
		{
			get
			{
				return ((ItemPicker)base.EditorControl).EntityName;
			}
		}

		// Token: 0x1700A36B RID: 41835
		// (get) Token: 0x0601FD0C RID: 130316 RVA: 0x00B06805 File Offset: 0x00B04A05
		internal string SystemInstanceName
		{
			get
			{
				return ((ItemPicker)base.EditorControl).SystemInstanceName;
			}
		}

		// Token: 0x1700A36C RID: 41836
		// (get) Token: 0x0601FD0D RID: 130317 RVA: 0x00B06817 File Offset: 0x00B04A17
		internal bool UsesFileBackedMetadataCatalog
		{
			get
			{
				return ((ItemPicker)base.EditorControl).UsesFileBackedMetadataCatalog;
			}
		}

		// Token: 0x1700A36D RID: 41837
		// (get) Token: 0x0601FD0E RID: 130318 RVA: 0x00B06829 File Offset: 0x00B04A29
		internal IMetadataCatalog MetadataCatalog
		{
			get
			{
				return ((ItemPicker)base.EditorControl).MetadataCatalog;
			}
		}

		// Token: 0x1700A36E RID: 41838
		// (get) Token: 0x0601FD0F RID: 130319 RVA: 0x00B0683B File Offset: 0x00B04A3B
		internal string PrimaryColumnName
		{
			get
			{
				return ((ItemPicker)base.EditorControl).PrimaryColumnName;
			}
		}

		// Token: 0x0601FD10 RID: 130320 RVA: 0x00B0684D File Offset: 0x00B04A4D
		internal string[] GetSecondaryColumnNames()
		{
			return ((ItemPicker)base.EditorControl).GetSecondaryColumnNames();
		}

		// Token: 0x0601FD11 RID: 130321 RVA: 0x00B0685F File Offset: 0x00B04A5F
		public ItemPickerDialog()
			: base(new ItemQueryControl(), new TableResultControl(), new ItemPicker())
		{
		}

		// Token: 0x0601FD12 RID: 130322 RVA: 0x00B06878 File Offset: 0x00B04A78
		private void FillColumnNames(ArrayList al, bool localized)
		{
			al.Clear();
			string text = null;
			IEntity entity = BdcClientUtil.GetEntity(this.MetadataCatalog, this.EntityNamespace, this.EntityName);
			INamedPropertyDictionary properties = entity.GetProperties();
			if (properties.ContainsKey("Title"))
			{
				text = (string)properties["Title"];
			}
			bool flag = false;
			IView defaultView = BdcClientUtil.GetDefaultView(entity);
			foreach (IField field in defaultView.Fields)
			{
				ITypeDescriptor typeDescriptor = field.TypeDescriptor;
				Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
				if (!dotNetType.IsArray && (text == field.Name || BdcClientUtil.CheckPropertyValue(typeDescriptor, "ShowInPicker", typeof(bool), true)))
				{
					string columnName = this.GetColumnName(typeDescriptor, localized);
					al.Add(columnName);
					flag = true;
				}
			}
			if (!flag)
			{
				foreach (IField field2 in defaultView.Fields)
				{
					ITypeDescriptor typeDescriptor2 = field2.TypeDescriptor;
					Type dotNetType2 = typeDescriptor2.GetParameter().TypeReflector.GetDotNetType(typeDescriptor2);
					if (!dotNetType2.IsArray)
					{
						string columnName2 = this.GetColumnName(typeDescriptor2, localized);
						al.Add(columnName2);
					}
				}
			}
		}

		// Token: 0x0601FD13 RID: 130323 RVA: 0x00B069F8 File Offset: 0x00B04BF8
		private string GetColumnName(ITypeDescriptor type, bool localized)
		{
			if (!localized)
			{
				return type.Name;
			}
			if (type.ContainsLocalizedDisplayName())
			{
				return type.GetLocalizedDisplayName();
			}
			return type.GetDefaultDisplayName();
		}

		// Token: 0x0601FD14 RID: 130324 RVA: 0x00B06A1C File Offset: 0x00B04C1C
		protected override void OnLoad(EventArgs e)
		{
			base.EditorControl.CustomProperty = base.CustomProperty;
			base.ErrorMessage = string.Empty;
			base.HtmlMessage = string.Empty;
			try
			{
				base.OnLoad(e);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892498548U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while loading the Entity Picker Dialog" + ex.ToString());
				base.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, null, null, false);
			}
		}

		// Token: 0x0601FD15 RID: 130325 RVA: 0x00B06A9C File Offset: 0x00B04C9C
		protected override void OnPreRender(EventArgs e)
		{
			try
			{
				ArrayList columnDisplayNames = ((TableResultControl)base.ResultControl).ColumnDisplayNames;
				this.FillColumnNames(columnDisplayNames, true);
				ArrayList columnNames = ((TableResultControl)base.ResultControl).ColumnNames;
				this.FillColumnNames(columnNames, false);
				int count = columnNames.Count;
				if (count == 0)
				{
					base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoColumns_Error", new object[0]);
					ULS.SendTraceTag(892498549U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "No Title or DisplayByDefault columns specified for item picker");
				}
				else
				{
					string text = (100 / count).ToString(CultureInfo.InvariantCulture) + "%";
					ArrayList columnWidths = ((TableResultControl)base.ResultControl).ColumnWidths;
					columnWidths.Clear();
					for (int i = 0; i < count; i++)
					{
						columnWidths.Add(text);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892498550U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while initializing the Entity Picker Dialog" + ex.ToString());
				base.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, null, null, false);
			}
			base.OnPreRender(e);
		}

		// Token: 0x0601FD16 RID: 130326 RVA: 0x00B06BB4 File Offset: 0x00B04DB4
		internal static string ConstructPickerError(Exception ex, ILobSystemInstance sysInst, IEntity entity, bool execution)
		{
			string text = BdcClientUtil.ConstructErrorMessage(ex, sysInst, entity, execution);
			return "<span class=\"ms-error\">" + text + "</span>";
		}

		// Token: 0x04019F9D RID: 106397
		public const string ShowInPickerProperty = "ShowInPicker";
	}
}
