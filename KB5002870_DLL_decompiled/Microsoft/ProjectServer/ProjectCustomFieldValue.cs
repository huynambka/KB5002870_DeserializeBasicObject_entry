using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class ProjectCustomFieldValue : ProjectCustomFieldValueBase
{
	public override CustomFieldDataSet.CustomFieldsRow FieldRow => _customField;

	protected override DataColumn NumberColumn => base.ProjectData.ProjectCustomFields.NUM_VALUEColumn;

	protected override DataColumn DateColumn => base.ProjectData.ProjectCustomFields.DATE_VALUEColumn;

	protected override DataColumn DurationColumn => base.ProjectData.ProjectCustomFields.DUR_VALUEColumn;

	protected override DataColumn DurationFormatColumn => base.ProjectData.ProjectCustomFields.DUR_FMTColumn;

	protected override DataColumn FlagColumn => base.ProjectData.ProjectCustomFields.FLAG_VALUEColumn;

	protected override DataColumn TextColumn => base.ProjectData.ProjectCustomFields.TEXT_VALUEColumn;

	protected override DataColumn CodesColumn => base.ProjectData.ProjectCustomFields.CODE_VALUEColumn;

	internal ProjectCustomFieldValue(bool isDraftProject, Guid projectId, ProjectDataSet projectData, CustomFieldDataSet.CustomFieldsRow customField)
		: base(projectId, isDraftProject, projectData, customField)
	{
		base.ClientId = projectId;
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
			ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = base.ProjectData.ProjectCustomFields.NewProjectCustomFieldsRow();
			projectCustomFieldsRow.PROJ_UID = base.ClientId;
			projectCustomFieldsRow.MD_PROP_UID = _customField.MD_PROP_UID;
			projectCustomFieldsRow.MD_PROP_ID = _customField.MD_PROP_ID;
			projectCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			base.ProjectData.ProjectCustomFields.AddProjectCustomFieldsRow(projectCustomFieldsRow);
		}
		RetrieveCustomFieldRows();
	}

	private void RetrieveCustomFieldRows()
	{
		base.CustomFieldRows = from r in base.ProjectData.ProjectCustomFields.OfType<ProjectDataSet.ProjectCustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.PROJ_UID == base.ClientId && r.MD_PROP_UID == _customField.MD_PROP_UID
			select r;
	}
}
