using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class ProjectResourceCustomFieldValue : ProjectCustomFieldValueBase
{
	public override CustomFieldDataSet.CustomFieldsRow FieldRow => _customField;

	protected override DataColumn NumberColumn => base.ProjectData.ProjectResourceCustomFields.NUM_VALUEColumn;

	protected override DataColumn DateColumn => base.ProjectData.ProjectResourceCustomFields.DATE_VALUEColumn;

	protected override DataColumn DurationColumn => base.ProjectData.ProjectResourceCustomFields.DUR_VALUEColumn;

	protected override DataColumn DurationFormatColumn => base.ProjectData.ProjectResourceCustomFields.DUR_FMTColumn;

	protected override DataColumn FlagColumn => base.ProjectData.ProjectResourceCustomFields.FLAG_VALUEColumn;

	protected override DataColumn TextColumn => base.ProjectData.ProjectResourceCustomFields.TEXT_VALUEColumn;

	protected override DataColumn CodesColumn => base.ProjectData.ProjectResourceCustomFields.CODE_VALUEColumn;

	internal ProjectResourceCustomFieldValue(Guid resId, bool isDraft, Guid projectId, ProjectDataSet projectData, CustomFieldDataSet.CustomFieldsRow customField)
		: base(projectId, isDraft, projectData, customField)
	{
		base.ClientId = resId;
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
			ProjectDataSet.ProjectResourceCustomFieldsRow projectResourceCustomFieldsRow = base.ProjectData.ProjectResourceCustomFields.NewProjectResourceCustomFieldsRow();
			projectResourceCustomFieldsRow.RES_UID = base.ClientId;
			projectResourceCustomFieldsRow.PROJ_UID = base.ProjectUid;
			projectResourceCustomFieldsRow.MD_PROP_UID = _customField.MD_PROP_UID;
			projectResourceCustomFieldsRow.MD_PROP_ID = _customField.MD_PROP_ID;
			projectResourceCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			base.ProjectData.ProjectResourceCustomFields.AddProjectResourceCustomFieldsRow(projectResourceCustomFieldsRow);
		}
		RetrieveCustomFieldRows();
	}

	private void RetrieveCustomFieldRows()
	{
		base.CustomFieldRows = from r in base.ProjectData.FindProjResCustomFieldRowsByProjAndResUids(base.ClientId, base.ProjectUid)
			where r.MD_PROP_UID == _customField.MD_PROP_UID
			select r;
	}
}
