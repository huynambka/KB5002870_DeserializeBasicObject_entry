using System;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class StatusTaskCustomFieldValue : CustomFieldValueBase
{
	private StatusingDataSet _statusingData;

	private Guid _projectId;

	public override CustomFieldDataSet.CustomFieldsRow FieldRow => _customField;

	protected override DataColumn CodesColumn => _statusingData.TaskCustomFields.CODE_VALUEColumn;

	protected override DataColumn DateColumn => _statusingData.TaskCustomFields.DATE_VALUEColumn;

	protected override DataColumn DurationColumn => _statusingData.TaskCustomFields.DUR_VALUEColumn;

	protected override DataColumn DurationFormatColumn => _statusingData.TaskCustomFields.DUR_FMTColumn;

	protected override DataColumn FlagColumn => _statusingData.TaskCustomFields.FLAG_VALUEColumn;

	protected override DataColumn NumberColumn => _statusingData.TaskCustomFields.NUM_VALUEColumn;

	protected override DataColumn TextColumn => _statusingData.TaskCustomFields.TEXT_VALUEColumn;

	internal StatusTaskCustomFieldValue(Guid taskId, Guid projectId, StatusingDataSet statusingData, CustomFieldDataSet.CustomFieldsRow customField)
		: base(customField)
	{
		base.ClientId = taskId;
		_projectId = projectId;
		_statusingData = statusingData;
		RetriveCustomFieldRows();
	}

	protected override void CreateCustomFieldRows(int count)
	{
		if (base.CustomFieldRows.Count() == count)
		{
			return;
		}
		foreach (DataRow customFieldRow in base.CustomFieldRows)
		{
			customFieldRow.Delete();
		}
		for (int i = 0; i < count; i++)
		{
			StatusingDataSet.TaskCustomFieldsRow taskCustomFieldsRow = _statusingData.TaskCustomFields.NewTaskCustomFieldsRow();
			taskCustomFieldsRow.TASK_UID = base.ClientId;
			taskCustomFieldsRow.PROJ_UID = _projectId;
			taskCustomFieldsRow.MD_PROP_UID = _customField.MD_PROP_UID;
			taskCustomFieldsRow.MD_PROP_ID = _customField.MD_PROP_ID;
			taskCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			_statusingData.TaskCustomFields.AddTaskCustomFieldsRow(taskCustomFieldsRow);
		}
	}

	private void RetriveCustomFieldRows()
	{
		base.CustomFieldRows = (from r in _statusingData.TaskCustomFields.OfType<StatusingDataSet.TaskCustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.TASK_UID == base.ClientId && r.MD_PROP_UID == _customField.MD_PROP_UID
			select r).ToArray();
	}
}
