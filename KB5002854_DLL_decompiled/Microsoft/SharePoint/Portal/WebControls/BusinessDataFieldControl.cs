using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BusinessDataFieldControl : BaseFieldControl
{
	private List<string> SecondaryFieldWssNames;

	private List<string> SecondaryFieldBdcNames;

	protected ItemPicker picker;

	public override object Value
	{
		get
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			((Control)(object)this).EnsureChildControls();
			if (((EntityEditor)picker).Entities.Count == 0)
			{
				return null;
			}
			PickerEntity val = (PickerEntity)((EntityEditor)picker).Entities[0];
			BusinessDataField businessDataField = (BusinessDataField)(object)((FieldMetadata)this).Field;
			foreach (Field bdcField in businessDataField.BdcFields)
			{
				if (businessDataField.BdcFieldName == bdcField.Name)
				{
					return val.EntityData[bdcField.TypeDescriptor.Id.ToString(CultureInfo.InvariantCulture)];
				}
			}
			return null;
		}
		set
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			((Control)(object)this).EnsureChildControls();
			InitSecondaryFields();
			PickerEntity val = new PickerEntity();
			if (((FormComponent)this).Item[((FieldMetadata)this).Field.RelatedField] != null)
			{
				val.Key = ((FormComponent)this).Item[((FieldMetadata)this).Field.RelatedField].ToString();
			}
			if (value != null)
			{
				val.DisplayText = value.ToString();
			}
			else
			{
				val.DisplayText = StringResourceManager.GetString((LocStringId)6244);
			}
			BusinessDataField businessDataField = (BusinessDataField)(object)((FieldMetadata)this).Field;
			foreach (Field bdcField in businessDataField.BdcFields)
			{
				string key = bdcField.TypeDescriptor.Id.ToString(CultureInfo.InvariantCulture);
				if (businessDataField.BdcFieldName == bdcField.Name)
				{
					val.EntityData[key] = value;
				}
				for (int i = 0; i < SecondaryFieldWssNames.Count; i = checked(i + 1))
				{
					string text = HttpUtility.UrlDecode(SecondaryFieldBdcNames[i]);
					if (text == bdcField.Name)
					{
						val.EntityData[key] = ((FormComponent)this).Item[SecondaryFieldWssNames[i]];
					}
				}
			}
			val.IsResolved = true;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(val);
			((EntityEditor)picker).UpdateEntities(arrayList);
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)((FormComponent)this).ControlMode == 2 || (int)((FormComponent)this).ControlMode == 3)
		{
			picker = new ItemPicker();
			((Control)(object)picker).ID = MakeDependentControlId("Picker");
			((WebControl)(object)picker).TabIndex = 1;
			((EntityEditor)picker).MultiSelect = false;
			try
			{
				SetExtendedDataOnPicker(picker);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947206003u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				((EntityEditor)picker).ErrorMessage = BdcClientUtil.ConstructErrorMessage(ex, string.Empty, string.Empty, execution: true);
				((WebControl)(object)picker).Enabled = false;
			}
			((Control)(object)this).Controls.Add((Control)(object)picker);
			((Control)(object)this).Controls.Add(new LiteralControl("<br>"));
		}
	}

	public override void Validate()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)((FormComponent)this).ControlMode == 1 || !((BaseFieldControl)this).IsValid)
		{
			return;
		}
		((BaseFieldControl)this).Validate();
		if (((BaseFieldControl)this).IsValid)
		{
			((EntityEditor)picker).Validate();
			if (((FieldMetadata)this).Field.Required && ((EntityEditor)picker).Entities.Count == 0)
			{
				((BaseFieldControl)this).IsValid = false;
				((EntityEditor)picker).ErrorMessage = StringResourceManager.GetString((LocStringId)6281);
				((BaseFieldControl)this).ErrorMessage = " ";
			}
			if (!((EntityEditor)picker).IsValid)
			{
				((BaseFieldControl)this).IsValid = false;
				((EntityEditor)picker).ErrorMessage = StringResourceManager.GetString((LocStringId)6282);
				((BaseFieldControl)this).ErrorMessage = " ";
			}
		}
	}

	private void InitSecondaryFields()
	{
		if (SecondaryFieldBdcNames == null)
		{
			SecondaryFieldBdcNames = MultiValPropertyToStrings("SecondaryFieldBdcNames");
			SecondaryFieldWssNames = MultiValPropertyToStrings("SecondaryFieldWssNames");
		}
	}

	private List<string> MultiValPropertyToStrings(string propName)
	{
		List<string> list = new List<string>();
		string property = ((FieldMetadata)this).Field.GetProperty(propName);
		if (!string.IsNullOrEmpty(property))
		{
			list.AddRange(property.Split(':'));
		}
		return list;
	}

	public override void UpdateFieldValueInItem()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		((Control)(object)this).EnsureChildControls();
		if (!((WebControl)(object)picker).Enabled)
		{
			return;
		}
		((EntityEditor)picker).Validate();
		BusinessDataField businessDataField = (BusinessDataField)(object)((FieldMetadata)this).Field;
		if (((EntityEditor)picker).Entities.Count == 0)
		{
			EraseFieldValues(businessDataField);
			return;
		}
		PickerEntity val = (PickerEntity)((EntityEditor)picker).Entities[0];
		if (!val.IsResolved)
		{
			EraseFieldValues(businessDataField);
			return;
		}
		((BaseFieldControl)this).ItemFieldValue = ((BaseFieldControl)this).Value;
		InitSecondaryFields();
		if (val.EntityData == null)
		{
			return;
		}
		for (int i = 0; i < SecondaryFieldWssNames.Count; i = checked(i + 1))
		{
			string text = SecondaryFieldWssNames[i];
			string text2 = HttpUtility.UrlDecode(SecondaryFieldBdcNames[i]);
			foreach (Field bdcField in businessDataField.BdcFields)
			{
				if (text2 == bdcField.Name)
				{
					((FormComponent)this).Item[text] = val.EntityData[bdcField.TypeDescriptor.Id.ToString(CultureInfo.InvariantCulture)];
				}
			}
		}
		((FormComponent)this).Item[((FieldMetadata)this).Field.RelatedField] = val.Key;
	}

	private void EraseFieldValues(BusinessDataField bizDataField)
	{
		((BaseFieldControl)this).ItemFieldValue = null;
		((FormComponent)this).Item[((FieldMetadata)this).Field.RelatedField] = null;
		for (int i = 0; i < SecondaryFieldWssNames.Count; i = checked(i + 1))
		{
			((FormComponent)this).Item[SecondaryFieldWssNames[i]] = null;
		}
	}

	public string MakeDependentControlId(string s)
	{
		return ((FieldMetadata)this).Field.Id.ToString().Replace('-', '_') + "_" + s;
	}

	private void SetExtendedDataOnPicker(ItemPicker picker)
	{
		BusinessDataField businessDataField = (BusinessDataField)(object)((FieldMetadata)this).Field;
		ItemPickerExtendedData itemPickerExtendedData = new ItemPickerExtendedData();
		LobSystemInstance lobSystemInstanceByName = ApplicationRegistry.GetLobSystemInstanceByName(businessDataField.SystemInstanceName);
		itemPickerExtendedData.SystemInstanceId = lobSystemInstanceByName.Id;
		Entity entity = lobSystemInstanceByName.GetEntities()[businessDataField.EntityName];
		itemPickerExtendedData.EntityId = entity.Id;
		string[] secondaryFieldsNames = businessDataField.GetSecondaryFieldsNames();
		List<uint> list = new List<uint>();
		foreach (Field bdcField in businessDataField.BdcFields)
		{
			if (bdcField.Name == businessDataField.BdcFieldName)
			{
				itemPickerExtendedData.PrimaryColumnId = bdcField.TypeDescriptor.Id;
			}
			string[] array = secondaryFieldsNames;
			foreach (string text in array)
			{
				if (text == bdcField.Name)
				{
					list.Add(bdcField.TypeDescriptor.Id);
				}
			}
		}
		itemPickerExtendedData.SecondaryColumnsIds = list.ToArray();
		InitSecondaryFields();
		picker.ExtendedData = itemPickerExtendedData;
	}
}
