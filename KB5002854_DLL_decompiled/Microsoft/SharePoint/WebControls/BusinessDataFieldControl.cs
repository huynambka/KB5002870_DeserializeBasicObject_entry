using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BusinessDataFieldControl : BaseFieldControl
{
	private List<string> SecondaryFieldWssNames;

	private List<string> SecondaryFieldBdcNames;

	protected ItemPicker picker;

	private bool properlyInitialized;

	private string m_cssClass;

	public override string CssClass
	{
		get
		{
			if (m_cssClass == null)
			{
				m_cssClass = "ms-usereditor";
			}
			return m_cssClass;
		}
		set
		{
			m_cssClass = value;
		}
	}

	public override object Value
	{
		get
		{
			EnsureChildControls();
			if (picker.Entities.Count == 0)
			{
				return null;
			}
			if (properlyInitialized)
			{
				PickerEntity pickerEntity = (PickerEntity)picker.Entities[0];
				SPBusinessDataField sPBusinessDataField = (SPBusinessDataField)Field;
				foreach (IField item in (IEnumerable<IField>)sPBusinessDataField.BdcFields)
				{
					if (sPBusinessDataField.BdcFieldName == item.Name)
					{
						return pickerEntity.EntityData[((IMetadataStruct)item.TypeDescriptor).Name];
					}
				}
			}
			return null;
		}
		set
		{
			if (!properlyInitialized)
			{
				return;
			}
			EnsureChildControls();
			InitSecondaryFields();
			if (base.Item == null)
			{
				return;
			}
			PickerEntity pickerEntity = new PickerEntity();
			object obj = base.Item[Field.RelatedField];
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
				pickerEntity.DisplayText = SPResource.GetString("BusinessDataItemPicker_Blank_Text");
			}
			SPBusinessDataField sPBusinessDataField = (SPBusinessDataField)Field;
			foreach (IField item in (IEnumerable<IField>)sPBusinessDataField.BdcFields)
			{
				string name = ((IMetadataStruct)item.TypeDescriptor).Name;
				if (sPBusinessDataField.BdcFieldName == item.Name)
				{
					pickerEntity.EntityData[name] = value;
				}
				for (int i = 0; i < SecondaryFieldWssNames.Count; i++)
				{
					string text = HttpUtility.UrlDecode(SecondaryFieldBdcNames[i]);
					if (text == item.Name)
					{
						pickerEntity.EntityData[name] = base.Item[SecondaryFieldWssNames[i]];
					}
				}
			}
			pickerEntity.IsResolved = true;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(pickerEntity);
			picker.UpdateEntities(arrayList);
		}
	}

	protected override void CreateChildControls()
	{
		bool enabled = true;
		if (SPControlMode.Display == base.ControlMode && base.List != null && base.List.HasExternalDataSource)
		{
			enabled = false;
		}
		else if (base.ControlMode != SPControlMode.Edit && base.ControlMode != SPControlMode.New)
		{
			return;
		}
		properlyInitialized = true;
		picker = new ItemPicker();
		picker.ID = MakeDependentControlId("Picker");
		picker.TabIndex = TabIndex;
		picker.CssClass = CssClass;
		picker.ValidatorEnabled = true;
		picker.Rows = 1;
		picker.MultiSelect = false;
		picker.Enabled = enabled;
		if (Field != null)
		{
			SPBusinessDataField sPBusinessDataField = (SPBusinessDataField)Field;
			picker.AllowEmpty = !sPBusinessDataField.Required;
			try
			{
				SetExtendedDataOnPicker(picker);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892498031u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ex.ToString());
				picker.ErrorMessage = BdcClientUtil.ConstructErrorMessage(ex, string.Empty, string.Empty, execution: true);
				picker.Enabled = false;
				properlyInitialized = false;
			}
			if (base.List.HasExternalDataSource && !Page.IsPostBack)
			{
				Value = null;
			}
			Controls.Add(picker);
			Controls.Add(new LiteralControl("<br>"));
		}
	}

	public override void Validate()
	{
		if (base.ControlMode == SPControlMode.Display || !base.IsValid)
		{
			return;
		}
		base.Validate();
		if (base.IsValid)
		{
			picker.Validate();
			if (Field.Required && picker.Entities.Count == 0)
			{
				base.IsValid = false;
				picker.ErrorMessage = SPResource.GetString("BusinessDataFieldControl_EnterValue");
				base.ErrorMessage = " ";
			}
			if (!picker.IsValid)
			{
				base.IsValid = false;
				picker.ErrorMessage = SPResource.GetString("BusinessDataFieldControl_EnterValidValue");
				base.ErrorMessage = " ";
			}
		}
	}

	private void InitSecondaryFields()
	{
		if (SecondaryFieldBdcNames == null)
		{
			SPBusinessDataField sPBusinessDataField = (SPBusinessDataField)Field;
			SecondaryFieldBdcNames = new List<string>(sPBusinessDataField.GetSecondaryFieldsNames());
			SecondaryFieldWssNames = MultiValPropertyToStrings("SecondaryFieldWssNames");
		}
	}

	private List<string> MultiValPropertyToStrings(string propName)
	{
		List<string> list = new List<string>();
		string property = Field.GetProperty(propName);
		if (!string.IsNullOrEmpty(property))
		{
			list.AddRange(BdcClientUtil.SplitStrings(property));
		}
		return list;
	}

	public override void UpdateFieldValueInItem()
	{
		EnsureChildControls();
		if (!picker.Enabled)
		{
			return;
		}
		picker.Validate();
		SPBusinessDataField sPBusinessDataField = (SPBusinessDataField)Field;
		string text = null;
		string text2 = base.Item[Field.RelatedField] as string;
		if (picker.Entities.Count == 0)
		{
			EraseFieldValues(sPBusinessDataField);
		}
		else
		{
			PickerEntity pickerEntity = (PickerEntity)picker.Entities[0];
			if (!pickerEntity.IsResolved)
			{
				EraseFieldValues(sPBusinessDataField);
			}
			else
			{
				InitSecondaryFields();
				if (pickerEntity.EntityData == null)
				{
					return;
				}
				text = pickerEntity.Key;
				for (int i = 0; i < SecondaryFieldWssNames.Count; i++)
				{
					string fieldName = SecondaryFieldWssNames[i];
					string text3 = HttpUtility.UrlDecode(SecondaryFieldBdcNames[i]);
					foreach (IField item in (IEnumerable<IField>)sPBusinessDataField.BdcFields)
					{
						if (text3 == item.Name)
						{
							base.Item[fieldName] = pickerEntity.EntityData[((IMetadataStruct)item.TypeDescriptor).Name];
						}
					}
				}
				ItemFieldValue = pickerEntity.DisplayText;
				base.Item[Field.RelatedField] = text;
			}
		}
		try
		{
			if (Parent is FormField && ((text2 == null && text != null) || (text2 != null && text == null) || (text2 != null && !text2.Equals(text)) || base.ControlMode != SPControlMode.Edit))
			{
				((FormField)Parent).OnValueChanged(EventArgs.Empty);
			}
		}
		catch (SPFieldValidationException ex)
		{
			base.IsValid = false;
			base.ErrorMessage = ex.Message;
		}
	}

	private void EraseFieldValues(SPBusinessDataField bizDataField)
	{
		ItemFieldValue = null;
		base.Item[Field.RelatedField] = null;
		for (int i = 0; i < SecondaryFieldWssNames.Count; i++)
		{
			base.Item[SecondaryFieldWssNames[i]] = null;
		}
	}

	public string MakeDependentControlId(string s)
	{
		return Field.Id.ToString().Replace('-', '_') + "_" + s;
	}

	protected override void RenderFieldForDisplay(HtmlTextWriter output)
	{
		if (Field != null)
		{
			if (base.List.HasExternalDataSource)
			{
				SPField field = Field;
				object value = Value;
				output.Write(field.GetFieldValueAsHtml(value));
			}
			else
			{
				base.RenderFieldForDisplay(output);
			}
		}
	}

	private void SetExtendedDataOnPicker(ItemPicker picker)
	{
		SPBusinessDataField sPBusinessDataField = (SPBusinessDataField)Field;
		ItemPickerExtendedData itemPickerExtendedData = new ItemPickerExtendedData();
		IEntity entity = sPBusinessDataField.MetadataCatalog.GetEntity(sPBusinessDataField.EntityNamespace, sPBusinessDataField.EntityName);
		ILobSystemInstance val = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[sPBusinessDataField.SystemInstanceName];
		itemPickerExtendedData.SystemInstanceName = ((IMetadataStruct)val).Name;
		itemPickerExtendedData.EntityNamespace = ((IDataClass)entity).Namespace;
		itemPickerExtendedData.EntityName = ((IMetadataStruct)entity).Name;
		if (sPBusinessDataField.MetadataCatalog is FileBackedMetadataCatalog)
		{
			itemPickerExtendedData.UsesFileBackedMetadataCatalog = true;
		}
		string[] secondaryFieldsNames = sPBusinessDataField.GetSecondaryFieldsNames();
		List<string> list = new List<string>();
		foreach (IField item in (IEnumerable<IField>)sPBusinessDataField.BdcFields)
		{
			if (item.Name == sPBusinessDataField.BdcFieldName)
			{
				itemPickerExtendedData.PrimaryColumnName = item.Name;
			}
			string[] array = secondaryFieldsNames;
			foreach (string text in array)
			{
				if (text == item.Name)
				{
					list.Add(item.Name);
				}
			}
		}
		itemPickerExtendedData.SetSecondaryColumnNames(list.ToArray());
		InitSecondaryFields();
		picker.ExtendedData = itemPickerExtendedData;
	}
}
