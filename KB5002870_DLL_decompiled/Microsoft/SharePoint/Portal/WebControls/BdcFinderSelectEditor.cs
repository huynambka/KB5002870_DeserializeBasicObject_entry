using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class BdcFinderSelectEditor : BdcSelectPropertyEditor
{
	private bool excludeComplexFields;

	public BdcFinderSelectEditor(string propertyName, string controlId, SlicerEntityEditor entityEditor, bool required, bool excludeComplexFields)
		: base(controlId, entityEditor, required)
	{
		base.WebPartProperty = propertyName;
		this.excludeComplexFields = excludeComplexFields;
	}

	protected override void AddListItems()
	{
		ListItemCollection items = base.List.Items;
		IEntity selectedEntity = base.EntityEditor.SelectedEntity;
		if (selectedEntity == null)
		{
			return;
		}
		string name = ((IMetadataStruct)BdcUtility.GetDefaultMethod(selectedEntity, (MethodInstanceType)2)).Name;
		string localizedName = BdcUtility.GetLocalizedName((IMetadataObject)(object)((IDataClass)selectedEntity).GetMethodInstance(name, (MethodInstanceType)2));
		items.Add(new ListItem(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)6189), new object[1] { localizedName }), name));
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)selectedEntity).GetMethodInstances((MethodInstanceType)2)).Values)
		{
			if (!string.Equals(((IMetadataStruct)value).Name, name, StringComparison.Ordinal))
			{
				string localizedName2 = BdcUtility.GetLocalizedName((IMetadataObject)(object)value);
				items.Add(new ListItem(localizedName2, ((IMetadataStruct)value).Name));
			}
		}
	}
}
