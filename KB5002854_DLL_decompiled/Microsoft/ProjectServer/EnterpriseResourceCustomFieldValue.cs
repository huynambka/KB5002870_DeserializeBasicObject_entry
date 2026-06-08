using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class EnterpriseResourceCustomFieldValue : CustomFieldValueBase
{
	private ResourceDataSet _resourceData;

	public override CustomFieldDataSet.CustomFieldsRow FieldRow => _customField;

	protected override DataColumn NumberColumn => _resourceData.ResourceCustomFields.NUM_VALUEColumn;

	protected override DataColumn DateColumn => _resourceData.ResourceCustomFields.DATE_VALUEColumn;

	protected override DataColumn DurationColumn => _resourceData.ResourceCustomFields.DUR_VALUEColumn;

	protected override DataColumn DurationFormatColumn => _resourceData.ResourceCustomFields.DUR_FMTColumn;

	protected override DataColumn FlagColumn => _resourceData.ResourceCustomFields.FLAG_VALUEColumn;

	protected override DataColumn TextColumn => _resourceData.ResourceCustomFields.TEXT_VALUEColumn;

	protected override DataColumn CodesColumn => _resourceData.ResourceCustomFields.CODE_VALUEColumn;

	internal EnterpriseResourceCustomFieldValue(Guid resId, ResourceDataSet resourceData, CustomFieldDataSet.CustomFieldsRow customField)
		: base(customField)
	{
		base.ClientId = resId;
		_resourceData = resourceData;
		RetrieveCustomFieldRows();
	}

	protected override void CreateCustomFieldRows(int count)
	{
		List<DataRow> list = base.CustomFieldRows.ToList();
		if (list.Count == count)
		{
			return;
		}
		foreach (DataRow item in list)
		{
			item.Delete();
		}
		for (int i = 0; i < count; i++)
		{
			ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow = _resourceData.ResourceCustomFields.NewResourceCustomFieldsRow();
			resourceCustomFieldsRow.RES_UID = base.ClientId;
			resourceCustomFieldsRow.MD_PROP_UID = _customField.MD_PROP_UID;
			resourceCustomFieldsRow.MD_PROP_ID = _customField.MD_PROP_ID;
			resourceCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			_resourceData.ResourceCustomFields.AddResourceCustomFieldsRow(resourceCustomFieldsRow);
		}
		RetrieveCustomFieldRows();
	}

	private void RetrieveCustomFieldRows()
	{
		base.CustomFieldRows = (from r in _resourceData.FindResourceCustomFieldsRowsByRES_UID(base.ClientId)
			where r.MD_PROP_UID == _customField.MD_PROP_UID
			select r).ToList();
	}
}
