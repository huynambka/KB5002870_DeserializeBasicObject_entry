using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.JScript;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetSEM : Timesheet
{
	private class StatusingChange
	{
		public Guid ProjectUid;

		public Guid ItemUid;

		public int ItemType;

		public int Pid;

		public string Value;

		public string RawXml;
	}

	private List<TimesheetLine> _addedStandardLines = new List<TimesheetLine>();

	private List<StatusingChange> _statusingChanges = new List<StatusingChange>();

	private HashSet<Guid> _savedAssignments = new HashSet<Guid>();

	internal bool SuppressStatusing { get; set; }

	internal TimesheetSEM(TimesheetDataSet tsDs, TimesheetSettings settings, IPlatformContext context, TimeSheet.ViewOptions viewOptions)
		: base(tsDs, settings, context, viewOptions)
	{
		if (context.ResId != base.ResourceUid)
		{
			context.Error.SendTraceTag(19801033u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Setting SuppressStatusing = true for timesheet: {0} because the current resource {1} is not the owner {2} ", base.TimesheetUid, context.ResId, base.ResourceUid);
			SuppressStatusing = true;
		}
	}

	public override List<TimesheetLine> AddNewLines(IEnumerable<TimeSheet.NewTask> newLines)
	{
		_addedStandardLines.Clear();
		List<TimesheetLine> list = base.AddNewLines(newLines);
		list.AddRange(_addedStandardLines);
		return list;
	}

	protected override IEnumerable<TimeSheet.NewTask> GetAutoPopulatedTasks(IEnumerable<Guid> userAddedAssignments)
	{
		return GetNewTasks(userAddedAssignments, GetLineClass(TimesheetConst.const_StandardLineClassGuid), base.Period.Start, "Assignments");
	}

	private void AddAssignmentStandardLine(Guid assignmentUid, Guid taskUid, Guid projectUid, string taskName, string projectName)
	{
		if (!base.AllLines.Any(delegate(TimesheetLine line)
		{
			Guid? assignmentUid2 = line.AssignmentUid;
			Guid guid = assignmentUid;
			return assignmentUid2.HasValue && assignmentUid2.GetValueOrDefault() == guid && line.ProjectUid == projectUid && line.ClassUid == TimesheetConst.const_StandardLineClassGuid;
		}))
		{
			TimesheetLine timesheetLine = AddTimesheetLine(assignmentUid, taskUid, projectUid, TimesheetConst.const_StandardLineClassGuid, TimesheetEnum.ValidationType.Verified, PSUtility.NewSequentialUid(), taskName, projectName, string.Empty);
			AddTaskData(timesheetLine);
			_addedStandardLines.Add(timesheetLine);
		}
	}

	private void ReloadAssignmentActuals()
	{
		ImportActuals(_lines.Values.Select((TimesheetLine line) => line.AssignmentUid.Value).ToSet(), new HashSet<Guid>(), acceptChanges: false);
		_lines.Values.Apply(delegate(TimesheetLine line)
		{
			line.Actuals.Apply(delegate(Actuals actuals)
			{
				actuals.RevertUnchangedData();
			});
		});
	}

	protected override TimesheetLine CreateAssignmentLine(Guid assignmentUid, Guid taskUid, Guid projectUid, Guid lineClassUid, string taskName, string projectName)
	{
		if (lineClassUid != TimesheetConst.const_StandardLineClassGuid)
		{
			AddAssignmentStandardLine(assignmentUid, taskUid, projectUid, taskName, projectName);
		}
		return base.CreateAssignmentLine(assignmentUid, taskUid, projectUid, lineClassUid, taskName, projectName);
	}

	protected override void ScheduleRules(Guid[] managersUids)
	{
		if (managersUids != null && managersUids.Length != 0)
		{
			Guid guid = new Guid("b57a25ca-2525-40fd-88b8-b0db95fb1106");
			if (!SPKillSwitch.IsActivated(guid, "4/13/2017", "Project_RulesCorrelatedByTimesheet"))
			{
				EnqueueManagersRulesForCurrentTimesheet(managersUids);
				return;
			}
			Statusing statusing = new Statusing(base.Context);
			statusing.EnqueueRulesForManagers(managersUids);
		}
	}

	internal void EnqueueManagersRulesForCurrentTimesheet(Guid[] managerUids)
	{
		Rules rules = new Rules(base.Context);
		foreach (Guid guid in managerUids)
		{
			base.Context.Error.SendTraceTag(25036451u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "QueueProcessRulesWithCorrelation for manager: {0}, for timesheet: {1}", guid, base.TimesheetUid);
			rules.QueueProcessRulesWithCorrelation(PSUtility.NewSequentialUid(), guid, base.TimesheetUid);
		}
	}

	protected override bool SubmitLinesInternal(IEnumerable<TimesheetLine> lines, string comment, out Guid[] statusManagerList)
	{
		Dictionary<Guid, Guid> dictionary = null;
		List<TimesheetLine> list = null;
		IEnumerable<TimesheetLine> enumerable = lines.Where((TimesheetLine line) => line.IsRegularAssignmentLine);
		if (enumerable != null && enumerable.Count() > 0)
		{
			list = enumerable.Where((TimesheetLine line) => line.ApprovalStatus == TimesheetEnum.LineStatus.Pending).ToList();
			Guid guid = new Guid("02b501e2-c0c9-4921-9cd9-d71779fd1426");
			DataTable dataTable = new DataTable();
			if (!SPKillSwitch.IsActivated(guid, "11/14/2017", "ProjectServer_SwitchToGroupIdMigrationStateReader") && TimesheetReadTransactionsByStateDatabaseUpgrade.IsInstalled(base.Context.Dal))
			{
				IEnumerable<Guid?> source = enumerable.Select((TimesheetLine line) => line.AssignmentTransUid).Distinct();
				DataSet dataSet = base.Context.Dal.Operational.Statusing.ReadTransactionsState((from transUid in source
					where transUid.HasValue
					select transUid.Value).ToSet(), new HashSet<int> { 0 });
				dataTable = dataSet.Tables[0];
			}
			else
			{
				IEnumerable<Guid?> source2 = enumerable.Select((TimesheetLine line) => line.AssignmentUid).Distinct();
				StatusTransactionDataSet statusTransactionDataSet = base.Context.Dal.Operational.Statusing.ReadTransactionsByAssnUids((from assnUid in source2
					where assnUid.HasValue
					select assnUid.Value).ToSet(), new List<int> { 0 });
				dataTable = statusTransactionDataSet.StatusTransactions;
			}
			if (dataTable.Rows.Count > 0)
			{
				IEnumerable<TimesheetLine> enumerable2 = from line in enumerable
					join tran in dataTable.AsEnumerable() on line.AssignmentTransUid equals tran.Field<Guid>("ASSN_TRANS_UID")
					select line;
				if (enumerable2 != null && enumerable2.Count() > 0)
				{
					foreach (TimesheetLine newLine in enumerable2)
					{
						List<TimesheetLine> source3 = list;
						Func<TimesheetLine, bool> predicate = (TimesheetLine line) => line.LineUid == newLine.LineUid;
						if (!source3.Any(predicate))
						{
							newLine.ApprovalStatus = TimesheetEnum.LineStatus.Pending;
							list.Add(newLine);
						}
					}
				}
			}
			if (list != null && list.Count() > 0)
			{
				Statusing statusing = new Statusing(base.Context);
				base.Context.Error.SendTraceTag(19801034u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Submitting timesheet {0} with assignments {1} for status update", base.TimesheetUid, PSDBUtility.GuidArrayToCommaDelimitedString(list.Select((TimesheetLine line) => line.AssignmentUid.Value).ToArray()));
				dictionary = statusing.SubmitStatusInternal(base.Context.ResId, list.Select((TimesheetLine line) => line.AssignmentUid.Value).ToSet().ToArray(), comment);
				HashSet<Guid> submittedUids = new HashSet<Guid>(dictionary.Keys);
				list.Apply(delegate(TimesheetLine line)
				{
					base.Context.Error.SendTraceTag(19801035u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Marking timesheet line: {0} as approved because there was no transaction for assignment: {1}", line.LineUid, line.AssignmentUid);
					line.ApprovalStatus = ((!submittedUids.Contains(line.AssignmentUid.Value)) ? TimesheetEnum.LineStatus.Approved : line.ApprovalStatus);
				});
			}
		}
		bool result = base.SubmitLinesInternal(lines, comment, out statusManagerList);
		if (dictionary != null)
		{
			statusManagerList = dictionary.Values.Select((Guid t) => t).Distinct().ToArray();
		}
		return result;
	}

	protected override void UpdateRegularLineStatus(TimesheetLine line)
	{
		AssignmentData assignmentData = FindAssignment(line.AssignmentUid.Value);
		if (assignmentData != null && line.State != DataRowState.Added)
		{
			if (assignmentData.SendUpdateNeeded || (line.ApprovalStatus == TimesheetEnum.LineStatus.Pending && line.State == DataRowState.Modified && line.ApprovalStatus != line.OriginalValues.ApprovalStatus))
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.Pending;
			}
			else if (assignmentData.ApprovalStatus == TaskManagement.StatusApprovalType.Rejected || assignmentData.RejectedByManager)
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.Rejected;
			}
			else if (assignmentData.ApprovalStatus == TaskManagement.StatusApprovalType.Accepted)
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.Approved;
			}
			else if (assignmentData.Submitted)
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.PendingApproval;
			}
			else
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.Approved;
			}
			base.Context.Error.SendTraceTag(19801036u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Timesheet line {0} marked as {1}", line.LineUid, line.ApprovalStatus.ToString());
		}
	}

	protected override void SaveInternal()
	{
		if (!SuppressStatusing)
		{
			string text = GenerateChangeXml();
			if (!string.IsNullOrEmpty(text))
			{
				Statusing statusing = new Statusing(base.Context);
				base.Context.Error.SendTraceTag(19801037u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Calling  UpdateStatus with changes made in timesheet: {0}", base.TimesheetUid);
				statusing.UpdateStatus(text);
				UpdateAssignmentTransInTimeSheetLines(base.Context);
				if (base.Context.Error.HasErrors)
				{
					throw new InvalidOperationException("Could not update statusing");
				}
				IEnumerable<Guid> removedAssignmentUids = base.RemovedAssignmentUids;
				if (removedAssignmentUids.Any())
				{
					statusing.SubmitStatus(removedAssignmentUids.ToArray(), string.Empty);
					if (base.Context.Error.HasErrors)
					{
						throw new InvalidOperationException("Could not submit status updates");
					}
				}
				ReloadAssignmentActuals();
			}
		}
		base.SaveInternal();
		_statusingChanges.Clear();
		_savedAssignments.Clear();
	}

	public override void ApplyChanges(TimesheetDataSet changes)
	{
		changes.StatusingChangeLog.OfType<TimesheetDataSet.StatusingChangeLogRow>().Apply(delegate(TimesheetDataSet.StatusingChangeLogRow row)
		{
			if ((long)row.PID != 251658250 && (long)row.PID != 251658251)
			{
				_statusingChanges.Add(new StatusingChange
				{
					ProjectUid = row.PROJ_UID,
					ItemUid = row.ENTITY_UID,
					ItemType = row.ENTITY_TYPE,
					Pid = row.PID,
					Value = row.VALUE
				});
			}
		});
		base.ApplyChanges(changes);
	}

	protected override bool ApplyPropertyUpdate(PropUpdate propUpdate, Dictionary<string, DateTime> tpColumns)
	{
		if (!base.ApplyPropertyUpdate(propUpdate, tpColumns))
		{
			ProcessStatusingChange(propUpdate);
		}
		return true;
	}

	private void ProcessStatusingChange(PropUpdate propUpdate)
	{
		Guid lineUid = (Guid)((Update)propUpdate).RecordKey;
		TimesheetLine lineByUid = GetLineByUid(lineUid);
		if (lineByUid != null && TimeSheet.StatusingField.TryGetValue(propUpdate.FieldKey, out var field))
		{
			string s = (propUpdate.NewProp.HasLocalizedValue ? propUpdate.NewProp.LocalizedValue : ((propUpdate.NewProp.DataValue != null) ? propUpdate.NewProp.DataValue.ToString() : string.Empty));
			string text = ((propUpdate.NewProp.DataValue != null) ? propUpdate.NewProp.DataValue.ToString() : base.TextConverter.Parse(field.ConversionType, s).ToString());
			if (propUpdate.FieldKey.Equals("WASSN_COMMENTS"))
			{
				text = GlobalObject.unescape(text);
			}
			if (field.Type == 3)
			{
				_statusingChanges.Add(new StatusingChange
				{
					ProjectUid = lineByUid.ProjectUid,
					ItemUid = lineByUid.AssignmentUid.Value,
					ItemType = 3,
					Pid = (int)field.Pid,
					Value = text
				});
			}
			else if (field.Type == 1)
			{
				_statusingChanges.Add(new StatusingChange
				{
					ProjectUid = lineByUid.ProjectUid,
					ItemUid = lineByUid.TaskUid.Value,
					ItemType = 1,
					Pid = (int)field.Pid,
					Value = text
				});
			}
		}
	}

	private string GenerateChangeXml()
	{
		_statusingChanges.AddRange(GenerateRemovedChanges());
		_statusingChanges.AddRange(GenerateCustomFieldsChanges());
		_statusingChanges.AddRange(GenerateActualsChanges());
		if (!_statusingChanges.Any())
		{
			return string.Empty;
		}
		StringBuilder xmlBuilder = new StringBuilder();
		Guid lastProject = Guid.Empty;
		xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Changes>");
		(from change in _statusingChanges
			group change by new { change.ProjectUid, change.ItemUid, change.ItemType }).Apply(changeGroup =>
		{
			if (changeGroup.Key.ProjectUid != lastProject)
			{
				if (lastProject != Guid.Empty)
				{
					xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, "</Proj>", new object[1] { lastProject });
				}
				lastProject = changeGroup.Key.ProjectUid;
				xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Proj ID=\"{0}\">", new object[1] { lastProject });
			}
			BuildInnerXml(xmlBuilder, changeGroup, (changeGroup.Key.ItemType == 3) ? "Assn" : "Task", changeGroup.Key.ItemUid);
		});
		xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, "</Proj>");
		xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, "</Changes>");
		return xmlBuilder.ToString();
	}

	private void BuildInnerXml(StringBuilder xmlBuilder, IEnumerable<StatusingChange> changes, string tag, Guid id)
	{
		string changeFormat = "<Change PID=\"{0}\"><![CDATA[{1}]]></Change>";
		xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, "<{0} ID=\"{1}\">", new object[2] { tag, id });
		xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Change PID=\"{0}\">{1}</Change>", new object[2] { 251658286u, true });
		xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Change PID=\"{0}\">{1}</Change>", new object[2] { 251658289u, false });
		changes.Apply(delegate(StatusingChange change)
		{
			if (string.IsNullOrEmpty(change.RawXml))
			{
				xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, changeFormat, new object[2] { change.Pid, change.Value });
			}
			else
			{
				xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, change.RawXml);
			}
		});
		xmlBuilder.AppendFormat(CultureInfo.InvariantCulture, "</{0}>", new object[1] { tag });
	}

	private IEnumerable<StatusingChange> GenerateRemovedChanges()
	{
		return from line in base.RemovedAssignmentLines
			where !line.ReadOnly
			select new StatusingChange
			{
				ProjectUid = line.ProjectUid,
				ItemUid = line.AssignmentUid.Value,
				ItemType = 3,
				RawXml = string.Format(CultureInfo.InvariantCulture, "<Change PID=\"{0}\"><![CDATA[true]]></Change><Change PID=\"{1}\"><![CDATA[true]]></Change>", new object[2] { 251658286u, 251658293u })
			};
	}

	private IEnumerable<StatusingChange> GenerateCustomFieldsChanges()
	{
		List<StatusingChange> changes = new List<StatusingChange>();
		string lookupTableChange = "<LookupTableCustomFieldChange CustomFieldType=\"{0}\" CustomFieldGuid=\"{1}\" IsMultiValued=\"{2}\" CustomFieldName=\"{3}\" ><LookupTableValue Guid=\"{4}\"><![CDATA[{5}]]></LookupTableValue></LookupTableCustomFieldChange>";
		string simpleCFChange = "<SimpleCustomFieldChange CustomFieldType=\"{0}\" CustomFieldGuid=\"{1}\" CustomFieldName=\"{2}\" ><![CDATA[{3}]]></SimpleCustomFieldChange>";
		Statusing statusingObj = new Statusing(base.Context);
		Dictionary<Guid, object> entAssnCustomFields = null;
		_lines.Values.Where((TimesheetLine line) => line.IsStandardLine).Apply(delegate(TimesheetLine line)
		{
			line.CustomFields.Where((TimesheetCustomField customField) => customField.State == DataRowState.Modified || (customField.State == DataRowState.Added && customField.UpdatedByUser)).Apply(delegate(TimesheetCustomField customField)
			{
				DataRow customFieldDefinition = GetCustomFieldDefinition(customField.MdPropUid);
				if (customFieldDefinition != null && statusingObj.IsAssignmentCustomField(customField.MdPropUid, ref entAssnCustomFields))
				{
					string customFieldTypeName = GetCustomFieldTypeName(customField);
					Guid guid = customFieldDefinition.Field<Guid>("MD_PROP_UID_SECONDARY");
					string text = customFieldDefinition.Field<string>("MD_PROP_NAME");
					string customFieldValueToString = GetCustomFieldValueToString(customField);
					string text2 = string.Empty;
					if (!customFieldDefinition.Field<Guid?>("MD_LOOKUP_TABLE_UID").HasValue)
					{
						text2 = string.Format(CultureInfo.InvariantCulture, simpleCFChange, customFieldTypeName, guid, text, customFieldValueToString);
					}
					else
					{
						Guid? guid2 = customField.Field<Guid?>("CODE_VALUE");
						if (guid2.HasValue)
						{
							string text3 = ((!customFieldDefinition.IsNull("MD_PROP_MAX_VALUES") && customFieldDefinition.Field<int>("MD_PROP_MAX_VALUES") > 1) ? "1" : "0");
							text2 = string.Format(CultureInfo.InvariantCulture, lookupTableChange, customFieldTypeName, guid, text3, text, guid2.Value, customFieldValueToString);
						}
					}
					if (!string.IsNullOrEmpty(text2))
					{
						changes.Add(new StatusingChange
						{
							ProjectUid = line.ProjectUid,
							ItemUid = line.AssignmentUid.Value,
							ItemType = 3,
							RawXml = text2
						});
					}
				}
			});
		});
		return changes;
	}

	private IEnumerable<StatusingChange> GenerateActualsChanges()
	{
		List<StatusingChange> changes = new List<StatusingChange>();
		string formatString = "<PeriodChange PID=\"{0}\" Start=\"{4}\" End=\"{5}\">0</PeriodChange><PeriodChange PID=\"{1}\" Start=\"{4}\" End=\"{5}\"><![CDATA[{2}]]></PeriodChange><PeriodChange PID=\"{0}\" Start=\"{4}\" End=\"{5}\"><![CDATA[{3}]]></PeriodChange><PeriodChange PID=\"{0}\" Start=\"{4}\" End=\"{5}\">0</PeriodChange><PeriodChange PID=\"{1}\" Start=\"{4}\" End=\"{5}\"><![CDATA[{2}]]></PeriodChange><PeriodChange PID=\"{0}\" Start=\"{4}\" End=\"{5}\"><![CDATA[{3}]]></PeriodChange>";
		string manualTaskFormatString = "<PeriodChange PID=\"{0}\" Start=\"{1}\" End=\"{2}\"><![CDATA[{3}]]></PeriodChange>";
		Dictionary<Tuple<Guid, DateTime>, SummedActuals> assignmentChangedActuals = GetAssignmentChangedActuals();
		assignmentChangedActuals.Apply(delegate(KeyValuePair<Tuple<Guid, DateTime>, SummedActuals> row)
		{
			string text = base.TextConverter.Date.ToString(row.Key.Item2, DateFormatType.Sortable);
			string text2 = base.TextConverter.Date.ToString(row.Value.FinishDate, DateFormatType.Sortable);
			string empty = string.Empty;
			empty = ((!row.Value.IsManualTask) ? string.Format(CultureInfo.InvariantCulture, formatString, 251658251u, 251658250u, row.Value.ActualValue, row.Value.OvertimeValue, text, text2) : string.Format(CultureInfo.InvariantCulture, manualTaskFormatString, 251658250u, text, text2, row.Value.ActualValue));
			changes.Add(new StatusingChange
			{
				ProjectUid = row.Value.ProjectUid,
				ItemUid = row.Key.Item1,
				ItemType = 3,
				RawXml = empty
			});
		});
		return changes;
	}

	private static string GetCustomFieldTypeName(TimesheetCustomField customField)
	{
		return (CustomField.Type)customField.Field<byte>("FIELD_TYPE_ENUM") switch
		{
			CustomField.Type.TEXT => "Text", 
			CustomField.Type.NUMBER => "Number", 
			CustomField.Type.COST => "Cost", 
			CustomField.Type.DURATION => "Duration", 
			CustomField.Type.DATE => "Date", 
			CustomField.Type.FINISHDATE => "FinishDate", 
			CustomField.Type.FLAG => "Flag", 
			_ => null, 
		};
	}

	private static string GetCustomFieldValueToString(TimesheetCustomField customField)
	{
		CustomField.Type type = (CustomField.Type)customField.Field<byte>("FIELD_TYPE_ENUM");
		object obj = null;
		switch (type)
		{
		case CustomField.Type.TEXT:
			obj = customField.Field<object>("TEXT_VALUE");
			break;
		case CustomField.Type.NUMBER:
			obj = customField.Field<object>("NUM_VALUE");
			break;
		case CustomField.Type.COST:
			obj = customField.Field<object>("NUM_VALUE");
			break;
		case CustomField.Type.DURATION:
			obj = customField.Field<object>("DUR_VALUE");
			break;
		case CustomField.Type.DATE:
		case CustomField.Type.FINISHDATE:
			obj = customField.Field<object>("DATE_VALUE");
			break;
		case CustomField.Type.FLAG:
			obj = customField.Field<object>("FLAG_VALUE");
			break;
		}
		if (obj == null)
		{
			return string.Empty;
		}
		return obj.ToString();
	}

	private Dictionary<Tuple<Guid, DateTime>, SummedActuals> GetAssignmentChangedActuals()
	{
		bool importAllLineClasses = base.Settings.AdminSettings.ImportAllLineClasses;
		Dictionary<Tuple<Guid, DateTime>, SummedActuals> dictionary = new Dictionary<Tuple<Guid, DateTime>, SummedActuals>();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		HashSet<Tuple<Guid, DateTime>> hashSet2 = new HashSet<Tuple<Guid, DateTime>>();
		IEnumerable<TimesheetLineData> enumerable = _lines.Values.Except(base.RejectedAssignmentLines);
		foreach (TimesheetLine item3 in enumerable)
		{
			if (!item3.AssignmentUid.HasValue)
			{
				continue;
			}
			foreach (Actuals actual in item3.Actuals)
			{
				if (actual.State == DataRowState.Added || actual.State == DataRowState.Modified)
				{
					hashSet.Add(item3.AssignmentUid.Value);
					Tuple<Guid, DateTime> item = new Tuple<Guid, DateTime>(item3.AssignmentUid.Value, actual.StartDate);
					hashSet2.Add(item);
				}
			}
		}
		foreach (TimesheetLine item4 in enumerable)
		{
			if (!item4.AssignmentUid.HasValue || !hashSet.Contains(item4.AssignmentUid.Value) || (!item4.IsStandardLine && (!importAllLineClasses || item4.ValidationType != TimesheetEnum.ValidationType.Verified)))
			{
				continue;
			}
			foreach (Actuals actual2 in item4.Actuals)
			{
				Tuple<Guid, DateTime> item2 = new Tuple<Guid, DateTime>(item4.AssignmentUid.Value, actual2.StartDate);
				if (!hashSet2.Contains(item2))
				{
					continue;
				}
				Tuple<Guid, DateTime> key = new Tuple<Guid, DateTime>(item4.AssignmentUid.Value, actual2.StartDate);
				if (!dictionary.TryGetValue(key, out var value))
				{
					SummedActuals summedActuals = new SummedActuals();
					summedActuals.ProjectUid = item4.ProjectUid;
					summedActuals.FinishDate = actual2.FinishDate;
					value = summedActuals;
					TaskData taskData = FindTask(item4.TaskUid.Value);
					if (taskData != null)
					{
						value.IsManualTask = taskData.TaskIsManual;
					}
					dictionary[key] = value;
					_savedAssignments.Add(item4.AssignmentUid.Value);
				}
				value.ActualValue += actual2.ActualWork + actual2.NonbillableWork;
				value.OvertimeValue += actual2.OvertimeWork + actual2.NonbillableOvertimeWork;
			}
		}
		return dictionary;
	}

	private void ImportActuals(ISet<Guid> uniqueAssignments, ISet<Guid> userImported, bool acceptChanges)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet::ImportActuals");
		try
		{
			Dictionary<Guid, TimesheetLine> dictionary = _lines.Values.Where((TimesheetLine line) => uniqueAssignments.Contains(line.AssignmentUid.Value) && line.IsStandardLine && !line.ReadOnly).ToDictionary((TimesheetLine line) => line.AssignmentUid.Value);
			using (BatchedDataEditScope.CreateEditScope(this))
			{
				Statusing statusing = new Statusing(base.Context);
				Dictionary<Guid, IEnumerable<Guid>> projAssignments = (from line in dictionary.Values
					group line by line.ProjectUid).ToDictionary((IGrouping<Guid, TimesheetLine> projGroup) => projGroup.Key, (IGrouping<Guid, TimesheetLine> projGroup) => projGroup.Select((TimesheetLine line) => line.AssignmentUid.Value));
				StatusingTimephasedActualsDataSet timephasedActuals = statusing.ReadStatusTimephasedDataForTimesheet(projAssignments, base.Period.Start, base.Period.Finish, (long)TimeSpan.FromDays(1.0).TotalMinutes);
				ImportActualsFromDataSet(dictionary, userImported, acceptChanges, timephasedActuals);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
