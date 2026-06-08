using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class TaskCustomFieldValue : ProjectCustomFieldValueBase
{
	public override CustomFieldDataSet.CustomFieldsRow FieldRow => _customField;

	protected override DataColumn NumberColumn => base.ProjectData.TaskCustomFields.NUM_VALUEColumn;

	protected override DataColumn DateColumn => base.ProjectData.TaskCustomFields.DATE_VALUEColumn;

	protected override DataColumn DurationColumn => base.ProjectData.TaskCustomFields.DUR_VALUEColumn;

	protected override DataColumn DurationFormatColumn => base.ProjectData.TaskCustomFields.DUR_FMTColumn;

	protected override DataColumn FlagColumn => base.ProjectData.TaskCustomFields.FLAG_VALUEColumn;

	protected override DataColumn TextColumn => base.ProjectData.TaskCustomFields.TEXT_VALUEColumn;

	protected override DataColumn CodesColumn => base.ProjectData.TaskCustomFields.CODE_VALUEColumn;

	internal TaskCustomFieldValue(Guid taskId, bool isDraft, Guid projectId, ProjectDataSet projectData, CustomFieldDataSet.CustomFieldsRow customField)
		: base(projectId, isDraft, projectData, customField)
	{
		base.ClientId = taskId;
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
			ProjectDataSet.TaskCustomFieldsRow taskCustomFieldsRow = base.ProjectData.TaskCustomFields.NewTaskCustomFieldsRow();
			taskCustomFieldsRow.TASK_UID = base.ClientId;
			taskCustomFieldsRow.PROJ_UID = base.ProjectUid;
			taskCustomFieldsRow.MD_PROP_UID = _customField.MD_PROP_UID;
			taskCustomFieldsRow.MD_PROP_ID = _customField.MD_PROP_ID;
			taskCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			base.ProjectData.TaskCustomFields.AddTaskCustomFieldsRow(taskCustomFieldsRow);
		}
		RetrieveCustomFieldRows();
	}

	private void RetrieveCustomFieldRows()
	{
		base.CustomFieldRows = from r in base.ProjectData.FindTaskCustomFieldRowsByProjAndTaskUids(base.ClientId, base.ProjectUid)
			where r.MD_PROP_UID == _customField.MD_PROP_UID
			select r;
	}
}
