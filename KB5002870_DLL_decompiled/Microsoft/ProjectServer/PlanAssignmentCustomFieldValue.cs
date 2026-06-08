using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class PlanAssignmentCustomFieldValue : CustomFieldValueBase
{
	private Guid _planId;

	private ResourcePlanDataSet _planData;

	public override CustomFieldDataSet.CustomFieldsRow FieldRow => _customField;

	protected override DataColumn NumberColumn => _planData.PlanAssignmentCustomFields.NUM_VALUEColumn;

	protected override DataColumn DateColumn => _planData.PlanAssignmentCustomFields.DATE_VALUEColumn;

	protected override DataColumn DurationColumn => _planData.PlanAssignmentCustomFields.DUR_VALUEColumn;

	protected override DataColumn DurationFormatColumn => _planData.PlanAssignmentCustomFields.DUR_FMTColumn;

	protected override DataColumn FlagColumn => _planData.PlanAssignmentCustomFields.FLAG_VALUEColumn;

	protected override DataColumn TextColumn => _planData.PlanAssignmentCustomFields.TEXT_VALUEColumn;

	protected override DataColumn CodesColumn => _planData.PlanAssignmentCustomFields.CODE_VALUEColumn;

	internal PlanAssignmentCustomFieldValue(Guid assnId, Guid planId, ResourcePlanDataSet planData, CustomFieldDataSet.CustomFieldsRow customField)
		: base(customField)
	{
		base.ClientId = assnId;
		_planId = planId;
		_planData = planData;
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
			ResourcePlanDataSet.PlanAssignmentCustomFieldsRow planAssignmentCustomFieldsRow = _planData.PlanAssignmentCustomFields.NewPlanAssignmentCustomFieldsRow();
			planAssignmentCustomFieldsRow.ASSN_UID = base.ClientId;
			planAssignmentCustomFieldsRow.PROJ_UID = _planId;
			planAssignmentCustomFieldsRow.MD_PROP_UID = _customField.MD_PROP_UID_SECONDARY;
			planAssignmentCustomFieldsRow.MD_PROP_ID = _customField.MD_PROP_ID_SECONDARY;
			planAssignmentCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			_planData.PlanAssignmentCustomFields.AddPlanAssignmentCustomFieldsRow(planAssignmentCustomFieldsRow);
		}
		RetrieveCustomFieldRows();
	}

	private void RetrieveCustomFieldRows()
	{
		base.CustomFieldRows = from r in _planData.PlanAssignmentCustomFields.OfType<ResourcePlanDataSet.PlanAssignmentCustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.ASSN_UID == base.ClientId && r.PROJ_UID == _planId && r.MD_PROP_UID == _customField.MD_PROP_UID_SECONDARY
			select r;
	}
}
