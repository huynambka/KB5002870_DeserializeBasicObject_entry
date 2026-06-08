using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.Generated;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.ExchangeSync;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Resource : ResourceBase
{
	protected class ResourceCenterViewPropertyGroup : ViewPropertyGroup
	{
	}

	protected class TeamBuilderViewPropertyGroup : ResourceCenterViewPropertyGroup
	{
	}

	protected class ResourceAssignmentsViewPropertyGroup : ViewPropertyGroup
	{
	}

	internal class AssignmentQueryInfoMissingFields : FilterDalQueryInfoMissingFields
	{
	}

	internal class ResourceAssignmentsQueryInfoMissingFields : AssignmentQueryInfoMissingFields
	{
		public ResourceAssignmentsQueryInfoMissingFields()
		{
			for (int i = 0; i < 11; i++)
			{
				Add("AB_BASE_WORK_" + i);
				Add("AB_BASE_COST_" + i);
				Add("AB_BASE_FINISH_" + i);
				Add("AB_BASE_START_" + i);
				Add("AB_BASE_BUDGET_WORK_" + i);
				Add("AB_BASE_BUDGET_COST_" + i);
			}
			Add("TASK_PCT_COMP");
			Add("TASK_ACT_DUR");
			Add("TASK_PHY_PCT_COMP");
			Add("TASK_PARENT_UID");
			Add("TASK_UID");
			Add("MATERIAL_LABEL");
			Add("PROJ_OPT_MINUTES_PER_DAY");
			Add("ASSN_OWNER_NAME");
			Add("ASSN_STATUS_MANAGER_NAME");
			Add("ASSN_TEAM_STATUS_PENDING");
			Add("ASSN_IS_CONFIRMED");
			Add("RES_IS_TEAM");
			Add("ASSN_TEAM_STATUS_PENDING_SAVED");
			Add("TASK_ID");
			Add("TASK_WINPROJ_UNIQUE_ID");
			Add("ASSN_WORK_VAR");
			Add("RES_WORK_VAR");
			Add("TASK_WORK_VAR");
			Add("TASK_WBS");
			Add("TASK_VAC");
			Add("RES_VAC");
			Add("ASSN_VAC");
			Add("TASK_TOTAL_SLACK");
			Add("TASK_TCPI");
			Add("TaskSVP");
			Add("TASK_SV");
			Add("RES_SV");
			Add("ASSN_SV");
			Add("TASK_START_VAR");
			Add("TASK_START_SLACK");
			Add("TASK_START_DATE");
			Add("TASK_SPI");
			Add("TASK_REM_DUR");
			Add("TASK_REM_COST");
			Add("RES_REM_COST");
			Add("TASK_IS_RECURRING");
			Add("AssignmentProcessStatus");
			Add("TASK_PRIORITY");
			Add("RES_IS_OVERALLOCATED");
			Add("TASK_IS_OVERALLOCATED");
			Add("TASK_OUTLINE_NUM");
			Add("TASK_IS_MARKED");
			Add("TASK_LATE_START");
			Add("TASK_LATE_FINISH");
			Add("RES_ID");
			Add("TASK_HYPERLINK_ADDRESS");
			Add("ASSN_HYPERLINK_ADDRESS");
			Add("RES_HYPERLINK_ADDRESS");
			Add("RES_HYPERLINK_FRIENDLY_NAME");
			Add("ASSN_HYPERLINK_FRIENDLY_NAME");
			Add("TASK_HYPERLINK_FRIENDLY_NAME");
			Add("TASK_FREE_SLACK");
			Add("TASK_FIXED_COST_ACCRUAL");
			Add("TASK_FIXED_COST");
			Add("TASK_FINISH_VAR");
			Add("TASK_FINISH_DATE");
			Add("TASK_EVMETHOD");
			Add("TASK_EARLY_START");
			Add("TASK_EARLY_FINISH");
			Add("TASK_EAC");
			Add("TASK_DUR_VAR");
			Add("TASK_DUR");
			Add("TASK_SCHED_DUR");
			Add("RES_DEF_ASSN_OWNER_NAME");
			Add("TASK_DEADLINE");
			Add("TaskCVP");
			Add("RES_CV");
			Add("ASSN_CV");
			Add("TASK_CV");
			Add("TASK_CPI");
			Add("TASK_COST_VAR");
			Add("ASSN_COST_VAR");
			Add("RES_COST_VAR");
			Add("TASK_CONTACT");
			Add("TASK_CONSTRAINT_TYPE");
			Add("TASK_CONSTRAINT_DATE");
			Add("RES_BOOKING_TYPE");
			Add("TASK_BCWS");
			Add("RES_BCWS");
			Add("RES_BCWP");
			Add("TASK_BCWP");
			Add("TB_BASE_WORK_0");
			Add("TB_BASE_START_0");
			Add("TB_BASE_FINISH_0");
			Add("TB_BASE_DUR_0");
			Add("TB_BASE_COST_0");
			Add("TASK_ACWP");
			Add("RES_ACWP");
			Add("TB_BASE_COMMITMENT_FINISH_0");
			Add("TB_BASE_COMMITMENT_START_0");
			Add("TB_BASE_EST_DUR_0");
			Add("TB_BASE_EST_FINISH_0");
			Add("TB_BASE_EST_START_0");
			Add("TASK_DUR_TXT");
			Add("TASK_START_TXT");
			Add("TASK_FINISH_TXT");
		}
	}

	internal class ResourceAssignmentsGanttQueryInfoMissingFields : ResourceAssignmentsQueryInfoMissingFields
	{
	}

	internal class ResourceAssignmentsTimePhasedQueryInfoMissingFields : ResourceAssignmentsQueryInfoMissingFields
	{
	}

	internal class ResourceQueryInfoMissingFields : FilterDalQueryInfoMissingFields
	{
	}

	internal class ResourceCenterQueryInfoMissingFields : ResourceQueryInfoMissingFields
	{
		public ResourceCenterQueryInfoMissingFields()
		{
			Add("CORE_RES_TYPE");
			Add("RES_STD_RATE");
			Add("RES_OVT_RATE");
			Add("RES_COST_PER_USE");
			Add("RES_MAX_UNITS");
			Add("RES_WORKGROUP_MESSAGING");
			Add("WRES_LAST_CONNECT_DATE");
			Add("WRES_AD_GUID");
			Add("RES_CHECKEDOUT");
			Add("RES_IS_ACTIVE");
			Add("WRES_CAN_LOGIN");
			Add("WRES_CAN_LOGIN");
			Add("RES_DEF_ASSN_OWNER_NAME");
			Add("RES_TIMESHEET_MGR_NAME");
			Add("BASE_CAL_NAME");
			Add("RES_HYPERLINK_HREF");
		}
	}

	internal class TeamBuilderQueryInfoMissingFields : ResourceCenterQueryInfoMissingFields
	{
	}

	internal abstract class AssignmentQueryInfo : FilterDalQueryInfo
	{
		private IEnumerable<Guid> _projectUids;

		private IList<Guid> _resourceUids;

		private bool _includeSummaryTasks;

		private TextConverter _textConv;

		public IList<Guid> ResourceUids => _resourceUids;

		public bool IncludeSummaryTasks => _includeSummaryTasks;

		public TextConverter TextConv => _textConv;

		public override bool IncludeSummaryValuesInGroupRollup => true;

		protected override IEnumerable<Guid> FilterObjects => ResourceUids;

		public override CustomFieldDefinitionCollection LoadCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
		{
			return new CustomFieldUtility(base.Context, base.Store).LoadCustomFieldDefinitionsForProjects(_projectUids, mdPropUids);
		}

		public override DataSet Query()
		{
			DataSet dataSet = base.Query();
			_projectUids = new HashSet<Guid>(from dr in dataSet.Tables[Name].Rows.OfType<DataRow>()
				select (Guid)dr["PROJ_UID"]);
			return dataSet;
		}

		public AssignmentQueryInfo(IList<Guid> resourceUids, bool includeSummaryTasks, IPlatformContext context, DataStoreEnum store, TextConverter textConv, Filter filter, TimeSpan utcOffset)
			: base(context, store, filter)
		{
			_textConv = textConv;
			_resourceUids = resourceUids;
			_includeSummaryTasks = includeSummaryTasks;
			_textConv.Configuration.UtcOffsetTicks = utcOffset.Ticks;
		}
	}

	internal abstract class ResourceAssignmentsQueryInfo : AssignmentQueryInfo
	{
		private static List<FieldDataElement> _requiredAssignmentFields;

		private static readonly ResourceAssignmentsQueryInfoMissingFields _missingFields = new ResourceAssignmentsQueryInfoMissingFields();

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		private static Dictionary<string, string> _tableNamesMap;

		public override string Name => "ResourceAssignment";

		protected override string SQLViewName => FilterDal.AssignmentsViewQuery.ViewName;

		public override string CustomFieldTableName => "ResourceAssignmentCustomFields";

		public override string SQLName => "MSP_ASSIGNMENTS";

		public override bool UseSecondaryCustomFieldUid => true;

		public override IList<FieldDataElement> RequiredFields
		{
			get
			{
				if (_requiredAssignmentFields == null)
				{
					List<FieldDataElement> list = new List<FieldDataElement>();
					list.Add(new FieldDataElement(Name, "TASK_UID", sendLocalized: false, ConversionType.Guid));
					list.Add(new FieldDataElement(Name, "TASK_PARENT_UID", sendLocalized: false, ConversionType.Guid));
					list.Add(new FieldDataElement(Name, "PROJ_UID", sendLocalized: false, ConversionType.Guid));
					list.Add(new FieldDataElement(Name, "RES_MATERIAL_LABEL", sendLocalized: false, ConversionType.String));
					list.Add(new FieldDataElement(Name, "PROJ_OPT_MINUTES_PER_DAY", sendLocalized: false, ConversionType.Long));
					list.Add(new FieldDataElement(Name, "ASSN_UID", sendLocalized: false, ConversionType.Guid));
					list.Add(new FieldDataElement(Name, "AssignmentHyperlinkHref", sendLocalized: true, ConversionType.HyperlinkHRef));
					list.Add(new FieldDataElement(Name, "ASSN_PCT_WORK_COMPLETE", sendLocalized: true, ConversionType.Percent));
					list.Add(new FieldDataElement(Name, "TASK_IS_MILESTONE", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement(Name, "TASK_IS_CRITICAL", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement(Name, "TASK_IS_SUMMARY", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement(Name, "ASSN_START_DATE", sendLocalized: true, ConversionType.StartDate));
					list.Add(new FieldDataElement(Name, "PROJ_IDENTIFIER", sendLocalized: false, ConversionType.Guid));
					_requiredAssignmentFields = list;
				}
				return _requiredAssignmentFields;
			}
		}

		public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new Dictionary<ImportantColumn, string>
					{
						{
							ImportantColumn.Finish,
							"ASSN_FINISH_DATE"
						},
						{
							ImportantColumn.OutlineText,
							"TASK_NAME"
						},
						{
							ImportantColumn.Start,
							"ASSN_START_DATE"
						},
						{
							ImportantColumn.Key,
							"ASSN_UID"
						},
						{
							ImportantColumn.IsCritical,
							"TASK_IS_CRITICAL"
						},
						{
							ImportantColumn.IsMilestone,
							"TASK_IS_MILESTONE"
						}
					};
				}
				return _importantColumnMap;
			}
		}

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "TASK_NAME" });

		public override bool HierarchyEnabled => false;

		public override bool LinksEnabled => false;

		protected override Guid? FilterCategoryPermission => PSSecurityCategoryPermission.ViewResourceAssignmentsInAssignmentViews;

		protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.RESOURCEASSN;

		protected override FilterDal.JoinClause[] Joins => null;

		protected override Dictionary<string, string> TableNamesMap
		{
			get
			{
				if (_tableNamesMap == null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("ResourceAssignment", FilterDal.AssignmentsViewQuery.ViewName);
					dictionary.Add("ResourceAssignmentCustomFields", base.Store.GetSchemaName(base.Context.Dal) + ".MSP_ASSIGNMENT_CUSTOM_FIELDS_VIEW");
					_tableNamesMap = dictionary;
				}
				return _tableNamesMap;
			}
		}

		protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[2]
		{
			FilterDal.AssignmentsViewQuery.CreateInstance(base.Store, base.Context.Dal),
			FilterDal.AssignmentCustomFieldsViewQuery.CreateInstance(base.Store, base.Context.Dal)
		};

		protected DateTime EarliestDate { get; set; }

		protected DateTime LatestDate { get; set; }

		protected override DataSet InstantiateDataSet()
		{
			return new ResourceAssignmentDataSet();
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			base.TextConv.Cost.MultiplierEnabled = false;
			return base.TextConv;
		}

		public override ConversionType GetConversionType(string fieldName)
		{
			ConversionType conversionType = base.GetConversionType(fieldName);
			if (conversionType != ConversionType.Invalid)
			{
				return conversionType;
			}
			return ConversionType.String;
		}

		public override DateTime[] GetEarliestAndLatestDates()
		{
			return new DateTime[2] { EarliestDate, LatestDate };
		}

		public override DataSet Query()
		{
			ResourceAssignmentDataSet resourceAssignmentDataSet = base.Query() as ResourceAssignmentDataSet;
			resourceAssignmentDataSet.Tables[0].Columns.Add("AssignmentProcessStatus", typeof(string));
			foreach (ResourceAssignmentDataSet.ResourceAssignmentRow row in resourceAssignmentDataSet.ResourceAssignment.Rows)
			{
				string value = string.Empty;
				if (row.ASSN_PCT_WORK_COMPLETE == 100)
				{
					value = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_COMPLETED");
				}
				row["AssignmentProcessStatus"] = value;
			}
			if (!base.IncludeSummaryTasks)
			{
				IEnumerable<ResourceAssignmentDataSet.ResourceAssignmentRow> enumerable = from r in resourceAssignmentDataSet.ResourceAssignment.Rows.OfType<ResourceAssignmentDataSet.ResourceAssignmentRow>()
					where r.TASK_IS_SUMMARY
					select r;
				if (enumerable.Any())
				{
					foreach (ResourceAssignmentDataSet.ResourceAssignmentRow item in enumerable)
					{
						item.Delete();
					}
					resourceAssignmentDataSet.ResourceAssignment.AcceptChanges();
				}
			}
			ConversionTypeManager.ConvertCostColumns(resourceAssignmentDataSet.ResourceAssignment, toInternal: false, base.Context, ViewType);
			ConversionTypeManager.ConvertCustomFieldCosts(resourceAssignmentDataSet.ResourceAssignmentCustomFields, toInternal: false);
			return resourceAssignmentDataSet;
		}

		protected override Filter.FieldCollection GetFieldsForQuery(Filter.FieldCollection filterFields)
		{
			filterFields = base.GetFieldsForQuery(filterFields);
			Filter.FieldBase fieldBase = filterFields.Where((Filter.FieldBase field) => string.Equals(field.FieldName, "AssignmentProcessStatus", StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
			if (fieldBase != null)
			{
				filterFields.Remove(fieldBase);
			}
			return filterFields;
		}

		public ResourceAssignmentsQueryInfo(IList<Guid> resourceUids, bool includeSummaryTasks, IPlatformContext context, DataStoreEnum store, TextConverter textConv, Filter filter, DateTime? dateEarliest, DateTime? dateLatest, TimeSpan utcOffset)
			: base(resourceUids, includeSummaryTasks, context, store, textConv, filter, utcOffset)
		{
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(context);
			EarliestDate = (dateEarliest.HasValue ? dateEarliest.Value : currentDateTime);
			LatestDate = (dateLatest.HasValue ? dateLatest.Value : currentDateTime.AddDays(10.0));
		}
	}

	internal class ResourceAssignmentsGanttQueryInfo : ResourceAssignmentsQueryInfo
	{
		public override bool GanttEnabled => true;

		public override GanttSourceType GanttSource => GanttSourceType.Assignment;

		public ResourceAssignmentsGanttQueryInfo(IList<Guid> resourceUids, bool includeSummaryTasks, IPlatformContext context, DataStoreEnum store, TextConverter textConv, Filter filter, DateTime? dateEarliest, DateTime? dateLatest, TimeSpan utcOffset)
			: base(resourceUids, includeSummaryTasks, context, store, textConv, filter, dateEarliest, dateLatest, utcOffset)
		{
		}
	}

	internal class ResourceAssignmentsTimephasedQueryInfo : ResourceAssignmentsQueryInfo
	{
		private bool myIsOvertimeWorkEnabled;

		private bool myIsScheduledWorkEnabled;

		private ICollection<string> TimephasedFieldKeys { get; set; }

		public ICollection<PivotedGridColumn> TimephasedColumns { get; private set; }

		public override bool GanttEnabled => false;

		private static IEnumerable<FieldDataElement> ConcatFields(IEnumerable<FieldDataElement> fields, IEnumerable<FieldDataElement> timephasedFields)
		{
			foreach (FieldDataElement field in fields)
			{
				yield return field;
			}
			foreach (FieldDataElement timephasedField in timephasedFields)
			{
				yield return timephasedField;
			}
		}

		protected override IEnumerable<FieldDataElement> BuildFields()
		{
			IEnumerable<FieldDataElement> fields = base.BuildFields();
			IList<FieldDataElement> list = new List<FieldDataElement>();
			if (TimephasedFieldKeys != null)
			{
				foreach (string timephasedFieldKey in TimephasedFieldKeys)
				{
					FieldDataElement fieldDataElement = new FieldDataElement(Name, timephasedFieldKey, sendLocalized: true, ConversionType.Work, sendData: false);
					fieldDataElement.RollupType = RollupType.Sum;
					list.Add(fieldDataElement);
				}
			}
			return ConcatFields(fields, list);
		}

		public override DataSet Query()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Expected O, but got Unknown
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Expected O, but got Unknown
			DataSet dataSet = base.Query();
			DataTable resAssnTimephasedDataForGrid = GetResAssnTimephasedDataForGrid((ResourceAssignmentDataSet)dataSet, base.EarliestDate, base.LatestDate, new DalDataAccess(base.Context.Dal, base.Store));
			DataTable dataTable = dataSet.Tables[Name];
			TimephasedColumns = new List<PivotedGridColumn>();
			TimephasedFieldKeys = new List<string>();
			if (dataTable.Rows.Count > 0)
			{
				int num = 0;
				DateTime dateTime = base.EarliestDate;
				while (dateTime <= base.LatestDate)
				{
					string text = dateTime.Date.ToString(CultureInfo.InvariantCulture);
					PivotedGridColumn val = new PivotedGridColumn();
					((BaseGridColumn)val).ColumnKey = text;
					((BaseGridColumn)val).Name = base.TextConv.Date.ToString(dateTime.Date, DateFormatType.ShortDate);
					IList<string> list = (IList<string>)(((BaseGridColumn)val).FieldKeys = new List<string>());
					((BaseGridColumn)val).Width = 100;
					PivotedGridColumn item = val;
					TimephasedColumns.Add(item);
					foreach (GridTimephasedDataType value in Enum.GetValues(typeof(GridTimephasedDataType)))
					{
						if ((value != GridTimephasedDataType.Work || myIsScheduledWorkEnabled) && (value != GridTimephasedDataType.ActualOvertimeWork || myIsOvertimeWorkEnabled))
						{
							string text2 = Enum.GetName(typeof(GridTimephasedDataType), value) + "_" + text;
							TimephasedFieldKeys.Add(text2);
							list.Add(text2);
							dataTable.Columns.Add(text2, typeof(int));
						}
					}
					dateTime = dateTime.AddDays(1.0);
					num++;
				}
				string text3 = PSResourceManager.PSI.GetString("RESOURCE_ASSN_TIMEPHASED_TOTAL_COLUMN_CAPTION");
				PivotedGridColumn val2 = new PivotedGridColumn();
				((BaseGridColumn)val2).ColumnKey = "total";
				((BaseGridColumn)val2).Name = text3;
				((BaseGridColumn)val2).FieldKeys = new List<string>();
				((BaseGridColumn)val2).Width = 100;
				TimephasedColumns.Add(val2);
				foreach (GridTimephasedDataType value2 in Enum.GetValues(typeof(GridTimephasedDataType)))
				{
					if ((value2 != GridTimephasedDataType.Work || myIsScheduledWorkEnabled) && (value2 != GridTimephasedDataType.ActualOvertimeWork || myIsOvertimeWorkEnabled))
					{
						string text4 = Enum.GetName(typeof(GridTimephasedDataType), value2) + "_" + text3;
						TimephasedFieldKeys.Add(text4);
						((List<string>)((BaseGridColumn)val2).FieldKeys).Add(text4);
						dataTable.Columns.Add(text4, typeof(int));
					}
				}
				Dictionary<Guid, DataRow> dictionary = PSDBUtility.BuildDictionaryTableIndex(dataTable, dataTable.Columns["ASSN_UID"]);
				DataColumn column = resAssnTimephasedDataForGrid.Columns["WWORK_TYPE"];
				DataColumn column2 = resAssnTimephasedDataForGrid.Columns["WWORK_START"];
				DataColumn column3 = resAssnTimephasedDataForGrid.Columns["WWORK_VALUE"];
				foreach (DataRow row in resAssnTimephasedDataForGrid.Rows)
				{
					string text5 = ((DateTime)row[column2]).Date.ToString(CultureInfo.InvariantCulture);
					string text6 = Enum.GetName(typeof(GridTimephasedDataType), (GridTimephasedDataType)row[column]) + "_" + text5;
					string columnName = Enum.GetName(typeof(GridTimephasedDataType), row[column]) + "_" + text3;
					if (TimephasedFieldKeys.Contains(text6))
					{
						dictionary[(Guid)row["ASSN_UID"]][text6] = row[column3];
						int num2 = ((dictionary[(Guid)row["ASSN_UID"]][columnName] != DBNull.Value) ? ((int)dictionary[(Guid)row["ASSN_UID"]][columnName]) : 0);
						dictionary[(Guid)row["ASSN_UID"]][columnName] = num2 + (int)row[column3];
					}
				}
			}
			return dataSet;
		}

		public ResourceAssignmentsTimephasedQueryInfo(IList<Guid> resourceUids, bool includeSummaryTasks, IPlatformContext context, DataStoreEnum store, TextConverter textConv, Filter filter, DateTime? dateEarliest, DateTime? dateLatest, bool isOvertimeWorkEnabled, bool isScheduledWorkEnabled, TimeSpan utcOffset)
			: base(resourceUids, includeSummaryTasks, context, store, textConv, filter, dateEarliest, dateLatest, utcOffset)
		{
			myIsOvertimeWorkEnabled = isOvertimeWorkEnabled;
			myIsScheduledWorkEnabled = isScheduledWorkEnabled;
		}
	}

	internal abstract class ResourceQueryInfo : FilterDalQueryInfo
	{
		private TextConverter _textConv;

		public TextConverter TextConv => _textConv;

		protected override IEnumerable<Guid> FilterObjects => null;

		protected abstract Guid UserGlobalPermission { get; }

		public override DataSet Query()
		{
			DataSet dataSet = base.Query();
			dataSet.Tables[Name].Columns["RES_UID"].DefaultValue = Guid.Empty;
			dataSet.Tables[Name].Columns["RES_NAME"].DefaultValue = string.Empty;
			dataSet.Tables[Name].Columns["RES_ID"].DefaultValue = -1;
			return dataSet;
		}

		public override CustomFieldDataSet LoadLocalCustomFieldDefinitions()
		{
			return new CustomFieldDataSet();
		}

		public ResourceQueryInfo(IPlatformContext context, DataStoreEnum store, TextConverter textConv, Filter filter)
			: base(context, store, filter)
		{
			_textConv = textConv;
		}
	}

	internal class ResourceCenterQueryInfo : ResourceQueryInfo
	{
		protected bool _filterByRBS;

		private static List<FieldDataElement> _requiredResourceFields;

		private static readonly ResourceCenterQueryInfoMissingFields _missingFields = new ResourceCenterQueryInfoMissingFields();

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		public override string Name => "Resources";

		public override string CustomFieldTableName => "ResourceCustomFields";

		public override string SQLName => "MSP_RESOURCES";

		public override bool FilterByRBS
		{
			get
			{
				return _filterByRBS;
			}
			set
			{
				_filterByRBS = value;
			}
		}

		public override IList<FieldDataElement> RequiredFields
		{
			get
			{
				if (_requiredResourceFields == null)
				{
					List<FieldDataElement> list = new List<FieldDataElement>();
					list.Add(new FieldDataElement("Resources", "CORE_RES_TYPE", sendLocalized: true, ConversionType.CoreResourceType));
					list.Add(new FieldDataElement("Resources", "RES_UID", sendLocalized: false, ConversionType.Guid));
					list.Add(new FieldDataElement("Resources", "RES_ID", sendLocalized: false, ConversionType.Long));
					list.Add(new FieldDataElement("Resources", "RES_TYPE", sendLocalized: false, ConversionType.Long));
					list.Add(new FieldDataElement("Resources", "RES_CHECKEDOUT", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement("Resources", "ResourceIsGeneric", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement("Resources", "ResourceIsBudget", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement("Resources", "RES_IS_ACTIVE", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement("Resources", "RES_ACCRUE_AT", sendLocalized: true, ConversionType.Accrual));
					list.Add(new FieldDataElement("Resources", "RES_BOOKING_TYPE", sendLocalized: true, ConversionType.BookingType));
					list.Add(new FieldDataElement("Resources", "RES_CAN_LEVEL", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement("Resources", "RES_HAS_ASSN_IN_PROGRESS", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement("Resources", "RES_IS_OVERALLOCATED", sendLocalized: true, ConversionType.YesNo));
					list.Add(new FieldDataElement("Resources", "RES_HYPERLINK_ADDRESS", sendLocalized: true, ConversionType.String));
					_requiredResourceFields = list;
				}
				return _requiredResourceFields;
			}
		}

		public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new ConcurrentDictionary<ImportantColumn, string>(new KeyValuePair<ImportantColumn, string>[3]
					{
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.OutlineText, "RES_NAME"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Key, "RES_ID"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.UidKey, "RES_UID")
					});
				}
				return _importantColumnMap;
			}
		}

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "RES_NAME" });

		public override bool GanttEnabled => false;

		public override bool HierarchyEnabled => false;

		public override bool LinksEnabled => false;

		protected override Guid? FilterCategoryPermission => PSSecurityCategoryPermission.ViewEnterpriseResourceData;

		protected override FilterDal.JoinClause[] Joins => null;

		public override bool ShouldDoPostSliceCustomFieldsQuery => true;

		protected override Dictionary<string, string> TableNamesMap
		{
			get
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("ResourceCustomFields", "MSP_RESOURCE_CUSTOM_FIELDS_VIEW");
				return dictionary;
			}
		}

		protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[2]
		{
			FilterDal.ResourcesViewQuery.CreateInstance(base.Store, base.Context.Dal),
			FilterDal.ResourceCustomFieldsViewQuery.CreateInstance(base.Store, base.Context.Dal)
		};

		protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.RESCENTER;

		protected override Guid UserGlobalPermission => PSSecurityGlobalPermission.ViewResourceCenter;

		protected override DataSet InstantiateDataSet()
		{
			return new ResourceDataSet();
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			base.TextConv.Cost.MultiplierEnabled = false;
			return base.TextConv;
		}

		public override ConversionType GetConversionType(string fieldName)
		{
			ConversionType? fieldConversionType = base.Context.GetFieldConversionType(fieldName, ViewConstants.ViewType.RESCENTER);
			if (!fieldConversionType.HasValue)
			{
				return ConversionType.String;
			}
			return fieldConversionType.Value;
		}

		public override void PopulateGroupingRows(GridSerializer gs, IEnumerable<GroupingNode> nodes)
		{
			base.PopulateGroupingRows(gs, nodes);
			foreach (GroupingNode node in nodes)
			{
				((HierarchyNode)node).Row["RES_CAN_LEVEL"] = DBNull.Value;
			}
		}

		public override DataSet Query()
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("ResourceCenterQueryInfo.Query", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				if (!new Security(base.Context).CheckUserGlobalPermission(UserGlobalPermission))
				{
					return null;
				}
				DataSet dataSet = base.Query();
				(from row in dataSet.Tables[Name].Rows.OfType<DataRow>()
					where (int)row["RES_TYPE"] <= 1 || (int)row["RES_TYPE"] == 101
					select row).Apply(delegate(DataRow row)
				{
					row.Delete();
				});
				ConversionTypeManager.ConvertCostColumns(dataSet.Tables[Name], toInternal: false, base.Context, ViewType);
				ConversionTypeManager.ConvertCustomFieldCosts(dataSet.Tables[CustomFieldTableName], toInternal: false);
				dataSet.AcceptChanges();
				return dataSet;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		public ResourceCenterQueryInfo(IPlatformContext context, DataStoreEnum store, TextConverter textConv, Filter filter)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected O, but got Unknown
			ValueLocalizer val = null;
			base._002Ector(context, store, textConv, filter);
			IDictionary<string, ValueLocalizer> customValueLocalizers = base.CustomValueLocalizers;
			if (val == null)
			{
				val = (ValueLocalizer)((DataRow row, object value) => (!IsGroupingRow(row)) ? null : string.Empty);
			}
			customValueLocalizers["RES_UID"] = val;
		}
	}

	public class TeamBuilderQueryInfo : ResourceCenterQueryInfo
	{
		private IDictionary<ImportantColumn, string> _importantColumnMap;

		protected override Guid UserGlobalPermission => PSSecurityGlobalPermission.ViewTeamBuilder;

		protected override Guid? FilterCategoryPermission => PSSecurityCategoryPermission.AssignResource;

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new Dictionary<ImportantColumn, string>
					{
						{
							ImportantColumn.OutlineText,
							"RES_NAME"
						},
						{
							ImportantColumn.Key,
							"RES_UID"
						}
					};
				}
				return _importantColumnMap;
			}
		}

		public TeamBuilderQueryInfo(IPlatformContext context, DataStoreEnum store, TextConverter textConv, Filter filter)
			: base(context, store, textConv, filter)
		{
		}

		public override DataSet Query()
		{
			DataSet dataSet = base.Query();
			(from row in dataSet.Tables[Name].Rows.OfType<DataRow>()
				where (int)row["RES_TYPE"] > 100
				select row).Apply(delegate(DataRow row)
			{
				row.Delete();
			});
			dataSet.AcceptChanges();
			return dataSet;
		}
	}

	public class ResPlanTeamBuilderQueryInfo : TeamBuilderQueryInfo
	{
		public ResPlanTeamBuilderQueryInfo(IPlatformContext context, DataStoreEnum store, TextConverter textConv, Filter filter)
			: base(context, store, textConv, filter)
		{
		}

		public override DataSet Query()
		{
			DataSet dataSet = base.Query();
			(from row in dataSet.Tables[Name].Rows.OfType<DataRow>()
				where (int)row["RES_TYPE"] > 20
				select row).Apply(delegate(DataRow row)
			{
				row.Delete();
			});
			dataSet.AcceptChanges();
			return dataSet;
		}
	}

	internal abstract class TeamQueryInfo : TableQueryInfo
	{
		protected Dictionary<string, ConversionType> TeamQueryConvTypes = new Dictionary<string, ConversionType>();

		protected Guid _projectUid;

		protected TextConverter _textConv;

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		protected List<GridColumn> _columns;

		protected List<FieldDataElement> _fields;

		public override bool HierarchyEnabled => false;

		public override bool GanttEnabled => false;

		public override bool LinksEnabled => false;

		public override bool EditingEnabled => true;

		public override IDictionary<string, string> PresenceDisplayNameToIdentifierFieldMap
		{
			get
			{
				IDictionary<string, string> presenceDisplayNameToIdentifierFieldMap = base.PresenceDisplayNameToIdentifierFieldMap;
				presenceDisplayNameToIdentifierFieldMap["RES_NAME"] = "WRES_EMAIL";
				return presenceDisplayNameToIdentifierFieldMap;
			}
		}

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "RES_NAME" });

		public override string CustomFieldTableName => null;

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new Dictionary<ImportantColumn, string>
					{
						{
							ImportantColumn.OutlineText,
							"RES_NAME"
						},
						{
							ImportantColumn.Key,
							"RES_UID"
						}
					};
				}
				return _importantColumnMap;
			}
		}

		public IEnumerable<GridColumn> Columns
		{
			get
			{
				if (_columns == null)
				{
					BuildColumns();
				}
				return _columns;
			}
		}

		public override IEnumerable<FieldDataElement> Fields
		{
			get
			{
				if (_fields == null)
				{
					BuildFields();
				}
				return _fields;
			}
		}

		public TeamQueryInfo(Guid projectUid, IPlatformContext context, DataStoreEnum store, TextConverter textConv)
			: base(context, store)
		{
			_textConv = textConv;
			_projectUid = projectUid;
			TeamQueryConvTypes.Add("PROJ_UID", ConversionType.Guid);
			TeamQueryConvTypes.Add("RES_UID", ConversionType.Guid);
			TeamQueryConvTypes.Add("NEW_RES_UID", ConversionType.Guid);
			TeamQueryConvTypes.Add("RES_NAME", ConversionType.String);
			TeamQueryConvTypes.Add("WRES_EMAIL", ConversionType.String);
			TeamQueryConvTypes.Add("RES_BOOKING_TYPE", ConversionType.BookingType);
			TeamQueryConvTypes.Add("RES_HAS_ACTUALS", ConversionType.BOOL);
			TeamQueryConvTypes.Add("RES_TYPE", ConversionType.ResourceType);
			TeamQueryConvTypes.Add("RES_IS_ENTERPRISE_RESOURCE", ConversionType.BOOL);
		}

		public override ConversionType GetConversionType(string fieldName)
		{
			if (TeamQueryConvTypes.TryGetValue(fieldName, out var value))
			{
				return value;
			}
			return base.GetConversionType(fieldName);
		}

		protected abstract void BuildColumns();

		protected abstract void BuildFields();

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			return _textConv;
		}
	}

	internal class TeamBuilderTeamQueryInfo : TeamQueryInfo
	{
		public override string Name => "ProjectTeam";

		public TeamBuilderTeamQueryInfo(Guid projectUid, IPlatformContext context, DataStoreEnum store, TextConverter textConv)
			: base(projectUid, context, store, textConv)
		{
		}

		protected override void BuildColumns()
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected O, but got Unknown
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected O, but got Unknown
			_columns = new List<GridColumn>();
			List<GridColumn> columns = _columns;
			GridColumn val = new GridColumn();
			((BaseGridColumn)val).Name = PrjAdminResourceManager.GetString("PSLS_FIELDNAME_ResourceName", base.Context);
			((BaseGridColumn)val).Width = 100;
			((BaseGridColumn)val).ColumnKey = "RES_NAME";
			val.FieldKey = "RES_NAME";
			val.IsVisible = true;
			val.IsHidable = false;
			val.IsSortable = false;
			val.IsAutoFilterable = false;
			columns.Add(val);
			List<GridColumn> columns2 = _columns;
			GridColumn val2 = new GridColumn();
			((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("BUILD_TEAM_BOOKING_TYPE_COL_LBL");
			((BaseGridColumn)val2).Width = 100;
			((BaseGridColumn)val2).ColumnKey = "RES_BOOKING_TYPE";
			val2.FieldKey = "RES_BOOKING_TYPE";
			val2.IsVisible = true;
			val2.IsHidable = false;
			val2.IsSortable = false;
			val2.IsAutoFilterable = false;
			columns2.Add(val2);
		}

		protected override void BuildFields()
		{
			_fields = new List<FieldDataElement>();
			_fields.Add(new FieldDataElement(Name, "RES_UID", sendLocalized: false, ConversionType.Guid));
			_fields.Add(new FieldDataElement(Name, "RES_ID", sendLocalized: false, ConversionType.Long));
			_fields.Add(new FieldDataElement(Name, "RES_BOOKING_TYPE", sendLocalized: true, ConversionType.BookingType));
			_fields.Add(new FieldDataElement(Name, "RES_HAS_ACTUALS", sendLocalized: false, ConversionType.BOOL));
			_fields.Add(new FieldDataElement(Name, "RES_NAME", sendLocalized: true, ConversionType.String));
			_fields.Add(new FieldDataElement(Name, "WRES_EMAIL", sendLocalized: true, ConversionType.String));
			_fields.Add(new FieldDataElement(Name, "RES_TYPE", sendLocalized: false, ConversionType.Long));
		}

		public override DataSet Query()
		{
			ProjectTeamDataSet projectTeamDataSet = new Project(base.Context).ReadSyncProjectTeam(_projectUid);
			ProjectTeamDataSet.ProjectTeamDataTable projectTeam = projectTeamDataSet.ProjectTeam;
			projectTeam.PrimaryKey = new DataColumn[1] { projectTeamDataSet.ProjectTeam.Columns["RES_UID"] };
			return projectTeamDataSet;
		}
	}

	internal class ResPlanTeamQueryInfo : TeamQueryInfo
	{
		public override string Name => "PlanResources";

		public ResPlanTeamQueryInfo(Guid projectUid, IPlatformContext context, DataStoreEnum store, TextConverter textConv)
			: base(projectUid, context, store, textConv)
		{
			TeamQueryConvTypes.Add("HAS_RESPLAN_ASSN", ConversionType.BOOL);
			TeamQueryConvTypes.Add("ASSN_UID", ConversionType.Guid);
			TeamQueryConvTypes.Add("ASSN_BOOKING_TYPE", ConversionType.BookingType);
		}

		public override ConversionType GetConversionType(string fieldName)
		{
			if (fieldName.StartsWith("Interval", StringComparison.Ordinal))
			{
				return ConversionType.Number;
			}
			return base.GetConversionType(fieldName);
		}

		protected override void BuildColumns()
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected O, but got Unknown
			_columns = new List<GridColumn>();
			List<GridColumn> columns = _columns;
			GridColumn val = new GridColumn();
			((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("BUILD_TEAM_RESOURCE_NAME_COL_LBL");
			((BaseGridColumn)val).Width = 100;
			((BaseGridColumn)val).ColumnKey = "RES_NAME";
			val.FieldKey = "RES_NAME";
			val.IsVisible = true;
			val.IsHidable = false;
			val.IsSortable = false;
			val.IsAutoFilterable = false;
			columns.Add(val);
		}

		protected override void BuildFields()
		{
			_fields = new List<FieldDataElement>();
			_fields.Add(new FieldDataElement(Name, "RES_UID", sendLocalized: false, ConversionType.Guid));
			_fields.Add(new FieldDataElement(Name, "RES_NAME", sendLocalized: true, ConversionType.String));
			_fields.Add(new FieldDataElement(Name, "WRES_EMAIL", sendLocalized: false, ConversionType.String));
			_fields.Add(new FieldDataElement(Name, "RES_TYPE", sendLocalized: false, ConversionType.Long));
		}

		public override DataSet Query()
		{
			Filter filter = new Filter();
			filter.FilterTableName = Name;
			filter.Fields.Add(new Filter.Field(Name, "RES_UID"));
			filter.Fields.Add(new Filter.Field(Name, "RES_NAME"));
			filter.Fields.Add(new Filter.Field(Name, "WRES_EMAIL"));
			filter.Fields.Add(new Filter.Field(Name, "RES_TYPE"));
			filter.Fields.Add(new Filter.Field(Name, "HAS_RESPLAN_ASSN"));
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(base.Context);
			return new ResourcePlan(base.Context).ReadResourcePlan(filter.GetXml(), _projectUid, currentDateTime, currentDateTime, 3, timephasedFTE: false, autoCheckOut: false);
		}
	}

	private class ResourceInfo : IJsonSerializable
	{
		private string _name;

		private int _coreResType;

		private int _resType;

		private int _id;

		public int CoreResourceType => _coreResType;

		public int ResourceType => _resType;

		public int Id => _id;

		public string Name => _name;

		public ResourceInfo(string name, int id, int coreResType, int resType)
		{
			_name = name;
			_id = id;
			_coreResType = coreResType;
			_resType = resType;
		}

		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, (object)this);
		}
	}

	private class SortByAvailFromDate : IComparer
	{
		private DataRowVersion _drv;

		private DataColumn _availFrom;

		public SortByAvailFromDate(DataRowVersion drv, DataColumn availFrom)
		{
			_drv = drv;
			_availFrom = availFrom;
		}

		public int Compare(object x, object y)
		{
			return DateTime.Compare(AvailFrom(x, _drv, _availFrom), AvailFrom(y, _drv, _availFrom));
		}
	}

	private class RateSegCompareOnDate : IComparer
	{
		public int Compare(object x, object y)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return RelTime.Compare(((RateSeg)x).Offset, ((RateSeg)y).Offset);
		}
	}

	private CalendarAdapterUtilities adapterUtilities;

	public static Dictionary<string, Type> _ExtraResourceAssignmentFields;

	public static DateTime MinimumDate = WinConst.s_min_date.AddDays(-1.0);

	public static DateTime MaximumDate = WinConst.s_max_date;

	protected CalendarAdapterUtilities AdapterUtilities
	{
		get
		{
			if (adapterUtilities == null)
			{
				adapterUtilities = new CalendarAdapterUtilities(_context);
			}
			return adapterUtilities;
		}
	}

	public static Dictionary<string, Type> ResourceAssignmentFields
	{
		get
		{
			if (_ExtraResourceAssignmentFields != null)
			{
				return _ExtraResourceAssignmentFields;
			}
			return _ExtraResourceAssignmentFields = InitResAssignmentFields(_ExtraResourceAssignmentFields);
		}
	}

	public Resource(IPlatformContext context)
		: base(context)
	{
	}

	public ResourceDataSet ReadResourcesByProjectUidList(Guid[] projectUids, string xmlFilter)
	{
		Guid[] array = new Guid[0];
		Guid guid = new Guid("702b42f4-d4b4-4dae-ad75-fd09021c90f1");
		bool flag = _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageUsersAndGroups);
		if (flag)
		{
			_context.Error.SendTraceTag(16853010u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadResourcesByProjectUidList: High-privileged user");
			array = (from dr in _context.Dal.Resource.GetAllUserAndResourceUids().Tables[0].Rows.OfType<DataRow>()
				select dr.Field<Guid>("RES_UID")).ToArray();
		}
		else
		{
			_context.Error.SendTraceTag(16853011u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadResourcesByProjectUidList: Low-privileged user");
			_context.Error.SendTraceTag(16853012u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadResourcesByProjectUidList: Low-privileged user--project level security");
			Security securityWorkerObject = GetSecurityWorkerObject();
			HashSet<Guid> securityTrimmedProjectUIDs = securityWorkerObject.GetSecurityTrimmedProjectUIDs(projectUids, PSSecurityCategoryPermission.OpenProject);
			array = ((!ProjectResPubIndexAddDatabaseUpgrade.IsInstalled(_context.Dal) || !ProjectResDraftIndexAddDatabaseUpgrade.IsInstalled(_context.Dal) || SPKillSwitch.IsActivated(guid, "5/9/2017", "ProjectServer_ResourceByProjectUidListKillSwitch")) ? (from r in _context.Dal.Operational.Resource.ReadResourceUidsByProjectUIDList_Obsolete(securityTrimmedProjectUIDs).Tables[0].AsEnumerable()
				select r.Field<Guid?>("RES_UID") into g
				where g.HasValue && g.HasValue
				select g.Value).ToArray() : (from r in _context.Dal.Operational.Resource.ReadResourceUidsByProjectUIDList2(securityTrimmedProjectUIDs).Tables[0].AsEnumerable()
				select r.Field<Guid?>("RES_UID") into g
				where g.HasValue && g.HasValue
				select g.Value).ToArray());
			array = array.Union(securityWorkerObject.GetResourcesResCanViewByViewID(PSSecurityCategoryPermission.ViewEnterpriseResourceData, Guid.Empty, getEntOnly: false)).ToArray();
		}
		return ReadResourcesInternal(xmlFilter, autoCheckOut: false, flag, array);
	}

	public ResourceDataSet ReadResources(string xmlFilter, bool autoCheckOut)
	{
		bool flag = GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageUsersAndGroups);
		Guid[] readableResources = ((!flag) ? GetSecurityWorkerObject().GetResourcesResCanViewByViewID(PSSecurityCategoryPermission.ViewEnterpriseResourceData, Guid.Empty, getEntOnly: false) : (from dr in _context.Dal.Resource.GetAllUserAndResourceUids().Tables[0].Rows.OfType<DataRow>()
			select dr.Field<Guid>("RES_UID")).ToArray());
		return ReadResourcesInternal(xmlFilter, autoCheckOut, flag, readableResources);
	}

	public bool ReadResourceByLoginName(string loginName, Guid projectId, out ResourceDataSet result)
	{
		result = null;
		bool flag = ReadResourceByLoginNameDatabaseUpgrade.IsInstalled(_context.Dal);
		if (flag)
		{
			result = _context.Dal.Resource.ReadResourceByLoginName(loginName);
			if (result == null || result.Resources.Count == 0)
			{
				return flag;
			}
			if (_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageUsersAndGroups))
			{
				_context.Error.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadResourceByLoginName: High-privileged user");
			}
			else
			{
				_context.Error.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadResourceByLoginName: Low-privileged user--check project level security");
				Guid targetResourceId = result.Resources[0].RES_UID;
				Security securityWorkerObject = GetSecurityWorkerObject();
				Guid[] projectUids = null;
				if (projectId != Guid.Empty)
				{
					projectUids = new Guid[1] { projectId };
				}
				HashSet<Guid> securityTrimmedProjectUIDs = securityWorkerObject.GetSecurityTrimmedProjectUIDs(projectUids, PSSecurityCategoryPermission.OpenProject);
				Guid[] array = new Guid[0];
				array = (from r in _context.Dal.Operational.Resource.ReadResourceUidsByProjectUIDList2(securityTrimmedProjectUIDs).Tables[0].AsEnumerable()
					select r.Field<Guid?>("RES_UID") into g
					where g.HasValue && g.HasValue
					select g.Value).ToArray();
				array = array.Union(securityWorkerObject.GetResourcesResCanViewByViewID(PSSecurityCategoryPermission.ViewEnterpriseResourceData, Guid.Empty, getEntOnly: false)).ToArray();
				if (array.Where((Guid r) => r == targetResourceId).FirstOrDefault() == default(Guid))
				{
					_context.Error.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadResourceByLoginName: not allowed to access resource");
					result = null;
				}
			}
		}
		return flag;
	}

	private ResourceDataSet ReadResourcesInternal(string xmlFilter, bool autoCheckOut, bool hasManageUsersAndGroups, Guid[] readableResources)
	{
		ResourceDataSet resourceDataSet = null;
		if (!string.IsNullOrEmpty(xmlFilter))
		{
			resourceDataSet = ReadResourcesUsingFilter(xmlFilter, readableResources);
		}
		else
		{
			resourceDataSet = _context.Dal.Resource.ReadResourcesWithoutFac(PSDBUtility.GuidArrayToCommaDelimitedString(readableResources));
			resourceDataSet.Resources.Columns.Add(resourceDataSet.Resources.BaseCalendarUniqueIdColumn);
			AddCalendarInformation(resourceDataSet);
			DecodeAvailabilityBlobIntoDataTable(resourceDataSet);
			DecodeRatesBlobIntoDataTable(resourceDataSet);
		}
		if (resourceDataSet == null || resourceDataSet.Resources == null || _context.Error.HasErrors)
		{
			return null;
		}
		if (resourceDataSet.Resources.Columns.Contains("WRES_IS_OFFLINE") || resourceDataSet.Resources.Columns.Contains("RESERVED_DATA1") || resourceDataSet.Resources.Columns.Contains("RESERVED_DATA2") || resourceDataSet.Resources.Columns.Contains("RESERVED_DATA3") || resourceDataSet.Resources.Columns.Contains("RESERVED_DATA4"))
		{
			_context.Error.FailNowTag(880424046u, ULSCat.msoulscat_PS_ProjectResource);
		}
		if (autoCheckOut && readableResources != null && readableResources.Length > 0)
		{
			if (!string.IsNullOrEmpty(xmlFilter))
			{
				Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(resourceDataSet.Resources, includeFromAddedRows: false, includeFromModifiedRows: false, includeFromDeletedRows: false, includeFromUnchangedRows: true);
				if (hasManageUsersAndGroups || GetSecurityWorkerObject().CheckUserObjectListPermission(PSSecurityCategoryPermission.EditEnterpriseResourceData, PSSecurityObjectType.Resource, array))
				{
					base.CheckOutResources(array);
				}
			}
			else if (hasManageUsersAndGroups || GetSecurityWorkerObject().CheckUserObjectListPermission(PSSecurityCategoryPermission.EditEnterpriseResourceData, PSSecurityObjectType.Resource, readableResources))
			{
				base.CheckOutResources(readableResources);
			}
		}
		return resourceDataSet;
	}

	public ResourceDataSet ReadResourceListAll()
	{
		return _context.Dal.Resource.ReadResourceList();
	}

	public virtual string GetResourceCenterResourceSelectionDataJson(string resKeys)
	{
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		if (!new Security(_context).CheckUserGlobalPermission(PSSecurityGlobalPermission.ViewResourceCenter))
		{
			return null;
		}
		HashSet<Guid> hashSet = null;
		HashSet<int> resIds = null;
		try
		{
			hashSet = (from s in resKeys.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				select new Guid(s)).ToSet();
		}
		catch (FormatException)
		{
			try
			{
				resIds = (from n in resKeys.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
					select int.Parse(n)).ToSet();
			}
			catch (FormatException ex2)
			{
				_context.Error.AddGeneralErrorTag(1713348u, ULSCat.msoulscat_PS_ProjectResource, ex2.Message, PSErrorID.ResourceUIDInvalid);
				return string.Empty;
			}
		}
		ResourceDataSet resourceDataSet = ((hashSet == null || hashSet.Count <= 0) ? _context.Dal.Resource.ReadResourceDataForResourceCenterByIds(resIds, _context.EncodedClaims, _context.ResId, PSSecurityCategoryPermission.ViewEnterpriseResourceData) : _context.Dal.Resource.ReadResourceDataForResourceCenter(hashSet, _context.EncodedClaims, _context.ResId, PSSecurityCategoryPermission.ViewEnterpriseResourceData));
		(from row in resourceDataSet.Resources.Rows.OfType<ResourceDataSet.ResourcesRow>()
			where row.RES_TYPE <= 1 || row.RES_TYPE == 101
			select row).Apply(delegate(ResourceDataSet.ResourcesRow row)
		{
			row.Delete();
		});
		resourceDataSet.AcceptChanges();
		IDictionary<Guid, ResourceInfo> dictionary = resourceDataSet.Resources.Rows.OfType<ResourceDataSet.ResourcesRow>().ToDictionary((ResourceDataSet.ResourcesRow row) => row.RES_UID, (ResourceDataSet.ResourcesRow row) => new ResourceInfo(row.RES_NAME, row.RES_ID, int.Parse(row["CORE_RES_TYPE"].ToString(), CultureInfo.InvariantCulture), row.RES_TYPE));
		return new Serializer().SerializeToJson((object)dictionary);
	}

	public string GetResourceCenterResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, string webPartId, bool clearPersistedProperties)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)226, (ProjectEntity)17, (ProjectAction)1);
		string text = $"GetResourceCenterResourcesForGridJson: SiteId={_context.SiteId} ResId={_context.ResId} ViewId={viewUid}";
		SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			TimeSpan timeSpan = TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks);
			ViewManager viewManager = new ViewManager();
			PWAViewReportsDataSet viewReportDS = new View(_context).ReadViewWithRetry(ViewConstants.ViewType.RESCENTER, ref viewUid);
			if (!viewManager.InitViewReportInfo(viewReportDS, viewUid, _context.LCID, normalizeCustomFieldNames: true))
			{
				return null;
			}
			Filter filter = viewManager.CreateFilterObject();
			ResourceCenterViewPropertyGroup resourceCenterViewPropertyGroup = new ResourceCenterViewPropertyGroup();
			PropertyManager propertyManager = new PropertyManager();
			propertyManager.Init(viewManager, resourceCenterViewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture), clearPersistedProperties);
			TextConverter textConverter = new TextConverter(_context);
			textConverter.SetCurrency(new Admin(_context).GetServerCurrency());
			textConverter.Configuration.UtcOffsetTicks = timeSpan.Ticks;
			ResourceCenterQueryInfo resourceCenterQueryInfo = new ResourceCenterQueryInfo(_context, (DataStoreEnum)Enum.ToObject(typeof(DataStoreEnum), store), textConverter, filter);
			resourceCenterQueryInfo.FilterByRBS = viewManager.FilterByRBS;
			gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
			gridSerializerArgs.SerializeStyles = true;
			ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(resourceCenterQueryInfo, resourceCenterViewPropertyGroup, gridSerializerArgs);
			projectGridSerializerPopulator.PopulateSerializer();
			GridSerializer serializer = projectGridSerializerPopulator.Serializer;
			serializer.GridColumns = SerializerHelpers.GetGridColumns(resourceCenterQueryInfo, resourceCenterViewPropertyGroup.Fields);
			serializer.EnableAutoFilterEntryGeneration = true;
			SerializerHelpers.FilterFieldSetIntersect(resourceCenterViewPropertyGroup.Fields, filter.Fields);
			serializer.AdditionalParams["PropertyManager"] = propertyManager;
			return Serializer.Shared.SerializeToJson((object)serializer);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AddMatchCriteriaToFilterObject(Filter filterObject, Guid matchFilterResourceUid)
	{
		CustomFieldDataSet.CustomFieldsDataTable customFields = new CustomFields(_context, useWorkingStore: false).ReadCustomFieldsByEntity(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId)).CustomFields;
		ResourceDataSet resourceDataSet = ReadResource(matchFilterResourceUid);
		HashSet<string> hashSet = ((resourceDataSet.ResourceCustomFields.Count > 0) ? new HashSet<string>(filterObject.Fields.Select((Filter.FieldBase field) => Filter.FieldBase.FormatFieldName(field.TableName, field.FieldName))) : null);
		IDictionary<object, IGrouping<object, DataRow>> dictionary = resourceDataSet.ResourceCustomFields.BuildChainedIndex((DataRow row) => row["MD_PROP_UID"]);
		foreach (CustomFieldDataSet.CustomFieldsRow item in from cf in customFields.Rows.OfType<CustomFieldDataSet.CustomFieldsRow>()
			where !cf.IsMD_PROP_USE_FOR_MATCHINGNull() && cf.MD_PROP_USE_FOR_MATCHING
			select cf)
		{
			if (dictionary.ContainsKey(item.MD_PROP_UID))
			{
				if (!hashSet.Contains(Filter.FieldBase.FormatFieldName("ResourceCustomFields", item.MD_PROP_UID.ToString(string.Empty, CultureInfo.InvariantCulture))))
				{
					filterObject.Fields.Add(new Filter.CustomField("ResourceCustomFields", item.MD_PROP_UID, Filter.PropertyTypeEnum.CodeValue));
				}
				string text = string.Join(",", dictionary[item.MD_PROP_UID].Select((DataRow value) => value["CODE_VALUE"].ToString()).ToArray());
				filterObject.Criteria = new Filter.FieldOperator(Filter.FieldOperationType.Contain, Filter.MatchType.MultiValueAll, item.MD_PROP_UID, Filter.PropertyTypeEnum.CodeValue, text);
			}
		}
	}

	private static void LoadTeamBuilderProperties(TeamBuilderViewPropertyGroup properties, Filter filter, TeamBuilderQueryInfo info)
	{
		SerializerHelpers.FilterFieldSetIntersect(properties.Fields, filter.Fields);
		properties.FilterXml = string.Format(CultureInfo.InvariantCulture, "<![CDATA[{0}]]>", new object[1] { filter.GetXml() });
	}

	public virtual string GetTeamBuilderTeamForGridJson(string queryInfoClassName, Guid projectUid, int store)
	{
		if (!string.Equals(queryInfoClassName, "ResPlanTeamQueryInfo", StringComparison.OrdinalIgnoreCase) && !string.Equals(queryInfoClassName, "TeamBuilderTeamQueryInfo", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("Invalid QueryInfo class name");
		}
		TeamQueryInfo teamQueryInfo = (TeamQueryInfo)Type.GetType("Microsoft.Office.Project.Server.BusinessLayer.Resource+" + queryInfoClassName).GetConstructor(new Type[4]
		{
			typeof(Guid),
			typeof(IPlatformContext),
			typeof(DataStoreEnum),
			typeof(TextConverter)
		}).Invoke(new object[4]
		{
			projectUid,
			_context,
			(DataStoreEnum)Enum.ToObject(typeof(DataStoreEnum), store),
			new TextConverter(_context)
		});
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.SortColumnNames = new string[1] { "RES_NAME" };
		bool[] sortColumnOrders = new bool[1];
		jsGridSerializerArguments.SortColumnOrders = sortColumnOrders;
		JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(teamQueryInfo, null, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = teamQueryInfo.Columns;
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	public virtual string GetTeamBuilderResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, string queryInfoClassName, Guid matchFilterResourceUid, Guid viewUid, int store, bool clearPersistedProperties)
	{
		TimeSpan timeSpan = TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks);
		ViewManager viewManager = new ViewManager();
		PWAViewReportsDataSet viewReportDS = new View(_context).ReadViewWithRetry(ViewConstants.ViewType.BUILDTEAM, ref viewUid);
		if (!viewManager.InitViewReportInfo(viewReportDS, viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			return null;
		}
		Filter filter = viewManager.CreateFilterObject();
		if (matchFilterResourceUid != Guid.Empty)
		{
			AddMatchCriteriaToFilterObject(filter, matchFilterResourceUid);
		}
		TeamBuilderViewPropertyGroup teamBuilderViewPropertyGroup = new TeamBuilderViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		propertyManager.Init(viewManager, teamBuilderViewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture), clearPersistedProperties);
		TextConverter textConverter = new TextConverter(_context);
		textConverter.SetCurrency(new Admin(_context).GetServerCurrency());
		textConverter.Configuration.UtcOffsetTicks = timeSpan.Ticks;
		TeamBuilderQueryInfo teamBuilderQueryInfo = (TeamBuilderQueryInfo)Type.GetType("Microsoft.Office.Project.Server.BusinessLayer.Resource+" + queryInfoClassName).GetConstructor(new Type[4]
		{
			typeof(IPlatformContext),
			typeof(DataStoreEnum),
			typeof(TextConverter),
			typeof(Filter)
		}).Invoke(new object[4]
		{
			_context,
			(DataStoreEnum)Enum.ToObject(typeof(DataStoreEnum), store),
			textConverter,
			filter
		});
		teamBuilderQueryInfo.FilterByRBS = viewManager.FilterByRBS;
		gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
		gridSerializerArgs.SerializeStyles = true;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(teamBuilderQueryInfo, teamBuilderViewPropertyGroup, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = SerializerHelpers.GetGridColumns(teamBuilderQueryInfo, teamBuilderViewPropertyGroup.Fields);
		serializer.EnableAutoFilterEntryGeneration = true;
		LoadTeamBuilderProperties(teamBuilderViewPropertyGroup, filter, teamBuilderQueryInfo);
		serializer.SetOutlineLevel(teamBuilderViewPropertyGroup.ViewOutlineLevel, teamBuilderViewPropertyGroup.GroupBy, hidingTopLevel: false);
		serializer.AdditionalParams["PropertyManager"] = propertyManager;
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	private static void LoadResourceAssignmentsProperties(ResourceAssignmentsViewPropertyGroup properties, Filter filter, ResourceAssignmentsQueryInfo info)
	{
		SerializerHelpers.FilterFieldSetIntersect(properties.Fields, filter.Fields);
		properties.FilterXml = string.Format(CultureInfo.InvariantCulture, "<![CDATA[{0}]]>", new object[1] { filter.GetXml() });
	}

	public virtual string GetResourceAssignmentsForGridJson(JsGridSerializerArguments gridSerializerArgs, bool includeSummaryTasks, bool timephased, Guid[] resourceUids, Guid viewUid, int store, string serializedDateEarliest, string serializedDateLatest, bool clearPersistedProperties, bool isOvertimeWorkEnabled, bool isScheduledWorkEnabled)
	{
		ViewManager viewManager = new ViewManager();
		viewManager.ViewType = ViewConstants.ViewType.RESOURCEASSN;
		PWAViewReportsDataSet viewReportDS = new View(_context).ReadViewWithRetry(ViewConstants.ViewType.RESOURCEASSN, ref viewUid);
		if (!viewManager.InitViewReportInfo(viewReportDS, viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			return null;
		}
		Filter filter = viewManager.CreateFilterObject();
		ResourceAssignmentsViewPropertyGroup resourceAssignmentsViewPropertyGroup = new ResourceAssignmentsViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		propertyManager.Init(viewManager, resourceAssignmentsViewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture), clearPersistedProperties);
		TextConverter textConverter = new TextConverter(_context);
		textConverter.Date.DefaultFormat = ((!gridSerializerArgs.ShowTimeWithDates) ? DateFormatType.ShortDate : DateFormatType.ShortDateTime);
		textConverter.SetCurrency(new Admin(_context).GetServerCurrency());
		DateTime? dateEarliest = JsonUtility.DeserializeDateTime(serializedDateEarliest);
		DateTime? dateLatest = JsonUtility.DeserializeDateTime(serializedDateLatest);
		IList<Guid> resourceUids2 = resourceUids.Distinct().ToList();
		ResourceAssignmentsQueryInfo resourceAssignmentsQueryInfo = null;
		resourceAssignmentsQueryInfo = ((!timephased) ? ((ResourceAssignmentsQueryInfo)new ResourceAssignmentsGanttQueryInfo(resourceUids2, includeSummaryTasks, _context, (DataStoreEnum)Enum.ToObject(typeof(DataStoreEnum), store), textConverter, filter, dateEarliest, dateLatest, TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks))) : ((ResourceAssignmentsQueryInfo)new ResourceAssignmentsTimephasedQueryInfo(resourceUids2, includeSummaryTasks, _context, (DataStoreEnum)Enum.ToObject(typeof(DataStoreEnum), store), textConverter, filter, dateEarliest, dateLatest, isOvertimeWorkEnabled, isScheduledWorkEnabled, TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks))));
		gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
		gridSerializerArgs.GanttSchemeUid = viewManager.GanttSchemeUID;
		gridSerializerArgs.SerializeStyles = true;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(resourceAssignmentsQueryInfo, resourceAssignmentsViewPropertyGroup, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = SerializerHelpers.GetGridColumns(resourceAssignmentsQueryInfo, resourceAssignmentsViewPropertyGroup.Fields);
		serializer.EnableAutoFilterEntryGeneration = true;
		LoadResourceAssignmentsProperties(resourceAssignmentsViewPropertyGroup, filter, resourceAssignmentsQueryInfo);
		serializer.AdditionalParams["PropertyManager"] = propertyManager;
		if (timephased)
		{
			serializer.EnablePivotedGridPane((IEnumerable<PivotedGridColumn>)((ResourceAssignmentsTimephasedQueryInfo)resourceAssignmentsQueryInfo).TimephasedColumns);
		}
		TextConverter textConverter2 = new TextConverter(_context);
		DateTime[] earliestAndLatestDates = resourceAssignmentsQueryInfo.GetEarliestAndLatestDates();
		serializer.AdditionalParams["FromDate"] = textConverter2.Date.ToString(earliestAndLatestDates[0], DateFormatType.ShortDate);
		serializer.AdditionalParams["ToDate"] = textConverter2.Date.ToString(earliestAndLatestDates[1], DateFormatType.ShortDate);
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	public virtual string GetCapacityPlanningForGridJson(JsGridSerializerArguments gridSerializerArgs)
	{
		return "";
	}

	public bool CheckResourceHasAssignResourcesPermission()
	{
		Guid[] resourcesResCanViewByViewID = GetSecurityWorkerObject().GetResourcesResCanViewByViewID(PSSecurityCategoryPermission.AssignResource, Guid.Empty, getEntOnly: false);
		return resourcesResCanViewByViewID.Length > 0;
	}

	public ResourceDataSet ListUserAssignableResources()
	{
		Guid[] resourcesResCanViewByViewID = GetSecurityWorkerObject().GetResourcesResCanViewByViewID(PSSecurityCategoryPermission.AssignResource, Guid.Empty, getEntOnly: false);
		if (resourcesResCanViewByViewID.Length == 0)
		{
			return new ResourceDataSet();
		}
		ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadMinimalDataByUIDList(PSDBUtility.GuidArrayToCommaDelimitedString(resourcesResCanViewByViewID));
		if (resourceDataSet == null || _context.Error.HasErrors)
		{
			return null;
		}
		return resourceDataSet;
	}

	public DataSet FindValidDefaultAssignmentOwnerResources(string query)
	{
		return _context.Dal.Resource.ReadResourcesForResPicker(3, Guid.Empty, query);
	}

	public DataSet FindValidTimesheetManagerResources(string query, Guid timesheetSubject)
	{
		return _context.Dal.Resource.ReadResourcesForResPicker(4, timesheetSubject, query);
	}

	public DataSet ReadResourceAvailabilityForGrid(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings)
	{
		return InternalReadResourceAvailability(resUIDs, startDate, endDate, timeScale, includeProposedBookings, removeColumns: true, includeResPlanUtilization: true);
	}

	public DataSet ReadResourceAvailability(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings)
	{
		return InternalReadResourceAvailability(resUIDs, startDate, endDate, timeScale, includeProposedBookings, removeColumns: false, includeResPlanUtilization: false);
	}

	private DataSet InternalReadResourceAvailability(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings, bool removeColumns, bool includeResPlanUtilization)
	{
		if (startDate < ValidationConst.MinProjectDate || startDate > ValidationConst.MaxProjectDate)
		{
			_context.Error.AddGeneralErrorTag(1667707697u, ULSCat.msoulscat_PS_ProjectServerGeneral, string.Format(CultureInfo.InvariantCulture, "startDate is out of range"), PSErrorID.GeneralDateNotValid, null);
		}
		if (endDate < ValidationConst.MinProjectDate || endDate > ValidationConst.MaxProjectDate)
		{
			_context.Error.AddGeneralErrorTag(1667707698u, ULSCat.msoulscat_PS_ProjectServerGeneral, string.Format(CultureInfo.InvariantCulture, "endDate is out of range"), PSErrorID.GeneralDateNotValid, null);
		}
		if (_context.Error.HasErrors)
		{
			return null;
		}
		if (startDate < endDate)
		{
			startDate = startDate.Date;
			endDate = endDate.Date.AddDays(1.0);
		}
		else
		{
			startDate = endDate.Date;
			endDate = startDate.Date.AddDays(1.0);
		}
		DataSet dataSet = CreateResAvailabilityDataSetStructure(startDate.Date, endDate.Date, timeScale, _context, includeResPlanUtilization);
		SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.PublishedStore);
		svrDataEditSRA.GetResUsageAndAvailability(resUIDs, dataSet, includeProposedBookings, includeResPlanUtilization, timeScale);
		if (removeColumns)
		{
			DataColumnCollection columns = dataSet.Tables[1].Columns;
			string[] array = new string[3]
			{
				ResourceAvailabilityTimephasedDataRow.ProjUID.ToString(),
				ResourceAvailabilityTimephasedDataRow.ResUID.ToString(),
				ResourceAvailabilityTimephasedDataRow.BookingType.ToString()
			};
			foreach (string name in array)
			{
				if (columns.Contains(name) && columns.CanRemove(columns[name]))
				{
					columns.Remove(name);
				}
			}
		}
		return dataSet;
	}

	public static DataSet CreateResAvailabilityDataSetStructure(DateTime startDate, DateTime endDate, short timeScale, IPlatformContext context, bool includeResPlanUtilization)
	{
		DataSet dataSet = new DataSet("ResAvailabilty");
		DataTable dataTable = dataSet.Tables.Add("Dates");
		dataTable.Columns.Add("StartDate", typeof(DateTime));
		dataTable.Columns.Add("EndDate", typeof(DateTime));
		dataTable.Columns.Add("IntervalName", typeof(string));
		DataTable dataTable2 = dataSet.Tables.Add("TimephasedData");
		dataTable2.Columns.Add("AssignmentUID", typeof(Guid));
		dataTable2.Columns.Add("ProjectName", typeof(string));
		dataTable2.Columns.Add("ResourceName", typeof(string));
		dataTable2.Columns.Add("RowType", typeof(int));
		dataTable2.Columns.Add("ProjUID", typeof(Guid));
		dataTable2.Columns.Add("ResUID", typeof(Guid));
		dataTable2.Columns.Add("BookingType", typeof(short));
		if (includeResPlanUtilization)
		{
			dataTable2.Columns.Add("Utilization", typeof(short));
		}
		AddTimephasedStructureToResAvailabilityDataTables(dataTable, dataTable2, startDate, endDate, timeScale, context);
		return dataSet;
	}

	public static void AddTimephasedStructureToResAvailabilityDataTables(DataTable datesTable, DataTable timephasedDataTable, DateTime startDate, DateTime endDate, short timeScale, IPlatformContext context)
	{
		Admin admin = new Admin(context);
		int firstDayOfWeek = admin.GetFirstDayOfWeek();
		TimePhasedUtility.AddTimephasedStructureToDataTables(datesTable, timephasedDataTable, startDate, endDate, timeScale, firstDayOfWeek, addToTimephasedDataTable: true);
	}

	public ResourceAssignmentDataSet ReadResourceAssignments(string filter)
	{
		return ReadResourceAssignments(filter, null, includeSummaryTasks: false);
	}

	public DataSet GetMatchingResources(string[] resNames, Guid[] resGuids)
	{
		if ((resNames == null || 0 >= resNames.Length) && (resGuids == null || 0 >= resGuids.Length))
		{
			_context.Error.AddGeneralErrorTag(909338991u, ULSCat.msoulscat_PS_ProjectResource, string.Empty, PSErrorID.GeneralParameterCannotBeNull);
			return null;
		}
		DataSet matchingResourcesData = GetMatchingResourcesData(resNames, null);
		DataSet matchingResourcesData2 = GetMatchingResourcesData(null, resGuids);
		matchingResourcesData.Merge(matchingResourcesData2);
		matchingResourcesData.DataSetName = "ResourceDataSet";
		matchingResourcesData.AcceptChanges();
		return matchingResourcesData;
	}

	public int ReadResourceCount(int resFilter)
	{
		if (!Enum.IsDefined(typeof(ResourceFilter), resFilter))
		{
			return ReadResourceCountInternal(usersOnly: false);
		}
		if (1 == resFilter)
		{
			return ReadResourceCountInternal(usersOnly: true);
		}
		return ReadResourceCountInternal(usersOnly: false);
	}

	public int ReadResourceCountUsingCategoryPermissionCheck(bool usersOnly, Guid[] projUids)
	{
		Security security = new Security(_context);
		if (!Security.CheckSecurableObjectsAccess(projUids, security.GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ManageBasicProjectSecurity, null), _context.Error))
		{
			return 0;
		}
		return ReadResourceCountInternal(usersOnly);
	}

	private int ReadResourceCountInternal(bool usersOnly)
	{
		DataSet resCount = _context.Dal.Resource.GetResCount(usersOnly);
		return (int)resCount.Tables[0].Rows[0][0];
	}

	public ResourceDataSet GetTeamBuilderEntResources(string filter, string projTeam)
	{
		Filter filter2 = ReadRMPortalFilter(filter, RMPortalType.TeamBuilder);
		return GetTeamBuilderEntResourcesAndAvailability(filter2, projTeam, DateTime.MinValue, DateTime.MinValue, -1, getAvailability: false, includeProposedBookings: false);
	}

	public ResourceDataSet GetTeamBuilderEntResourcesAndAvailability(bool includeProposedBookings, bool getAvailability, string resName, int resTest, Guid[] customFieldGuids, int[] cfTests, string[] customFieldValues, int[] cfOps, int numResources, Guid projectUid, string filter, string projTeam, uint startDate, uint endDate)
	{
		if (projectUid == Guid.Empty)
		{
			if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.BuildTeamOnNewProject))
			{
				_context.Error.AddGeneralErrorTag(930443372u, ULSCat.msoulscat_PS_ProjectResource, string.Empty, PSErrorID.SecurityInvalidGlobalPermission);
				return null;
			}
		}
		else if (!GetSecurityWorkerObject().CheckUserProjectPermission(projectUid, PSSecurityCategoryPermission.BuildTeamOnProject))
		{
			_context.Error.AddGeneralErrorTag(930443373u, ULSCat.msoulscat_PS_ProjectResource, string.Empty, PSErrorID.SecurityInvalidCategoryPermission);
			return null;
		}
		Filter filter2 = ReadRMPortalFilter(filter, RMPortalType.TeamBuilder);
		DateTime startDate2 = GeneralConvert.DateTimeFromWinProjDate(startDate);
		DateTime endDate2 = GeneralConvert.DateTimeFromWinProjDate(endDate);
		if (resTest != -1)
		{
			AddFilterCriteria(filter2, Filter.LogicalOperationType.And, new Filter.FieldOperator((Filter.FieldOperationType)resTest, "RES_NAME", resName));
		}
		int num = customFieldGuids.Length;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				Guid guid = customFieldGuids[i];
				if (guid == Guid.Empty)
				{
					continue;
				}
				Filter.FieldOperationType operation = (Filter.FieldOperationType)cfTests[i];
				Filter.LogicalOperationType logicalOpType = ((i != 0) ? ((Filter.LogicalOperationType)cfOps[i - 1]) : Filter.LogicalOperationType.And);
				CustomFieldDataSet customFieldDataSet = new CustomFields(_context).ReadCustomFieldsByMdPropUids(new Guid[1] { guid }, autoCheckOut: false);
				if (customFieldDataSet.CustomFields.Count != 1)
				{
					continue;
				}
				if (!customFieldDataSet.CustomFields[0].IsMD_LOOKUP_TABLE_UIDNull() && customFieldDataSet.CustomFields[0].MD_LOOKUP_TABLE_UID != Guid.Empty)
				{
					Filter.MatchType matchType = ((customFieldDataSet.CustomFields[0].MD_PROP_MAX_VALUES > 1) ? Filter.MatchType.MultiValueAll : Filter.MatchType.SingleValue);
					AddFilterCriteria(filter2, logicalOpType, new Filter.FieldOperator(operation, matchType, guid, Filter.PropertyTypeEnum.CodeValue, new Guid(customFieldValues[i])));
					continue;
				}
				TextConverter textConverter = new TextConverter(_context);
				object obj = null;
				Filter.PropertyTypeEnum propertyType = Filter.PropertyTypeEnum.TextValue;
				switch ((CustomField.Type)customFieldDataSet.CustomFields[0].MD_PROP_TYPE_ENUM)
				{
				case CustomField.Type.DATE:
					propertyType = Filter.PropertyTypeEnum.DateValue;
					obj = textConverter.Date.Parse(customFieldValues[i]);
					break;
				case CustomField.Type.DURATION:
					obj = textConverter.Duration.Parse(customFieldValues[i]);
					propertyType = Filter.PropertyTypeEnum.DurFmt;
					break;
				case CustomField.Type.COST:
					propertyType = Filter.PropertyTypeEnum.NumValue;
					obj = textConverter.Cost.Parse(customFieldValues[i]);
					break;
				case CustomField.Type.NUMBER:
					propertyType = Filter.PropertyTypeEnum.NumValue;
					obj = textConverter.Number.Parse(customFieldValues[i]);
					break;
				case CustomField.Type.FLAG:
					propertyType = Filter.PropertyTypeEnum.FlagValue;
					obj = customFieldValues[i];
					break;
				case CustomField.Type.TEXT:
					propertyType = Filter.PropertyTypeEnum.TextValue;
					obj = textConverter.String.Parse(customFieldValues[i]);
					break;
				case CustomField.Type.FINISHDATE:
					propertyType = Filter.PropertyTypeEnum.DateValue;
					obj = textConverter.Date.Parse(customFieldValues[i]);
					break;
				}
				if (obj != null)
				{
					AddFilterCriteria(filter2, logicalOpType, new Filter.FieldOperator(operation, Filter.MatchType.SingleValue, guid, propertyType, obj));
				}
			}
		}
		return GetTeamBuilderEntResourcesAndAvailability(filter2, projTeam, startDate2, endDate2, numResources, getAvailability, includeProposedBookings);
	}

	private static void AddFilterCriteria(Filter filterObject, Filter.LogicalOperationType logicalOpType, Filter.FieldOperator op)
	{
		if (filterObject.Criteria != null)
		{
			filterObject.Criteria = new Filter.LogicalOperator(logicalOpType, filterObject.Criteria, op);
		}
		else
		{
			filterObject.Criteria = op;
		}
	}

	public Guid[] GetResourceUids(int[] resIDs)
	{
		_context.Error.SendTraceTag(946106161u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering GetResourceUids.");
		if (resIDs == null)
		{
			_context.Error.AddGeneralErrorTag(946106162u, ULSCat.msoulscat_PS_ProjectResource, "resIDs", PSErrorID.GeneralParameterCannotBeNull);
			return null;
		}
		if (resIDs.Length == 0)
		{
			return new Guid[0];
		}
		if (resIDs.Length > Microsoft.Office.Project.Server.Library.Resource.MAX_RESOURCES_REQUESTED)
		{
			_context.Error.AddGeneralErrorTag(1681092665u, ULSCat.msoulscat_PS_ProjectResource, "resIDs", PSErrorID.GeneralRequestInvalidParameter);
			return null;
		}
		DataSet dataSet = _context.Dal.Resource.ResIDtoResUID(resIDs.ToSet());
		Dictionary<int, Guid> dictionary = new Dictionary<int, Guid>(dataSet.Tables[0].Rows.Count);
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			if (!row.IsNull("RES_UID"))
			{
				dictionary.Add((int)row["RES_ID"], (Guid)row["RES_UID"]);
			}
			else
			{
				_context.Error.AddArrayItemErrorTag(892758068u, ULSCat.msoulscat_PS_ProjectResource, row["RES_ID"], "resIDs", PSErrorID.GeneralItemDoesNotExist);
			}
		}
		Guid[] array = new Guid[resIDs.Length];
		int num = 0;
		foreach (int key in resIDs)
		{
			if (dictionary.TryGetValue(key, out var value))
			{
				array[num] = value;
			}
			num++;
		}
		return array;
	}

	public ResourceDataSet CreateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn)
	{
		return CreateResources(rds, validateOnly, autoCheckIn, validateRequiredCustomFields: true);
	}

	public ResourceDataSet CreateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool validateRequiredCustomFields)
	{
		_context.Error.SendTraceTag(946106164u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Entering CreateResources.");
		if (rds == null)
		{
			_context.Error.AddGeneralErrorTag(896872753u, ULSCat.msoulscat_PS_ProjectResource, "rds", PSErrorID.GeneralParameterCannotBeNull);
			return null;
		}
		Validation.CheckDataRowStatesForCreate(rds, _context);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		using ModifyResources modifyResources = new ModifyResources(_context, rds, validateOnly, autoCheckIn, fromWinProj: false, isMigration: false, isPostSetup: false, isResourceSync: false, validateUserFieldUpdates: true, validateRequiredCustomFields);
		bool hasCalOofColumn = rds.Resources.HasColumn("RES_CAL_OOF_EXCHANGE_SYNC");
		if (DataSetHasMsxColumns(rds))
		{
			foreach (ResourceDataSet.ResourcesRow resource in rds.Resources)
			{
				CheckMsxAuthModel(resource, hasCalOofColumn);
			}
		}
		modifyResources.PerformUpdates();
		return modifyResources.ResourceData;
	}

	private ResourceDataSet.ResourcesDataTable GetResourceMsxChanges(ResourceDataSet rds, out ResourceDataSet oldData)
	{
		oldData = null;
		if (rds == null)
		{
			return null;
		}
		if (!DataSetHasMsxColumns(rds))
		{
			return null;
		}
		ResourceDataSet resourceDataSet = null;
		ResourceDataSet.ResourcesDataTable result = null;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (ResourceDataSet.ResourcesRow resource in rds.Resources)
		{
			if (0 < num)
			{
				stringBuilder.Append(",");
			}
			num++;
			stringBuilder.Append((resource.RowState == DataRowState.Deleted) ? ((Guid)resource["RES_UID", DataRowVersion.Original]) : resource.RES_UID);
		}
		if (0 < num)
		{
			oldData = _context.Dal.Operational.Resource.ReadResourcesWithoutFac(stringBuilder.ToString());
			resourceDataSet = (ResourceDataSet)rds.GetChanges(DataRowState.Added | DataRowState.Deleted | DataRowState.Modified);
			if (resourceDataSet != null)
			{
				result = resourceDataSet.Resources;
			}
		}
		return result;
	}

	private void UpdateResourcesMsx(ResourceDataSet.ResourcesDataTable resourceTableChanges, ResourceDataSet oldData)
	{
		if (resourceTableChanges == null || oldData == null)
		{
			return;
		}
		bool flag = resourceTableChanges.HasColumn("RES_CAL_OOF_EXCHANGE_SYNC");
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		foreach (ResourceDataSet.ResourcesRow resourceTableChange in resourceTableChanges)
		{
			Guid rES_UID = (resourceTableChange.HasVersion(DataRowVersion.Original) ? ((Guid)resourceTableChange["RES_UID", DataRowVersion.Original]) : resourceTableChange.RES_UID);
			ResourceDataSet.ResourcesRow resourcesRow2 = oldData.Resources.FindByRES_UID(rES_UID);
			switch (resourceTableChange.RowState)
			{
			case DataRowState.Added:
				if (2 == resourceTableChange.RES_TYPE && flag && !resourceTableChange.IsRES_CAL_OOF_EXCHANGE_SYNCNull() && resourceTableChange.RES_CAL_OOF_EXCHANGE_SYNC)
				{
					list2.Add(resourceTableChange.RES_UID);
				}
				break;
			case DataRowState.Modified:
				resourceTableChange.SetRES_EXCHANGE_SYNCNull();
				if (flag && HasExchangeOofSyncSettingsChanged(resourcesRow2, resourceTableChange))
				{
					if (resourceTableChange.RES_CAL_OOF_EXCHANGE_SYNC)
					{
						list2.Add(resourceTableChange.RES_UID);
					}
					else
					{
						list.Add(resourcesRow2.RES_UID);
					}
				}
				break;
			}
		}
		PostQueueMSXCalOofSyncUpdate(ExchangeUpdateReason.UpdateResources, list2);
		PostQueueMSXCalOofSyncUpdate(ExchangeUpdateReason.DeleteResources, list);
	}

	public ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn)
	{
		return UpdateResources(rds, validateOnly, autoCheckIn, validateRequiredCFs: true);
	}

	public ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool validateRequiredCFs)
	{
		_context.Error.SendTraceTag(946106165u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering UpdateResources.");
		if (rds == null)
		{
			_context.Error.AddGeneralErrorTag(896872754u, ULSCat.msoulscat_PS_ProjectResource, "rds", PSErrorID.GeneralParameterCannotBeNull);
			return null;
		}
		ResourceDataSet oldData = null;
		ResourceDataSet.ResourcesDataTable resourceTableChanges = null;
		bool flag = DataSetHasMsxColumns(rds);
		using ModifyResources modifyResources = new ModifyResources(_context, rds, validateOnly, autoCheckIn, fromWinProj: false, isMigration: false, isPostSetup: false, isResourceSync: false, validateUserFieldUpdates: true, validateRequiredCFs);
		if (flag)
		{
			resourceTableChanges = GetResourceMsxChanges(rds, out oldData);
			PerformMsxValidations(rds, resourceTableChanges, oldData);
		}
		modifyResources.PerformUpdates();
		if (flag && !_context.Error.HasErrors)
		{
			UpdateResourcesMsx(resourceTableChanges, oldData);
		}
		return modifyResources.ResourceData;
	}

	internal static bool DataSetHasMsxColumns(ResourceDataSet resourceDataSet)
	{
		if (resourceDataSet == null)
		{
			return false;
		}
		if (resourceDataSet.Resources.HasColumn("RES_CAL_OOF_EXCHANGE_SYNC"))
		{
			return resourceDataSet.Resources.HasColumn("RES_EXCHANGE_EWS_URL");
		}
		return false;
	}

	internal static bool DataSetHasMsxAuthorizationColumns(ResourceAuthorizationDataSet resourceAuthorizationDataSet)
	{
		return resourceAuthorizationDataSet?.Resources.HasColumn("RES_CAL_OOF_EXCHANGE_SYNC") ?? false;
	}

	private static bool HasExchangeOofSyncSettingsChanged(ResourceDataSet.ResourcesRow originalRow, ResourceDataSet.ResourcesRow newRow)
	{
		if (originalRow == null)
		{
			throw new ArgumentNullException("originalRow");
		}
		if (newRow == null)
		{
			throw new ArgumentNullException("newRow");
		}
		if (originalRow.IsRES_CAL_OOF_EXCHANGE_SYNCNull())
		{
			return !newRow.IsRES_CAL_OOF_EXCHANGE_SYNCNull();
		}
		if (!newRow.IsRES_CAL_OOF_EXCHANGE_SYNCNull())
		{
			return originalRow.RES_CAL_OOF_EXCHANGE_SYNC != newRow.RES_CAL_OOF_EXCHANGE_SYNC;
		}
		return false;
	}

	public void DeleteResources(Guid[] arrayRes, string deletionComment)
	{
		_context.Error.SendTraceTag(946106210u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering DeleteResources");
		if (arrayRes == null)
		{
			_context.Error.AddGeneralErrorTag(946106211u, ULSCat.msoulscat_PS_ProjectResource, "arrayRes", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		using (new PSPermissionSynchronizerWithUserFilterScope(_context, arrayRes.ToSet()))
		{
			DeleteResourcesInternal(arrayRes, deletionComment, allowDeletionOfCurrentUser: false);
		}
	}

	public bool IsMemberOfGroup(Guid groupGuid)
	{
		ResourceAuthorizationDataSet resourceAuthorizationDataSet = ReadResourceAuthorization(_context.ResId);
		if (resourceAuthorizationDataSet == null || resourceAuthorizationDataSet.GroupMemberships == null || 0 >= resourceAuthorizationDataSet.GroupMemberships.Count)
		{
			return false;
		}
		return null != resourceAuthorizationDataSet.GroupMemberships.FindByRES_UIDWSEC_GRP_UID(_context.ResId, groupGuid);
	}

	[Obsolete("no longer used")]
	public void SetUserNTAccount(Guid resGuid, string ntAccount)
	{
	}

	public override void CheckOutResources(Guid[] array)
	{
		if (array == null)
		{
			_context.Error.AddGeneralErrorTag(946106213u, ULSCat.msoulscat_PS_ProjectResource, "array", PSErrorID.GeneralParameterCannotBeNull);
		}
		else if (GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageUsersAndGroups) || GetSecurityWorkerObject().CheckUserObjectListPermission(PSSecurityCategoryPermission.EditEnterpriseResourceData, PSSecurityObjectType.Resource, array))
		{
			CheckOutResourcesInternal(array);
		}
	}

	internal void CheckOutResourcesInternal(Guid[] array)
	{
		_context.Error.SendTraceTag(946106214u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start checkout of resources '{0}' by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(array),
			_context.ResId
		}));
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)228, (ProjectEntity)17);
		base.CheckOutResources(array);
		_context.Error.SendTraceTag(959788902u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End checkout of resources '{0}' by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(array),
			_context.ResId
		}));
	}

	public override void CheckInResources(Guid[] array, bool force)
	{
		_context.Error.SendTraceTag(913734265u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start {1} checkin of resources '{0}' by resource '{2}'.", new object[3]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(array),
			force ? "force" : "",
			_context.ResId
		}));
		if (array == null)
		{
			_context.Error.AddGeneralErrorTag(946106215u, ULSCat.msoulscat_PS_ProjectResource, "array", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		base.CheckInResources(array, force);
		if (!_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)(force ? 231 : 227), (ProjectEntity)17);
		}
		_context.Error.SendTraceTag(913734266u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End {1} checkin of resources '{0}' by resource '{2}'.", new object[3]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(array),
			force ? "force" : "",
			_context.ResId
		}));
	}

	internal void SaveResourceCalendar(IRscData resourceData, ICalData calendar, bool createdCalendar)
	{
		CalendarTableDataSet calendarTableDataSet = new CalendarTableDataSet();
		CalendarTableDataSet.CalendarsRow calendarsRow = calendarTableDataSet.Calendars.AddCalendarsRow(Guid.Empty, resourceData.calGuid, calendar.calInfo.Name, calendar.calInfo.BaseCalendarGuid, calendar.fIsBase, CAL_IS_STANDARD_CAL: false, new byte[0], WebProjDataReader.CreateCalendarInfo(calendar.calInfo).Data, DateTime.MinValue, Guid.Empty, DateTime.MinValue, DateTime.MinValue);
		if (!createdCalendar)
		{
			calendarTableDataSet.AcceptChanges();
			calendarsRow.SetModified();
		}
		DataSet dataSet = AcquireNextRevisionCounter(resourceData.rscGuid.ToString(string.Empty, CultureInfo.InvariantCulture));
		if (dataSet.Tables.Count == 0)
		{
			throw new InvalidOperationException("Failed to acquire the revision counter for the resource");
		}
		RevisionCounters.MergeRevisionCounterDataSet(calendarTableDataSet.Tables[0], dataSet.Tables[0], calendarTableDataSet.Tables[0].Columns["CAL_UID"].Ordinal);
		bool flag = false;
		bool flag2 = false;
		_context.Dal.BeginTransaction();
		try
		{
			_context.Dal.Operational.Project.WriteCalendarsViaADONET(calendarTableDataSet);
		}
		catch
		{
			flag2 = true;
			throw;
		}
		finally
		{
			if (_context.Error.HasErrors || flag2)
			{
				_context.Dal.RollbackTransaction();
			}
			else
			{
				_context.Dal.CommitTransaction();
				flag = true;
			}
		}
		RevisionCounters.PrepareToSetCurrentRevCounter(dataSet.Tables[0], "RES_CURRENT_REV_COUNTER", "RES_CURRENT_REV_RANK");
		SetCurrentResourceRevisionCounter(dataSet.Tables[0]);
		if (flag)
		{
			QueueSystem.SendReportingResourceChanged(_context, resourceData.rscGuid, ReportingResourceChangeType.All, ReportingChangeType.Alter);
		}
	}

	public void UpdateNonWorkingTime(Guid resource, NonWorkingTime[] nonWorkingTimes, TimeOffSource timeOffSource, bool weeklyMode)
	{
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		_context.Error.SendTraceTag(946106216u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering UpdateNonWorkingTime");
		if (_context.Error.HasErrors)
		{
			return;
		}
		Guid[] array = new Guid[1] { resource };
		CheckOutResourcesInternal(array);
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(960000121u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Update Non Working Time (Resource UID='{0}') - Failed to update non-working time because we failed to checkout the resource.", new object[1] { resource }));
			return;
		}
		try
		{
			ResourcePool resourcePool = ReportingResourceSerializer.CreateResourcePool(_context.Dal.Operational.Dataedit);
			SRADoc.LoadResources(resourcePool, new Guid[1] { resource });
			IRscData dataForResource = resourcePool.GetDataForResource(resource);
			if (dataForResource == null)
			{
				return;
			}
			bool createdCalendar;
			ICalData dataForCalendar = CalCntr.GetDataForCalendar(resourcePool, dataForResource.calGuid, null, out createdCalendar);
			if (dataForCalendar == null)
			{
				dataForCalendar = CalCntr.GetDataForCalendar(resourcePool, dataForResource.calGuid, resourcePool.GetCalCntr().GlobalStandardCalendar.calInfo, out createdCalendar);
			}
			if (dataForCalendar == null)
			{
				return;
			}
			string text = PSResourceManager.PSI.GetString("BASE_CAL_TIMEOFF_NAME");
			DayType val = DayType.MaxValue;
			DayType val2 = DayType.MinValue;
			foreach (NonWorkingTime nonWorkingTime in nonWorkingTimes)
			{
				if (weeklyMode)
				{
					dataForCalendar.calInfo.ModifyExceptionsForNonWorkingTimePeriod(nonWorkingTime.Name, text, nonWorkingTime.Start, nonWorkingTime.Finish, nonWorkingTime.TimeOffPerDay, timeOffSource);
				}
				else
				{
					dataForCalendar.calInfo.ModifyExceptionsForNonWorkingTime(nonWorkingTime.Name, text, nonWorkingTime.Start, nonWorkingTime.Finish, nonWorkingTime.TimeOffPerDay, timeOffSource);
				}
				val = DayType.Min(val, nonWorkingTime.Start);
				val2 = DayType.Max(val2, nonWorkingTime.Finish);
			}
			DateTime startDate = val.DaysToDate();
			DateTime endDate = val2.DaysToDate();
			SPMonitoredScope val3 = new SPMonitoredScope("Resource.UpdateNonWorkingTime: Save resource calendar and affected resource plans", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				using (new ProtectedResourcePlanValuesScope(_context, resource, startDate, endDate))
				{
					SaveResourceCalendar(dataForResource, dataForCalendar, createdCalendar);
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			_context.Error.SendTraceTag(946106217u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving UpdateNonWorkingTime");
		}
		finally
		{
			CheckInResources(array, force: false);
		}
	}

	public void ValidateResourceName(ResourceDataSet.ResourcesRow row)
	{
		bool readOnly = row.Table.Columns["RES_NAME"].ReadOnly;
		if (readOnly)
		{
			row.Table.Columns["RES_NAME"].ReadOnly = false;
		}
		row.RES_NAME = SanitizeDisplayName(row.RES_NAME);
		row.Table.Columns["RES_NAME"].ReadOnly = readOnly;
		string rES_NAME = row.RES_NAME;
		PSErrorID pSErrorID = ValidateResourceName(rES_NAME);
		if (pSErrorID != PSErrorID.NoError)
		{
			_context.Error.AddRowErrorTag(880424245u, ULSCat.msoulscat_PS_ProjectResource, row, pSErrorID);
		}
	}

	public PSErrorID ValidateResourceName(string sResourceName)
	{
		if (sResourceName.Length > Microsoft.Office.Project.Server.Library.Resource.MAX_RESOURCE_NAME_LEN)
		{
			return PSErrorID.ResourceNameTooLong;
		}
		if (sResourceName.Length == 0)
		{
			return PSErrorID.ResourceNameInvalid;
		}
		if (char.IsWhiteSpace(sResourceName, 0) || char.IsWhiteSpace(sResourceName, sResourceName.Length - 1))
		{
			return PSErrorID.rsResourceNameHasTrailingOrLeadingWhitespace;
		}
		if (-1 != sResourceName.LastIndexOfAny(Microsoft.Office.Project.Server.Library.Resource.InvalidCharacters()))
		{
			return PSErrorID.ResourceNameInvalid;
		}
		if (-1 != sResourceName.LastIndexOf(_context.Dal.Operational.Admin.SeparatorCharacter))
		{
			return PSErrorID.ResourceNameInvalid;
		}
		return PSErrorID.NoError;
	}

	public bool ValidateResUID(Guid ResUID, string Token)
	{
		ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadMinimalDataByUIDList(ResUID.ToString(string.Empty, CultureInfo.InvariantCulture));
		if (resourceDataSet.Resources.Count != 0 && resourceDataSet.Resources[0].RES_TYPE < 20)
		{
			return true;
		}
		_context.Error.AddGeneralErrorTag(880424249u, ULSCat.msoulscat_PS_ProjectResource, "Resource does not exist", PSErrorID.GeneralInvalidObject, Token);
		return false;
	}

	protected ResourceEventManager.StorePostMethodsToFire HandlePreEventThrowing(ServerEventManager sem, ResourceDataSet rds, Guid[] resToCreate, Guid[] resToModify, Guid[] resToDelete, string deletionComment, out List<IPreEventArgs> eventArgs)
	{
		eventArgs = new List<IPreEventArgs>();
		ResourceEventManager.StorePostMethodsToFire storePostMethodsToFire = new ResourceEventManager.StorePostMethodsToFire(_context, sem.Resource);
		if (resToCreate != null && resToCreate.Length > 0)
		{
			ResourceCreatePreEventArgs e = new ResourceCreatePreEventArgs(rds);
			eventArgs.Add(sem.Resource.FireCreating(_context, e));
			storePostMethodsToFire.AddPostMethod(ResourceEventManager.ResourcePostEventMethods.FireCreated, new ResourceCreatePostEventArgs(resToCreate));
		}
		if (resToModify != null && resToModify.Length > 0)
		{
			ResourceUpdatePreEventArgs e2 = new ResourceUpdatePreEventArgs(rds);
			eventArgs.Add(sem.Resource.FireChanging(_context, e2));
			storePostMethodsToFire.AddPostMethod(ResourceEventManager.ResourcePostEventMethods.FireChanged, new ResourceUpdatePostEventArgs(resToModify));
		}
		if (resToDelete != null && resToDelete.Length > 0)
		{
			ResourceDeletePreEventArgs e3 = new ResourceDeletePreEventArgs(resToDelete, deletionComment);
			eventArgs.Add(sem.Resource.FireDeleting(_context, e3));
			storePostMethodsToFire.AddPostMethod(ResourceEventManager.ResourcePostEventMethods.FireDeleted, new ResourceDeletePostEventArgs(resToDelete, deletionComment));
		}
		return storePostMethodsToFire;
	}

	private void NotifyReportingAboutAccountStatusChange(Guid[] resUids)
	{
		ReportingChangeType changeType = ReportingChangeType.Alter;
		ReportingResourceChangeType resourceChangeType = ReportingResourceChangeType.NonTimephasedChange;
		foreach (Guid resourceUID in resUids)
		{
			QueueSystem.SendReportingResourceChanged(_context, resourceUID, resourceChangeType, changeType);
		}
	}

	private static bool ValidateResourceAuthorizationDataSet(ResourceAuthorizationDataSet ds)
	{
		if (ds.Resources != null && ds.CategoryPermissions != null && ds.GlobalPermissions != null && ds.GroupMemberships != null)
		{
			return ds.SecurityPrincipleCategoryRelations != null;
		}
		return false;
	}

	private static bool IsSecurityUpdate(ResourceAuthorizationDataSet ds)
	{
		if (ds.CategoryPermissions == null && ds.GlobalPermissions == null && ds.GroupMemberships == null)
		{
			return ds.SecurityPrincipleCategoryRelations != null;
		}
		return true;
	}

	private Filter CreateResourceFilter(string xmlFilter)
	{
		_context.Error.SendTraceTag(946106219u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Calling CreateResourceFilter with the following filter: {0}", new object[1] { PIIUtility.FormatForPIIScrub(xmlFilter) }));
		Filter filter = new Filter();
		if (string.IsNullOrEmpty(xmlFilter))
		{
			_context.Error.AddGeneralErrorTag(880424049u, ULSCat.msoulscat_PS_ProjectResource, "The filter parameter cannot be empty.  You must at least specify the table and fields to return.", PSErrorID.ResourceFilterInvalid);
			return null;
		}
		try
		{
			filter.ReadXml(XmlReader.Create(new StringReader(xmlFilter)));
			return filter;
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(892758070u, ULSCat.msoulscat_PS_ProjectResource, ex.Message, PSErrorID.ResourceFilterInvalid);
			return null;
		}
	}

	private ResourceDataSet ReadResourcesUsingFilter(string xmlFilter, Guid[] readableResources)
	{
		Filter filter = CreateResourceFilter(xmlFilter);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		ResourceAvailabilityFieldTracker logicalAvailabilityFieldsTracker = new ResourceAvailabilityFieldTracker();
		ResourceRateFieldTracker logicalRatesFieldsTracker = new ResourceRateFieldTracker();
		CalendarFieldTracker logicalCalendarFieldsTracker = new CalendarFieldTracker();
		Func<Filter.FieldBase, bool> fieldSelector = (Filter.FieldBase f) => !logicalAvailabilityFieldsTracker.AddField(f.TableName, f.FieldName) && !logicalRatesFieldsTracker.AddField(f.TableName, f.FieldName) && !logicalCalendarFieldsTracker.AddField(f.TableName, f.FieldName);
		Filter filter2 = filter.Clone(fieldSelector);
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		if (logicalAvailabilityFieldsTracker.CheckForFieldInResourceDataSetResourceAvailabilities)
		{
			resourceDataSet.Resources.Columns.Add("RES_AVAILABILITY", typeof(byte[]));
			filter2.Fields.Add(new Filter.Field("Resources", "RES_AVAILABILITY"));
			resourceDataSet.ResourceAvailabilities.ExtendedProperties.Add("Keep", true);
			MarkColumnsToKeep(resourceDataSet.ResourceAvailabilities, logicalAvailabilityFieldsTracker);
		}
		if (logicalRatesFieldsTracker.CheckForFieldInResourceDataSetResourceRates)
		{
			resourceDataSet.Resources.Columns.Add("RES_RATES_TABLE", typeof(byte[]));
			filter2.Fields.Add(new Filter.Field("Resources", "RES_RATES_TABLE"));
			resourceDataSet.ResourceRates.ExtendedProperties.Add("Keep", true);
			MarkColumnsToKeep(resourceDataSet.ResourceRates, logicalRatesFieldsTracker);
		}
		if (logicalCalendarFieldsTracker.CheckForFieldInResourceDataSetResources)
		{
			MarkColumnsToKeep(resourceDataSet.Resources, logicalCalendarFieldsTracker);
		}
		if (logicalCalendarFieldsTracker.CheckForFieldInResourceDataSetCalendarExceptions)
		{
			resourceDataSet.CalendarExceptions.ExtendedProperties.Add("Keep", true);
			MarkColumnsToKeep(resourceDataSet.CalendarExceptions, logicalCalendarFieldsTracker);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(resourceDataSet.ResourceCustomFields.TableName, "MSP_RESOURCE_CUSTOM_FIELDS_VIEW");
		Dictionary<string, string> tableNamesMap = dictionary;
		try
		{
			_context.Error.SendTraceTag(947350647u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for ReadResourcesUsingFilter");
			DataStoreEnum store = DataStoreEnum.PublishedStore;
			using FilterDal.QueryState queryState = new FilterDal.QueryState(store, resourceDataSet, filter2, resourceDataSet.ResourceCustomFields.TableName, tableNamesMap, null, _context.EncodedClaims, _context.ResId, _context.Dal);
			queryState.EntityUids = PSDBUtility.GuidArrayToCommaDelimitedString(readableResources);
			queryState.Factory.AddQueryTemplate(FilterDal.ResourcesViewQuery.CreateInstance(store, _context.Dal));
			queryState.Factory.AddQueryTemplate(FilterDal.ResourceCustomFieldsViewQuery.CreateInstance(store, _context.Dal));
			FilterDal filterDal = new FilterDal(_context.Dal, store);
			filterDal.FillDataSet(queryState);
		}
		catch (ArgumentException ex)
		{
			_context.Error.AddGeneralErrorTag(959788903u, ULSCat.msoulscat_PS_ProjectResource, ex.Message, PSErrorID.ResourceFilterInvalid);
			return null;
		}
		AddCalendarInformation(resourceDataSet, logicalCalendarFieldsTracker);
		DecodeAvailabilityBlobIntoDataTable(resourceDataSet, logicalAvailabilityFieldsTracker);
		DecodeRatesBlobIntoDataTable(resourceDataSet, logicalRatesFieldsTracker);
		return resourceDataSet;
	}

	public Filter ReadRMPortalFilter(string xmlFilter, RMPortalType type)
	{
		Filter filter = CreateResourceFilter(xmlFilter);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		List<string> list = new List<string>(filter.Fields.Count);
		for (int i = 0; i < filter.Fields.Count; i++)
		{
			list.Add(Filter.FieldBase.FormatFieldName(filter.Fields[i].TableName, filter.Fields[i].FieldName));
		}
		if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "RES_UID")))
		{
			filter.Fields.Add(new Filter.Field("Resources", "RES_UID"));
		}
		if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "RES_NAME")))
		{
			filter.Fields.Add(new Filter.Field("Resources", "RES_NAME"));
		}
		if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "RES_HYPERLINK_HREF")))
		{
			filter.Fields.Add(new Filter.Field("Resources", "RES_HYPERLINK_HREF"));
		}
		if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "RES_TYPE")))
		{
			filter.Fields.Add(new Filter.Field("Resources", "RES_TYPE"));
		}
		if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "RES_ID")))
		{
			filter.Fields.Add(new Filter.Field("Resources", "RES_ID"));
		}
		if (type == RMPortalType.TeamBuilder || type == RMPortalType.ResourcePlansTeamBuilder)
		{
			if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "RES_BOOKING_TYPE")))
			{
				filter.Fields.Add(new Filter.Field("Resources", "RES_BOOKING_TYPE"));
			}
			if (type == RMPortalType.TeamBuilder)
			{
				if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "ResourceIsBudget")))
				{
					filter.Fields.Add(new Filter.Field("Resources", "ResourceIsBudget"));
				}
				if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "ResourceIsGeneric")))
				{
					filter.Fields.Add(new Filter.Field("Resources", "ResourceIsGeneric"));
				}
				if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "RES_HAS_ASSN_IN_PROGRESS")))
				{
					filter.Fields.Add(new Filter.Field("Resources", "RES_HAS_ASSN_IN_PROGRESS"));
				}
				if (!list.Contains(Filter.FieldBase.FormatFieldName("Resources", "RES_IS_OVERALLOCATED")))
				{
					filter.Fields.Add(new Filter.Field("Resources", "RES_IS_OVERALLOCATED"));
				}
			}
		}
		if (filter.Criteria != null)
		{
			filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, filter.Criteria, new Filter.FieldOperator(Filter.FieldOperationType.GreaterThan, "RES_TYPE", 1));
		}
		else
		{
			filter.Criteria = new Filter.FieldOperator(Filter.FieldOperationType.GreaterThan, "RES_TYPE", 1);
		}
		switch (type)
		{
		case RMPortalType.ResourcePlansTeamBuilder:
			filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, filter.Criteria, new Filter.FieldOperator(Filter.FieldOperationType.LessThanEqual, "RES_TYPE", 20));
			break;
		case RMPortalType.TeamBuilder:
			filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, filter.Criteria, new Filter.FieldOperator(Filter.FieldOperationType.LessThan, "RES_TYPE", 100));
			break;
		}
		filter.OrderBy.Add(new Filter.Field("ResourceCustomFields", "RES_UID"));
		return filter;
	}

	public void FixTeamBuilderFields(Filter filterObject, ResourceDataSet data)
	{
		foreach (DataRow row in data.Resources.Rows)
		{
			if ((int)row["RES_TYPE"] > 100 || (int)row["RES_TYPE"] <= 1)
			{
				row["TReadOnly"] = true;
			}
			else
			{
				row["TReadOnly"] = false;
			}
			row["RES_IS_SELECTED"] = false;
		}
	}

	public void AddFakeResourceColumns(DataTable table, Filter filterObject)
	{
		string text = table.ToString();
		if (text.Equals("Resources"))
		{
			DataColumn dataColumn = table.Columns.Add("TReadOnly", typeof(bool));
			dataColumn.ExtendedProperties.Add("Keep", true);
			DataColumn dataColumn2 = table.Columns.Add("RES_IS_SELECTED", typeof(bool));
			dataColumn2.ExtendedProperties.Add("Keep", true);
		}
		List<string> list = new List<string>(filterObject.Fields.Count);
		for (int i = 0; i < filterObject.Fields.Count; i++)
		{
			list.Add(Filter.FieldBase.FormatFieldName(filterObject.Fields[i].TableName, filterObject.Fields[i].FieldName));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_TYPE")))
		{
			table.Columns.Add("CORE_RES_TYPE", typeof(int));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_STD_RATE")))
		{
			table.Columns.Add("RES_STD_RATE", typeof(double));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_OVT_RATE")))
		{
			table.Columns.Add("RES_OVT_RATE", typeof(double));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_COST_PER_USE")))
		{
			table.Columns.Add("RES_COST_PER_USE", typeof(double));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_MAX_UNITS")))
		{
			table.Columns.Add("RES_MAX_UNITS", typeof(double));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_WORKGROUP_MESSAGING")))
		{
			table.Columns.Add("RES_WORKGROUP_MESSAGING", typeof(short));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "WRES_LAST_CONNECT_DATE")))
		{
			table.Columns.Add("WRES_LAST_CONNECT_DATE", typeof(DateTime));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "WRES_AD_GUID")))
		{
			table.Columns.Add("WRES_AD_GUID", typeof(Guid));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_CHECKEDOUT")))
		{
			table.Columns.Add("RES_CHECKEDOUT", typeof(bool));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_IS_ACTIVE")))
		{
			table.Columns.Add("RES_IS_ACTIVE", typeof(bool));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "ResourceIsBudget")))
		{
			table.Columns.Add("ResourceIsBudget", typeof(bool));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "ResourceIsGeneric")))
		{
			table.Columns.Add("ResourceIsGeneric", typeof(bool));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "WRES_CAN_LOGIN")))
		{
			table.Columns.Add("WRES_CAN_LOGIN", typeof(bool));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "WRES_CAN_LOGIN")))
		{
			table.Columns.Add("WRES_CAN_LOGIN", typeof(bool));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_DEF_ASSN_OWNER_NAME")))
		{
			table.Columns.Add("RES_DEF_ASSN_OWNER_NAME", typeof(string), string.Empty);
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_TIMESHEET_MGR_NAME")))
		{
			table.Columns.Add("RES_TIMESHEET_MGR_NAME", typeof(string), string.Empty);
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "BASE_CAL_NAME")))
		{
			table.Columns.Add("BASE_CAL_NAME", typeof(string), string.Empty);
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_HYPERLINK_HREF")))
		{
			table.Columns.Add("RES_HYPERLINK_HREF", typeof(string), string.Empty);
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_HAS_ASSN_IN_PROGRESS")))
		{
			table.Columns.Add("RES_HAS_ASSN_IN_PROGRESS", typeof(bool));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_IS_OVERALLOCATED")))
		{
			table.Columns.Add("RES_IS_OVERALLOCATED", typeof(bool));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_EXCHANGE_SYNC")))
		{
			table.Columns.Add("RES_EXCHANGE_SYNC", typeof(bool));
		}
		if (list.Contains(Filter.FieldBase.FormatFieldName(text, "RES_CAL_OOF_EXCHANGE_SYNC")))
		{
			table.Columns.Add("RES_CAL_OOF_EXCHANGE_SYNC", typeof(bool));
		}
	}

	public static Dictionary<string, Type> InitResAssignmentFields(Dictionary<string, Type> ResAssignmentFields)
	{
		ResAssignmentFields = new Dictionary<string, Type>();
		for (int i = 0; i < 11; i++)
		{
			ResAssignmentFields.Add("AB_BASE_WORK_" + i, typeof(double));
			ResAssignmentFields.Add("AB_BASE_COST_" + i, typeof(double));
			ResAssignmentFields.Add("AB_BASE_FINISH_" + i, typeof(DateTime));
			ResAssignmentFields.Add("AB_BASE_START_" + i, typeof(DateTime));
		}
		ResAssignmentFields.Add("TASK_PCT_COMP", typeof(bool));
		ResAssignmentFields.Add("TASK_ACT_DUR", typeof(int));
		ResAssignmentFields.Add("TASK_PHY_PCT_COMP", typeof(string));
		ResAssignmentFields.Add("TASK_PARENT_UID", typeof(Guid));
		ResAssignmentFields.Add("TASK_UID", typeof(Guid));
		ResAssignmentFields.Add("MATERIAL_LABEL", typeof(string));
		ResAssignmentFields.Add("PROJ_OPT_MINUTES_PER_DAY", typeof(int));
		return ResAssignmentFields;
	}

	private static Dictionary<FieldDataElement, bool> BuildRequiredResAssignmentFields()
	{
		Dictionary<FieldDataElement, bool> dictionary = new Dictionary<FieldDataElement, bool>();
		dictionary[new FieldDataElement("ResourceAssignment", "TASK_UID")] = false;
		dictionary[new FieldDataElement("ResourceAssignment", "TASK_PARENT_UID")] = false;
		dictionary[new FieldDataElement("ResourceAssignment", "PROJ_UID")] = false;
		dictionary[new FieldDataElement("ResourceAssignment", "MATERIAL_LABEL")] = false;
		dictionary[new FieldDataElement("ResourceAssignment", "PROJ_OPT_MINUTES_PER_DAY")] = false;
		return dictionary;
	}

	private static void AddExtraColumns(DataSet data, Filter filterObject, string tableName, Dictionary<string, Type> bFields)
	{
		foreach (Filter.FieldBase field in filterObject.Fields)
		{
			if (bFields.ContainsKey(field.FieldName) && !data.Tables[tableName].Columns.Contains(field.FieldName))
			{
				data.Tables[tableName].Columns.Add(new DataColumn(field.FieldName, bFields[field.FieldName]));
			}
		}
	}

	public static void AddDefaultColumns(Filter filterObject, string TableName)
	{
		Dictionary<FieldDataElement, bool> dictionary = BuildRequiredResAssignmentFields();
		foreach (Filter.FieldBase field in filterObject.Fields)
		{
			FieldDataElement key = new FieldDataElement(field);
			if (dictionary.ContainsKey(key))
			{
				dictionary[key] = true;
			}
		}
		foreach (FieldDataElement key2 in dictionary.Keys)
		{
			if (!dictionary[key2])
			{
				filterObject.Fields.Add(new Filter.Field(key2.TableName, key2.FieldName));
			}
		}
	}

	private static DataTable GetResAssnTimephasedDataForGrid(ResourceAssignmentDataSet dataSet, DateTime start, DateTime finish, DalDataAccess dataAccess)
	{
		ULS.ShipAssertTag(1651663665u, ULSCat.msoulscat_PS_ProjectResource, dataSet != null);
		DataTable dataTable = Statusing.CreateTimephasedDataTable();
		if (Statusing.ValidateTimephasedStartEnd(start, finish))
		{
			Dictionary<Guid, ISvrDocEdit> dictionary = new Dictionary<Guid, ISvrDocEdit>();
			ISvrEdit svrEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dataAccess);
			foreach (ResourceAssignmentDataSet.ResourceAssignmentRow row in dataSet.ResourceAssignment.Rows)
			{
				if (!dictionary.ContainsKey(row.PROJ_UID))
				{
					dictionary[row.PROJ_UID] = svrEdit.InitSvrEditForDoc(row.PROJ_UID);
				}
				ISvrDocEdit svrDocEdit = dictionary[row.PROJ_UID];
				if (svrDocEdit != null)
				{
					AddTimephasedData(svrDocEdit, dataTable, row, start, finish);
				}
			}
		}
		return dataTable;
	}

	private static void AddTimephasedData(ISvrDocEdit svrDocEdit, DataTable table, ResourceAssignmentDataSet.ResourceAssignmentRow assignmentRow, DateTime start, DateTime finish, TimeSpan span, uint property1ID, uint property2ID, GridTimephasedDataType type1, GridTimephasedDataType type2, double value1Total, double value2Total)
	{
		DateTime dateTime = start;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = value1Total + value2Total;
		while (dateTime <= finish && num < num4)
		{
			DateTime dateTime2 = dateTime + span;
			double num5 = 0.0;
			if (property1ID != uint.MaxValue && num2 < value1Total)
			{
				num5 = System.Convert.ToDouble(svrDocEdit.GetPeriodData(3, assignmentRow.ASSN_UID, property1ID, dateTime, dateTime2));
				AddTimephasedDataRow(table, assignmentRow.RES_UID, assignmentRow.ASSN_UID, dateTime, num5, type1);
				num2 += num5;
			}
			if (property2ID != uint.MaxValue && num3 < value2Total)
			{
				double num6 = System.Convert.ToDouble(svrDocEdit.GetPeriodData(3, assignmentRow.ASSN_UID, property2ID, dateTime, dateTime2));
				num3 += num6;
				num5 += num6;
				AddTimephasedDataRow(table, assignmentRow.RES_UID, assignmentRow.ASSN_UID, dateTime, num5, type2);
			}
			else if (type1 != type2)
			{
				AddTimephasedDataRow(table, assignmentRow.RES_UID, assignmentRow.ASSN_UID, dateTime, num5, type2);
			}
			num += num5;
			dateTime = dateTime2;
		}
	}

	private static void AddTimephasedDataRow(DataTable table, Guid resourceID, Guid assignmentID, DateTime date, double value, GridTimephasedDataType type)
	{
		if (value != 0.0)
		{
			DataRow dataRow = table.NewRow();
			dataRow[0] = resourceID;
			dataRow[1] = assignmentID;
			dataRow[2] = date;
			dataRow[3] = date;
			dataRow[4] = type;
			dataRow[5] = value;
			dataRow[6] = 0;
			dataRow[7] = 0;
			dataRow[8] = 0;
			table.Rows.Add(dataRow);
		}
	}

	private static void AddTimephasedData(ISvrDocEdit svrDocEdit, DataTable table, ResourceAssignmentDataSet.ResourceAssignmentRow row, DateTime start, DateTime finish)
	{
		if (!row.IsASSN_START_DATENull() && start < row.ASSN_START_DATE)
		{
			start = row.ASSN_START_DATE;
		}
		if (!row.IsASSN_FINISH_DATENull() && finish > row.ASSN_FINISH_DATE)
		{
			finish = row.ASSN_FINISH_DATE;
		}
		start = start.Date;
		finish = finish.Date;
		TimeSpan span = TimeSpan.FromDays(1.0);
		double num = System.Convert.ToDouble(svrDocEdit.GetData(3, row.ASSN_UID, 251658250u));
		if (num > 0.0)
		{
			double num2 = System.Convert.ToDouble(svrDocEdit.GetData(3, row.ASSN_UID, 251658251u));
			if (num2 > 0.0)
			{
				AddTimephasedData(svrDocEdit, table, row, start, finish, span, 251658251u, uint.MaxValue, GridTimephasedDataType.ActualOvertimeWork, GridTimephasedDataType.ActualOvertimeWork, num2, 0.0);
			}
		}
		double num3 = System.Convert.ToDouble(svrDocEdit.GetData(3, row.ASSN_UID, 251658248u));
		if (num > 0.0 && num3 > 0.0)
		{
			AddTimephasedData(svrDocEdit, table, row, start, finish, span, 251658250u, 251658248u, GridTimephasedDataType.ActualWork, GridTimephasedDataType.Work, num, num3);
		}
		else if (num > 0.0)
		{
			AddTimephasedData(svrDocEdit, table, row, start, finish, span, 251658250u, uint.MaxValue, GridTimephasedDataType.ActualWork, GridTimephasedDataType.Work, num, 0.0);
		}
		else if (num3 > 0.0)
		{
			AddTimephasedData(svrDocEdit, table, row, start, finish, span, 251658248u, uint.MaxValue, GridTimephasedDataType.Work, GridTimephasedDataType.Work, num3, 0.0);
		}
	}

	private ResourceAssignmentDataSet ReadResourceAssignments(string xmlFilter, string entityUIDs, bool includeSummaryTasks)
	{
		_context.Error.SendTraceTag(946106220u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Calling ReadResourceAssignments with the following filter: {0} and following entityUIDs: {1} ", new object[2]
		{
			PIIUtility.FormatForPIIScrub(xmlFilter),
			entityUIDs
		}));
		Filter filter = CreateResourceFilter(xmlFilter);
		ResourceAssignmentDataSet resourceAssignmentDataSet = new ResourceAssignmentDataSet();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(resourceAssignmentDataSet.ResourceAssignment.TableName, FilterDal.AssignmentsViewQuery.ViewName);
		dictionary.Add(resourceAssignmentDataSet.ResourceAssignmentCustomFields.TableName, "MSP_ASSIGNMENT_CUSTOM_FIELDS_VIEW");
		AddDefaultColumns(filter, resourceAssignmentDataSet.ResourceAssignment.TableName);
		AddExtraColumns(resourceAssignmentDataSet, filter, resourceAssignmentDataSet.ResourceAssignment.TableName, ResourceAssignmentFields);
		try
		{
			_context.Error.SendTraceTag(947350648u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for ReadResourceAssignments");
			DataStoreEnum store = DataStoreEnum.PublishedStore;
			using FilterDal.QueryState queryState = new FilterDal.QueryState(store, resourceAssignmentDataSet, filter, resourceAssignmentDataSet.ResourceAssignmentCustomFields.TableName, dictionary, null, _context.EncodedClaims, _context.ResId, _context.Dal);
			queryState.PermUid = PSSecurityCategoryPermission.ViewResourceAssignmentsInAssignmentViews;
			queryState.EntityUids = entityUIDs;
			queryState.Factory.AddQueryTemplate(FilterDal.AssignmentsViewQuery.CreateInstance(DataStoreEnum.PublishedStore, _context.Dal));
			queryState.Factory.AddQueryTemplate(FilterDal.AssignmentCustomFieldsViewQuery.CreateInstance(DataStoreEnum.PublishedStore, _context.Dal));
			FilterDal filterDal = new FilterDal(_context.Dal, store);
			filterDal.FillDataSet(queryState);
		}
		catch (ArgumentException ex)
		{
			_context.Error.AddGeneralErrorTag(959788904u, ULSCat.msoulscat_PS_ProjectResource, ex.Message, PSErrorID.ResourceFilterInvalid);
			return null;
		}
		if (includeSummaryTasks)
		{
			Guid[] array = PSDBUtility.ExtractArrayOfUniqueKeysFromDataTable(resourceAssignmentDataSet.ResourceAssignment, resourceAssignmentDataSet.ResourceAssignment.PROJ_UIDColumn.ColumnName);
			resourceAssignmentDataSet.ResourceAssignment.Columns.Add("TASK_IS_SUMMARY", typeof(int));
			if (array.Length > 0)
			{
				DataSet allSummaryTasks = _context.Dal.Operational.Project.GetAllSummaryTasks(array.ToSet());
				AddSummaryTasks(resourceAssignmentDataSet.ResourceAssignment, allSummaryTasks);
			}
		}
		return resourceAssignmentDataSet;
	}

	private static Dictionary<Guid, DataRow> PopulateTaskSummaryData(DataSet summaryTasks)
	{
		Dictionary<Guid, DataRow> dictionary = new Dictionary<Guid, DataRow>();
		foreach (DataRow row in summaryTasks.Tables[0].Rows)
		{
			dictionary[(Guid)row["TASK_UID"]] = row;
		}
		return dictionary;
	}

	private static Guid[] CollectParentTasks(Guid taskGuid, Dictionary<Guid, DataRow> parentTaskMap, Dictionary<Guid, object> addedTasks)
	{
		List<Guid> list = new List<Guid>();
		Guid guid;
		while (taskGuid != (guid = (Guid)parentTaskMap[taskGuid]["TASK_PARENT_UID"]) && !addedTasks.ContainsKey(taskGuid))
		{
			list.Add(taskGuid);
			addedTasks[taskGuid] = null;
			taskGuid = guid;
		}
		return list.ToArray();
	}

	private void AddSummaryTasks(ResourceAssignmentDataSet.ResourceAssignmentDataTable restbl, DataSet summaryTasks)
	{
		Dictionary<Guid, DataRow> dictionary = PopulateTaskSummaryData(summaryTasks);
		Dictionary<Guid, Guid> dictionary2 = new Dictionary<Guid, Guid>();
		Dictionary<Guid, object> addedTasks = new Dictionary<Guid, object>();
		foreach (ResourceAssignmentDataSet.ResourceAssignmentRow row in restbl.Rows)
		{
			dictionary2[row.TASK_UID] = (Guid)row["TASK_PARENT_UID"];
		}
		foreach (Guid key in dictionary2.Keys)
		{
			Guid[] array = CollectParentTasks(dictionary2[key], dictionary, addedTasks);
			foreach (Guid summaryTaskGuid in array)
			{
				AddTaskParentRowToDataTable(summaryTaskGuid, restbl, dictionary);
			}
		}
	}

	private void AddTaskParentRowToDataTable(Guid summaryTaskGuid, ResourceAssignmentDataSet.ResourceAssignmentDataTable restbl, Dictionary<Guid, DataRow> taskParentData)
	{
		ResourceAssignmentDataSet.ResourceAssignmentRow resourceAssignmentRow = restbl.NewResourceAssignmentRow();
		resourceAssignmentRow.ASSN_UID = PSUtility.NewSequentialUid();
		resourceAssignmentRow.TASK_NAME = (string)taskParentData[summaryTaskGuid]["TASK_NAME"];
		resourceAssignmentRow.TASK_UID = (Guid)taskParentData[summaryTaskGuid]["TASK_UID"];
		resourceAssignmentRow.PROJ_UID = (Guid)taskParentData[summaryTaskGuid]["PROJ_UID"];
		resourceAssignmentRow.RES_UID = PSUtility.NewSequentialUid();
		resourceAssignmentRow["TASK_PARENT_UID"] = (Guid)taskParentData[summaryTaskGuid]["TASK_PARENT_UID"];
		resourceAssignmentRow["TaskSummary"] = 1;
		DataRow[] array;
		if ((array = restbl.Select("TASK_UID='" + summaryTaskGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'")).Length == 1)
		{
			array[0]["TASK_PARENT_UID"] = array[0]["TASK_UID"];
			array[0]["TASK_UID"] = PSUtility.NewSequentialUid();
			array[0]["TASK_NAME"] = string.Format(CultureInfo.CurrentCulture, PSResourceManager.PSI.GetString("RESOURCE_ASSN_ASSIGNMENT_KEY"), new object[1] { array[0]["TASK_NAME"] });
		}
		restbl.Rows.Add(resourceAssignmentRow);
	}

	private ResourceDataSet GetTeamBuilderEntResourcesAndAvailability(Filter filter, string projTeam, DateTime startDate, DateTime endDate, int maxNumResources, bool getAvailability, bool includeProposedBookings)
	{
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		AddFakeResourceColumns(resourceDataSet.Resources, filter);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(FilterDal.ResourceCustomFieldsViewQuery.ViewName, "MSP_RESOURCE_CUSTOM_FIELDS_VIEW");
		Dictionary<string, string> tableNamesMap = dictionary;
		try
		{
			_context.Error.SendTraceTag(947350649u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for GetTeamBuilderEntResourcesAndAvailability");
			DataStoreEnum store = DataStoreEnum.PublishedStore;
			using FilterDal.QueryState queryState = new FilterDal.QueryState(store, resourceDataSet, filter, FilterDal.ResourceCustomFieldsViewQuery.ViewName, tableNamesMap, null, _context.EncodedClaims, _context.ResId, _context.Dal);
			queryState.PermUid = PSSecurityCategoryPermission.AssignResource;
			queryState.Factory.AddQueryTemplate(FilterDal.ResourcesViewQuery.CreateInstance(store, _context.Dal));
			queryState.Factory.AddQueryTemplate(FilterDal.ResourceCustomFieldsViewQuery.CreateInstance(store, _context.Dal));
			FilterDal filterDal = new FilterDal(_context.Dal, store);
			filterDal.FillDataSet(queryState);
		}
		catch (ArgumentException ex)
		{
			_context.Error.AddGeneralErrorTag(959788905u, ULSCat.msoulscat_PS_ProjectResource, ex.Message, PSErrorID.ResourceFilterInvalid);
			return null;
		}
		if (maxNumResources != -1 && resourceDataSet.Tables["Resources"].Rows.Count > maxNumResources)
		{
			_context.Error.AddGeneralErrorTag(959788906u, ULSCat.msoulscat_PS_ProjectResource, string.Empty, PSErrorID.ResourceTooManyResourcesReturned, resourceDataSet.Tables["Resources"].Rows.Count.ToString());
			return null;
		}
		FixTeamBuilderFields(filter, resourceDataSet);
		if (!string.IsNullOrEmpty(projTeam))
		{
			ProjectTeamDataSet projectTeamDataSet = new ProjectTeamDataSet();
			projectTeamDataSet.ProjectTeam.ReadXml(new StringReader(projTeam));
			projectTeamDataSet.AcceptChanges();
			foreach (ProjectTeamDataSet.ProjectTeamRow item in projectTeamDataSet.ProjectTeam)
			{
				if (item.IsNEW_RES_UIDNull())
				{
					try
					{
						resourceDataSet.Resources.FindByRES_UID(item.RES_UID)["TReadOnly"] = true;
					}
					catch
					{
					}
				}
				else
				{
					try
					{
						resourceDataSet.Resources.FindByRES_UID(item.NEW_RES_UID)["TReadOnly"] = true;
					}
					catch
					{
					}
				}
			}
		}
		DalDataAccess svrDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		Microsoft.Office.Project.SvrDataEdit.SvrDataEdit svrDataEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(svrDataAccess);
		resourceDataSet.Resources.Columns.Add("Availability", typeof(double));
		if (getAvailability && startDate != DateTime.MinValue && endDate != DateTime.MinValue && resourceDataSet.Resources != null && resourceDataSet.Resources.Columns["RES_UID"] != null && resourceDataSet.Resources.Count > 0)
		{
			Guid[] array = new Guid[resourceDataSet.Resources.Count];
			for (int i = 0; i < resourceDataSet.Resources.Count; i++)
			{
				ref Guid reference = ref array[i];
				reference = (Guid)resourceDataSet.Resources[i]["RES_UID"];
			}
			double[] availabilityForResources = svrDataEdit.GetAvailabilityForResources(array, startDate, endDate, includeProposedBookings);
			if (availabilityForResources != null && availabilityForResources.Length == resourceDataSet.Resources.Count)
			{
				for (int j = 0; j < resourceDataSet.Resources.Count; j++)
				{
					ResourceDataSet.ResourcesRow resourcesRow = resourceDataSet.Resources[j];
					if (availabilityForResources[j] > 0.0)
					{
						resourcesRow["Availability"] = availabilityForResources[j];
					}
					else
					{
						resourcesRow["Availability"] = 0.0;
					}
				}
			}
		}
		return resourceDataSet;
	}

	private DataSet GetMatchingResourcesData(string[] resNames, Guid[] resGuids)
	{
		_context.Error.SendTraceTag(946106222u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Calling GetMatchingResourcesData. resNames = '{0}' and resGuids ='{1}'", new object[2]
		{
			PIIUtility.FormatForPIIScrub(PSDBUtility.EnumerableToString(resNames)),
			PSDBUtility.EnumerableToString(resGuids)
		}));
		if ((resNames == null || 0 >= resNames.Length) && (resGuids == null || 0 >= resGuids.Length))
		{
			return new DataSet();
		}
		if (resNames != null && 0 < resNames.Length && resGuids != null && 0 < resGuids.Length)
		{
			throw new ArgumentException("Must specify either names or uids, but not both");
		}
		bool flag = false;
		DataSet dataSet = null;
		try
		{
			if (resNames != null && 0 < resNames.Length)
			{
				flag = true;
				dataSet = _context.Dal.Resource.GetMatchingEnterpriseResourcesNamed(resNames);
			}
			else
			{
				flag = false;
				dataSet = _context.Dal.Resource.GetMatchingEnterpriseResourcesWithUids(resGuids);
			}
			string text = string.Concat((from dr in dataSet.Tables[0].AsEnumerable()
				select string.Concat(dr["RES_UID"], ", ", PIIUtility.FormatForPIIScrub(dr["RES_NAME"]), ";")).ToArray());
			_context.Error.SendTraceTag(1954898u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData. Retrieved the resources from database. inputNames={0} ds={1}", PIIUtility.FormatForPIIScrub(flag), text);
			ISet<Guid> set = (from dr in dataSet.Tables[0].Rows.OfType<DataRow>()
				select (dr["RES_UID"] != null && dr["RES_UID"] != DBNull.Value && (bool)dr["RES_EXISTS"]) ? ((Guid)dr["RES_UID"]) : Guid.Empty).ToSet();
			_context.Error.SendTraceTag(1954899u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData. Got the resGuidsSet : {0}", PSDBUtility.EnumerableToString(set));
			DataSet dataSet2 = _context.Dal.Security.ReadGrantedCategoryPermissionsForUserOnObjects(_context.EncodedClaims, _context.ResId, PSSecurityObjectType.Resource, set);
			_context.Error.SendTraceTag(1954900u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData Retrieved the category permissions for requested resources");
			dataSet.DataSetName = "ResourceDataSet";
			DataTable dataTable = dataSet.Tables[0];
			dataTable.TableName = "Resources";
			dataTable.Columns.Add("RES_CAN_READ", typeof(bool));
			dataTable.Columns.Add("RES_CAN_EDIT", typeof(bool));
			dataTable.Columns.Add("RES_CAN_ASSIGN", typeof(bool));
			if (!Engagement.IsResourceEngagementsFeatureEnabled(_context))
			{
				dataTable.Columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			}
			Dictionary<Guid, HashSet<Guid>> dictionary = (from dr in dataSet2.Tables[0].Rows.OfType<DataRow>()
				group dr by dr.Field<Guid>("OBJ_UID")).ToDictionary((IGrouping<Guid, DataRow> grp) => grp.Key, (IGrouping<Guid, DataRow> grp) => new HashSet<Guid>(grp.Select((DataRow dr) => dr.Field<Guid>("WSEC_FEA_ACT_UID"))));
			_context.Error.SendTraceTag(1954901u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData created the permDictionary");
			foreach (DataRow row in dataTable.Rows)
			{
				if (row["RES_UID"] != DBNull.Value && dictionary.ContainsKey((Guid)row["RES_UID"]))
				{
					HashSet<Guid> hashSet = dictionary[(Guid)row["RES_UID"]];
					row["RES_CAN_READ"] = hashSet.Contains(PSSecurityCategoryPermission.ViewEnterpriseResourceData);
					row["RES_CAN_EDIT"] = hashSet.Contains(PSSecurityCategoryPermission.EditEnterpriseResourceData);
					row["RES_CAN_ASSIGN"] = hashSet.Contains(PSSecurityCategoryPermission.AssignResource);
					_context.Error.SendTraceTag(1954902u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData found the resource {0} in the perm dictionary, permissions: read: {1}, edit: {2}, assign: {3}", row["RES_UID"], row["RES_CAN_READ"], row["RES_CAN_EDIT"], row["RES_CAN_ASSIGN"]);
				}
				else
				{
					row["RES_CAN_READ"] = false;
					row["RES_CAN_EDIT"] = false;
					row["RES_CAN_ASSIGN"] = false;
					_context.Error.SendTraceTag(1954903u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData did not find the resource {0} in the perm dictionary", row["RES_UID"]);
				}
			}
			dataTable.Columns.Add("RES_IS_ACTIVE", typeof(bool));
			dataTable.Columns.Add("RES_IS_WORK", typeof(bool));
			dataTable.Columns.Add("ResourceIsGeneric", typeof(bool));
			dataTable.Columns.Add("RES_IS_COST", typeof(bool));
			dataTable.Columns.Add("ResourceIsBudget", typeof(bool));
			dataTable.Columns.Add("RES_STATUS", typeof(int));
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (row2["RES_CAN_READ"] == null || DBNull.Value == row2["RES_CAN_READ"])
				{
					continue;
				}
				if ((bool)row2["RES_CAN_READ"])
				{
					row2["RES_STATUS"] = PSErrorID.NoError;
					_context.Error.SendTraceTag(1954904u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData: Success! Can read dr for resource {0}", row2["RES_UID"]);
					if (row2["RES_TYPE"] != null && DBNull.Value != row2["RES_TYPE"])
					{
						short num = (short)row2["RES_TYPE"];
						row2["RES_IS_ACTIVE"] = !IsInactivated(num);
						row2["RES_IS_WORK"] = IsWorkResource(num);
						row2["ResourceIsGeneric"] = IsGenericResource(num);
						row2["RES_IS_COST"] = IsCostResource(num);
						row2["ResourceIsBudget"] = IsBudgetResource(num);
						_context.Error.SendTraceTag(1954905u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData: Filled in rest of dr fields. res_uid: {0} res_is_active: {1} res_is_work: {2} resourceisgeneric: {3} res_is_cost:{4} resourceisbudget:{5} resType: {6}", row2["RES_UID"], row2["RES_IS_ACTIVE"], row2["RES_IS_WORK"], row2["ResourceIsGeneric"], row2["RES_IS_COST"], row2["ResourceIsBudget"], num);
					}
				}
				else
				{
					if ((bool)row2["RES_EXISTS"])
					{
						row2["RES_STATUS"] = PSErrorID.GeneralSecurityAccessDenied;
						_context.Error.SendTraceTag(1954906u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData: Failure. resource {0} access denied", row2["RES_UID"]);
					}
					else
					{
						row2["RES_STATUS"] = PSErrorID.ResourceNotFound;
						_context.Error.SendTraceTag(1954907u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "GetMatchingResourcesData: Failure. resource uid: {0} name: {1} not found", row2["RES_UID"], PIIUtility.FormatForPIIScrub(row2["RES_NAME"]));
					}
					if (flag)
					{
						row2["RES_UID"] = DBNull.Value;
					}
					else
					{
						row2["RES_NAME"] = DBNull.Value;
					}
					row2["RES_TYPE"] = DBNull.Value;
					row2["RES_BOOKING_TYPE"] = DBNull.Value;
					row2["RES_CHECKOUTBY"] = DBNull.Value;
					row2["RES_CHECKOUTDATE"] = DBNull.Value;
					row2["RES_CAN_EDIT"] = DBNull.Value;
					row2["RES_CAN_ASSIGN"] = DBNull.Value;
				}
			}
			dataTable.Columns.Remove("RES_CAN_READ");
			dataTable.Columns.Remove("RES_EXISTS");
			dataTable.AcceptChanges();
		}
		catch (Exception exception)
		{
			_context.Error.SendExceptionTag(1954908u, ULSCat.msoulscat_PS_ProjectResource, exception, "GetMatchingResourcesData threw an exception!");
			throw;
		}
		_context.Error.SendTraceTag(1954909u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving GetMatchingResourcesData");
		return dataSet;
	}

	private void AddCalendarInformation(ResourceDataSet resourceDataSet)
	{
		CalendarFieldTracker calendarFieldTracker = new CalendarFieldTracker();
		calendarFieldTracker.AddAllFieldsInResourceDataSetResources();
		calendarFieldTracker.AddAllFieldsInResourceDataSetCalendarExceptions();
		AddCalendarInformation(resourceDataSet, calendarFieldTracker);
	}

	private void AddCalendarInformation(ResourceDataSet resourceDataSet, CalendarFieldTracker logicalFieldsTracker)
	{
		_context.Error.SendTraceTag(946106223u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling AddCalendarInformation");
		if (!logicalFieldsTracker.CheckForFieldInResourceDataSetResources && !logicalFieldsTracker.CheckForFieldInResourceDataSetCalendarExceptions)
		{
			return;
		}
		Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(resourceDataSet.Resources, includeFromAddedRows: true, includeFromModifiedRows: true, includeFromDeletedRows: false, includeFromUnchangedRows: true);
		if (array == null || array.Length <= 0)
		{
			return;
		}
		using DataSet dataSet = _context.Dal.Operational.Project.ReadEnterpriseCalendars(array, isBaseCalendar: false);
		CalendarDataSetAdapter calendarDataSetAdapter = new CalendarDataSetAdapter(resourceDataSet);
		if (logicalFieldsTracker.CheckForFieldInResourceDataSetCalendarExceptions)
		{
			logicalFieldsTracker.AddField(CalendarFields.CalendarExceptionsRES_UID);
		}
		calendarDataSetAdapter.SetTracker(logicalFieldsTracker);
		AdapterUtilities.ConvertPhysicalToLogicalDataSet(new PhysicalCalendarsDataTableAdapter(dataSet.Tables[0]), calendarDataSetAdapter, isBaseCalendar: false);
		if (logicalFieldsTracker.CheckForField(CalendarFields.ResourcesBaseCalendarUniqueId))
		{
			Guid[] array2 = array;
			foreach (Guid rES_UID in array2)
			{
				ResourceDataSet.ResourcesRow resourcesRow = resourceDataSet.Resources.FindByRES_UID(rES_UID);
				if (resourcesRow != null && (resourcesRow.IsBaseCalendarUniqueIdNull() || resourcesRow.BaseCalendarUniqueId == Guid.Empty))
				{
					resourcesRow.BaseCalendarUniqueId = AdapterUtilities.StandardCalendarGuid;
				}
			}
		}
		calendarDataSetAdapter.AcceptChanges();
	}

	private void SendNotificationsForLocalResource(Guid[] arrayRes, string deletionComment)
	{
		DataSet projectOwnersForResources = _context.Dal.Resource.GetProjectOwnersForResources(arrayRes.ToSet());
		if (projectOwnersForResources == null || projectOwnersForResources.Tables.Count <= 0 || projectOwnersForResources.Tables[0].Rows.Count <= 0)
		{
			return;
		}
		CompositeNotificationBuilder compositeNotificationBuilder = new CompositeNotificationBuilder();
		foreach (DataRow row in projectOwnersForResources.Tables[0].Rows)
		{
			EnterpriseResourceToLocalResourceNotificationComponentData notificationComponent = new EnterpriseResourceToLocalResourceNotificationComponentData(_context, null, (Guid)row["WRES_UID"], (Guid)row["PROJ_UID"], (Guid)row["RES_UID"], row["PROJ_OWNER_NAME"].ToString(), row["PROJ_NAME"].ToString(), row["RES_NAME"].ToString(), deletionComment);
			compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
		}
		Notifications notifications = new Notifications(_context);
		notifications.SendNotifications(compositeNotificationBuilder, applySubscriptionMatching: true);
	}

	private Guid[] GetActiveResources(Guid[] resGuids)
	{
		ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadMinimalDataByUIDList(PSDBUtility.GuidArrayToCommaDelimitedString(resGuids));
		ArrayList arrayList = new ArrayList();
		foreach (ResourceDataSet.ResourcesRow resource in resourceDataSet.Resources)
		{
			if (!IsInactivated(resource))
			{
				arrayList.Add(resource.RES_UID);
			}
		}
		return (Guid[])arrayList.ToArray(typeof(Guid));
	}

	internal void DeleteResourcesInternal(Guid[] arrayRes, string deletionComment, bool allowDeletionOfCurrentUser)
	{
		foreach (Guid guid in arrayRes)
		{
			_context.Error.SendTraceTag(946106224u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "In DeleteResources. RES_UID: {0}", guid);
		}
		ValidateResourcesForDelete(arrayRes, deletionComment, allowDeletionOfCurrentUser);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		List<IPreEventArgs> eventArgs;
		ResourceEventManager.StorePostMethodsToFire storePostMethodsToFire = HandlePreEventThrowing(serverEventManager, null, null, null, arrayRes, deletionComment, out eventArgs);
		if (_context.Error.HasErrors || eventArgs.Exists((IPreEventArgs parg) => parg.Cancel))
		{
			_context.Error.SendTraceTag(2154655u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Pre Event throwing has errors. Context has Errors: {0} PreEvent args CanceL:{1}", _context.Error.HasErrors, eventArgs.Exists((IPreEventArgs parg) => parg.Cancel));
			return;
		}
		Guid[] activeResources = GetActiveResources(arrayRes);
		DeactivateResourcesInternal(activeResources, validateOnly: false, notifyRds: false);
		DataSet dataSet = AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(arrayRes));
		DeleteDBWork(arrayRes, deletionComment, dataSet.Tables[0], bKeepUser: false);
		if (_context.Error.HasErrors)
		{
			_context.Dal.Resource.ActivateResources(activeResources);
		}
		else
		{
			storePostMethodsToFire.FireAllStoredPostMethods();
		}
	}

	protected void ValidateResourcesForDelete(Guid[] arrayRes, string deletionComment, bool allowDeletionOfCurrentUser)
	{
		if (arrayRes == null || arrayRes.Length == 0)
		{
			return;
		}
		if (deletionComment == null)
		{
			deletionComment = string.Empty;
		}
		if (!Validate.CheckName(deletionComment))
		{
			_context.Error.AddGeneralErrorTag(892758073u, ULSCat.msoulscat_PS_ProjectResource, "deletionComment", PSErrorID.GeneralInvalidColumnValue);
		}
		if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.CleanupProjectServerDatabase))
		{
			_context.Error.AddGeneralErrorTag(892758113u, ULSCat.msoulscat_PS_ProjectResource, "CleanupProjectServerDatabase", PSErrorID.GeneralSecurityAccessDenied);
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		if (!allowDeletionOfCurrentUser)
		{
			foreach (Guid guid in arrayRes)
			{
				if (guid == _context.ResId)
				{
					_context.Error.AddArrayItemErrorTag(892758114u, ULSCat.msoulscat_PS_ProjectResource, guid, "arrayRes", PSErrorID.ResourceCannotDeleteCallingUserAccount);
				}
			}
		}
		VerifyCheckedOutResources(arrayRes);
		string resUids = PSDBUtility.GuidArrayToCommaDelimitedString(arrayRes);
		DataSet dataSet = _context.Dal.Resource.ReturnAllItemsCheckedOutToUsers(resUids);
		if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				_context.Error.AddRowErrorTag(946106225u, ULSCat.msoulscat_PS_ProjectResource, row, PSErrorID.ResourceUserHasItemCheckedOutToItStill, row["RES_NAME"].ToString(), (Guid)row["CHECKOUTBY"], row["Type"].ToString(), row["ITEM_UID"].ToString());
			}
		}
		dataSet = _context.Dal.Resource.GetResourceDeletionConstraints(arrayRes.ToSet());
		if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
		{
			return;
		}
		foreach (DataRow row2 in dataSet.Tables[0].Rows)
		{
			switch ((Microsoft.Office.Project.Server.Library.Resource.DeletionConstratints)row2["Type"])
			{
			case Microsoft.Office.Project.Server.Library.Resource.DeletionConstratints.IsProjectOwner:
				_context.Error.AddRowErrorTag(943156839u, ULSCat.msoulscat_PS_ProjectResource, row2, PSErrorID.ResourceIsProjectOwner, row2["RES_NAME"].ToString(), (Guid)row2["RES_UID"], row2["ITEM_UID"].ToString(), row2["ItemName"].ToString());
				break;
			case Microsoft.Office.Project.Server.Library.Resource.DeletionConstratints.IsTimesheetManager:
				_context.Error.AddRowErrorTag(943156840u, ULSCat.msoulscat_PS_ProjectResource, row2, PSErrorID.ResourceIsTimesheetManager, row2["RES_NAME"].ToString(), (Guid)row2["RES_UID"], row2["ITEM_UID"].ToString(), row2["ItemName"].ToString());
				break;
			case Microsoft.Office.Project.Server.Library.Resource.DeletionConstratints.IsInTimesheetManagersList:
				_context.Error.AddRowErrorTag(7689164u, ULSCat.msoulscat_PS_ProjectResource, row2, PSErrorID.ResourceIsInTimesheetManagersList, row2["RES_NAME"].ToString());
				break;
			case Microsoft.Office.Project.Server.Library.Resource.DeletionConstratints.IsAssignmentOwner:
				_context.Error.AddRowErrorTag(943156841u, ULSCat.msoulscat_PS_ProjectResource, row2, PSErrorID.ResourceIsAssignmentOwner, row2["RES_NAME"].ToString(), (Guid)row2["RES_UID"], row2["ITEM_UID"].ToString(), row2["ItemName"].ToString());
				break;
			case Microsoft.Office.Project.Server.Library.Resource.DeletionConstratints.IsDefaultAssignmentOwner:
				_context.Error.AddRowErrorTag(943156842u, ULSCat.msoulscat_PS_ProjectResource, row2, PSErrorID.ResourceIsDefaultAssignmentOwner, row2["RES_NAME"].ToString(), (Guid)row2["RES_UID"], row2["ITEM_UID"].ToString(), row2["ItemName"].ToString());
				break;
			case Microsoft.Office.Project.Server.Library.Resource.DeletionConstratints.IsUsedInResourcePlan:
				_context.Error.AddRowErrorTag(943156843u, ULSCat.msoulscat_PS_ProjectResource, row2, PSErrorID.ResourceIsUsedInResourcePlan, row2["RES_NAME"].ToString(), (Guid)row2["RES_UID"], row2["ITEM_UID"].ToString(), row2["ItemName"].ToString());
				break;
			case Microsoft.Office.Project.Server.Library.Resource.DeletionConstratints.IsWorkflowAdmin:
				_context.Error.AddRowErrorTag(1701671225u, ULSCat.msoulscat_PS_ProjectResource, row2, PSErrorID.ResourceCannotDeleteWorkflowProxyUser, row2["RES_NAME"]);
				break;
			default:
				_context.Error.AddRowErrorTag(943156844u, ULSCat.msoulscat_PS_ProjectResource, row2, PSErrorID.ResourceCannotDeleteEnterpriseResource, row2["RES_NAME"].ToString(), (Guid)row2["RES_UID"], row2["ITEM_UID"].ToString(), row2["ItemName"].ToString());
				break;
			}
		}
	}

	protected void DeleteDBWork(Guid[] arrayRes, string deletionComment, DataTable dtRevisionCounter, bool bKeepUser)
	{
		if (_context.Error.HasErrors || arrayRes == null || arrayRes.Length == 0)
		{
			return;
		}
		if (deletionComment == null)
		{
			deletionComment = string.Empty;
		}
		int ordinal = dtRevisionCounter.Columns["REV_NEXT_SEED"].Ordinal;
		bool flag = false;
		bool keepResourceUid = EngagementsRemoveResUidForeignKeyDatabaseUpgrade.IsInstalled(_context.Dal) && !KillSwitch.EngagementsKeepDeletedResourceUidKillSwitch_IsActivated;
		_context.Dal.Transact(delegate
		{
			ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Updating Deleting Engagements");
			HashSet<Guid> hashSet = arrayRes.ToSet();
			_context.Dal.Engagement.DeleteEngagementsForResources(sqlBatchRequest, hashSet);
			if (keepResourceUid)
			{
				_context.Dal.Engagement.ReplaceEngagementResources(sqlBatchRequest, hashSet, _context.ResId);
			}
			else
			{
				_context.Dal.Engagement.ReplaceEngagementResources_Obsolete(sqlBatchRequest, hashSet, _context.ResId);
			}
			sqlBatchRequest.ProcessRequests();
		}, delegate
		{
			_context.Error.SendTraceTag(7619934u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "Failed while deleting engagement or replacing resources on engagements during resource deletion. Deleting resources: {0}", string.Join(",", arrayRes));
		});
		List<ResourceDeletionInfo> usersToDelete = new List<ResourceDeletionInfo>();
		Guid[] array = arrayRes;
		foreach (Guid guid in array)
		{
			ResourceDeletionInfo resourceDeletionInfo = new ResourceDeletionInfo();
			resourceDeletionInfo.RES_UID = guid;
			DataRow dataRow = dtRevisionCounter.Rows.Find(guid);
			if (dataRow != null)
			{
				resourceDeletionInfo.DELETED_REV_COUNTER = (int)dataRow[ordinal];
			}
			usersToDelete.Add(resourceDeletionInfo);
		}
		PSPermissionSynchronizerWithUserFilterScope.AssertIsWithinScope();
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)230, (ProjectEntity)17, (ProjectAction)9);
		_context.Dal.RetryableTransact(delegate
		{
			_context.Dal.Operational.Admin.RemoveAllResourceSecurityData(new HashSet<Guid>(arrayRes));
			_context.Dal.Resource.DeleteResources_Published(usersToDelete, !bKeepUser);
		});
		flag = true;
		SendNotificationsForLocalResource(arrayRes, deletionComment);
		if (!flag)
		{
			return;
		}
		using (BatchQueueNotification.GetInstance(_context))
		{
			Guid[] array2 = arrayRes;
			foreach (Guid resourceUID in array2)
			{
				QueueSystem.SendReportingResourceChanged(_context, resourceUID, ReportingResourceChangeType.All, ReportingChangeType.Delete);
			}
		}
	}

	private static void MarkColumnsToKeep(DataTable table, FieldTracker fieldTracker)
	{
		for (int i = 0; i < table.Columns.Count; i++)
		{
			DataColumn dataColumn = table.Columns[i];
			if (fieldTracker.CheckForField(table.TableName, dataColumn.ColumnName))
			{
				dataColumn.ExtendedProperties.Add("Keep", true);
			}
		}
	}

	private static int GetActiveResource(int resType)
	{
		int num = resType;
		if (IsInactivated(resType))
		{
			num -= 100;
		}
		return num;
	}

	internal string SanitizeDisplayName(string displayName)
	{
		char? aDSyncReplacementCharacter = _context.Dal.Operational.Admin.ADSyncReplacementCharacter;
		string newValue = (((int?)aDSyncReplacementCharacter).HasValue ? aDSyncReplacementCharacter.ToString() : string.Empty);
		displayName = displayName.Replace(_context.Dal.Operational.Admin.SeparatorCharacter.ToString(), newValue).Replace(_context.Dal.Operational.Admin.SeparatorCharacter, '.').Trim();
		return Microsoft.Office.Project.Server.Library.Resource.ReplaceInvalidCharacters(displayName);
	}

	protected static bool IsInactivated(ResourceDataSet.ResourcesRow row)
	{
		return row.RES_TYPE >= 100;
	}

	public static bool IsInactivated(int resType)
	{
		return resType >= 100;
	}

	internal static bool IsMaterialResource(int resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.MaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
			return true;
		default:
			return false;
		}
	}

	protected static bool IsMaterialResource(ResourceDataSet.ResourcesRow row)
	{
		return IsMaterialResource((int)row["RES_TYPE", (row.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current]);
	}

	public static bool IsPureUser(int resType)
	{
		resType = GetActiveResource(resType);
		if (resType == 1)
		{
			return true;
		}
		return false;
	}

	internal static bool IsWorkResource(int resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.CAN_LOG_IN_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsCostResource(int resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.CostResources:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericCostResources:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsGenericResource(int resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.CAN_LOG_IN_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericCostResources:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsBudgetResource(int resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
			return true;
		default:
			return false;
		}
	}

	private void ValidateWorkflowAdminUid(ResourceAuthorizationDataSet ds)
	{
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
		if (readOnlySettings.IsNull("WADMIN_WORKFLOW_PROXY_UID"))
		{
			return;
		}
		Guid value = readOnlySettings.GetValue<Guid>("WADMIN_WORKFLOW_PROXY_UID");
		foreach (ResourceAuthorizationDataSet.ResourcesRow resource in ds.Resources)
		{
			if (resource.RES_UID == value && resource.RowState == DataRowState.Deleted)
			{
				_context.Error.AddRowErrorTag(880239981u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceCannotDeleteWorkflowProxyUser, value);
				break;
			}
		}
	}

	private bool ValidateAllHumanResources(Guid[] resUids)
	{
		foreach (Guid resUid in resUids)
		{
			if (!_context.Dal.Resource.IsHumanResource(resUid, includeInactive: true))
			{
				_context.Error.AddGeneralErrorTag(926364519u, ULSCat.msoulscat_PS_ProjectResource, "", PSErrorID.ResourceAuthorizationValidOnlyOnWorkResources);
			}
		}
		if (_context.Error.HasErrors)
		{
			return false;
		}
		return true;
	}

	private bool ValidateAllHumanResources(ResourceAuthorizationDataSet ds)
	{
		foreach (ResourceAuthorizationDataSet.ResourcesRow resource in ds.Resources)
		{
			if (!_context.Dal.Resource.IsHumanResource(resource.RES_UID, includeInactive: true))
			{
				_context.Error.AddRowErrorTag(926364520u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceAuthorizationValidOnlyOnWorkResources);
			}
		}
		if (_context.Error.HasErrors)
		{
			return false;
		}
		return true;
	}

	private void ValidateAccountUnique(ResourceAuthorizationDataSet ds)
	{
		Hashtable hashtable = new Hashtable();
		string empty = string.Empty;
		if (!ds.Resources.HasColumn("WRES_CLAIMS_ACCOUNT"))
		{
			ds.Resources.Columns.Add("WRES_CLAIMS_ACCOUNT", typeof(string));
		}
		foreach (ResourceAuthorizationDataSet.ResourcesRow resource in ds.Resources)
		{
			string value = resource["WRES_CLAIMS_ACCOUNT"] as string;
			if (string.IsNullOrEmpty(value))
			{
				resource["WRES_CLAIMS_ACCOUNT"] = ClaimsHelper.ConvertAccountFormat(resource.WRES_ACCOUNT);
			}
			empty = (resource["WRES_CLAIMS_ACCOUNT"] as string).ToLower(CultureInfo.InvariantCulture);
			if (hashtable.ContainsKey(empty) || !_context.Dal.Operational.Resource.IsAccountUnique(empty, resource.RES_UID))
			{
				_context.Error.AddRowErrorTag(880424505u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceNTAccountAlreadyInUse, resource.WRES_ACCOUNT);
			}
			else
			{
				hashtable.Add(empty, resource.RES_UID);
			}
		}
	}

	private void ValidateAdGuidUnique(ResourceAuthorizationDataSet ds)
	{
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		foreach (ResourceAuthorizationDataSet.ResourcesRow resource in ds.Resources)
		{
			if (!resource.IsWRES_AD_GUIDNull())
			{
				if (dictionary.ContainsKey(resource.WRES_AD_GUID) || !_context.Dal.Operational.Resource.IsAdGuidUnique(resource.WRES_AD_GUID, resource.RES_UID))
				{
					_context.Error.AddRowErrorTag(913780785u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceAdGuidAlreadyInUse);
				}
				else
				{
					dictionary.Add(resource.WRES_AD_GUID, resource.RES_UID);
				}
			}
		}
	}

	private static DateTime AvailFrom(object row, DataRowVersion drv, DataColumn availFrom)
	{
		ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilitiesRow = (ResourceDataSet.ResourceAvailabilitiesRow)row;
		if (!resourceAvailabilitiesRow.IsNull(availFrom, drv))
		{
			return (DateTime)resourceAvailabilitiesRow[availFrom, drv];
		}
		return MinimumDate;
	}

	private static DateTime AvailTo(object row, DataRowVersion drv, DataColumn availTo)
	{
		ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilitiesRow = (ResourceDataSet.ResourceAvailabilitiesRow)row;
		if (!resourceAvailabilitiesRow.IsNull(availTo, drv))
		{
			return ((DateTime)resourceAvailabilitiesRow[availTo, drv]).AddDays(1.0);
		}
		return MaximumDate;
	}

	private bool CheckAvailSegValidity(object row, DataRowVersion drv, DataColumn availFrom, DataColumn availTo)
	{
		bool result = true;
		ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilitiesRow = (ResourceDataSet.ResourceAvailabilitiesRow)row;
		DateTime dateTime = AvailFrom(resourceAvailabilitiesRow, drv, availFrom);
		DateTime dateTime2 = AvailTo(resourceAvailabilitiesRow, drv, availTo);
		if (dateTime > dateTime2)
		{
			_context.Error.AddRowErrorTag(880424545u, ULSCat.msoulscat_PS_ProjectResource, resourceAvailabilitiesRow, PSErrorID.ResourceAvailFromAvailToOverlap);
			result = false;
		}
		if (!Validate.CheckUnits((decimal)(double)resourceAvailabilitiesRow["RES_AVAIL_UNITS", drv]))
		{
			_context.Error.AddRowErrorTag(946106226u, ULSCat.msoulscat_PS_ProjectResource, resourceAvailabilitiesRow, PSErrorID.GeneralUnitsInvalid, "RES_AVAIL_UNITS");
			result = false;
		}
		if (dateTime != MinimumDate && !Validate.CheckDateNoTime(dateTime))
		{
			_context.Error.AddRowErrorTag(880424547u, ULSCat.msoulscat_PS_ProjectResource, resourceAvailabilitiesRow, PSErrorID.GeneralInvalidColumnValue, "RES_AVAIL_FROM");
			result = false;
		}
		if (dateTime2 != MaximumDate && !Validate.CheckDateNoTime(dateTime2))
		{
			_context.Error.AddRowErrorTag(880424548u, ULSCat.msoulscat_PS_ProjectResource, resourceAvailabilitiesRow, PSErrorID.GeneralInvalidColumnValue, "RES_AVAIL_TO");
			result = false;
		}
		return result;
	}

	public void CheckOverlapWithout(ArrayList alRows, DataRowVersion drv, DataColumn availFrom, DataColumn availTo)
	{
		for (int i = 1; i < alRows.Count; i++)
		{
			if (AvailTo(alRows[i - 1], drv, availTo) > AvailFrom(alRows[i], drv, availFrom))
			{
				_context.Error.AddRowErrorTag(880424549u, ULSCat.msoulscat_PS_ProjectResource, (DataRow)alRows[i - 1], PSErrorID.ResourceAvailabilityDateRangesOverlap);
				_context.Error.AddRowErrorTag(880424550u, ULSCat.msoulscat_PS_ProjectResource, (DataRow)alRows[i], PSErrorID.ResourceAvailabilityDateRangesOverlap);
			}
		}
	}

	public void SetContourValue(ResourceDataSet.ResourcesRow res, CturUnits contour, ArrayList al, int idx, bool deleting, DataColumn availFrom, DataColumn availTo)
	{
		ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilitiesRow = (ResourceDataSet.ResourceAvailabilitiesRow)al[idx];
		DataRowVersion drv = (deleting ? DataRowVersion.Original : DataRowVersion.Current);
		double units = (deleting ? 0.0 : (10000.0 * resourceAvailabilitiesRow.RES_AVAIL_UNITS / 100.0));
		DateTime dtFrom = AvailFrom(al[idx], drv, availFrom);
		DateTime dtTo = AvailTo(al[idx], drv, availTo);
		SetContourValue(res, contour, dtFrom, dtTo, units);
	}

	public void SetContourValue(ResourceDataSet.ResourcesRow res, CturUnits contour, DateTime dtFrom, DateTime dtTo, double units)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (units > 600000000000.0)
		{
			_context.Error.AddRowErrorTag(929576564u, ULSCat.msoulscat_PS_ProjectResource, res, PSErrorID.GeneralUnitsInvalid);
			return;
		}
		RelTime timeStart = DateTimeToRelTime(dtFrom);
		RelTime timeEnd = DateTimeToRelTime(dtTo);
		contour.SetValueBetween(timeStart, timeEnd, units);
	}

	public void MergeAvailabilityTableChangesIntoBlob(ref ByteArray ba, IList dataRows, ResourceDataSet rds, bool hasNewHireDate, bool hasNewTerminationDate, ResourceDataSet.ResourcesRow res, DataSet independentHireDateMods, DataSet independentTerminationDateMods, Guid resUid)
	{
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		_context.Error.SendTraceTag(946106227u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling MergeAvailabilityTableChangesIntoBlob");
		DateTime dateTime = ((hasNewHireDate && !res.IsRES_HIRE_DATENull()) ? res.RES_HIRE_DATE : DateTime.MinValue);
		DateTime dateTime2 = ((hasNewTerminationDate && !res.IsRES_TERMINATION_DATENull()) ? res.RES_TERMINATION_DATE : DateTime.MaxValue);
		DataColumn rES_AVAIL_FROMColumn = rds.ResourceAvailabilities.RES_AVAIL_FROMColumn;
		DataColumn rES_AVAIL_TOColumn = rds.ResourceAvailabilities.RES_AVAIL_TOColumn;
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < dataRows.Count; i++)
		{
			ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilitiesRow = (ResourceDataSet.ResourceAvailabilitiesRow)dataRows[i];
			switch (resourceAvailabilitiesRow.RowState)
			{
			case DataRowState.Added:
				arrayList2.Add(resourceAvailabilitiesRow);
				CheckAvailSegValidity(resourceAvailabilitiesRow, DataRowVersion.Current, rES_AVAIL_FROMColumn, rES_AVAIL_TOColumn);
				break;
			case DataRowState.Deleted:
				arrayList.Add(resourceAvailabilitiesRow);
				CheckAvailSegValidity(resourceAvailabilitiesRow, DataRowVersion.Original, rES_AVAIL_FROMColumn, rES_AVAIL_TOColumn);
				break;
			case DataRowState.Modified:
				arrayList2.Add(resourceAvailabilitiesRow);
				CheckAvailSegValidity(resourceAvailabilitiesRow, DataRowVersion.Current, rES_AVAIL_FROMColumn, rES_AVAIL_TOColumn);
				if (AvailFrom(resourceAvailabilitiesRow, DataRowVersion.Current, rES_AVAIL_FROMColumn) != AvailFrom(resourceAvailabilitiesRow, DataRowVersion.Original, rES_AVAIL_FROMColumn) || AvailTo(resourceAvailabilitiesRow, DataRowVersion.Current, rES_AVAIL_TOColumn) != AvailTo(resourceAvailabilitiesRow, DataRowVersion.Original, rES_AVAIL_TOColumn))
				{
					arrayList.Add(resourceAvailabilitiesRow);
					CheckAvailSegValidity(resourceAvailabilitiesRow, DataRowVersion.Original, rES_AVAIL_FROMColumn, rES_AVAIL_TOColumn);
				}
				break;
			default:
				_context.Error.FailNowTag(880424551u, ULSCat.msoulscat_PS_ProjectResource);
				break;
			case DataRowState.Unchanged:
				break;
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		arrayList.Sort(new SortByAvailFromDate(DataRowVersion.Original, rES_AVAIL_FROMColumn));
		CheckOverlapWithout(arrayList, DataRowVersion.Original, rES_AVAIL_FROMColumn, rES_AVAIL_TOColumn);
		arrayList2.Sort(new SortByAvailFromDate(DataRowVersion.Current, rES_AVAIL_FROMColumn));
		CheckOverlapWithout(arrayList2, DataRowVersion.Current, rES_AVAIL_FROMColumn, rES_AVAIL_TOColumn);
		if (_context.Error.HasErrors)
		{
			return;
		}
		if (hasNewHireDate || hasNewTerminationDate)
		{
			for (int j = 0; j < arrayList2.Count; j++)
			{
				DateTime dateTime3 = AvailFrom(arrayList2[j], DataRowVersion.Current, rES_AVAIL_FROMColumn);
				DateTime dateTime4 = AvailTo(arrayList2[j], DataRowVersion.Current, rES_AVAIL_TOColumn);
				if ((hasNewHireDate && dateTime3 < dateTime && dateTime3 != MinimumDate) || (hasNewTerminationDate && dateTime2 < dateTime4.AddDays(-1.0) && dateTime4 != MaximumDate))
				{
					_context.Error.AddRowErrorTag(880424552u, ULSCat.msoulscat_PS_ProjectResource, (DataRow)arrayList2[j], PSErrorID.ResourceAvailabilityOutsideTheHireAndTerminationDateRange);
				}
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		DateTime dateTime5 = MinimumDate;
		DateTime dateTime6 = MinimumDate;
		bool[] array = new bool[arrayList.Count];
		for (int k = 0; k < arrayList.Count; k++)
		{
			DateTime dateTime7 = AvailFrom(arrayList[k], DataRowVersion.Original, rES_AVAIL_FROMColumn);
			DateTime dateTime8 = AvailTo(arrayList[k], DataRowVersion.Original, rES_AVAIL_TOColumn);
			if (dateTime5 <= dateTime7 && dateTime8 <= dateTime6)
			{
				array[k] = true;
				continue;
			}
			dateTime5 = MinimumDate;
			dateTime6 = MinimumDate;
			while (num < arrayList2.Count)
			{
				dateTime6 = AvailTo(arrayList2[num2], DataRowVersion.Current, rES_AVAIL_TOColumn);
				if (dateTime6 > dateTime7)
				{
					break;
				}
				num2 = ++num;
			}
			if (num < arrayList2.Count)
			{
				dateTime5 = AvailFrom(arrayList2[num], DataRowVersion.Current, rES_AVAIL_FROMColumn);
				while (num2 + 1 < arrayList2.Count && dateTime6 == AvailFrom(arrayList2[num2 + 1], DataRowVersion.Current, rES_AVAIL_FROMColumn))
				{
					dateTime6 = AvailTo(arrayList2[++num2], DataRowVersion.Current, rES_AVAIL_TOColumn);
				}
				array[k] = dateTime5 <= dateTime7 && dateTime8 <= dateTime6;
			}
		}
		CturUnits contour = null;
		if (ba != null)
		{
			contour = ByteArrayConvert.GetAvailabilityContour(ba);
		}
		else
		{
			CreateFlatContour(ref contour, arrayList2.Count == 0);
		}
		for (int l = 0; l < arrayList.Count; l++)
		{
			if (!array[l])
			{
				SetContourValue(res, contour, arrayList, l, deleting: true, rES_AVAIL_FROMColumn, rES_AVAIL_TOColumn);
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		for (int m = 0; m < arrayList2.Count; m++)
		{
			SetContourValue(res, contour, arrayList2, m, deleting: false, rES_AVAIL_FROMColumn, rES_AVAIL_TOColumn);
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		int n = 0;
		int num3;
		for (num3 = contour.GetSegmentCount() - 1; n <= num3 && contour.GetNthSegment(n).Value == 0.0; n++)
		{
		}
		while (n <= num3 && contour.GetNthSegment(num3).Value == 0.0)
		{
			num3--;
		}
		if (n > num3)
		{
			_context.Error.FailIfFalseTag(880424553u, ULSCat.msoulscat_PS_ProjectResource, contour.GetNthSegment(num3).Value == 0.0);
			if (hasNewHireDate && hasNewTerminationDate)
			{
				SetContourValue(res, contour, dateTime, dateTime2, 10000.0);
			}
			else if (hasNewHireDate)
			{
				SetContourValue(res, contour, dateTime, MaximumDate, 10000.0);
			}
			else if (hasNewTerminationDate)
			{
				SetContourValue(res, contour, MinimumDate, dateTime2, 10000.0);
			}
			if (!hasNewHireDate)
			{
				dateTime = DateTime.MinValue;
			}
			if (!hasNewTerminationDate)
			{
				dateTime2 = DateTime.MaxValue;
			}
		}
		else
		{
			UnitsSeg nthSegment = contour.GetNthSegment(n);
			DateTime dateTime9 = RelTimeToDateTime(contour.GetNthSegment(num3).SegStart);
			DateTime dateTime10 = RelTimeToDateTime(contour.GetNthSegment(num3).SegStart + contour.GetNthSegment(num3).Duration);
			double value = contour.GetNthSegment(num3).Value;
			if (hasNewHireDate)
			{
				DateTime dateTime11 = RelTimeToDateTime(nthSegment.SegStart);
				if (dateTime11 < dateTime && dateTime > MinimumDate)
				{
					SetContourValue(res, contour, MinimumDate, dateTime, 0.0);
				}
				else if (dateTime11 > dateTime && dateTime11 > MinimumDate)
				{
					SetContourValue(res, contour, (dateTime < MinimumDate) ? MinimumDate : dateTime, RelTimeToDateTime(nthSegment.SegStart + nthSegment.Duration), nthSegment.Value);
				}
			}
			else
			{
				dateTime = RelTimeToDateTime(nthSegment.SegStart);
				flag = (res == null || res.IsRES_HIRE_DATENull()) && dateTime == WinConst.s_contour_start_date;
			}
			if (hasNewTerminationDate)
			{
				if (dateTime2 < dateTime10 && dateTime2 < MaximumDate)
				{
					SetContourValue(res, contour, dateTime2.AddDays(1.0), MaximumDate, 0.0);
				}
				else if (dateTime2 > dateTime10 && dateTime10 < MaximumDate)
				{
					SetContourValue(res, contour, (!(dateTime9 < dateTime)) ? dateTime9 : ((dateTime > MaximumDate) ? MaximumDate : dateTime), (dateTime2 > MaximumDate) ? MaximumDate : dateTime2.AddDays(1.0), value);
				}
			}
			else
			{
				if (dateTime10 < MaximumDate)
				{
					dateTime2 = dateTime10.AddDays(-1.0);
				}
				flag2 = (res == null || res.IsRES_TERMINATION_DATENull()) && dateTime2 == WinConst.s_contour_end_date.AddDays(-1.0);
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		if (!hasNewHireDate)
		{
			DataRow dataRow = null;
			if (res == null)
			{
				dataRow = independentHireDateMods.Tables[0].NewRow();
				dataRow["RES_UID"] = resUid;
				independentHireDateMods.Tables[0].Rows.Add(dataRow);
			}
			if (dateTime > MinimumDate && !flag)
			{
				if (res == null)
				{
					dataRow["RES_HIRE_DATE"] = dateTime;
				}
				else
				{
					res["RES_HIRE_DATE"] = dateTime;
				}
			}
			else if (res != null && !res.IsRES_HIRE_DATENull())
			{
				res.SetRES_HIRE_DATENull();
			}
		}
		if (!hasNewTerminationDate)
		{
			DataRow dataRow2 = null;
			if (res == null)
			{
				dataRow2 = independentTerminationDateMods.Tables[0].NewRow();
				dataRow2["RES_UID"] = resUid;
				independentTerminationDateMods.Tables[0].Rows.Add(dataRow2);
			}
			if (dateTime2 < MaximumDate && !flag2)
			{
				if (res == null)
				{
					dataRow2["RES_TERMINATION_DATE"] = dateTime2;
				}
				else
				{
					res["RES_TERMINATION_DATE"] = dateTime2;
				}
			}
			else if (res != null && !res.IsRES_TERMINATION_DATENull())
			{
				res.SetRES_TERMINATION_DATENull();
			}
		}
		for (int num4 = 0; num4 < contour.SegmentCount; num4++)
		{
			contour.Segment(num4).Flags = (ContourSegmentFlags)255;
		}
		if (contour.SegmentCount > 1 && contour.CollapseContour() <= 0)
		{
			CreateFlatContour(ref contour, fullCapacity: false);
		}
		ba = ByteArrayConvert.ByteArray2CturUnits(contour);
		_context.Error.SendTraceTag(946106228u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving MergeAvailabilityTableChangesIntoBlob");
	}

	private static void CreateFlatContour(ref CturUnits contour, bool fullCapacity)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		contour = new CturUnits();
		contour.CreateSimpleContour(0.0, new RelTime(MaximumDate - MinimumDate));
		contour.GetNthSegment(0).Value = (fullCapacity ? 10000 : 0);
	}

	private static int RateTable(ResourceDataSet.ResourceRatesRow row)
	{
		if (row.RowState == DataRowState.Deleted)
		{
			return (int)row["RES_RATE_TABLE", DataRowVersion.Original];
		}
		return row.RES_RATE_TABLE;
	}

	public void MergeRatesTableIntoBlob(ref ByteArray ba, IList dataRows, bool isMaterialRes)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		_context.Error.SendTraceTag(946106229u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling MergeRatesTableIntoBlob");
		if (dataRows.Count == 0)
		{
			return;
		}
		uint[] ratesTablePIDs = DalDataAccess.RatesTablePIDs;
		ArrayList[] array = new ArrayList[ratesTablePIDs.Length];
		foreach (ResourceDataSet.ResourceRatesRow dataRow in dataRows)
		{
			if (RateTable(dataRow) < 0 || RateTable(dataRow) >= ratesTablePIDs.Length)
			{
				_context.Error.AddRowErrorTag(880424554u, ULSCat.msoulscat_PS_ProjectResource, dataRow, PSErrorID.GeneralInvalidColumnValue, "RES_RATE_TABLE");
				continue;
			}
			if (array[RateTable(dataRow)] == null)
			{
				array[RateTable(dataRow)] = new ArrayList();
			}
			array[RateTable(dataRow)].Add(dataRow);
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == null || array[i].Count <= 0)
			{
				continue;
			}
			CturRate cturRate = ((ba == null) ? null : ByteArrayConvert.GetCostRateTable(ba, ratesTablePIDs[i]));
			Hashtable hashtable = new Hashtable();
			if (cturRate != null)
			{
				for (int j = 0; j < cturRate.SegmentCount; j++)
				{
					RateSeg rateSeg = cturRate.Segment(j);
					hashtable.Add(rateSeg.SegStart, rateSeg);
				}
			}
			foreach (ResourceDataSet.ResourceRatesRow item in array[i])
			{
				if (item.RowState != DataRowState.Deleted && item.RowState != DataRowState.Modified)
				{
					continue;
				}
				RelTime val = (RelTime)(item.IsNull(item.Table.Columns["RES_RATE_EFFECTIVE_DATE"], DataRowVersion.Original) ? new RelTime(0) : DateTimeToRelTime((DateTime)item["RES_RATE_EFFECTIVE_DATE", DataRowVersion.Original]));
				if (hashtable[val] == null)
				{
					bool flag = true;
					if (item.RowState == DataRowState.Modified)
					{
						RelTime val2 = (RelTime)(item.IsRES_RATE_EFFECTIVE_DATENull() ? new RelTime(0) : DateTimeToRelTime(item.RES_RATE_EFFECTIVE_DATE));
						flag = val2 != val;
					}
					if (flag)
					{
						_context.Error.AddRowErrorTag(880424555u, ULSCat.msoulscat_PS_ProjectResource, item, PSErrorID.ResourceSegmentWithThisEffectiveDateDoesNotExist);
					}
				}
				else
				{
					hashtable.Remove(val);
				}
			}
			Hashtable hashtable2 = new Hashtable();
			foreach (ResourceDataSet.ResourceRatesRow item2 in array[i])
			{
				if ((item2.RowState != DataRowState.Added && item2.RowState != DataRowState.Modified) || !ValidateRateRowValues(item2))
				{
					continue;
				}
				RelTime effectiveDateAsRelTime = GetEffectiveDateAsRelTime(item2);
				if (hashtable2.ContainsKey(effectiveDateAsRelTime))
				{
					_context.Error.AddRowErrorTag(880424557u, ULSCat.msoulscat_PS_ProjectResource, item2, PSErrorID.ResourceSegmentWithThisEffectiveDateAlready);
					continue;
				}
				hashtable2.Add(effectiveDateAsRelTime, null);
				if (isMaterialRes && item2.RES_OVT_RATE > 0.0)
				{
					_context.Error.AddRowErrorTag(880424558u, ULSCat.msoulscat_PS_ProjectResource, item2, PSErrorID.ResourceMaterialResourceCannotHaveCertainFields);
				}
				RateValue value = new RateValue(item2.RES_STD_RATE, item2.RES_OVT_RATE, item2.RES_COST_PER_USE);
				if (hashtable[effectiveDateAsRelTime] != null)
				{
					((RateSeg)hashtable[effectiveDateAsRelTime]).Value = value;
				}
				else
				{
					hashtable.Add(effectiveDateAsRelTime, new RateSeg(effectiveDateAsRelTime, default(RelTime), value));
				}
			}
			if (_context.Error.HasErrors)
			{
				continue;
			}
			RateSeg[] array2 = new RateSeg[hashtable.Count];
			int num = 0;
			foreach (object value2 in hashtable.Values)
			{
				array2[num++] = (RateSeg)value2;
			}
			if (_context.Error.HasErrors)
			{
				continue;
			}
			Array.Sort(array2, new RateSegCompareOnDate());
			if (_context.Error.HasErrors)
			{
				continue;
			}
			if (array2.Length > 0)
			{
				if (array2[0].Offset != new RelTime(0))
				{
					RateSeg[] array3 = new RateSeg[array2.Length + 1];
					Array.Copy(array2, 0, array3, 1, array2.Length);
					array3[0] = new RateSeg(new RelTime(0), new RelTime(0), new RateValue(0.0, 0.0, 0.0));
					array2 = array3;
				}
				_context.Error.FailIfFalseTag(880424559u, ULSCat.msoulscat_PS_ProjectResource, array2.Length == 1 || array2[1].Offset != new RelTime(0));
				if (_context.Error.HasErrors)
				{
					continue;
				}
			}
			cturRate = new CturRate();
			for (int k = 0; k < array2.Length; k++)
			{
				cturRate.AddSegment(((k + 1 < array2.Length) ? array2[k + 1].Offset : DateTimeToRelTime(MaximumDate)) - array2[k].Offset, array2[k].Value);
			}
			ByteArrayConvert.SetCostRateTable(ref ba, cturRate, ratesTablePIDs[i]);
		}
		_context.Error.SendTraceTag(946106233u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving MergeRatesTableIntoBlob");
	}

	private bool ValidateRateRowValues(ResourceDataSet.ResourceRatesRow row)
	{
		bool result = true;
		if (!row.IsRES_RATE_EFFECTIVE_DATENull() && !Validate.CheckDate(row.RES_RATE_EFFECTIVE_DATE))
		{
			_context.Error.AddRowErrorTag(880424556u, ULSCat.msoulscat_PS_ProjectResource, row, PSErrorID.GeneralInvalidColumnValue, "RES_RATE_EFFECTIVE_DATE");
			result = false;
		}
		if (!row.IsRES_STD_RATENull() && !Validate.CheckCost((decimal)row.RES_STD_RATE))
		{
			_context.Error.AddRowErrorTag(946106230u, ULSCat.msoulscat_PS_ProjectResource, row, PSErrorID.GeneralCostInvalid, "RES_STD_RATE");
			result = false;
		}
		if (!row.IsRES_OVT_RATENull() && !Validate.CheckCost((decimal)row.RES_OVT_RATE))
		{
			_context.Error.AddRowErrorTag(946106231u, ULSCat.msoulscat_PS_ProjectResource, row, PSErrorID.GeneralCostInvalid, "RES_OVT_RATE");
			result = false;
		}
		if (!row.IsRES_COST_PER_USENull() && !Validate.CheckCost((decimal)row.RES_COST_PER_USE))
		{
			_context.Error.AddRowErrorTag(946106232u, ULSCat.msoulscat_PS_ProjectResource, row, PSErrorID.GeneralCostInvalid, "RES_COST_PER_USE");
			result = false;
		}
		return result;
	}

	private RelTime GetEffectiveDateAsRelTime(ResourceDataSet.ResourceRatesRow row)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (row.IsRES_RATE_EFFECTIVE_DATENull())
		{
			return new RelTime(0);
		}
		return DateTimeToRelTime(row.RES_RATE_EFFECTIVE_DATE);
	}

	public static DateTime RelTimeToDateTime(RelTime rt)
	{
		return MinimumDate.AddMinutes(((RelTime)(ref rt)).Minutes);
	}

	public static RelTime DateTimeToRelTime(DateTime dt)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (dt < WinConst.s_min_date.AddDays(-1.0))
		{
			return new RelTime(0);
		}
		return new RelTime(dt - MinimumDate);
	}

	private void DecodeAvailabilityBlobIntoDataTable(ResourceDataSet rds)
	{
		ResourceAvailabilityFieldTracker resourceAvailabilityFieldTracker = new ResourceAvailabilityFieldTracker();
		resourceAvailabilityFieldTracker.AddAllFieldsInResourceDataSetResourceAvailabilities();
		DecodeAvailabilityBlobIntoDataTable(rds, resourceAvailabilityFieldTracker);
	}

	private void DecodeAvailabilityBlobIntoDataTable(ResourceDataSet rds, ResourceAvailabilityFieldTracker logicalAvailabilityFieldsTracker)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		_context.Error.SendTraceTag(959788907u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling DecodeAvailabilityBlobIntoDataTable");
		if (!logicalAvailabilityFieldsTracker.CheckForFieldInResourceDataSetResourceAvailabilities)
		{
			return;
		}
		DataColumn column = rds.Resources.Columns["RES_AVAILABILITY"];
		foreach (ResourceDataSet.ResourcesRow resource in rds.Resources)
		{
			if (resource.IsNull(column))
			{
				continue;
			}
			ByteArray bytes = new ByteArray((byte[])resource[column]);
			CturUnits availabilityContour = ByteArrayConvert.GetAvailabilityContour(bytes);
			if (availabilityContour == null || availabilityContour.SegmentCount <= 0)
			{
				continue;
			}
			for (int i = 0; i < availabilityContour.GetSegmentCount(); i++)
			{
				UnitsSeg nthSegment = availabilityContour.GetNthSegment(i);
				ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilitiesRow = rds.ResourceAvailabilities.NewResourceAvailabilitiesRow();
				resourceAvailabilitiesRow.RES_UID = resource.RES_UID;
				if (logicalAvailabilityFieldsTracker.CheckForField(ResourceAvailabilityFields.ResourceAvailabilitiesRES_AVAIL_FROM))
				{
					RelTime offset = nthSegment.Offset;
					if (((RelTime)(ref offset)).IsPositive)
					{
						resourceAvailabilitiesRow.RES_AVAIL_FROM = RelTimeToDateTime(nthSegment.Offset).Date;
						if (resourceAvailabilitiesRow.RES_AVAIL_FROM < MinimumDate.Date.AddDays(1.0))
						{
							resourceAvailabilitiesRow.SetRES_AVAIL_FROMNull();
						}
					}
					else
					{
						resourceAvailabilitiesRow.SetRES_AVAIL_FROMNull();
					}
				}
				else
				{
					resourceAvailabilitiesRow.SetRES_AVAIL_FROMNull();
				}
				if (logicalAvailabilityFieldsTracker.CheckForField(ResourceAvailabilityFields.ResourceAvailabilitiesRES_AVAIL_TO))
				{
					RelTime duration = nthSegment.Duration;
					AbsDateTime val = ((RelTime)(ref duration)).ToAbsDateTime(AbsDateTime.op_Implicit(resourceAvailabilitiesRow.IsRES_AVAIL_FROMNull() ? WinConst.s_min_date.AddDays(-1.0) : resourceAvailabilitiesRow.RES_AVAIL_FROM));
					resourceAvailabilitiesRow.RES_AVAIL_TO = ((AbsDateTime)(ref val)).ToDateTime();
					if (resourceAvailabilitiesRow.RES_AVAIL_TO.Date >= MaximumDate.Date.AddDays(-1.0))
					{
						resourceAvailabilitiesRow.SetRES_AVAIL_TONull();
					}
					else
					{
						resourceAvailabilitiesRow.RES_AVAIL_TO = resourceAvailabilitiesRow.RES_AVAIL_TO.Date.AddDays(-1.0);
					}
				}
				else
				{
					resourceAvailabilitiesRow.SetRES_AVAIL_TONull();
				}
				if ((resourceAvailabilitiesRow.IsRES_AVAIL_FROMNull() || Validate.CheckDateNoTime(resourceAvailabilitiesRow.RES_AVAIL_FROM)) && (resourceAvailabilitiesRow.IsRES_AVAIL_TONull() || Validate.CheckDateNoTime(resourceAvailabilitiesRow.RES_AVAIL_TO)))
				{
					if (logicalAvailabilityFieldsTracker.CheckForField(ResourceAvailabilityFields.ResourceAvailabilitiesRES_AVAIL_UNITS))
					{
						resourceAvailabilitiesRow.RES_AVAIL_UNITS = nthSegment.Value * 100.0 / 10000.0;
					}
					rds.ResourceAvailabilities.Rows.Add(resourceAvailabilitiesRow);
				}
			}
		}
		rds.ResourceAvailabilities.AcceptChanges();
		if (!logicalAvailabilityFieldsTracker.CheckForField(ResourceAvailabilityFields.ResourceAvailabilitiesRES_AVAIL_FROM))
		{
			rds.ResourceAvailabilities.Columns.Remove("RES_AVAIL_FROM");
		}
		if (!logicalAvailabilityFieldsTracker.CheckForField(ResourceAvailabilityFields.ResourceAvailabilitiesRES_AVAIL_TO))
		{
			rds.ResourceAvailabilities.Columns.Remove("RES_AVAIL_TO");
		}
		if (!logicalAvailabilityFieldsTracker.CheckForField(ResourceAvailabilityFields.ResourceAvailabilitiesRES_AVAIL_UNITS))
		{
			rds.ResourceAvailabilities.Columns.Remove("RES_AVAIL_UNITS");
		}
		rds.Resources.Columns.Remove("RES_AVAILABILITY");
	}

	internal void DecodeRatesBlobIntoDataTable(ResourceDataSet rds)
	{
		ResourceRateFieldTracker resourceRateFieldTracker = new ResourceRateFieldTracker();
		resourceRateFieldTracker.AddAllFieldsInResourceDataSetResourceRates();
		DecodeRatesBlobIntoDataTable(rds, resourceRateFieldTracker);
	}

	private void DecodeRatesBlobIntoDataTable(ResourceDataSet rds, ResourceRateFieldTracker logicalRatesFieldsTracker)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		_context.Error.SendTraceTag(959788908u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling DecodeRatesBlobIntoDataTable");
		if (!logicalRatesFieldsTracker.CheckForFieldInResourceDataSetResourceRates)
		{
			return;
		}
		DataColumn column = rds.Resources.Columns["RES_RATES_TABLE"];
		foreach (ResourceDataSet.ResourcesRow resource in rds.Resources)
		{
			if (resource.IsNull(column))
			{
				continue;
			}
			ByteArray data = new ByteArray((byte[])resource[column]);
			uint[] ratesTablePIDs = DalDataAccess.RatesTablePIDs;
			for (int i = 0; i < ratesTablePIDs.Length; i++)
			{
				CturRate costRateTable = ByteArrayConvert.GetCostRateTable(data, ratesTablePIDs[i]);
				if (costRateTable == null)
				{
					continue;
				}
				for (int j = 0; j < costRateTable.SegmentCount; j++)
				{
					RateSeg rateSeg = costRateTable.Segment(j);
					ResourceDataSet.ResourceRatesRow resourceRatesRow = rds.ResourceRates.NewResourceRatesRow();
					resourceRatesRow.RES_UID = resource.RES_UID;
					if (logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_RATE_TABLE))
					{
						resourceRatesRow.RES_RATE_TABLE = i;
					}
					if (logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_RATE_EFFECTIVE_DATE))
					{
						RelTime offset = rateSeg.Offset;
						if (((RelTime)(ref offset)).IsPositive)
						{
							resourceRatesRow.RES_RATE_EFFECTIVE_DATE = RelTimeToDateTime(rateSeg.Offset);
						}
						else
						{
							resourceRatesRow.SetRES_RATE_EFFECTIVE_DATENull();
						}
					}
					if (logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_STD_RATE))
					{
						resourceRatesRow.RES_STD_RATE = rateSeg.rateStd;
					}
					if (logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_OVT_RATE))
					{
						resourceRatesRow.RES_OVT_RATE = rateSeg.rateOvt;
					}
					if (logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_COST_PER_USE))
					{
						resourceRatesRow.RES_COST_PER_USE = rateSeg.costPerUse;
					}
					rds.ResourceRates.Rows.Add(resourceRatesRow);
				}
			}
		}
		rds.ResourceRates.AcceptChanges();
		if (!logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_RATE_TABLE))
		{
			rds.ResourceRates.Columns.Remove("RES_RATE_TABLE");
		}
		if (!logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_RATE_EFFECTIVE_DATE))
		{
			rds.ResourceRates.Columns.Remove("RES_RATE_EFFECTIVE_DATE");
		}
		if (!logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_STD_RATE))
		{
			rds.ResourceRates.Columns.Remove("RES_STD_RATE");
		}
		if (!logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_OVT_RATE))
		{
			rds.ResourceRates.Columns.Remove("RES_OVT_RATE");
		}
		if (!logicalRatesFieldsTracker.CheckForField(ResourceRateFields.ResourceRatesRES_COST_PER_USE))
		{
			rds.ResourceRates.Columns.Remove("RES_COST_PER_USE");
		}
		rds.Resources.Columns.Remove("RES_RATES_TABLE");
	}

	public ResourceDataSet ReadUserListAll()
	{
		ResourceDataSet resourceDataSet = ReadUserListAllInternal();
		FixUpWresaccountColumnForBackCompat(resourceDataSet.Resources);
		return resourceDataSet;
	}

	internal ResourceDataSet ReadUserListAllInternal()
	{
		return _context.Dal.Resource.ReadUserList();
	}

	public ResourceDataSet ReadUserList(ResourceActiveFilter filter)
	{
		return ReadUserListInternal(filter, null);
	}

	public ResourceDataSet ReadUserListUsingCategoryPermissionCheck(ResourceActiveFilter filter, Guid[] projUids)
	{
		return ReadUserListInternal(filter, projUids);
	}

	private ResourceDataSet ReadUserListInternal(ResourceActiveFilter filter, Guid[] projUids)
	{
		_context.Error.SendTraceTag(946106418u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Calling ReadUserList with filter : {0}", new object[1] { PIIUtility.FormatForPIIScrub(filter.ToString()) }));
		if (!Enum.IsDefined(typeof(ResourceActiveFilter), filter))
		{
			_context.Error.AddGeneralErrorTag(909338996u, ULSCat.msoulscat_PS_ProjectResource, "", PSErrorID.ResourceFilterInvalid);
			return null;
		}
		if (projUids == null)
		{
			if (filter != ResourceActiveFilter.Active && !GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageUsersAndGroups) && !GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageSecurity) && !GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageActiveDirectorySettings))
			{
				_context.Error.AddGeneralErrorTag(896362350u, ULSCat.msoulscat_PS_ProjectResource, "Access Denied.", PSErrorID.GeneralSecurityAccessDenied);
				return null;
			}
		}
		else
		{
			Security security = new Security(_context);
			if (!Security.CheckSecurableObjectsAccess(projUids, security.GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ManageBasicProjectSecurity, null), _context.Error))
			{
				return null;
			}
		}
		switch (filter)
		{
		case ResourceActiveFilter.Active:
			return _context.Dal.Resource.ReadUserListActive();
		case ResourceActiveFilter.Inactive:
			return _context.Dal.Resource.ReadUserListInactive();
		case ResourceActiveFilter.All:
			return ReadUserListAll();
		default:
			_context.Error.AddGeneralErrorTag(909338997u, ULSCat.msoulscat_PS_ProjectResource, "", PSErrorID.ResourceFilterInvalid);
			return null;
		}
	}

	public Guid GetCurrentUserUid()
	{
		return _context.ResId;
	}

	public ResourceAuthorizationDataSet ReadResourceAuthorization(Guid resourceUid)
	{
		_context.Error.SendTraceTag(946106419u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling ReadResourceAuthorization for resource : {0}", resourceUid);
		ValidateAllHumanResources(new Guid[1] { resourceUid });
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.Dal.Resource.ReadUserAuthorizationWithoutLastConnectDate(resourceUid);
	}

	public ResourceDataSet ReadUserSummary(Guid resourceUid)
	{
		_context.Error.SendTraceTag(946106420u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling ReadUserSummary for resource : {0}", resourceUid);
		return _context.Dal.Resource.ReadUserSummary(resourceUid, _context.LCID);
	}

	public ResourceDataSet ReadResourceListByDepartment(Guid? departmentUid)
	{
		return _context.Dal.Operational.Resource.ReadResourceListByDepartment(departmentUid, _context.EncodedClaims, _context.ResId, PSSecurityCategoryPermission.ViewEnterpriseResourceData);
	}

	public ResourceDataSet ReadCurrentUserSummary()
	{
		return ReadUserSummary(_context.ResId);
	}

	public ResourceDataSet ReadUserSummariesFilterByNameOrEmail(string filter)
	{
		_context.Error.SendTraceTag(946106421u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Calling ReadUserSummariesFilterByNameOrEmail with filter : {0}", new object[1] { PIIUtility.FormatForPIIScrub(filter) }));
		filter = PSDBUtility.EscapeWildcardChars(filter);
		return _context.Dal.Resource.ReadUserSummariesFilterByNameOrEmail("%" + filter + "%", _context.LCID);
	}

	public ResourceDataSet ReadUserSummariesAll()
	{
		bool[] source = GetSecurityWorkerObject().CheckUserGlobalPermissions(new Guid[2]
		{
			PSSecurityGlobalPermission.ManageUsersAndGroups,
			PSSecurityGlobalPermission.ManageSecurity
		});
		if (!source.Any((bool p) => p) && !TimeSheet.CanResourceAcceptTimesheets(_context, _context.ResId))
		{
			_context.Error.AddGeneralErrorTag(2242464u, ULSCat.msoulscat_PS_ProjectResource, "Access Denied.", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		_context.Error.SendTraceTag(946106422u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling ReadUserSummariesAll");
		return _context.Dal.Resource.ReadUserSummariesAll(_context.LCID);
	}

	public ResourceDataSet ReadResource(Guid resourceUid)
	{
		_context.Error.SendTraceTag(946106423u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Calling ReadResource on : {0}", new object[1] { resourceUid }));
		ResourceDataSet resourceDataSet = null;
		if (GetSecurityWorkerObject().CheckUserResourcePermission(resourceUid, PSSecurityCategoryPermission.ViewEnterpriseResourceData) || GetSecurityWorkerObject().CheckUserResourcePermission(resourceUid, PSSecurityCategoryPermission.EditEnterpriseResourceData) || GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageUsersAndGroups) || (resourceUid == _context.ResId && TimeSheet.CanResourceAcceptTimesheets(_context, _context.ResId)))
		{
			resourceDataSet = _context.Dal.Resource.ReadResourcesWithoutFac(resourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		}
		if (resourceDataSet != null)
		{
			resourceDataSet.Resources.Columns.Add(resourceDataSet.Resources.BaseCalendarUniqueIdColumn);
			AddCalendarInformation(resourceDataSet);
			DecodeAvailabilityBlobIntoDataTable(resourceDataSet);
			DecodeRatesBlobIntoDataTable(resourceDataSet);
		}
		else
		{
			_context.Error.AddGeneralErrorTag(909338998u, ULSCat.msoulscat_PS_ProjectResource, string.Empty, PSErrorID.GeneralSecurityAccessDenied);
		}
		return resourceDataSet;
	}

	public ResourceDataSet UserGuidsToNames(params Guid[] resGuids)
	{
		return _context.Dal.Resource.UserGuidsToNames(resGuids.ToSet());
	}

	public DataSet GuidsToNames(Guid[] resGuids)
	{
		if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageUsersAndGroups) || !GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageSecurity))
		{
			foreach (Guid resourceUid in resGuids)
			{
				if (!GetSecurityWorkerObject().CheckUserResourcePermission(resourceUid, PSSecurityCategoryPermission.ViewEnterpriseResourceData))
				{
					_context.Error.AddGeneralErrorTag(959788909u, ULSCat.msoulscat_PS_ProjectResource, string.Empty, PSErrorID.GeneralSecurityAccessDenied);
					return null;
				}
			}
		}
		return GuidsToNamesInternal(resGuids);
	}

	public DataSet GuidsToNamesUsingCategoryPermissionCheck(Guid[] resGuids, Guid[] projUids)
	{
		Security security = new Security(_context);
		if (!Security.CheckSecurableObjectsAccess(projUids, security.GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ManageBasicProjectSecurity, null), _context.Error))
		{
			return null;
		}
		return GuidsToNamesInternal(resGuids);
	}

	private DataSet GuidsToNamesInternal(Guid[] resGuids)
	{
		return _context.Dal.Resource.GuidsToNames(resGuids.ToSet());
	}

	public DataSet UserNamesToGuids(string[] resNames)
	{
		return _context.Dal.Resource.UserNamesToGuids(resNames.ToSet());
	}

	public DataSet UserNamesToGuidsForTimesheet(string[] resNames, Guid tsUID)
	{
		return _context.Dal.Resource.UserNamesToGuidsForTimesheet(resNames.ToSet(), tsUID);
	}

	public ResourceDataSet GetResUidsByWresClaimsAccounts(string[] wresAccount)
	{
		return _context.Dal.Resource.GetResUidsByWresClaimsAccounts(wresAccount.ToSet());
	}

	public void UpdateResourceAndAuthorization(ResourceDataSet resources, ResourceAuthorizationDataSet users, bool validateOnly)
	{
		if (resources == null)
		{
			_context.Error.AddGeneralErrorTag(896362352u, ULSCat.msoulscat_PS_ProjectResource, "resources", PSErrorID.GeneralParameterCannotBeNull);
		}
		else if (users == null)
		{
			_context.Error.AddGeneralErrorTag(896362353u, ULSCat.msoulscat_PS_ProjectResource, "users", PSErrorID.GeneralParameterCannotBeNull);
		}
		else if (!ValidateResourceAuthorizationDataSet(users))
		{
			_context.Error.AddGeneralErrorTag(959788910u, ULSCat.msoulscat_PS_ProjectResource, "users", PSErrorID.GeneralDataTableCannotBeNull);
		}
		else if (((users.CategoryPermissions.Count <= 0 && users.GlobalPermissions.Count <= 0 && users.GroupMemberships.Count <= 0 && users.SecurityPrincipleCategoryRelations.Count <= 0) || GetSecurityWorkerObject().PerformPsiSecurityModeCheck()) && !_context.Error.HasErrors)
		{
			using (new PSPermissionSynchronizerWithUserFilterScope(_context, Admin.GetUserUidsFromResAuthDataSet(users)))
			{
				UpdateResourceAndAuthorizationInternal(resources, users, validateOnly, isUserSync: false);
			}
		}
	}

	internal void PerformMsxResourceAuthorizationValidation(ResourceAuthorizationDataSet resourceAuthorizationDataSet)
	{
		if (!DataSetHasMsxAuthorizationColumns(resourceAuthorizationDataSet))
		{
			return;
		}
		IEnumerable<ResourceAuthorizationDataSet.ResourcesRow> source = from row in resourceAuthorizationDataSet.Resources.Rows.OfType<ResourceAuthorizationDataSet.ResourcesRow>()
			where row.MsxFlagSet()
			select row;
		if (0 < source.Count())
		{
			source.ToList().ForEach(delegate(ResourceAuthorizationDataSet.ResourcesRow resourcesRow)
			{
				_context.Error.AddRowErrorTag(1667446125u, ULSCat.msoulscat_PS_ProjectResource, resourcesRow, PSErrorID.ResourceExchangeSyncFlagAndPrincipalNameMismatch, resourcesRow.RES_UID);
			});
		}
	}

	internal void PerformMsxValidations(ResourceDataSet resourceDataSet, ResourceDataSet.ResourcesDataTable resourceTableChanges, ResourceDataSet oldData)
	{
		try
		{
			if (resourceDataSet == null || resourceDataSet.Resources == null)
			{
				_context.Error.SendTraceTag(536610u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "The passed in resourceDataSet, or its resources, was null.");
				return;
			}
			if (resourceTableChanges == null)
			{
				_context.Error.SendTraceTag(536611u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "The passed in resourceTableChanges was null.");
				return;
			}
			if (oldData == null || oldData.Resources == null)
			{
				_context.Error.SendTraceTag(536640u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "The passed in oldData, or its resources, was null.");
				return;
			}
			bool hasCalOofColumn = resourceDataSet.Resources.HasColumn("RES_CAL_OOF_EXCHANGE_SYNC");
			foreach (ResourceDataSet.ResourcesRow resourceTableChange in resourceTableChanges)
			{
				ResourceDataSet.ResourcesRow resourcesRow2 = null;
				DataRowState rowState = resourceTableChange.RowState;
				if (rowState != DataRowState.Modified)
				{
					continue;
				}
				resourcesRow2 = oldData.Resources.FindByRES_UID(resourceTableChange.RES_UID);
				if (resourcesRow2 != null && (resourcesRow2.IsWRES_EMAILNull() || resourceTableChange.IsWRES_EMAILNull() || resourceTableChange.WRES_EMAIL != resourcesRow2.WRES_EMAIL) && !resourcesRow2.IsRES_EXCHANGE_EWS_URLNull() && !resourceTableChange.IsRES_EXCHANGE_EWS_URLNull() && resourceTableChange.RES_EXCHANGE_EWS_URL == resourcesRow2.RES_EXCHANGE_EWS_URL)
				{
					ResourceDataSet.ResourcesRow resourcesRow3 = resourceDataSet.Resources.FindByRES_UID(resourceTableChange.RES_UID);
					if (resourcesRow3 == null)
					{
						_context.Error.SendTraceTag(536641u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Failed to find resource {0} in the resource dataset.", resourceTableChange.RES_UID);
					}
					else
					{
						resourcesRow3.SetRES_EXCHANGE_EWS_URLNull();
					}
				}
				CheckMsxAuthModel(resourceTableChange, hasCalOofColumn);
			}
		}
		catch (NullReferenceException)
		{
		}
	}

	internal void CheckMsxAuthModel(ResourceDataSet.ResourcesRow row, bool hasCalOofColumn)
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		bool flag = !row.IsRES_IS_WINDOWS_USERNull() && row.RES_IS_WINDOWS_USER;
		if (hasCalOofColumn && !row.IsRES_CAL_OOF_EXCHANGE_SYNCNull() && row.RES_CAL_OOF_EXCHANGE_SYNC && !flag)
		{
			_context.Error.AddRowErrorTag(1647393124u, ULSCat.msoulscat_PS_ProjectResource, row, PSErrorID.ResourceInvalidAuthenticationTypeWithExchangeSync, row.RES_UID);
		}
	}

	internal void UpdateResourceAndAuthorizationInternal(ResourceDataSet resources, ResourceAuthorizationDataSet users, bool validateOnly, bool isUserSync)
	{
		_context.Error.SendTraceTag(403073u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering UpdateResourceAndAuthorizationInternal:  resource count {0}, user count {1}", resources.Resources.Count, users.Resources.Count);
		if (_context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			ConvertNewOperationsToModifyIfNeeded(resources, users, validateOnly);
			if (users.CategoryPermissions != null)
			{
				users.Tables.Remove(users.CategoryPermissions);
			}
			if (users.GlobalPermissions != null)
			{
				users.Tables.Remove(users.GlobalPermissions);
			}
			if (users.GroupMemberships != null)
			{
				users.Tables.Remove(users.GroupMemberships);
			}
			if (users.SecurityPrincipleCategoryRelations != null)
			{
				users.Tables.Remove(users.SecurityPrincipleCategoryRelations);
			}
		}
		Validation validation = new Validation(_context, ResourceDal._ResourcesUserAuthenticationTableInfo, users.Resources);
		Guid[] array = new Guid[2]
		{
			PSSecurityGlobalPermission.ManageUsersAndGroups,
			PSSecurityGlobalPermission.ManageActiveDirectorySettings
		};
		validation.ValidateChanges(array, array, array);
		IDictionary<string, SPPrincipalInfo> principalInfoByAccount = null;
		if (!isUserSync)
		{
			principalInfoByAccount = BuildIdentityClaimValidationMap(users.Resources);
			if (_context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
			{
				FillInUserFieldsFromResolvedAccounts(resources, users, principalInfoByAccount);
			}
		}
		bool flag = false;
		bool flag2 = DataSetHasMsxColumns(resources);
		ResourceDataSet.ResourcesDataTable resourceTableChanges = null;
		ResourceDataSet oldData = null;
		using ModifyResources modifyResources = new ModifyResources(_context, resources, validateOnly, !isUserSync, fromWinProj: false, isMigration: false, isPostSetup: false, isUserSync, validateUserFieldUpdates: false, enforceRequiredCustomFields: true);
		modifyResources.PrincipalInfoByAccount = principalInfoByAccount;
		try
		{
			if (modifyResources.ValidateModifications())
			{
				if (flag2)
				{
					resourceTableChanges = GetResourceMsxChanges(resources, out oldData);
					PerformMsxValidations(resources, resourceTableChanges, oldData);
				}
				PerformMsxResourceAuthorizationValidation(users);
				modifyResources.AcquireRevisionCounters();
				_context.Dal.BeginTransaction();
				modifyResources.WriteUpdatesToDB();
				SetResourceAuthorizationInternal(users, validateOnly, isMigration: false, updateRevisionCounters: false, notifyRds: false, principalInfoByAccount, isUserSync);
			}
		}
		catch
		{
			flag = true;
			throw;
		}
		finally
		{
			if (_context.Dal.IsInTransaction())
			{
				if (_context.Error.HasErrors || flag)
				{
					_context.Dal.RollbackTransaction();
				}
				else
				{
					_context.Dal.CommitTransaction();
					if (!validateOnly)
					{
						if (modifyResources.ResToModify != null && !isUserSync)
						{
							CheckInResources(modifyResources.ResToModify, force: false);
						}
						modifyResources.FireResourcePostEvents();
						modifyResources.NotifyRds();
					}
				}
			}
		}
		if (flag2 && !_context.Error.HasErrors)
		{
			UpdateResourcesMsx(resourceTableChanges, oldData);
		}
	}

	private void ConvertNewOperationsToModifyIfNeeded(ResourceDataSet resources, ResourceAuthorizationDataSet users, bool validateOnly)
	{
		List<Guid> list = new List<Guid>();
		Dictionary<Guid, ResourceDataSet.ResourcesRow> dictionary = resources.Resources.Rows.OfType<ResourceDataSet.ResourcesRow>().ToDictionary((ResourceDataSet.ResourcesRow dr) => dr.RES_UID);
		HashSet<Guid> hashSet = users.Resources.Rows.OfType<ResourceAuthorizationDataSet.ResourcesRow>().ToSet((ResourceAuthorizationDataSet.ResourcesRow dr) => dr.RES_UID);
		Dictionary<string, Guid> dictionary2 = (from dr in ReadUserListAllInternal().Resources.Rows.OfType<DataRow>()
			where GetActiveResource(dr.Field<int>("RES_TYPE")) == 1 && !string.IsNullOrEmpty(dr.Field<string>("WRES_CLAIMS_ACCOUNT"))
			select dr).ToDictionary((DataRow dr) => dr.Field<string>("WRES_CLAIMS_ACCOUNT"), (DataRow dr) => dr.Field<Guid>("RES_UID"), StringComparer.OrdinalIgnoreCase);
		foreach (ResourceAuthorizationDataSet.ResourcesRow resource in users.Resources)
		{
			if (resource.RowState != DataRowState.Added)
			{
				continue;
			}
			string key = ClaimsHelper.ConvertAccountFormat(resource.Field<string>("WRES_ACCOUNT"));
			if (dictionary2.TryGetValue(key, out var value) && !hashSet.Contains(value) && !dictionary.ContainsKey(value))
			{
				Guid rES_UID = resource.RES_UID;
				resource.RES_UID = value;
				resource.AcceptChanges();
				resource.SetModified();
				if (dictionary.TryGetValue(rES_UID, out var value2))
				{
					value2.RES_UID = value;
					value2.AcceptChanges();
					value2.SetModified();
				}
				list.Add(value);
			}
		}
		if (list.Any() && !validateOnly)
		{
			CheckOutResources(list.ToArray());
			if (_context.Error.GetAllErrors().All((PSErrorInfo er) => er.ErrId == PSErrorID.CICOAlreadyCheckedOutInSameSession || er.ErrId == PSErrorID.CICOAlreadyCheckedOutToYou))
			{
				_context.Error.ClearAllErrors();
			}
		}
	}

	public void SetResourceAuthorization(ResourceAuthorizationDataSet users)
	{
		if (users == null)
		{
			_context.Error.AddGeneralErrorTag(946106424u, ULSCat.msoulscat_PS_ProjectResource, "users", PSErrorID.GeneralParameterCannotBeNull);
		}
		else if (!ValidateResourceAuthorizationDataSet(users))
		{
			_context.Error.AddGeneralErrorTag(959788911u, ULSCat.msoulscat_PS_ProjectResource, "users", PSErrorID.GeneralDataTableCannotBeNull);
		}
		else if (GetSecurityWorkerObject().PerformPsiSecurityModeCheck())
		{
			using (new PSPermissionSynchronizerWithUserFilterScope(_context, Admin.GetUserUidsFromResAuthDataSet(users)))
			{
				SetResourceAuthorizationInternal(users, validateOnly: false, isMigration: false, updateRevisionCounters: true, notifyRds: true, null, isUserSync: false);
			}
		}
	}

	protected void SetResourceAuthorizationInternal(ResourceAuthorizationDataSet users, bool validateOnly, bool isMigration, bool updateRevisionCounters, bool notifyRds, IDictionary<string, SPPrincipalInfo> principalInfoByAccount, bool isUserSync)
	{
		for (int i = 0; i < users.Resources.Count; i++)
		{
			_context.Error.SendTraceTag(946106425u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Calling SetResourceAuthorization for user: {0}", new object[1] { users.Resources[i].RES_UID }));
		}
		bool flag = IsSecurityUpdate(users);
		_context.Error.SendTraceTag(946106465u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Performing validation");
		Validation validation = new Validation(_context, ResourceDal._ResourcesUserAuthenticationTableInfo, users.Resources);
		Guid[] array = new Guid[2]
		{
			PSSecurityGlobalPermission.ManageUsersAndGroups,
			PSSecurityGlobalPermission.ManageActiveDirectorySettings
		};
		validation.ValidateChanges(array, array, array);
		ValidateWorkflowAdminUid(users);
		if (_context.Error.HasErrors)
		{
			return;
		}
		if (!validateOnly)
		{
			ValidateAllHumanResources(users);
		}
		if (!isMigration)
		{
			ValidateAndCanonicalizeNTAccounts(users, principalInfoByAccount, isUserSync);
		}
		ValidateAccountUnique(users);
		ValidateAdGuidUnique(users);
		if (flag)
		{
			Security security = new Security(_context);
			security.ValidateResourceAuthorizationDataSet(users);
		}
		if (_context.Error.HasErrors || validateOnly)
		{
			return;
		}
		_context.Error.SendTraceTag(946106466u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Firing events and writing to db");
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		ResourceEventManager.StorePostMethodsToFire helper = new ResourceEventManager.StorePostMethodsToFire(_context, serverEventManager.Resource);
		ResourceAuthorizationPreEventArgs e = new ResourceAuthorizationPreEventArgs(users);
		serverEventManager.Resource.FireSettingAuthorization(_context, e);
		helper.AddPostMethod(ResourceEventManager.ResourcePostEventMethods.FireSetAuthorization, new ResourceAuthorizationPostEventArgs(users));
		DataSet dataSet = null;
		if (updateRevisionCounters)
		{
			dataSet = AddRevisionCounterInfoToResourceAuthorizationTables(users);
		}
		LinkedList<Guid> linkedList = new LinkedList<Guid>();
		foreach (ResourceAuthorizationDataSet.ResourcesRow row in users.Resources.Rows)
		{
			if (row.RowState == DataRowState.Deleted)
			{
				DeleteUser(row.RES_UID);
				row.AcceptChanges();
			}
			else
			{
				row.AcceptChanges();
				row.SetModified();
				linkedList.AddFirst(row.RES_UID);
			}
		}
		Guid[] array2 = new Guid[linkedList.Count];
		linkedList.CopyTo(array2, 0);
		IEnumerable<Guid> source = from resourceRow in users.Resources.Rows.OfType<ResourceAuthorizationDataSet.ResourcesRow>()
			where !resourceRow.RES_IS_WINDOWS_USER
			select resourceRow.RES_UID;
		List<Guid> list = source.ToList();
		_context.Dal.BeginTransaction();
		bool flag2 = false;
		try
		{
			if (list.Any())
			{
				_context.Dal.Operational.Statusing.DisableExchangeSyncForResources(list);
			}
			PSPermissionSynchronizerWithUserFilterScope.AssertIsWithinScope();
			_context.Dal.Operational.Resource.UpdateUserAuthorizations(users);
			if (updateRevisionCounters && dataSet != null)
			{
				RevisionCounters.PrepareToSetCurrentRevCounter(dataSet.Tables[0], "RES_CURRENT_REV_COUNTER", "RES_CURRENT_REV_RANK");
				SetCurrentResourceRevisionCounter(dataSet.Tables[0]);
			}
			_context.Dal.Operational.Security.CreateUserAuthorizations(array2.ToSet());
			if (flag)
			{
				SetUserAuthorizationDetails(users);
			}
		}
		catch
		{
			flag2 = true;
			throw;
		}
		finally
		{
			if (_context.Error.HasErrors || flag2)
			{
				_context.Dal.RollbackTransaction();
				_context.Error.AddGeneralErrorTag(946106467u, ULSCat.msoulscat_PS_ProjectResource, "SetResourceAuthorization", PSErrorID.ResourceSetResourceAuthorizationFailed, null);
			}
			else
			{
				_context.Dal.CommitTransaction();
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		if (notifyRds)
		{
			_context.Dal.AddOnCommitTransactionHandler(delegate
			{
				foreach (ResourceAuthorizationDataSet.ResourcesRow row2 in users.Resources.Rows)
				{
					QueueSystem.SendReportingResourceChanged(_context, row2.RES_UID, ReportingResourceChangeType.NonTimephasedChange, ReportingChangeType.Alter);
				}
			});
		}
		_context.Dal.AddOnCommitTransactionHandler(delegate
		{
			helper.FireAllStoredPostMethods();
		});
		_context.Error.SendTraceTag(959788912u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving SetResourceAuthorization");
	}

	private DataSet AddRevisionCounterInfoToResourceAuthorizationTables(ResourceAuthorizationDataSet rads)
	{
		int ordinal = rads.Resources.Columns["RES_UID"].Ordinal;
		Guid[] arrayGuids = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(rads.Resources, includeFromAddedRows: true, includeFromModifiedRows: true, includeFromDeletedRows: true, includeFromUnchangedRows: true);
		DataSet dataSet = AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(arrayGuids));
		DataTable dataTable = null;
		if (dataSet.Tables.Count > 0)
		{
			dataTable = dataSet.Tables[0];
			dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		}
		RevisionCounters.MergeRevisionCounterDataSet(rads.Resources, dataTable, ordinal);
		return dataSet;
	}

	private void SetUserAuthorizationDetails(ResourceAuthorizationDataSet user)
	{
		if (_context.Error.HasErrors)
		{
			return;
		}
		AdminDal admin = _context.Dal.Operational.Admin;
		HashSet<Guid> resUids = (from dr in user.Resources.Rows.OfType<ResourceAuthorizationDataSet.ResourcesRow>()
			where dr.RowState != DataRowState.Deleted
			select dr.RES_UID).ToSet();
		admin.RemoveAllResourceSecurityData(resUids);
		foreach (ResourceAuthorizationDataSet.ResourcesRow resource in user.Resources)
		{
			if (resource.RowState != DataRowState.Deleted)
			{
				Guid rES_UID = resource.RES_UID;
				Guid[] relations = PSDBUtility.ExtractArrayOfSpecificKeysFromDataRows(user.SecurityPrincipleCategoryRelations.Select("RES_UID='" + rES_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'"), "WSEC_CAT_UID");
				admin.CreateUserCategoryRelations(relations, rES_UID);
				Guid[] groups = PSDBUtility.ExtractArrayOfSpecificKeysFromDataRows(user.GroupMemberships.Select("RES_UID='" + rES_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'"), "WSEC_GRP_UID");
				admin.CreateUserGroupMemberships(groups, rES_UID);
			}
		}
		admin.CreateUserGlobalPermissions(user);
		admin.CreateUserCategoryPermissions(user);
	}

	public void DeleteUser(Guid resourceGuid)
	{
		AdminDal admin = _context.Dal.Operational.Admin;
		admin.RemoveAllResourceSecurityData(new HashSet<Guid> { resourceGuid });
	}

	internal IDictionary<string, SPPrincipalInfo> BuildIdentityClaimValidationMap(DataTable resourceTable)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		IDictionary<string, SPPrincipalInfo> result = new Dictionary<string, SPPrincipalInfo>(0);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			SPSite site = new SPSite(_context.SiteId);
			try
			{
				result = (from dr in resourceTable.Rows.OfType<DataRow>()
					select new
					{
						DataRow = dr,
						PrincipalInfo = ResolveAccount(dr, site.RootWeb)
					} into entry
					where entry.PrincipalInfo != null
					select entry).ToDictionary(entry => entry.DataRow.Field<string>("WRES_ACCOUNT"), entry => entry.PrincipalInfo);
			}
			finally
			{
				if (site != null)
				{
					((IDisposable)site).Dispose();
				}
			}
		});
		return result;
	}

	private SPPrincipalInfo ResolveAccount(DataRow resourceRow, SPWeb web)
	{
		try
		{
			return ClaimsHelper.ResolveAccount(_context.Site, web, resourceRow.Field<string>("WRES_ACCOUNT"));
		}
		catch (InvalidOperationException ex)
		{
			_context.Error.SendTraceTag(2130053u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.High, "{0}", ex);
			_context.Error.AddRowErrorTag(2130054u, ULSCat.msoulscat_PS_ProjectResource, resourceRow, PSErrorID.AdminNTAccountNotFound);
			return null;
		}
	}

	internal void FillInUserFieldsFromResolvedAccounts(ResourceDataSet resources, ResourceAuthorizationDataSet users, IDictionary<string, SPPrincipalInfo> principalInfoByAccount)
	{
		Dictionary<Guid, ResourceDataSet.ResourcesRow> dictionary = resources.Resources.OfType<ResourceDataSet.ResourcesRow>().ToDictionary((ResourceDataSet.ResourcesRow dr) => dr.RES_UID);
		foreach (ResourceAuthorizationDataSet.ResourcesRow resource in users.Resources)
		{
			if (dictionary.TryGetValue(resource.RES_UID, out var value) && principalInfoByAccount.TryGetValue(resource.WRES_ACCOUNT, out var value2))
			{
				value.RES_NAME = value2.DisplayName;
				value.RES_INITIALS = GetInitialsFromResourceName(value2.DisplayName);
				value.WRES_EMAIL = value2.Email;
				value.RES_GROUP = value2.Department;
				value.RES_PHONETICS = string.Empty;
			}
		}
	}

	private void ResourceClaimsValidate(DataRow row, IDictionary<string, SPPrincipalInfo> principalInfoByAccount, SPWeb webForAuthorizationCheck, bool isUserSync)
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		string text = row.Field<string>("WRES_ACCOUNT");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (!isUserSync)
		{
			SPPrincipalInfo value = null;
			if (principalInfoByAccount == null || !principalInfoByAccount.TryGetValue(text, out value))
			{
				value = ResolveAccount(row, webForAuthorizationCheck);
			}
			text = ((value == null) ? null : value.LoginName);
		}
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = ClaimsHelper.ConvertAccountFormat(text);
			row["WRES_ACCOUNT"] = text;
			row["WRES_CLAIMS_ACCOUNT"] = text2;
			row["RES_IS_WINDOWS_USER"] = ClaimsHelper.IsWindowsIssuedClaim(text2);
		}
	}

	private void ValidateAndCanonicalizeNTAccounts(ResourceAuthorizationDataSet users, IDictionary<string, SPPrincipalInfo> principalInfoByAccount, bool isUserSync)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		if (!users.Resources.HasColumn("WRES_CLAIMS_ACCOUNT"))
		{
			users.Resources.Columns.Add(new DataColumn("WRES_CLAIMS_ACCOUNT", typeof(string)));
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(_context.SiteId);
			try
			{
				foreach (ResourceAuthorizationDataSet.ResourcesRow row in users.Resources.Rows)
				{
					if (row.IsWRES_ACCOUNTNull() || string.IsNullOrEmpty(row.WRES_ACCOUNT))
					{
						_context.Error.AddRowErrorTag(913061739u, ULSCat.msoulscat_PS_ProjectResource, row, PSErrorID.AdminUserAccountNameNull);
					}
					else
					{
						ResourceClaimsValidate(row, principalInfoByAccount, val.RootWeb, isUserSync);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	public void ActivateResources(Guid[] resourceGuids, bool validateOnly)
	{
		using (new PSPermissionSynchronizerWithUserFilterScope(_context, validateOnly ? null : resourceGuids.ToSet()))
		{
			ActivateResourcesInternal(resourceGuids, validateOnly, notifyRds: true);
			if (!_context.Error.HasErrors && !validateOnly)
			{
				IncrementRevisionCountersForResources(resourceGuids);
			}
		}
	}

	private void IncrementRevisionCountersForResources(Guid[] resourceGuids)
	{
		DataSet dataSet = AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(resourceGuids));
		if (dataSet.Tables[0] != null)
		{
			RevisionCounters.PrepareToSetCurrentRevCounter(dataSet.Tables[0], "RES_CURRENT_REV_COUNTER", "RES_CURRENT_REV_RANK");
			SetCurrentResourceRevisionCounter(dataSet.Tables[0]);
		}
	}

	protected void ActivateResourcesInternal(Guid[] resourceGuids, bool validateOnly, bool notifyRds)
	{
		_context.Error.SendTraceTag(946106469u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Calling ActivateResources on: '{0}'", new object[1] { PSDBUtility.GuidArrayToCommaDelimitedString(resourceGuids) }));
		if (resourceGuids == null)
		{
			_context.Error.AddGeneralErrorTag(896362358u, ULSCat.msoulscat_PS_ProjectResource, "resourceGuids", PSErrorID.GeneralParameterCannotBeNull);
		}
		else
		{
			if (_context.Error.HasErrors || validateOnly)
			{
				return;
			}
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			ResourceEventManager.StorePostMethodsToFire storePostMethodsToFire = new ResourceEventManager.StorePostMethodsToFire(_context, serverEventManager.Resource);
			ResourceActivatePreEventArgs e = new ResourceActivatePreEventArgs(resourceGuids);
			serverEventManager.Resource.FireActivating(_context, e);
			if (_context.Error.HasErrors)
			{
				return;
			}
			storePostMethodsToFire.AddPostMethod(ResourceEventManager.ResourcePostEventMethods.FireActivated, new ResourceActivatePostEventArgs(resourceGuids));
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (Guid guid in resourceGuids)
			{
				if (0 < num)
				{
					stringBuilder.Append(",");
				}
				num++;
				stringBuilder.Append(guid);
			}
			_context.Dal.BeginTransaction();
			bool flag = false;
			try
			{
				PSPermissionSynchronizerWithUserFilterScope.AssertIsWithinScope();
				_context.Dal.Operational.Resource.ActivateResources(resourceGuids);
			}
			catch
			{
				flag = true;
				throw;
			}
			finally
			{
				if (_context.Error.HasErrors || flag)
				{
					_context.Dal.RollbackTransaction();
				}
				else
				{
					_context.Dal.CommitTransaction();
					if (notifyRds)
					{
						NotifyReportingAboutAccountStatusChange(resourceGuids);
					}
					storePostMethodsToFire.FireAllStoredPostMethods();
				}
			}
		}
	}

	public void DeactivateResources(Guid[] resourceGuids, bool validateOnly, bool redactRequest = false)
	{
		using (new PSPermissionSynchronizerWithUserFilterScope(_context, (validateOnly || redactRequest) ? null : resourceGuids.ToSet()))
		{
			DeactivateResourcesInternal(resourceGuids, validateOnly, !redactRequest, redactRequest);
			if (!_context.Error.HasErrors && !validateOnly)
			{
				IncrementRevisionCountersForResources(resourceGuids);
			}
		}
	}

	protected void DeactivateResourcesInternal(Guid[] resourceGuids, bool validateOnly, bool notifyRds, bool redactRequest = false)
	{
		_context.Error.SendTraceTag(946106471u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Calling DeactivateResources on: '{0}'", new object[1] { PSDBUtility.GuidArrayToCommaDelimitedString(resourceGuids) }));
		if (resourceGuids == null)
		{
			_context.Error.AddGeneralErrorTag(909338999u, ULSCat.msoulscat_PS_ProjectResource, "resourceGuids", PSErrorID.GeneralParameterCannotBeNull);
		}
		else
		{
			if (_context.Error.HasErrors)
			{
				return;
			}
			for (int i = 0; i < resourceGuids.Length; i++)
			{
				if (resourceGuids[i] == _context.ResId)
				{
					_context.Error.AddArrayItemErrorTag(880424561u, ULSCat.msoulscat_PS_ProjectResource, resourceGuids[i], "resourceGuids", PSErrorID.ResourceCannotDeactivateSelf);
					return;
				}
			}
			if (validateOnly)
			{
				return;
			}
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			ResourceEventManager.StorePostMethodsToFire storePostMethodsToFire = new ResourceEventManager.StorePostMethodsToFire(_context, serverEventManager.Resource);
			ResourceDeactivatePreEventArgs e = new ResourceDeactivatePreEventArgs(resourceGuids);
			serverEventManager.Resource.FireDeactivating(_context, e);
			if (_context.Error.HasErrors)
			{
				if (!redactRequest)
				{
					return;
				}
				_context.Error.ClearAllErrors();
			}
			storePostMethodsToFire.AddPostMethod(ResourceEventManager.ResourcePostEventMethods.FireDeactivated, new ResourceDeactivatePostEventArgs(resourceGuids));
			GetUsersForResUids(resourceGuids);
			_context.Error.SendTraceTag(1635086435u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Deactivate the Resource");
			bool flag = false;
			_context.Dal.BeginTransaction();
			try
			{
				PSPermissionSynchronizerWithUserFilterScope.AssertIsWithinScope();
				new StatusReports(_context).DisableUserData(resourceGuids);
				_context.Dal.Operational.Resource.DeactivateResources(resourceGuids);
			}
			catch
			{
				flag = true;
				throw;
			}
			finally
			{
				if (_context.Error.HasErrors || flag)
				{
					_context.Dal.RollbackTransaction();
				}
				else
				{
					_context.Dal.CommitTransaction();
				}
			}
			_context.Error.SendTraceTag(1635086436u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Finished deactivating the Resource");
			if (!_context.Error.HasErrors)
			{
				if (notifyRds)
				{
					NotifyReportingAboutAccountStatusChange(resourceGuids);
				}
				storePostMethodsToFire.FireAllStoredPostMethods();
				if (_context.Error.HasErrors && redactRequest)
				{
					_context.Error.SendTraceTag(35681921u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "Got error when executing post deactivate event, but continuing for RedactUser request.");
					_context.Error.ClearAllErrors();
				}
				_context.Error.SendTraceTag(946106472u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving DeactivateResources");
			}
		}
	}

	private void FixUpWresaccountColumnForBackCompat(ResourceDataSet.ResourcesDataTable dt)
	{
		if (!dt.Columns.Contains("WRES_ACCOUNT"))
		{
			dt.Columns.Add(dt.WRES_ACCOUNTColumn);
		}
		DataColumn column = dt.Columns["WRES_CLAIMS_ACCOUNT"];
		DataColumn dataColumn = dt.Columns["WRES_ACCOUNT"];
		dataColumn.ReadOnly = false;
		bool useClaimsAuthentication = _context.Site.WebApplication.UseClaimsAuthentication;
		foreach (DataRow row in dt.Rows)
		{
			if (!row.IsNull(column))
			{
				row[dataColumn] = (useClaimsAuthentication ? row[column] : ClaimsHelper.ConvertAccountToNonClaims(row.Field<string>(column)));
			}
		}
		dt.Columns.Remove(column);
		dt.AcceptChanges();
	}

	public DataSet AcquireNextRevisionCounter(string resources)
	{
		DataSet dataSet = _context.Dal.Operational.Resource.AcquireNextRevisionCounter(resources);
		if (dataSet.Tables.Count > 0)
		{
			DataTable dataTable = dataSet.Tables[0];
			dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		}
		return dataSet;
	}

	public void SetCurrentResourceRevisionCounter(DataTable currentRevisionCounterTable)
	{
		_context.Dal.Operational.Resource.WriteCurrentRevisionCounter(currentRevisionCounterTable);
	}

	public void DeleteResourcesCleanup(Guid[] rscsList)
	{
		_context.Error.SendTraceTag(946106473u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Calling DeleteResourcesCleanup on: '{0}'", new object[1] { PSDBUtility.GuidArrayToCommaDelimitedString(rscsList) }));
		if (rscsList == null)
		{
			_context.Error.AddGeneralErrorTag(896362359u, ULSCat.msoulscat_PS_ProjectResource, "rscsList", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (rscsList.Length > 250)
		{
			_context.Error.AddGeneralErrorTag(959788913u, ULSCat.msoulscat_PS_ProjectResource, "rscsList", PSErrorID.ResourceTooManyResourcesSpecifiedToDelete);
			return;
		}
		Resource resource = new Resource(_context);
		bool flag = false;
		try
		{
			resource.CheckOutResourcesInternal(rscsList);
			if (_context.Error.HasArrayErrors)
			{
				ArrayList arrayList = new ArrayList();
				foreach (Guid guid in rscsList)
				{
					PSErrorInfo[] arrayItemErrors = _context.Error.GetArrayItemErrors("Array", guid);
					bool flag2 = false;
					if (arrayItemErrors != null)
					{
						PSErrorInfo[] array = arrayItemErrors;
						foreach (PSErrorInfo pSErrorInfo in array)
						{
							PSErrorID errId = pSErrorInfo.ErrId;
							if (errId == PSErrorID.CICOAlreadyCheckedOutToYou || errId == PSErrorID.CICOAlreadyCheckedOutInSameSession)
							{
								_context.Error.ClearArrayItemError(guid, "Array", pSErrorInfo.ErrId);
								flag2 = true;
							}
						}
					}
					if (!flag2)
					{
						arrayList.Add(guid);
					}
				}
				if (!_context.Error.HasErrors && arrayList.Count > 0)
				{
					Guid[] array2 = (Guid[])arrayList.ToArray(typeof(Guid));
					resource.CheckOutResourcesInternal(array2);
				}
			}
			if (!_context.Error.HasErrors)
			{
				flag = true;
				resource.DeleteResources(rscsList, "");
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1713423u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.High, "DBCleanup failed with the error {0}", ex);
			throw;
		}
		finally
		{
			if (flag)
			{
				_context.Dal.Resource.CheckInResources(rscsList, force: true);
			}
			_context.Error.SendTraceTag(946106474u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving DeleteResourcesCleanup");
		}
	}

	private ResourceAuthorizationDataSet GetUsersForResUids(Guid[] resourceGuids)
	{
		ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ResourceAuthorizationDataSet();
		ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadUserListActive();
		if (resourceDataSet != null)
		{
			foreach (Guid rES_UID in resourceGuids)
			{
				ResourceDataSet.ResourcesRow resourcesRow = resourceDataSet.Resources.FindByRES_UID(rES_UID);
				if (resourcesRow != null)
				{
					ResourceAuthorizationDataSet.ResourcesRow resourcesRow2 = resourceAuthorizationDataSet.Resources.NewResourcesRow();
					resourcesRow2.RES_UID = resourcesRow.RES_UID;
					resourcesRow2.RES_IS_WINDOWS_USER = resourcesRow.RES_IS_WINDOWS_USER;
					resourcesRow2.WRES_ACCOUNT = resourcesRow.WRES_ACCOUNT;
					resourceAuthorizationDataSet.Resources.AddResourcesRow(resourcesRow2);
				}
			}
		}
		return resourceAuthorizationDataSet;
	}

	public override void DoPostCheckinActions(Guid[] resuids, bool force)
	{
		DoPostCheckinActions(resuids, _context.ResId, force);
	}

	public override void DoPostCheckinActions(Guid[] resuids, Guid userId, bool force)
	{
		DeleteInvalidCustomFieldValuesForResUids(resuids);
	}

	private void DeleteInvalidCustomFieldValuesForResUids(Guid[] resuids)
	{
		int columnIndex = -1;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DataSet dataSet = AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(resuids));
		if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			columnIndex = dataSet.Tables[0].Columns["REV_NEXT_SEED"].Ordinal;
		}
		try
		{
			foreach (Guid guid in resuids)
			{
				if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow = dataSet.Tables[0].Rows.Find(guid);
					if (dataRow != null)
					{
						_context.Dal.Resource.DeleteCustomFieldValuesForDeletedResourceCustomFields(guid, (int)dataRow[columnIndex], currentDateTime);
					}
				}
			}
		}
		catch
		{
		}
	}

	private void PostQueueMSXCalOofSyncUpdate(ExchangeUpdateReason updateReason, List<Guid> resUids)
	{
		if (resUids.Count == 0)
		{
			return;
		}
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			switch (updateReason)
			{
			case ExchangeUpdateReason.ActivateResources:
			case ExchangeUpdateReason.UpdateResources:
			{
				ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
				if (readOnlySettings.IsNull("WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED") || !readOnlySettings.GetValue<bool>("WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED"))
				{
					_context.Error.SendTraceTag(137158u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "ExchangeOofSync - Exchange Sync is disabled at server level");
					break;
				}
				ExchangeProfileDataSet resProfile = _context.Dal.Operational.Statusing.ReadUsersExchangeProfile(resUids.ToArray());
				Sender queueSender2 = queueSystem.GetQueueSender();
				queueSender2.BeginMessageGroup(QueueConstants.QueueMsgType.ExchangeCalOofSync, QueueConstants.QueueMsgPriority.LowPriority, ExchangeCalendarSyncUtil.ExchangeCalOOfSyncCorrelationUID, PSUtility.NewSequentialUid());
				queueSender2.Send(new ExchangeCalendarOofSyncUpdate(resProfile));
				queueSender2.EndMessageGroup();
				break;
			}
			case ExchangeUpdateReason.DeactivateResources:
			case ExchangeUpdateReason.DeleteResources:
			{
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ExchangeCalOofSync, QueueConstants.QueueMsgPriority.LowPriority, ExchangeCalendarSyncUtil.ExchangeCalOOfSyncCorrelationUID, PSUtility.NewSequentialUid());
				queueSender.Send(new ExchangeDeleteCalExceptions(resUids));
				queueSender.EndMessageGroup();
				break;
			}
			}
		}
		catch (CorrelationBlockedException)
		{
			_context.Error.SendTraceTag(137159u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.High, "Ran into a blocking correlation trying to delete local entities.");
		}
	}

	internal static string GetInitialsFromResourceName(string resName)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(resName))
		{
			switch (char.GetUnicodeCategory(resName[0]))
			{
			case UnicodeCategory.Surrogate:
				if (resName.Length > 1 && char.IsSurrogatePair(resName[0], resName[1]))
				{
					result = resName.Substring(0, 2);
				}
				break;
			default:
				result = resName.Substring(0, 1);
				break;
			case UnicodeCategory.ModifierLetter:
			case UnicodeCategory.NonSpacingMark:
			case UnicodeCategory.SpacingCombiningMark:
			case UnicodeCategory.SpaceSeparator:
			case UnicodeCategory.LineSeparator:
			case UnicodeCategory.Format:
				break;
			}
		}
		return result;
	}

	internal string RedactUser(Guid resourceUid, string resourceClaimsAccount, string updateName, bool redactTimesheet)
	{
		ULS.SendTraceTag(38135967u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Entering RedactUser with redact timesheet = " + redactTimesheet);
		if (!_context.Security.IsRunningWithElevatedProjectServerPermissions)
		{
			_context.AddGeneralErrorTag(35681922u, ULSCat.msoulscat_PS_Administration, "Resource.RedactUser requires elevated project server permission", PSErrorID.GeneralSecurityAccessDenied, null);
			return null;
		}
		if (!RedactionUpdateDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			_context.AddGeneralErrorTag(35681923u, ULSCat.msoulscat_PS_Database, "Database upgrade needed.", PSErrorID.DatabaseMismatchedVersion, null);
			return null;
		}
		ResourceExistanceStateForRedaction resourceExistanceStateForRedaction = (ResourceExistanceStateForRedaction)_context.Dal.Resource.CheckExistanceForRedaction(resourceUid, resourceClaimsAccount);
		if (resourceExistanceStateForRedaction == ResourceExistanceStateForRedaction.NotFound)
		{
			_context.AddGeneralErrorTag(36315156u, ULSCat.msoulscat_PS_Administration, "The resource was not found", PSErrorID.ResourceNotFound, null);
			return null;
		}
		Guid guid = PSUtility.NewSequentialUid();
		string text = null;
		string text2 = null;
		if (!string.IsNullOrEmpty(updateName))
		{
			PSErrorID pSErrorID = ValidateResourceName(updateName);
			if (pSErrorID != PSErrorID.NoError)
			{
				_context.AddGeneralErrorTag(36315157u, ULSCat.msoulscat_PS_Administration, "Invalid resource name", pSErrorID, null);
				return null;
			}
			text = updateName;
			text2 = GetInitialsFromResourceName(updateName);
		}
		switch (resourceExistanceStateForRedaction)
		{
		case ResourceExistanceStateForRedaction.ExistsInOtherTable:
			if (resourceUid != Guid.Empty)
			{
				_context.Dal.Resource.RedactUser(resourceUid, text, text2, redactTimesheet, guid);
				break;
			}
			if (!string.IsNullOrEmpty(resourceClaimsAccount))
			{
				_context.Dal.Resource.RedactUserByClaimsAccount(resourceClaimsAccount, text);
				break;
			}
			throw new InvalidOperationException("ResourceId or ResourceClaimsAccount should be given.");
		case ResourceExistanceStateForRedaction.ExistsInResourcesTable:
		{
			CheckInResourcesForRedactRequest(resourceUid);
			CheckOutResourcesForRedactRequest(resourceUid);
			if (_context.Error.HasErrors)
			{
				ULS.SendTraceTag(35681924u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, "Failed to checkout resource for RedactUser request.");
				return null;
			}
			_context.Dal.Resource.SetResourceRedactionState(resourceUid, 1);
			bool flag = false;
			try
			{
				Guid[] array = new Guid[1] { resourceUid };
				DeactivateResources(array, validateOnly: false, redactRequest: true);
				if (_context.Error.HasErrors)
				{
					flag = true;
					ULS.SendTraceTag(35681925u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, "Failed to deactivate resource for RedactUser request.");
					return null;
				}
				ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
				ResourceUpdatePreEventArgs e = serverEventManager.Resource.FireChanging(_context, new ResourceUpdatePreEventArgs(GetRedactedResourceDataSet(array, text, text2), redactRequest: true));
				if (_context.Error.HasErrors || (e != null && e.Cancel))
				{
					ULS.SendTraceTag(35681926u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "Ignoring error/cancel from updating event for the RedactUser request.");
					_context.Error.ClearAllErrors();
				}
				_context.Dal.Resource.RedactUser(resourceUid, text, text2, redactTimesheet, guid);
				UpdateCalendarExceptionsForRedactRequest(resourceUid);
				serverEventManager.Resource.FireChanged(_context, new ResourceUpdatePostEventArgs(array, redactRequest: true));
				if (_context.Error.HasErrors)
				{
					ULS.SendTraceTag(35681927u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "Got error when processing updated event for the RedactUser request. RedactUser request will continue.");
					_context.Error.ClearAllErrors();
				}
				DataSet dataSet = AcquireNextRevisionCounter(resourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
				RevisionCounters.PrepareToSetCurrentRevCounter(dataSet.Tables[0], "RES_CURRENT_REV_COUNTER", "RES_CURRENT_REV_RANK");
				SetCurrentResourceRevisionCounter(dataSet.Tables[0]);
				UpdateResourceCalendarRevisionCounter(array, dataSet);
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)233, (ProjectEntity)17);
				_context.Dal.Resource.SetResourceRedactionState(resourceUid, 2);
			}
			catch (Exception ex)
			{
				flag = true;
				_context.AddGeneralErrorTag(35681928u, ULSCat.msoulscat_PS_Administration, "RedactUser request failed with unknown exception.", PSErrorID.GeneralUnhandledException, ex);
				return null;
			}
			finally
			{
				if (flag)
				{
					_context.Dal.Resource.SetResourceRedactionState(resourceUid, 3);
				}
			}
			CheckInResourcesForRedactRequest(resourceUid);
			break;
		}
		default:
			throw new InvalidOperationException("Unexpected resource existance state: " + resourceExistanceStateForRedaction);
		}
		ULS.SendTraceTag(38135968u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Leaving RedactUser with redact timesheet = " + redactTimesheet);
		return guid.ToInvariantString();
	}

	private ResourceDataSet GetRedactedResourceDataSet(Guid[] resUidArray, string newName, string newInitials)
	{
		ResourceDataSet resourceDataSet = ReadResourcesInternal(null, autoCheckOut: false, hasManageUsersAndGroups: false, resUidArray);
		if (resourceDataSet.Resources != null && resourceDataSet.Resources.Rows.Count > 0)
		{
			if (!string.IsNullOrEmpty(newName))
			{
				UpdateColumnValue(resourceDataSet.Resources, "RES_NAME", newName);
				UpdateColumnValue(resourceDataSet.Resources, "RES_INITIALS", newInitials);
			}
			UpdateColumnValue(resourceDataSet.Resources, "RES_IDENTIFIER", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "WRES_ACCOUNT", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "WRES_CLAIMS_ACCOUNT", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "WRES_EMAIL", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "WRES_EMAIL_LANGUAGE", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "WRES_LAST_CONNECT_DATE", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "WRES_PASSWORD", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_PHONETICS", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "WRES_AD_GUID", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_HYPERLINK_FRIENDLY_NAME", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_HYPERLINK_ADDRESS", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_HYPERLINK_SUB_ADDRESS", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_GROUP", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_EXTERNAL_ID", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_HIRE_DATE", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_TERMINATION_DATE", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_COST_CENTER", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_EXCHANGE_SYNC", 0);
			UpdateColumnValue(resourceDataSet.Resources, "RES_EXCHANGE_EWS_URL", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_ACTING_AS_UID", DBNull.Value);
			UpdateColumnValue(resourceDataSet.Resources, "RES_CAL_OOF_EXCHANGE_SYNC", 0);
		}
		return resourceDataSet;
	}

	private void UpdateColumnValue(DataTable table, string columnName, object value)
	{
		if (table.Columns.Contains(columnName))
		{
			if (table.Columns[columnName].ReadOnly)
			{
				table.Columns[columnName].ReadOnly = false;
			}
			table.Rows[0][columnName] = value;
		}
	}

	private void UpdateResourceCalendarRevisionCounter(Guid[] resUidArray, DataSet dsRevisionCounter)
	{
		Calendar calendar = new Calendar(_context);
		DataSet dataSet = calendar.AcquireNextRevisionCounter(resUidArray);
		if ((int)dataSet.Tables[0].Rows[0]["REV_NEXT_SEED"] < (int)dsRevisionCounter.Tables[0].Rows[0]["MOD_REV_COUNTER"])
		{
			dataSet.Tables[0].Rows[0]["REV_NEXT_SEED"] = dsRevisionCounter.Tables[0].Rows[0]["MOD_REV_COUNTER"];
		}
		RevisionCounters.PrepareToSetCurrentRevCounter(dataSet.Tables[0], "CAL_CURRENT_REV_COUNTER", "CAL_CURRENT_REV_RANK");
		calendar.SetCurrentResourceRevisionCounter(dataSet.Tables[0]);
	}

	private void CheckInResourcesForRedactRequest(Guid resourceUid)
	{
		bool force = true;
		Guid[] array = new Guid[1] { resourceUid };
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(35681929u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, "Context already has error, not checking in the resource.");
			return;
		}
		VerifyCheckedOutResources(array);
		if (_context.Error.HasErrors)
		{
			PSErrorID lastError = _context.Error.LastError;
			if (lastError == PSErrorID.GeneralItemDoesNotExist)
			{
				return;
			}
			_context.Error.ClearAllErrors();
			if (lastError == PSErrorID.CICONotCheckedOut)
			{
				return;
			}
		}
		if (!CanCheckinResources(array, force))
		{
			return;
		}
		FirePreCheckInEvent(array, force);
		if (_context.Error.HasErrors)
		{
			_context.Error.ClearAllErrors();
		}
		DataSet ds = _context.Dal.Resource.CheckInResources(array, force);
		DoPostCheckinActions(array, force);
		ConvertDataSetToErrors(ds);
		if (!_context.Error.HasErrors)
		{
			FirePostCheckInEvent(array, force);
			if (_context.Error.HasErrors)
			{
				_context.Error.ClearAllErrors();
			}
		}
	}

	private void CheckOutResourcesForRedactRequest(Guid resourceUid)
	{
		Guid[] array = new Guid[1] { resourceUid };
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(35681930u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, "Context already has error, not checking out the resource.");
			return;
		}
		FirePreCheckOutEvent(array);
		if (_context.Error.HasErrors)
		{
			_context.Error.ClearAllErrors();
		}
		DataSet ds = _context.Dal.Resource.CheckOutResources(array, checkOnly: false);
		ConvertDataSetToErrors(ds);
		if (!_context.Error.HasErrors)
		{
			FirePostCheckOutEvent(array);
			if (_context.Error.HasErrors)
			{
				_context.Error.ClearAllErrors();
			}
		}
	}

	private void UpdateCalendarExceptionsForRedactRequest(Guid resourceUid)
	{
		byte[] resourceCalInfo = _context.Dal.Resource.GetResourceCalInfo(resourceUid);
		if (resourceCalInfo == null || resourceCalInfo.Length == 0)
		{
			ULS.SendTraceTag(35681931u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "No CAL_INFO found, skip clearing the calendar exception.");
			return;
		}
		ULS.SendTraceTag(35681932u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "CAL_INFO found for the resource, clearing the calendar exception (global).");
		byte[] array = ClearExceptionNamesFromCalendarInfo(resourceCalInfo);
		if (array != null && array.Length != 0)
		{
			_context.Dal.Resource.SetResourceCalInfo(resourceUid, array);
		}
		ULS.SendTraceTag(35681933u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Clearing the calendar exception from draft projects.");
		UpdateCalendarExceptionsForRedactRequestFromProjects(_context.Dal.Working.Resource, resourceUid);
		ULS.SendTraceTag(35681934u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Clearing the calendar exception from pub projects.");
		UpdateCalendarExceptionsForRedactRequestFromProjects(_context.Dal.Operational.Resource, resourceUid);
		ULS.SendTraceTag(35681935u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Clearing the calendar exception from ver projects.");
		UpdateCalendarExceptionsForRedactRequestFromProjects(_context.Dal.Versions.Resource, resourceUid);
	}

	private void UpdateCalendarExceptionsForRedactRequestFromProjects(ResourceDal resourceDal, Guid resourceUid)
	{
		List<ResourceDalBase.ProjectResourceCalendarInfoUdtRecord> resourceCalendarInfoForAllProjects = resourceDal.GetResourceCalendarInfoForAllProjects(resourceUid);
		if (!resourceCalendarInfoForAllProjects.Any())
		{
			return;
		}
		List<ResourceDalBase.ProjectResourceCalendarInfoUdtRecord> list = new List<ResourceDalBase.ProjectResourceCalendarInfoUdtRecord>();
		foreach (ResourceDalBase.ProjectResourceCalendarInfoUdtRecord item in resourceCalendarInfoForAllProjects)
		{
			byte[] array = ClearExceptionNamesFromCalendarInfo(item.CAL_INFO);
			if (array != null && array.Length != 0)
			{
				item.CAL_INFO = array;
				list.Add(item);
			}
		}
		if (list.Any())
		{
			resourceDal.SetResourceCalInfoForProjects(list);
		}
	}

	private static byte[] ClearExceptionNamesFromCalendarInfo(byte[] calInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		CalendarBuilder val = new CalendarBuilder();
		ByteArray val2 = new ByteArray(calInfo);
		WebProjDataReader.GetCalendarInfo(val2, val);
		CalendarExternalData val3 = val.ToCalendar();
		if (((BasicCalendar)val3).ClearExceptionNames())
		{
			ByteArray val4 = WebProjDataReader.CreateCalendarInfo((BasicCalendar)(object)val3);
			if (val4 != null && val4.Data != null)
			{
				return val4.Data;
			}
		}
		return null;
	}
}
