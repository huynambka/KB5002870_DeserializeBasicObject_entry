using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class RuleFields
{
	private Dictionary<Guid, RuleField> _submittedFieldLookup;

	private Dictionary<Guid, RuleField> _publishedFieldLookup;

	private RuleField[] _fields = new RuleField[128]
	{
		new RuleField("TaskStartVariance", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskMilestone", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskSummary", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskMarked", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskActualStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskActualFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskBaselineStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskBaselineFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskConstraintDate", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskPercentComplete", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskPreleveledStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskPreleveledFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskDeadline", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskBaselineWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskActualWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskRemainingWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskFixedCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskActualCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskRemainingCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskBaselineCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskActualOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskRemainingOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskActualOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskRemainingOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskName", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("TaskPhysicalPercentComplete", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask),
		new RuleField("AssignmentActualFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentActualStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentUnits", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentActualWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentRemainingWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentActualCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentRemainingCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentActualOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentRemainingOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentActualOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentRemainingOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("AssignmentPercentWorkComplete", Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment),
		new RuleField("TaskACWP", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskBCWP", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskBCWS", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskDurationVariance", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskFinishVariance", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskStartVariance", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskOverallocated", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskRegularWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskTotalSlack", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskMilestone", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskCritical", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskSummary", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskMarked", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskEarlyFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskLateStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskStop", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskResume", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskFreeSlack", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskLevelingDelay", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskActualStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskActualFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskConstraintDate", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskPriority", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskPercentComplete", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskPreleveledStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskPreleveledFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskDeadline", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskActualWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskRemainingWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskFixedCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskActualCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskRemainingCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskActualOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskRemainingOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskActualOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskRemainingOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskName", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskPhysicalPercentComplete", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskEarnedValueMethod", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask),
		new RuleField("TaskBaselineWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticTask),
		new RuleField("TaskBaselineStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticTask),
		new RuleField("TaskBaselineFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticTask),
		new RuleField("TaskBaselineCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticTask),
		new RuleField("AssignmentActualFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentActualStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentACWP", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentBCWP", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentBCWS", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentStartVariance", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentFinishVariance", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentDelay", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentLevelingDelay", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentUnits", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentActualWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentRegularWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentRemainingWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentActualCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentRemainingCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentActualOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentRemainingOvertimeWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentActualOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentRemainingOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentOvertimeCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentPercentWorkComplete", Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment),
		new RuleField("AssignmentBaselineStart", Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticAssignment),
		new RuleField("AssignmentBaselineFinish", Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticAssignment),
		new RuleField("AssignmentBaselineWork", Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticAssignment),
		new RuleField("AssignmentBaselineCost", Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticAssignment)
	};

	public RuleField[] Fields => _fields;

	public Dictionary<Guid, RuleField> SubmittedDictionary => _submittedFieldLookup;

	public Dictionary<Guid, RuleField> PublishedDictionary => _publishedFieldLookup;

	public RuleFields(IPlatformContext _context, int lcid, bool buildLookupTable)
	{
		ReadExtendedFieldData(_context, lcid);
		if (!buildLookupTable)
		{
			return;
		}
		_submittedFieldLookup = new Dictionary<Guid, RuleField>();
		_publishedFieldLookup = new Dictionary<Guid, RuleField>();
		RuleField[] fields = _fields;
		for (int i = 0; i < fields.Length; i++)
		{
			RuleField value = fields[i];
			if (value.Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask || value.Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment)
			{
				_submittedFieldLookup.Add(value.UID, value);
			}
			else if (value.Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask || value.Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment || value.Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticTask || value.Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticAssignment)
			{
				_publishedFieldLookup.Add(value.UID, value);
			}
		}
	}

	private static string ReadBaselineFieldsDBName(Guid fieldUid)
	{
		if (fieldUid == ViewFieldUid.TaskBaselineCost)
		{
			return "TB_BASE_COST";
		}
		if (fieldUid == ViewFieldUid.TaskBaselineWork)
		{
			return "TB_BASE_WORK";
		}
		if (fieldUid == ViewFieldUid.TaskBaselineStart)
		{
			return "TB_BASE_START";
		}
		if (fieldUid == ViewFieldUid.TaskBaselineFinish)
		{
			return "TB_BASE_FINISH";
		}
		if (fieldUid == ViewFieldUid.BaselineCost)
		{
			return "AB_BASE_COST";
		}
		if (fieldUid == ViewFieldUid.BaselineWork)
		{
			return "AB_BASE_WORK";
		}
		if (fieldUid == ViewFieldUid.BaselineStart)
		{
			return "AB_BASE_START";
		}
		if (fieldUid == ViewFieldUid.BaselineFinish)
		{
			return "AB_BASE_FINISH";
		}
		return string.Empty;
	}

	private void ReadExtendedFieldData(IPlatformContext context, int lcid)
	{
		DataSet dataSet = null;
		dataSet = ((lcid != 0) ? context.Dal.Operational.Rules.ReadFieldDataLoc(lcid) : context.Dal.Operational.Rules.ReadFieldData());
		using DataView dataView = new DataView(dataSet.Tables[0], null, "WFIELD_NAME_OLEDB", DataViewRowState.CurrentRows);
		for (int i = 0; i < _fields.Length; i++)
		{
			DataRowView[] array = dataView.FindRows(_fields[i].OleDBName);
			DataRowView dataRowView = array[0];
			_fields[i].UID = (Guid)dataRowView["WFIELD_UID"];
			PSDataType pSDataType = (PSDataType)dataRowView["WFIELD_TEXTCONV_TYPE"];
			if (pSDataType == PSDataType.FINISHDATE)
			{
				pSDataType = PSDataType.DATE;
			}
			_fields[i].PSDataType = pSDataType;
			if (_fields[i].Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticTask || _fields[i].Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticAssignment)
			{
				_fields[i].PhysicalName = ReadBaselineFieldsDBName(_fields[i].UID);
			}
			else
			{
				_fields[i].PhysicalName = (string)dataRowView["WFIELD_NAME_SQL"];
			}
			if (lcid != 0)
			{
				if (_fields[i].Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask || _fields[i].Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask || _fields[i].Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticTask)
				{
					_fields[i].DisplayName = PSResourceManager.PSI.GetString("RULES_TASK") + " " + (string)dataRowView["CONV_STRING"];
				}
				else if (_fields[i].Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment || _fields[i].Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment || _fields[i].Source == Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticAssignment)
				{
					_fields[i].DisplayName = PSResourceManager.PSI.GetString("RULES_ASSIGNMENT") + " " + (string)dataRowView["CONV_STRING"];
				}
				else
				{
					_fields[i].DisplayName = (string)dataRowView["CONV_STRING"];
				}
			}
		}
	}
}
