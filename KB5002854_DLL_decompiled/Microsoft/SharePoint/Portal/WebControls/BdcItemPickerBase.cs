using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class BdcItemPickerBase<WPType> : ComposedPropertyEditor<WPType> where WPType : WebPart
{
	private ItemPicker itemPicker;

	private BdcEntityEditorBase<WPType> entityEditor;

	public string SelectedKey
	{
		get
		{
			if (base.Host == null)
			{
				throw new InvalidOperationException();
			}
			ConfigureItemPicker();
			((EntityEditor)itemPicker).Validate();
			foreach (object entity in ((EntityEditor)itemPicker).Entities)
			{
				PickerEntity val = (PickerEntity)((entity is PickerEntity) ? entity : null);
				if (val != null && val.IsResolved)
				{
					return val.Key;
				}
			}
			return null;
		}
	}

	public BdcItemPickerBase(BdcEntityEditorBase<WPType> entityEditor)
	{
		this.entityEditor = entityEditor;
		EventHandler value = delegate
		{
			ConfigureItemPicker();
		};
		entityEditor.EntityChanged += value;
	}

	protected override void CreateChildControls()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		itemPicker = new ItemPicker();
		((Control)(object)itemPicker).ID = "ItemPicker";
		base.Host.Controls.Add((Control)(object)itemPicker);
	}

	protected void SyncChanges(string encodedId)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		ConfigureItemPicker();
		IEntity selectedEntity = entityEditor.SelectedEntity;
		IEntityInstance val = null;
		if (selectedEntity != null && !string.IsNullOrEmpty(encodedId) && EntityInstanceIdEncoder.IsEncodedIdentifier(encodedId))
		{
			try
			{
				object[] userValues = EntityInstanceIdEncoder.DecodeEntityInstanceId(encodedId);
				val = BdcUtility.FindEntity(selectedEntity, ((IMetadataStruct)BdcUtility.GetDefaultMethod(selectedEntity, (MethodInstanceType)2)).Name, userValues, entityEditor.SelectedSystemInstance);
			}
			catch
			{
			}
		}
		if (val == null)
		{
			if (itemPicker != null)
			{
				((EntityEditor)itemPicker).UpdateEntities(new ArrayList());
			}
			return;
		}
		string titleField = GetTitleField(selectedEntity);
		string text = null;
		if (titleField != null)
		{
			try
			{
				object formatted = val.GetFormatted(titleField);
				if (formatted != null)
				{
					text = formatted.ToString();
				}
			}
			catch
			{
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = encodedId;
		}
		PickerEntity val2 = new PickerEntity();
		val2.Key = encodedId;
		val2.DisplayText = text;
		val2.IsResolved = true;
		ArrayList arrayList = new ArrayList();
		arrayList.Add(val2);
		((EntityEditor)itemPicker).UpdateEntities(arrayList);
	}

	private void ConfigureItemPicker()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		base.Host.EnsureChildControls();
		ItemPickerExtendedData val = new ItemPickerExtendedData();
		IEntity selectedEntity = entityEditor.SelectedEntity;
		if (selectedEntity == null || ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)selectedEntity).GetMethodInstances((MethodInstanceType)2)).Count <= 0)
		{
			((WebControl)(object)itemPicker).Enabled = false;
		}
		else
		{
			string titleField = GetTitleField(selectedEntity);
			((WebControl)(object)itemPicker).Enabled = true;
			val.EntityName = ((IMetadataStruct)selectedEntity).Name;
			val.SystemInstanceName = ((IMetadataStruct)entityEditor.SelectedSystemInstance).Name;
			val.EntityNamespace = ((IDataClass)entityEditor.SelectedEntity).Namespace;
			val.PrimaryColumnName = titleField;
		}
		val.SetSecondaryColumnNames(new string[0]);
		((EntityEditor)itemPicker).MultiSelect = false;
		((EntityEditor)itemPicker).AutoPostBack = false;
		itemPicker.ExtendedData = val;
	}

	private static string GetTitleField(IEntity entity)
	{
		object obj = default(object);
		((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)entity).GetProperties()).TryGetValue("Title", ref obj);
		return obj as string;
	}
}
