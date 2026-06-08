using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class BdcFieldSelectEditor : BdcSelectPropertyEditor
{
	private bool excludeComplexFields;

	public BdcFieldSelectEditor(string propertyName, string controlId, SlicerEntityEditor entityEditor, bool required, bool excludeComplexFields)
		: base(controlId, entityEditor, required)
	{
		base.WebPartProperty = propertyName;
		this.excludeComplexFields = excludeComplexFields;
	}

	protected override void AddListItems()
	{
		IEntity selectedEntity = base.EntityEditor.SelectedEntity;
		if (selectedEntity == null)
		{
			return;
		}
		ListItemCollection items = base.List.Items;
		items.Add(new ListItem(string.Empty));
		foreach (IField item in (IEnumerable<IField>)selectedEntity.GetDefaultSpecificFinderView().Fields)
		{
			if (excludeComplexFields)
			{
				if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)item.TypeDescriptor).GetProperties()).ContainsKey("ComplexFormatting"))
				{
					continue;
				}
				Type dotNetType = item.TypeDescriptor.GetParameter().TypeReflector.GetDotNetType(item.TypeDescriptor);
				TypeCode typeCode = Type.GetTypeCode(dotNetType);
				if ((typeCode == TypeCode.Object && dotNetType != typeof(Guid)) || dotNetType.IsEnum || typeCode == TypeCode.DBNull || typeCode == TypeCode.Empty)
				{
					continue;
				}
			}
			string name = ((IMetadataStruct)item.TypeDescriptor).Name;
			string text = (item.ContainsLocalizedDisplayName ? item.LocalizedDisplayName : item.DefaultDisplayName);
			items.Add(new ListItem(text, name));
		}
	}
}
