using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003564 RID: 13668
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class BusinessDataFieldControl : BaseFieldControl
	{
		// Token: 0x1700A357 RID: 41815
		// (get) Token: 0x0601FCCC RID: 130252 RVA: 0x00B03872 File Offset: 0x00B01A72
		// (set) Token: 0x0601FCCD RID: 130253 RVA: 0x00B0388D File Offset: 0x00B01A8D
		public override string CssClass
		{
			get
			{
				if (this.m_cssClass == null)
				{
					this.m_cssClass = "ms-usereditor";
				}
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x0601FCCE RID: 130254 RVA: 0x00B03898 File Offset: 0x00B01A98
		protected override void CreateChildControls()
		{
			bool flag = true;
			if (SPControlMode.Display == base.ControlMode && base.List != null && base.List.HasExternalDataSource)
			{
				flag = false;
			}
			else if (base.ControlMode != SPControlMode.Edit && base.ControlMode != SPControlMode.New)
			{
				return;
			}
			this.properlyInitialized = true;
			this.picker = new ItemPicker();
			this.picker.ID = this.MakeDependentControlId("Picker");
			this.picker.TabIndex = this.TabIndex;
			this.picker.CssClass = this.CssClass;
			this.picker.ValidatorEnabled = true;
			this.picker.Rows = 1;
			this.picker.MultiSelect = false;
			this.picker.Enabled = flag;
			if (this.Field == null)
			{
				return;
			}
			SPBusinessDataField spbusinessDataField = (SPBusinessDataField)this.Field;
			this.picker.AllowEmpty = !spbusinessDataField.Required;
			try
			{
				this.SetExtendedDataOnPicker(this.picker);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892498031U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ex.ToString());
				this.picker.ErrorMessage = BdcClientUtil.ConstructErrorMessage(ex, string.Empty, string.Empty, true);
				this.picker.Enabled = false;
				this.properlyInitialized = false;
			}
			if (base.List.HasExternalDataSource && !this.Page.IsPostBack)
			{
				this.Value = null;
			}
			this.Controls.Add(this.picker);
			this.Controls.Add(new LiteralControl("<br>"));
		}

		// Token: 0x0601FCCF RID: 130255 RVA: 0x00B03A30 File Offset: 0x00B01C30
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			if (!base.IsValid)
			{
				return;
			}
			this.picker.Validate();
			if (this.Field.Required && this.picker.Entities.Count == 0)
			{
				base.IsValid = false;
				this.picker.ErrorMessage = SPResource.GetString("BusinessDataFieldControl_EnterValue", new object[0]);
				base.ErrorMessage = " ";
			}
			if (!this.picker.IsValid)
			{
				base.IsValid = false;
				this.picker.ErrorMessage = SPResource.GetString("BusinessDataFieldControl_EnterValidValue", new object[0]);
				base.ErrorMessage = " ";
			}
		}

		// Token: 0x0601FCD0 RID: 130256 RVA: 0x00B03AF0 File Offset: 0x00B01CF0
		private void InitSecondaryFields()
		{
			if (this.SecondaryFieldBdcNames == null)
			{
				SPBusinessDataField spbusinessDataField = (SPBusinessDataField)this.Field;
				this.SecondaryFieldBdcNames = new List<string>(spbusinessDataField.GetSecondaryFieldsNames());
				this.SecondaryFieldWssNames = this.MultiValPropertyToStrings("SecondaryFieldWssNames");
			}
		}

		// Token: 0x0601FCD1 RID: 130257 RVA: 0x00B03B34 File Offset: 0x00B01D34
		private List<string> MultiValPropertyToStrings(string propName)
		{
			List<string> list = new List<string>();
			string property = this.Field.GetProperty(propName);
			if (!string.IsNullOrEmpty(property))
			{
				list.AddRange(BdcClientUtil.SplitStrings(property));
			}
			return list;
		}

		// Token: 0x0601FCD2 RID: 130258 RVA: 0x00B03B6C File Offset: 0x00B01D6C
		public override void UpdateFieldValueInItem()
		{
			this.EnsureChildControls();
			if (!this.picker.Enabled)
			{
				return;
			}
			this.picker.Validate();
			SPBusinessDataField spbusinessDataField = (SPBusinessDataField)this.Field;
			string text = null;
			string text2 = base.Item[this.Field.RelatedField] as string;
			if (this.picker.Entities.Count == 0)
			{
				this.EraseFieldValues(spbusinessDataField);
			}
			else
			{
				PickerEntity pickerEntity = (PickerEntity)this.picker.Entities[0];
				if (!pickerEntity.IsResolved)
				{
					this.EraseFieldValues(spbusinessDataField);
				}
				else
				{
					this.InitSecondaryFields();
					if (pickerEntity.EntityData == null)
					{
						return;
					}
					text = pickerEntity.Key;
					for (int i = 0; i < this.SecondaryFieldWssNames.Count; i++)
					{
						string text3 = this.SecondaryFieldWssNames[i];
						string text4 = HttpUtility.UrlDecode(this.SecondaryFieldBdcNames[i]);
						foreach (IField field in spbusinessDataField.BdcFields)
						{
							if (text4 == field.Name)
							{
								base.Item[text3] = pickerEntity.EntityData[field.TypeDescriptor.Name];
							}
						}
					}
					this.ItemFieldValue = pickerEntity.DisplayText;
					base.Item[this.Field.RelatedField] = text;
				}
			}
			try
			{
				if (this.Parent is FormField && ((text2 == null && text != null) || (text2 != null && text == null) || (text2 != null && !text2.Equals(text)) || base.ControlMode != SPControlMode.Edit))
				{
					((FormField)this.Parent).OnValueChanged(EventArgs.Empty);
				}
			}
			catch (SPFieldValidationException ex)
			{
				base.IsValid = false;
				base.ErrorMessage = ex.Message;
			}
		}

		// Token: 0x0601FCD3 RID: 130259 RVA: 0x00B03D64 File Offset: 0x00B01F64
		private void EraseFieldValues(SPBusinessDataField bizDataField)
		{
			this.ItemFieldValue = null;
			base.Item[this.Field.RelatedField] = null;
			for (int i = 0; i < this.SecondaryFieldWssNames.Count; i++)
			{
				base.Item[this.SecondaryFieldWssNames[i]] = null;
			}
		}

		// Token: 0x0601FCD4 RID: 130260 RVA: 0x00B03DC0 File Offset: 0x00B01FC0
		public string MakeDependentControlId(string s)
		{
			return this.Field.Id.ToString().Replace('-', '_') + "_" + s;
		}

		// Token: 0x1700A358 RID: 41816
		// (get) Token: 0x0601FCD5 RID: 130261 RVA: 0x00B03DFC File Offset: 0x00B01FFC
		// (set) Token: 0x0601FCD6 RID: 130262 RVA: 0x00B03EBC File Offset: 0x00B020BC
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (this.picker.Entities.Count == 0)
				{
					return null;
				}
				if (this.properlyInitialized)
				{
					PickerEntity pickerEntity = (PickerEntity)this.picker.Entities[0];
					SPBusinessDataField spbusinessDataField = (SPBusinessDataField)this.Field;
					foreach (IField field in spbusinessDataField.BdcFields)
					{
						if (spbusinessDataField.BdcFieldName == field.Name)
						{
							return pickerEntity.EntityData[field.TypeDescriptor.Name];
						}
					}
				}
				return null;
			}
			set
			{
				if (this.properlyInitialized)
				{
					this.EnsureChildControls();
					this.InitSecondaryFields();
					if (base.Item != null)
					{
						PickerEntity pickerEntity = new PickerEntity();
						object obj = base.Item[this.Field.RelatedField];
						if (obj != null)
						{
							pickerEntity.Key = obj.ToString();
						}
						if (value != null)
						{
							pickerEntity.DisplayText = value.ToString();
						}
						else
						{
							pickerEntity.DisplayText = SPResource.GetString("BusinessDataItemPicker_Blank_Text", new object[0]);
						}
						SPBusinessDataField spbusinessDataField = (SPBusinessDataField)this.Field;
						foreach (IField field in spbusinessDataField.BdcFields)
						{
							string name = field.TypeDescriptor.Name;
							if (spbusinessDataField.BdcFieldName == field.Name)
							{
								pickerEntity.EntityData[name] = value;
							}
							for (int i = 0; i < this.SecondaryFieldWssNames.Count; i++)
							{
								string text = HttpUtility.UrlDecode(this.SecondaryFieldBdcNames[i]);
								if (text == field.Name)
								{
									pickerEntity.EntityData[name] = base.Item[this.SecondaryFieldWssNames[i]];
								}
							}
						}
						pickerEntity.IsResolved = true;
						ArrayList arrayList = new ArrayList();
						arrayList.Add(pickerEntity);
						this.picker.UpdateEntities(arrayList);
					}
				}
			}
		}

		// Token: 0x0601FCD7 RID: 130263 RVA: 0x00B04044 File Offset: 0x00B02244
		protected override void RenderFieldForDisplay(HtmlTextWriter output)
		{
			if (this.Field == null)
			{
				return;
			}
			if (base.List.HasExternalDataSource)
			{
				SPField field = this.Field;
				object value = this.Value;
				output.Write(field.GetFieldValueAsHtml(value));
				return;
			}
			base.RenderFieldForDisplay(output);
		}

		// Token: 0x0601FCD8 RID: 130264 RVA: 0x00B0408C File Offset: 0x00B0228C
		private void SetExtendedDataOnPicker(ItemPicker picker)
		{
			SPBusinessDataField spbusinessDataField = (SPBusinessDataField)this.Field;
			ItemPickerExtendedData itemPickerExtendedData = new ItemPickerExtendedData();
			IEntity entity = spbusinessDataField.MetadataCatalog.GetEntity(spbusinessDataField.EntityNamespace, spbusinessDataField.EntityName);
			ILobSystemInstance lobSystemInstance = entity.GetLobSystem().GetLobSystemInstances()[spbusinessDataField.SystemInstanceName];
			itemPickerExtendedData.SystemInstanceName = lobSystemInstance.Name;
			itemPickerExtendedData.EntityNamespace = entity.Namespace;
			itemPickerExtendedData.EntityName = entity.Name;
			if (spbusinessDataField.MetadataCatalog is FileBackedMetadataCatalog)
			{
				itemPickerExtendedData.UsesFileBackedMetadataCatalog = true;
			}
			string[] secondaryFieldsNames = spbusinessDataField.GetSecondaryFieldsNames();
			List<string> list = new List<string>();
			foreach (IField field in spbusinessDataField.BdcFields)
			{
				if (field.Name == spbusinessDataField.BdcFieldName)
				{
					itemPickerExtendedData.PrimaryColumnName = field.Name;
				}
				foreach (string text in secondaryFieldsNames)
				{
					if (text == field.Name)
					{
						list.Add(field.Name);
					}
				}
			}
			itemPickerExtendedData.SetSecondaryColumnNames(list.ToArray());
			this.InitSecondaryFields();
			picker.ExtendedData = itemPickerExtendedData;
		}

		// Token: 0x04019F73 RID: 106355
		private List<string> SecondaryFieldWssNames;

		// Token: 0x04019F74 RID: 106356
		private List<string> SecondaryFieldBdcNames;

		// Token: 0x04019F75 RID: 106357
		protected ItemPicker picker;

		// Token: 0x04019F76 RID: 106358
		private bool properlyInitialized;

		// Token: 0x04019F77 RID: 106359
		private string m_cssClass;
	}
}
