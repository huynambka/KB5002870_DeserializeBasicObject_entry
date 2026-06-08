using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Engagements;
using Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;
using Microsoft.Office.Project.DataEdit.ResourcePlans;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Library.FilterSchema;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.Server.Utility.JsGrid.ScheduleWebPartEditUtil;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Engagement : BusinessObject
{
	internal class EngagementChangeInfo
	{
		public enum ChangeType
		{
			Create,
			Delete,
			Update,
			CommentsOnly,
			None
		}

		private Lazy<Dictionary<ResourceEngagements.Status, IEnumerable<EngagementDataSet.EngagementSegmentsRow>>> _groupedSegments;

		private Lazy<ISet<ResourceEngagements.Status>> _updatedContourTypes;

		private Lazy<ISet<ResourceEngagements.Status>> _contourTypesWithDeletes;

		private Lazy<bool> _hasCommentChanges;

		private bool _isSubmit;

		public EngagementDataSet.EngagementsRow EngagementRow { get; private set; }

		public bool IsCreate => EngagementRow.RowState == DataRowState.Added;

		public bool IsDelete => EngagementRow.RowState == DataRowState.Deleted;

		public bool IsAccept
		{
			get
			{
				if (HasStatusChange)
				{
					return Status == ResourceEngagements.Status.Committed;
				}
				return false;
			}
		}

		public bool IsReject
		{
			get
			{
				if (HasStatusChange)
				{
					return Status == ResourceEngagements.Status.Rejected;
				}
				return false;
			}
		}

		public bool IsSubmit
		{
			get
			{
				if (!_isSubmit)
				{
					if (HasStatusChange || IsCreate)
					{
						return Status == ResourceEngagements.Status.Proposed;
					}
					return false;
				}
				return true;
			}
		}

		public ResourceEngagements.Status Status => (ResourceEngagements.Status)GetRowValue<byte>(EngagementRow, "STATUS");

		public ResourceEngagements.Status? OriginalStatus
		{
			get
			{
				if (!EngagementRow.HasVersion(DataRowVersion.Original))
				{
					return null;
				}
				return (ResourceEngagements.Status)(byte)EngagementRow["STATUS", DataRowVersion.Original];
			}
		}

		public Guid EngagementUid => GetRowValue<Guid>(EngagementRow, "EGMT_UID");

		public bool HasChanges
		{
			get
			{
				if ((EngagementRow.RowState & (DataRowState.Detached | DataRowState.Unchanged)) != 0 && !IsSubmit && !HasCommentChanges)
				{
					return HasSegmentChanges;
				}
				return true;
			}
		}

		public bool HasCommentChanges => _hasCommentChanges.Value;

		public bool HasSegmentChanges => _updatedContourTypes.Value.Any();

		public bool HasStatusChange
		{
			get
			{
				if (EngagementRow.RowState == DataRowState.Modified && OriginalStatus.HasValue)
				{
					return !OriginalStatus.Value.Equals(Status);
				}
				return false;
			}
		}

		public bool HasResourceChange => EngagementRow.ColumnValueIsChanged("RES_UID");

		public ISet<ResourceEngagements.Status> UpdatedSegmentTypes => _updatedContourTypes.Value;

		public ChangeType Type
		{
			get
			{
				if (EngagementRow.RowState == DataRowState.Added)
				{
					return ChangeType.Create;
				}
				if (EngagementRow.RowState == DataRowState.Deleted)
				{
					return ChangeType.Delete;
				}
				if (EngagementRow.RowState == DataRowState.Modified || IsSubmit || HasSegmentChanges)
				{
					return ChangeType.Update;
				}
				if (HasCommentChanges)
				{
					return ChangeType.CommentsOnly;
				}
				return ChangeType.None;
			}
		}

		public bool HasContour(ResourceEngagements.Status contourType)
		{
			if (_groupedSegments.Value.TryGetValue(contourType, out var value))
			{
				return value.Any((EngagementDataSet.EngagementSegmentsRow row) => row.RowState != DataRowState.Deleted);
			}
			return false;
		}

		public bool HasContourChanges(ResourceEngagements.Status contourType)
		{
			return _updatedContourTypes.Value.Contains(contourType);
		}

		private EngagementChangeInfo(EngagementDataSet.EngagementsRow row, IEnumerable<EngagementDataSet.EngagementSegmentsRow> deletedSegments, bool isSubmit)
		{
			EngagementRow = row;
			_isSubmit = isSubmit;
			Func<ISet<ResourceEngagements.Status>> valueFactory = () => (from seg in deletedSegments ?? ((IEnumerable<EngagementDataSet.EngagementSegmentsRow>)new EngagementDataSet.EngagementSegmentsRow[0])
				group seg by (ResourceEngagements.Status)(byte)seg[(seg.Table as EngagementDataSet.EngagementSegmentsDataTable).SEGMENT_TYPEColumn, DataRowVersion.Original]).ToSet((IGrouping<ResourceEngagements.Status, EngagementDataSet.EngagementSegmentsRow> grp) => grp.Key);
			_contourTypesWithDeletes = new Lazy<ISet<ResourceEngagements.Status>>(valueFactory);
			InitLazyProps();
		}

		public static IEnumerable<EngagementChangeInfo> FromDataSet(EngagementDataSet eds)
		{
			return FromDataSet(eds, new HashSet<Guid>(), new HashSet<Guid>());
		}

		public static IEnumerable<EngagementChangeInfo> FromDataSet(EngagementDataSet eds, ISet<Guid> excludeEngagementUids, ISet<Guid> engagementsUidsToSubmit)
		{
			if (engagementsUidsToSubmit == null)
			{
				engagementsUidsToSubmit = new HashSet<Guid>();
			}
			if (!(eds.GetChanges() is EngagementDataSet eds2))
			{
				return new EngagementChangeInfo[0];
			}
			IDictionary<Guid, IEnumerable<EngagementDataSet.EngagementSegmentsRow>> segmentDeletesByEgmtUid = CreateMapOfEngagementUidsToDeletedSegments(eds2);
			HashSet<Guid> changedEgmtUids = new HashSet<Guid>((from e in EnumerateEngagements(eds2)
				select GetRowValue<Guid>(e, "EGMT_UID")).Concat(segmentDeletesByEgmtUid.Keys).Concat(engagementsUidsToSubmit));
			IEnumerable<EngagementDataSet.EngagementSegmentsRow> value;
			return (from e in EnumerateEngagements(eds)
				where changedEgmtUids.Contains(GetRowValue<Guid>(e, "EGMT_UID")) && !excludeEngagementUids.Contains(GetRowValue<Guid>(e, "EGMT_UID"))
				select new EngagementChangeInfo(e, segmentDeletesByEgmtUid.TryGetValue(GetRowValue<Guid>(e, "EGMT_UID"), out value) ? value : null, e.RowState != DataRowState.Deleted && engagementsUidsToSubmit.Contains(e.EGMT_UID))).ToArray();
		}

		private static IDictionary<Guid, IEnumerable<EngagementDataSet.EngagementSegmentsRow>> CreateMapOfEngagementUidsToDeletedSegments(EngagementDataSet eds)
		{
			if (!(eds.GetChanges(DataRowState.Deleted) is EngagementDataSet eds2))
			{
				return new Dictionary<Guid, IEnumerable<EngagementDataSet.EngagementSegmentsRow>>();
			}
			return (from seg in EnumerateEngagementSegments(eds2)
				group seg by (Guid)seg["EGMT_UID", DataRowVersion.Original]).ToDictionary((IGrouping<Guid, EngagementDataSet.EngagementSegmentsRow> grp) => grp.Key, (IGrouping<Guid, EngagementDataSet.EngagementSegmentsRow> grp) => grp.AsEnumerable());
		}

		public IEnumerable<EngagementDataSet.EngagementSegmentsRow> GetAllSegmentsForUpdatedContours()
		{
			if (IsDelete)
			{
				return new EngagementDataSet.EngagementSegmentsRow[0];
			}
			return (from seg in EngagementRow.GetEngagementSegmentsRows()
				where UpdatedSegmentTypes.Contains((ResourceEngagements.Status)seg.SEGMENT_TYPE)
				select seg).ToArray();
		}

		public IEnumerable<EngagementDataSet.EngagementCommentsRow> GetRowsForCommentChanges()
		{
			if (_hasCommentChanges.Value)
			{
				return (from row in EngagementRow.GetEngagementCommentsRows()
					where row.RowState == DataRowState.Added
					select row).ToArray();
			}
			return new EngagementDataSet.EngagementCommentsRow[0];
		}

		public void ResetFlags()
		{
			InitLazyProps();
		}

		private void InitLazyProps()
		{
			_groupedSegments = new Lazy<Dictionary<ResourceEngagements.Status, IEnumerable<EngagementDataSet.EngagementSegmentsRow>>>(() => (!IsDelete) ? (from seg in EngagementRow.GetEngagementSegmentsRows()
				group seg by (ResourceEngagements.Status)seg.SEGMENT_TYPE).ToDictionary((IGrouping<ResourceEngagements.Status, EngagementDataSet.EngagementSegmentsRow> grp) => grp.Key, (IGrouping<ResourceEngagements.Status, EngagementDataSet.EngagementSegmentsRow> grp) => grp.AsEnumerable()) : new Dictionary<ResourceEngagements.Status, IEnumerable<EngagementDataSet.EngagementSegmentsRow>>());
			_updatedContourTypes = new Lazy<ISet<ResourceEngagements.Status>>(() => GetUpdatedContourTypes());
			_hasCommentChanges = new Lazy<bool>(() => !IsDelete && EngagementRow.GetEngagementCommentsRows().Any((EngagementDataSet.EngagementCommentsRow row) => (row.RowState & (DataRowState.Added | DataRowState.Deleted | DataRowState.Modified)) != 0));
		}

		private ISet<ResourceEngagements.Status> GetUpdatedContourTypes()
		{
			IEnumerable<ResourceEngagements.Status> enumerable = from kvp in _groupedSegments.Value
				where kvp.Value.Any((EngagementDataSet.EngagementSegmentsRow seg) => (seg.RowState & (DataRowState.Added | DataRowState.Deleted | DataRowState.Modified)) != 0)
				select kvp.Key;
			if (!IsDelete)
			{
				enumerable = enumerable.Concat(_contourTypesWithDeletes.Value);
			}
			return enumerable.ToSet();
		}

		internal static T GetRowValue<T>(DataRow row, string columnName)
		{
			DataRowVersion version = ((row.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
			return (T)row[columnName, version];
		}
	}

	internal interface ITimephasedEngagementData
	{
		Guid EngagementUid { get; }

		ResourceEngagements.Status ContourType { get; }

		object GetWork(DateTime periodStart, DateTime periodEnd);

		object GetUnits(DateTime periodStart, DateTime periodEnd);
	}

	protected class TimephasedEngagementData : ITimephasedEngagementData
	{
		private SvrDoc _svrDoc;

		private IEngagementData _engagementData;

		private DateTime _contourStart;

		private DateTime _contourEnd;

		private uint _unitsFieldPid;

		private uint _workFieldPid;

		public ResourceEngagements.Status ContourType { get; private set; }

		public Guid EngagementUid => _engagementData.engagementGuid;

		public TimephasedEngagementData(SvrDoc svrDoc, IEngagementData engagementData, ResourceEngagements.Status contourType)
		{
			_svrDoc = svrDoc;
			ContourType = contourType;
			_engagementData = engagementData;
			switch (contourType)
			{
			case ResourceEngagements.Status.Draft:
				_contourStart = _engagementData.draftStartDate;
				_contourEnd = _engagementData.draftFinishDate;
				_workFieldPid = 436207636u;
				_unitsFieldPid = 436207635u;
				break;
			case ResourceEngagements.Status.Proposed:
				_contourStart = _engagementData.proposedStartDate;
				_contourEnd = _engagementData.proposedFinishDate;
				_workFieldPid = 436207640u;
				_unitsFieldPid = 436207639u;
				break;
			case ResourceEngagements.Status.Committed:
			case ResourceEngagements.Status.Rejected:
				_contourStart = _engagementData.committedStartDate;
				_contourEnd = _engagementData.committedFinishDate;
				_workFieldPid = 436207644u;
				_unitsFieldPid = 436207643u;
				break;
			}
		}

		public object GetUnits(DateTime periodStart, DateTime periodEnd)
		{
			return GetPeriodData(periodStart, periodEnd, _unitsFieldPid);
		}

		public object GetWork(DateTime periodStart, DateTime periodEnd)
		{
			return GetPeriodData(periodStart, periodEnd, _workFieldPid);
		}

		private object GetPeriodData(DateTime start, DateTime end, uint fieldPid)
		{
			if (!AreDatesBetweenInterval(_contourStart, _contourEnd, start, end))
			{
				return null;
			}
			return _svrDoc.GetPeriodData(8, _engagementData.engagementGuid, fieldPid, start, end);
		}
	}

	internal class EgmtIndicatorComparer : IComparer<object>, IComparer<EngagementsBaseQueryInfo.Indicator>
	{
		public int Compare(object x, object y)
		{
			EngagementsBaseQueryInfo.Indicator? indicator = x as EngagementsBaseQueryInfo.Indicator?;
			EngagementsBaseQueryInfo.Indicator? indicator2 = y as EngagementsBaseQueryInfo.Indicator?;
			if (!indicator.HasValue && !indicator2.HasValue)
			{
				return 0;
			}
			if (!indicator.HasValue)
			{
				return -1;
			}
			if (!indicator2.HasValue)
			{
				return 1;
			}
			return Compare(indicator.Value, indicator2.Value);
		}

		public int Compare(EngagementsBaseQueryInfo.Indicator x, EngagementsBaseQueryInfo.Indicator y)
		{
			return x - y;
		}

		public int Compare(object x, object y, bool strict)
		{
			return Compare(x, y);
		}
	}

	internal class EngagementsFieldsComparer : IComparer<PropUpdate>
	{
		private static Dictionary<string, int> fieldsOrder = new Dictionary<string, int>
		{
			{ "RES_NAME", 0 },
			{ "COMMITTED_START_DATE", 1 },
			{ "COMMITTED_FINISH_DATE", 2 },
			{ "COMMITTED_MAX_UNITS", 3 },
			{ "COMMITTED_WORK", 4 }
		};

		public int Compare(PropUpdate x, PropUpdate y)
		{
			if (x == null && y == null)
			{
				return 0;
			}
			if (x == null)
			{
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			if (x.FieldKey == y.FieldKey)
			{
				return 0;
			}
			if (!fieldsOrder.TryGetValue(x.FieldKey, out var value))
			{
				return -1;
			}
			if (!fieldsOrder.TryGetValue(y.FieldKey, out var value2))
			{
				return 1;
			}
			return value - value2;
		}
	}

	internal class EngagementsBaseQueryInfoMissingFields : FilterDalQueryInfoMissingFields
	{
		public EngagementsBaseQueryInfoMissingFields()
		{
			Add("RES_ACCRUE_AT");
			Add("RES_COST_CENTER");
			Add("RES_COST_PER_USE");
			Add("RES_IS_TEAM");
			Add("RES_HIRE_DATE");
			Add("RES_TERMINATION_DATE");
			Add("WRES_EMAIL");
			Add("RES_BOOKING_TYPE");
		}
	}

	internal abstract class EngagementsBaseQueryInfo : FilterDalQueryInfo, IDisposable
	{
		public enum Indicator
		{
			HasEdits = 1,
			ErrorInvalidResource,
			ErrorGeneral,
			HasCustomContour
		}

		internal const string ProposedTimephasedValuePrefix = "TPD_PROP_";

		internal const string CommittedTimephasedValuePrefix = "TPD_COMM_";

		protected EngagementDataSet engagementDS;

		private TimephasedIntervals _timephasedIntervals = TimephasedIntervals.Default;

		private bool _disposed;

		protected ResourceRequests.WorkUnits _scaleUnits;

		protected DateTime _dateRangeFrom;

		protected DateTime _dateRangeTo;

		protected TimeScaleClass.TimeScale _dateRangeUnits;

		protected bool _timephased;

		private DalDataAccess _dataAccess;

		private Dictionary<Guid, SvrDoc> _projSvrDocs;

		protected EngagementsTextConversion _textConversion;

		internal static readonly DateTime MinimumDateRangeFrom = Microsoft.Office.Project.Library.Constants.BadDate;

		internal static readonly DateTime MaximumDateRangeTo = Microsoft.Office.Project.Library.Constants.BadDate2;

		private static Dictionary<string, string> _tableNamesMap = new Dictionary<string, string> { 
		{
			"Engagements",
			FilterDal.EngagementsViewQuery.ViewName
		} };

		private FieldDataElement[] reqFields = new FieldDataElement[13]
		{
			new FieldDataElement("Engagements", "EGMT_UID", sendLocalized: false, ConversionType.Guid),
			new FieldDataElement("Engagements", "PROJ_UID", sendLocalized: false, ConversionType.Guid),
			new FieldDataElement("Engagements", "RES_UID", sendLocalized: false, ConversionType.Guid),
			new FieldDataElement("Engagements", "RES_NAME", sendLocalized: false, ConversionType.String)
			{
				EditMode = (EditMode)0
			},
			new FieldDataElement("Engagements", "PROPOSED_MAX_UNITS", sendLocalized: true, ConversionType.Units),
			new FieldDataElement("Engagements", "PROPOSED_WORK", sendLocalized: true, ConversionType.Work),
			new FieldDataElement("Engagements", "PROPOSED_START_DATE", sendLocalized: true, ConversionType.StartDate),
			new FieldDataElement("Engagements", "PROPOSED_FINISH_DATE", sendLocalized: true, ConversionType.FinishDate),
			new FieldDataElement("Engagements", "COMMITTED_MAX_UNITS", sendLocalized: true, ConversionType.Units),
			new FieldDataElement("Engagements", "COMMITTED_WORK", sendLocalized: true, ConversionType.Work),
			new FieldDataElement("Engagements", "COMMITTED_START_DATE", sendLocalized: true, ConversionType.StartDate),
			new FieldDataElement("Engagements", "COMMITTED_FINISH_DATE", sendLocalized: true, ConversionType.FinishDate),
			new FieldDataElement("Engagements", "EGMT_COMMITTED_CUSTOM_CONTOUR", sendLocalized: true, ConversionType.BOOL)
		};

		private FieldDataElement[] reqFieldsForProjCalendarConfig = new FieldDataElement[3]
		{
			new FieldDataElement("Engagements", "PROJ_OPT_MINUTES_PER_DAY", sendLocalized: true, ConversionType.Long),
			new FieldDataElement("Engagements", "PROJ_OPT_MINUTES_PER_WEEK", sendLocalized: true, ConversionType.Long),
			new FieldDataElement("Engagements", "PROJ_OPT_DAYS_PER_MONTH", sendLocalized: true, ConversionType.Long)
		};

		private static readonly EngagementsBaseQueryInfoMissingFields _missingFields = new EngagementsBaseQueryInfoMissingFields();

		private static readonly IDictionary<ImportantColumn, string> _importantColumnMap = new ConcurrentDictionary<ImportantColumn, string>(new KeyValuePair<ImportantColumn, string>[2]
		{
			new KeyValuePair<ImportantColumn, string>(ImportantColumn.OutlineText, "RES_NAME"),
			new KeyValuePair<ImportantColumn, string>(ImportantColumn.Key, "EGMT_UID")
		});

		private List<PivotedGridColumn> timephasedColumns;

		public override string Name => FilterDal.EngagementsViewQuery.ViewName;

		public override bool GanttEnabled => false;

		public override bool HierarchyEnabled => false;

		public override bool LinksEnabled => false;

		public override bool EditingEnabled => true;

		public override bool AllowTimeInDatePicker => false;

		public override bool CustomFieldEditingEnabled => false;

		public override bool ShowGraphicalIndicators => false;

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "RES_NAME" });

		public override bool UseSecondaryCustomFieldUid => true;

		public override string CustomFieldTableName => string.Empty;

		public DateTime DateRangeFrom => _dateRangeFrom;

		public DateTime DateRangeTo => _dateRangeTo;

		public EngagementsTextConversion TextConversion => _textConversion;

		protected override FilterDal.JoinClause[] Joins => null;

		protected override Dictionary<string, string> TableNamesMap => _tableNamesMap;

		protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[1] { FilterDal.EngagementsViewQuery.CreateInstance(DataStoreEnum.PublishedStore, base.Context.Dal) };

		public override IList<FieldDataElement> RequiredFields
		{
			get
			{
				if (!KillSwitch.GetProjCalendarPropertiesWithEngagementKillSwitch_IsActivated)
				{
					return reqFields.Concat(reqFieldsForProjCalendarConfig).ToList();
				}
				return reqFields.ToList();
			}
		}

		public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

		public override IDictionary<ImportantColumn, string> ImportantColumnNames => _importantColumnMap;

		public override string SQLName => "MSP_ENGAGEMENTS_ROLLUP4_VIEW";

		public List<PivotedGridColumn> TimephasedColumns
		{
			get
			{
				//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bd: Expected O, but got Unknown
				if (timephasedColumns == null || timephasedColumns.Count == 0)
				{
					if (_timephasedIntervals == null)
					{
						return new List<PivotedGridColumn>();
					}
					timephasedColumns = new List<PivotedGridColumn>(_timephasedIntervals.Count);
					TextConverter textConverter = new TextConverter(base.Context);
					foreach (TimephasedInterval timephasedInterval in _timephasedIntervals)
					{
						string name = textConverter.Date.ToString(timephasedInterval.IntervalStart, DateFormatType.ShortDate);
						string timePhaseInternalName = GetTimePhaseInternalName(timephasedInterval);
						List<string> list = new List<string>();
						list.Add("TPD_PROP_" + timePhaseInternalName);
						list.Add("TPD_COMM_" + timePhaseInternalName);
						List<string> fieldKeys = list;
						List<PivotedGridColumn> list2 = timephasedColumns;
						PivotedGridColumn val = new PivotedGridColumn();
						((BaseGridColumn)val).ColumnKey = "T_" + timePhaseInternalName;
						((BaseGridColumn)val).Name = name;
						((BaseGridColumn)val).FieldKeys = fieldKeys;
						((BaseGridColumn)val).Width = 0;
						list2.Add(val);
					}
				}
				return timephasedColumns;
			}
		}

		public EngagementsBaseQueryInfo(ResourceRequests.WorkUnits scaleUnits, DateTime dateRangeFrom, DateTime dateRangeTo, TimeScaleClass.TimeScale dateRangeUnits, bool timephased, IPlatformContext context, Microsoft.Office.Project.Server.Library.Filter filter, DalDataAccess dataAccess, Dictionary<Guid, SvrDoc> projSvrDocs, TextConverter fallbackTextConv)
			: base(context, filter)
		{
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Expected O, but got Unknown
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Expected O, but got Unknown
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Expected O, but got Unknown
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Expected O, but got Unknown
			_dateRangeFrom = dateRangeFrom;
			_dateRangeTo = dateRangeTo;
			_scaleUnits = scaleUnits;
			_dateRangeUnits = dateRangeUnits;
			_timephased = timephased;
			_dataAccess = dataAccess;
			_projSvrDocs = projSvrDocs;
			_textConversion = new EngagementsTextConversion(context, fallbackTextConv, scaleUnits);
			base.CustomValueLocalizers["PROPOSED_START_DATE"] = new ValueLocalizer(_textConversion.LocalizeStartDate);
			base.CustomValueLocalizers["PROPOSED_FINISH_DATE"] = new ValueLocalizer(_textConversion.LocalizeFinishDate);
			base.CustomValueLocalizers["COMMITTED_START_DATE"] = new ValueLocalizer(_textConversion.LocalizeStartDate);
			base.CustomValueLocalizers["COMMITTED_FINISH_DATE"] = new ValueLocalizer(_textConversion.LocalizeFinishDate);
		}

		public override CustomFieldDataSet LoadLocalCustomFieldDefinitions()
		{
			return null;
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
			return null;
		}

		protected override DataSet InstantiateDataSet()
		{
			EngagementDataSet engagementDataSet = new EngagementDataSet();
			engagementDataSet.Engagements.RES_UIDColumn.ExtendedProperties.Add("Keep", true);
			new Resource(base.Context).AddFakeResourceColumns(engagementDataSet.Engagements, base.Filter);
			return engagementDataSet;
		}

		public override DataSet Query()
		{
			engagementDS = (EngagementDataSet)base.Query();
			if (_timephased)
			{
				AddIndicatorColumnData(engagementDS.Engagements);
				if (engagementDS.Engagements.Count > 0)
				{
					if (_dateRangeFrom.Equals(Microsoft.Office.Project.Library.Constants.BadDate) && _dateRangeTo.Equals(Microsoft.Office.Project.Library.Constants.BadDate2))
					{
						_dateRangeFrom = GetDataRangeBeginningFromEngagementTable(engagementDS.Engagements);
						_dateRangeTo = GetDataRangeEndFromEngagementTable(engagementDS.Engagements);
						_timephasedIntervals = null;
					}
					Engagement engagement = new Engagement(base.Context);
					engagement.AddTimephasedDataToEngagementDataSet(engagementDS.Engagements, ref _timephasedIntervals, _dateRangeFrom, _dateRangeTo, (short)_dateRangeUnits, _dataAccess, _projSvrDocs, out var _, out var _);
				}
			}
			return engagementDS;
		}

		protected static void AddIndicatorColumnData(EngagementDataSet.EngagementsDataTable dt)
		{
			if (dt.Columns.Contains("Indicator"))
			{
				return;
			}
			DataColumn column = dt.Columns.Add("Indicator", typeof(IEnumerable<Indicator>));
			foreach (EngagementDataSet.EngagementsRow item in dt)
			{
				if (!item.IsEGMT_COMMITTED_CUSTOM_CONTOURNull() && item.EGMT_COMMITTED_CUSTOM_CONTOUR)
				{
					item[column] = new Indicator[1] { Indicator.HasCustomContour };
				}
			}
		}

		protected override IEnumerable<FieldDataElement> BuildFields()
		{
			IEnumerable<FieldDataElement> enumerable = base.BuildFields();
			enumerable.Concat(new FieldDataElement[1]
			{
				new FieldDataElement(Name, "Indicator", sendLocalized: false, ConversionType.String)
			});
			if (_timephased)
			{
				if (_timephasedIntervals == null)
				{
					return enumerable;
				}
				int count = _timephasedIntervals.Count;
				IList<FieldDataElement> list = new List<FieldDataElement>(count * 2);
				foreach (TimephasedInterval timephasedInterval in _timephasedIntervals)
				{
					string timePhaseInternalName = GetTimePhaseInternalName(timephasedInterval);
					ConversionType conversionTypeBasedOnScaleUnits = GetConversionTypeBasedOnScaleUnits(_scaleUnits);
					string fieldName = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "TPD_PROP_", timePhaseInternalName });
					list.Add(new FieldDataElement(Name, fieldName, sendLocalized: true, conversionTypeBasedOnScaleUnits, sendData: false));
					string fieldName2 = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "TPD_COMM_", timePhaseInternalName });
					list.Add(new FieldDataElement(Name, fieldName2, sendLocalized: true, conversionTypeBasedOnScaleUnits, sendData: false));
				}
				return enumerable.Concat(list);
			}
			return enumerable;
		}

		private ConversionType GetConversionTypeBasedOnScaleUnits(ResourceRequests.WorkUnits scaleUnits)
		{
			switch (_scaleUnits)
			{
			case ResourceRequests.WorkUnits.Hours:
			case ResourceRequests.WorkUnits.Days:
				return ConversionType.Work;
			case ResourceRequests.WorkUnits.FTEs:
				return ConversionType.Number;
			default:
				return ConversionType.PercentWithDecimals;
			}
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			if (row.IsNull("PROJ_UID"))
			{
				return _textConversion.FallbackTextConv;
			}
			Guid projectUid = (Guid)row["PROJ_UID"];
			return _textConversion.GetTextConverterForProject(projectUid);
		}

		internal static DateTime GetDataRangeBeginningFromEngagementTable(EngagementDataSet.EngagementsDataTable engagementsTable)
		{
			DateTime minimumDateFromDataTable = GetMinimumDateFromDataTable(engagementsTable, "PROPOSED_START_DATE");
			DateTime minimumDateFromDataTable2 = GetMinimumDateFromDataTable(engagementsTable, "COMMITTED_START_DATE");
			return GetMinimumDate(minimumDateFromDataTable, minimumDateFromDataTable2);
		}

		internal static DateTime GetDataRangeEndFromEngagementTable(EngagementDataSet.EngagementsDataTable engagementsTable)
		{
			DateTime maximumDateFromDataTable = GetMaximumDateFromDataTable(engagementsTable, "PROPOSED_FINISH_DATE");
			DateTime maximumDateFromDataTable2 = GetMaximumDateFromDataTable(engagementsTable, "COMMITTED_FINISH_DATE");
			return GetMaximumDate(maximumDateFromDataTable, maximumDateFromDataTable2);
		}

		private void Dispose(bool disposing)
		{
			if (!_disposed)
			{
				_disposed = true;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}

	internal sealed class ResourceRequestsQueryInfo : EngagementsBaseQueryInfo
	{
		internal const string FromDateSerializedForDateRangeDialog = "FromDateSerialized";

		internal const string ToDateSerializedForDateRangeDialog = "ToDateSerialized";

		internal const string FromDateForRibbonDisplay = "FromDate";

		internal const string ToDateForRibbonDisplay = "ToDate";

		internal const string DisabledRecordKeys = "disabledRecordKeys";

		private IList<Guid> _resourceUids;

		public IList<Guid> ResourceUids => _resourceUids;

		protected override IEnumerable<Guid> FilterObjects => ResourceUids;

		protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.ENGAGEMENT;

		protected override Guid? FilterCategoryPermission => PSSecurityCategoryPermission.ManageResourceRequests;

		public ResourceRequestsQueryInfo(IList<Guid> resourceUids, ResourceRequests.WorkUnits scaleUnits, DateTime dateRangeFrom, DateTime dateRangeTo, TimeScaleClass.TimeScale dateRangeUnits, bool timephased, IPlatformContext context, TextConverter textConv, Microsoft.Office.Project.Server.Library.Filter filter, DalDataAccess dataAccess, Dictionary<Guid, SvrDoc> projSvrDocs)
			: base(scaleUnits, dateRangeFrom, dateRangeTo, dateRangeUnits, timephased, context, filter, dataAccess, projSvrDocs, textConv)
		{
			_resourceUids = resourceUids;
		}

		public override void SetQueryStateTableType(FilterDal.QueryState queryState)
		{
			queryState.UsesResourceTables = true;
		}

		public Guid[] GetRejectedEngagements()
		{
			if (engagementDS == null || engagementDS.Engagements == null)
			{
				return null;
			}
			return (from row in EnumerateEngagements(engagementDS)
				where row.STATUS == 3
				select row.EGMT_UID).ToArray();
		}
	}

	internal sealed class ProjectEngagementQueryInfo : EngagementsBaseQueryInfo
	{
		private Guid ProjUid;

		private TextConverter textConv;

		public TextConverter TextConv
		{
			get
			{
				if (textConv == null)
				{
					textConv = _textConversion.GetTextConverterForProject(ProjUid);
				}
				return textConv;
			}
		}

		protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.PROJECTENGAGEMENT;

		protected override Guid? FilterCategoryPermission => null;

		protected override IEnumerable<Guid> FilterObjects => new Guid[1] { ProjUid };

		public override IEnumerable<Guid> ProjectTableQueryUids => new Guid[1] { ProjUid };

		public ProjectEngagementQueryInfo(IPlatformContext context, Microsoft.Office.Project.Server.Library.Filter filter, Guid projUid, ResourceRequests.WorkUnits scaleUnits, DateTime dateRangeFrom, DateTime dateRangeTo, TimeScaleClass.TimeScale dateRangeUnits)
			: base(scaleUnits, dateRangeFrom, dateRangeTo, dateRangeUnits, timephased: false, context, filter, null, null, null)
		{
			ProjUid = projUid;
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			return TextConv;
		}

		public override void SetQueryStateTableType(FilterDal.QueryState queryState)
		{
			queryState.UsesProjectTables = true;
		}
	}

	private class RowUpdateLoc : IJsonSerializable
	{
		public string start { get; set; }

		public string end { get; set; }

		public string work { get; set; }

		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, (object)this);
		}
	}

	[DataContract]
	private class EngagementCreateData
	{
		[DataMember]
		public Guid Res { get; set; }

		[DataMember]
		public Guid Proj { get; set; }

		[DataMember]
		public string Name { get; set; }

		[DataMember]
		public DateTime Start { get; set; }

		[DataMember]
		public DateTime Finish { get; set; }

		[DataMember]
		public double Units { get; set; }

		[DataMember]
		public double Work { get; set; }

		[DataMember]
		public string Comment { get; set; }

		public static EngagementCreateData FromJson(string json)
		{
			if (!PSUtility.DeserializeObjectFromJson<EngagementCreateData>(json, null, out var createdObject))
			{
				return null;
			}
			return createdObject;
		}
	}

	[DataContract]
	private class EngagementEntityInfo
	{
		[DataMember]
		public Guid ValueMember { get; set; }

		[DataMember]
		public string DisplayMember { get; set; }
	}

	[DataContract]
	private class ResourceInfo : EngagementEntityInfo
	{
		[DataMember]
		public int Type { get; set; }
	}

	[DataContract]
	internal class EngagementClientDataInfo
	{
		[DataMember]
		public Guid ProjectUid { get; set; }

		[DataMember]
		public ResourceEngagements.Status Status { get; set; }
	}

	private const int DefaultRowsPerPage = 40;

	private static readonly int EngagementsMonthsBehind = 3;

	private static readonly int EngagementsMonthsAhead = 36;

	public Engagement(IPlatformContext context)
		: base(context)
	{
	}

	internal static IEnumerable<EngagementDataSet.EngagementsRow> EnumerateEngagements(EngagementDataSet eds)
	{
		return eds.Engagements.Cast<EngagementDataSet.EngagementsRow>();
	}

	internal static IEnumerable<EngagementDataSet.EngagementSegmentsRow> EnumerateEngagementSegments(EngagementDataSet eds)
	{
		return eds.EngagementSegments.Cast<EngagementDataSet.EngagementSegmentsRow>();
	}

	internal static IEnumerable<EngagementDataSet.EngagementCommentsRow> EnumerateEngagementComments(EngagementDataSet eds)
	{
		return eds.EngagementComments.Cast<EngagementDataSet.EngagementCommentsRow>();
	}

	private void ThrowIfEngagementsFeatureDisabled()
	{
		if (!IsResourceEngagementsFeatureEnabled(_context))
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(7434777u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Enter, ProjectUsageLogging.Entity.Engagement, "PSI", "Trying to access Engagement information with the feature not enabled");
			throw new NotImplementedException();
		}
	}

	private void GetEdsUsageStatistics(EngagementDataSet eds, out int projectCount, out int resourceCount, out int engagementCount)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		HashSet<Guid> hashSet2 = new HashSet<Guid>();
		engagementCount = 0;
		if (eds != null)
		{
			engagementCount = eds.Engagements.Rows.Count;
			foreach (EngagementDataSet.EngagementsRow row in eds.Engagements.Rows)
			{
				hashSet.Add((Guid)row[eds.Engagements.PROJ_UIDColumn, (row.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current]);
				if (row.RowState != DataRowState.Deleted)
				{
					hashSet2.Add(row.RES_UID);
				}
			}
		}
		projectCount = hashSet.Count;
		resourceCount = hashSet2.Count;
	}

	internal static bool CanReadEngagementsForProjects(ISecurityAuthorization security, IPSError error, string method, ISet<Guid> projectUIDs)
	{
		if (projectUIDs == null)
		{
			throw new ArgumentNullException("projectUIDs");
		}
		if (projectUIDs.Count == 0)
		{
			throw new ArgumentException("Array parameter cannot be empty.", "projectUIDs");
		}
		if (!security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourcePlan))
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051554u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PSI", "User does not have global permission to read engagement. [Permission:ViewResourcePlan]");
			error.AddGeneralErrorTag(5305928u, ULSCat.msoulscat_PS_Engagements, method, PSErrorID.GeneralSecurityAccessDenied, new Guid[1] { PSSecurityGlobalPermission.ViewResourcePlan });
			return false;
		}
		Guid[] categoryPermissions = new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
		};
		IDictionary<Guid, PermissionBitmask> projPermissions = security.GetProjectPermissions(projectUIDs);
		Guid[] source = projectUIDs.Where(delegate(Guid projectUID)
		{
			if (projectUID == Guid.Empty)
			{
				ProjectUsageLogging.ProjectUsageFailureLogTag(7434778u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PSI", "An empty project was specified for reading engagements.");
				error.AddGeneralErrorTag(5305927u, ULSCat.msoulscat_PS_Engagements, method, PSErrorID.ProjectIDInvalid);
				return true;
			}
			if (!projPermissions.TryGetValue(projectUID, out var permissions) || !categoryPermissions.Any((Guid catPerm) => permissions[catPerm]))
			{
				ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051555u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PSI", "User does not have category permission to read engagement. [Permission:" + string.Join(",", categoryPermissions) + "]");
				error.AddGeneralErrorTag(5305929u, ULSCat.msoulscat_PS_Engagements, method, PSErrorID.GeneralSecurityAccessDenied, categoryPermissions);
				return true;
			}
			return false;
		}).ToArray();
		return !source.Any();
	}

	internal static bool CanReadEngagementsForResources(ISecurityAuthorization security, IPSError error, ISet<Guid> resourceSet)
	{
		if (CanReadUpdateEngagementsForResourcesInternal(security, error, resourceSet, "ReadEngagementsForResources"))
		{
			return true;
		}
		ProjectUsageLogging.ProjectUsageExpectedErrorTag(7434779u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PSI", "User does not have sufficient permissions to read engagements for resources");
		return false;
	}

	private static bool CanReadUpdateEngagementsForResourcesInternal(ISecurityAuthorization security, IPSError error, ISet<Guid> resourceSet, string errorTagName)
	{
		if (resourceSet.Contains(Guid.Empty))
		{
			error.AddGeneralErrorTag(5305930u, ULSCat.msoulscat_PS_Engagements, errorTagName, PSErrorID.ResourceUIDInvalid);
			return false;
		}
		IDictionary<Guid, PermissionBitmask> resourcePermissions = security.GetResourcePermissions(resourceSet);
		foreach (Guid item in resourceSet)
		{
			Guid[] source = new Guid[1] { PSSecurityCategoryPermission.ManageResourceRequests };
			if (resourcePermissions == null || !resourcePermissions.TryGetValue(item, out var bitmask) || !source.Any((Guid g) => bitmask[g]))
			{
				error.AddGeneralErrorTag(5305931u, ULSCat.msoulscat_PS_Engagements, errorTagName, PSErrorID.GeneralSecurityAccessDenied, item);
				return false;
			}
		}
		return true;
	}

	internal static void RedactProjectNames(ISecurityAuthorization security, IPSError error, EngagementDataSet eds)
	{
		if (eds == null)
		{
			error.AddGeneralErrorTag(5305932u, ULSCat.msoulscat_PS_Engagements, "EngagementDataSet", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		List<EngagementDataSet.EngagementsRow> list = EnumerateEngagements(eds).ToList();
		if (!list.Any())
		{
			return;
		}
		eds.Engagements.PROJ_NAMEColumn.ReadOnly = false;
		Guid[] source = new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
		};
		HashSet<Guid> projUids = EnumerateProjects(eds).ToSet();
		IDictionary<Guid, PermissionBitmask> projectPermissions = security.GetProjectPermissions(projUids);
		foreach (EngagementDataSet.EngagementsRow item in list)
		{
			if (!item.IsPROJ_NAMENull())
			{
				if (projectPermissions == null || !projectPermissions.TryGetValue(item.PROJ_UID, out var bitmask) || !source.Any((Guid g) => bitmask[g]))
				{
					error.SendTraceTag(5305933u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "Redacted project name in EngagementDataSet: [PROJ_UID={0}]", item.PROJ_UID.ToInvariantString());
					item.SetPROJ_NAMENull();
					item.AcceptChanges();
				}
			}
		}
		eds.Engagements.PROJ_NAMEColumn.ReadOnly = true;
	}

	internal static bool CanUpdateEngagementsForProject(ISecurityAuthorization security, IPSError error, EngagementDataSet eds)
	{
		if (eds == null)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(7434780u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "PSI", "An empty engagement dataset was specified for updating engagements for the project");
			error.AddGeneralErrorTag(5305934u, ULSCat.msoulscat_PS_Engagements, "EngagementDataSet", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (!ValidateSingleProject(error, eds, out var projectUID))
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(7434781u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "PSI", "Validating the project failed");
			return false;
		}
		Guid[] array = new Guid[3]
		{
			PSSecurityCategoryPermission.BuildTeamOnProject,
			PSSecurityCategoryPermission.ManageResourcePlan,
			PSSecurityCategoryPermission.SaveProject
		};
		if (!security.AccessCheckProjectAnyOf(array, projectUID))
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(7434782u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "PSI", "User does not have sufficient permissions to perform the update operation");
			error.AddGeneralErrorTag(5305935u, ULSCat.msoulscat_PS_Engagements, "UpdateEngagementsForProject", PSErrorID.GeneralSecurityAccessDenied, array);
			return false;
		}
		return true;
	}

	internal static bool CanMigrateResourcePlanForProject(ISecurityAuthorization security, IPSError error, Guid projectUid)
	{
		Guid[] array = new Guid[3]
		{
			PSSecurityCategoryPermission.BuildTeamOnProject,
			PSSecurityCategoryPermission.ManageResourcePlan,
			PSSecurityCategoryPermission.SaveProject
		};
		if (!security.AccessCheckProjectAnyOf(array, projectUid))
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(7616152u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "PSI", "User does not have sufficient permissions to perform the update operation");
			error.AddGeneralErrorTag(7616153u, ULSCat.msoulscat_PS_Engagements, "MigrateResPlanForProject", PSErrorID.GeneralSecurityAccessDenied, array);
			return false;
		}
		return true;
	}

	internal static bool CanUpdateEngagementsForResources(ISecurityAuthorization security, IPSError error, EngagementDataSet eds, IEnumerable<Guid> additionalResourceUids = null)
	{
		if (eds == null)
		{
			error.AddGeneralErrorTag(5305936u, ULSCat.msoulscat_PS_Engagements, "EngagementDataSet", PSErrorID.GeneralParameterCannotBeNull);
			ProjectUsageLogging.ProjectUsageFailureLogTag(7434783u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "PSI", "Empty engagement dataset was provided.");
			return false;
		}
		HashSet<Guid> resourceSet = EnumerateResources(eds).Concat(additionalResourceUids ?? ((IEnumerable<Guid>)new Guid[0])).ToSet();
		if (CanReadUpdateEngagementsForResourcesInternal(security, error, resourceSet, "UpdateEngagementsForResources"))
		{
			return true;
		}
		ProjectUsageLogging.ProjectUsageExpectedErrorTag(7434784u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "PSI", "User does not have sufficient permissions to update engagements for resources");
		return false;
	}

	internal static bool CanReadEngagements(ISecurityAuthorization security, IPSError error, string callingMethod, EngagementDataSet eds, out IEnumerable<EngagementDataSet.EngagementsRow> noPermissionEngagementRows)
	{
		Dictionary<Guid, IGrouping<Guid, EngagementDataSet.EngagementsRow>> dictionary = (from row in EnumerateEngagements(eds)
			group row by row.RES_UID).ToDictionary((IGrouping<Guid, EngagementDataSet.EngagementsRow> grp) => grp.Key);
		IDictionary<Guid, PermissionBitmask> resourcePermissions = security.GetResourcePermissions(dictionary.Keys.ToSet());
		Guid[] categoryPermissions = new Guid[1] { PSSecurityCategoryPermission.ManageResourceRequests };
		noPermissionEngagementRows = dictionary.Where((KeyValuePair<Guid, IGrouping<Guid, EngagementDataSet.EngagementsRow>> kvp) => resourcePermissions == null || !resourcePermissions.TryGetValue(kvp.Key, out var bitmask) || !categoryPermissions.Any((Guid g) => bitmask[g])).SelectMany((KeyValuePair<Guid, IGrouping<Guid, EngagementDataSet.EngagementsRow>> kvp) => kvp.Value).ToArray();
		if (noPermissionEngagementRows.Any())
		{
			ULS.SendTraceTag(19142491u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "User doesn't have approver permissions to one or more engagements. Checking for requestor permissions on engagements {0}.", string.Join(", ", noPermissionEngagementRows.Select((EngagementDataSet.EngagementsRow row) => row.EGMT_UID)));
			categoryPermissions = new Guid[2]
			{
				PSSecurityCategoryPermission.OpenProject,
				PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
			};
			Dictionary<Guid, IGrouping<Guid, EngagementDataSet.EngagementsRow>> dictionary2 = (from row in noPermissionEngagementRows
				group row by row.PROJ_UID).ToDictionary((IGrouping<Guid, EngagementDataSet.EngagementsRow> grp) => grp.Key);
			IDictionary<Guid, PermissionBitmask> projectPermissions = security.GetProjectPermissions(dictionary2.Keys.ToSet());
			noPermissionEngagementRows = dictionary2.Where((KeyValuePair<Guid, IGrouping<Guid, EngagementDataSet.EngagementsRow>> kvp) => !security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourcePlan) || !projectPermissions.TryGetValue(kvp.Key, out var permissionBitmask) || !categoryPermissions.Any((Guid perm) => permissionBitmask[perm])).SelectMany((KeyValuePair<Guid, IGrouping<Guid, EngagementDataSet.EngagementsRow>> kvp) => kvp.Value).ToArray();
		}
		if (noPermissionEngagementRows.Any())
		{
			ULS.SendTraceTag(19142492u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Current user does not have permission to read engagement data for the following engagements: {0}", string.Join(", ", noPermissionEngagementRows.Select((EngagementDataSet.EngagementsRow egmt) => string.Format(CultureInfo.InvariantCulture, "EGMT_UID: {0} [RES_UID: {1}, PROJ_UID: {2}]", new object[3] { egmt.EGMT_UID, egmt.RES_UID, egmt.PROJ_UID }))));
			return false;
		}
		return true;
	}

	public EngagementDataSet ReadEngagementsForProject(Guid projectUID)
	{
		return ReadEngagementsForProjects(new Guid[1] { projectUID }, "PSI", metadataOnly: false);
	}

	private EngagementDataSet ReadEngagementsForProjects(Guid[] projectUIDs, string source, bool metadataOnly)
	{
		SvrDoc.SetDataEditCaching(_context, enable: true);
		ProjectUsageLogging.ProjectUsageLogTag(7434785u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, source, Guid.Empty, "ReadType", "ByProject", "User", _context.ResId);
		ThrowIfEngagementsFeatureDisabled();
		HashSet<Guid> hashSet = projectUIDs.ToSet();
		if (!CanReadEngagementsForProjects(_context.Security, _context.Error, "ReadEngagementsForProject", hashSet))
		{
			return null;
		}
		EngagementDataSet engagementDataSet;
		if (!metadataOnly)
		{
			engagementDataSet = new EngagementDataSet();
			foreach (Guid item in hashSet)
			{
				engagementDataSet.Merge(metadataOnly ? _context.Dal.Engagement.ReadEngagementMetaDataForProject(item) : _context.Dal.Engagement.ReadEngagementsForProject(item));
			}
		}
		else
		{
			engagementDataSet = _context.Dal.Engagement.ReadEngagementsMetaDataForProjects(hashSet);
		}
		int projectCount = 0;
		int resourceCount = 0;
		int engagementCount = 0;
		GetEdsUsageStatistics(engagementDataSet, out projectCount, out resourceCount, out engagementCount);
		ProjectUsageLogging.ProjectUsageLogTag(7434786u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, source, Guid.Empty, "ReadType", "ByProject", "NumberOfProjects", hashSet.Count, "NumberOfResources", resourceCount, "NumberOfEngagements", engagementCount);
		ProjectUsageLogging.ProjectUsageSuccessLogTag(7434787u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PSI");
		return engagementDataSet;
	}

	public EngagementDataSet ReadEngagementMetadataForProjects(Guid[] projectUIDs)
	{
		return ReadEngagementsForProjects(projectUIDs, "CSOM", metadataOnly: true);
	}

	public EngagementDataSet ReadEngagementsForResources(Guid[] resourceUIDs)
	{
		return ReadEngagementsForResources(resourceUIDs, "PSI", metadataOnly: false);
	}

	private EngagementDataSet ReadEngagementsForResources(Guid[] resourceUIDs, string source, bool metadataOnly)
	{
		ProjectUsageLogging.ProjectUsageLogTag(7434816u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, source, Guid.Empty, "ReadType", "ByResource", "User", _context.ResId);
		ThrowIfEngagementsFeatureDisabled();
		HashSet<Guid> hashSet = resourceUIDs.ToSet();
		if (!CanReadEngagementsForResources(_context.Security, _context.Error, hashSet))
		{
			return null;
		}
		EngagementDataSet engagementDataSet = (metadataOnly ? _context.Dal.Engagement.ReadEngagementMetaDataForResources(hashSet) : _context.Dal.Engagement.ReadEngagementsForResources(hashSet));
		int projectCount = 0;
		int resourceCount = 0;
		int engagementCount = 0;
		GetEdsUsageStatistics(engagementDataSet, out projectCount, out resourceCount, out engagementCount);
		ProjectUsageLogging.ProjectUsageLogTag(7434817u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, source, Guid.Empty, "ReadType", "ByResource", "NumberOfProjects", projectCount, "NumberOfResourcesInRequest", hashSet.Count, "NumberOfResourcesInResponse", resourceCount, "NumberOfEngagements", engagementCount);
		ProjectUsageLogging.ProjectUsageSuccessLogTag(7434818u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PSI");
		return engagementDataSet;
	}

	public EngagementDataSet ReadEngagementMetadataForResources(Guid[] resourceUIDs)
	{
		return ReadEngagementsForResources(resourceUIDs, "CSOM", metadataOnly: true);
	}

	public EngagementDataSet ReadCommentsForEngagements(Guid[] engagementUIDs)
	{
		EngagementDataSet engagementDataSet = _context.Dal.Engagement.ReadEngagementComments(engagementUIDs.ToSet());
		if (!CanReadEngagements(_context.Security, _context.Error, "ReadCommentsForEngagements", engagementDataSet, out var noPermissionEngagementRows))
		{
			_context.Error.SendTraceTag(19142493u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "ReadCommentsForEngagementsJson called with 1 or more engagements user {0} is not permitted to view. Those not permitted include: {1}", _context.ResId, string.Join(", ", noPermissionEngagementRows.Select((EngagementDataSet.EngagementsRow row) => row.EGMT_UID)));
			return null;
		}
		return engagementDataSet;
	}

	internal static IEnumerable<Guid> EnumerateProjects(EngagementDataSet eds)
	{
		foreach (EngagementDataSet.EngagementsRow r in EnumerateEngagements(eds))
		{
			switch (r.RowState)
			{
			case DataRowState.Unchanged:
			case DataRowState.Added:
				yield return r.PROJ_UID;
				break;
			case DataRowState.Modified:
				yield return r.PROJ_UID;
				yield return (Guid)r[eds.Engagements.PROJ_UIDColumn, DataRowVersion.Original];
				break;
			case DataRowState.Deleted:
				yield return (Guid)r[eds.Engagements.PROJ_UIDColumn, DataRowVersion.Original];
				break;
			}
		}
	}

	internal static IEnumerable<Guid> EnumerateResources(EngagementDataSet eds)
	{
		foreach (EngagementDataSet.EngagementsRow r in EnumerateEngagements(eds))
		{
			switch (r.RowState)
			{
			case DataRowState.Unchanged:
			case DataRowState.Added:
				yield return r.RES_UID;
				break;
			case DataRowState.Modified:
				yield return r.RES_UID;
				yield return (Guid)r[eds.Engagements.RES_UIDColumn, DataRowVersion.Original];
				break;
			case DataRowState.Deleted:
				yield return (Guid)r[eds.Engagements.RES_UIDColumn, DataRowVersion.Original];
				break;
			}
		}
	}

	internal static bool ValidateSingleProject(IPSError error, EngagementDataSet eds, out Guid projectUID)
	{
		projectUID = default(Guid);
		HashSet<Guid> hashSet = EnumerateProjects(eds).ToSet();
		if (hashSet.Count != 1)
		{
			error.AddGeneralErrorTag(5305938u, ULSCat.msoulscat_PS_Engagements, "UpdateEngagementsForProject requires exactly 1 PROJ_UID", PSErrorID.ProjectIDInvalid);
			return false;
		}
		projectUID = hashSet.SingleOrDefault();
		if (projectUID == default(Guid))
		{
			error.AddGeneralErrorTag(5305939u, ULSCat.msoulscat_PS_Engagements, "UpdateEngagementsForProject requires a non-empty PROJ_UID", PSErrorID.ProjectIDInvalid);
			return false;
		}
		return true;
	}

	internal static void AddConflictErrorsToEngagementRows(EngagementDataSet result, EngagementDataSet originalDS, IDictionary<Guid, ResourceEngagements.UpdateError> conflictsByEgmtUid)
	{
		ISet<Guid> set = (from kvp in conflictsByEgmtUid
			where kvp.Value == ResourceEngagements.UpdateError.DeletedEngagementConflict || kvp.Value == ResourceEngagements.UpdateError.DeletedResourceConflict || kvp.Value == ResourceEngagements.UpdateError.DeletedResourceAndEngagementConflict
			select kvp.Key).ToSet();
		if (originalDS.Engagements.GetChanges(DataRowState.Added) is EngagementDataSet.EngagementsDataTable engagementsDataTable)
		{
			foreach (EngagementDataSet.EngagementsRow item in engagementsDataTable)
			{
				if (conflictsByEgmtUid.ContainsKey(item.EGMT_UID))
				{
					set.Add(item.EGMT_UID);
				}
			}
		}
		IEnumerable<DataRow> dataRowsForEngagements = originalDS.GetDataRowsForEngagements(set);
		if (dataRowsForEngagements.Any())
		{
			result.Merge(dataRowsForEngagements.ToArray());
		}
		foreach (KeyValuePair<Guid, ResourceEngagements.UpdateError> item2 in conflictsByEgmtUid)
		{
			if (item2.Value != ResourceEngagements.UpdateError.None)
			{
				EngagementDataSet.EngagementsRow engagementsRow2 = result.Engagements.FindByEGMT_UID(item2.Key);
				if (engagementsRow2 == null)
				{
					ULS.SendTraceTag(7673286u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Monitorable, "Engagement {0} was not found in the dataset and was expected to have conflict type {1}.", item2.Key, item2.Value);
				}
				else
				{
					ULS.SendTraceTag(7917825u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "Engagement {0} encountered conflict {1} on update.", item2.Key, item2.Value);
					engagementsRow2.RowError = item2.Value.ToInvariantString();
				}
			}
		}
	}

	internal static bool ValidateEngagementsRow(IPSError error, EngagementDataSet.EngagementsRow engagement)
	{
		if (engagement == null || engagement.Table == null || !(engagement.Table is EngagementDataSet.EngagementsDataTable))
		{
			error.AddGeneralErrorTag(5305940u, ULSCat.msoulscat_PS_Engagements, "EngagementsRow", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		bool result = true;
		EngagementDataSet.EngagementsDataTable engagementsDataTable = (EngagementDataSet.EngagementsDataTable)engagement.Table;
		if (engagement.STATUS > 3 || engagement.STATUS < 0)
		{
			error.AddRowErrorTag(5305941u, ULSCat.msoulscat_PS_Engagements, engagement, PSErrorID.GeneralInvalidColumnValue, engagementsDataTable.STATUSColumn.ColumnName);
			result = false;
		}
		IEnumerable<IGrouping<byte, EngagementDataSet.EngagementSegmentsRow>> enumerable = from r in engagement.GetEngagementSegmentsRows()
			group r by r.SEGMENT_TYPE;
		foreach (IGrouping<byte, EngagementDataSet.EngagementSegmentsRow> item in enumerable)
		{
			DateTime? dateTime = null;
			foreach (EngagementDataSet.EngagementSegmentsRow item2 in item.OrderBy((EngagementDataSet.EngagementSegmentsRow r) => r.SEGMENT_START_DATE))
			{
				if (dateTime.HasValue && dateTime > item2.SEGMENT_START_DATE)
				{
					error.AddRowErrorTag(5305942u, ULSCat.msoulscat_PS_Engagements, item2, PSErrorID.GeneralInvalidDateOverlap);
					result = false;
				}
				dateTime = item2.SEGMENT_FINISH_DATE;
			}
		}
		return result;
	}

	internal static bool ValidateEngagementSegmentsRow(IPSError error, EngagementDataSet.EngagementSegmentsRow segment)
	{
		if (segment == null || segment.Table == null || !(segment.Table is EngagementDataSet.EngagementSegmentsDataTable))
		{
			error.AddGeneralErrorTag(5305943u, ULSCat.msoulscat_PS_Engagements, "EngagementSegmentsRow", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		bool result = true;
		EngagementDataSet.EngagementSegmentsDataTable engagementSegmentsDataTable = (EngagementDataSet.EngagementSegmentsDataTable)segment.Table;
		if (segment.SEGMENT_START_DATE >= segment.SEGMENT_FINISH_DATE)
		{
			error.AddRowErrorTag(5305944u, ULSCat.msoulscat_PS_Engagements, segment, engagementSegmentsDataTable.SEGMENT_START_DATEColumn.ColumnName, PSErrorID.GeneralInvalidDateOverlap);
			result = false;
		}
		if (segment.SEGMENT_MAX_UNITS < 0m)
		{
			error.AddRowErrorTag(5305945u, ULSCat.msoulscat_PS_Engagements, segment, PSErrorID.GeneralUnitsInvalid, engagementSegmentsDataTable.SEGMENT_MAX_UNITSColumn.ColumnName);
			result = false;
		}
		if (segment.SEGMENT_WORK < 0m)
		{
			error.AddRowErrorTag(5305946u, ULSCat.msoulscat_PS_Engagements, segment, PSErrorID.GeneralWorkInvalid, engagementSegmentsDataTable.SEGMENT_WORKColumn.ColumnName);
			result = false;
		}
		if (segment.SEGMENT_TYPE > 2 || segment.SEGMENT_TYPE < 0)
		{
			error.AddRowErrorTag(5305947u, ULSCat.msoulscat_PS_Engagements, segment, PSErrorID.GeneralInvalidColumnValue, engagementSegmentsDataTable.SEGMENT_TYPEColumn.ColumnName);
			result = false;
		}
		return result;
	}

	internal static bool ValidateEngagementCommentsRow(IPSError error, EngagementDataSet.EngagementCommentsRow comment)
	{
		if (comment == null)
		{
			error.AddGeneralErrorTag(5305948u, ULSCat.msoulscat_PS_Engagements, "EngagementCommentsRow", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		bool result = true;
		if ((comment.RowState & (DataRowState.Unchanged | DataRowState.Added)) == 0)
		{
			error.AddRowErrorTag(5305949u, ULSCat.msoulscat_PS_Engagements, comment, PSErrorID.GeneralInvalidDataRowState, comment.RowState);
			result = false;
		}
		return result;
	}

	private bool ValidateDataSet(EngagementDataSet eds)
	{
		bool result = true;
		if ((from r in EnumerateEngagements(eds)
			where r.RowState != DataRowState.Deleted
			select r).Any((EngagementDataSet.EngagementsRow r) => !ValidateEngagementsRow(_context.Error, r)))
		{
			result = false;
		}
		if ((from r in EnumerateEngagementSegments(eds)
			where r.RowState != DataRowState.Deleted
			select r).Any((EngagementDataSet.EngagementSegmentsRow r) => !ValidateEngagementSegmentsRow(_context.Error, r)))
		{
			result = false;
		}
		if ((from r in EnumerateEngagementComments(eds)
			where r.RowState != DataRowState.Deleted
			select r).Any((EngagementDataSet.EngagementCommentsRow r) => !ValidateEngagementCommentsRow(_context.Error, r)))
		{
			result = false;
		}
		return result;
	}

	private EngagementDataSet UpdateEngagementsCore(EngagementDataSet eds, bool canApproveEngagements, bool isResourcePlanMigration, ISet<Guid> engagementUidsToSubmit, bool conflictsAreErrors = false)
	{
		EngagementDataSet engagementDataSet = eds.Copy() as EngagementDataSet;
		EngagementDataSet engagementDataSet2 = (EngagementDataSet)engagementDataSet.GetChanges();
		if (engagementDataSet2 == null)
		{
			return null;
		}
		ISet<Guid> resUids = EnumerateResources(engagementDataSet2).ToSet();
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Read Resources and Engagement metadata");
		BatchResultForQuery<ResourceDataSet> batchResultForQuery = _context.Dal.Resource.ReadResourceTypes(sqlBatchRequest, resUids);
		BatchResultForQuery<EngagementDataSet> engagementMetaDataForChanges = GetEngagementMetaDataForChanges(sqlBatchRequest, engagementDataSet2);
		sqlBatchRequest.ProcessRequests();
		IDictionary<Guid, ResourceEngagements.UpdateError> dictionary = IdentifyEngagementsWithDeletedOrInvalidResources(engagementDataSet2, batchResultForQuery.DataSet, engagementMetaDataForChanges.DataSet);
		IEnumerable<EngagementChangeInfo> enumerable = EngagementChangeInfo.FromDataSet(eds, dictionary.Keys.ToSet(), engagementUidsToSubmit);
		ISet<Guid> egmtUidsToRead = enumerable.Select((EngagementChangeInfo change) => change.EngagementUid).ToSet();
		foreach (EngagementChangeInfo item in enumerable)
		{
			if (item.HasChanges)
			{
				ValidateEngagementChanges(_context.Error, item, canApproveEngagements);
			}
		}
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(7173449u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "UpdateEngagementsFor{0} has invalid set of changes", canApproveEngagements ? "Resources" : "Project");
			ProjectUsageLogging.ProjectUsageFailureLogTag(7434819u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "PSI", "Engagement changes are invalid.");
			return null;
		}
		if (!ValidateDataSet(eds))
		{
			return null;
		}
		IDictionary<Guid, ResourceEngagements.UpdateError> toGrow = new Dictionary<Guid, ResourceEngagements.UpdateError>();
		toGrow = toGrow.AppendDictionary(dictionary);
		EngagementDataSet engagementDataSet3 = WriteToDBAndReadLatest(enumerable, egmtUidsToRead, canApproveEngagements, isResourcePlanMigration, conflictsAreErrors, ref toGrow);
		if (engagementDataSet3 != null)
		{
			AddConflictErrorsToEngagementRows(engagementDataSet3, engagementDataSet, toGrow);
		}
		return engagementDataSet3;
	}

	internal EngagementDataSet ApplyWinprojEngagementsDataChangesOnTopOfDBData(EngagementDataSet winprojEgmtDataSet)
	{
		HashSet<Guid> egmtUids = new HashSet<Guid>();
		if (!(winprojEgmtDataSet.GetChanges() is EngagementDataSet engagementDataSet) || engagementDataSet.Engagements.Rows.Count == 0)
		{
			return winprojEgmtDataSet.Copy() as EngagementDataSet;
		}
		egmtUids = (from r in engagementDataSet.Engagements.OfType<EngagementDataSet.EngagementsRow>()
			select (r.RowState != DataRowState.Deleted) ? r.EGMT_UID : ((Guid)r["EGMT_UID", DataRowVersion.Original])).ToSet();
		EngagementDataSet engagementDataSet2 = _context.Dal.Engagement.ReadEngagementsMetaData(egmtUids);
		string[] array = new string[4] { "RES_UID", "STATUS", "EGMT_NAME", "EGMT_PROPOSED_CUSTOM_CONTOUR" };
		string[] array2 = new string[3] { "DRAFT_REV_COUNTER", "PROPOSED_REV_COUNTER", "COMMITTED_REV_COUNTER" };
		EngagementDataSet engagementDataSet3 = new EngagementDataSet();
		engagementDataSet3.Merge(engagementDataSet2.Engagements);
		DataTable changes;
		if ((changes = winprojEgmtDataSet.Engagements.GetChanges(DataRowState.Added)) != null)
		{
			engagementDataSet3.Merge(changes);
		}
		if ((changes = winprojEgmtDataSet.Engagements.GetChanges(DataRowState.Deleted | DataRowState.Modified)) != null)
		{
			foreach (EngagementDataSet.EngagementsRow item in changes as EngagementDataSet.EngagementsDataTable)
			{
				if (item.RowState == DataRowState.Deleted)
				{
					engagementDataSet3.Engagements.FindByEGMT_UID((Guid)item["EGMT_UID", DataRowVersion.Original])?.Delete();
					continue;
				}
				EngagementDataSet.EngagementsRow engagementsRow2 = engagementDataSet3.Engagements.FindByEGMT_UID(item.EGMT_UID);
				if (engagementsRow2 == null)
				{
					continue;
				}
				string[] array3 = array2;
				foreach (string columnName in array3)
				{
					SetReadOnlyColumn(engagementsRow2, columnName, item[columnName]);
				}
				engagementsRow2.AcceptChanges();
				string[] array4 = array;
				foreach (string columnName2 in array4)
				{
					if (!item.IsNull(columnName2))
					{
						engagementsRow2[columnName2] = item[columnName2];
					}
				}
			}
		}
		if ((changes = winprojEgmtDataSet.EngagementComments.GetChanges()) != null)
		{
			engagementDataSet3.Merge(changes);
		}
		if ((changes = winprojEgmtDataSet.Engagements.GetChanges()) != null)
		{
			EngagementDataSet.EngagementSegmentsRow[] rows = (from segRow in winprojEgmtDataSet.EngagementSegments.OfType<EngagementDataSet.EngagementSegmentsRow>()
				where egmtUids.Contains((segRow.RowState == DataRowState.Deleted) ? ((Guid)segRow["EGMT_UID", DataRowVersion.Original]) : segRow.EGMT_UID)
				select segRow).ToArray();
			engagementDataSet3.Merge(rows);
		}
		return engagementDataSet3;
	}

	internal static void SetReadOnlyColumn(DataRow row, string columnName, object value)
	{
		DataColumn dataColumn = row.Table.Columns[columnName];
		bool readOnly = dataColumn.ReadOnly;
		dataColumn.ReadOnly = false;
		row[dataColumn] = value;
		dataColumn.ReadOnly = readOnly;
	}

	private static Dictionary<Guid, ResourceEngagements.UpdateError> IdentifyEngagementsWithDeletedOrInvalidResources(EngagementDataSet changes, ResourceDataSet resources, EngagementDataSet engagements)
	{
		Microsoft.Office.Project.Server.Library.Resource.Type[] source = new Microsoft.Office.Project.Server.Library.Resource.Type[2]
		{
			Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource,
			Microsoft.Office.Project.Server.Library.Resource.Type.CAN_LOG_IN_MAXIMUM
		};
		Dictionary<Guid, ResourceEngagements.UpdateError> dictionary = new Dictionary<Guid, ResourceEngagements.UpdateError>();
		Dictionary<Guid, ResourceDataSet.ResourcesRow> dictionary2 = new Dictionary<Guid, ResourceDataSet.ResourcesRow>();
		if (changes == null)
		{
			return dictionary;
		}
		foreach (EngagementDataSet.EngagementsRow item in from r in EnumerateEngagements(changes)
			where r.RowState != DataRowState.Deleted
			select r)
		{
			ResourceDataSet.ResourcesRow resourcesRow;
			if ((resourcesRow = resources.Resources.FindByRES_UID(item.RES_UID)) == null)
			{
				dictionary[item.EGMT_UID] = ((item.RowState != DataRowState.Added && engagements.Engagements.FindByEGMT_UID(item.EGMT_UID) == null) ? ResourceEngagements.UpdateError.DeletedResourceAndEngagementConflict : ResourceEngagements.UpdateError.DeletedResourceConflict);
				continue;
			}
			int num = resourcesRow.RES_TYPE;
			if (num > 100)
			{
				num -= 100;
			}
			if (!source.Contains((Microsoft.Office.Project.Server.Library.Resource.Type)num))
			{
				dictionary2[item.EGMT_UID] = resourcesRow;
			}
		}
		if (dictionary2.Any())
		{
			string validTypesAsString = string.Join(", ", source.Select((Microsoft.Office.Project.Server.Library.Resource.Type type) => type.ToString()));
			throw new AggregateException(dictionary2.Select((KeyValuePair<Guid, ResourceDataSet.ResourcesRow> kvp) => new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Resource {0} with type '{1}' is invalid for engagement {2}. Valid types include {3}", kvp.Value.RES_UID, (Microsoft.Office.Project.Server.Library.Resource.Type)kvp.Value.RES_TYPE, kvp.Key, validTypesAsString))));
		}
		return dictionary;
	}

	private BatchResultForQuery<EngagementDataSet> GetEngagementMetaDataForChanges(ISqlBatchRequest batch, EngagementDataSet changes)
	{
		HashSet<Guid> engagementUids = new HashSet<Guid>();
		if (changes != null && changes.Engagements.Rows.Count > 0)
		{
			engagementUids = (from r in changes.Engagements.OfType<EngagementDataSet.EngagementsRow>()
				where r.RowState != DataRowState.Deleted
				select r.EGMT_UID).ToSet();
		}
		return _context.Dal.Engagement.ReadEngagementMetaData(batch, engagementUids);
	}

	internal static bool ValidateEngagementChanges(IPSError error, EngagementChangeInfo change, bool canApproveEngagements)
	{
		if (change.IsDelete)
		{
			return true;
		}
		if (canApproveEngagements)
		{
			return ValidateEngagementChangesForRM(error, change);
		}
		return ValidateEngagementChangesForPM(error, change);
	}

	private static bool ValidateEngagementChangesForRM(IPSError error, EngagementChangeInfo change)
	{
		if (change.IsCreate)
		{
			if (change.Status != ResourceEngagements.Status.Committed)
			{
				string name = string.Format(CultureInfo.InvariantCulture, "Approver can only create committed engagements. [Engagement: {0}].", new object[1] { change.EngagementUid });
				error.AddGeneralErrorTag(7673288u, ULSCat.msoulscat_PS_Engagements, name, (change.Status == ResourceEngagements.Status.Rejected) ? PSErrorID.EngagementStatusChangeNotValid : PSErrorID.EngagementStatusChangeNotPermitted);
				return false;
			}
			if (!change.HasContourChanges(ResourceEngagements.Status.Committed))
			{
				string name = string.Format(CultureInfo.InvariantCulture, "Approver must specify segments when creating an engagement. [Engagement: {0}].", new object[1] { change.EngagementUid });
				error.AddGeneralErrorTag(7673289u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementTimephasedDataMissing);
				return false;
			}
		}
		if ((!change.HasStatusChange && change.Status == ResourceEngagements.Status.Draft) || (change.HasStatusChange && change.OriginalStatus.Value == ResourceEngagements.Status.Draft))
		{
			string name = string.Format(CultureInfo.InvariantCulture, "Approver cannot {0} a draft engagement. [Engagement: {1}].", new object[2]
			{
				change.IsCreate ? "create" : "edit",
				change.EngagementUid
			});
			error.AddGeneralErrorTag(7673290u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		if (change.HasStatusChange && (change.Status == ResourceEngagements.Status.Draft || change.Status == ResourceEngagements.Status.Proposed))
		{
			string name = string.Format(CultureInfo.InvariantCulture, "The {0} status is invalid for an approver. [Engagement: {1}].", new object[2] { change.Status, change.EngagementUid });
			error.AddGeneralErrorTag(7673291u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementStatusChangeNotPermitted);
			return false;
		}
		if (change.HasContourChanges(ResourceEngagements.Status.Draft) || change.HasContourChanges(ResourceEngagements.Status.Proposed))
		{
			string name = string.Format(CultureInfo.InvariantCulture, "Approver cannot {0} draft or proposed contour. [Engagement: {1}].", new object[2]
			{
				change.IsCreate ? "set" : "edit",
				change.EngagementUid
			});
			error.AddGeneralErrorTag(7673292u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementTimephasedChangesNotPermitted);
			return false;
		}
		if (change.HasContourChanges(ResourceEngagements.Status.Committed) && change.Status != ResourceEngagements.Status.Committed)
		{
			string name = string.Format(CultureInfo.InvariantCulture, "Approver cannot edit committed contour without committing the engagement. [Engagement: {0}].", new object[1] { change.EngagementUid });
			error.AddGeneralErrorTag(7673293u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementTimephasedChangesNotValid);
			return false;
		}
		if (change.HasContourChanges(ResourceEngagements.Status.Committed) && !change.HasContour(ResourceEngagements.Status.Committed) && change.Status == ResourceEngagements.Status.Committed)
		{
			string name = string.Format(CultureInfo.InvariantCulture, "Cannot delete all segments in a contour. [Engagement: {0}].", new object[1] { change.EngagementUid });
			error.AddGeneralErrorTag(7673294u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementTimephasedChangesNotValid);
			return false;
		}
		return true;
	}

	private static bool ValidateEngagementChangesForPM(IPSError error, EngagementChangeInfo change)
	{
		if (change.HasStatusChange)
		{
			if (change.Status == ResourceEngagements.Status.Committed || change.Status == ResourceEngagements.Status.Rejected)
			{
				string name = string.Format(CultureInfo.InvariantCulture, "The {0} status is invalid for the requestor. [Engagement: {1}].", new object[2] { change.Status, change.EngagementUid });
				error.AddGeneralErrorTag(7673295u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementStatusChangeNotPermitted);
				return false;
			}
			if (change.Status == ResourceEngagements.Status.Draft)
			{
				string name = string.Format(CultureInfo.InvariantCulture, "Cannot revert to draft status once submitted. [Engagement: {0}].", new object[1] { change.EngagementUid });
				error.AddGeneralErrorTag(7673296u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementStatusChangeNotValid);
				return false;
			}
		}
		else if (change.HasResourceChange && change.Status != ResourceEngagements.Status.Draft && (change.Status != ResourceEngagements.Status.Proposed || !change.IsSubmit))
		{
			string name = string.Format(CultureInfo.InvariantCulture, "Must re-submit when changing the resource on the engagement. [Engagement: {0}].", new object[1] { change.EngagementUid });
			error.AddGeneralErrorTag(19142494u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementMustResubmitResourceChange);
			return false;
		}
		if (change.IsCreate)
		{
			if (change.Status != ResourceEngagements.Status.Draft && change.Status != ResourceEngagements.Status.Proposed)
			{
				string name = string.Format(CultureInfo.InvariantCulture, "Requestor can only create draft or proposed engagements [Engagement: {0}].", new object[1] { change.EngagementUid });
				error.AddGeneralErrorTag(7673297u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementStatusChangeNotPermitted);
				return false;
			}
			if (!change.HasContourChanges(ResourceEngagements.Status.Draft))
			{
				string name = string.Format(CultureInfo.InvariantCulture, "Requestor must specify a draft contour when creating an engagement [Engagement: {0}].", new object[1] { change.EngagementUid });
				error.AddGeneralErrorTag(7673298u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementTimephasedDataMissing);
				return false;
			}
		}
		if (change.HasContourChanges(ResourceEngagements.Status.Committed))
		{
			string name = string.Format(CultureInfo.InvariantCulture, "Requestor cannot {0} committed segments. [Engagement: {1}].", new object[2]
			{
				change.IsCreate ? "set" : "edit",
				change.EngagementUid
			});
			error.AddGeneralErrorTag(7673299u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementTimephasedChangesNotPermitted);
			return false;
		}
		if (change.HasContourChanges(ResourceEngagements.Status.Proposed))
		{
			string name = string.Format(CultureInfo.InvariantCulture, "Cannot {0} proposed segments. [Engagement: {1}].", new object[2]
			{
				change.IsCreate ? "set" : "edit",
				change.EngagementUid
			});
			error.AddGeneralErrorTag(7673300u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementTimephasedChangesNotValid);
			return false;
		}
		if (change.HasContourChanges(ResourceEngagements.Status.Draft) && !change.HasContour(ResourceEngagements.Status.Draft))
		{
			string name = string.Format(CultureInfo.InvariantCulture, "Cannot delete all segments in a contour. [Engagement: {0}].", new object[1] { change.EngagementUid });
			error.AddGeneralErrorTag(7673302u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementTimephasedChangesNotValid);
			return false;
		}
		return true;
	}

	private EngagementDataSet WriteToDBAndReadLatest(IEnumerable<EngagementChangeInfo> changes, ISet<Guid> egmtUidsToRead, bool canApproveEngagements, bool isResourcePlanMigration, bool conflictsAreErrors, ref IDictionary<Guid, ResourceEngagements.UpdateError> conflictsByEgmtUid)
	{
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		Dictionary<Guid, ResourceEngagements.UpdateError> conflictsByEgmtUidCopy = new Dictionary<Guid, ResourceEngagements.UpdateError>(conflictsByEgmtUid);
		Dictionary<EngagementChangeInfo.ChangeType, EngagementChangeInfo[]> dictionary = (from c in changes
			where c.Type != EngagementChangeInfo.ChangeType.None
			group c by c.Type).ToDictionary((IGrouping<EngagementChangeInfo.ChangeType, EngagementChangeInfo> grp) => grp.Key, (IGrouping<EngagementChangeInfo.ChangeType, EngagementChangeInfo> grp) => grp.ToArray());
		EngagementChangeInfo[] value;
		EngagementChangeInfo[] creates = (dictionary.TryGetValue(EngagementChangeInfo.ChangeType.Create, out value) ? value : new EngagementChangeInfo[0]);
		EngagementChangeInfo[] updates = (dictionary.TryGetValue(EngagementChangeInfo.ChangeType.Update, out value) ? value : new EngagementChangeInfo[0]);
		EngagementChangeInfo[] deletes = (dictionary.TryGetValue(EngagementChangeInfo.ChangeType.Delete, out value) ? value : new EngagementChangeInfo[0]);
		EngagementChangeInfo[] commentsOnly = (dictionary.TryGetValue(EngagementChangeInfo.ChangeType.CommentsOnly, out value) ? value : new EngagementChangeInfo[0]);
		ProjectUsageLogging.ProjectUsageLogTag(7673349u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "WriteToDBAndReadLatest", Guid.Empty, "CreatingEngagements", creates.Length, "DeletingEngagements", deletes.Length, "UpdatingEngagements", updates.Length + commentsOnly.Length);
		EngagementDataSet result = null;
		Dictionary<Guid, ResourceEngagements.UpdateError> conflicts = new Dictionary<Guid, ResourceEngagements.UpdateError>();
		string failureMessage = "Unexpected error saving engagement updates.";
		SPMonitoredScope val = new SPMonitoredScope("WriteToDBAndReadLatest", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			_context.Dal.Transact(delegate
			{
				ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Write Engagement Updates to DB");
				if (creates.Any())
				{
					_context.Dal.Engagement.AddEngagements(sqlBatchRequest, creates, creates.SelectMany((EngagementChangeInfo c) => c.GetRowsForCommentChanges()), isResourcePlanMigration, creates.Where((EngagementChangeInfo c) => c.IsSubmit).ToSet((EngagementChangeInfo c) => c.EngagementUid), delegate(BatchResultForQuery<DataSet> batchResult)
					{
						conflicts.AppendDictionary(GetConflictsFromDataSet(batchResult.DataSet));
					});
				}
				if (updates.Any())
				{
					_context.Dal.Engagement.UpdateEngagements(sqlBatchRequest, updates, updates.SelectMany((EngagementChangeInfo c) => c.GetRowsForCommentChanges()), updates.Where((EngagementChangeInfo c) => c.IsSubmit).ToSet((EngagementChangeInfo c) => c.EngagementUid), delegate(BatchResultForQuery<DataSet> batchResult)
					{
						conflicts.AppendDictionary(GetConflictsFromDataSet(batchResult.DataSet));
					});
				}
				EngagementDataSet.EngagementCommentsRow[] array = commentsOnly.SelectMany((EngagementChangeInfo c) => c.GetRowsForCommentChanges()).ToArray();
				if (array.Any())
				{
					_context.Dal.Engagement.AddEngagementComments(sqlBatchRequest, array);
				}
				if (deletes.Any())
				{
					_context.Dal.Engagement.DeleteEngagements(sqlBatchRequest, deletes.ToSet((EngagementChangeInfo ci) => ci.EngagementUid));
				}
				if (!isResourcePlanMigration)
				{
					BatchResultForQuery<EngagementDataSet> batchResultForQuery = null;
					batchResultForQuery = _context.Dal.Engagement.ReadEngagements(sqlBatchRequest, egmtUidsToRead);
					sqlBatchRequest.ProcessRequests();
					result = ((batchResultForQuery != null) ? batchResultForQuery.DataSet : new EngagementDataSet());
				}
				else
				{
					sqlBatchRequest.ProcessRequests();
					result = new EngagementDataSet();
				}
				conflictsByEgmtUidCopy.AppendDictionary(conflicts);
				if (conflictsAreErrors)
				{
					KeyValuePair<Guid, ResourceEngagements.UpdateError>[] array2 = conflictsByEgmtUidCopy.Where((KeyValuePair<Guid, ResourceEngagements.UpdateError> kvp) => kvp.Value != ResourceEngagements.UpdateError.None).ToArray();
					if (array2.Any())
					{
						KeyValuePair<Guid, ResourceEngagements.UpdateError> keyValuePair = array2[0];
						string name = string.Format(CultureInfo.InvariantCulture, "Engagement {0} encountered conflict {1}", new object[2]
						{
							keyValuePair.Key,
							keyValuePair.Value.ToString()
						});
						_context.AddGeneralErrorTag(19142495u, ULSCat.msoulscat_PS_Engagements, name, PSErrorID.EngagementSaveConflict, keyValuePair.Key, keyValuePair.Value.ToString());
						IEnumerable<EngagementSaveConflictException> innerExceptions = array2.Select((KeyValuePair<Guid, ResourceEngagements.UpdateError> kvp) => new EngagementSaveConflictException(kvp.Key, kvp.Value));
						failureMessage = "Save conflicts encountered while updating engagements. Aborting the update.";
						throw new AggregateException("One or more engagements encountered conflicts during update.", innerExceptions);
					}
				}
			}, delegate
			{
				ProjectUsageLogging.ProjectUsageFailureLogTag(7434820u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "WriteToDBAndReadLatest", failureMessage);
			}, IsolationLevel.Serializable);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		conflictsByEgmtUid.AppendDictionary(conflicts);
		ProjectUsageLogging.ProjectUsageLogTag(7434821u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "WriteToDBAndReadLatest", Guid.Empty, "ConflictsFound", conflictsByEgmtUid.Count);
		return result;
	}

	private static Dictionary<Guid, ResourceEngagements.UpdateError> GetConflictsFromDataSet(DataSet ds)
	{
		if (ds != null && ds.Tables.Count > 0)
		{
			return ds.Tables[0].Rows.OfType<DataRow>().ToDictionary((DataRow r) => (Guid)r["EGMT_UID"], (DataRow r) => (ResourceEngagements.UpdateError)(int)r["EGMT_CONFLICT"]);
		}
		return new Dictionary<Guid, ResourceEngagements.UpdateError>();
	}

	internal static ResourceEngagements.UpdateError GetDataIOConflictForEngagement(EngagementChangeInfo change, EngagementDataSet latestEDS, ResourceDataSet resources)
	{
		EngagementDataSet.EngagementsRow engagementsRow = latestEDS.Engagements.FindByEGMT_UID(change.EngagementUid);
		ResourceDataSet.ResourcesRow resourcesRow = null;
		if (change.EngagementRow != null && resources != null)
		{
			resourcesRow = resources.Resources.FindByRES_UID(change.EngagementRow.RES_UID);
		}
		if (!change.IsCreate && engagementsRow == null)
		{
			return ResourceEngagements.UpdateError.DeletedEngagementConflict;
		}
		if (engagementsRow != null && engagementsRow.STATUS == 3 && change.EngagementRow.STATUS == 3)
		{
			return ResourceEngagements.UpdateError.None;
		}
		if (resources != null && resourcesRow == null)
		{
			return ResourceEngagements.UpdateError.DeletedResourceConflict;
		}
		if (!change.IsCreate)
		{
			if (engagementsRow.COMMITTED_REV_COUNTER != change.EngagementRow.COMMITTED_REV_COUNTER)
			{
				if (change.HasContourChanges(ResourceEngagements.Status.Committed) || (change.HasStatusChange && change.Status == ResourceEngagements.Status.Rejected))
				{
					return ResourceEngagements.UpdateError.CommittedRevCounterMismatch;
				}
				if (change.HasContourChanges(ResourceEngagements.Status.Proposed))
				{
					return ResourceEngagements.UpdateError.StateChangeConflict;
				}
			}
			if (engagementsRow.PROPOSED_REV_COUNTER != change.EngagementRow.PROPOSED_REV_COUNTER)
			{
				if (change.HasContourChanges(ResourceEngagements.Status.Proposed))
				{
					return ResourceEngagements.UpdateError.ProposedRevCounterMismatch;
				}
				if (change.HasContourChanges(ResourceEngagements.Status.Committed) || (change.HasStatusChange && change.Status == ResourceEngagements.Status.Rejected))
				{
					return ResourceEngagements.UpdateError.StateChangeConflict;
				}
			}
			if (change.HasContourChanges(ResourceEngagements.Status.Draft) && engagementsRow.DRAFT_REV_COUNTER != change.EngagementRow.DRAFT_REV_COUNTER)
			{
				return ResourceEngagements.UpdateError.DraftRevCounterMismatch;
			}
		}
		return ResourceEngagements.UpdateError.None;
	}

	public EngagementDataSet UpdateEngagementsForProject(EngagementDataSet eds)
	{
		if (!eds.Engagements.HasColumn("EGMT_PROPOSED_CUSTOM_CONTOUR"))
		{
			DataColumn dataColumn = new DataColumn("EGMT_PROPOSED_CUSTOM_CONTOUR", typeof(bool), null, MappingType.Element);
			dataColumn.DefaultValue = false;
			eds.Engagements.Columns.Add(dataColumn);
		}
		if (!eds.Engagements.HasColumn("EGMT_COMMITTED_CUSTOM_CONTOUR"))
		{
			DataColumn dataColumn2 = new DataColumn("EGMT_COMMITTED_CUSTOM_CONTOUR", typeof(bool), null, MappingType.Element);
			dataColumn2.DefaultValue = false;
			eds.Engagements.Columns.Add(dataColumn2);
		}
		if (!eds.Engagements.HasColumn("EGMT_DRAFT_CUSTOM_CONTOUR"))
		{
			DataColumn dataColumn3 = new DataColumn("EGMT_DRAFT_CUSTOM_CONTOUR", typeof(bool), null, MappingType.Element);
			dataColumn3.DefaultValue = false;
			eds.Engagements.Columns.Add(dataColumn3);
		}
		eds = ApplyWinprojEngagementsDataChangesOnTopOfDBData(eds);
		ISet<Guid> engagementUidsToSubmit = ExtractSubmittedEngagementUidsAndRemoveProposedSegmentsFromWinprojDataset(eds);
		return UpdateEngagementsForProjectInternal(eds, "PSI", null, engagementUidsToSubmit, conflictsAreErrors: false);
	}

	internal static ISet<Guid> ExtractSubmittedEngagementUidsAndRemoveProposedSegmentsFromWinprojDataset(EngagementDataSet eds)
	{
		ISet<Guid> submitEngagements = new HashSet<Guid>();
		(from seg in eds.EngagementSegments.OfType<EngagementDataSet.EngagementSegmentsRow>()
			where seg.RowState == DataRowState.Added
			select seg).GroupBy((EngagementDataSet.EngagementSegmentsRow seg) => seg.EGMT_UID, (Guid key, IEnumerable<EngagementDataSet.EngagementSegmentsRow> segs) => new
		{
			Id = key,
			ProposedSegs = segs.Where((EngagementDataSet.EngagementSegmentsRow seg) => seg.SEGMENT_TYPE == 1).ToArray()
		}).Apply(result =>
		{
			EngagementDataSet.EngagementsRow engagementsRow = eds.Engagements.FindByEGMT_UID(result.Id);
			if (engagementsRow == null)
			{
				ULS.SendTraceTag(19142497u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Row from changes dataset not found in original dataset");
			}
			else
			{
				engagementsRow.EGMT_DRAFT_CUSTOM_CONTOUR = engagementsRow.EGMT_PROPOSED_CUSTOM_CONTOUR;
				if (result.ProposedSegs.Any())
				{
					submitEngagements.Add(result.Id);
				}
			}
			result.ProposedSegs.Apply(delegate(EngagementDataSet.EngagementSegmentsRow seg)
			{
				seg.RejectChanges();
			});
		});
		return submitEngagements;
	}

	private void ApplySchedulePropertyUpdates(DalDataAccess dataAccess, EngagementDataSet eds, TrackedUpdatesInfo<Guid>[] updates, ResourceEngagements.Status editableContourType)
	{
		if (updates == null || updates.Length == 0)
		{
			ULS.SendTraceTag(19142498u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "ApplySchedulePropertyUpdates called with no scheduling updates to apply.");
			return;
		}
		uint workPid;
		uint unitsPid;
		EngagementDataType engagementDataType;
		switch (editableContourType)
		{
		default:
			return;
		case ResourceEngagements.Status.Draft:
			workPid = 436207636u;
			unitsPid = 436207635u;
			engagementDataType = EngagementDataType.Draft;
			break;
		case ResourceEngagements.Status.Committed:
			workPid = 436207644u;
			unitsPid = 436207643u;
			engagementDataType = EngagementDataType.Committed;
			break;
		case ResourceEngagements.Status.Proposed:
			return;
		}
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		Lazy<HashSet<Guid>> lazy = new Lazy<HashSet<Guid>>(() => EnumerateEngagements(((EngagementDataSet)eds.GetChanges(DataRowState.Deleted)) ?? new EngagementDataSet()).ToSet((EngagementDataSet.EngagementsRow row) => (Guid)row["EGMT_UID", DataRowVersion.Original]));
		foreach (TrackedUpdatesInfo<Guid> trackedUpdatesInfo in updates)
		{
			EngagementDataSet.EngagementsRow engagementsRow = eds.Engagements.FindByEGMT_UID(trackedUpdatesInfo.UpdateTrackingId);
			if (engagementsRow == null)
			{
				if (!lazy.Value.Contains(trackedUpdatesInfo.UpdateTrackingId))
				{
					ULS.SendTraceTag(19142528u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "ApplySchedulePropertyUpdates(): Engagement {0} not found in the dataset while trying to apply updates.", trackedUpdatesInfo.UpdateTrackingId);
				}
				else
				{
					ULS.SendTraceTag(19142529u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "Attempting to update scheduling properties on engagement {0} which is being deleted in this update.", trackedUpdatesInfo.UpdateTrackingId);
				}
			}
			else
			{
				engagementDataSet.Engagements.ImportRow(engagementsRow);
			}
		}
		ProjectDal.DataEditCaching.FlushCache(_context);
		ProjectDal.DataEditCaching.SetCachingForRequest(_context, enable: true);
		_context.Dal.Engagement.PreloadDataEditInformation(engagementDataSet);
		Lazy<Microsoft.Office.Project.SvrDataEdit.SvrDataEdit> lazy2 = new Lazy<Microsoft.Office.Project.SvrDataEdit.SvrDataEdit>(() => new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dataAccess));
		Dictionary<Guid, SvrDoc> dictionary = _context.Dal.Engagement.SvrDocs ?? new Dictionary<Guid, SvrDoc>();
		foreach (TrackedUpdatesInfo<Guid> trackedUpdatesInfo2 in updates)
		{
			EngagementDataSet.EngagementsRow engagementsRow2 = eds.Engagements.FindByEGMT_UID(trackedUpdatesInfo2.UpdateTrackingId);
			if (engagementsRow2 == null)
			{
				continue;
			}
			if (!dictionary.TryGetValue(engagementsRow2.PROJ_UID, out var value))
			{
				value = (dictionary[engagementsRow2.PROJ_UID] = lazy2.Value.InitSvrEditForDoc(engagementsRow2.PROJ_UID, useProjectResources: false) as SvrDoc);
			}
			if (value == null)
			{
				ULS.SendTraceTag(19142530u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Unable to load SvrDoc for project {0} using DalDataAccess for {1} store. Is the project deleted?", engagementsRow2.PROJ_UID, dataAccess.store.SchemaName);
				throw new InvalidOperationException(string.Concat("Could not load project information for engagement ", engagementsRow2.EGMT_UID, " on proejct ", engagementsRow2.PROJ_UID));
			}
			if (engagementsRow2.RowState == DataRowState.Added)
			{
				value.CreateEngagement(engagementsRow2.EGMT_UID, engagementsRow2.RES_UID, engagementsRow2.PROJ_UID);
			}
			else
			{
				value.LoadEngagement(engagementsRow2.EGMT_UID);
			}
			EngagementNode engagementNode = value.GetEngagementContainer().FindEngagementNode(engagementsRow2.EGMT_UID);
			EngagementVersion version;
			if (engagementDataType == EngagementDataType.Committed && (version = engagementNode.GetVersion(engagementDataType)).Segments.Count == 0 && !(trackedUpdatesInfo2.Updates.Last() is EngagementTimephasedUpdate))
			{
				version.ImportContourFrom(engagementNode.GetVersion(EngagementDataType.Proposed));
			}
			TrackedUpdate[] updates2 = trackedUpdatesInfo2.Updates;
			foreach (TrackedUpdate trackedUpdate in updates2)
			{
				PropertyUpdate propUpdate;
				if ((propUpdate = trackedUpdate as PropertyUpdate) != null)
				{
					ApplyPropertyUpdateViaNC(engagementsRow2.EGMT_UID, value, propUpdate, engagementDataType);
					continue;
				}
				EngagementTimephasedUpdate timephasedUpdate;
				if ((timephasedUpdate = trackedUpdate as EngagementTimephasedUpdate) != null)
				{
					ApplyTimephasedUpdateViaNC(timephasedUpdate, value, engagementsRow2.EGMT_UID, workPid, unitsPid);
					continue;
				}
				ULS.SendTraceTag(19142531u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Monitorable, "Unknown Update type for engagement {0}: {1}", trackedUpdatesInfo2.UpdateTrackingId, trackedUpdate.GetType().Name);
			}
			ExtractSegmentDataForEngagement(value, engagementsRow2, editableContourType);
		}
	}

	private void ApplyPropertyUpdateViaNC(Guid egmtUid, SvrDoc doc, PropertyUpdate propUpdate, EngagementDataType egmtDataType)
	{
		if (!DalDataAccess.GetPIDForColumn(propUpdate.PropertyName, out var pid, out var entity))
		{
			string message = $"Attempting to change property {propUpdate.PropertyName} on engagement {egmtUid}, but the caller should never even allow this.";
			throw new InvalidOperationException(message);
		}
		if (entity != 8)
		{
			string message2 = $"Attempting to change property {propUpdate.PropertyName} on engagement {egmtUid}, but the propertyEntity is {entity} and does not apply to engagements.";
			throw new InvalidOperationException(message2);
		}
		EngagementContainer engagementContainer = doc.GetEngagementContainer();
		EngagementNode engagementNode = engagementContainer.FindEngagementNode(egmtUid);
		if (engagementNode == null)
		{
			ULS.SendTraceTag(19142534u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Could not find EngagementNode {0}", egmtUid);
			return;
		}
		PropertyUpdate<Guid> propertyUpdate;
		if (pid == 436207621 && (propertyUpdate = propUpdate as PropertyUpdate<Guid>) != null)
		{
			if (CheckSetDataResult(_context, engagementContainer.SetEngagementResourceGuid(egmtUid, propertyUpdate.NewValue, egmtDataType)))
			{
				return;
			}
			throw new InvalidOperationException(string.Concat("Failed updating the resource on engagement ", egmtUid, " to resource ", propertyUpdate.NewValue));
		}
		double num = 0.0;
		PropertyUpdate<decimal?> propertyUpdate2;
		object obj;
		if ((propertyUpdate2 = propUpdate as PropertyUpdate<decimal?>) != null)
		{
			obj = (num = (double)(propertyUpdate2.NewValue.HasValue ? propertyUpdate2.NewValue.Value : 0m));
			if (pid == 436207643 || pid == 436207635)
			{
				obj = num / 10000.0;
			}
		}
		else
		{
			PropertyUpdate<DateTime?> propertyUpdate3;
			if (!((propertyUpdate3 = propUpdate as PropertyUpdate<DateTime?>) != null))
			{
				throw new InvalidOperationException("Error updating engagement: Can't set property " + propUpdate.PropertyName);
			}
			if (!propertyUpdate3.NewValue.HasValue)
			{
				throw new InvalidOperationException("Invalid date");
			}
			obj = propertyUpdate3.NewValue.Value;
		}
		if (engagementNode != null && engagementNode.GetVersion(egmtDataType).CustomContour)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot edit scalar property when the {0} contour is customized (non-flat).", new object[1] { egmtDataType }));
		}
		if (CheckSetDataResult(_context, doc.SetData(entity, egmtUid, pid, obj)))
		{
			return;
		}
		ULS.SendTraceTag(19142537u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Failed setting property {0} of engagement {1} via NC.", propUpdate.PropertyName, egmtUid);
		throw new InvalidOperationException("Failed setting property " + propUpdate.PropertyName + " on engagement " + egmtUid);
	}

	private void ApplyTimephasedUpdateViaNC(EngagementTimephasedUpdate timephasedUpdate, SvrDoc doc, Guid egmtUid, uint workPid, uint unitsPid)
	{
		uint propertyID;
		double num;
		if (timephasedUpdate.UpdateType == EngagementTimephasedUpdateType.Units)
		{
			propertyID = unitsPid;
			num = timephasedUpdate.Value / 10000.0;
		}
		else
		{
			propertyID = workPid;
			num = timephasedUpdate.Value;
		}
		if (!CheckSetDataResult(_context, doc.SetPeriodData(8, egmtUid, propertyID, timephasedUpdate.Start, timephasedUpdate.End, num, fRollup: false, fDisableSlowTaskRecompution: true)))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Failed setting {0} timephased data for period {1}-{2} on engagement {3}", timephasedUpdate.UpdateType, timephasedUpdate.Start, timephasedUpdate.End, egmtUid);
			throw new InvalidOperationException(message);
		}
	}

	private void ExtractSegmentDataForEngagement(SvrDoc doc, EngagementDataSet.EngagementsRow egmtRow, ResourceEngagements.Status editableContourType)
	{
		if (!(egmtRow.Table.DataSet is EngagementDataSet engagementDataSet))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "EngagementRow for engagement {0} does not belong to an EngagementDataSet. Cannot extract segment data.", new object[1] { egmtRow.EGMT_UID }));
		}
		(from seg in egmtRow.GetEngagementSegmentsRows()
			where seg.SEGMENT_TYPE == (byte)editableContourType
			select seg).Apply(delegate(EngagementDataSet.EngagementSegmentsRow row)
		{
			row.Delete();
		});
		IEngagementData dataForEngagement = doc.GetDataForEngagement(egmtRow.EGMT_UID);
		List<EngagementSegment> list;
		if (editableContourType == ResourceEngagements.Status.Draft)
		{
			list = dataForEngagement.draftSegments;
			egmtRow.EGMT_DRAFT_CUSTOM_CONTOUR = dataForEngagement.draftCustomContour;
		}
		else
		{
			list = dataForEngagement.committedSegments;
			egmtRow.EGMT_COMMITTED_CUSTOM_CONTOUR = dataForEngagement.committedCustomContour;
		}
		foreach (EngagementSegment item in list)
		{
			EngagementDataSet.EngagementSegmentsRow engagementSegmentsRow = engagementDataSet.EngagementSegments.NewEngagementSegmentsRow();
			engagementSegmentsRow.EGMT_UID = egmtRow.EGMT_UID;
			engagementSegmentsRow.SEGMENT_TYPE = (byte)editableContourType;
			engagementSegmentsRow.SEGMENT_START_DATE = item.Start;
			engagementSegmentsRow.SEGMENT_FINISH_DATE = item.Finish;
			engagementSegmentsRow.SEGMENT_MAX_UNITS = (decimal)item.Units;
			engagementSegmentsRow.SEGMENT_WORK = (decimal)item.Work;
			engagementDataSet.EngagementSegments.AddEngagementSegmentsRow(engagementSegmentsRow);
		}
	}

	public EngagementDataSet UpdateEngagementsForProject(EngagementDataSet eds, TrackedUpdatesInfo[] schedulePropertyUpdates, Guid[] engagementUIDsToSubmit)
	{
		return UpdateEngagementsForProjectInternal(eds, "CSOM", schedulePropertyUpdates, engagementUIDsToSubmit.ToSet(), conflictsAreErrors: true);
	}

	private EngagementDataSet UpdateEngagementsForProjectInternal(EngagementDataSet eds, string source, TrackedUpdatesInfo[] schedulePropertyUpdates, ISet<Guid> engagementUidsToSubmit, bool conflictsAreErrors)
	{
		SvrDoc.SetDataEditCaching(_context, enable: true);
		int projectCount = 0;
		int resourceCount = 0;
		int engagementCount = 0;
		GetEdsUsageStatistics(eds.GetChanges() as EngagementDataSet, out projectCount, out resourceCount, out engagementCount);
		ProjectUsageLogging.ProjectUsageLogTag(19142538u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, source, Guid.Empty, "UpdateType", "ByProject", "NumberOfProjects", projectCount, "NumberOfResources", resourceCount, "NumberOfEngagements", engagementCount, "User", _context.ResId);
		ThrowIfEngagementsFeatureDisabled();
		if (!CanUpdateEngagementsForProject(_context.Security, _context.Error, eds))
		{
			return null;
		}
		if (schedulePropertyUpdates != null && schedulePropertyUpdates.Length > 0)
		{
			DalDataAccess dataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.WorkingStore);
			ApplySchedulePropertyUpdates(dataAccess, eds, schedulePropertyUpdates.OfType<TrackedUpdatesInfo<Guid>>().ToArray(), ResourceEngagements.Status.Draft);
		}
		EngagementDataSet result = UpdateEngagementsCore(eds, canApproveEngagements: false, isResourcePlanMigration: false, engagementUidsToSubmit, conflictsAreErrors);
		ProjectUsageLogging.ProjectUsageSuccessLogTag(19142539u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, source);
		return result;
	}

	public EngagementDataSet UpdateEngagementsForResources(EngagementDataSet eds)
	{
		return UpdateEngagementsForResources(eds, null, "PSI", conflictsAreErrors: false);
	}

	public EngagementDataSet UpdateEngagementsForResources(EngagementDataSet eds, TrackedUpdatesInfo[] schedulePropertyUpdates)
	{
		return UpdateEngagementsForResources(eds, schedulePropertyUpdates, "CSOM", conflictsAreErrors: true);
	}

	private EngagementDataSet UpdateEngagementsForResources(EngagementDataSet eds, TrackedUpdatesInfo[] schedulePropertyUpdates, string caller, bool conflictsAreErrors)
	{
		int projectCount = 0;
		int resourceCount = 0;
		int engagementCount = 0;
		GetEdsUsageStatistics(eds.GetChanges() as EngagementDataSet, out projectCount, out resourceCount, out engagementCount);
		ProjectUsageLogging.ProjectUsageLogTag(7434824u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, caller, Guid.Empty, "UpdateType", "ByResource", "NumberOfProjects", projectCount, "NumberOfResources", resourceCount, "NumberOfEngagements", engagementCount, "User", _context.ResId);
		ThrowIfEngagementsFeatureDisabled();
		IEnumerable<Guid> additionalResourceUids = null;
		if (schedulePropertyUpdates != null)
		{
			additionalResourceUids = schedulePropertyUpdates.SelectMany((TrackedUpdatesInfo upd) => from prop in upd.Updates.OfType<PropertyUpdate<Guid>>()
				where prop.PropertyName == "RES_UID"
				select prop.NewValue).ToArray();
		}
		if (!CanUpdateEngagementsForResources(_context.Security, _context.Error, eds, additionalResourceUids))
		{
			return null;
		}
		if (!eds.Engagements.HasColumn("EGMT_DRAFT_CUSTOM_CONTOUR"))
		{
			DataColumn dataColumn = new DataColumn("EGMT_DRAFT_CUSTOM_CONTOUR", typeof(bool), null, MappingType.Element);
			dataColumn.DefaultValue = false;
			eds.Engagements.Columns.Add(dataColumn);
		}
		if (schedulePropertyUpdates != null && schedulePropertyUpdates.Length > 0)
		{
			DalDataAccess dataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
			ApplySchedulePropertyUpdates(dataAccess, eds, schedulePropertyUpdates.OfType<TrackedUpdatesInfo<Guid>>().ToArray(), ResourceEngagements.Status.Committed);
		}
		EngagementDataSet result = UpdateEngagementsCore(eds, canApproveEngagements: true, isResourcePlanMigration: false, null, conflictsAreErrors);
		ProjectUsageLogging.ProjectUsageSuccessLogTag(7434825u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Engagement, "PSI");
		return result;
	}

	public EngagementDataSet ReadTimephasedDataForEngagements(Guid[] engagementUIDs, DateTime rangeStart, DateTime rangeEnd, TimeScaleClass.TimeScale timescale, ResourceEngagements.Status[] contourTypes)
	{
		if (contourTypes == null || contourTypes.Length == 0)
		{
			_context.Error.SendTraceTag(19142540u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "ReadTimephasedDataForEngagements expects 1 or more contour types.");
			return null;
		}
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Engagement Metadata for permission checks while reading timephased data");
		BatchResultForQuery<EngagementDataSet> batchResultForQuery = _context.Dal.Engagement.ReadEngagementMetaData(sqlBatchRequest, engagementUIDs.ToSet());
		sqlBatchRequest.ProcessRequests();
		IEnumerable<EngagementDataSet.EngagementsRow> noPermissionEngagementRows;
		if (contourTypes.Any((ResourceEngagements.Status status) => status == ResourceEngagements.Status.Draft))
		{
			if (!CanReadEngagementsForProjects(_context.Security, _context.Error, "ReadTimephasedDataForEngagements", EnumerateProjects(batchResultForQuery.DataSet).ToSet()))
			{
				_context.Error.SendTraceTag(19142541u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "ReadTimephasedDataForEngagements called with engagements caller isn't permitted to read.");
				return null;
			}
		}
		else if (!CanReadEngagements(_context.Security, _context.Error, "ReadTimephasedDataForEngagements", batchResultForQuery.DataSet, out noPermissionEngagementRows))
		{
			_context.Error.SendTraceTag(19142542u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "ReadTimephasedDataForEngagements called with engagements caller isn't permitted to read: {0}", string.Join(", ", noPermissionEngagementRows.Select((EngagementDataSet.EngagementsRow r) => r.EGMT_UID)));
			return null;
		}
		TimephasedIntervals timephasedIntervals = null;
		AddTimephasedDataToEngagementDataSet(batchResultForQuery.DataSet, ref timephasedIntervals, rangeStart, rangeEnd, timescale, contourTypes, null, null);
		return batchResultForQuery.DataSet;
	}

	public void AddTimephasedDataToEngagementDataSet(EngagementDataSet eds, ref TimephasedIntervals timephasedIntervals, DateTime startDate, DateTime endDate, TimeScaleClass.TimeScale timeScale, ResourceEngagements.Status[] contourTypes, DalDataAccess dataAccess, Dictionary<Guid, SvrDoc> projSvrDocs)
	{
		if (eds == null)
		{
			_context.Error.SendTraceTag(19142543u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "DataSet sent for adding the timephased data is null");
			return;
		}
		if (startDate.Equals(EngagementsBaseQueryInfo.MinimumDateRangeFrom) || endDate.Equals(EngagementsBaseQueryInfo.MaximumDateRangeTo))
		{
			_context.Error.SendTraceTag(19142544u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Invalid date range sent for populating the timephased data for engagements");
			return;
		}
		Admin admin = new Admin(_context);
		timephasedIntervals = new TimephasedIntervals(startDate, endDate.GetEndOfDay(), timeScale, (DayOfWeek)admin.GetFirstDayOfWeek());
		if (dataAccess == null)
		{
			dataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.WorkingStore);
		}
		if (projSvrDocs == null)
		{
			projSvrDocs = new Dictionary<Guid, SvrDoc>();
		}
		Microsoft.Office.Project.SvrDataEdit.SvrDataEdit svrDataEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dataAccess);
		_context.Dal.Engagement.PreloadDataEditInformation(eds);
		foreach (EngagementDataSet.EngagementsRow engagement in eds.Engagements)
		{
			Guid pROJ_UID = engagement.PROJ_UID;
			Guid eGMT_UID = engagement.EGMT_UID;
			SvrDoc value = null;
			if (!projSvrDocs.TryGetValue(pROJ_UID, out value))
			{
				value = (projSvrDocs[pROJ_UID] = svrDataEdit.InitSvrEditForDoc(pROJ_UID, useProjectResources: false) as SvrDoc);
			}
			if (value == null)
			{
				_context.Error.SendTraceTag(19142545u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Cannot load the project {0} while adding timephased data for engagement {1} in EngagementDataSet", pROJ_UID, eGMT_UID);
				continue;
			}
			IEngagementData dataForEngagement = value.GetDataForEngagement(eGMT_UID);
			if (dataForEngagement == null)
			{
				_context.Error.SendTraceTag(19142546u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Cannot get the data for the engagement {0} in project {1}", eGMT_UID, pROJ_UID);
				break;
			}
			foreach (ResourceEngagements.Status contourType in contourTypes)
			{
				AddTimephasedRows(eds.EngagementSegments, timephasedIntervals, new TimephasedEngagementData(value, dataForEngagement, contourType));
			}
		}
	}

	internal static void AddTimephasedRows(EngagementDataSet.EngagementSegmentsDataTable segmentsTable, TimephasedIntervals timephasedIntervals, ITimephasedEngagementData timephasedEngagementData)
	{
		if (segmentsTable == null)
		{
			throw new ArgumentNullException("segmentsTable");
		}
		if (timephasedEngagementData == null)
		{
			throw new ArgumentNullException("timephasedEngagementData");
		}
		foreach (TimephasedInterval timephasedInterval in timephasedIntervals)
		{
			object work = timephasedEngagementData.GetWork(timephasedInterval.IntervalStart, timephasedInterval.IntervalEnd);
			object units = timephasedEngagementData.GetUnits(timephasedInterval.IntervalStart, timephasedInterval.IntervalEnd);
			EngagementDataSet.EngagementSegmentsRow engagementSegmentsRow = segmentsTable.NewEngagementSegmentsRow();
			engagementSegmentsRow.EGMT_UID = timephasedEngagementData.EngagementUid;
			engagementSegmentsRow.SEGMENT_START_DATE = timephasedInterval.IntervalStart;
			engagementSegmentsRow.SEGMENT_FINISH_DATE = timephasedInterval.IntervalEnd;
			engagementSegmentsRow.SEGMENT_TYPE = (byte)timephasedEngagementData.ContourType;
			engagementSegmentsRow.SEGMENT_WORK = ((work == null) ? 0m : System.Convert.ToDecimal(work));
			engagementSegmentsRow.SEGMENT_MAX_UNITS = ((units == null) ? 0m : System.Convert.ToDecimal(units));
			segmentsTable.AddEngagementSegmentsRow(engagementSegmentsRow);
		}
	}

	internal static EngagementDataSet.EngagementsRow ToEngagementsRow(EngagementDataSet eds, DataSet resPlanDS, Guid projectUid, AssnNode rpaNode)
	{
		ULS.SendTraceTag(7119261u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration: Adding engagement row for Project: {0}, Resource: {1}", rpaNode.projGuid, rpaNode.rscGuid);
		EngagementDataSet.EngagementsRow engagementsRow = eds.Engagements.NewEngagementsRow();
		engagementsRow.PROJ_UID = projectUid;
		engagementsRow.EGMT_UID = rpaNode.guid;
		engagementsRow.RES_UID = rpaNode.rscGuid;
		engagementsRow.EGMT_NAME = string.Empty;
		DataRow row = resPlanDS.Tables[0].AsEnumerable().Single((DataRow dataRow) => (Guid)dataRow["RES_UID"] == rpaNode.rscGuid && (Guid)dataRow["PROJ_UID"] == projectUid);
		engagementsRow.CREATED_DATE = row.Field<DateTime>("CREATED_DATE");
		engagementsRow.LAST_MODIFIED_DATE = row.Field<DateTime>("MOD_DATE");
		engagementsRow.LAST_MODIFIED_BY_RES_UID = row.Field<Guid>("WRES_UID");
		engagementsRow.STATUS = (byte)((rpaNode.bookingType != 0) ? 1 : 0);
		eds.Engagements.AddEngagementsRow(engagementsRow);
		ULS.SendTraceTag(7119262u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration: Added engagement row for Project: {0}, Resource: {1}", rpaNode.projGuid, rpaNode.rscGuid);
		return engagementsRow;
	}

	internal static void AddSegmentsToEngagementDataSet(EngagementDataSet eds, Guid engagementUid, ResourceEngagements.Status segmentType, IList<EngagementSegment> segments, Guid projUid, Guid resourceUid)
	{
		ULS.SendTraceTag(7119263u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration: Adding segment rows for Project: {0}, Resource: {1}", projUid, resourceUid);
		foreach (EngagementSegment segment in segments)
		{
			EngagementDataSet.EngagementSegmentsRow engagementSegmentsRow = eds.EngagementSegments.NewEngagementSegmentsRow();
			engagementSegmentsRow.EGMT_UID = engagementUid;
			engagementSegmentsRow.SEGMENT_TYPE = (byte)segmentType;
			engagementSegmentsRow.SEGMENT_START_DATE = segment.Start;
			engagementSegmentsRow.SEGMENT_FINISH_DATE = segment.Finish;
			engagementSegmentsRow.SEGMENT_WORK = (decimal)segment.Work;
			engagementSegmentsRow.SEGMENT_MAX_UNITS = (decimal)segment.Units;
			eds.EngagementSegments.AddEngagementSegmentsRow(engagementSegmentsRow);
		}
		ULS.SendTraceTag(7119264u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration: Added segment rows for Project: {0}, Resource: {1}", projUid, resourceUid);
	}

	private static string GetSerializedErrorInfo(string errorIdStr, string errorDescStr)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("ErrorId", errorIdStr);
		dictionary.Add("ErrorDesc", errorDescStr);
		Dictionary<string, string> obj = dictionary;
		return PSUtility.SerializeObjectToJson(obj, null);
	}

	public bool MigrateResPlanForProject(Guid projectUid)
	{
		DataSet projectDataForResPlanMigrationForProject = _context.Dal.Engagement.GetProjectDataForResPlanMigrationForProject(projectUid);
		return MigrateResourcePlan(projectUid, projectDataForResPlanMigrationForProject);
	}

	public DataSet GetResPlanMigrateInfoForProject(Guid projectUid)
	{
		if (!IsResourceEngagementsFeatureEnabled(_context))
		{
			return null;
		}
		return _context.Dal.Engagement.GetResourcePlanMigrateInfo(projectUid);
	}

	public ResourcePlanMigrationStatusSummary GetResourcePlanMigrationStatusSummary()
	{
		int totalResourcePlanCount = -1;
		int migratedResourcePlanCount = -1;
		_context.Dal.Engagement.GetResourcePlanMigrationStatusSummary(out totalResourcePlanCount, out migratedResourcePlanCount);
		return new ResourcePlanMigrationStatusSummary(isStatusAvailable: true, totalResourcePlanCount, migratedResourcePlanCount);
	}

	public bool MigrateResourcePlan(Guid projectUid, DataSet resPlanData)
	{
		if (!IsResourceEngagementsFeatureEnabled(_context))
		{
			_context.Error.AddGeneralErrorTag(16848912u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Resource Plan Migration: Engagements not turned on", PSErrorID.GeneralInvalidOperation);
			ULS.SendTraceTag(8157215u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Resource Plan Migration: Engagements not turned on");
			return false;
		}
		DataSet resourcePlanMigrateInfo = _context.Dal.Engagement.GetResourcePlanMigrateInfo(projectUid);
		if (resourcePlanMigrateInfo.Tables[0].Rows[0].Field<int>("RESPLAN_IS_MIGRATED") == 1)
		{
			ULS.SendTraceTag(8157216u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "Resource Plan Migration: Project {0} was already migrated", projectUid);
			return true;
		}
		string errorInfo;
		bool flag = MigrateResourcePlanInternal(projectUid, resPlanData, out errorInfo);
		if (!flag)
		{
			_context.Dal.Engagement.UpdateResourcePlanMigrateStatus(projectUid, status: false, errorInfo);
		}
		return flag;
	}

	private bool MigrateResourcePlanInternal(Guid projectUid, DataSet resPlanData, out string errorInfo)
	{
		string errorIdStr = EngagementConstants.MigrateResPlanError.None.ToString("G");
		string errorDescStr = string.Empty;
		try
		{
			EngagementDataSet engagementDataSet = new EngagementDataSet();
			EngagementDataSet engagementDataSet2 = new EngagementDataSet();
			SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.PublishedStore, clearErrors: false);
			if (!CanMigrateResourcePlanForProject(_context.Security, _context.Error, projectUid))
			{
				_context.Error.SendTraceTag(7119265u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "User does not have permission to update the engagement for Project: {0}", projectUid);
				errorIdStr = EngagementConstants.MigrateResPlanError.AccessDenied.ToString("G");
				errorInfo = GetSerializedErrorInfo(errorIdStr, errorDescStr);
				return false;
			}
			Guid[] array = svrDataEditSRA.ReadResourcesInResourcePlan(projectUid);
			if (array == null || !array.Any())
			{
				_context.Error.SendTraceTag(7119266u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "No resource plans to migrate for Project: {0}", projectUid);
			}
			else
			{
				_context.Error.SendTraceTag(7119267u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration start for Project: {0}", projectUid);
				SvrDoc svrDoc = new SvrDoc(projectUid, svrDataEditSRA.DataAccess, svrDataEditSRA.global);
				EngagementContainer engagementContainer = svrDoc.GetEngagementContainer();
				ResourcePlanAssnCntr resourcePlanAssnCntr = new ResourcePlanAssnCntr(svrDoc, svrDataEditSRA.global);
				ISet<Guid> set = new HashSet<Guid>();
				Guid[] array2 = array;
				foreach (Guid guid in array2)
				{
					_context.Error.SendTraceTag(7119296u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration start for Resource : {0}", guid);
					AssnNode assnNode = resourcePlanAssnCntr.FindResourcePlanAssnNode(guid);
					if (assnNode == null || assnNode.remainingWorkContour == null)
					{
						_context.Error.SendTraceTag(7668317u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "No resource plan assignments found for Resource: {0} in Project: {1}", guid, projectUid);
						continue;
					}
					EngagementDataSet eds = ((assnNode.bookingType == 0) ? engagementDataSet2 : engagementDataSet);
					if (Guid.Empty == AddResourcePlanAssignmentToEngagementDataSet(eds, projectUid, guid, assnNode, engagementContainer, resPlanData))
					{
						set.Add(guid);
						_context.Error.SendTraceTag(7668318u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "No resource plan assignments found for Resource: {0} in Project: {1}", guid, projectUid);
					}
					if (set.Count > 0)
					{
						errorIdStr = EngagementConstants.MigrateResPlanError.MissingResources.ToString("G");
						errorDescStr = string.Join(",", set);
					}
				}
			}
			errorInfo = GetSerializedErrorInfo(errorIdStr, errorDescStr);
			return MigrateEngagementDataInternal(projectUid, engagementDataSet, engagementDataSet2, ref errorInfo);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(7119297u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Resource Plan Migration error for Project: {0}. Exception: {1}", projectUid, ex.Message);
			_context.Error.SendExceptionTag(7119298u, ULSCat.msoulscat_PS_Engagements, ex);
			errorIdStr = EngagementConstants.MigrateResPlanError.Unknown.ToString("G");
			errorDescStr = ex.Message;
			errorInfo = GetSerializedErrorInfo(errorIdStr, errorDescStr);
			return false;
		}
	}

	internal static Guid AddResourcePlanAssignmentToEngagementDataSet(EngagementDataSet eds, Guid projectUid, Guid resourceUid, AssnNode rpaNode, EngagementContainer engagementContainer, DataSet resPlanDS)
	{
		ULS.SendTraceTag(7119299u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration: Getting engagement data for Project: {0}, Resource: {1}", projectUid, resourceUid);
		try
		{
			EngagementNode engagementNode = new EngagementNode(rpaNode.guid, resourceUid, projectUid, engagementContainer.GetCalendarFunctionality(resourceUid));
			engagementNode.Status = ResourceEngagements.Status.Draft;
			EngagementVersion version = engagementNode.GetVersion(EngagementDataType.Draft);
			version.Contour = rpaNode.remainingWorkContour;
			if (rpaNode.remainingExceptions != null)
			{
				version.Exceptions = rpaNode.remainingExceptions;
			}
			((Int64Contour)version.Contour).startDate = rpaNode.dtStart;
			((Int64Contour)version.Contour).finishDate = rpaNode.dtFinish;
			engagementNode.ContoursToSegments();
			IEngagementData engagementData = engagementNode.GetEngagementData();
			if (engagementData.draftSegments.Count == 0)
			{
				return Guid.Empty;
			}
			EngagementDataSet.EngagementsRow engagementsRow = ToEngagementsRow(eds, resPlanDS, projectUid, rpaNode);
			AddSegmentsToEngagementDataSet(eds, engagementNode.guid, (rpaNode.bookingType != 0) ? ResourceEngagements.Status.Draft : ResourceEngagements.Status.Committed, engagementData.draftSegments, projectUid, resourceUid);
			ULS.SendTraceTag(7119300u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration: Successfully got engagement data for Project: {0}, Resource: {1}", projectUid, resourceUid);
			return engagementsRow.EGMT_UID;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8157217u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Resource Plan Migration: NC error for Project: {0}. Resource:{1} Exception: {2}", projectUid, resourceUid, ex.Message);
			ULS.SendExceptionTag(8157218u, ULSCat.msoulscat_PS_Engagements, ex);
			return Guid.Empty;
		}
	}

	internal bool MigrateEngagementDataInternal(Guid projectUid, EngagementDataSet edsProposed, EngagementDataSet edsCommitted, ref string errorInfo)
	{
		try
		{
			_context.Error.SendTraceTag(7119301u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration database updates start for Project : {0}", projectUid);
			_context.Dal.BeginTransaction(IsolationLevel.Serializable);
			if ((edsProposed.Engagements.Count != 0 && UpdateEngagementsCore(edsProposed, canApproveEngagements: false, isResourcePlanMigration: true, EnumerateEngagements(edsProposed).ToSet((EngagementDataSet.EngagementsRow egmt) => egmt.EGMT_UID)) == null) || (edsCommitted.Engagements.Count != 0 && UpdateEngagementsCore(edsCommitted, canApproveEngagements: true, isResourcePlanMigration: true, null) == null))
			{
				_context.Error.SendTraceTag(7373131u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Resource Plan Migration failed for Project: {0}", projectUid);
				_context.Dal.RollbackTransaction();
				return false;
			}
			if (!UpdateProjectMigrateStatus(projectUid, errorInfo))
			{
				_context.Error.SendTraceTag(7373132u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Resource Plan Migration failed in updating migration status for Project: {0}", projectUid);
				_context.Dal.RollbackTransaction();
				return false;
			}
			if (!UpdateProjectUtilizationSetting(projectUid))
			{
				_context.Error.SendTraceTag(7868930u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.High, "Resource Plan Migration failed in updating project utilization status for Project: {0}", projectUid);
				_context.Dal.RollbackTransaction();
				return false;
			}
			UpdateReportingResourcePlanData(projectUid);
			_context.Dal.CommitTransaction();
			_context.Error.SendTraceTag(7119302u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration successfully completed Project : {0}", projectUid);
			return true;
		}
		catch (Exception ex)
		{
			string errorIdStr = EngagementConstants.MigrateResPlanError.Unknown.ToString("G");
			if (ex is SqlException)
			{
				errorIdStr = EngagementConstants.MigrateResPlanError.DatabaseError.ToString("G");
			}
			_context.Error.SendTraceTag(7119303u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Resource Plan Migration error for Project: {0}. Exception: {1}", projectUid, ex.Message);
			_context.Error.SendExceptionTag(7119304u, ULSCat.msoulscat_PS_Engagements, ex);
			_context.Dal.RollbackTransaction();
			errorInfo = GetSerializedErrorInfo(errorIdStr, ex.Message);
			return false;
		}
	}

	private bool UpdateProjectMigrateStatus(Guid projectUid, string errorInfo)
	{
		_context.Error.SendTraceTag(7373133u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration: Updating Resource Plan Status for Project : {0}", projectUid);
		if (_context.Dal.Engagement.UpdateResourcePlanMigrateStatus(projectUid, status: true, errorInfo) != 0)
		{
			_context.Error.SendTraceTag(7373134u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Resource Plan Migration: Failed in Updating Resource Plan Status for Project : {0}", projectUid);
			return false;
		}
		return true;
	}

	private bool UpdateProjectUtilizationSetting(Guid projectUid)
	{
		_context.Error.SendTraceTag(7868931u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Resource Plan Migration: Updating Project Utilization Setting for Project : {0}", projectUid);
		if (_context.Dal.Engagement.UpdateProjectUtilizationSetting(projectUid) != 0)
		{
			_context.Error.SendTraceTag(7868932u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.High, "Resource Plan Migration: Failed in Updating Project Utilization Setting for Project : {0}", projectUid);
			return false;
		}
		return true;
	}

	private void UpdateReportingResourcePlanData(Guid projectUid)
	{
		_context.Error.SendTraceTag(7373135u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Resource Plan Migration: Deleting Resource Plan Data for Project : {0}", projectUid);
		_context.Dal.Reporting.ReportingProject.DeleteResourcePlan(projectUid);
	}

	public string RejectResourceRequests(Guid[] engagementUids, string lastChangeNumber, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, string comment)
	{
		ProjectUsageLogging.ProjectUsageLogTag(7434826u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Reject, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "NumberOfEngagements", (engagementUids != null) ? engagementUids.Length : 0, "CommentLength", (!string.IsNullOrEmpty(comment)) ? comment.Length : 0, "User", _context.ResId);
		if (engagementUids == null || engagementUids.Length == 0)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(7434827u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Reject, ProjectUsageLogging.Entity.Engagement, "PWA", "No engagements were identified");
			return null;
		}
		EngagementDataSet engagementDataSet = _context.Dal.Engagement.ReadEngagementWithDataByDay(engagementUids.ToSet());
		if (engagementDataSet == null || engagementDataSet.Engagements == null)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(7434828u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Reject, ProjectUsageLogging.Entity.Engagement, "PWA", "The engagements dataset was empty");
			return null;
		}
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		foreach (Guid guid in engagementUids)
		{
			EngagementDataSet.EngagementsRow engagementsRow = engagementDataSet.Engagements.FindByEGMT_UID(guid);
			if (engagementsRow == null)
			{
				dictionary.Add(guid, 134217761);
				continue;
			}
			dictionary.Add(guid, 0);
			if (engagementsRow.STATUS == 2)
			{
				ULS.SendTraceTag(7917826u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Editing a draft engagement ({0}) from resource requests page should not be possible.", guid);
				continue;
			}
			engagementsRow.STATUS = 3;
			engagementsRow.EGMT_COMMITTED_CUSTOM_CONTOUR = false;
			_context.Error.SendTraceTag(6333316u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "The status for [EngagementUid : {0}] was changed to: {1}", engagementsRow.EGMT_UID, engagementsRow.STATUS);
		}
		AddEngagementComment(engagementDataSet, comment);
		EngagementDataSet engagementDataSet2 = UpdateEngagementsForResources(engagementDataSet);
		if (engagementDataSet2 == null)
		{
			ULS.SendTraceTag(7917827u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Monitorable, "PWA: Reject failed, returned empty dataset.");
		}
		ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
		ArrayList committedHeaders;
		if (timephased)
		{
			TimephasedIntervals intervals = null;
			DateTime? dateTime = JsonUtility.DeserializeDateTime(dateRangeFrom);
			DateTime? dateTime2 = JsonUtility.DeserializeDateTime(dateRangeTo);
			PrepareTimephaseColumns(projectUpdatesDataSet.Engagements, ref intervals, dateTime.HasValue ? dateTime.Value : Microsoft.Office.Project.Library.Constants.BadDate, dateTime2.HasValue ? dateTime2.Value : Microsoft.Office.Project.Library.Constants.BadDate2, (short)dateRangeUnits, addProposed: false, addCommitted: true, out var _, out committedHeaders);
		}
		else
		{
			committedHeaders = null;
		}
		Dictionary<Guid, EngagementClientDataInfo> dictionary2 = new Dictionary<Guid, EngagementClientDataInfo>();
		List<string> list = new List<string>();
		foreach (EngagementDataSet.EngagementsRow engagement in engagementDataSet2.Engagements)
		{
			if (!string.IsNullOrEmpty(engagement.RowError))
			{
				continue;
			}
			EngagementClientDataInfo engagementClientDataInfo = new EngagementClientDataInfo();
			ProjectUpdatesDataSet.EngagementsRow engagementsRow3 = projectUpdatesDataSet.Engagements.NewEngagementsRow();
			engagementsRow3.EGMT_UID = engagement.EGMT_UID;
			engagementsRow3.UPDATE_SEQUENCE_NUMBER = 0;
			Guid pROJ_UID = (engagementClientDataInfo.ProjectUid = engagement.PROJ_UID);
			engagementsRow3.PROJ_UID = pROJ_UID;
			engagementClientDataInfo.Status = ResourceEngagements.Status.Rejected;
			engagementsRow3.STATUS = 3;
			engagementsRow3.RES_UID = engagement.RES_UID;
			engagementsRow3.EGMT_COMMITTED_CUSTOM_CONTOUR = false;
			list.Add(projectUpdatesDataSet.Engagements.COMMITTED_FINISH_DATEColumn.ColumnName);
			list.Add(projectUpdatesDataSet.Engagements.COMMITTED_START_DATEColumn.ColumnName);
			list.Add(projectUpdatesDataSet.Engagements.COMMITTED_MAX_UNITSColumn.ColumnName);
			list.Add(projectUpdatesDataSet.Engagements.COMMITTED_WORKColumn.ColumnName);
			list.Add(projectUpdatesDataSet.Engagements.STATUSColumn.ColumnName);
			if (committedHeaders != null && committedHeaders.Count > 0)
			{
				foreach (string item in committedHeaders)
				{
					list.Add(item);
				}
			}
			DataColumn dataColumn = null;
			dataColumn = ((!projectUpdatesDataSet.Engagements.HasColumn("Indicator")) ? projectUpdatesDataSet.Engagements.Columns.Add("Indicator", typeof(IEnumerable<EngagementsBaseQueryInfo.Indicator>)) : projectUpdatesDataSet.Engagements.Columns["Indicator"]);
			engagementsRow3[dataColumn] = null;
			list.Add("Indicator");
			engagementsRow3.UPDATE_COLUMN_NAMES = string.Join(",", list);
			projectUpdatesDataSet.Engagements.AddEngagementsRow(engagementsRow3);
			dictionary2.Add(engagement.EGMT_UID, engagementClientDataInfo);
		}
		SplitErrors(dictionary, out var deletedEngagements, out var engagementsWithErrors, out var engagementsWithoutErrors);
		ProjectUsageLogging.ProjectUsageSuccessLogTag(7434829u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Reject, ProjectUsageLogging.Entity.Engagement, "PWA");
		TextConverter fallback = EngagementsTextConversion.CreateFallbackTextConverter(_context, (ResourceRequests.WorkUnits)scaleUnits);
		EngagementsTextConversion engagementsTextConversion = new EngagementsTextConversion(_context, fallback, (ResourceRequests.WorkUnits)scaleUnits);
		PJTextConvGenerator tcGen = engagementsTextConversion.CreateTextConvGenerator(dictionary2);
		int result = 0;
		int.TryParse(lastChangeNumber, out result);
		return ExtractAndSerializeChangesForGrid(null, projectUpdatesDataSet, result, tcGen, serializeStatusChanges: true, deletedEngagements, engagementsWithoutErrors, engagementsWithErrors);
	}

	private static void SplitErrors(Dictionary<Guid, int> errorCodeByEgmt, out List<Guid> deletedEngagements, out List<Guid> engagementsWithErrors, out List<Guid> engagementsWithoutErrors)
	{
		deletedEngagements = new List<Guid>();
		engagementsWithErrors = new List<Guid>();
		engagementsWithoutErrors = new List<Guid>();
		foreach (KeyValuePair<Guid, int> item in errorCodeByEgmt)
		{
			switch (item.Value)
			{
			case 0:
				engagementsWithoutErrors.Add(item.Key);
				break;
			case 134234124:
			case 134234125:
				engagementsWithErrors.Add(item.Key);
				break;
			case 134217761:
				deletedEngagements.Add(item.Key);
				break;
			default:
				engagementsWithErrors.Add(item.Key);
				break;
			}
		}
	}

	public void DeleteResourceRequests(Guid[] engagementUids)
	{
		ProjectUsageLogging.ProjectUsageLogTag(7868747u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Delete, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "NumberOfEngagements", (engagementUids != null) ? engagementUids.Length : 0);
		if (engagementUids == null || engagementUids.Length == 0)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(7868748u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Delete, ProjectUsageLogging.Entity.Engagement, "PWA", "No engagements were identified");
			return;
		}
		EngagementDataSet engagementDataSet = _context.Dal.Engagement.ReadEngagements(engagementUids.ToSet());
		if (engagementDataSet == null || engagementDataSet.Engagements == null)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(7868749u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Delete, ProjectUsageLogging.Entity.Engagement, "PWA", "The engagements dataset was empty");
			return;
		}
		for (int num = engagementDataSet.Engagements.Count - 1; num >= 0; num--)
		{
			engagementDataSet.Engagements.Rows[num].Delete();
		}
		UpdateEngagementsForResources(engagementDataSet);
	}

	private void PopulateIndicatorColumn(Dictionary<Guid, int> errors, ProjectUpdatesDataSet projectUpdatesData, EngagementDataSet eds, bool doAccept)
	{
		DataColumn column = ((projectUpdatesData.Engagements.Columns["Indicator"] != null) ? projectUpdatesData.Engagements.Columns["Indicator"] : projectUpdatesData.Engagements.Columns.Add("Indicator", typeof(IEnumerable<EngagementsBaseQueryInfo.Indicator>)));
		foreach (KeyValuePair<Guid, int> error in errors)
		{
			IEnumerable<ProjectUpdatesDataSet.EngagementsRow> source = projectUpdatesData.Engagements.Rows.OfType<ProjectUpdatesDataSet.EngagementsRow>();
			Func<ProjectUpdatesDataSet.EngagementsRow, bool> predicate = delegate(ProjectUpdatesDataSet.EngagementsRow egmt)
			{
				Guid eGMT_UID = egmt.EGMT_UID;
				KeyValuePair<Guid, int> keyValuePair2 = error;
				return eGMT_UID == keyValuePair2.Key;
			};
			ProjectUpdatesDataSet.EngagementsRow engagementsRow = source.FirstOrDefault(predicate);
			if (engagementsRow == null)
			{
				engagementsRow = projectUpdatesData.Engagements.NewEngagementsRow();
				ProjectUpdatesDataSet.EngagementsRow engagementsRow2 = engagementsRow;
				KeyValuePair<Guid, int> keyValuePair = error;
				engagementsRow2.EGMT_UID = keyValuePair.Key;
				engagementsRow.UPDATE_SEQUENCE_NUMBER = 0;
				engagementsRow.PROJ_UID = Guid.Empty;
				engagementsRow.RES_UID = Guid.Empty;
				projectUpdatesData.Engagements.AddEngagementsRow(engagementsRow);
			}
			HashSet<EngagementsBaseQueryInfo.Indicator> hashSet = ((engagementsRow[column] != DBNull.Value) ? new HashSet<EngagementsBaseQueryInfo.Indicator>((IEnumerable<EngagementsBaseQueryInfo.Indicator>)engagementsRow[column]) : new HashSet<EngagementsBaseQueryInfo.Indicator>());
			if (!doAccept)
			{
				hashSet.Add(EngagementsBaseQueryInfo.Indicator.HasEdits);
			}
			if ((!engagementsRow.IsEGMT_COMMITTED_CUSTOM_CONTOURNull() && engagementsRow.EGMT_COMMITTED_CUSTOM_CONTOUR) || (eds != null && eds.Engagements.FindByEGMT_UID(engagementsRow.EGMT_UID) != null && eds.Engagements.FindByEGMT_UID(engagementsRow.EGMT_UID).EGMT_COMMITTED_CUSTOM_CONTOUR))
			{
				hashSet.Add(EngagementsBaseQueryInfo.Indicator.HasCustomContour);
			}
			switch (errors[engagementsRow.EGMT_UID])
			{
			case 134234124:
			case 134234125:
				hashSet.Add(EngagementsBaseQueryInfo.Indicator.ErrorInvalidResource);
				break;
			default:
				hashSet.Add(EngagementsBaseQueryInfo.Indicator.ErrorGeneral);
				_context.Error.SendTraceTag(7890211u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Unknown error id {0} with engagement {1}", errors[engagementsRow.EGMT_UID], engagementsRow.EGMT_UID);
				break;
			case 0:
			case 134217761:
				break;
			}
			engagementsRow[column] = ((hashSet.Count > 0) ? hashSet : null);
			string text = string.Format(CultureInfo.InvariantCulture, ",{0}", new object[1] { "Indicator" });
			if (engagementsRow.IsUPDATE_COLUMN_NAMESNull())
			{
				engagementsRow.UPDATE_COLUMN_NAMES = text;
			}
			else
			{
				if (hashSet.Any((EngagementsBaseQueryInfo.Indicator item) => item == EngagementsBaseQueryInfo.Indicator.HasEdits || item == EngagementsBaseQueryInfo.Indicator.ErrorInvalidResource || item == EngagementsBaseQueryInfo.Indicator.ErrorGeneral))
				{
					string uPDATE_COLUMN_NAMES = engagementsRow.UPDATE_COLUMN_NAMES;
					string text2 = string.Format(",{0}", "STATUS");
					int num = uPDATE_COLUMN_NAMES.IndexOf(text2);
					if (num >= 0)
					{
						engagementsRow.UPDATE_COLUMN_NAMES = uPDATE_COLUMN_NAMES.Remove(num, text2.Length);
					}
				}
				engagementsRow.UPDATE_COLUMN_NAMES += text;
			}
			engagementsRow.AcceptChanges();
		}
	}

	private static int ConflictStringToErrorInt(string rowError)
	{
		if (rowError.Equals(ResourceEngagements.UpdateError.InactivatedResourceConflict.ToInvariantString()))
		{
			return 134234124;
		}
		if (rowError.Equals(ResourceEngagements.UpdateError.DeletedResourceConflict.ToInvariantString()))
		{
			return 134234125;
		}
		if (rowError.Equals(ResourceEngagements.UpdateError.DeletedEngagementConflict.ToInvariantString()))
		{
			return 134217761;
		}
		if (rowError.Equals(ResourceEngagements.UpdateError.None.ToInvariantString()))
		{
			return 0;
		}
		return 0;
	}

	private void AddEngagementComment(EngagementDataSet ds, string comment)
	{
		if (string.IsNullOrEmpty(comment) || ds == null || ds.EngagementSegments == null)
		{
			return;
		}
		EngagementDataSet.EngagementCommentsDataTable engagementComments = ds.EngagementComments;
		foreach (EngagementDataSet.EngagementsRow engagement in ds.Engagements)
		{
			EngagementDataSet.EngagementCommentsRow engagementCommentsRow = engagementComments.NewEngagementCommentsRow();
			engagementCommentsRow.COMMENT_UID = PSUtility.NewSequentialUid();
			engagementCommentsRow.EGMT_UID = engagement.EGMT_UID;
			engagementCommentsRow.COMMENT_MESSAGE = comment;
			engagementComments.AddEngagementCommentsRow(engagementCommentsRow);
		}
	}

	private static void DeleteCommittedSegmentsForEngagement(EngagementDataSet.EngagementsRow egmtRow)
	{
		if (egmtRow == null)
		{
			return;
		}
		EngagementDataSet.EngagementSegmentsRow[] engagementSegmentsRows = egmtRow.GetEngagementSegmentsRows();
		for (int num = engagementSegmentsRows.Length - 1; num >= 0; num--)
		{
			if (engagementSegmentsRows[num].SEGMENT_TYPE == 0)
			{
				engagementSegmentsRows[num].Delete();
			}
		}
	}

	public string GetResourceRequestsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid[] resourceUids, Guid viewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool timephased, int pageNumber, bool clearPersistedProperties, string gridChangesJson, string clientEngagementPropertiesDictJson)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		ProjectUsageLogging.ProjectUsageLogTag(7434830u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceCount", resourceUids.Length, "ViewId", viewUid, "DateRangeUnits", dateRangeUnits, "TimephasedOn", timephased, "ClearPersistedProperties", clearPersistedProperties, "User", _context.ResId);
		string text = $"GetResourceRequestsForGridJson: SiteId={_context.SiteId} ResId={_context.ResId} ViewId={viewUid}";
		SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ProjectDal.DataEditCaching.FlushCache(_context);
			ProjectDal.DataEditCaching.SetCachingForRequest(_context, enable: true);
			ViewManager viewManager = new ViewManager();
			PWAViewReportsDataSet viewReportDS = new View(_context).ReadViewWithRetry(ViewConstants.ViewType.ENGAGEMENT, ref viewUid);
			if (!viewManager.InitViewReportInfo(viewReportDS, viewUid, _context.LCID, normalizeCustomFieldNames: true))
			{
				ProjectUsageLogging.ProjectUsageFailureLogTag(7434831u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", "Failed to load view for Resource Requests");
				_context.Error.AddGeneralErrorTag(6333318u, ULSCat.msoulscat_PS_Engagements, "Failed to Read View", PSErrorID.GeneralInvalidObject);
				return string.Empty;
			}
			DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
			DateTime dateTime = todaysDate.AddMonths(-EngagementsMonthsBehind);
			DateTime dateTime2 = todaysDate.AddMonths(EngagementsMonthsAhead);
			Microsoft.Office.Project.Server.Library.Filter filter = viewManager.CreateFilterObject();
			Microsoft.Office.Project.Server.Library.Filter.FieldOperator fieldOperator = new Microsoft.Office.Project.Server.Library.Filter.FieldOperator(Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.GreaterThanEqual, "PROPOSED_FINISH_DATE", dateTime);
			if (filter.Criteria != null)
			{
				filter.Criteria = new Microsoft.Office.Project.Server.Library.Filter.LogicalOperator(Microsoft.Office.Project.Server.Library.Filter.LogicalOperationType.And, filter.Criteria, fieldOperator);
			}
			else
			{
				filter.Criteria = fieldOperator;
			}
			filter.Criteria = new Microsoft.Office.Project.Server.Library.Filter.LogicalOperator(Microsoft.Office.Project.Server.Library.Filter.LogicalOperationType.And, filter.Criteria, new Microsoft.Office.Project.Server.Library.Filter.FieldOperator(Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.LessThanEqual, "PROPOSED_START_DATE", dateTime2));
			Guid guid = new Guid("c5743786-21bc-430f-a333-c7ca46eba793");
			if (!SPKillSwitch.IsActivated(guid, "5/22/2017", "Display proposed engagements without start and finish date limit"))
			{
				filter.Criteria = new Microsoft.Office.Project.Server.Library.Filter.LogicalOperator(Microsoft.Office.Project.Server.Library.Filter.LogicalOperationType.Or, filter.Criteria, new Microsoft.Office.Project.Server.Library.Filter.FieldOperator(Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.Equal, "STATUS", ResourceEngagements.Status.Proposed));
			}
			ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
			PropertyManager propertyManager = new PropertyManager();
			propertyManager.Init(viewManager, viewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture), clearPersistedProperties);
			TextConverter textConverter = EngagementsTextConversion.CreateFallbackTextConverter(_context, (ResourceRequests.WorkUnits)scaleUnits);
			IList<Guid> resourceUids2 = resourceUids.Distinct().ToList();
			DalDataAccess dataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
			Dictionary<Guid, SvrDoc> svrDocs = _context.Dal.Engagement.SvrDocs;
			DateTime? dateTime3 = JsonUtility.DeserializeDateTime(dateRangeFrom);
			DateTime? dateTime4 = JsonUtility.DeserializeDateTime(dateRangeTo);
			DateTime dateTime5 = ((dateTime3.HasValue && dateTime3.HasValue) ? dateTime3.Value : Microsoft.Office.Project.Library.Constants.BadDate);
			DateTime dateTime6 = ((dateTime4.HasValue && dateTime4.HasValue) ? dateTime4.Value : Microsoft.Office.Project.Library.Constants.BadDate2);
			ProjectUsageLogging.ProjectUsageLogTag(7434832u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "FromDate", dateTime5, "ToDate", dateTime6);
			ResourceRequestsQueryInfo info = new ResourceRequestsQueryInfo(resourceUids2, (ResourceRequests.WorkUnits)scaleUnits, dateTime5, dateTime6, (TimeScaleClass.TimeScale)dateRangeUnits, timephased, _context, textConverter, filter, dataAccess, svrDocs);
			info.FilterByRBS = viewManager.FilterByRBS;
			if (timephased && !string.IsNullOrEmpty(gridChangesJson))
			{
				IDictionary<Guid, EngagementClientDataInfo> egmtInfoDict = SerializerHelpers.DeserializeDictionary<Guid, EngagementClientDataInfo>(clientEngagementPropertiesDictJson);
				PJTextConvGenerator tcGen = info.TextConversion.CreateTextConvGenerator(egmtInfoDict);
				NormalizedGridChangeList normalizedChanges = JsGridChangeUtil.GetNormalizedChanges(_context, gridChangesJson, ViewConstants.ViewType.ENGAGEMENT, tcGen, null);
				int lastChangeNumber = 0;
				Dictionary<string, DateTime[]> periods = new Dictionary<string, DateTime[]>();
				if (normalizedChanges != null && normalizedChanges.Count > 0)
				{
					Dictionary<Guid, int> resourceChanges = new Dictionary<Guid, int>();
					UpdateResourceRequestsFromGridChanges(normalizedChanges, egmtInfoDict, dataAccess, svrDocs, periods, ref resourceChanges, out lastChangeNumber);
				}
			}
			gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
			gridSerializerArgs.SerializeStyles = true;
			ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(info, viewPropertyGroup, gridSerializerArgs);
			projectGridSerializerPopulator.PopulateSerializer(delegate(DataSet ds)
			{
				info.TextConversion.GetTextConversionInfo(ds);
			});
			GridSerializer serializer = projectGridSerializerPopulator.Serializer;
			serializer.GridColumns = SerializerHelpers.GetGridColumns(info, viewPropertyGroup.Fields);
			SerializerHelpers.UpdateFields(serializer.GridFieldMap, viewPropertyGroup.Fields);
			if (timephased)
			{
				serializer.EnablePivotedGridPane((IEnumerable<PivotedGridColumn>)info.TimephasedColumns);
			}
			serializer.EnableAutoFilterEntryGeneration = true;
			SerializerHelpers.FilterFieldSetIntersect(viewPropertyGroup.Fields, filter.Fields);
			viewPropertyGroup.FilterXml = string.Format(CultureInfo.InvariantCulture, "<![CDATA[{0}]]>", new object[1] { filter.GetXml() });
			serializer.AdditionalParams["PropertyManager"] = propertyManager;
			serializer.AdditionalParams["FromDateSerialized"] = JsonUtility.SerializeDateTime(info.DateRangeFrom);
			serializer.AdditionalParams["ToDateSerialized"] = JsonUtility.SerializeDateTime(info.DateRangeTo);
			serializer.AdditionalParams["FromDate"] = textConverter.Date.ToString(info.DateRangeFrom, DateFormatType.ShortDate);
			serializer.AdditionalParams["ToDate"] = textConverter.Date.ToString(info.DateRangeTo, DateFormatType.ShortDate);
			serializer.AdditionalParams["FromDate"] = textConverter.Date.ToString(info.DateRangeFrom, DateFormatType.ShortDate);
			serializer.AdditionalParams["ToDate"] = textConverter.Date.ToString(info.DateRangeTo, DateFormatType.ShortDate);
			serializer.AdditionalParams["disabledRecordKeys"] = info.GetRejectedEngagements();
			if (serializer.GridFieldMap.ContainsKey("RES_NAME"))
			{
				GetResourcesAndProjectsCurrentUserCanManageFromResourceList(resourceUids, omitProjects: true, out var resources, out var _);
				if (resources != null)
				{
					AddResourcePropTypeInfo(serializer, resources);
					HandleResourceColumn(serializer);
				}
			}
			AddIndicatorColumn(serializer);
			string result = Serializer.Shared.SerializeToJson((object)serializer);
			ProjectUsageLogging.ProjectUsageSuccessLogTag(7434833u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA");
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SetupEngagementPagingInfo(string[] pagingInfo, int pageNumber, Microsoft.Office.Project.Server.Library.Filter filter)
	{
		int engagementRowsPerPage = GetEngagementRowsPerPage(pagingInfo);
		int num = engagementRowsPerPage * pageNumber;
		Microsoft.Office.Project.Server.Library.Filter.FieldBase fieldBase = filter.Fields.Find((Microsoft.Office.Project.Server.Library.Filter.FieldBase x) => x.FieldName.Equals("RES_NAME"));
		fieldBase.SortOrder = Microsoft.Office.Project.Server.Library.Filter.SortOrderTypeEnum.Asc;
		Options options = new Options();
		options.Top = num.ToString();
		options.Skip = (engagementRowsPerPage * (pageNumber - 1)).ToString();
		Microsoft.Office.Project.Server.Library.Filter.QueryOptions options2 = new Microsoft.Office.Project.Server.Library.Filter.QueryOptions(options);
		filter.Options = options2;
	}

	internal static int GetEngagementRowsPerPage(string[] pagingInfo)
	{
		int result = 40;
		if (pagingInfo != null && pagingInfo.Length > 0 && pagingInfo[0].StartsWith("FirstVisible:", StringComparison.CurrentCultureIgnoreCase))
		{
			result = int.Parse(pagingInfo[0].Split(':')[1]);
		}
		return result;
	}

	private void AddIndicatorColumn(GridSerializer serializer)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		string text = "IndicatorLookupType";
		string text2 = "Indicator";
		GridField val = new GridField();
		val.FieldKey = text2;
		val.EditMode = (EditMode)0;
		val.MultiValue = true;
		val.SerializeDataValue = true;
		val.PropertyTypeId = text;
		val.CustomComparer = new ValueComparer(new EgmtIndicatorComparer().Compare);
		GridField val2 = val;
		serializer.GridFields = ((IEnumerable<GridField>)(object)new GridField[1] { val2 }).Concat(serializer.GridFields).ToArray();
		if (!serializer.GridColumnMap.ContainsKey(text2))
		{
			GridColumn val3 = new GridColumn();
			((BaseGridColumn)val3).ColumnKey = val2.FieldKey;
			((BaseGridColumn)val3).Name = PSResourceManager.PSI.GetString("PROJ_SHARED_INDICATORS_TOOLTIP", _context.LanguageCulture);
			((BaseGridColumn)val3).ImgSrc = PsSharePointUtils.GetWssImagePath(_context.Site, "info16by16.gif");
			val3.IsAutoFilterable = false;
			((BaseGridColumn)val3).Width = 30;
			GridColumn val4 = val3;
			serializer.GridColumns = ((IEnumerable<GridColumn>)(object)new GridColumn[1] { val4 }).Concat(serializer.GridColumns).ToArray();
		}
		string pwaImagePath = PsSharePointUtils.GetPwaImagePath(_context.Site, string.Empty);
		LookupTypeItem[] array = (LookupTypeItem[])(object)new LookupTypeItem[4];
		LookupTypeItem val5 = new LookupTypeItem((object)EngagementsBaseQueryInfo.Indicator.HasEdits, PSResourceManager.PSI.GetString("ENGAGEMENT_HAS_CHANGES_TOOLTIP", _context.LanguageCulture));
		val5.ImageUrl = pwaImagePath + "engagement_edit.png";
		array[0] = val5;
		LookupTypeItem val6 = new LookupTypeItem((object)EngagementsBaseQueryInfo.Indicator.ErrorInvalidResource, PSResourceManager.PSI.GetString("ENGAGEMENT_HAS__RESOURCE_CONFLICT_TOOLTIP", _context.LanguageCulture));
		val6.ImageUrl = pwaImagePath + "resource_conflict.png";
		array[1] = val6;
		LookupTypeItem val7 = new LookupTypeItem((object)EngagementsBaseQueryInfo.Indicator.ErrorGeneral, PSResourceManager.PSI.GetString("ENGAGEMENT_EDIT_HAS_ERRORS_TOOLTIP", _context.LanguageCulture));
		val7.ImageUrl = pwaImagePath + "resource_conflict.png";
		array[2] = val7;
		LookupTypeItem val8 = new LookupTypeItem((object)EngagementsBaseQueryInfo.Indicator.HasCustomContour, PSResourceManager.PSI.GetString("ENGAGEMENT_HAS_CUSTOM_CONTOUR_TOOLTIP", _context.LanguageCulture));
		val8.ImageUrl = pwaImagePath + "custom_contour.png";
		array[3] = val8;
		LookupTypeInfo val9 = new LookupTypeInfo(text, (IEnumerable<LookupTypeItem>)array);
		val9.ShowImage = true;
		val9.ShowText = false;
		serializer.RegisterPropLookupType(val9);
	}

	private void HandleResourceColumn(GridSerializer gs)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		gs.GridFieldMap["RES_NAME"].PropertyTypeId = GetResourcePropTypeName();
		gs.GridFieldMap["RES_NAME"].CustomComparer = new ValueComparer(new PJLocalStringComparer(_context).Compare);
		gs.GridFieldMap["RES_NAME"].SerializeDataValue = true;
		gs.GridFieldMap["RES_NAME"].MultiValue = false;
		gs.GridFieldMap["RES_NAME"].EditMode = (EditMode)4;
	}

	private static string GetResourcePropTypeName()
	{
		return ProjectGridSerializerPopulator.GeneratePropertyTypeId(ConversionType.String, "engagementResources", null);
	}

	private void AddResourcePropTypeInfo(GridSerializer gs, IEnumerable<EngagementEntityInfo> resources)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		if (resources != null)
		{
			IDictionary<Guid, string> source = resources.ToDictionary((EngagementEntityInfo item) => item.ValueMember, (EngagementEntityInfo item) => item.DisplayMember);
			List<LookupTypeItem> list = ((IEnumerable<KeyValuePair<Guid, string>>)source).Select((Func<KeyValuePair<Guid, string>, LookupTypeItem>)((KeyValuePair<Guid, string> entry) => new LookupTypeItem((object)entry.Key, entry.Value))).OrderBy((LookupTypeItem lui) => lui.LocalString, new PJLocalStringComparer(_context)).ToList();
			LookupTypeInfo val = new LookupTypeInfo(GetResourcePropTypeName(), (IEnumerable<LookupTypeItem>)list);
			val.ShowImage = false;
			val.ShowText = true;
			val.LimitToList = true;
			LookupTypeInfo val2 = val;
			gs.RegisterPropLookupType(val2);
		}
	}

	public string GetProjectEngagementsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projUid, int scaleUnits, int dateRangeUnits, bool clearPersistedProperties)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		string text = $"GetProjectEngagementsForGridJson: SiteId={_context.SiteId} ResId={_context.ResId} ViewId={viewUid}";
		SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
			DateTime dateRangeTo = todaysDate.AddDays(7.0);
			ViewManager viewManager = new ViewManager();
			viewManager.ViewType = ViewConstants.ViewType.PROJECTENGAGEMENT;
			if (!viewManager.InitViewReportInfo(new View(_context).ReadViewWithRetry(ViewConstants.ViewType.PROJECTENGAGEMENT, ref viewUid), viewUid, _context.LCID, normalizeCustomFieldNames: true))
			{
				_context.Error.AddGeneralErrorTag(6333319u, ULSCat.msoulscat_PS_Engagements, "Failed to Read View", PSErrorID.GeneralInvalidObject);
				return string.Empty;
			}
			Microsoft.Office.Project.Server.Library.Filter filter = viewManager.CreateFilterObject();
			ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
			PropertyManager propertyManager = new PropertyManager();
			propertyManager.Init(viewManager, viewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture), clearPersistedProperties: false);
			ProjectEngagementQueryInfo tableInfo = new ProjectEngagementQueryInfo(_context, filter, projUid, (ResourceRequests.WorkUnits)scaleUnits, todaysDate, dateRangeTo, (TimeScaleClass.TimeScale)dateRangeUnits);
			if (gridSerializerArgs.SortColumnNames == null && !string.IsNullOrEmpty(viewPropertyGroup.SortBy))
			{
				gridSerializerArgs.SortColumnNames = new string[1] { viewPropertyGroup.SortBy };
				gridSerializerArgs.SortColumnOrders = new bool[1] { viewPropertyGroup.SortByOrder > 0 };
			}
			gridSerializerArgs.SerializeStyles = true;
			gridSerializerArgs.SerializeLookupTableInfo = true;
			ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(tableInfo, viewPropertyGroup, gridSerializerArgs);
			projectGridSerializerPopulator.PopulateSerializer();
			GridSerializer serializer = projectGridSerializerPopulator.Serializer;
			serializer.GridColumns = SerializerHelpers.GetGridColumns(tableInfo, viewPropertyGroup.Fields);
			SerializerHelpers.UpdateFields(serializer.GridFieldMap, viewPropertyGroup.Fields);
			serializer.AdditionalParams["PropertyManager"] = propertyManager;
			TextConverter textConverter = new TextConverter(_context);
			serializer.AdditionalParams["LocalizedFromDate"] = textConverter.Date.ToString(todaysDate, DateFormatType.ShortDate);
			serializer.AdditionalParams["LocalizedToDate"] = textConverter.Date.ToString(dateRangeTo.Date.AddDays(-1.0), DateFormatType.ShortDate);
			return Serializer.Shared.SerializeToJson((object)serializer);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public string ReadCommentsForEngagementsJson(Guid[] engagementUIDs)
	{
		EngagementDataSet engagementDataSet = ReadCommentsForEngagements(engagementUIDs);
		if (_context.Error.HasErrors || engagementDataSet == null)
		{
			return null;
		}
		TextConverter tc = new TextConverter(_context);
		var dictionary = (from cmntRow in engagementDataSet.EngagementComments.OfType<EngagementDataSet.EngagementCommentsRow>()
			group cmntRow by cmntRow.EGMT_UID).ToDictionary((IGrouping<Guid, EngagementDataSet.EngagementCommentsRow> egmtGrp) => egmtGrp.Key, (IGrouping<Guid, EngagementDataSet.EngagementCommentsRow> egmtGrp) => (from cmntRow in egmtGrp
			orderby cmntRow.COMMENT_CREATED_DATE
			select new
			{
				uid = (cmntRow.IsCOMMENT_AUTHOR_RES_UIDNull() ? Guid.Empty : cmntRow.COMMENT_AUTHOR_RES_UID),
				name = (cmntRow.IsCOMMENT_AUTHOR_RES_NAMENull() ? string.Empty : cmntRow.COMMENT_AUTHOR_RES_NAME),
				time = tc.Date.ToString(PlatformContextUtility.UTCToLocalTime(cmntRow.COMMENT_CREATED_DATE, _context), DateFormatType.ShortDateTime),
				msg = cmntRow.COMMENT_MESSAGE
			}).ToArray());
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	public string GetProjectTeamJson(Guid projectUid)
	{
		Guid[] array = new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
		};
		if (!_context.Security.AccessCheckProjectAnyOf(array, projectUid))
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(7088097u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Team, "ResourcePlan", "User does not have category permissions to read project team. [Permissions (Any Of): " + string.Join(",", array) + "]");
			_context.Error.AddGeneralErrorTag(7088098u, ULSCat.msoulscat_PS_Engagements, "GetProjectTeamJson", PSErrorID.GeneralSecurityAccessDenied, array);
			return null;
		}
		ProjectTeamDataSet projectTeamDataSet = _context.Dal.Working.Project.ReadProjectTeam(projectUid);
		var array2 = (from row in projectTeamDataSet.ProjectTeam.OfType<ProjectTeamDataSet.ProjectTeamRow>()
			where !row.IsRES_IS_ENTERPRISE_RESOURCENull() && row.RES_IS_ENTERPRISE_RESOURCE
			group row by row.RES_NAME).SelectMany((IGrouping<string, ProjectTeamDataSet.ProjectTeamRow> grp) => grp.Select((ProjectTeamDataSet.ProjectTeamRow row) => new
		{
			ValueMember = row.RES_UID,
			DisplayMember = ((grp.Count() == 1 || row.IsWRES_EMAILNull()) ? row.RES_NAME : string.Format(_context.LanguageCulture, "{0} ({1})", new object[2] { row.RES_NAME, row.WRES_EMAIL }))
		})).ToArray();
		return Serializer.Shared.SerializeToJson((object)array2);
	}

	public string GetResourcesAndProjectsCurrentUserCanManageFromResourceList(Guid[] resourceUids)
	{
		GetResourcesAndProjectsCurrentUserCanManageFromResourceList(resourceUids, omitProjects: false, out var resources, out var projects);
		var anon = new
		{
			Projects = projects,
			Resources = resources
		};
		return Serializer.Shared.SerializeToJson((object)anon);
	}

	private void GetResourcesAndProjectsCurrentUserCanManageFromResourceList(Guid[] resourceUids, bool omitProjects, out IEnumerable<EngagementEntityInfo> resources, out IEnumerable<EngagementEntityInfo> projects)
	{
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Engagements - GetResourcesAndProjectsUserCanManager");
		IDictionary<Guid, PermissionBitmask> resourcePermissions = _context.Security.GetResourcePermissions(resourceUids.ToSet());
		ISet<Guid> set = FilterObjectsByPermissions(resourcePermissions, resourceUids, true, PSSecurityCategoryPermission.ManageResourceRequests).ToSet();
		BatchResultForQuery<ResourceDataSet> batchResultForQuery = _context.Dal.Resource.ReadMinimalDataByUIDList(sqlBatchRequest, string.Join(",", set));
		BatchResultForQuery<EngagementDataSet> batchResultForQuery2 = null;
		BatchResultForQuery<ProjectDataSet> projectListDataSet = null;
		BatchResultForQuery<ProjectDataSet> batchResultForQuery3 = null;
		if (!omitProjects)
		{
			batchResultForQuery2 = _context.Dal.Engagement.ReadEngagementMetaDataForResources(sqlBatchRequest, set);
			batchResultForQuery3 = _context.Dal.Operational.Security.ReadProjectOwnerList(sqlBatchRequest);
			projectListDataSet = _context.Dal.Operational.Project.ReadProjectList(sqlBatchRequest);
		}
		sqlBatchRequest.ProcessRequests();
		PJLocalStringComparer comparer = new PJLocalStringComparer(_context);
		resources = null;
		if (set.Count > 0)
		{
			resources = (from resRow in batchResultForQuery.DataSet.Resources.OfType<ResourceDataSet.ResourcesRow>()
				where Resource.IsWorkResource(resRow.RES_TYPE) && !Resource.IsBudgetResource(resRow.RES_TYPE)
				select resRow).GroupBy((ResourceDataSet.ResourcesRow resRow) => resRow.RES_NAME, comparer).SelectMany((IGrouping<string, ResourceDataSet.ResourcesRow> grp) => grp.Select((ResourceDataSet.ResourcesRow resRow) => new ResourceInfo
			{
				Type = resRow.RES_TYPE,
				ValueMember = resRow.RES_UID,
				DisplayMember = ((grp.Count() == 1) ? resRow.RES_NAME : string.Format(PSResourceManager.PSI.GetString("RESOURCE_DISPLAY_NAME_FORMAT", _context.LanguageCulture), resRow.RES_NAME, (!resRow.IsWRES_EMAILNull()) ? resRow.WRES_EMAIL : ((object)resRow.RES_ID)))
			})).OrderBy((ResourceInfo r) => r.DisplayMember, comparer);
		}
		projects = null;
		if (!omitProjects)
		{
			IEnumerable<EngagementEntityInfo> first = from row in batchResultForQuery2.DataSet.Engagements.OfType<EngagementDataSet.EngagementsRow>().Distinct((EngagementDataSet.EngagementsRow row) => row.PROJ_UID)
				select new EngagementEntityInfo
				{
					ValueMember = row.PROJ_UID,
					DisplayMember = row.PROJ_NAME
				};
			IEnumerable<ProjectDataSet.ProjectRow> enumerable = (from ownerRow in batchResultForQuery3.DataSet.Project.OfType<ProjectDataSet.ProjectRow>()
				select projectListDataSet.DataSet.Project.FindByPROJ_UID(ownerRow.PROJ_UID) into row
				where row != null
				select row).ToArray();
			ISet<Guid> set2 = enumerable.ToSet((ProjectDataSet.ProjectRow row) => row.PROJ_UID);
			IDictionary<Guid, PermissionBitmask> projectPermissions = _context.Security.GetProjectPermissions(set2);
			ISet<Guid> permittedProjectUids = FilterObjectsByPermissions(projectPermissions, set2, true, PSSecurityCategoryPermission.ManageResourcePlan).ToSet();
			IEnumerable<EngagementEntityInfo> second = from projRow in enumerable
				where permittedProjectUids.Contains(projRow.PROJ_UID)
				select new EngagementEntityInfo
				{
					ValueMember = projRow.PROJ_UID,
					DisplayMember = projRow.PROJ_NAME
				};
			projects = first.Concat(second).Distinct((EngagementEntityInfo p) => p.ValueMember).OrderBy((EngagementEntityInfo p) => p.DisplayMember, comparer);
		}
	}

	public Guid CreateApprovedEngagement(string engagementDataJson)
	{
		//IL_0231: Expected O, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Invalid comparison between Unknown and I8
		ProjectUsageLogging.ProjectUsageLogTag(7088099u, ULSCat.msoulscat_PS_Engagements, _context, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Engagement, "PWA-dialog", Guid.Empty, "User", _context.ResId);
		EngagementCreateData engagementCreateData = EngagementCreateData.FromJson(engagementDataJson);
		if (engagementCreateData == null)
		{
			_context.Error.AddGeneralErrorTag(6907785u, ULSCat.msoulscat_PS_Engagements, "JSON Deserialization failed", PSErrorID.GeneralUnhandledException);
			ProjectUsageLogging.ProjectUsageFailureLogTag(7088128u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Engagement, "PWA-dialog", "Error deserializing JSON from client.");
			return Guid.Empty;
		}
		bool flag = engagementCreateData.Units > 0.0;
		bool flag2 = engagementCreateData.Work > 0.0;
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		EngagementDataSet.EngagementsRow engagementsRow = engagementDataSet.Engagements.NewEngagementsRow();
		engagementsRow.EGMT_UID = PSUtility.NewSequentialUid();
		engagementsRow.EGMT_NAME = engagementCreateData.Name;
		engagementsRow.RES_UID = engagementCreateData.Res;
		engagementsRow.PROJ_UID = engagementCreateData.Proj;
		engagementsRow.STATUS = 0;
		engagementDataSet.Engagements.AddEngagementsRow(engagementsRow);
		EngagementDataSet.EngagementSegmentsRow engagementSegmentsRow = engagementDataSet.EngagementSegments.NewEngagementSegmentsRow();
		engagementSegmentsRow.EGMT_UID = engagementsRow.EGMT_UID;
		engagementSegmentsRow.SEGMENT_TYPE = 0;
		engagementSegmentsRow.SEGMENT_MAX_UNITS = System.Convert.ToDecimal(engagementCreateData.Units);
		engagementSegmentsRow.SEGMENT_WORK = System.Convert.ToDecimal(engagementCreateData.Work);
		DalDataAccess svrDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		Microsoft.Office.Project.SvrDataEdit.SvrDataEdit svrDataEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(svrDataAccess);
		if (!(svrDataEdit.InitSvrEditForDoc(engagementsRow.PROJ_UID, useProjectResources: false) is SvrDoc svrDoc))
		{
			_context.Error.AddGeneralErrorTag(6907788u, ULSCat.msoulscat_PS_ProjectStatus, string.Empty, PSErrorID.ProjectNotFound, engagementsRow.PROJ_UID);
			ProjectUsageLogging.ProjectUsageFailureLogTag(7088129u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Engagement, "PWA-dialog", "Unable to load server doc for project: " + engagementsRow.PROJ_UID);
			return Guid.Empty;
		}
		svrDoc.LoggingEnabled = true;
		svrDoc.ApplyLogOnLoad = false;
		svrDoc.LoadChangeLogOnLoad = true;
		IEngagementData engagementData;
		try
		{
			engagementData = svrDoc.CreateEngagement(engagementsRow.EGMT_UID, engagementsRow.RES_UID, engagementsRow.PROJ_UID);
		}
		catch (InvalidSchedulingDataException ex)
		{
			InvalidSchedulingDataException ex2 = ex;
			if ((long)ex2.Type == 4)
			{
				_context.Error.AddGeneralErrorTag(9213536u, ULSCat.msoulscat_PS_Engagements, string.Empty, PSErrorID.ResourceNotFound);
				ProjectUsageLogging.ProjectUsageFailureLogTag(9213537u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Engagement, "PWA-dialog", string.Concat("Resource ", engagementsRow.RES_UID, " Not Found."));
				return Guid.Empty;
			}
			throw ex2;
		}
		CheckSetDataResultAndAddError(_context, svrDoc.SetData(8, engagementsRow.EGMT_UID, 436207641u, engagementCreateData.Start));
		DateTime dateTime = (DateTime)svrDoc.GetData(8, engagementsRow.EGMT_UID, 436207641u);
		if (dateTime > engagementCreateData.Finish)
		{
			CheckSetDataResultAndAddError(_context, svrDoc.SetData(8, engagementsRow.EGMT_UID, 436207642u, dateTime.AddDays((engagementCreateData.Finish - engagementCreateData.Start).TotalDays)));
		}
		else
		{
			CheckSetDataResultAndAddError(_context, svrDoc.SetData(8, engagementsRow.EGMT_UID, 436207642u, engagementCreateData.Finish));
		}
		if (flag ^ flag2)
		{
			if (flag)
			{
				CheckSetDataResultAndAddError(_context, svrDoc.SetData(8, engagementsRow.EGMT_UID, 436207643u, engagementCreateData.Units / 10000.0));
				engagementData = svrDoc.GetDataForEngagement(engagementsRow.EGMT_UID);
				engagementSegmentsRow.SEGMENT_WORK = System.Convert.ToDecimal(engagementData.committedWork);
			}
			else
			{
				CheckSetDataResultAndAddError(_context, svrDoc.SetData(8, engagementsRow.EGMT_UID, 436207644u, engagementCreateData.Work));
				engagementData = svrDoc.GetDataForEngagement(engagementsRow.EGMT_UID);
				engagementSegmentsRow.SEGMENT_MAX_UNITS = System.Convert.ToDecimal(engagementData.committedMaxUnits);
			}
		}
		engagementData = svrDoc.GetDataForEngagement(engagementsRow.EGMT_UID);
		if (engagementData.committedStartDate > engagementData.committedFinishDate)
		{
			_context.Error.AddGeneralErrorTag(7917829u, ULSCat.msoulscat_PS_ProjectStatus, string.Empty, PSErrorID.GeneralStartDateGTorEQFinishDate);
			ProjectUsageLogging.ProjectUsageFailureLogTag(7917830u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Engagement, "PWA-dialog", "Start date later than finish date.");
			return Guid.Empty;
		}
		engagementSegmentsRow.SEGMENT_START_DATE = engagementData.committedStartDate;
		engagementSegmentsRow.SEGMENT_FINISH_DATE = engagementData.committedFinishDate;
		engagementDataSet.EngagementSegments.AddEngagementSegmentsRow(engagementSegmentsRow);
		if (!string.IsNullOrWhiteSpace(engagementCreateData.Comment))
		{
			EngagementDataSet.EngagementCommentsRow engagementCommentsRow = engagementDataSet.EngagementComments.NewEngagementCommentsRow();
			engagementCommentsRow.EGMT_UID = engagementsRow.EGMT_UID;
			engagementCommentsRow.COMMENT_UID = PSUtility.NewSequentialUid();
			engagementCommentsRow.COMMENT_AUTHOR_RES_UID = _context.UserGuid;
			engagementCommentsRow.COMMENT_MESSAGE = engagementCreateData.Comment;
			engagementDataSet.EngagementComments.AddEngagementCommentsRow(engagementCommentsRow);
		}
		if (_context.Error.HasErrors)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(9213538u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Engagement, "PWA-dialog", "Error in Engagements NC.");
			return Guid.Empty;
		}
		EngagementDataSet engagementDataSet2 = UpdateEngagementsForResources(engagementDataSet);
		if (engagementDataSet2 != null)
		{
			EngagementDataSet.EngagementsRow engagementsRow2 = engagementDataSet2.Engagements.FindByEGMT_UID(engagementsRow.EGMT_UID);
			if (engagementsRow2 == null)
			{
				_context.Error.AddGeneralErrorTag(7917831u, ULSCat.msoulscat_PS_Engagements, "Create Engagement from PWA Dialog:", PSErrorID.EngagementNotFound, engagementsRow.EGMT_UID);
			}
			else if (!string.IsNullOrEmpty(engagementsRow2.RowError))
			{
				switch (ConflictStringToErrorInt(engagementsRow2.RowError))
				{
				case 134234124:
					_context.Error.AddGeneralErrorTag(7917832u, ULSCat.msoulscat_PS_Engagements, "Create Engagement from PWA Dialog:", PSErrorID.ResourcePlanInactiveResourcesDisallowed, engagementsRow.EGMT_UID, engagementsRow2.RowError);
					break;
				case 134234125:
					_context.Error.AddGeneralErrorTag(9213539u, ULSCat.msoulscat_PS_Engagements, "Create Engagement from PWA Dialog:", PSErrorID.ResourceNotFound, engagementsRow.EGMT_UID, engagementsRow2.RowError);
					break;
				default:
					_context.Error.AddGeneralErrorTag(9213568u, ULSCat.msoulscat_PS_Engagements, "Create Engagement from PWA Dialog:", PSErrorID.GeneralUnhandledException, engagementsRow.EGMT_UID, engagementsRow2.RowError);
					break;
				case 0:
					break;
				}
			}
		}
		if (_context.Error.HasErrors)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(7088130u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Engagement, "PWA-dialog", "Error calling UpdateEngagementsForResources.");
			return Guid.Empty;
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(7088131u, ULSCat.msoulscat_PS_Engagements, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Engagement, "PWA-dialog");
		return engagementsRow.EGMT_UID;
	}

	public bool IsResourceEngagementsFeatureEnabled()
	{
		return IsResourceEngagementsFeatureEnabled(_context);
	}

	public string SendResourceRequestsUpdate(string unvalidatedChangesJson, string validatedChangesJson, string clientEngagementPropertiesDictJson, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, bool doAccept, string comment)
	{
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected O, but got Unknown
		ProjectDal.DataEditCaching.FlushCache(_context);
		ProjectDal.DataEditCaching.SetCachingForRequest(_context, enable: true);
		IDictionary<Guid, EngagementClientDataInfo> dictionary = SerializerHelpers.DeserializeDictionary<Guid, EngagementClientDataInfo>(clientEngagementPropertiesDictJson);
		TextConverter fallback = EngagementsTextConversion.CreateFallbackTextConverter(_context, (ResourceRequests.WorkUnits)scaleUnits);
		EngagementsTextConversion engagementsTextConversion = new EngagementsTextConversion(_context, fallback, (ResourceRequests.WorkUnits)scaleUnits);
		PJTextConvGenerator tcGen = engagementsTextConversion.CreateTextConvGenerator(dictionary);
		NormalizedGridChangeList normalizedChanges = JsGridChangeUtil.GetNormalizedChanges(_context, validatedChangesJson, ViewConstants.ViewType.ENGAGEMENT, tcGen, null);
		NormalizedGridChangeList normalizedChanges2 = JsGridChangeUtil.GetNormalizedChanges(_context, unvalidatedChangesJson, ViewConstants.ViewType.ENGAGEMENT, tcGen, null);
		if (normalizedChanges == null || normalizedChanges2 == null)
		{
			_context.Error.AddGeneralErrorTag(7164674u, ULSCat.msoulscat_PS_Engagements, "Invalid changes input", PSErrorID.ProjectParametersInvalid);
			return null;
		}
		ISet<Guid> inactiveWorkResources = null;
		EngagementDataSet engagementDataSet = null;
		if (doAccept)
		{
			engagementDataSet = _context.Dal.Engagement.ReadEngagements(dictionary.Keys.ToSet());
		}
		else
		{
			HashSet<Guid> engagementUids = normalizedChanges.Union(normalizedChanges2).SelectMany((Change change) => change.Updates.Select((Update update) => (Guid)update.RecordKey)).ToSet();
			ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("NC Read Engagements and resources");
			BatchResultForQuery<ResourceDataSet> batchResultForQuery = _context.Dal.Resource.ReadWorkResources(sqlBatchRequest);
			_context.Dal.Engagement.ReadEngagements(sqlBatchRequest, engagementUids);
			sqlBatchRequest.ProcessRequests();
			inactiveWorkResources = (from resRow in batchResultForQuery.DataSet.Resources.OfType<ResourceDataSet.ResourcesRow>()
				where resRow.RES_TYPE > 100
				select resRow).ToSet((ResourceDataSet.ResourcesRow resRow) => resRow.RES_UID);
		}
		IDictionary<Guid, EngagementClientDataInfo> acceptWithChangesViaNC = null;
		IDictionary<Guid, EngagementClientDataInfo> acceptAsProposed = null;
		if (doAccept)
		{
			IDictionary<Guid, EngagementClientDataInfo> acceptAsProposedViaNC = null;
			SeparateAcceptsByType(normalizedChanges, dictionary, out acceptWithChangesViaNC, out acceptAsProposedViaNC, out acceptAsProposed);
			if (acceptAsProposedViaNC.Count > 0)
			{
				Change latestOrNewChangeList = GetLatestOrNewChangeList(normalizedChanges);
				foreach (KeyValuePair<Guid, EngagementClientDataInfo> item in acceptAsProposedViaNC)
				{
					latestOrNewChangeList.Updates.Add((Update)new PropUpdate((object)item.Key, "STATUS", new Prop(true, false, (object)ResourceEngagements.Status.Committed, (string)null)));
				}
				acceptWithChangesViaNC.AppendDictionary(acceptAsProposedViaNC);
			}
		}
		DalDataAccess dataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		Dictionary<Guid, SvrDoc> svrDocs = _context.Dal.Engagement.SvrDocs;
		ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
		int lastChangeNumber = 0;
		Dictionary<string, DateTime[]> periods = new Dictionary<string, DateTime[]>();
		Dictionary<Guid, int> existingErrors = new Dictionary<Guid, int>();
		Dictionary<Guid, int> resourceChanges = new Dictionary<Guid, int>();
		if (normalizedChanges.Count > 0)
		{
			existingErrors = UpdateResourceRequestsFromGridChanges(normalizedChanges, dictionary, dataAccess, svrDocs, periods, inactiveWorkResources, ref resourceChanges, out lastChangeNumber);
		}
		int lastChangeNumber2 = 0;
		if (normalizedChanges2.Count > 0)
		{
			Dictionary<Guid, int> newErrors = UpdateResourceRequestsFromGridChanges(normalizedChanges2, dictionary, dataAccess, svrDocs, periods, inactiveWorkResources, ref resourceChanges, out lastChangeNumber2);
			AddUpdateErrorCodes(ref existingErrors, newErrors, resourceChanges);
		}
		GetEngagementsUpdatesFromNC(svrDocs.Values.ToArray(), projectUpdatesDataSet);
		if (timephased)
		{
			FillEngagementsTimephaseData(dateRangeFrom, dateRangeTo, dateRangeUnits, dataAccess, svrDocs, projectUpdatesDataSet);
		}
		EngagementDataSet engagementDataSet2 = null;
		if (doAccept && !_context.Error.HasErrors)
		{
			IEnumerable<Guid> enumerable = SetStatusToCommitted(engagementDataSet, acceptAsProposed);
			engagementDataSet2 = AddNCDataToDataSetAndSave(svrDocs, acceptWithChangesViaNC, comment, engagementDataSet);
			if (engagementDataSet2 != null)
			{
				AddUpdateErrorCodes(ref existingErrors, EnumerateEngagements(engagementDataSet2).ToDictionary((EngagementDataSet.EngagementsRow row) => row.EGMT_UID, (EngagementDataSet.EngagementsRow row) => ConflictStringToErrorInt(row.RowError)), resourceChanges);
				if (enumerable.Any())
				{
					projectUpdatesDataSet.Merge(CreateUpdatesForSetStatusToCommitted(engagementDataSet2, enumerable));
				}
			}
			foreach (Guid key in dictionary.Keys)
			{
				if (engagementDataSet.Engagements.FindByEGMT_UID(key) == null)
				{
					existingErrors[key] = 134217761;
				}
			}
		}
		PopulateIndicatorColumn(existingErrors, projectUpdatesDataSet, engagementDataSet2, doAccept);
		SplitErrors(existingErrors, out var deletedEngagements, out var engagementsWithErrors, out var engagementsWithoutErrors);
		return ExtractAndSerializeChangesForGrid(doAccept ? normalizedChanges : normalizedChanges2, projectUpdatesDataSet, doAccept ? lastChangeNumber : lastChangeNumber2, tcGen, doAccept, deletedEngagements, engagementsWithoutErrors, engagementsWithErrors);
	}

	private void AddUpdateErrorCodes(ref Dictionary<Guid, int> existingErrors, Dictionary<Guid, int> newErrors, Dictionary<Guid, int> resourceChanges = null)
	{
		foreach (KeyValuePair<Guid, int> newError in newErrors)
		{
			if (resourceChanges != null && resourceChanges.TryGetValue(newError.Key, out var value))
			{
				existingErrors[newError.Key] = value;
			}
			else if (!existingErrors.TryGetValue(newError.Key, out value) || value == 0)
			{
				existingErrors[newError.Key] = newError.Value;
			}
		}
	}

	private void FillEngagementsTimephaseData(string dateRangeFrom, string dateRangeTo, int dateRangeUnits, DalDataAccess dataAccess, Dictionary<Guid, SvrDoc> projSvrDocs, ProjectUpdatesDataSet projectUpdatesData)
	{
		TimephasedIntervals timephasedIntervals = null;
		DateTime? dateTime = JsonUtility.DeserializeDateTime(dateRangeFrom);
		DateTime? dateTime2 = JsonUtility.DeserializeDateTime(dateRangeTo);
		DateTime startDate = ((dateTime.HasValue && dateTime.HasValue) ? dateTime.Value : Microsoft.Office.Project.Library.Constants.BadDate);
		DateTime endDate = ((dateTime2.HasValue && dateTime2.HasValue) ? dateTime2.Value : Microsoft.Office.Project.Library.Constants.BadDate2);
		AddTimephasedDataToEngagementDataSet(projectUpdatesData.Engagements, ref timephasedIntervals, startDate, endDate, (short)dateRangeUnits, dataAccess, projSvrDocs, out var _, out var committedHeaders, addProposed: false);
		if (committedHeaders == null || committedHeaders.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ProjectUpdatesDataSet.EngagementsRow engagement in projectUpdatesData.Engagements)
		{
			foreach (string item in committedHeaders)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",{0}", new object[1] { item });
			}
			engagement.UPDATE_COLUMN_NAMES += stringBuilder.ToString();
		}
	}

	private static ProjectUpdatesDataSet CreateUpdatesForSetStatusToCommitted(EngagementDataSet ds, IEnumerable<Guid> engagementsJustCommitted)
	{
		ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
		foreach (Guid item in engagementsJustCommitted)
		{
			EngagementDataSet.EngagementsRow engagementsRow = ds.Engagements.FindByEGMT_UID(item);
			if (engagementsRow == null)
			{
				ULS.SendTraceTag(7917833u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Monitorable, "Engagement {0} was not found in the post-updates data set, yet was present earlier in this same update.", item);
				continue;
			}
			if (engagementsRow.STATUS != 0)
			{
				if (string.IsNullOrEmpty(engagementsRow.RowError))
				{
					ULS.SendTraceTag(7917834u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Monitorable, "Engagement {0} was not committed but has no data i/o conflict.", item);
				}
				else
				{
					ULS.SendTraceTag(7917835u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "PWA: Engagement {0} encountered conflict {1}, so not sending an update to the status field.", item, engagementsRow.RowError);
				}
				continue;
			}
			List<string> list = new List<string>();
			ProjectUpdatesDataSet.EngagementsRow engagementsRow2 = projectUpdatesDataSet.Engagements.NewEngagementsRow();
			engagementsRow2.EGMT_UID = item;
			engagementsRow2.UPDATE_SEQUENCE_NUMBER = 0;
			list.Add("STATUS");
			engagementsRow2.PROJ_UID = engagementsRow.PROJ_UID;
			engagementsRow2.RES_UID = engagementsRow.RES_UID;
			engagementsRow2.STATUS = 0;
			engagementsRow2.EGMT_COMMITTED_CUSTOM_CONTOUR = engagementsRow.EGMT_COMMITTED_CUSTOM_CONTOUR;
			list.Add("EGMT_COMMITTED_CUSTOM_CONTOUR");
			engagementsRow2.UPDATE_COLUMN_NAMES = string.Join(",", list);
			projectUpdatesDataSet.Engagements.AddEngagementsRow(engagementsRow2);
			engagementsRow2.AcceptChanges();
			engagementsRow2.SetModified();
		}
		return projectUpdatesDataSet;
	}

	private static void SeparateAcceptsByType(NormalizedGridChangeList validatedChanges, IDictionary<Guid, EngagementClientDataInfo> egmtInfoDict, out IDictionary<Guid, EngagementClientDataInfo> acceptWithChangesViaNC, out IDictionary<Guid, EngagementClientDataInfo> acceptAsProposedViaNC, out IDictionary<Guid, EngagementClientDataInfo> acceptAsProposed)
	{
		HashSet<Guid> hashSet = validatedChanges.SelectMany((Change change) => change.Updates.Select((Update update) => (Guid)update.RecordKey)).ToSet();
		acceptWithChangesViaNC = new Dictionary<Guid, EngagementClientDataInfo>();
		acceptAsProposedViaNC = new Dictionary<Guid, EngagementClientDataInfo>();
		acceptAsProposed = new Dictionary<Guid, EngagementClientDataInfo>();
		foreach (KeyValuePair<Guid, EngagementClientDataInfo> item in egmtInfoDict)
		{
			if (hashSet.Contains(item.Key))
			{
				acceptWithChangesViaNC.Add(item);
			}
			else if (item.Value.Status == ResourceEngagements.Status.Rejected)
			{
				acceptAsProposedViaNC.Add(item);
			}
			else
			{
				acceptAsProposed.Add(item);
			}
		}
	}

	private static Change GetLatestOrNewChangeList(NormalizedGridChangeList validatedChanges)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		Change val = validatedChanges.OrderBy((Change change) => change.ChangeNumber).LastOrDefault();
		if (val == null)
		{
			Change val2 = new Change();
			val2.ChangeNumber = 0;
			val = val2;
			validatedChanges.AddRange((IEnumerable<Change>)(object)new Change[1] { val });
		}
		return val;
	}

	private IEnumerable<Guid> SetStatusToCommitted(EngagementDataSet ds, IDictionary<Guid, EngagementClientDataInfo> acceptAsProposed)
	{
		List<Guid> list = new List<Guid>();
		foreach (KeyValuePair<Guid, EngagementClientDataInfo> item in acceptAsProposed)
		{
			EngagementDataSet.EngagementsRow engagementsRow;
			if (item.Value.Status == ResourceEngagements.Status.Proposed && (engagementsRow = ds.Engagements.FindByEGMT_UID(item.Key)) != null)
			{
				engagementsRow.STATUS = 0;
				engagementsRow.EGMT_COMMITTED_CUSTOM_CONTOUR = engagementsRow.EGMT_PROPOSED_CUSTOM_CONTOUR;
				list.Add(item.Key);
			}
		}
		return list;
	}

	private static void GetEngagementsUpdatesFromNC(SvrDoc[] svrDocs, ProjectUpdatesDataSet projectUpdatesData)
	{
		foreach (SvrDoc doc in svrDocs)
		{
			NodeConsistencyChanges nodeConsistencyChanges = new NodeConsistencyChanges(doc);
			projectUpdatesData.Merge(nodeConsistencyChanges.GetNodeConsistencyChanges().UpdatesDataSet);
		}
	}

	private EngagementDataSet AddNCDataToDataSetAndSave(Dictionary<Guid, SvrDoc> projSvrDocs, IDictionary<Guid, EngagementClientDataInfo> egmtInfoDict, string comment, EngagementDataSet ds)
	{
		_context.Error.SendTraceTag(7164675u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "Commit Engagements With Data from Node Consistency");
		if (ds == null)
		{
			return null;
		}
		foreach (KeyValuePair<Guid, EngagementClientDataInfo> item in egmtInfoDict)
		{
			SvrDoc value = null;
			if (!projSvrDocs.TryGetValue(item.Value.ProjectUid, out value))
			{
				continue;
			}
			IEngagementData dataForEngagement = value.GetDataForEngagement(item.Key);
			if (dataForEngagement == null)
			{
				continue;
			}
			EngagementDataSet.EngagementsRow engagementsRow = ds.Engagements.FindByEGMT_UID(item.Key);
			if (engagementsRow == null)
			{
				continue;
			}
			DeleteCommittedSegmentsForEngagement(engagementsRow);
			engagementsRow.EGMT_NAME = dataForEngagement.engagementName;
			engagementsRow.RES_UID = dataForEngagement.resourceGuid;
			engagementsRow.STATUS = (byte)dataForEngagement.status;
			engagementsRow.EGMT_COMMITTED_CUSTOM_CONTOUR = dataForEngagement.committedCustomContour;
			List<EngagementSegment> committedSegments = dataForEngagement.committedSegments;
			foreach (EngagementSegment item2 in committedSegments)
			{
				EngagementDataSet.EngagementSegmentsRow engagementSegmentsRow = ds.EngagementSegments.NewEngagementSegmentsRow();
				engagementSegmentsRow.SEGMENT_START_DATE = item2.Start;
				engagementSegmentsRow.SEGMENT_FINISH_DATE = item2.Finish;
				engagementSegmentsRow.SEGMENT_WORK = (decimal)item2.Work;
				engagementSegmentsRow.SEGMENT_MAX_UNITS = (decimal)item2.Units;
				engagementSegmentsRow.SEGMENT_TYPE = 0;
				engagementSegmentsRow.EGMT_UID = item.Key;
				ds.EngagementSegments.Rows.Add(engagementSegmentsRow);
			}
		}
		AddEngagementComment(ds, comment);
		return UpdateEngagementsForResources(ds);
	}

	public bool SerializeColumn(string col)
	{
		return true;
	}

	private string ExtractAndSerializeChangesForGrid(NormalizedGridChangeList gridChanges, ProjectUpdatesDataSet projectUpdatesData, int lastChangeNumber, PJTextConvGenerator tcGen, bool serializeStatusChanges, List<Guid> deletedEngagements, List<Guid> engagementsWithoutErrors, List<Guid> engagementsWithErrors)
	{
		SortedDictionary<int, Project.WebNCResult> sortedDictionary = new SortedDictionary<int, Project.WebNCResult>();
		sortedDictionary[lastChangeNumber] = new Project.WebNCResult
		{
			UpdatesResults = new NodeConsistencyChangesInfo(projectUpdatesData)
		};
		IDictionary<Guid, ProjectTableType> tableChanges;
		IList<Change> list = JsGridChangeGenerator.ProjectUpdatesDataSettoJsGridChanges(sortedDictionary, out tableChanges, ignoreUnassignedAssignments: true);
		if (gridChanges != null)
		{
			JsGridChangeUtil.FilterChanges(_context, gridChanges, list, SerializeColumn, ViewConstants.ViewType.ENGAGEMENT, null);
		}
		FilterServerChanges(serializeStatusChanges, list);
		NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(_context, ViewConstants.ViewType.ENGAGEMENT, tcGen);
		normalizedGridChangeList.Populate(list);
		Dictionary<string, object> dictionary = new Dictionary<string, object>(2);
		dictionary["tableChangesMap"] = tableChanges;
		dictionary["changes"] = normalizedGridChangeList;
		if (deletedEngagements.Count > 0)
		{
			dictionary["deletedEngagements"] = deletedEngagements;
		}
		if (engagementsWithoutErrors.Count > 0)
		{
			dictionary["engagementsWithoutErrors"] = engagementsWithoutErrors;
		}
		if (engagementsWithErrors.Count > 0)
		{
			dictionary["engagementsWithErrors"] = engagementsWithErrors;
		}
		return SerializerHelpers.SerializeWithoutCompressedGuids(dictionary);
	}

	private static void FilterServerChanges(bool serializeStatusChanges, IList<Change> changesList)
	{
		foreach (Change changes in changesList)
		{
			changes.Updates = changes.Updates.OfType<Update>().Where(delegate(Update upd)
			{
				PropUpdate val = (PropUpdate)(object)((upd is PropUpdate) ? upd : null);
				if (val == null)
				{
					ULS.SendTraceTag(7890240u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "FilterServerChanges {0} failed to cast.", ((object)upd).ToString());
					return false;
				}
				return (!serializeStatusChanges) ? (val.FieldKey != "STATUS" && val.FieldKey != "RES_NAME") : (val.FieldKey != "RES_NAME");
			}).ToList();
		}
	}

	private Dictionary<Guid, int> UpdateResourceRequestsFromGridChanges(NormalizedGridChangeList changes, IDictionary<Guid, EngagementClientDataInfo> egmtInfoDict, DalDataAccess dataAccess, Dictionary<Guid, SvrDoc> projSvrDocs, Dictionary<string, DateTime[]> periods, ref Dictionary<Guid, int> resourceChanges, out int lastChangeNumber)
	{
		return UpdateResourceRequestsFromGridChanges(changes, egmtInfoDict, dataAccess, projSvrDocs, periods, null, ref resourceChanges, out lastChangeNumber);
	}

	private Dictionary<Guid, int> UpdateResourceRequestsFromGridChanges(NormalizedGridChangeList changes, IDictionary<Guid, EngagementClientDataInfo> egmtInfoDict, DalDataAccess dataAccess, Dictionary<Guid, SvrDoc> projSvrDocs, Dictionary<string, DateTime[]> periods, ISet<Guid> inactiveWorkResources, ref Dictionary<Guid, int> resourceChanges, out int lastChangeNumber)
	{
		ULS.SendTraceTag(7164676u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Verbose, "UpdateResourceRequestsFromGridChanges for {0} changes", changes.Count);
		ISvrEdit svrEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dataAccess);
		lastChangeNumber = 0;
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		foreach (Change change in changes)
		{
			if (change.ChangeNumber > lastChangeNumber)
			{
				lastChangeNumber = change.ChangeNumber;
			}
			Dictionary<Guid, List<PropUpdate>> dictionary2 = (from upd in change.Updates
				group upd by (Guid)upd.RecordKey).ToDictionary((IGrouping<Guid, Update> egmtGrp) => egmtGrp.Key, (IGrouping<Guid, Update> egmtGrp) => (from propUpd in egmtGrp.OfType<PropUpdate>()
				where (int)((Update)propUpd).Type == 2
				select propUpd).ToList());
			foreach (KeyValuePair<Guid, List<PropUpdate>> item in dictionary2)
			{
				List<PropUpdate> value = item.Value;
				value.Sort(new EngagementsFieldsComparer());
				Guid key = item.Key;
				foreach (PropUpdate item2 in value)
				{
					uint pid;
					int entity;
					bool pIDForColumn = DalDataAccess.GetPIDForColumn((item2.FieldKey == "RES_NAME") ? "RES_UID" : item2.FieldKey, out pid, out entity);
					bool flag = false;
					if (!pIDForColumn)
					{
						if (string.IsNullOrEmpty(item2.FieldKey) || !item2.FieldKey.StartsWith("TPD_COMM_", StringComparison.Ordinal))
						{
							_context.Error.AddGeneralErrorTag(7164678u, ULSCat.msoulscat_PS_Engagements, "Unknown PID for property:{0}.", PSErrorID.EngagementInvalidPID, item2.FieldKey);
							continue;
						}
						flag = true;
						entity = 8;
					}
					if (entity != 8)
					{
						_context.Error.AddGeneralErrorTag(7164679u, ULSCat.msoulscat_PS_Engagements, "Only engagement properties can be changed from this page.", PSErrorID.EngagementInvalidPID);
						continue;
					}
					Guid projectUid = egmtInfoDict[key].ProjectUid;
					object obj = item2.NewProp.DataValue;
					SvrDoc value2 = null;
					if (!projSvrDocs.TryGetValue(projectUid, out value2))
					{
						value2 = (projSvrDocs[projectUid] = svrEdit.InitSvrEditForDoc(projectUid) as SvrDoc);
					}
					if (value2 == null)
					{
						_context.Error.AddGeneralErrorTag(7164680u, ULSCat.msoulscat_PS_Engagements, "Invalid Project GUID", PSErrorID.ProjectIDInvalid, projectUid);
						continue;
					}
					value2.LoggingEnabled = true;
					value2.ApplyLogOnLoad = false;
					value2.LoadChangeLogOnLoad = true;
					value2.useProjectResources = false;
					IEngagementData dataForEngagement = value2.GetDataForEngagement(key);
					if (dataForEngagement == null)
					{
						dictionary[key] = 134217761;
						CheckSetDataResult(_context, 134217761);
						continue;
					}
					bool flag2 = inactiveWorkResources?.Contains(dataForEngagement.resourceGuid) ?? false;
					int num;
					if (dataForEngagement.status != ResourceEngagements.Status.Committed)
					{
						CheckSetDataResult(_context, num = value2.SetData(entity, key, 436207645u, ResourceEngagements.Status.Committed));
					}
					if (!flag)
					{
						if (pid == 436207643 && obj != null)
						{
							try
							{
								obj = (double)obj / 10000.0;
							}
							catch (InvalidCastException)
							{
								_context.Error.AddGeneralErrorTag(7628825u, ULSCat.msoulscat_PS_Engagements, "The value : {0} for units was not a number. EngagementUid : {1}.", PSErrorID.EngagementSetDataFailed, obj, key);
								continue;
							}
						}
						else if (pid == 436207621)
						{
							obj = new Guid(obj.ToString());
							flag2 = inactiveWorkResources?.Contains((Guid)obj) ?? false;
						}
						CheckSetDataResult(_context, num = value2.SetData(entity, key, pid, obj));
						if (num == 0 && flag2)
						{
							num = 134234124;
						}
						if (pid == 436207621)
						{
							resourceChanges[key] = num;
						}
					}
					else
					{
						DateTime dateTime;
						DateTime dateTime2;
						if (periods.TryGetValue(item2.FieldKey, out var value3))
						{
							dateTime = value3[0];
							dateTime2 = value3[1];
						}
						else
						{
							string[] array = item2.FieldKey.Substring("TPD_COMM_".Length).Split('#');
							if (array.Length != 2)
							{
								_context.Error.AddGeneralErrorTag(7628826u, ULSCat.msoulscat_PS_Engagements, "Invalid period change. FiledKey: {0}. EngagementUid: {1}", PSErrorID.EngagementSetDataFailed, item2.FieldKey, key);
								continue;
							}
							dateTime = GetDateTimeFromColumnName(array[0]);
							dateTime2 = GetDateTimeFromColumnName(array[1]);
							value3 = new DateTime[2] { dateTime, dateTime2 };
							periods.Add(item2.FieldKey, value3);
						}
						if (dateTime == DateTime.MinValue || dateTime2 == DateTime.MinValue)
						{
							_context.Error.AddGeneralErrorTag(7628827u, ULSCat.msoulscat_PS_Engagements, "Invalid start or finish date for a period. FieldKey: {0}.EngagementUid: {1} ", PSErrorID.EngagementSetDataFailed, item2.FieldKey, key);
							continue;
						}
						double num2 = 0.0;
						try
						{
							num2 = (double)obj;
						}
						catch (InvalidCastException)
						{
							_context.Error.AddGeneralErrorTag(7628828u, ULSCat.msoulscat_PS_Engagements, "The value : {0} for timephase: {1} was not a number. EngagementUid : {2}.", PSErrorID.EngagementSetDataFailed, obj, item2.FieldKey, key);
							continue;
						}
						CheckSetDataResult(_context, num = value2.SetPeriodData(entity, key, 436207644u, dateTime, dateTime2, num2, fRollup: false, fDisableSlowTaskRecompution: true));
						if (num == 0 && flag2)
						{
							num = 134234124;
						}
					}
					dictionary[key] = num;
				}
			}
		}
		return dictionary;
	}

	private DateTime GetDateTimeFromColumnName(string columnName)
	{
		try
		{
			return DateTime.Parse(columnName, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			_context.Error.AddGeneralErrorTag(7628829u, ULSCat.msoulscat_PS_Engagements, "Invalid date for timephased change", PSErrorID.EngagementSetDataFailed);
			return DateTime.MinValue;
		}
	}

	private static bool CheckSetDataResult(IPlatformContext context, int hr, bool addGeneralError = false)
	{
		PSErrorID pSErrorID;
		switch (hr)
		{
		case 134217733:
		case 134217739:
			pSErrorID = PSErrorID.EngagementSetDataValueInvalid;
			break;
		case 0:
			pSErrorID = PSErrorID.NoError;
			break;
		case 134234125:
			pSErrorID = PSErrorID.ResourceNotFound;
			break;
		case 134234124:
			pSErrorID = PSErrorID.ResourcePlanInactiveResourcesDisallowed;
			break;
		case 134217740:
			pSErrorID = PSErrorID.EngagementTimephasedDataMissing;
			break;
		case 134217761:
			pSErrorID = PSErrorID.EngagementNotFound;
			break;
		case 134217750:
			pSErrorID = PSErrorID.EngagementWorkValueInvalid;
			break;
		case 134234119:
			pSErrorID = PSErrorID.EngagementFinishDateValueInvalid;
			break;
		case 134234126:
			pSErrorID = PSErrorID.EngagementStartDateNotInitialized;
			break;
		default:
			pSErrorID = PSErrorID.EngagementSetDataFailed;
			break;
		}
		if (pSErrorID != PSErrorID.NoError)
		{
			if (addGeneralError)
			{
				context.Error.AddGeneralErrorTag(9213569u, ULSCat.msoulscat_PS_Engagements, string.Empty, pSErrorID);
			}
			else
			{
				ULS.SendTraceTag(7890241u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "CheckSetDataResult: Found an error during engagement update {0}", pSErrorID);
			}
		}
		return pSErrorID == PSErrorID.NoError;
	}

	private static bool CheckSetDataResultAndAddError(IPlatformContext context, int hr)
	{
		return CheckSetDataResult(context, hr, addGeneralError: true);
	}

	public void AddTimephasedDataToEngagementDataSet(DataTable engagementsDataTable, ref TimephasedIntervals timephasedIntervals, DateTime startDate, DateTime endDate, short timeScale, DalDataAccess dataAccess, Dictionary<Guid, SvrDoc> projSvrDocs, out ArrayList proposedHeaders, out ArrayList committedHeaders, bool addProposed = true, bool addCommitted = true)
	{
		if (engagementsDataTable == null)
		{
			_context.Error.SendTraceTag(6907469u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "DataTable sent for adding the timephased table is null");
			proposedHeaders = null;
			committedHeaders = null;
			return;
		}
		if (startDate.Equals(EngagementsBaseQueryInfo.MinimumDateRangeFrom) || endDate.Equals(EngagementsBaseQueryInfo.MaximumDateRangeTo))
		{
			_context.Error.SendTraceTag(6907471u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Invalid date range sent for populating the timephased data for engagements");
			proposedHeaders = null;
			committedHeaders = null;
			return;
		}
		PrepareTimephaseColumns(engagementsDataTable, ref timephasedIntervals, startDate, endDate, timeScale, addProposed, addCommitted, out proposedHeaders, out committedHeaders);
		if (dataAccess == null)
		{
			dataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		}
		if (projSvrDocs == null)
		{
			projSvrDocs = new Dictionary<Guid, SvrDoc>();
		}
		Microsoft.Office.Project.SvrDataEdit.SvrDataEdit svrDataEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dataAccess);
		int entityID = 8;
		if (engagementsDataTable.DataSet != null && engagementsDataTable.DataSet is EngagementDataSet)
		{
			_context.Dal.Engagement.PreloadDataEditInformation((EngagementDataSet)engagementsDataTable.DataSet);
		}
		else
		{
			_context.Dal.Engagement.PreloadDataEditInformation(engagementsDataTable, null, null);
		}
		for (int i = 0; i < engagementsDataTable.Rows.Count; i++)
		{
			DataRow dataRow = engagementsDataTable.Rows[i];
			Guid guid = DalDataAccess.ProjDataRow.ConvertGuid(dataRow["PROJ_UID"]);
			Guid guid2 = DalDataAccess.ProjDataRow.ConvertGuid(dataRow["EGMT_UID"]);
			SvrDoc value = null;
			if (!projSvrDocs.TryGetValue(guid, out value))
			{
				value = (projSvrDocs[guid] = svrDataEdit.InitSvrEditForDoc(guid, useProjectResources: false) as SvrDoc);
			}
			if (value == null)
			{
				_context.Error.SendTraceTag(6907472u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Cannot load the project {0} while adding timephased data for engagement {1} in EngagementDataSet", guid, guid2);
				continue;
			}
			IEngagementData dataForEngagement = value.GetDataForEngagement(guid2);
			if (dataForEngagement == null)
			{
				_context.Error.SendTraceTag(6907473u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Cannot get the data for the engagement {0} in project {1}", guid2, guid);
				continue;
			}
			bool flag = dataForEngagement.committedSegments.Count > 0;
			DateTime proposedStartDate = dataForEngagement.proposedStartDate;
			DateTime proposedFinishDate = dataForEngagement.proposedFinishDate;
			DateTime committedStartDate = dataForEngagement.committedStartDate;
			DateTime committedFinishDate = dataForEngagement.committedFinishDate;
			ResourceEngagements.Status status = dataForEngagement.status;
			int num = 0;
			foreach (TimephasedInterval timephasedInterval in timephasedIntervals)
			{
				bool flag2 = AreDatesBetweenInterval(proposedStartDate, proposedFinishDate, timephasedInterval.IntervalStart, timephasedInterval.IntervalEnd);
				bool flag3 = AreDatesBetweenInterval(committedStartDate, committedFinishDate, timephasedInterval.IntervalStart, timephasedInterval.IntervalEnd);
				object obj = null;
				if (addProposed && proposedHeaders != null && proposedHeaders.Count > 0)
				{
					string columnName = proposedHeaders[num].ToString();
					if (flag2)
					{
						obj = value.GetPeriodData(entityID, guid2, 436207640u, timephasedInterval.IntervalStart, timephasedInterval.IntervalEnd);
						dataRow[columnName] = ((obj != null) ? obj : DBNull.Value);
					}
				}
				if (addCommitted && committedHeaders != null && committedHeaders.Count > 0)
				{
					string columnName2 = committedHeaders[num].ToString();
					if (flag)
					{
						if (flag3)
						{
							object periodData = value.GetPeriodData(entityID, guid2, 436207644u, timephasedInterval.IntervalStart, timephasedInterval.IntervalEnd);
							dataRow[columnName2] = ((periodData != null) ? periodData : DBNull.Value);
						}
					}
					else if (flag2 && status == ResourceEngagements.Status.Proposed)
					{
						dataRow[columnName2] = ((obj != null) ? obj : DBNull.Value);
					}
				}
				num++;
			}
		}
	}

	private void PrepareTimephaseColumns(DataTable engagementsDataTable, ref TimephasedIntervals intervals, DateTime startDate, DateTime endDate, short timeScale, bool addProposed, bool addCommitted, out ArrayList proposedHeaders, out ArrayList committedHeaders)
	{
		if (intervals == null || intervals == TimephasedIntervals.Default)
		{
			Admin admin = new Admin(_context);
			int firstDayOfWeek = admin.GetFirstDayOfWeek();
			intervals = new TimephasedIntervals(startDate, endDate.GetEndOfDay(), (TimeScaleClass.TimeScale)timeScale, (DayOfWeek)firstDayOfWeek);
		}
		AddTimephasedColumnsToEngagementsTable(engagementsDataTable, intervals, addProposed, addCommitted, out proposedHeaders, out committedHeaders);
	}

	internal static bool IsResourceEngagementsFeatureEnabled(IPlatformContext context)
	{
		return ServerSettings.GetReadOnlySettings(context).GetValue<bool>("WADMIN_USE_ENGAGEMENTS");
	}

	internal static bool AreDatesBetweenInterval(DateTime startDate, DateTime finishDate, DateTime intervalStart, DateTime intervalFinish)
	{
		bool result = false;
		if (startDate != WinConst.s_bad_date && finishDate != WinConst.s_bad_date && finishDate >= startDate && intervalFinish > intervalStart)
		{
			result = intervalStart < finishDate && intervalFinish > startDate;
		}
		return result;
	}

	private static void AddTimephasedColumnsToEngagementsTable(DataTable timephasedDataTable, TimephasedIntervals intervals, bool addProposed, bool addCommitted, out ArrayList proposedHeaders, out ArrayList committedHeaders)
	{
		proposedHeaders = (addProposed ? new ArrayList(intervals.Count) : null);
		committedHeaders = (addCommitted ? new ArrayList(intervals.Count) : null);
		foreach (TimephasedInterval interval in intervals)
		{
			string timePhaseInternalName = GetTimePhaseInternalName(interval);
			if (addProposed)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "TPD_PROP_", timePhaseInternalName });
				if (!timephasedDataTable.Columns.Contains(text))
				{
					timephasedDataTable.Columns.Add(text, typeof(double));
				}
				proposedHeaders.Add(text);
			}
			if (addCommitted)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "TPD_COMM_", timePhaseInternalName });
				if (!timephasedDataTable.Columns.Contains(text2))
				{
					timephasedDataTable.Columns.Add(text2, typeof(double));
				}
				committedHeaders.Add(text2);
			}
		}
	}

	private static string GetTimePhaseInternalName(TimephasedInterval interval)
	{
		if (interval == null)
		{
			return string.Empty;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0:d}#{1:d}", new object[2] { interval.IntervalStart, interval.IntervalEnd });
	}

	internal static DateTime GetMinimumDateFromDataTable(DataTable dataTable, string dateTimeField)
	{
		DateTime result = EngagementsBaseQueryInfo.MinimumDateRangeFrom;
		if (dataTable != null && !string.IsNullOrEmpty(dateTimeField))
		{
			EnumerableRowCollection<DataRow> source = from row in dataTable.AsEnumerable()
				where !DBNull.Value.Equals(row[dateTimeField])
				select row;
			if (source.Count() > 0)
			{
				result = source.Select((DataRow row) => DalDataAccess.ProjDataRow.ConvertDateTime(row[dateTimeField])).Min();
			}
		}
		return result;
	}

	internal static DateTime GetMaximumDateFromDataTable(DataTable dataTable, string dateTimeField)
	{
		DateTime result = EngagementsBaseQueryInfo.MaximumDateRangeTo;
		if (dataTable != null && !string.IsNullOrEmpty(dateTimeField))
		{
			EnumerableRowCollection<DataRow> source = from row in dataTable.AsEnumerable()
				where !DBNull.Value.Equals(row[dateTimeField])
				select row;
			if (source.Count() > 0)
			{
				result = source.Select((DataRow row) => DalDataAccess.ProjDataRow.ConvertDateTime(row[dateTimeField])).Max();
			}
		}
		return result;
	}

	internal static DateTime GetMinimumDate(DateTime firstDate, DateTime secondDate)
	{
		DateTime minimumDateRangeFrom = EngagementsBaseQueryInfo.MinimumDateRangeFrom;
		if (!firstDate.Equals(EngagementsBaseQueryInfo.MinimumDateRangeFrom) && !secondDate.Equals(EngagementsBaseQueryInfo.MinimumDateRangeFrom))
		{
			return (firstDate < secondDate) ? firstDate : secondDate;
		}
		if (firstDate.Equals(EngagementsBaseQueryInfo.MinimumDateRangeFrom))
		{
			return secondDate;
		}
		return firstDate;
	}

	internal static DateTime GetMaximumDate(DateTime firstDate, DateTime secondDate)
	{
		DateTime maximumDateRangeTo = EngagementsBaseQueryInfo.MaximumDateRangeTo;
		if (!firstDate.Equals(EngagementsBaseQueryInfo.MaximumDateRangeTo) && !secondDate.Equals(EngagementsBaseQueryInfo.MaximumDateRangeTo))
		{
			return (firstDate > secondDate) ? firstDate : secondDate;
		}
		if (firstDate.Equals(EngagementsBaseQueryInfo.MaximumDateRangeTo))
		{
			return secondDate;
		}
		return firstDate;
	}

	internal static IEnumerable<Guid> FilterObjectsByPermissions(IDictionary<Guid, PermissionBitmask> permissions, IEnumerable<Guid> objectsToCheck, bool matchAny, params Guid[] permissionsToCheck)
	{
		if (objectsToCheck == null || permissionsToCheck == null)
		{
			return new Guid[0];
		}
		Func<PermissionBitmask, bool> match;
		if (matchAny)
		{
			match = (PermissionBitmask mask) => permissionsToCheck.Any((Guid g) => mask[g]);
		}
		else
		{
			match = (PermissionBitmask mask) => permissionsToCheck.All((Guid g) => mask[g]);
		}
		PermissionBitmask bitmask;
		return objectsToCheck.Where((Guid objUid) => permissions != null && permissions.TryGetValue(objUid, out bitmask) && match(bitmask));
	}
}
