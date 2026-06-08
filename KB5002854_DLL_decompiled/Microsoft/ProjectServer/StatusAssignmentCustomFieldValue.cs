using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class StatusAssignmentCustomFieldValue : CustomFieldValueBase
{
	private StatusingDataSet _statusingData;

	private Guid _projectId;

	public override CustomFieldDataSet.CustomFieldsRow FieldRow => _customField;

	protected override DataColumn NumberColumn => _statusingData.AssnCustomFields.NUM_VALUEColumn;

	protected override DataColumn DateColumn => _statusingData.AssnCustomFields.DATE_VALUEColumn;

	protected override DataColumn DurationColumn => _statusingData.AssnCustomFields.DUR_VALUEColumn;

	protected override DataColumn DurationFormatColumn => _statusingData.AssnCustomFields.DUR_FMTColumn;

	protected override DataColumn FlagColumn => _statusingData.AssnCustomFields.FLAG_VALUEColumn;

	protected override DataColumn TextColumn => _statusingData.AssnCustomFields.TEXT_VALUEColumn;

	protected override DataColumn CodesColumn => _statusingData.AssnCustomFields.CODE_VALUEColumn;

	internal StatusAssignmentCustomFieldValue(Guid assnId, Guid projectId, StatusingDataSet statusingData, CustomFieldDataSet.CustomFieldsRow customField)
		: base(customField)
	{
		base.ClientId = assnId;
		_statusingData = statusingData;
		_projectId = projectId;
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
			using StatusingDataSet statusingDataSet = new StatusingDataSet();
			StatusingDataSet.AssnCustomFieldsRow assnCustomFieldsRow = statusingDataSet.AssnCustomFields.NewAssnCustomFieldsRow();
			assnCustomFieldsRow.ASSN_UID = base.ClientId;
			assnCustomFieldsRow.PROJ_UID = _projectId;
			assnCustomFieldsRow.MD_PROP_UID = _customField.MD_PROP_UID_SECONDARY;
			assnCustomFieldsRow.MD_PROP_ID = _customField.MD_PROP_ID_SECONDARY;
			assnCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			statusingDataSet.AssnCustomFields.AddAssnCustomFieldsRow(assnCustomFieldsRow);
			_statusingData.AssnCustomFields.ImportRow(assnCustomFieldsRow);
		}
		RetrieveCustomFieldRows();
	}

	private void RetrieveCustomFieldRows()
	{
		base.CustomFieldRows = from r in _statusingData.AssnCustomFields.OfType<StatusingDataSet.AssnCustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.ASSN_UID == base.ClientId && r.PROJ_UID == _projectId && (r.MD_PROP_UID == _customField.MD_PROP_UID || r.MD_PROP_UID == _customField.MD_PROP_UID_SECONDARY)
			select r;
	}
}
