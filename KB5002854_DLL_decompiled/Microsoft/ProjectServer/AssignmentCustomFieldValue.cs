using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class AssignmentCustomFieldValue : ProjectCustomFieldValueBase
{
	public override CustomFieldDataSet.CustomFieldsRow FieldRow => _customField;

	protected override DataColumn NumberColumn => base.ProjectData.AssignmentCustomFields.NUM_VALUEColumn;

	protected override DataColumn DateColumn => base.ProjectData.AssignmentCustomFields.DATE_VALUEColumn;

	protected override DataColumn DurationColumn => base.ProjectData.AssignmentCustomFields.DUR_VALUEColumn;

	protected override DataColumn DurationFormatColumn => base.ProjectData.AssignmentCustomFields.DUR_FMTColumn;

	protected override DataColumn FlagColumn => base.ProjectData.AssignmentCustomFields.FLAG_VALUEColumn;

	protected override DataColumn TextColumn => base.ProjectData.AssignmentCustomFields.TEXT_VALUEColumn;

	protected override DataColumn CodesColumn => base.ProjectData.AssignmentCustomFields.CODE_VALUEColumn;

	internal AssignmentCustomFieldValue(Guid assnId, bool isDraft, Guid projectId, ProjectDataSet projectData, CustomFieldDataSet.CustomFieldsRow customField)
		: base(projectId, isDraft, projectData, customField)
	{
		base.ClientId = assnId;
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
			ProjectDataSet.AssignmentCustomFieldsRow assignmentCustomFieldsRow = base.ProjectData.AssignmentCustomFields.NewAssignmentCustomFieldsRow();
			assignmentCustomFieldsRow.ASSN_UID = base.ClientId;
			assignmentCustomFieldsRow.PROJ_UID = base.ProjectUid;
			assignmentCustomFieldsRow.MD_PROP_UID = _customField.MD_PROP_UID_SECONDARY;
			assignmentCustomFieldsRow.MD_PROP_ID = _customField.MD_PROP_ID;
			assignmentCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			base.ProjectData.AssignmentCustomFields.AddAssignmentCustomFieldsRow(assignmentCustomFieldsRow);
		}
		RetrieveCustomFieldRows();
	}

	private void RetrieveCustomFieldRows()
	{
		base.CustomFieldRows = from r in base.ProjectData.FindAssnCustomFieldRowsByProjAndAssnUids(base.ClientId, base.ProjectUid)
			where r.MD_PROP_UID == _customField.MD_PROP_UID_SECONDARY
			select r;
	}
}
