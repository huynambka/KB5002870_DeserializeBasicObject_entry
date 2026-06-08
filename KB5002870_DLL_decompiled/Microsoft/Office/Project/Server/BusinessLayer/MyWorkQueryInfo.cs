using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class MyWorkQueryInfo : FilterDalQueryInfo
{
	private Statusing _statusingBO;

	private byte _pane;

	private int _durationType;

	private int _workType;

	private int _dateFormat;

	private Dictionary<Guid, TextConverter> txtConvs = new Dictionary<Guid, TextConverter>();

	private int nNearFuturePeriods;

	private IDictionary<ImportantColumn, string> _importantColumnMap;

	private DateTime _earliestDate = DateTime.MaxValue;

	private DateTime _latestDate = DateTime.MinValue;

	private TimeSpan _utcOffset;

	private string serverCurrency = string.Empty;

	private static List<FieldDataElement> _requiredStatusingFields = BuildRequiredFields();

	public static readonly MyWorkQueryInfoMissingFields _missingFields = new MyWorkQueryInfoMissingFields();

	public override string Name => FilterDal.MyWorkViewQuery.ViewName;

	public override IDictionary<ImportantColumn, string> ImportantColumnNames
	{
		get
		{
			if (_importantColumnMap == null)
			{
				_importantColumnMap = new ConcurrentDictionary<ImportantColumn, string>(new KeyValuePair<ImportantColumn, string>[4]
				{
					new KeyValuePair<ImportantColumn, string>(ImportantColumn.Key, "ASSN_UID"),
					new KeyValuePair<ImportantColumn, string>(ImportantColumn.OutlineText, "TASK_NAME"),
					new KeyValuePair<ImportantColumn, string>(ImportantColumn.Start, "ASSN_START_DATE"),
					new KeyValuePair<ImportantColumn, string>(ImportantColumn.Finish, "ASSN_FINISH_DATE")
				});
			}
			return _importantColumnMap;
		}
	}

	public override bool HierarchyEnabled => false;

	public override bool GanttEnabled => _pane == 1;

	public override GanttSourceType GanttSource => GanttSourceType.Assignment;

	public override bool LinksEnabled => false;

	public override bool UseSecondaryCustomFieldUid => true;

	public override bool EditingEnabled => true;

	public override bool CustomFieldEditingEnabled => true;

	public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "ASSN_START_DATE" });

	public override string CustomFieldTableName => FilterDal.AssignmentCustomFieldsViewQuery.ViewName;

	public override bool AllowTimeInDatePicker => false;

	public override bool IncludeSummaryValuesInGroupRollup => true;

	public override string CostCustomFieldCurrency => ServerCurrency;

	private string ServerCurrency
	{
		get
		{
			if (string.IsNullOrEmpty(serverCurrency))
			{
				serverCurrency = new Admin(base.Context).GetServerCurrency();
			}
			return serverCurrency;
		}
	}

	protected override FilterDal.JoinClause[] Joins => null;

	protected override Dictionary<string, string> TableNamesMap => null;

	protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[2]
	{
		FilterDal.MyWorkViewQuery.CreateInstance(base.Store, base.Context.Dal),
		FilterDal.AssignmentCustomFieldsViewQuery.CreateInstance(base.Store, useSavedStore: true, base.Context.Dal)
	};

	public override string SQLName => "MSP_ASSIGNMENTS_SAVED";

	protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.MYWORK;

	public override IList<FieldDataElement> RequiredFields => _requiredStatusingFields;

	public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

	protected override Guid? FilterCategoryPermission => null;

	protected override IEnumerable<Guid> FilterObjects => null;

	internal Dictionary<Guid, Dictionary<Guid, bool>> ReadOnlyCustomFields { get; set; }

	internal Dictionary<Guid, string> MaterialResourceUnits { get; set; }

	protected override IEnumerable<FieldDataElement> BuildFields()
	{
		return base.BuildFields().Concat(new FieldDataElement[2]
		{
			new FieldDataElement(Name, "TemporalGroup", sendLocalized: true, ConversionType.Number),
			new FieldDataElement(Name, "AttachmentIndicator", sendLocalized: false, ConversionType.String)
		});
	}

	public override DateTime[] GetEarliestAndLatestDates()
	{
		return new DateTime[2] { _earliestDate, _latestDate };
	}

	public MyWorkQueryInfo(IPlatformContext context, Statusing bo, Filter filter, byte pane, int durationType, int workType, int dateFormat, int numberOfFeaturePeriods, TimeSpan utcOffset)
		: base(context, filter)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		_statusingBO = bo;
		_pane = pane;
		_durationType = durationType;
		_workType = workType;
		_dateFormat = dateFormat;
		nNearFuturePeriods = numberOfFeaturePeriods;
		base.CustomValueLocalizers["TemporalGroup"] = new ValueLocalizer(GetTemporalGroupLabel);
		_utcOffset = utcOffset;
	}

	private string GetTemporalGroupLabel(DataRow row, object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (value.Equals((byte)0))
		{
			return PSResourceManager.PSI.GetString("MYTASKS_TEMPORALGROUPLABEL_CURRENT");
		}
		if (value.Equals((byte)1))
		{
			return string.Format(base.Context.LocaleCulture, PSResourceManager.PSI.GetString("MYTASKS_TEMPORALGROUPLABEL_NEXT"), new object[1] { nNearFuturePeriods });
		}
		if (value.Equals((byte)2))
		{
			return PSResourceManager.PSI.GetString("MYTASKS_TEMPORALGROUPLABEL_FUTURE");
		}
		if (value.Equals((byte)3))
		{
			return PSResourceManager.PSI.GetString("MYTASKS_TEMPORALGROUPLABEL_COMPLETED");
		}
		return string.Empty;
	}

	public override CustomFieldDataSet LoadLocalCustomFieldDefinitions()
	{
		return new CustomFieldDataSet();
	}

	public override TextConverter GetTextConvForRecord(DataRow row)
	{
		Guid guid = ((!row.IsNull("PROJ_UID")) ? ((Guid)row["PROJ_UID"]) : Guid.Empty);
		TextConverter textConverter;
		if (!txtConvs.ContainsKey(guid))
		{
			txtConvs.Add(guid, textConverter = new TextConverter(base.Context));
			string text = row.Field<string>("PROJ_OPT_CURRENCY_CODE");
			if (string.IsNullOrEmpty(text))
			{
				text = ServerCurrency;
			}
			textConverter.SetCurrency(text);
			textConverter.Cost.MultiplierEnabled = false;
			textConverter.Configuration.UtcOffsetTicks = _utcOffset.Ticks;
			if (_workType >= 0 && _workType <= 7)
			{
				textConverter.Work.DefaultFormat = (WorkFormatType)_workType;
			}
			if (_durationType == 1 || _durationType == 3 || _durationType == 5 || _durationType == 7 || _durationType == 9 || _durationType == 11 || _durationType == 15)
			{
				textConverter.Duration.DefaultFormat = (DurationFormatType)_durationType;
			}
			if (_dateFormat >= 1 && _dateFormat <= 8)
			{
				textConverter.Date.DefaultFormat = (DateFormatType)_dateFormat;
			}
			if (guid == Guid.Empty)
			{
				DataSet enterpriseProjetCalendarOptions = base.Context.Dal.Operational.Project.GetEnterpriseProjetCalendarOptions();
				row = enterpriseProjetCalendarOptions.Tables[0].Rows[0];
			}
			int? num2;
			int? num = (num2 = row.Field<int?>("PROJ_OPT_MINUTES_PER_DAY"));
			if (num.HasValue)
			{
				textConverter.MinutesPerDay = num2.Value;
			}
			int? num3 = (num2 = row.Field<int?>("PROJ_OPT_MINUTES_PER_WEEK"));
			if (num3.HasValue)
			{
				textConverter.MinutesPerWeek = num2.Value;
			}
			int? num4 = (num2 = row.GetValue<int?>("PROJ_OPT_DAYS_PER_MONTH"));
			if (num4.HasValue)
			{
				textConverter.DaysPerMonth = num2.Value;
			}
		}
		else
		{
			textConverter = txtConvs[guid];
		}
		return textConverter;
	}

	public override ConversionType GetConversionType(string fieldName)
	{
		ConversionType? conversionType = ConversionTypeManager.GetConversionType(base.Context, fieldName, ViewType);
		if (!conversionType.HasValue)
		{
			return ConversionType.String;
		}
		return conversionType.Value;
	}

	public override CustomFieldDefinitionCollection LoadCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
	{
		return new CustomFieldUtility(base.Context, base.Store).LoadCustomFieldDefinitionsForProjects(base.ProjectUids, mdPropUids);
	}

	private static List<FieldDataElement> BuildRequiredFields()
	{
		List<FieldDataElement> list = new List<FieldDataElement>();
		list.Add(new FieldDataElement("Assignment", "PROJ_UID", sendLocalized: false, ConversionType.Guid));
		list.Add(new FieldDataElement("Assignment", "TASK_UID", sendLocalized: false, ConversionType.Guid));
		list.Add(new FieldDataElement("Assignment", "ASSN_UID", sendLocalized: false, ConversionType.Guid));
		list.Add(new FieldDataElement("Assignment", "TASK_NAME", sendLocalized: true, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "PROJ_NAME", sendLocalized: true, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "WASSN_IS_NEW_ASSN", sendLocalized: false, ConversionType.YesNo));
		list.Add(new FieldDataElement("Assignment", "ASSN_ACT_WORK", sendLocalized: true, ConversionType.Work));
		list.Add(new FieldDataElement("Assignment", "ASSN_START_DATE", sendLocalized: true, ConversionType.StartDate));
		list.Add(new FieldDataElement("Assignment", "ASSN_FINISH_DATE", sendLocalized: true, ConversionType.FinishDate));
		list.Add(new FieldDataElement("Assignment", "WASSN_REMOVED_BY_RES", sendLocalized: false, ConversionType.YesNo));
		list.Add(new FieldDataElement("Assignment", "ASSN_RESPONSE_PENDING", sendLocalized: false, ConversionType.YesNo));
		list.Add(new FieldDataElement("Assignment", "WASSN_MGR_UPDATED", sendLocalized: false, ConversionType.YesNo));
		list.Add(new FieldDataElement("Assignment", "WASSN_ACTUALS_PENDING", sendLocalized: false, ConversionType.Number));
		list.Add(new FieldDataElement("Assignment", "WASSN_SEND_UPDATE_NEEDED", sendLocalized: false, ConversionType.YesNo));
		list.Add(new FieldDataElement("Assignment", "ASSN_PCT_WORK_COMPLETE", sendLocalized: false, ConversionType.Percent));
		list.Add(new FieldDataElement("Assignment", "WASSN_LOCKDOWN_BY_MANAGER", sendLocalized: false, ConversionType.YesNo));
		list.Add(new FieldDataElement("Assignment", "WASSN_DELETED_IN_PROJ", sendLocalized: false, ConversionType.YesNo));
		list.Add(new FieldDataElement("Assignment", "WASSN_COMMENTS", sendLocalized: false, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "RES_NAME", sendLocalized: true, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "TASK_IS_MILESTONE", sendLocalized: true, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "WASSN_UPDATE_TRACKING_MODE", sendLocalized: true, ConversionType.Number));
		list.Add(new FieldDataElement("Assignment", "TASK_NOTES", sendLocalized: false, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "TASK_IS_MANUAL", sendLocalized: false, ConversionType.TaskMode));
		list.Add(new FieldDataElement("Assignment", "TASK_HIERARCHY", sendLocalized: true, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "TASK_DUR_TXT", sendLocalized: false, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "TASK_FINISH_TXT", sendLocalized: false, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "TASK_START_TXT", sendLocalized: false, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "TASK_IS_SUMMARY", sendLocalized: false, ConversionType.YesNo));
		list.Add(new FieldDataElement("Assignment", "AssignmentProcessStatus", sendLocalized: true, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "PROJ_OPT_MINUTES_PER_DAY", sendLocalized: true, ConversionType.Long));
		list.Add(new FieldDataElement("Assignment", "PROJ_OPT_MINUTES_PER_WEEK", sendLocalized: true, ConversionType.Long));
		list.Add(new FieldDataElement("Assignment", "PROJ_OPT_DAYS_PER_MONTH", sendLocalized: true, ConversionType.Long));
		list.Add(new FieldDataElement("Assignment", "PROJ_OPT_CURRENCY_CODE", sendLocalized: true, ConversionType.String));
		list.Add(new FieldDataElement("Assignment", "PROJ_OPT_DEF_START_TIME", sendLocalized: true, ConversionType.StartDate));
		list.Add(new FieldDataElement("Assignment", "PROJ_OPT_DEF_FINISH_TIME", sendLocalized: true, ConversionType.StartDate));
		list.Add(new FieldDataElement("Assignment", "PROJ_IDENTIFIER", sendLocalized: false, ConversionType.Guid));
		return list;
	}

	protected override Filter.FieldCollection GetFieldsForQuery(Filter.FieldCollection filterFields)
	{
		filterFields = base.GetFieldsForQuery(filterFields);
		Filter.FieldBase fieldBase = filterFields.Where((Filter.FieldBase field) => string.Equals(field.FieldName, "AssignmentProcessStatus", StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
		if (fieldBase != null)
		{
			filterFields.Remove(fieldBase);
		}
		filterFields.Add(new Filter.Field("Assignment", "RES_UID"));
		filterFields.Add(new Filter.Field("Assignment", "RES_MATERIAL_LABEL"));
		filterFields.Add(new Filter.Field("Assignment", "RES_TYPE"));
		filterFields.Add(new Filter.Field("Assignment", "ASSN_UPDATE_NEEDED"));
		return filterFields;
	}

	protected override DataSet InstantiateDataSet()
	{
		return new MyWorkDataSet();
	}

	internal static void SetIndicators(MyWorkDataSet.AssignmentRow row)
	{
		row["AttachmentIndicator"] = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
		{
			(!row.IsTASK_IS_MILESTONENull() && row.TASK_IS_MILESTONE) ? '1' : '0',
			(!row.IsWASSN_COMMENTSNull() || !row.IsTASK_NOTESNull()) ? '1' : '0'
		});
		row.SetWASSN_COMMENTSNull();
		row.SetTASK_NOTESNull();
	}

	public override DataSet Query()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("MyWorkQueryInfo.Query", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			AddCustomLocalizers();
			MyWorkDataSet myWorkDataSet = base.Query() as MyWorkDataSet;
			if (myWorkDataSet != null)
			{
				myWorkDataSet.Assignment.Columns.Add("TemporalGroup", typeof(byte));
				myWorkDataSet.Assignment.Columns.Add("AttachmentIndicator", typeof(string));
				myWorkDataSet.Assignment.Columns.Add("AssignmentProcessStatus", typeof(string));
				myWorkDataSet.Assignment.Columns.Add("AssignmentProcessStatusCode", typeof(byte));
				myWorkDataSet.Assignment.Columns.Add("ProjectDefaultStartSecs", typeof(double));
				myWorkDataSet.Assignment.Columns.Add("ProjectDefaultFinishSecs", typeof(double));
				base.Context.Dal.Operational.Statusing.GetTemporalGroupingDataRange(PlatformContextUtility.GetTodaysDate(base.Context), out var afterCurrentPeriod, out var afterNearFuture);
				if (myWorkDataSet.Assignment.Rows.Count == 0)
				{
					DateTime todaysDate = PlatformContextUtility.GetTodaysDate(base.Context);
					_earliestDate = todaysDate.AddDays(-14.0);
					_latestDate = todaysDate.AddDays(14.0);
				}
				MaterialResourceUnits = new Dictionary<Guid, string>();
				bool readOnly = myWorkDataSet.Assignment.Columns["WASSN_COMMENTS"].ReadOnly;
				bool readOnly2 = myWorkDataSet.Assignment.Columns["TASK_NOTES"].ReadOnly;
				myWorkDataSet.Assignment.Columns["WASSN_COMMENTS"].ReadOnly = false;
				myWorkDataSet.Assignment.Columns["TASK_NOTES"].ReadOnly = false;
				foreach (MyWorkDataSet.AssignmentRow row in myWorkDataSet.Assignment.Rows)
				{
					if ((row.RES_TYPE == 21 || row.RES_TYPE == 22) && !MaterialResourceUnits.ContainsKey(row.RES_UID))
					{
						MaterialResourceUnits.Add(row.RES_UID, row.IsRES_MATERIAL_LABELNull() ? string.Empty : row.RES_MATERIAL_LABEL);
					}
					if (!row.IsASSN_START_DATENull() && row.ASSN_START_DATE < _earliestDate)
					{
						_earliestDate = row.ASSN_START_DATE;
					}
					if (!row.IsASSN_FINISH_DATENull() && row.ASSN_FINISH_DATE > _latestDate)
					{
						_latestDate = row.ASSN_FINISH_DATE;
					}
					SetIndicators(row);
					string value = string.Empty;
					ProcessStatusCodes processStatusCodes = ProcessStatusCodes.None;
					if (!row.IsWASSN_SEND_UPDATE_NEEDEDNull() && row.WASSN_SEND_UPDATE_NEEDED)
					{
						value = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_SUBMISSION_NEEDED");
						processStatusCodes = ProcessStatusCodes.SubmissionNeeded;
					}
					else if (!row.IsASSN_RESPONSE_PENDINGNull() && row.ASSN_RESPONSE_PENDING)
					{
						value = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_AWAITING_APPROVAL");
						processStatusCodes = ProcessStatusCodes.AwaitingApproval;
					}
					else if (!row.IsWASSN_ACTUALS_PENDINGNull() && row.WASSN_ACTUALS_PENDING == 2)
					{
						value = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_REJECTED_BY_MANAGER");
						processStatusCodes = ProcessStatusCodes.Rejected;
					}
					else if (!row.IsASSN_UPDATE_NEEDEDNull() && row.ASSN_UPDATE_NEEDED)
					{
						value = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_UPDATE_REQUESTED");
						processStatusCodes = ProcessStatusCodes.UpdateNeeded;
					}
					else if (!row.IsWASSN_MGR_UPDATEDNull() && row.WASSN_MGR_UPDATED)
					{
						value = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_MANAGER_UPDATED");
						processStatusCodes = ProcessStatusCodes.Updated;
					}
					else if (row.WASSN_LOCKDOWN_BY_MANAGER)
					{
						value = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_LOCKED");
						processStatusCodes = ProcessStatusCodes.Locked;
					}
					else if (!row.IsASSN_PCT_WORK_COMPLETENull() && row.ASSN_PCT_WORK_COMPLETE == 100)
					{
						value = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_COMPLETED");
						processStatusCodes = ProcessStatusCodes.Completed;
					}
					row["AssignmentProcessStatus"] = value;
					row["AssignmentProcessStatusCode"] = (byte)processStatusCodes;
					if (!row.IsASSN_PCT_WORK_COMPLETENull() && row.ASSN_PCT_WORK_COMPLETE == 100)
					{
						row["TemporalGroup"] = (byte)3;
					}
					else if ((!row.IsASSN_ACT_WORKNull() && row.ASSN_ACT_WORK != 0.0) || (!row.IsASSN_START_DATENull() && row.ASSN_START_DATE <= afterCurrentPeriod))
					{
						row["TemporalGroup"] = (byte)0;
					}
					else if (!row.IsASSN_START_DATENull() && row.ASSN_START_DATE <= afterNearFuture)
					{
						row["TemporalGroup"] = (byte)1;
					}
					else
					{
						row["TemporalGroup"] = (byte)2;
					}
					row["ProjectDefaultStartSecs"] = row.Field<DateTime>("PROJ_OPT_DEF_START_TIME").TimeOfDay.TotalSeconds;
					row["ProjectDefaultFinishSecs"] = row.Field<DateTime>("PROJ_OPT_DEF_FINISH_TIME").TimeOfDay.TotalSeconds;
				}
				myWorkDataSet.Assignment.Columns["WASSN_COMMENTS"].ReadOnly = readOnly;
				myWorkDataSet.Assignment.Columns["TASK_NOTES"].ReadOnly = readOnly2;
				base.ProjectUids = new HashSet<Guid>(from dr in myWorkDataSet.Tables[Name].Rows.OfType<DataRow>()
					select (Guid)dr["PROJ_UID"]);
				BuildDefinedLocalCustomFieldTable(myWorkDataSet);
				ConversionTypeManager.ConvertCostColumns(myWorkDataSet.Assignment, toInternal: false, base.Context, ViewType);
				ConversionTypeManager.ConvertCostColumns(myWorkDataSet.Project, toInternal: false, base.Context, ViewType);
				ConversionTypeManager.ConvertCustomFieldCosts(myWorkDataSet.AssignmentCustomFields, toInternal: false);
			}
			return myWorkDataSet;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AddCustomLocalizers()
	{
		base.CustomValueLocalizers["TASK_HIERARCHY"] = TaskHierarchyLocalizer.GetInstance(base.Context).Localizer;
	}

	private void BuildDefinedLocalCustomFieldTable(MyWorkDataSet r)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("MyWorkQueryInfo.BuildDefinedLocalCustomFieldTable");
		try
		{
			Guid[] array = (from f in Fields
				where f.IsCustomField
				select new Guid(f.FieldName) into t
				where CustomFields.IsLocalCustomField(t)
				select t).ToArray();
			if (array.Length == 0)
			{
				return;
			}
			Guid[] array2 = (from row in r.Assignment.AsEnumerable()
				select (Guid)row["PROJ_UID"]).Distinct().ToArray();
			Dictionary<Guid, Dictionary<Guid, bool>> cfDefinitionsByProject = array2.ToDictionary((Guid p) => p, (Guid p) => new Dictionary<Guid, bool>());
			DataSet formulaFieldsForProjects = base.Context.Dal.Operational.Project.GetFormulaFieldsForProjects(array2.ToSet(), array.ToSet());
			formulaFieldsForProjects.Tables[0].AsEnumerable().Apply(delegate(DataRow row)
			{
				Guid key2 = (Guid)row["PROJ_UID"];
				Guid key3 = (Guid)row["MD_PROP_UID"];
				bool flag = (int)row["IS_FORMULA"] != 0;
				bool flag2 = !row.IsNull("MD_LOOKUP_TABLE_UID");
				if (!cfDefinitionsByProject.ContainsKey(key2))
				{
					cfDefinitionsByProject[key2] = new Dictionary<Guid, bool>();
				}
				cfDefinitionsByProject[key2][key3] = flag || flag2;
			});
			ReadOnlyCustomFields = new Dictionary<Guid, Dictionary<Guid, bool>>();
			foreach (MyWorkDataSet.AssignmentRow item in r.Assignment)
			{
				Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
				Guid[] array3 = array;
				foreach (Guid key in array3)
				{
					dictionary[key] = !cfDefinitionsByProject[item.PROJ_UID].TryGetValue(key, out var value) || value;
				}
				ReadOnlyCustomFields[item.ASSN_UID] = dictionary;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void PopulateGroupingRows(GridSerializer gs, IEnumerable<GroupingNode> nodes)
	{
		foreach (GroupingNode node in nodes)
		{
			if (((HierarchyNode)node).Row.IsNull("RES_UID"))
			{
				CopyColumnFromChildren((HierarchyNode)(object)node, "RES_UID");
			}
		}
	}

	private void CopyColumnFromChildren(HierarchyNode node, string columnName)
	{
		if (node.Row.IsNull(columnName))
		{
			CopyColumnFromChildren(node.Children[0], columnName);
			node.Row[columnName] = node.Children[0].Row[columnName];
		}
	}
}
