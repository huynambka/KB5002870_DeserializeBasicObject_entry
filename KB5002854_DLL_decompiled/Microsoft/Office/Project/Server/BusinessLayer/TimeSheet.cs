using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using Microsoft.JScript;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.Perfmon;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimeSheet : BusinessObject
{
	internal class TimesheetQueryInfo : TableQueryInfo
	{
		private TimesheetDataSet ds;

		private TextConverter tc;

		private ViewOptions viewOptions;

		private HeaderInfo headerInfo;

		private ViewManager viewMgr;

		private Dictionary<string, DateTime> tpColumns;

		private TimeSpan _utcOffset;

		private List<FieldDataElement> fields;

		private IDictionary<ImportantColumn, string> importantColumnNames;

		private Dictionary<string, Dictionary<string, string>> columnNameMap;

		private List<string> suffixes = new List<string> { "a", "p", "o", "n", "b", "t" };

		private List<string> suffixes_ap = new List<string> { "a", "p", "t" };

		private IList<LookupTypeItem> linestatusLookupType;

		private Dictionary<Guid, int> summaryTaskMap;

		public override string Name => "Timesheet";

		public override bool HierarchyEnabled => false;

		public override bool GanttEnabled => false;

		public override bool LinksEnabled => false;

		public override bool EditingEnabled => true;

		public override bool CustomFieldEditingEnabled => true;

		public override bool UseSecondaryCustomFieldUid => true;

		public override string CostCustomFieldCurrency => tc.Configuration.CurrencyCode;

		protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.TIMESHEET;

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "LineType" });

		public override string CustomFieldTableName => "CustomFields";

		public override bool ShowGraphicalIndicators => false;

		public override IEnumerable<FieldDataElement> Fields => fields;

		public override IDictionary<ImportantColumn, string> ImportantColumnNames => importantColumnNames;

		internal decimal TotalWork { get; set; }

		public IList<LookupTypeItem> LineStatusLookupType
		{
			get
			{
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Expected O, but got Unknown
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Expected O, but got Unknown
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Expected O, but got Unknown
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a9: Expected O, but got Unknown
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cf: Expected O, but got Unknown
				if (linestatusLookupType == null)
				{
					CultureInfo culture = new CultureInfo(base.Context.LCID);
					linestatusLookupType = new List<LookupTypeItem>();
					linestatusLookupType.Add(new LookupTypeItem((object)0, PSResourceManager.PSI.GetString("TIMESHEET_LINE_STATUS_PENDING", culture)));
					linestatusLookupType.Add(new LookupTypeItem((object)1, string.Empty));
					linestatusLookupType.Add(new LookupTypeItem((object)2, PSResourceManager.PSI.GetString("TIMESHEET_LINE_STATUS_REJECTED", culture)));
					linestatusLookupType.Add(new LookupTypeItem((object)3, string.Empty));
					linestatusLookupType.Add(new LookupTypeItem((object)4, PSResourceManager.PSI.GetString("TIMESHEET_LINE_STATUS_PENDINGAPPROVAL", culture)));
				}
				return linestatusLookupType;
			}
		}

		public Dictionary<Guid, int> SummaryTaskMap
		{
			get
			{
				if (summaryTaskMap == null)
				{
					summaryTaskMap = new Dictionary<Guid, int>();
				}
				return summaryTaskMap;
			}
		}

		public TimesheetQueryInfo(IPlatformContext context, TimesheetDataSet ds, TextConverter tc, ViewOptions viewOptions, ViewManager viewMgr, HeaderInfo headerInfo, Dictionary<string, DateTime> tpColumns, TimeSpan utcOffset)
			: base(context, DataStoreEnum.PublishedStore)
		{
			this.ds = ds;
			this.tc = tc;
			this.viewOptions = viewOptions;
			this.viewMgr = viewMgr;
			this.headerInfo = headerInfo;
			this.tpColumns = tpColumns;
			importantColumnNames = new Dictionary<ImportantColumn, string>();
			importantColumnNames[ImportantColumn.Key] = "TS_LINE_UID";
			importantColumnNames[ImportantColumn.OutlineText] = "TS_LINE_CACHED_ASSIGN_NAME";
			columnNameMap = BuildColumnNames(tpColumns.Keys, suffixes);
			_utcOffset = utcOffset;
			this.tc.Configuration.UtcOffsetTicks = _utcOffset.Ticks;
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			return tc;
		}

		public override void PopulateGroupingRows(GridSerializer gs, IEnumerable<GroupingNode> nodes)
		{
			base.PopulateGroupingRows(gs, nodes);
			foreach (GroupingNode node in nodes)
			{
				((HierarchyNode)node).Row["LineType"] = 10;
			}
		}

		private void BuildFields()
		{
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Expected O, but got Unknown
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Expected O, but got Unknown
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Expected O, but got Unknown
			//IL_0529: Unknown result type (might be due to invalid IL or missing references)
			//IL_0530: Expected O, but got Unknown
			ValueLocalizer val = null;
			fields = new List<FieldDataElement>();
			string name = Name;
			fields.Add(new FieldDataElement(name, "LineType", sendLocalized: true, ConversionType.Number));
			fields.Add(new FieldDataElement(name, "MGR_UID", sendLocalized: false, ConversionType.Guid));
			fields.Add(new FieldDataElement(name, "TS_LINE_CLASS_UID", sendLocalized: false, ConversionType.Guid));
			fields.Add(new FieldDataElement(name, "TS_LINE_VALIDATION_TYPE", sendLocalized: false, ConversionType.Long));
			fields.Add(new FieldDataElement(name, "TS_LINE_UID", sendLocalized: false, ConversionType.Guid));
			fields.Add(new FieldDataElement(name, "ASSN_UID", sendLocalized: false, ConversionType.Guid));
			fields.Add(new FieldDataElement(name, "PROJ_UID", sendLocalized: false, ConversionType.Guid));
			fields.Add(new FieldDataElement(name, "TASK_UID", sendLocalized: false, ConversionType.Guid));
			fields.Add(new FieldDataElement(name, "TS_ACTION_COMMENT", sendLocalized: true, ConversionType.String));
			fields.Add(new FieldDataElement(name, "PlanningWindow", sendLocalized: true, ConversionType.Number));
			fields.Add(new FieldDataElement(name, "SUMMARY_TASK_START_DATE", sendLocalized: false, ConversionType.Date));
			fields.Add(new FieldDataElement(name, "SUMMARY_TASK_FINISH_DATE", sendLocalized: false, ConversionType.Date));
			fields.Add(new FieldDataElement(name, "PIN_TASK_START_DATE", sendLocalized: false, ConversionType.Date));
			fields.Add(new FieldDataElement(name, "PIN_TASK_FINISH_DATE", sendLocalized: false, ConversionType.Date));
			fields.Add(new FieldDataElement(name, "TASK_IS_MANUAL", sendLocalized: false, ConversionType.YesNo));
			fields.Add(new FieldDataElement(name, "TS_LINE_STATUS", sendLocalized: true, ConversionType.Number));
			fields.Add(new FieldDataElement(name, "WASSN_LOCKDOWN_BY_MANAGER", sendLocalized: false, ConversionType.YesNo));
			base.CustomValueLocalizers["LineType"] = (ValueLocalizer)((DataRow row, object toConvert) => (int)toConvert switch
			{
				30 => PSResourceManager.PSI.GetString("TIMESHEET_LINE_TYPE_ADMIN"), 
				20 => PSResourceManager.PSI.GetString("TIMESHEET_LINE_TYPE_REGULAR"), 
				40 => PSResourceManager.PSI.GetString("TIMESHEET_LINE_TYPE_TOTAL"), 
				_ => string.Empty, 
			});
			base.CustomValueLocalizers["TS_LINE_TASK_HIERARCHY"] = TaskHierarchyLocalizer.GetInstance(base.Context).Localizer;
			base.CustomValueLocalizers["PlanningWindow"] = (ValueLocalizer)((DataRow row, object toConvert) => (toConvert == null || toConvert is DBNull) ? string.Empty : ((byte)toConvert switch
			{
				3 => PSResourceManager.PSI.GetString("TIMESHEET_LINE_PLANNINGWINDOW_COMPLETED"), 
				0 => PSResourceManager.PSI.GetString("TIMESHEET_LINE_PLANNINGWINDOW_INPROGRESS"), 
				1 => PSResourceManager.PSI.GetString("TIMESHEET_LINE_PLANNINGWINDOW_NEARFUTURE"), 
				2 => PSResourceManager.PSI.GetString("TIMESHEET_LINE_PLANNINGWINDOW_FUTURE"), 
				_ => string.Empty, 
			}));
			base.CustomValueLocalizers["TS_LINE_STATUS"] = (ValueLocalizer)delegate(DataRow row, object obj)
			{
				string result = string.Empty;
				int? num = obj as int?;
				if (num.HasValue)
				{
					result = LineStatusLookupType[num.Value].LocalString;
				}
				return result;
			};
			bool flag = false;
			foreach (PWAViewReportField field in viewMgr.Fields)
			{
				if (field.SQLName.Equals("TS_LINE_STATUS", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (field.SQLName.Equals("TASK_NAME", StringComparison.OrdinalIgnoreCase))
				{
					if (flag)
					{
						continue;
					}
					flag = true;
				}
				if (field.SQLName.Equals("ASSN_START_DATE", StringComparison.OrdinalIgnoreCase))
				{
					fields.Add(new FieldDataElement(name, "ASSN_START_DATE", sendLocalized: true, ConversionType.StartDate));
					continue;
				}
				fields.Add(new FieldDataElement(name, field.SQLName, sendLocalized: true, (ConversionType)field.ConvType)
				{
					IsCustomField = (field.IsCustomField != 0)
				});
			}
			foreach (string key in tpColumns.Keys)
			{
				fields.Add(new FieldDataElement(name, columnNameMap[key]["a"], sendLocalized: true, ConversionType.Work)
				{
					RollupType = RollupType.None
				});
				fields.Add(new FieldDataElement(name, columnNameMap[key]["p"], sendLocalized: true, ConversionType.Work)
				{
					RollupType = RollupType.None
				});
				fields.Add(new FieldDataElement(name, columnNameMap[key]["o"], sendLocalized: true, ConversionType.Work)
				{
					RollupType = RollupType.None
				});
				fields.Add(new FieldDataElement(name, columnNameMap[key]["n"], sendLocalized: true, ConversionType.Work)
				{
					RollupType = RollupType.None
				});
				fields.Add(new FieldDataElement(name, columnNameMap[key]["b"], sendLocalized: true, ConversionType.Work)
				{
					RollupType = RollupType.None
				});
				fields.Add(new FieldDataElement(name, columnNameMap[key]["t"], sendLocalized: true, ConversionType.Work)
				{
					RollupType = RollupType.None
				});
				if (val == null)
				{
					val = (ValueLocalizer)((DataRow row, object toConvert) => (toConvert == null || toConvert as double? == 0.0) ? string.Empty : tc.ToString(ConversionType.Work, toConvert));
				}
				ValueLocalizer value = val;
				base.CustomValueLocalizers[columnNameMap[key]["a"]] = value;
				base.CustomValueLocalizers[columnNameMap[key]["p"]] = value;
				base.CustomValueLocalizers[columnNameMap[key]["o"]] = value;
				base.CustomValueLocalizers[columnNameMap[key]["n"]] = value;
				base.CustomValueLocalizers[columnNameMap[key]["b"]] = value;
				base.CustomValueLocalizers[columnNameMap[key]["t"]] = value;
			}
		}

		public IEnumerable<GridColumn> BuildColumns()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			List<GridColumn> list = new List<GridColumn>();
			bool flag = false;
			foreach (PWAViewReportField field in viewMgr.Fields)
			{
				if (field.SQLName.Equals("TASK_NAME", StringComparison.OrdinalIgnoreCase))
				{
					if (flag)
					{
						continue;
					}
					flag = true;
				}
				GridColumn val = new GridColumn();
				((BaseGridColumn)val).ColumnKey = field.SQLName;
				val.FieldKey = field.SQLName;
				val.IsHidable = true;
				val.IsResizable = true;
				val.IsVisible = true;
				((BaseGridColumn)val).Width = field.Width;
				((BaseGridColumn)val).Name = (string.IsNullOrEmpty(field.Label) ? field.Name : field.Label);
				list.Add(val);
			}
			return list;
		}

		public IEnumerable<PivotedGridColumn> BuildPivotedColumns()
		{
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Expected O, but got Unknown
			DataTable dataTable = ds.Tables["Headers"];
			DataTable dataTable2 = ds.Tables["Periods"];
			DateTime periodFinish = (DateTime)dataTable2.Rows[0]["WPRD_FINISH_DATE"];
			TimesheetEnum.EntryMode entryMode = (TimesheetEnum.EntryMode)(byte)dataTable.Rows[0]["TS_ENTRY_MODE_ENUM"];
			List<PivotedGridColumn> list = new List<PivotedGridColumn>();
			foreach (string key in tpColumns.Keys)
			{
				DateTime dateTime = tpColumns[key];
				string text = key;
				if (entryMode == TimesheetEnum.EntryMode.Daily)
				{
					text = tc.Date.ToString(dateTime, DateFormatType.WeekdayDayMonth);
				}
				else
				{
					DateTime weekFinishDate = GetWeekFinishDate(dateTime, (byte)dataTable.Rows[0]["TS_WEEK_STARTS_ON"], periodFinish);
					text = string.Format(Thread.CurrentThread.CurrentUICulture, PSResourceManager.PSI.GetString("TIMESHEET_WEEKLY_TITLE_FORMAT"), new object[2]
					{
						tc.Date.ToString(dateTime, DateFormatType.WeekdayDayMonth),
						tc.Date.ToString(weekFinishDate, DateFormatType.WeekdayDayMonth)
					});
				}
				PivotedGridColumn val = new PivotedGridColumn();
				((BaseGridColumn)val).ColumnKey = key + "tp";
				((BaseGridColumn)val).FieldKeys = new string[6]
				{
					columnNameMap[key]["a"],
					columnNameMap[key]["p"],
					columnNameMap[key]["o"],
					columnNameMap[key]["n"],
					columnNameMap[key]["b"],
					columnNameMap[key]["t"]
				};
				((BaseGridColumn)val).Name = text;
				list.Add(val);
			}
			return list;
		}

		private static void EnsureTotalColumns(Dictionary<string, decimal> totalsDict, string prefixKey, List<string> suffixKeys, Dictionary<string, Dictionary<string, string>> colNamesMap)
		{
			foreach (string suffixKey in suffixKeys)
			{
				if (!totalsDict.ContainsKey(colNamesMap[prefixKey][suffixKey]))
				{
					totalsDict.Add(colNamesMap[prefixKey][suffixKey], 0m);
				}
			}
		}

		private static Dictionary<string, Dictionary<string, string>> BuildColumnNames(IEnumerable<string> baseNames, IEnumerable<string> suffixes)
		{
			Dictionary<string, Dictionary<string, string>> map = new Dictionary<string, Dictionary<string, string>>();
			baseNames.Apply(delegate(string baseName)
			{
				map[baseName] = new Dictionary<string, string>();
				suffixes.Apply(delegate(string suffix)
				{
					map[baseName][suffix] = baseName + suffix;
				});
			});
			return map;
		}

		private DataTable PrepareGridDataTable()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("Timesheet.PrepareGridDataTable");
			try
			{
				DataTable dataTable = ds.Tables["Periods"];
				DataTable dataTable2 = ds.Tables["Assignments"];
				DataTable dataTable3 = ds.Tables["Tasks"];
				ConversionTypeManager.ConvertCostColumns(dataTable2, toInternal: false, base.Context, ViewType);
				ConversionTypeManager.ConvertCostColumns(dataTable3, toInternal: false, base.Context, ViewType);
				Dictionary<string, decimal> dictionary = new Dictionary<string, decimal>(tpColumns.Count);
				DataRow dataRow = dataTable.Rows[0];
				DataRow dataRow2 = dataTable.Rows[dataTable.Rows.Count - 1];
				DateTime dateTime = (DateTime)dataTable.Rows[0]["WPRD_START_DATE"];
				DataTable dataTable4 = ds.Lines.Clone();
				dataTable4.Constraints.Clear();
				TotalWork = 0m;
				dataTable4.Columns.Add("LineType", typeof(int));
				dataTable4.Columns.Add("_GRIDROWSTYLEID", typeof(string));
				dataTable4.Columns.Add("PlanningWindow", typeof(byte));
				foreach (PWAViewReportField field2 in viewMgr.Fields)
				{
					if (field2.IsCustomField == 0 && !dataTable4.Columns.Contains(field2.SQLName))
					{
						dataTable4.Columns.Add(field2.SQLName, TextConverter.GetSystemType((ConversionType)field2.ConvType));
					}
				}
				foreach (string key4 in tpColumns.Keys)
				{
					foreach (string suffix in suffixes)
					{
						dataTable4.Columns.Add(columnNameMap[key4][suffix], typeof(decimal));
					}
				}
				foreach (DataColumn column in dataTable4.Columns)
				{
					column.AllowDBNull = true;
					column.ReadOnly = false;
				}
				IDictionary<Guid, DataRow> dictionary2 = dataTable2.BuildIndex((DataRow assnRow) => assnRow.Field<Guid>("ASSN_UID"));
				IDictionary<Guid, DataRow> dictionary3 = dataTable3.BuildIndex((DataRow taskRow) => taskRow.Field<Guid>("TASK_UID"));
				var dictionary4 = ds.Actuals.BuildIndex((DataRow actualRow) => new
				{
					LineUid = actualRow.Field<Guid>("TS_LINE_UID"),
					StartDate = actualRow.Field<DateTime>("TS_ACT_START_DATE")
				});
				foreach (TimesheetDataSet.LinesRow line in ds.Lines)
				{
					if (line.RowState == DataRowState.Deleted)
					{
						continue;
					}
					if (viewOptions.filterType != 0 && (byte)line["TS_LINE_CLASS_TYPE"] == 0 && dictionary2.ContainsKey(line.ASSN_UID))
					{
						DataRow dataRow3 = dictionary2[line.ASSN_UID];
						if (viewOptions.filterType == 4)
						{
							if (!dataRow3.IsNull("ASSN_PCT_WORK_COMPLETE") && (short)dataRow3["ASSN_PCT_WORK_COMPLETE"] >= 100)
							{
								continue;
							}
						}
						else if (viewOptions.filterType == 3)
						{
							if (!dataRow3.IsNull("ASSN_PCT_WORK_COMPLETE") && (short)dataRow3["ASSN_PCT_WORK_COMPLETE"] < 100)
							{
								continue;
							}
						}
						else if (viewOptions.filterType == 2)
						{
							if (dataRow3.IsNull("WASSN_IS_NEW_ASSN") || !(bool)dataRow3["WASSN_IS_NEW_ASSN"])
							{
								continue;
							}
						}
						else if (viewOptions.filterType == 1 && ((!dataRow3.IsNull("ASSN_FINISH_DATE") && (DateTime)dataRow3["ASSN_FINISH_DATE"] >= dateTime) || (!dataRow3.IsNull("ASSN_PCT_WORK_COMPLETE") && (short)dataRow3["ASSN_PCT_WORK_COMPLETE"] >= 100)))
						{
							continue;
						}
					}
					Guid tS_LINE_UID = line.TS_LINE_UID;
					DataRow dataRow4 = dataTable4.NewRow();
					dataRow4.ItemArray = (object[])line.ItemArray.Clone();
					dataTable4.Rows.Add(dataRow4);
					if (((byte)line["TS_LINE_CLASS_TYPE"] & 3) != 0)
					{
						dataRow4["LineType"] = 30;
						dataRow4["PlanningWindow"] = (byte)8;
						foreach (string key5 in tpColumns.Keys)
						{
							DateTime startDate = tpColumns[key5];
							var key = new
							{
								LineUid = tS_LINE_UID,
								StartDate = startDate
							};
							if (dictionary4.ContainsKey(key))
							{
								TimesheetDataSet.ActualsRow actualsRow = (TimesheetDataSet.ActualsRow)dictionary4[key];
								dataRow4[columnNameMap[key5]["a"]] = actualsRow.TS_ACT_VALUE;
								dataRow4[columnNameMap[key5]["p"]] = actualsRow.TS_ACT_PLAN_VALUE;
								dataRow4[columnNameMap[key5]["t"]] = actualsRow.TS_ACT_VALUE;
								EnsureTotalColumns(dictionary, key5, suffixes_ap, columnNameMap);
								dictionary[columnNameMap[key5]["a"]] += actualsRow.TS_ACT_VALUE;
								dictionary[columnNameMap[key5]["p"]] += actualsRow.TS_ACT_PLAN_VALUE;
								dictionary[columnNameMap[key5]["t"]] += actualsRow.TS_ACT_VALUE;
								TotalWork += actualsRow.TS_ACT_VALUE;
							}
						}
						continue;
					}
					DataRow dataRow5 = (dictionary2.ContainsKey(line.ASSN_UID) ? dictionary2[line.ASSN_UID] : null);
					DataRow dataRow6 = null;
					if (dataRow5 != null)
					{
						Guid key2 = dataRow5.Field<Guid>("TASK_UID");
						dataRow6 = (dictionary3.ContainsKey(key2) ? dictionary3[key2] : null);
					}
					if (dataRow5 != null && dataRow5.GetValue<bool>("TASK_IS_SUMMARY"))
					{
						SummaryTaskMap[line.TS_LINE_UID] = 1;
					}
					else if (dataRow6 != null && dataRow6.GetValue<bool>("TASK_IS_SUMMARY"))
					{
						SummaryTaskMap[line.TS_LINE_UID] = 1;
					}
					dataRow4["LineType"] = 20;
					if ((byte)dataRow4["TS_LINE_VALIDATION_TYPE"] == 2)
					{
						dataRow4["PlanningWindow"] = (byte)8;
					}
					else if ((byte)dataRow4["TS_LINE_VALIDATION_TYPE"] == 0)
					{
						dataRow4["PlanningWindow"] = (byte)8;
					}
					else if (dataRow5 != null && dataRow6 != null)
					{
						if (!dataRow5.IsNull("ASSN_PCT_WORK_COMPLETE") && (short)dataRow5["ASSN_PCT_WORK_COMPLETE"] == 100)
						{
							dataRow4["PlanningWindow"] = (byte)3;
						}
						else if (!dataRow6.IsNull("TASK_SCHED_FINISH") && (DateTime)dataRow6["TASK_SCHED_FINISH"] <= (DateTime)dataRow["WPRD_FINISH_DATE"])
						{
							dataRow4["PlanningWindow"] = (byte)0;
						}
						else if (!dataRow6.IsNull("TASK_SCHED_FINISH") && (DateTime)dataRow6["TASK_SCHED_FINISH"] < (DateTime)dataRow2["WPRD_FINISH_DATE"])
						{
							dataRow4["PlanningWindow"] = (byte)1;
						}
						else
						{
							dataRow4["PlanningWindow"] = (byte)2;
						}
					}
					foreach (string key6 in tpColumns.Keys)
					{
						DateTime startDate2 = tpColumns[key6];
						var key3 = new
						{
							LineUid = tS_LINE_UID,
							StartDate = startDate2
						};
						if (dictionary4.ContainsKey(key3))
						{
							TimesheetDataSet.ActualsRow actualsRow2 = (TimesheetDataSet.ActualsRow)dictionary4[key3];
							dataRow4[columnNameMap[key6]["a"]] = actualsRow2.TS_ACT_VALUE;
							dataRow4[columnNameMap[key6]["p"]] = actualsRow2.TS_ACT_PLAN_VALUE;
							dataRow4[columnNameMap[key6]["o"]] = actualsRow2.TS_ACT_OVT_VALUE;
							dataRow4[columnNameMap[key6]["n"]] = actualsRow2.TS_ACT_NON_BILLABLE_VALUE;
							dataRow4[columnNameMap[key6]["b"]] = actualsRow2.TS_ACT_NON_BILLABLE_OVT_VALUE;
							dataRow4[columnNameMap[key6]["t"]] = actualsRow2.TS_ACT_VALUE + actualsRow2.TS_ACT_OVT_VALUE + actualsRow2.TS_ACT_NON_BILLABLE_VALUE + actualsRow2.TS_ACT_NON_BILLABLE_OVT_VALUE;
							EnsureTotalColumns(dictionary, key6, suffixes, columnNameMap);
							decimal num = ((actualsRow2.TS_ACT_VALUE > 0m) ? actualsRow2.TS_ACT_VALUE : 0m);
							decimal num2 = ((actualsRow2.TS_ACT_OVT_VALUE > 0m) ? actualsRow2.TS_ACT_OVT_VALUE : 0m);
							dictionary[columnNameMap[key6]["a"]] += num;
							dictionary[columnNameMap[key6]["p"]] += actualsRow2.TS_ACT_PLAN_VALUE;
							dictionary[columnNameMap[key6]["o"]] += num2;
							dictionary[columnNameMap[key6]["n"]] += actualsRow2.TS_ACT_NON_BILLABLE_VALUE;
							dictionary[columnNameMap[key6]["b"]] += actualsRow2.TS_ACT_NON_BILLABLE_OVT_VALUE;
							decimal num3 = num + num2 + actualsRow2.TS_ACT_NON_BILLABLE_VALUE + actualsRow2.TS_ACT_NON_BILLABLE_OVT_VALUE;
							dictionary[columnNameMap[key6]["t"]] += num3;
							TotalWork += num3;
						}
					}
					foreach (PWAViewReportField field3 in viewMgr.Fields)
					{
						if (dataRow5 == null || dataRow6 == null || line.TS_LINE_VALIDATION_TYPE != 1 || !(line.TS_LINE_CLASS_UID == TimesheetConst.const_StandardLineClassGuid))
						{
							continue;
						}
						if (StatusingField.TryGetValue(field3.SQLName, out var field))
						{
							if (field.Type == 3)
							{
								dataRow4[field3.SQLName] = dataRow5[field3.SQLName];
							}
							else if (field.Type == 1)
							{
								dataRow4[field3.SQLName] = dataRow6[field3.SQLName];
							}
						}
						else if (dataTable2.Columns.Contains(field3.SQLName))
						{
							dataRow4[field3.SQLName] = dataRow5[field3.SQLName];
						}
						else if (dataTable3.Columns.Contains(field3.SQLName))
						{
							dataRow4[field3.SQLName] = dataRow6[field3.SQLName];
						}
					}
				}
				DataRow dataRow7 = dataTable4.NewRow();
				dataTable4.Rows.Add(dataRow7);
				dataRow7["LineType"] = 40;
				dataRow7["TS_LINE_UID"] = TimesheetConst.const_TotalLineGuid;
				dataRow7["TS_LINE_CACHED_PROJ_NAME"] = PSResourceManager.PSI.GetString("TIMESHEET_LINE_TOTAL_ROW_HEADER");
				dataRow7["TS_LINE_CACHED_ASSIGN_NAME"] = " ";
				dataRow7["_GRIDROWSTYLEID"] = "totalrow";
				int num4 = 0;
				foreach (string key7 in tpColumns.Keys)
				{
					decimal value;
					foreach (string suffix2 in suffixes)
					{
						if (dictionary.TryGetValue(columnNameMap[key7][suffix2], out value))
						{
							dataRow7[columnNameMap[key7][suffix2]] = value;
						}
					}
					value = 0m;
					dictionary.TryGetValue(columnNameMap[key7]["t"], out value);
					if (value > 0m)
					{
						headerInfo.HasCaps[num4] = true;
					}
					num4++;
				}
				return dataTable4;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		public override DataSet Query()
		{
			BuildFields();
			DataTable dataTable = PrepareGridDataTable();
			dataTable.TableName = Name;
			ds.Tables.Add(dataTable);
			ConversionTypeManager.ConvertCustomFieldCosts(ds.CustomFields, toInternal: false);
			return ds;
		}

		private List<ViewFieldsDataSet.ViewFieldsRow> ConvertToViewFieldsRows(DataTable dt)
		{
			ViewFieldsDataSet vDs = new ViewFieldsDataSet();
			vDs.ViewFields.Columns.Add("WFIELD_IS_FORMULA", typeof(bool));
			vDs.ViewFields.Columns.Add("WFIELD_IS_GRAPHICAL_INDICATOR", typeof(bool));
			vDs.ViewFields.Columns.Add("WFIELD_SHOW_GRAPHICAL_INDICATOR_TOOLTIPS", typeof(bool));
			vDs.ViewFields.Columns.Add("MD_PROP_IS_LEAF_NODE_ONLY", typeof(bool));
			vDs.ViewFields.Columns.Add("MD_PROP_IS_REQUIRED", typeof(bool));
			vDs.ViewFields.Columns.Add("MD_AGGREGATION_TYPE_ENUM", typeof(int));
			vDs.ViewFields.Columns.Add("MD_PROP_FORMULA", typeof(string));
			vDs.ViewFields.Columns.Add("MD_PROP_UID_SECONDARY", typeof(Guid));
			vDs.ViewFields.Columns.Add("MD_PROP_DEFAULT_VALUE", typeof(Guid));
			vDs.ViewFields.Columns.Add("MD_PROP_ID", typeof(int));
			vDs.ViewFields.Columns.Add("MD_PROP_ID_SECONDARY", typeof(int));
			return dt.Rows.OfType<DataRow>().Select(delegate(DataRow row)
			{
				ViewFieldsDataSet.ViewFieldsRow viewFieldsRow = vDs.ViewFields.NewViewFieldsRow();
				viewFieldsRow.SetField("WFIELD_IS_FORMULA", !row.IsNull("MD_PROP_FORMULA"));
				viewFieldsRow.SetField("WFIELD_IS_GRAPHICAL_INDICATOR", !row.IsNull("MD_PROP_GRAPHICAL_INDICATOR") || !row.IsNull("MD_PROP_SUMM_GRAPHICAL_INDICATOR") || !row.IsNull("MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR"));
				viewFieldsRow.SetField("WFIELD_SHOW_GRAPHICAL_INDICATOR_TOOLTIPS", row.Field<bool>("MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP"));
				viewFieldsRow.SetField("WFIELD_IS_MULTI_VALUE", row.Field<int>("MD_PROP_MAX_VALUES") > 1);
				viewFieldsRow.SetField("WFIELD_LOOKUP_TABLE_UID", row.Field<Guid?>("MD_LOOKUP_TABLE_UID"));
				viewFieldsRow.SetField("WTABLE_UID", row.Field<Guid>("MD_ENT_TYPE_UID"));
				viewFieldsRow.SetField("WFIELD_NAME_SQL", row.Field<string>("MD_PROP_NAME"));
				viewFieldsRow.SetField("WFIELD_UID", row.Field<Guid>("MD_PROP_UID"));
				viewFieldsRow.SetField("WFIELD_IS_CUSTOM_FIELD", 1);
				((DataRow)viewFieldsRow).SetField("WFIELD_TEXTCONV_TYPE", (int)row.Field<byte>("MD_PROP_TYPE_ENUM"));
				viewFieldsRow.SetField("MD_PROP_IS_LEAF_NODE_ONLY", row.Field<bool?>("MD_PROP_IS_LEAF_NODE_ONLY") ?? false);
				viewFieldsRow.SetField("MD_PROP_IS_REQUIRED", row.Field<bool>("MD_PROP_IS_REQUIRED"));
				((DataRow)viewFieldsRow).SetField("MD_AGGREGATION_TYPE_ENUM", (int)row.Field<byte>("MD_AGGREGATION_TYPE_ENUM"));
				viewFieldsRow.SetField("MD_PROP_FORMULA", row.IsNull("MD_PROP_FORMULA") ? string.Empty : row.Field<string>("MD_PROP_FORMULA"));
				viewFieldsRow.SetField("MD_PROP_UID_SECONDARY", row.Field<Guid?>("MD_PROP_UID_SECONDARY"));
				viewFieldsRow.SetField("MD_PROP_DEFAULT_VALUE", row.Field<Guid?>("MD_PROP_DEFAULT_VALUE"));
				viewFieldsRow.SetField("WFIELD_IS_MULTILINE_TEXT", value: false);
				viewFieldsRow.SetField("MD_PROP_ID", row.Field<int>("MD_PROP_ID"));
				viewFieldsRow.SetField("MD_PROP_ID_SECONDARY", row.Field<int?>("MD_PROP_ID_SECONDARY"));
				return viewFieldsRow;
			}).ToList();
		}

		public override CustomFieldDefinitionCollection LoadCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
		{
			IEnumerable<EnterpriseCustomViewField> source = from row in ConvertToViewFieldsRows(ds.Tables["CFDefinition"])
				select new EnterpriseCustomViewField(row);
			Guid[] array = (from entCFInfo in source
				where entCFInfo.LookupTableUid.HasValue
				select entCFInfo.LookupTableUid.Value).ToArray();
			Dictionary<Guid, CustomFieldLookupTable> lookupTableMap = new Dictionary<Guid, CustomFieldLookupTable>();
			if (array.Any())
			{
				bool hasErrors = base.Context.Error.HasErrors;
				LookupTableDataSet lookupTableDataSet = new LookupTable(base.Context).ReadLookupTablesByUids(array, autoCheckOut: false, base.Context.LCID);
				if (!hasErrors && base.Context.Error.HasErrors)
				{
					base.Context.Error.ClearAllErrors();
				}
				Dictionary<Guid, IGrouping<Guid, LookupTableDataSet.LookupTableTreesRow>> ltValuesMap = (from dr in lookupTableDataSet.LookupTableTrees.Rows.OfType<LookupTableDataSet.LookupTableTreesRow>()
					group dr by dr.LT_UID).ToDictionary((IGrouping<Guid, LookupTableDataSet.LookupTableTreesRow> group) => group.Key);
				lookupTableMap = lookupTableDataSet.LookupTables.Rows.OfType<LookupTableDataSet.LookupTablesRow>().ToDictionary((LookupTableDataSet.LookupTablesRow dr) => dr.LT_UID, (LookupTableDataSet.LookupTablesRow dr) => (!ltValuesMap.ContainsKey(dr.LT_UID)) ? new CustomFieldLookupTable(dr, new LookupTableDataSet.LookupTableTreesRow[0]) : new CustomFieldLookupTable(dr, ltValuesMap[dr.LT_UID].AsEnumerable()));
			}
			CustomFieldDefinitionCollection customFieldDefinitionCollection = new CustomFieldDefinitionCollection();
			customFieldDefinitionCollection.AddEnterpriseCFDefinitions(source.Select((EnterpriseCustomViewField entCFInfo) => new CustomFieldDefinition(entCFInfo, (entCFInfo.LookupTableUid.HasValue && lookupTableMap.ContainsKey(entCFInfo.LookupTableUid.Value)) ? lookupTableMap[entCFInfo.LookupTableUid.Value] : null)));
			return customFieldDefinitionCollection;
		}
	}

	public class HeaderInfo : IJsonSerializable
	{
		private Timesheet _timesheet;

		public Guid tsUid => _timesheet.TimesheetUid;

		public Guid ResUid => _timesheet.ResourceUid;

		public string ResName => _timesheet.ResourceName;

		public Guid? TimesheetManagerUid => _timesheet.ManagerUid;

		public int Status => (int)_timesheet.Status;

		public string TimesheetManagerName
		{
			get
			{
				if (_timesheet.ManagerName == null)
				{
					return _timesheet.GetResourceNameByUid(_timesheet.ManagerUid);
				}
				return _timesheet.ManagerName;
			}
		}

		public string TimesheetName => _timesheet.Name;

		public TimesheetEnum.EntryMode EntryMode => _timesheet.EntryMode;

		public bool ProjectManagerApprovalRequired { get; set; }

		public int TimephasedCount { get; set; }

		public bool TiedMode { get; set; }

		public bool UnverifiedAllowed { get; set; }

		public Guid UserGuid { get; set; }

		public bool HasApprovalAuthority { get; set; }

		public bool PeriodClosed { get; set; }

		public int UserRole { get; set; }

		public int FutureIndex { get; set; }

		public bool[] HasCaps { get; set; }

		public DateTime[] tpStartDates { get; set; }

		public double HoursPerDay { get; set; }

		public double HoursPerWeek { get; set; }

		public string ServerCurrency { get; set; }

		public decimal MinHoursPerTS { get; set; }

		public decimal MaxHoursPerTS { get; set; }

		public decimal MaxHoursPerDay { get; set; }

		public bool CanSelfAssignTasks { get; set; }

		public bool FixedApprovalRouting { get; set; }

		public string PeriodStartDate { get; set; }

		public string PeriodEndDate { get; set; }

		public bool CanUserRecall { get; set; }

		public bool HasNegativeActuals { get; set; }

		public string SubmittedTo { get; set; }

		public string ReviewedBy { get; set; }

		public string TotalWork { get; set; }

		public HeaderInfo(Timesheet timesheet)
		{
			_timesheet = timesheet;
		}

		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, (object)this);
		}
	}

	private enum FilterType
	{
		All,
		Overdue,
		NewlyAssigned,
		Completed,
		Incomplete
	}

	[DataContract]
	public class NewTask
	{
		[DataMember(IsRequired = false)]
		public Guid lineUid;

		[DataMember(IsRequired = false)]
		public Guid projUid;

		[DataMember(IsRequired = false)]
		public Guid taskUid;

		[DataMember(IsRequired = false)]
		public Guid assnUid;

		[DataMember(IsRequired = false)]
		public string taskName;

		[DataMember(IsRequired = false)]
		public string projName;

		[DataMember(IsRequired = false)]
		public string comment;

		[DataMember(IsRequired = false)]
		public int validationType;

		[DataMember(IsRequired = false)]
		public Guid catUid;

		[DataMember(IsRequired = false)]
		public int catType;

		[DataMember(IsRequired = false)]
		public string catName;
	}

	[DataContract]
	public class ViewOptions
	{
		public const string PlanningWindow = "PlanningWindow";

		[DataMember(IsRequired = false)]
		public int dateFormat;

		[DataMember(IsRequired = false)]
		public int durationFormat;

		[DataMember(IsRequired = false)]
		public int filterType;

		[DataMember(IsRequired = false)]
		public int workFormat;

		[DataMember(IsRequired = false)]
		public bool isReviewPage;

		[DataMember(IsRequired = false)]
		public List<NewTask> newTasks = new List<NewTask>();

		[DataMember(IsRequired = false)]
		public List<Guid> importTasks = new List<Guid>();

		[DataMember(IsRequired = false)]
		public List<Guid> removedLines = new List<Guid>();

		public static ViewOptions FromJson(string json)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ViewOptions));
			using MemoryStream stream = new MemoryStream(Encoding.Unicode.GetBytes(json));
			ViewOptions viewOptions = (ViewOptions)dataContractJsonSerializer.ReadObject(stream);
			viewOptions.newTasks = viewOptions.newTasks ?? new List<NewTask>();
			viewOptions.importTasks = viewOptions.importTasks ?? new List<Guid>();
			viewOptions.removedLines = viewOptions.removedLines ?? new List<Guid>();
			return viewOptions;
		}

		public string ToJson()
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ViewOptions));
			using MemoryStream memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, this);
			return Encoding.UTF8.GetString(memoryStream.ToArray());
		}
	}

	private enum LineType
	{
		Group = 10,
		Regular = 20,
		Admin = 30,
		Total = 40
	}

	private class TimesheetViewPropertyGroup : ViewPropertyGroup
	{
		public TimesheetViewPropertyGroup()
		{
			base.DividerPosition = 500;
		}
	}

	internal class StatusingField
	{
		public string FieldName;

		public uint Pid;

		public uint Type;

		public ConversionType ConversionType;

		private static Dictionary<string, StatusingField> statusmap;

		public StatusingField(string fieldName, uint pid, uint type, ConversionType conversionType)
		{
			FieldName = fieldName;
			Pid = pid;
			Type = type;
			ConversionType = conversionType;
		}

		static StatusingField()
		{
			statusmap = new Dictionary<string, StatusingField>();
			statusmap["ASSN_ACT_FINISH"] = new StatusingField("ASSN_ACT_FINISH", 251658257u, 3u, ConversionType.FinishDate);
			statusmap["ASSN_ACT_START"] = new StatusingField("ASSN_ACT_START", 251658256u, 3u, ConversionType.StartDate);
			statusmap["WASSN_ACTUALS_PENDING"] = new StatusingField("WASSN_ACTUALS_PENDING", 251658290u, 3u, ConversionType.Invalid);
			statusmap["ASSN_UID"] = new StatusingField("ASSN_UID", 251658241u, 3u, ConversionType.Guid);
			statusmap["ASSN_ACT_COST"] = new StatusingField("ASSN_ACT_COST", 251658263u, 3u, ConversionType.Cost);
			statusmap["ASSN_ACT_OVT_COST"] = new StatusingField("ASSN_ACT_OVT_COST", 251658264u, 3u, ConversionType.Cost);
			statusmap["ASSN_COST_IS_VALID"] = new StatusingField("ASSN_COST_IS_VALID", 251658268u, 3u, ConversionType.BOOL);
			statusmap["ASSN_OVT_COST"] = new StatusingField("ASSN_OVT_COST", 251658260u, 3u, ConversionType.Cost);
			statusmap["ASSN_REM_COST"] = new StatusingField("ASSN_REM_COST", 251658261u, 3u, ConversionType.Cost);
			statusmap["ASSN_REM_OVT_COST"] = new StatusingField("ASSN_REM_OVT_COST", 251658262u, 3u, ConversionType.Cost);
			statusmap["ASSN_COST"] = new StatusingField("ASSN_COST", 251658259u, 3u, ConversionType.Cost);
			statusmap["ASSN_DELAY"] = new StatusingField("ASSN_DELAY", 251658258u, 3u, ConversionType.Duration);
			statusmap["ASSN_FINISH_DATE"] = new StatusingField("ASSN_FINISH_DATE", 251658253u, 3u, ConversionType.FinishDate);
			statusmap["ASSN_IS_CONFIRMED"] = new StatusingField("ASSN_IS_CONFIRMED", 251658295u, 3u, ConversionType.BOOL);
			statusmap["WASSN_DELETED_IN_PROJ"] = new StatusingField("WASSN_DELETED_IN_PROJ", 251658288u, 3u, ConversionType.BOOL);
			statusmap["WASSN_UPDATE_CONFLICT"] = new StatusingField("WASSN_UPDATE_CONFLICT", 251658292u, 3u, ConversionType.BOOL);
			statusmap["WASSN_IS_NEW_ASSN"] = new StatusingField("WASSN_IS_NEW_ASSN", 251658289u, 3u, ConversionType.BOOL);
			statusmap["ASSN_RESPONSE_PENDING"] = new StatusingField("ASSN_RESPONSE_PENDING", 251658298u, 3u, ConversionType.BOOL);
			statusmap["WASSN_MGR_UPDATED"] = new StatusingField("WASSN_MGR_UPDATED", 251658291u, 3u, ConversionType.BOOL);
			statusmap["ASSN_LEVELING_DELAY"] = new StatusingField("ASSN_LEVELING_DELAY", 251658284u, 3u, ConversionType.Duration);
			statusmap["WRES_UID_MANAGER"] = new StatusingField("WRES_UID_MANAGER", 251658245u, 3u, ConversionType.Guid);
			statusmap["TASK_NAME"] = new StatusingField("TASK_NAME", 251658273u, 3u, ConversionType.String);
			statusmap["WASSN_IS_NEW_ASSN"] = new StatusingField("WASSN_IS_NEW_ASSN", 251658297u, 3u, ConversionType.BOOL);
			statusmap["RES_UID_OWNER"] = new StatusingField("RES_UID_OWNER", 251658296u, 3u, ConversionType.Guid);
			statusmap["ASSN_PCT_WORK_COMPLETE"] = new StatusingField("ASSN_PCT_WORK_COMPLETE", 251658274u, 3u, ConversionType.Percent);
			statusmap["PROJ_UID"] = new StatusingField("PROJ_UID", 251658244u, 3u, ConversionType.Guid);
			statusmap["ASSN_COST_RATE_TABLE"] = new StatusingField("ASSN_COST_RATE_TABLE", 251658272u, 3u, ConversionType.RateTable);
			statusmap["WASSN_REMOVED_BY_RES"] = new StatusingField("WASSN_REMOVED_BY_RES", 251658293u, 3u, ConversionType.BOOL);
			statusmap["ASSN_RESUME_DATE"] = new StatusingField("ASSN_RESUME_DATE", 251658255u, 3u, ConversionType.StartDate);
			statusmap["RES_UID"] = new StatusingField("RES_UID", 251658243u, 3u, ConversionType.Guid);
			statusmap["ASSN_START_DATE"] = new StatusingField("ASSN_START_DATE", 251658252u, 3u, ConversionType.StartDate);
			statusmap["ASSN_STOP_DATE"] = new StatusingField("ASSN_STOP_DATE", 251658254u, 3u, ConversionType.FinishDate);
			statusmap["WASSN_COMMENTS"] = new StatusingField("WASSN_COMMENTS", 251658287u, 3u, ConversionType.String);
			statusmap["TASK_UID"] = new StatusingField("TASK_UID", 251658242u, 3u, ConversionType.Guid);
			statusmap["WASSN_UPDATE_TRACKING_MODE"] = new StatusingField("WASSN_UPDATE_TRACKING_MODE", 251658280u, 3u, ConversionType.Invalid);
			statusmap["ASSN_UNITS"] = new StatusingField("ASSN_UNITS", 251658275u, 3u, ConversionType.Units);
			statusmap["WASSN_SEND_UPDATE_NEEDED"] = new StatusingField("WASSN_SEND_UPDATE_NEEDED", 251658286u, 3u, ConversionType.BOOL);
			statusmap["ASSN_ACT_WORK"] = new StatusingField("ASSN_ACT_WORK", 251658250u, 3u, ConversionType.Work);
			statusmap["ASSN_ACT_OVT_WORK"] = new StatusingField("ASSN_ACT_OVT_WORK", 251658251u, 3u, ConversionType.Work);
			statusmap["ASSN_OVT_WORK"] = new StatusingField("ASSN_OVT_WORK", 251658247u, 3u, ConversionType.Work);
			statusmap["ASSN_REG_WORK"] = new StatusingField("ASSN_REG_WORK", 251658282u, 3u, ConversionType.Work);
			statusmap["ASSN_REM_WORK"] = new StatusingField("ASSN_REM_WORK", 251658248u, 3u, ConversionType.Work);
			statusmap["ASSN_REM_OVT_WORK"] = new StatusingField("ASSN_REM_OVT_WORK", 251658249u, 3u, ConversionType.Work);
			statusmap["ASSN_WORK"] = new StatusingField("ASSN_WORK", 251658246u, 3u, ConversionType.Work);
			statusmap["TASK_ACT_FINISH"] = new StatusingField("TASK_ACT_FINISH", 184549391u, 1u, ConversionType.FinishDate);
			statusmap["TASK_ACT_START"] = new StatusingField("TASK_ACT_START", 184549390u, 1u, ConversionType.StartDate);
			statusmap["TASK_IS_ROLLUP_ASSN"] = new StatusingField("TASK_IS_ROLLUP_ASSN", 184549413u, 1u, ConversionType.BOOL);
			statusmap["TASK_CAL_UID"] = new StatusingField("TASK_CAL_UID", 184549378u, 1u, ConversionType.Guid);
			statusmap["TASK_CONSTRAINT_DATE"] = new StatusingField("TASK_CONSTRAINT_DATE", 184549393u, 1u, ConversionType.Date);
			statusmap["TASK_CONSTRAINT_TYPE"] = new StatusingField("TASK_CONSTRAINT_TYPE", 184549379u, 1u, ConversionType.ConstraintType);
			statusmap["TASK_ACT_COST"] = new StatusingField("TASK_ACT_COST", 184549399u, 1u, ConversionType.Cost);
			statusmap["TASK_ACT_OVT_COST"] = new StatusingField("TASK_ACT_OVT_COST", 184549400u, 1u, ConversionType.Cost);
			statusmap["TASK_COST_IS_VALID"] = new StatusingField("TASK_COST_IS_VALID", 184549409u, 1u, ConversionType.BOOL);
			statusmap["TASK_OVT_COST"] = new StatusingField("TASK_OVT_COST", 184549396u, 1u, ConversionType.Cost);
			statusmap["TASK_REM_COST"] = new StatusingField("TASK_REM_COST", 184549397u, 1u, ConversionType.Cost);
			statusmap["TASK_REM_OVT_COST"] = new StatusingField("TASK_REM_OVT_COST", 184549398u, 1u, ConversionType.Cost);
			statusmap["TASK_COST"] = new StatusingField("TASK_COST", 184549395u, 1u, ConversionType.Cost);
			statusmap["TASK_DEADLINE"] = new StatusingField("TASK_DEADLINE", 184549394u, 1u, ConversionType.FinishDate);
			statusmap["TASK_ACT_DUR"] = new StatusingField("TASK_ACT_DUR", 184549406u, 1u, ConversionType.Duration);
			statusmap["TASK_LEVELING_DELAY"] = new StatusingField("TASK_LEVELING_DELAY", 184549392u, 1u, ConversionType.Duration);
			statusmap["TASK_SCHED_DUR_FMT"] = new StatusingField("TASK_SCHED_DUR_FMT", 184549450u, 1u, ConversionType.Invalid);
			statusmap["TASK_REM_DUR"] = new StatusingField("TASK_REM_DUR", 184549407u, 1u, ConversionType.Duration);
			statusmap["TASK_SCHED_DUR"] = new StatusingField("TASK_SCHED_DUR", 184549443u, 1u, ConversionType.Duration);
			statusmap["TASK_SCHED_FINISH"] = new StatusingField("TASK_SCHED_FINISH", 184549442u, 1u, ConversionType.FinishDate);
			statusmap["TASK_FIXED_COST"] = new StatusingField("TASK_FIXED_COST", 184549401u, 1u, ConversionType.Cost);
			statusmap["TASK_FIXED_COST_ACCRUAL"] = new StatusingField("TASK_FIXED_COST_ACCRUAL", 184549402u, 1u, ConversionType.Accrual);
			statusmap["TASK_IS_MARKED"] = new StatusingField("TASK_IS_MARKED", 184549421u, 1u, ConversionType.BOOL);
			statusmap["TASK_OPTINDX"] = new StatusingField("TASK_OPTINDX", 184549404u, 1u, ConversionType.Invalid);
			statusmap["TASK_OUTLINE_NUM"] = new StatusingField("TASK_OUTLINE_NUM", 184549424u, 1u, ConversionType.String);
			statusmap["TASK_PARENT_UID"] = new StatusingField("TASK_PARENT_UID", 184549420u, 1u, ConversionType.Guid);
			statusmap["TASK_PCT_COMP"] = new StatusingField("TASK_PCT_COMP", 184549410u, 1u, ConversionType.Percent);
			statusmap["TASK_PCT_WORK_COMP"] = new StatusingField("TASK_PCT_WORK_COMP", 184549411u, 1u, ConversionType.Percent);
			statusmap["TASK_PHY_PCT_COMP"] = new StatusingField("TASK_PHY_PCT_COMP", 184549412u, 1u, ConversionType.Percent);
			statusmap["TASK_PUBLISHED_UID"] = new StatusingField("TASK_PUBLISHED_UID", 184549419u, 1u, ConversionType.Guid);
			statusmap["TASK_RTF_NOTES"] = new StatusingField("TASK_RTF_NOTES", 184549418u, 1u, ConversionType.Invalid);
			statusmap["TASK_RESUME_DATE"] = new StatusingField("TASK_RESUME_DATE", 184549389u, 1u, ConversionType.StartDate);
			statusmap["TASK_SCHED_START"] = new StatusingField("TASK_SCHED_START", 184549441u, 1u, ConversionType.StartDate);
			statusmap["TASK_STOP_DATE"] = new StatusingField("TASK_STOP_DATE", 184549388u, 1u, ConversionType.FinishDate);
			statusmap["TASK_UID"] = new StatusingField("TASK_UID", 184549377u, 1u, ConversionType.Guid);
			statusmap["TASK_ID"] = new StatusingField("TASK_ID", 184549425u, 1u, ConversionType.Number);
			statusmap["TASK_TYPE"] = new StatusingField("TASK_TYPE", 184549417u, 1u, ConversionType.Invalid);
			statusmap["TASK_WINPROJ_UNIQUE_ID"] = new StatusingField("TASK_WINPROJ_UNIQUE_ID", 184549428u, 1u, ConversionType.Number);
			statusmap["TASK_ACT_WORK"] = new StatusingField("TASK_ACT_WORK", 184549384u, 1u, ConversionType.Work);
			statusmap["TASK_ACT_OVT_WORK"] = new StatusingField("TASK_ACT_OVT_WORK", 184549385u, 1u, ConversionType.Work);
			statusmap["TASK_OVT_WORK"] = new StatusingField("TASK_OVT_WORK", 184549381u, 1u, ConversionType.Work);
			statusmap["TASK_REG_WORK"] = new StatusingField("TASK_REG_WORK", 184549415u, 1u, ConversionType.Work);
			statusmap["TASK_REM_WORK"] = new StatusingField("TASK_REM_WORK", 184549382u, 1u, ConversionType.Work);
			statusmap["TASK_REM_OVT_WORK"] = new StatusingField("TASK_REM_OVT_WORK", 184549383u, 1u, ConversionType.Work);
			statusmap["TASK_WORK"] = new StatusingField("TASK_WORK", 184549380u, 1u, ConversionType.Work);
		}

		public static bool TryGetValue(string fieldName, out StatusingField field)
		{
			return statusmap.TryGetValue(fieldName, out field);
		}
	}

	private const string ErrorTag = "Timesheet";

	private readonly DateTime _minDate = new DateTime(1984, 1, 1);

	private readonly DateTime _maxDate = new DateTime(2149, 12, 31, 23, 59, 59);

	public Lazy<Admin> _adminBO;

	private Dictionary<Tuple<Guid, Guid>, bool> approvalAuthorities = new Dictionary<Tuple<Guid, Guid>, bool>();

	public TimeSheet(IPlatformContext context)
		: base(context)
	{
		Func<Admin> valueFactory = () => new Admin(_context);
		_adminBO = new Lazy<Admin>(valueFactory);
	}

	public bool TimesheetExists(Guid tsUid)
	{
		return _context.Dal.Operational.Timesheet.TimesheetExists(tsUid);
	}

	private bool CanUserReadTimesheet(Timesheet timesheet)
	{
		if (timesheet.ResourceUid == _context.ResId || _context.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ViewResourceTimesheet] || _context.Security.GetResourcePermissions(timesheet.ResourceUid)[PSSecurityCategoryPermission.AdjustTimesheet] || CanResourceAcceptTimesheets(_context, _context.ResId))
		{
			return true;
		}
		Func<bool> func = delegate
		{
			if (!timesheet.Settings.AdminSettings.PMCoordinationEnabled)
			{
				return false;
			}
			if (!_context.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ApproveProjectTimesheetLine])
			{
				return false;
			}
			DataSet dataSet = _context.Dal.Operational.Timesheet.CheckProjectTimesheetLinesPermissions(_context.EncodedClaims, _context.ResId, timesheet.TimesheetUid);
			return dataSet.Tables[0].Rows.Count > 0;
		};
		bool flag = func();
		if (!flag)
		{
			_context.Error.AddGeneralErrorTag(653456u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
		}
		return flag;
	}

	public DataSet ReadCurrentAssignments(Guid tsUID)
	{
		DataSet dataSet = (UseDuplicatesRemovedFromProjectsInTimesheet() ? _context.Dal.Operational.Timesheet.GetAssignmentToAddToTimesheetByResUid(_context.ResId, tsUID) : _context.Dal.Operational.Timesheet.GetAssnToAddToTimesheetByResUid(_context.ResId, tsUID));
		if (dataSet != null && dataSet.Tables[0] != null)
		{
			ValueLocalizer localizer = TaskHierarchyLocalizer.GetInstance(_context).Localizer;
			dataSet.Tables[0].Rows.OfType<DataRow>().Apply(delegate(DataRow dr)
			{
				dr["TASK_HIERARCHY"] = localizer.Invoke(dr, (object)dr.Field<string>("TASK_HIERARCHY"));
			});
		}
		return dataSet;
	}

	public TimesheetListDataSet ReadTimesheetList(Guid resUID, DateTime startDate, DateTime finishDate, int select)
	{
		ReadTimesheetListSecurityCheck(resUID, select);
		if (startDate > finishDate)
		{
			_context.Error.SendTraceTag(1718576694u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "ReadTimesheetList. An invalid date range was specified, the start date {0} is later than finish date {1}.", startDate, finishDate);
			_context.Error.AddGeneralErrorTag(926366056u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetInvalidDateRange);
		}
		TimesheetListDataSet timesheetListDataSet = null;
		if (!_context.Error.HasErrors)
		{
			timesheetListDataSet = (((select & 0x40) == 0) ? _context.Dal.Operational.Timesheet.ReadTimeSheetsBetweenDates(resUID, startDate, finishDate, select) : _context.Dal.Operational.Timesheet.ReadTimeSheetsBetweenDates(_context.ResId, startDate, finishDate, select));
			if (!_context.Error.HasErrors)
			{
				QueryAndAddJobStatusColumn(timesheetListDataSet);
			}
		}
		if (!_context.Error.HasErrors)
		{
			return timesheetListDataSet;
		}
		return null;
	}

	public TimesheetDataSet ReadTimesheetByPeriod(Guid resUID, Guid periodUID, TimesheetEnum.Navigation select)
	{
		ReadTimesheetDaysOffSecurityCheck(resUID, null, null);
		TimesheetDataSet timesheetDataSet = null;
		if (!_context.Error.HasErrors)
		{
			Guid[] tsUIDs = null;
			QueueStatusDataSet qStatusDS = null;
			DataSet dataSet = _context.Dal.Operational.Timesheet.ReadTimeSheetUidByResPeriodUID(resUID, periodUID, (int)select);
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				return new TimesheetDataSet();
			}
			Guid timesheetUid = dataSet.Tables[0].Rows[0].Field<Guid>("TS_UID");
			Timesheet timesheet = new TimesheetLoaderForGrid(_context, timesheetUid, null).Load();
			timesheetDataSet = timesheet.GetDataSet();
			RemoveExtraTables(timesheetDataSet);
			QueryJobStatus(timesheetDataSet, out tsUIDs, out qStatusDS);
			if (!_context.Error.HasErrors)
			{
				AddJobStatusColumn(timesheetDataSet, tsUIDs, qStatusDS);
			}
		}
		if (!_context.Error.HasErrors)
		{
			return timesheetDataSet;
		}
		return null;
	}

	private void RemoveIfExists(TimesheetDataSet tsDs, string tableName)
	{
		if (tsDs.Tables.Contains(tableName))
		{
			tsDs.Tables.Remove(tableName);
		}
	}

	private void RemoveExtraTables(TimesheetDataSet tsDs)
	{
		RemoveIfExists(tsDs, "Assignments");
		RemoveIfExists(tsDs, "Tasks");
		RemoveIfExists(tsDs, "Admin");
		RemoveIfExists(tsDs, "Auditor");
		RemoveIfExists(tsDs, "LineApprovalAuthority");
		RemoveIfExists(tsDs, "NewAssignments");
		RemoveIfExists(tsDs, "LineClass");
		RemoveIfExists(tsDs, "Managers");
		tsDs.AcceptChanges();
	}

	public TimesheetDataSet ReadTimesheet(Guid tsUID)
	{
		Timesheet timesheet = new TimesheetLoaderForGrid(_context, tsUID, null).Load();
		if (timesheet == null || !CanUserReadTimesheet(timesheet) || _context.Error.HasErrors)
		{
			return null;
		}
		TimesheetDataSet dataSet = timesheet.GetDataSet();
		RemoveExtraTables(dataSet);
		Guid[] tsUIDs = null;
		QueueStatusDataSet qStatusDS = null;
		QueryJobStatus(dataSet, out tsUIDs, out qStatusDS);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		AddJobStatusColumn(dataSet, tsUIDs, qStatusDS);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return dataSet;
	}

	public ResourceDataSet ReadTimesheetApprovers(Guid tsUID)
	{
		return _context.Dal.Operational.Timesheet.ReadTimesheetApprovers(tsUID);
	}

	public TimesheetListDataSet ReadResourceLateTimesheets(DateTime date)
	{
		TimesheetListDataSet timesheetListDataSet = null;
		timesheetListDataSet = _context.Dal.Operational.Timesheet.ReadResourceLateTimesheets(_context.ResId, date);
		if (!_context.Error.HasErrors)
		{
			QueryAndAddJobStatusColumn(timesheetListDataSet);
		}
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return timesheetListDataSet;
	}

	public TimeSheetSettingsAndPeriodDataSet ReadTimeSheetSettingsAndPeriod(Guid? requestedTimeSheetUid, Guid? requestedTimePeriodUid, DateTime? requestedDate)
	{
		return _context.Dal.Operational.Timesheet.ReadTimeSheetSettingsAndPeriodData(requestedTimeSheetUid, requestedTimePeriodUid, requestedDate, _context.ResId);
	}

	public TimesheetListDataSet ReadLateTimesheets(DateTime date)
	{
		TimesheetListDataSet timesheetListDataSet = null;
		timesheetListDataSet = ReadLateTimesheetsTyped(_context.ResId, date);
		if (!_context.Error.HasErrors)
		{
			QueryAndAddJobStatusColumn(timesheetListDataSet);
		}
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return timesheetListDataSet;
	}

	public DataSet GetResourceTimesheetMgr(Guid resUID)
	{
		if (resUID != _context.ResId && !_context.Security.AccessCheckResource(PSSecurityCategoryPermission.AdjustTimesheet, resUID))
		{
			_context.Error.AddGeneralErrorTag(947153780u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		return _context.Dal.Operational.Timesheet.GetResourceTimesheetMgr(resUID);
	}

	private void DeleteTimesheets(IEnumerable<Guid> tsUids, bool isCleanUp)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet Delete batch");
		try
		{
			bool canCleanUp = _context.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.CleanupProjectServerDatabase];
			Dictionary<Guid, Guid> tsToDelete = new Dictionary<Guid, Guid>();
			ServerEventManager sem = ServerEventManager.GetServerEventManager(_context);
			DataSet dataSet = _context.Dal.Operational.Timesheet.ReadMinimalTimesheets(tsUids.ToSet());
			IDictionary<Guid, DataRow> tsLookup = dataSet.Tables["Timesheets"].BuildIndex((DataRow row) => row.Field<Guid>("TS_UID"));
			foreach (Guid tsUid in tsUids)
			{
				if (!tsLookup.ContainsKey(tsUid))
				{
					_context.Error.AddGeneralErrorTag(1070659u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralItemDoesNotExist);
				}
			}
			dataSet.Tables["Timesheets"].Rows.OfType<DataRow>().Apply(delegate(DataRow row)
			{
				Guid guid3 = row.Field<Guid>("TS_UID");
				Guid guid4 = row.Field<Guid>("RES_UID");
				if (!canCleanUp && !(guid4 == _context.ResId))
				{
					_context.Error.SendTraceTag(653457u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Resource {0} can not delete timesheet {1}", _context.ResId, guid3);
					_context.Error.AddGeneralErrorTag(653458u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
				}
				else
				{
					if (!isCleanUp)
					{
						TimesheetEnum.Status status = (TimesheetEnum.Status)row.Field<byte>("TS_STATUS_ENUM");
						if (status != TimesheetEnum.Status.InProgress && status != TimesheetEnum.Status.Rejected)
						{
							_context.Error.SendTraceTag(653459u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Unable to delete timesheet {0} because it is currently in the {1} state. In order to be deleted a timesheet must either be in the InProgress or Rejected state.", guid3, status);
							_context.Error.AddGeneralErrorTag(653460u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetIncorrectMode, (int)status);
							return;
						}
					}
					TimesheetPreDeleteEventArgs e = new TimesheetPreDeleteEventArgs(guid3);
					e = sem.Timesheet.FireDeleting(_context, e);
					if (e.Cancel)
					{
						ProcessPreEventFailure(guid3);
					}
					else
					{
						tsToDelete.Add(guid3, guid4);
					}
				}
			});
			if (!tsToDelete.Any())
			{
				return;
			}
			tsToDelete.Apply(delegate(KeyValuePair<Guid, Guid> item)
			{
				TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
				timesheetDataSet.Headers.ImportRow(tsLookup[item.Key]);
				TimeSheetNonWorkingTime.GetInstance(_context, timesheetDataSet).RemoveExceptions();
			});
			string source = (isCleanUp ? "DBCleanup" : "ManageTimesheets");
			Guid guid = tsToDelete.Keys.First();
			Guid guid2 = tsToDelete[guid];
			ProjectUsageLogging.ProjectUsageLogTag(6137030u, ULSCat.msoulscat_PS_ProjectTimesheet, _context, ProjectUsageLogging.Action.Delete, ProjectUsageLogging.Entity.Timesheet, source, guid, "ResUid", guid2, "TimesDeletedCount", tsToDelete.Count);
			try
			{
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)204, (ProjectEntity)25);
				_context.Dal.Transact(delegate
				{
					_context.Dal.Operational.Timesheet.DeleteTimesheets(tsToDelete.Keys.ToSet());
				});
				ProjectUsageLogging.ProjectUsageSuccessLogTag(6137031u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Delete, ProjectUsageLogging.Entity.Timesheet, source);
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(653461u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.High, "Exception occurred while deleting timesheets {0}", ex);
				_context.Error.AddGeneralErrorTag(653462u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralUnhandledException);
				string failureInformation = $"Exception occurred while deleting timesheets {ex.GetMessageForULS()}";
				ProjectUsageLogging.ProjectUsageFailureLogTag(6137032u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Delete, ProjectUsageLogging.Entity.Timesheet, source, failureInformation);
				throw;
			}
			tsToDelete.Apply(delegate(KeyValuePair<Guid, Guid> item)
			{
				sem.Timesheet.FireDeleted(_context, new TimesheetPostEventArgs(item.Key));
				QueueSystem.SendTimesheetDeleteMessage(_context, item.Key);
				QueueSystem.SendReportingResourceChanged(_context, item.Value, ReportingResourceChangeType.All, ReportingChangeType.Alter);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SpoofQueueMessage(Guid jobUid, Guid correlationUid, QueueConstants.QueueMsgType messageType)
	{
		Sender queueSender = new QueueSystem(_context).GetQueueSender();
		queueSender.BeginMessageGroup(messageType, QueueConstants.QueueMsgPriority.StandardPriority, correlationUid, jobUid);
		queueSender.EndMessageGroup();
	}

	public void QueueDeleteTimesheet(Guid jobUID, Guid tsUID)
	{
		_context.Error.SendTraceTag(947153783u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start QueueDeleteTimesheet(jobUID='{0}', tsUID='{1}') by resource '{2}'.", new object[3] { jobUID, tsUID, _context.ResId }));
		DeleteTimesheets(new Guid[1] { tsUID }, isCleanUp: false);
		SpoofQueueMessage(jobUID, tsUID, QueueConstants.QueueMsgType.TimesheetDelete);
		_context.Error.SendTraceTag(947153784u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End QueueDeleteTimesheet(jobUID='{0}', tsUID='{1}') by resource '{2}'.", new object[3] { jobUID, tsUID, _context.ResId }));
	}

	public void SubmitTimesheet(Guid tsUID, Guid nextApproverUID, string comment)
	{
		Timesheet timesheet = new TimesheetLoaderForPSI(_context, tsUID).Load();
		if (timesheet == null)
		{
			_context.Error.AddGeneralErrorTag(653463u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralItemDoesNotExist);
		}
		else
		{
			timesheet.Submit(nextApproverUID, comment);
		}
	}

	public void QueueSubmitTimesheet(Guid jobUID, Guid tsUID, Guid approverUID, string comment)
	{
		_context.Error.SendTraceTag(947153968u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start QueueSubmitTimesheet(jobUID='{0}', tsUID='{1}', approverUID='{2}') by resource '{3}'.", jobUID, tsUID, approverUID, _context.ResId));
		SubmitTimesheet(tsUID, approverUID, comment);
		SpoofQueueMessage(jobUID, tsUID, QueueConstants.QueueMsgType.TimesheetSubmit);
		_context.Error.SendTraceTag(947153969u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End QueueSubmitTimesheet(jobUID='{0}', tsUID='{1}', approverUID='{2}') by resource '{3}'.", jobUID, tsUID, approverUID, _context.ResId));
	}

	public static bool IsProjectManagerCoordinationRequired(ReadOnlyServerSettings serverSettings)
	{
		if (!serverSettings.IsNull("WADMIN_TS_PROJECT_MANAGER_COORDINATION"))
		{
			return serverSettings.GetValue<bool>("WADMIN_TS_PROJECT_MANAGER_COORDINATION");
		}
		return false;
	}

	public static bool IsTiedModeEnabled(ReadOnlyServerSettings serverSettings)
	{
		if (!serverSettings.IsNull("WADMIN_TS_TIED_MODE"))
		{
			return serverSettings.GetValue<bool>("WADMIN_TS_TIED_MODE");
		}
		return false;
	}

	public void UpdateCurrentTimesheetViewSet()
	{
		Guid currentTimesheetViewUid = ((!UpdateCurrentTimesheetViewSetDatabaseUpgrade.IsInstalled(_context.Dal)) ? _context.Dal.Operational.Timesheet.UpdateCurrentTimesheetViewSet_Obsolete() : _context.Dal.Operational.Timesheet.UpdateCurrentTimesheetViewSet());
		new Admin(_context).SetCurrentTimesheetViewUid(currentTimesheetViewUid);
	}

	public void QueueReviewTimesheet(Guid jobUID, Guid tsUID, Guid nextApproverUID, string comment, TimesheetEnum.Action action)
	{
		_context.Error.SendTraceTag(947153972u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start QueueReviewTimesheet(jobUID='{0}', tsUID='{1}', nextApproverUID='{2}', action={3}) by resource '{4}'.", jobUID, tsUID, nextApproverUID, action, _context.ResId));
		ReviewTimesheets(new Guid[1] { tsUID }, nextApproverUID, comment, action);
		SpoofQueueMessage(jobUID, tsUID, QueueConstants.QueueMsgType.TimesheetReview);
		_context.Error.SendTraceTag(947153973u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End QueueReviewTimesheet(jobUID='{0}', tsUID='{1}', nextApproverUID='{2}', action={3}) by resource '{4}'.", jobUID, tsUID, nextApproverUID, action, _context.ResId));
	}

	public static bool CanResourceAcceptTimesheets(IPlatformContext context, Guid resourceUid)
	{
		return context.Dal.Operational.Timesheet.ReadTimesheetManagers().TimesheetManagers.Rows.OfType<TimesheetManagersDataSet.TimesheetManagersRow>().Any((TimesheetManagersDataSet.TimesheetManagersRow row) => row.RES_UID == resourceUid);
	}

	internal IEnumerable<Guid> ReviewTimesheets(IEnumerable<Guid> tsUids, Guid nextApproverUid, string comment, TimesheetEnum.Action action)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet Review batch");
		try
		{
			if (action != TimesheetEnum.Action.Approve && action != TimesheetEnum.Action.Reject)
			{
				_context.Error.SendTraceTag(653464u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Unable to review timesheets, specified action ({0}) must be either approve or reject.", action);
				_context.Error.AddGeneralErrorTag(653465u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperation);
				throw new InvalidOperationException("Review action must be Approve or Reject");
			}
			HashSet<Guid> canceledApprovals = new HashSet<Guid>();
			Dictionary<Guid, Guid> nextApprovers = new Dictionary<Guid, Guid>();
			Dictionary<Guid, string> comments = new Dictionary<Guid, string>();
			ServerEventManager sem = ServerEventManager.GetServerEventManager(_context);
			tsUids.Apply(delegate(Guid tsUid)
			{
				TimesheetPreReviewEventArgs e = new TimesheetPreReviewEventArgs(tsUid, _context.ResId, nextApproverUid, comment, action);
				e = sem.Timesheet.FireReviewing(_context, e);
				if (e.Cancel)
				{
					ProcessPreEventFailure(tsUid);
					canceledApprovals.Add(tsUid);
				}
				nextApprovers[tsUid] = e.NextApproverUID;
				comments[tsUid] = e.Comment;
			});
			tsUids = tsUids.SkipWhile((Guid tsUid) => canceledApprovals.Contains(tsUid));
			if (!tsUids.Any())
			{
				return new List<Guid>();
			}
			HashSet<Guid> validApprovers = (from row in _context.Dal.Operational.Timesheet.ReadTimesheetManagers().TimesheetManagers.Rows.OfType<TimesheetManagersDataSet.TimesheetManagersRow>()
				where row.RES_IS_ACTIVE
				select row.RES_UID).ToSet();
			Dictionary<Guid, TimesheetEnum.Status> reviewedTimesheets = new Dictionary<Guid, TimesheetEnum.Status>();
			bool canAccept = validApprovers.Contains(_context.ResId);
			_context.Dal.Transact(delegate
			{
				DataSet dataSet = _context.Dal.Operational.Timesheet.ReadMinimalTimesheets(tsUids.ToSet());
				IDictionary<Guid, IGrouping<Guid, DataRow>> actions = dataSet.Tables["Actions"].BuildChainedIndex((DataRow row) => row.Field<Guid>("TS_UID"));
				ISqlBatchRequest batch = _context.Dal.GetSqlBatchRequest("ReviewTimesheets");
				bool requestsPending = false;
				dataSet.Tables["Timesheets"].Rows.OfType<DataRow>().Apply(delegate(DataRow row)
				{
					TimesheetEnum.Status status = (TimesheetEnum.Status)row.Field<byte>("TS_STATUS_ENUM");
					Guid guid = row.Field<Guid>("RES_UID");
					Guid timesheetUid = row.Field<Guid>("TS_UID");
					ProjectUsageLogging.ProjectUsageLogTag(6137033u, ULSCat.msoulscat_PS_ProjectTimesheet, _context, ProjectUsageLogging.Action.Approve, ProjectUsageLogging.Entity.Timesheet, "Approvals", timesheetUid, "TimesheetAction", action);
					if (status != TimesheetEnum.Status.Submitted && status != TimesheetEnum.Status.Acceptable)
					{
						_context.Error.SendTraceTag(653466u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Unable to review timesheet {0}, the timesheet state ({1}) must be either submitted or acceptable.", timesheetUid, status);
						_context.Error.AddGeneralErrorTag(653467u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetIncorrectMode, status);
						ProjectUsageLogging.ProjectUsageExpectedErrorTag(6137034u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Approve, ProjectUsageLogging.Entity.Timesheet, "PSI", "Timesheet is not in state sumitted or acceptable.");
					}
					else
					{
						bool flag = true;
						Guid approverUid = _context.ResId;
						if (row.Field<Guid?>("RES_TIMESHEET_MGR_UID") != guid)
						{
							if (!canAccept)
							{
								_context.Error.AddGeneralErrorTag(895903849u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
								ProjectUsageLogging.ProjectUsageExpectedErrorTag(6137035u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Approve, ProjectUsageLogging.Entity.Timesheet, "PSI", "Reviewer is not owner or timesheet manager.");
								return;
							}
							flag = HasApprovalAuthority(guid);
						}
						else
						{
							approverUid = guid;
						}
						if (action == TimesheetEnum.Action.Approve && !flag && actions[timesheetUid].Any((DataRow act) => nextApprovers[timesheetUid] == act.Field<Guid>("RES_UID")))
						{
							_context.Error.SendTraceTag(653468u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Resource {0} is listed as next approver for timesheet {1}. Timesheet owner or previous approvers cannot be approver", nextApprovers[timesheetUid], timesheetUid);
							_context.Error.AddGeneralErrorTag(653469u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetInvalidApprover);
							ProjectUsageLogging.ProjectUsageExpectedErrorTag(6137036u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Approve, ProjectUsageLogging.Entity.Timesheet, "PSI", "Resource is listed as approver. Timesheet owner or previous approvers cannot be approver.");
						}
						else
						{
							status = ((action == TimesheetEnum.Action.Approve) ? TimesheetEnum.Status.Approved : TimesheetEnum.Status.Rejected);
							if (action == TimesheetEnum.Action.Approve && !flag)
							{
								if (!validApprovers.Contains(nextApprovers[timesheetUid]))
								{
									_context.Error.SendTraceTag(1372835u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "TimesheetReviewing specified a next approver of {0}, but that resource is not a Timesheet Manager.", nextApprovers[timesheetUid]);
									_context.Error.AddGeneralErrorTag(1372864u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetInvalidApprover);
									ProjectUsageLogging.ProjectUsageExpectedErrorTag(6137037u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Approve, ProjectUsageLogging.Entity.Timesheet, "PSI", "Approver is not a timesheet manager.");
									return;
								}
								status = TimesheetEnum.Status.Acceptable;
								_context.Dal.Operational.Timesheet.CreateTimesheetAction(batch, timesheetUid, null, nextApprovers[timesheetUid], 1, DateTime.UtcNow, comments[timesheetUid], -1, isHistory: false);
							}
							_context.Error.SendTraceTag(24940566u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "ReviewTimesheets changes status for timesheet {0} to {1}", timesheetUid, status);
							_context.Dal.Operational.Timesheet.ReviewTimesheet(batch, timesheetUid, approverUid, System.Convert.ToByte(status), System.Convert.ToByte(action), comments[timesheetUid], clearActions: false);
							reviewedTimesheets[timesheetUid] = status;
							requestsPending = true;
							ProjectUsageLogging.ProjectUsageSuccessLogTag(6137038u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Approve, ProjectUsageLogging.Entity.Timesheet, "Approvals");
						}
					}
				});
				if (requestsPending)
				{
					batch.ProcessRequests();
				}
			});
			reviewedTimesheets.Apply(delegate(KeyValuePair<Guid, TimesheetEnum.Status> reviewed)
			{
				_context.Error.SendTraceTag(20502594u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Changing status of timesheet {0} to {1}", reviewed.Key, reviewed.Value);
				sem.Timesheet.FireReviewed(_context, new TimesheetPostEventArgs(reviewed.Key));
				QueueSystem.SendTimesheetStatusChangeMessage(_context, reviewed.Key, reviewed.Value, DateTime.UtcNow, _context.ResId, _context.UserName);
			});
			return reviewedTimesheets.Keys;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void QueueRecallTimesheet(Guid jobUID, Guid tsUID)
	{
		_context.Error.SendTraceTag(947153976u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start QueueRecallTimesheet(jobUID='{0}', tsUID='{1}') by resource '{2}'.", new object[3] { jobUID, tsUID, _context.ResId }));
		RecallTimesheet(tsUID);
		SpoofQueueMessage(jobUID, tsUID, QueueConstants.QueueMsgType.TimesheetRecall);
		_context.Error.SendTraceTag(947153977u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End QueueRecallTimesheet(jobUID='{0}', tsUID='{1}') by resource '{2}'.", new object[3] { jobUID, tsUID, _context.ResId }));
	}

	internal void RecallTimesheet(Guid tsUid)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet Recall batch");
		try
		{
			_context.Error.SendTraceTag(947154017u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start RecallTimesheet(tsUid='{0}').", new object[1] { tsUid }));
			DataSet tsDs = _context.Dal.Operational.Timesheet.ReadMinimalTimesheets(new Guid[1] { tsUid }.ToSet());
			if (tsDs.Tables["Timesheets"] == null || tsDs.Tables["Timesheets"].Rows.Count == 0)
			{
				_context.Error.SendTraceTag(653470u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Timesheet {0} does not exist in the database.", tsUid);
				_context.Error.AddGeneralErrorTag(653471u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralItemDoesNotExist);
				return;
			}
			DataRow dataRow = tsDs.Tables["Timesheets"].Rows[0];
			TimeSheetRecallPermissions permissions = TimeSheetRecallPermissions.GetInstance(_context.ResId, dataRow, delegate
			{
				TimesheetDataSet.ActionsDataTable actions = new TimesheetDataSet.ActionsDataTable();
				tsDs.Tables["Actions"].Rows.OfType<DataRow>().Apply(delegate(DataRow row)
				{
					actions.ImportRow(row);
				});
				return actions;
			});
			if (!permissions.IsRecallAllowed)
			{
				TimesheetEnum.Status status = (TimesheetEnum.Status)dataRow.Field<byte>("TS_STATUS_ENUM");
				_context.Error.SendTraceTag(653472u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Resource {0} is unable to recall timesheet {1} in state {2}. {3}", _context.ResId, tsUid, status, permissions.ErrorExplanation);
				_context.Error.AddGeneralErrorTag(653473u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", permissions.LastError, permissions.ErrorParams);
				return;
			}
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			TimesheetPreRecallEventArgs e = new TimesheetPreRecallEventArgs(tsUid, _context.ResId);
			e = serverEventManager.Timesheet.FireRecalling(_context, e);
			if (_context.Error.HasErrors)
			{
				ProcessPreEventFailure(tsUid);
				return;
			}
			TimesheetEnum.Status reportingStatusMessage = TimesheetEnum.Status.InProgress;
			_context.Dal.Transact(delegate
			{
				if (permissions.IsResourceOwner)
				{
					ProjectUsageLogging.ProjectUsageLogTag(6137039u, ULSCat.msoulscat_PS_ProjectTimesheet, _context, ProjectUsageLogging.Action.Recall, ProjectUsageLogging.Entity.Timesheet, "RecallByOwner", tsUid);
					UpdateTimesheetStatusNoResult(tsUid, System.Convert.ToByte(TimesheetEnum.Status.InProgress), controlledByOwner: true);
					DeleteTimesheetActionByTsResUID(tsUid, null, Guid.Empty);
					reportingStatusMessage = TimesheetEnum.Status.InProgress;
					ProjectUsageLogging.ProjectUsageSuccessLogTag(6137040u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Recall, ProjectUsageLogging.Entity.Timesheet, "RecallByOwner");
				}
				else
				{
					ProjectUsageLogging.ProjectUsageLogTag(6137041u, ULSCat.msoulscat_PS_ProjectTimesheet, _context, ProjectUsageLogging.Action.Recall, ProjectUsageLogging.Entity.Timesheet, "RecallByManager", tsUid);
					DataSet dataSet = DeleteTimesheetActionByTsResUID(tsUid, null, _context.ResId);
					_context.Dal.Operational.Timesheet.CreateTimesheetAction(tsUid, null, _context.ResId, 1, DateTime.UtcNow, string.Empty, -1, isHistory: false);
					if ((int)dataSet.Tables[0].Rows[0]["TS_ACTION_LEVEL"] == 1)
					{
						UpdateTimesheetStatusNoResult(tsUid, System.Convert.ToByte(TimesheetEnum.Status.Submitted), controlledByOwner: true);
						reportingStatusMessage = TimesheetEnum.Status.Submitted;
					}
					else
					{
						UpdateTimesheetStatusNoResult(tsUid, System.Convert.ToByte(TimesheetEnum.Status.Acceptable), controlledByOwner: true);
						reportingStatusMessage = TimesheetEnum.Status.Acceptable;
					}
					ProjectUsageLogging.ProjectUsageSuccessLogTag(6137042u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Recall, ProjectUsageLogging.Entity.Timesheet, "RecallByManager");
				}
			});
			serverEventManager.Timesheet.FireRecalled(_context, new TimesheetPostEventArgs(tsUid));
			QueueSystem.SendTimesheetStatusChangeMessage(_context, tsUid, reportingStatusMessage, DateTime.UtcNow, _context.ResId, _context.UserName);
			_context.Error.SendTraceTag(947154018u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End RecallTimesheet(tsUid='{0}').", new object[1] { tsUid }));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void QueueUpdateTimesheet(Guid jobUID, Guid tsUID, TimesheetDataSet dsDelta)
	{
		_context.Error.SendTraceTag(947154019u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start QueueUpdateTimesheet(jobUID='{0}', tsUID='{1}') by resource '{2}'.", new object[3] { jobUID, tsUID, _context.ResId }));
		if (dsDelta != null)
		{
			dsDelta = (TimesheetDataSet)dsDelta.GetChanges();
			UpdateTimesheet(tsUID, dsDelta);
			if (!_context.Error.HasErrors)
			{
				SpoofQueueMessage(jobUID, tsUID, QueueConstants.QueueMsgType.TimesheetUpdate);
			}
			_context.Error.SendTraceTag(947154020u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End QueueUpdateTimesheet(jobUID='{0}', tsUID='{1}') by resource '{2}'.", new object[3] { jobUID, tsUID, _context.ResId }));
		}
	}

	private bool IsValidNewLine(TimesheetDataSet.LinesRow lineRow, TimesheetLineData lineData)
	{
		if (!Enum.IsDefined(typeof(TimesheetEnum.ValidationType), lineData.ValidationType))
		{
			_context.Error.AddRowErrorTag(653474u, ULSCat.msoulscat_PS_ProjectTimesheet, lineRow, PSErrorID.GeneralInvalidColumnValue, "TS_LINE_VALIDATION_TYPE");
			return false;
		}
		if (lineData.ValidationType != TimesheetEnum.ValidationType.Unverified && !Enum.IsDefined(typeof(TimesheetEnum.LineStatus), lineData.ApprovalStatus))
		{
			_context.Error.AddRowErrorTag(653475u, ULSCat.msoulscat_PS_ProjectTimesheet, lineRow, PSErrorID.GeneralInvalidColumnValue, "TS_LINE_STATUS");
			return false;
		}
		if (lineData.ValidationType == TimesheetEnum.ValidationType.ProjectLevel && lineRow.IsPROJ_UIDNull())
		{
			_context.Error.AddRowErrorTag(653504u, ULSCat.msoulscat_PS_ProjectTimesheet, lineRow, PSErrorID.GeneralNotNullColumn, "PROJ_UID");
			return false;
		}
		if (lineData.ValidationType == TimesheetEnum.ValidationType.Unverified)
		{
			lineData.AssignmentUid = lineData.AssignmentUid ?? PSUtility.NewSequentialUid();
			lineData.TaskUid = lineData.TaskUid ?? PSUtility.NewSequentialUid();
			lineData.ApprovalStatus = TimesheetEnum.LineStatus.NotApplicable;
		}
		return true;
	}

	private bool IsValidUpdateHeader(Guid tsUid, TimesheetDataSet timesheetDs)
	{
		if (timesheetDs.Headers.Count != 0 && (timesheetDs.Headers[0].RowState == DataRowState.Added || timesheetDs.Headers[0].RowState == DataRowState.Deleted))
		{
			_context.Error.SendTraceTag(1718576953u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The timesheet {0} was not updated, but was {1}. Use CreateTimesheet() to create a timesheet, use QueueDeleteTimesheet() to delete a timesheet", tsUid, timesheetDs.Headers[0].RowState);
			_context.Error.AddGeneralErrorTag(880425337u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperation);
			return false;
		}
		if (timesheetDs.Headers.Count > 1)
		{
			_context.Error.SendTraceTag(1718577200u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Only one (1) timesheet can be updated at a time. The supplied data set contained {0} timesheets.", timesheetDs.Headers.Count);
			_context.Error.AddGeneralErrorTag(946696302u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperation);
			return false;
		}
		if (timesheetDs.Headers.Count == 1 && timesheetDs.Headers[0].TS_UID != tsUid)
		{
			_context.Error.SendTraceTag(1718577201u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "tsUID ({0}) must be the same as TS_UID ({1}) in the header table.", tsUid, timesheetDs.Headers[0].TS_UID);
			_context.Error.AddGeneralErrorTag(946696303u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperation);
			return false;
		}
		return true;
	}

	internal void UpdateTimesheet(Guid tsUID, TimesheetDataSet timesheetDS)
	{
		if (timesheetDS == null)
		{
			_context.Error.SendTraceTag(1070660u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The timesheet {0} was not updated because the dataset contained no changes.", tsUID);
			_context.Error.AddGeneralErrorTag(1070661u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperation);
		}
		else
		{
			if (!IsValidUpdateHeader(tsUID, timesheetDS))
			{
				return;
			}
			ViewOptions viewOptions = new ViewOptions();
			timesheetDS.Lines.OfType<TimesheetDataSet.LinesRow>().Apply(delegate(TimesheetDataSet.LinesRow lineRow)
			{
				switch (lineRow.RowState)
				{
				case DataRowState.Added:
				{
					TimesheetLineData timesheetLineData = new TimesheetLineData(lineRow, DataRowVersion.Current);
					if (IsValidNewLine(lineRow, timesheetLineData))
					{
						viewOptions.newTasks.Add(new NewTask
						{
							assnUid = (timesheetLineData.AssignmentUid ?? Guid.Empty),
							catUid = timesheetLineData.ClassUid,
							comment = timesheetLineData.Comment,
							lineUid = timesheetLineData.LineUid,
							projName = timesheetLineData.ProjectName,
							projUid = timesheetLineData.ProjectUid,
							taskName = timesheetLineData.TaskName,
							taskUid = (timesheetLineData.TaskUid ?? Guid.Empty),
							validationType = (int)timesheetLineData.ValidationType
						});
					}
					break;
				}
				case DataRowState.Deleted:
				{
					TimesheetLineData timesheetLineData = new TimesheetLineData(lineRow, DataRowVersion.Original);
					viewOptions.removedLines.Add(timesheetLineData.LineUid);
					break;
				}
				}
			});
			VerifyColumnsNotNull(timesheetDS.CustomFields, new List<string> { "CUSTOM_FIELD_UID", "TS_UID", "TS_LINE_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM" });
			VerifyColumnsUnchanged(timesheetDS.CustomFields, new List<string> { "CUSTOM_FIELD_UID", "TS_UID", "TS_LINE_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM" });
			if (!_context.Error.HasErrors)
			{
				Timesheet timesheet = new TimesheetLoaderForGrid(_context, tsUID, viewOptions).Load();
				timesheet.ApplyChanges(timesheetDS);
				timesheet.Save();
			}
		}
	}

	public void ApproveNonProjectTime(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines)
	{
		ApproveProjectTimesheetLines(approvedTimesheetLines, rejectedTimesheetLines, string.Empty);
	}

	public ProjectTimesheetLinesDataSet ReadProjectTimesheetLines(Guid periodUID, TimesheetEnum.ProjectTimesheetLineQueryType qryType)
	{
		GetPeriodInfo(periodUID, out var _);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
		if (IsTiedModeEnabled(readOnlySettings) || !IsProjectManagerCoordinationRequired(readOnlySettings))
		{
			return new ProjectTimesheetLinesDataSet();
		}
		return _context.Dal.Operational.Timesheet.ReadProjectTimesheetLines(_context.EncodedClaims, _context.ResId, _context.LCID, periodUID, (int)qryType);
	}

	public void SubmitTimesheetLines(Guid[] timesheetLines, string comment)
	{
		_context.Error.SendTraceTag(942825846u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start SubmitTimesheetLines(timesheetLines='{0}') by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(timesheetLines),
			_context.ResId
		}));
		if (timesheetLines == null || !timesheetLines.Any())
		{
			_context.Error.SendTraceTag(653505u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SubmitTimesheetLines was invoked by resource '{0}' but no lines were specified.", new object[1] { _context.ResId }));
			return;
		}
		DataSet dataSet = _context.Dal.Operational.Timesheet.ReadTimeSheetUidsByLineUids(timesheetLines.ToSet());
		IDictionary<Guid, IGrouping<Guid, DataRow>> enumerable = dataSet.Tables[0].BuildChainedIndex((DataRow row) => row.Field<Guid>("TS_UID"));
		enumerable.Apply(delegate(KeyValuePair<Guid, IGrouping<Guid, DataRow>> tsGroup)
		{
			HashSet<Guid> tsLineUids = new HashSet<Guid>(tsGroup.Value.Select((DataRow row) => row.Field<Guid>("TS_LINE_UID")));
			Timesheet timesheet = new TimesheetLoaderForPSI(_context, tsGroup.Key).Load();
			IEnumerable<TimesheetLine> enumerable2 = timesheet.AllLines.Where((TimesheetLine line) => tsLineUids.Contains(line.LineUid));
			enumerable2.Where((TimesheetLine line) => line.ApprovalStatus != TimesheetEnum.LineStatus.Pending).Apply(delegate(TimesheetLine line)
			{
				_context.Error.SendTraceTag(653506u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Attempted to submit TimesheetLine {0} but current state is {1} when it should be Pending", new object[2] { line.LineUid, line.ApprovalStatus }));
			});
			timesheet.SubmitLines(enumerable2, comment);
		});
		_context.Error.SendTraceTag(1836677742u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End SubmitTimesheetLines(timesheetLines='{0}') by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(timesheetLines),
			_context.ResId
		}));
	}

	internal void ReviewTimesheetLines(ISet<Guid> linesUids, string comment, bool approve)
	{
		if (linesUids == null || !linesUids.Any())
		{
			return;
		}
		_context.Error.SendTraceTag(653507u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start ReviewTimesheetLines(TimesheetLines='{0}') for {1} by resource '{2}'.", new object[3]
		{
			PSDBUtility.EnumerableToString(linesUids),
			approve ? "Approval" : "Rejection",
			_context.ResId
		}));
		ServerEventManager sem = ServerEventManager.GetServerEventManager(_context);
		DataSet dataSet = _context.Dal.Operational.Timesheet.ReadTimeSheetUidsByLineUids(linesUids);
		IDictionary<Guid, IGrouping<Guid, DataRow>> enumerable = dataSet.Tables[0].BuildChainedIndex((DataRow row) => row.Field<Guid>("TS_UID"));
		bool linesApproved = false;
		enumerable.Apply(delegate(KeyValuePair<Guid, IGrouping<Guid, DataRow>> tsGroup)
		{
			HashSet<Guid> tsLineUids = new HashSet<Guid>();
			IEnumerable<Guid> enumerable2 = tsGroup.Value.Select((DataRow row) => row.Field<Guid>("TS_LINE_UID"));
			enumerable2.Apply(delegate(Guid lineUid)
			{
				TimesheetLinePreApproveEventArgs e = new TimesheetLinePreApproveEventArgs(tsGroup.Key, lineUid, _context.ResId, approve);
				e = sem.Timesheet.FireLineApproving(_context, e);
				if (!e.Cancel)
				{
					tsLineUids.Add(lineUid);
				}
			});
			if (tsLineUids.Any())
			{
				Timesheet timesheet = new TimesheetLoaderForPSI(_context, tsGroup.Key).Load();
				timesheet.ReviewLines(tsLineUids, approve ? TimesheetEnum.Action.Approve : TimesheetEnum.Action.Reject, comment);
				linesApproved = true;
				tsLineUids.Apply(delegate(Guid lineUid)
				{
					sem.Timesheet.FireLineApproved(_context, new TimesheetLinePostApproveEventArgs(tsGroup.Key, lineUid, _context.ResId, approve));
				});
			}
		});
		if (linesApproved)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)(approve ? 246 : 248), (ProjectEntity)25);
		}
		_context.Error.SendTraceTag(653508u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End ReviewTimesheetLines(TimesheetLines='{0}') for {1} by resource '{2}'.", new object[3]
		{
			PSDBUtility.EnumerableToString(linesUids),
			approve ? "Approval" : "Rejection",
			_context.ResId
		}));
	}

	public void ApproveProjectTimesheetLines(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines, string comment)
	{
		if (rejectedTimesheetLines != null && rejectedTimesheetLines.Any())
		{
			ReviewTimesheetLines(rejectedTimesheetLines.ToSet(), comment, approve: false);
		}
		if (approvedTimesheetLines != null && approvedTimesheetLines.Any())
		{
			ReviewTimesheetLines(approvedTimesheetLines.ToSet(), comment, approve: true);
		}
	}

	public void PrepareTimesheetLine(Guid tsUID, ref TimesheetDataSet dsDelta, Guid[] tlsNeedFill)
	{
		_context.Error.SendTraceTag(947154032u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start PrepareTimesheetLine(tsUID='{0}', tlsNeedFill='{1}') by resource '{2}'.", new object[3]
		{
			tsUID,
			PSDBUtility.GuidArrayToCommaDelimitedString(tlsNeedFill),
			_context.ResId
		}));
		if (dsDelta == null || dsDelta.Headers == null || dsDelta.Lines == null || tlsNeedFill == null || tlsNeedFill.Length == 0 || dsDelta.Headers.Count == 0 || dsDelta.Lines.Count == 0)
		{
			return;
		}
		HashSet<Guid> lineUids = new HashSet<Guid>(tlsNeedFill);
		Dictionary<Guid, TimesheetDataSet.LinesRow> dictionary = (from row in dsDelta.Lines.Rows.OfType<TimesheetDataSet.LinesRow>()
			where lineUids.Contains(row.TS_LINE_UID)
			select row).ToDictionary((TimesheetDataSet.LinesRow row) => row.TS_LINE_UID);
		Guid resUid = dsDelta.Headers[0].RES_UID;
		ViewOptions viewOptions = new ViewOptions();
		dictionary.Values.Apply(delegate(TimesheetDataSet.LinesRow line)
		{
			if (!line.IsASSN_UIDNull())
			{
				if (line.TS_LINE_VALIDATION_TYPE == 1)
				{
					DataSet assignment = _context.Dal.Operational.Timesheet.GetAssignment(line.ASSN_UID, resUid);
					if (assignment.Tables[0].Rows.Count != 0)
					{
						NewTask newTask = new NewTask
						{
							assnUid = line.ASSN_UID,
							catUid = line.TS_LINE_CLASS_UID,
							lineUid = line.TS_LINE_UID,
							validationType = line.TS_LINE_VALIDATION_TYPE
						};
						DataRow row = assignment.Tables[0].Rows[0];
						string projName = (line.TS_LINE_CACHED_PROJ_NAME = row.Field<string>("PROJ_NAME"));
						newTask.projName = projName;
						Guid projUid = (line.PROJ_UID = row.Field<Guid>("PROJ_UID"));
						newTask.projUid = projUid;
						string taskName = (line.TS_LINE_CACHED_ASSIGN_NAME = row.Field<string>("TASK_NAME"));
						newTask.taskName = taskName;
						Guid taskUid = (line.TASK_UID = row.Field<Guid>("TASK_UID"));
						newTask.taskUid = taskUid;
						viewOptions.newTasks.Add(newTask);
					}
					else
					{
						_context.Error.AddRowErrorTag(653509u, ULSCat.msoulscat_PS_ProjectTimesheet, line, PSErrorID.GeneralItemDoesNotExist, "Assignment {0} does not exist", line.ASSN_UID);
					}
				}
				else if (line.TS_LINE_VALIDATION_TYPE == 2)
				{
					DataSet project = _context.Dal.Operational.Timesheet.GetProject(line.PROJ_UID);
					if (project.Tables[0].Rows.Count != 0)
					{
						line.TS_LINE_CACHED_ASSIGN_NAME = PSResourceManager.PSI.GetString("TIMESHEET_TOPLEVEL_TASK_NAME");
						line.TS_LINE_CACHED_PROJ_NAME = project.Tables[0].Rows[0].Field<string>("PROJ_NAME");
					}
					else
					{
						_context.Error.AddRowErrorTag(653510u, ULSCat.msoulscat_PS_ProjectTimesheet, line, PSErrorID.GeneralItemDoesNotExist, "Project {0} does not exist", line.PROJ_UID);
					}
				}
			}
		});
		if (_context.Error.HasErrors)
		{
			return;
		}
		Timesheet timesheet = new TimesheetLoaderForGrid(_context, tsUID, viewOptions).Load();
		if (!timesheet.CurrentUserCanUpdate)
		{
			_context.Error.AddGeneralErrorTag(653511u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		TimesheetDataSet dataSet = timesheet.GetDataSet();
		IDictionary<Guid, IGrouping<Guid, DataRow>> filledActuals = dataSet.Actuals.BuildChainedIndex((DataRow row) => row.Field<Guid>("TS_LINE_UID"));
		IDictionary<Guid, IGrouping<Guid, DataRow>> filledCustomFields = dataSet.CustomFields.BuildChainedIndex((DataRow row) => row.Field<Guid>("TS_LINE_UID"));
		TimesheetDataSet updateDs = dsDelta;
		dictionary.Values.Apply(delegate(TimesheetDataSet.LinesRow line)
		{
			if (line.TS_LINE_VALIDATION_TYPE == 1)
			{
				if (filledActuals.TryGetValue(line.TS_LINE_UID, out var value))
				{
					value.Apply(delegate(DataRow row)
					{
						updateDs.Actuals.ImportRow(row);
					});
				}
				if (filledCustomFields.TryGetValue(line.TS_LINE_UID, out value))
				{
					value.Apply(delegate(DataRow row)
					{
						updateDs.CustomFields.ImportRow(row);
					});
				}
			}
			if (updateDs.Lines.Columns.Contains("TS_LINE_CLASS_NAME"))
			{
				line["TS_LINE_CLASS_NAME"] = timesheet.GetLineClass(line.TS_LINE_CLASS_UID).Name;
			}
		});
		_context.Error.SendTraceTag(947154033u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End PrepareTimesheetLine(tsUID='{0}', tlsNeedFill='{1}') by resource '{2}'.", new object[3]
		{
			tsUID,
			PSDBUtility.GuidArrayToCommaDelimitedString(tlsNeedFill),
			_context.ResId
		}));
	}

	public Timesheet CreateTimesheet(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType)
	{
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected O, but got Unknown
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected O, but got Unknown
		_context.Error.SendTraceTag(947154034u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start CreateTimesheet(preloadType='{0}') by resource '{1}'.", new object[2] { preloadType, _context.ResId }));
		if (!CreateTimesheetSecurityCheck(dsDelta) || !ValidateCreateTimesheetInput(dsDelta))
		{
			return null;
		}
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
		preloadType = GetPreloadType(preloadType, readOnlySettings);
		_context.Error.SendTraceTag(947154035u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[Timesheet] [Creator ResUID={0}] PreloadType is {1}", new object[2] { _context, preloadType }));
		string tS_NAME = dsDelta.Headers[0].TS_NAME;
		string comment = (dsDelta.Headers[0].IsTS_COMMENTSNull() ? string.Empty : dsDelta.Headers[0].TS_COMMENTS);
		Guid tS_UID = dsDelta.Headers[0].TS_UID;
		Guid tS_CREATOR_RES_UID = dsDelta.Headers[0].TS_CREATOR_RES_UID;
		Guid rES_UID = dsDelta.Headers[0].RES_UID;
		Guid wPRD_UID = dsDelta.Headers[0].WPRD_UID;
		byte tS_ENTRY_MODE_ENUM = dsDelta.Headers[0].TS_ENTRY_MODE_ENUM;
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		TimesheetPreCreateEventArgs e = new TimesheetPreCreateEventArgs(dsDelta, preloadType);
		e = serverEventManager.Timesheet.FireCreating(_context, e);
		if (e.Cancel)
		{
			return null;
		}
		ProjectUsageLogging.ProjectUsageLogTag(6137043u, ULSCat.msoulscat_PS_ProjectTimesheet, _context, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Timesheet, "ManageTimesheets", tS_UID, "ResUID", rES_UID, "PeriodUid", wPRD_UID, "EntryMode", tS_ENTRY_MODE_ENUM);
		Timesheet timesheet = null;
		SPMonitoredScope val = new SPMonitoredScope("Create and re-load timesheet", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			try
			{
				ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Create and re-load timesheet SQL batch");
				_context.Dal.Operational.Timesheet.CreateTimesheet(sqlBatchRequest, tS_UID, tS_NAME, comment, tS_CREATOR_RES_UID, rES_UID, wPRD_UID, tS_ENTRY_MODE_ENUM, System.Convert.ToByte(preloadType));
				BatchResultForQuery<TimesheetDataSet> batchResultForQuery = _context.Dal.Operational.Timesheet.ReadTimesheetByTsUid(sqlBatchRequest, rES_UID, tS_UID, rES_UID, new HashSet<Guid>(), loadingForGrid: true);
				sqlBatchRequest.ProcessRequests();
				timesheet = new TimesheetLoaderForGrid(_context, tS_UID, null).Load(batchResultForQuery.DataSet);
				ProjectUsageLogging.ProjectUsageSuccessLogTag(6137044u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Timesheet, "ManageTimesheets");
			}
			catch (SqlException ex)
			{
				_context.Error.SendTraceTag(1718577459u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "An exception occurred while attempting to create timesheet: {0}", ex);
				_context.Error.AddGeneralErrorTag(929577011u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperation);
				ProjectUsageLogging.ProjectUsageFailureLogTag(6137045u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Timesheet, "ManageTimesheets", ex.GetMessageForULS());
				return null;
			}
			if (timesheet.Settings.AdminSettings.SingleEntryModeEnabled)
			{
				(timesheet as TimesheetSEM).SuppressStatusing = true;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		DataSet adminTimesDs = null;
		DataSet dsProj = null;
		TimesheetLineClassDataSet lineClassData = null;
		ResourceDataSet resDs = null;
		LookupTableDataSet lookupTables = null;
		SPMonitoredScope val2 = new SPMonitoredScope("Import data for timesheet lines", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ISqlBatchRequest sqlBatchRequest2 = _context.Dal.GetSqlBatchRequest("TimesheetSettingsAndDataPopulation");
			if ((preloadType & TimesheetEnum.PreloadType.AdminTimes) != TimesheetEnum.PreloadType.None)
			{
				BatchResultForQuery<DataSet> adminTimesResult = _context.Dal.Operational.Timesheet.ReadTimeSheetUidByResPeriodUID(sqlBatchRequest2, timesheet.ResourceUid, timesheet.PeriodUid, 1);
				sqlBatchRequest2.AddSecondaryCallback(delegate
				{
					adminTimesDs = adminTimesResult.DataSet;
				});
				BatchResultForQuery<TimesheetLineClassDataSet> lineClassResult = _context.Dal.Operational.Admin.ReadLineClasses(sqlBatchRequest2, 3, 0, -1);
				sqlBatchRequest2.AddSecondaryCallback(delegate
				{
					lineClassData = lineClassResult.DataSet;
				});
				BatchResultForQuery<ResourceDataSet> resourceResult = _context.Dal.Resource.ReadResourcesWithoutFac(sqlBatchRequest2, timesheet.ResourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
				sqlBatchRequest2.AddSecondaryCallback(delegate
				{
					resDs = resourceResult.DataSet;
				});
				BatchResultForQuery<LookupTableDataSet> lookupTableResult = _context.Dal.LookupTable.ReadLookupTablesSimpleByUids(sqlBatchRequest2, _context.LCID, LookupTables.DEPARTMENTS_LT_UID);
				sqlBatchRequest2.AddSecondaryCallback(delegate
				{
					lookupTables = lookupTableResult.DataSet;
				});
			}
			if ((preloadType & TimesheetEnum.PreloadType.Projects) != TimesheetEnum.PreloadType.None && timesheet.Settings.AdminSettings.AllowProjectLevel)
			{
				BatchResultForQuery<DataSet> eligibleProjectsResult = (UseDuplicatesRemovedFromProjectsInTimesheet() ? _context.Dal.Operational.Timesheet.GetEligibleProjectsToPopulateTimesheet(sqlBatchRequest2, rES_UID, wPRD_UID, 0) : _context.Dal.Operational.Timesheet.GetEligibleProjectsToPopulateTS(sqlBatchRequest2, rES_UID, wPRD_UID, 0));
				sqlBatchRequest2.AddSecondaryCallback(delegate
				{
					dsProj = eligibleProjectsResult.DataSet;
				});
			}
			sqlBatchRequest2.ProcessRequests();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		LoadLineClassesAndProjects(preloadType, tS_UID, adminTimesDs, dsProj, lineClassData, lookupTables, resDs, timesheet);
		timesheet.Save();
		if (_context.Error.HasErrors && !_context.Error.GetAllErrors().Any((PSErrorInfo error) => error.ErrId != PSErrorID.GeneralActionCanceledByEventHandler))
		{
			_context.Error.ClearAllErrors();
		}
		serverEventManager.Timesheet.FireCreated(_context, new TimesheetPostEventArgs(tS_UID));
		_context.Error.SendTraceTag(947154037u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End CreateTimesheet(preloadType='{0}') by resource '{1}'.", new object[2] { preloadType, _context.ResId }));
		return timesheet;
	}

	private Timesheet CreatePreviewTimesheet(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType, ViewOptions viewOptions, Guid viewUid)
	{
		_context.Error.SendTraceTag(7456704u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start CreateTimesheet(preloadType='{0}') by resource '{1}'.", new object[2] { preloadType, _context.ResId }));
		if (!CreateTimesheetSecurityCheck(dsDelta) || !ValidateCreateTimesheetInput(dsDelta))
		{
			return null;
		}
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
		preloadType = GetPreloadType(preloadType, readOnlySettings);
		_context.Error.SendTraceTag(7456705u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[Timesheet] [Creator ResUID={0}] PreloadType is {1}", new object[2] { _context, preloadType }));
		Guid tS_UID = dsDelta.Headers[0].TS_UID;
		Guid rES_UID = dsDelta.Headers[0].RES_UID;
		Guid wPRD_UID = dsDelta.Headers[0].WPRD_UID;
		DataSet adminTimesDs = null;
		DataSet dsProj = null;
		TimesheetLineClassDataSet lineClassData = null;
		LookupTableDataSet lookupTables = null;
		ResourceDataSet resDs = null;
		ReadEmptyTimesheetData(dsDelta, preloadType, readOnlySettings, rES_UID, wPRD_UID, viewUid, ref adminTimesDs, ref dsProj, ref lineClassData, ref lookupTables, ref resDs);
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		TimesheetPreCreateEventArgs e = new TimesheetPreCreateEventArgs(dsDelta, preloadType);
		e = serverEventManager.Timesheet.FireCreating(_context, e);
		if (e.Cancel)
		{
			return null;
		}
		Timesheet timesheet = new TimesheetLoaderForGrid(_context, dsDelta.Headers[0].TS_UID, viewOptions).Load(dsDelta);
		LoadLineClassesAndProjects(preloadType, tS_UID, adminTimesDs, dsProj, lineClassData, lookupTables, resDs, timesheet);
		return timesheet;
	}

	private void ReadEmptyTimesheetData(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType, ReadOnlyServerSettings serverSettings, Guid resUID, Guid periodUID, Guid viewUID, ref DataSet adminTimesDs, ref DataSet dsProj, ref TimesheetLineClassDataSet lineClassData, ref LookupTableDataSet lookupTables, ref ResourceDataSet resDs)
	{
		_context.Error.SendTraceTag(7456706u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, "Reading data from database for period {0}, resUid {1}", periodUID, resUID);
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Timesheet Settings and Assignments");
		BatchResultForQuery<DataSet> batchResultForQuery = null;
		BatchResultForQuery<TimesheetLineClassDataSet> batchResultForQuery2 = null;
		BatchResultForQuery<LookupTableDataSet> batchResultForQuery3 = null;
		BatchResultForQuery<DataSet> batchResultForQuery4 = null;
		BatchResultForQuery<ResourceDataSet> batchResultForQuery5 = _context.Dal.Operational.Resource.ReadResourcesWithoutFac(sqlBatchRequest, resUID.ToString());
		BatchResultForQuery<TimesheetDataSet> batchResultForQuery6 = null;
		batchResultForQuery6 = _context.Dal.Operational.Timesheet.ReadNonExistentTimesheet(sqlBatchRequest, periodUID, viewUID, resUID, _context.ResId, new HashSet<Guid>());
		if ((preloadType & TimesheetEnum.PreloadType.AdminTimes) != TimesheetEnum.PreloadType.None)
		{
			_context.Error.SendTraceTag(7456707u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, "Adding admin line SPROCs to query batch");
			batchResultForQuery = _context.Dal.Operational.Timesheet.ReadTimeSheetUidByResPeriodUID(sqlBatchRequest, resUID, periodUID, 1);
			batchResultForQuery2 = _context.Dal.Operational.Admin.ReadLineClasses(sqlBatchRequest, 3, 0, -1);
			batchResultForQuery3 = _context.Dal.LookupTable.ReadLookupTablesSimpleByUids(sqlBatchRequest, _context.LCID, LookupTables.DEPARTMENTS_LT_UID);
		}
		if ((preloadType & TimesheetEnum.PreloadType.Projects) != TimesheetEnum.PreloadType.None && serverSettings.GetValue<bool>("WADMIN_TS_ALLOW_PROJECT_LEVEL"))
		{
			_context.Error.SendTraceTag(7456708u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, "Adding project list to query batch");
			batchResultForQuery4 = (UseDuplicatesRemovedFromProjectsInTimesheet() ? _context.Dal.Operational.Timesheet.GetEligibleProjectsToPopulateTimesheet(sqlBatchRequest, resUID, periodUID, 0) : _context.Dal.Operational.Timesheet.GetEligibleProjectsToPopulateTS(sqlBatchRequest, resUID, periodUID, 0));
		}
		sqlBatchRequest.ProcessRequests();
		if ((preloadType & TimesheetEnum.PreloadType.AdminTimes) != TimesheetEnum.PreloadType.None)
		{
			adminTimesDs = batchResultForQuery.DataSet;
			lineClassData = batchResultForQuery2.DataSet;
			lookupTables = batchResultForQuery3.DataSet;
		}
		if ((preloadType & TimesheetEnum.PreloadType.Projects) != TimesheetEnum.PreloadType.None && serverSettings.GetValue<bool>("WADMIN_TS_ALLOW_PROJECT_LEVEL"))
		{
			dsProj = batchResultForQuery4.DataSet;
		}
		resDs = batchResultForQuery5.DataSet;
		dsDelta.Merge(batchResultForQuery6.DataSet);
		dsDelta.Headers.TS_STATUS_ENUMColumn.ReadOnly = false;
		dsDelta.Headers.TS_PRELOAD_TYPEColumn.ReadOnly = false;
		dsDelta.Headers.TS_CACHED_RES_NAMEColumn.ReadOnly = false;
		dsDelta.Headers[0].TS_STATUS_ENUM = 0;
		dsDelta.Headers[0].TS_PRELOAD_TYPE = (byte)preloadType;
		dsDelta.Headers[0].TS_CACHED_RES_NAME = resDs.Resources[0].RES_NAME;
		dsDelta.Headers[0].TS_WEEK_STARTS_ON = serverSettings.GetValue<byte>("WADMIN_WEEK_START_ON_ENUM");
	}

	private static TimesheetEnum.PreloadType GetPreloadType(TimesheetEnum.PreloadType preloadType, ReadOnlyServerSettings serverSettings)
	{
		if (IsTiedModeEnabled(serverSettings))
		{
			preloadType = TimesheetEnum.PreloadType.AdminTimesAndAssignments;
		}
		else if (preloadType == TimesheetEnum.PreloadType.Default)
		{
			preloadType = ((serverSettings.GetValue<byte>("WADMIN_TS_CREATE_MODE_ENUM") == 1) ? TimesheetEnum.PreloadType.AdminTimesAndAssignments : ((serverSettings.GetValue<byte>("WADMIN_TS_CREATE_MODE_ENUM") != 2) ? TimesheetEnum.PreloadType.AdminTimes : TimesheetEnum.PreloadType.AdminTimesAndProjects));
		}
		return preloadType;
	}

	private void LoadLineClassesAndProjects(TimesheetEnum.PreloadType preloadType, Guid tsUID, DataSet adminTimesDs, DataSet dsProj, TimesheetLineClassDataSet lineClassData, LookupTableDataSet lookupTables, ResourceDataSet resDs, Timesheet timesheet)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected O, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		if (timesheet.Settings.AdminSettings.SingleEntryModeEnabled)
		{
			(timesheet as TimesheetSEM).SuppressStatusing = true;
		}
		if ((preloadType & TimesheetEnum.PreloadType.AdminTimes) != TimesheetEnum.PreloadType.None)
		{
			SPMonitoredScope val = new SPMonitoredScope("Import timesheet administrative lines", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				HashSet<Guid> existingLines = new HashSet<Guid>();
				if (adminTimesDs.Tables[0].Rows.Count > 0)
				{
					Guid guid = adminTimesDs.Tables[0].Rows[0].Field<Guid>("TS_UID");
					_context.Error.SendTraceTag(873681u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Adding Administrative Lines from previous Timesheet {0} to new Timesheet {1}", new object[2] { guid, tsUID }));
					Timesheet timesheet2 = new TimesheetLoaderForGrid(_context, guid, null).Load();
					IEnumerable<TimesheetLine> enumerable = timesheet2.AllLines.Where((TimesheetLine line) => line.ProjectUid == TimesheetConst.const_AdminTimeProjectGuid && timesheet.GetLineClass(line.ClassUid).Enabled);
					enumerable.Apply(delegate(TimesheetLine line)
					{
						TimesheetLineClass lineClass = timesheet.GetLineClass(line.ClassUid);
						if (!lineClass.AllowMultiLine && existingLines.Contains(line.ClassUid))
						{
							TimesheetLine singleLine = timesheet.AllLines.First((TimesheetLine l) => l.ClassUid == line.ClassUid);
							singleLine.TaskName = lineClass.Name;
							singleLine.Comment = string.Empty;
							List<Guid> enumerable3 = singleLine.CustomFields.Select((TimesheetCustomField cf) => cf.MdPropUid).ToList();
							enumerable3.Apply(delegate(Guid mdPropUid)
							{
								singleLine.DeleteCustomField(mdPropUid);
							});
						}
						else
						{
							TimesheetLine newLine = timesheet.AddCarryForwardAdministrativeLine(lineClass.Name, line);
							line.CustomFields.Apply(delegate(TimesheetCustomField cf)
							{
								TimesheetCustomField timesheetCustomField = timesheet.CreateCustomField(cf.MdPropUid);
								timesheetCustomField.ImportValues(cf);
								newLine.AddCustomField(timesheetCustomField);
							});
							existingLines.Add(line.ClassUid);
						}
					});
				}
				SPMonitoredScope val2 = new SPMonitoredScope("Adding user line classes", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					HashSet<Guid> userLineClasses = (from row in new Admin(_context).ReadLineClassesForUserInternal(lineClassData, resDs, lookupTables).LineClasses.Rows.OfType<TimesheetLineClassDataSet.LineClassesRow>()
						select row.TS_LINE_CLASS_UID).ToSet();
					IEnumerable<TimesheetLineClass> enumerable2 = timesheet.Settings.LineClasses.Where((TimesheetLineClass adminClass) => adminClass.DisplayByDefault && adminClass.Enabled && !existingLines.Contains(adminClass.LineUid) && userLineClasses.Contains(adminClass.LineUid));
					enumerable2.Apply(delegate(TimesheetLineClass adminClass)
					{
						timesheet.AddAdministrativeLine(adminClass.Name, adminClass.LineUid);
					});
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if ((preloadType & TimesheetEnum.PreloadType.Projects) == 0 || !timesheet.Settings.AdminSettings.AllowProjectLevel)
		{
			return;
		}
		SPMonitoredScope val3 = new SPMonitoredScope("Adding project-level lines", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			dsProj.Tables[0].Rows.OfType<DataRow>().Apply(delegate(DataRow row)
			{
				timesheet.AddProjectLevelLine(row.Field<Guid>("PROJ_UID"), TimesheetConst.const_StandardLineClassGuid, row.Field<string>("PROJ_NAME"));
			});
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	protected bool ValidateCreateTimesheetInput(TimesheetDataSet dsDelta)
	{
		if (!ValidateCreateTimesheetHasOnlyOneNewRow(dsDelta))
		{
			return false;
		}
		if (dsDelta.Headers[0].IsNull("TS_CREATOR_RES_UID"))
		{
			dsDelta.Headers[0]["TS_CREATOR_RES_UID"] = _context.ContextInfo.UserGuid;
		}
		else if (dsDelta.Headers[0].TS_CREATOR_RES_UID != _context.ContextInfo.UserGuid)
		{
			_context.Error.SendTraceTag(1718577460u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "TS_CREATOR_RES_UID has to be the current logon user or NULL");
			_context.Error.AddGeneralErrorTag(929577012u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperation);
			return false;
		}
		VerifyColumnsNotNull(dsDelta.Headers, new List<string> { "TS_UID", "WPRD_UID", "TS_NAME", "TS_COMMENTS", "TS_CREATOR_RES_UID", "RES_UID" });
		return !_context.Error.HasErrors;
	}

	protected bool ValidateCreateTimesheetHasOnlyOneNewRow(TimesheetDataSet dsDelta)
	{
		switch (dsDelta.Headers.Count)
		{
		case 0:
			_context.Error.SendTraceTag(1718577463u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "A Timesheet was not specified. CreateTimesheet() requires 1 (one) timesheet to be specified.");
			_context.Error.AddGeneralErrorTag(1701393718u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralItemDoesNotExist);
			break;
		case 1:
			if (dsDelta.Headers[0].RowState != DataRowState.Added)
			{
				_context.Error.SendTraceTag(1718577464u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The specified timesheet has been {0} and cannot be used with CreateTimesheet(). Use QueueUpdateTimesheet() to update a timesheet. Use QueueDeleteTimesheet() to delete a timesheet", dsDelta.Headers[0].RowState);
				_context.Error.AddGeneralErrorTag(880435564u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidDataRowState);
			}
			break;
		default:
			_context.Error.SendTraceTag(1718577465u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The call specified {0} timesheets. CreateTimesheet() can only create 1 (one) timesheet at a time.", dsDelta.Headers.Count);
			_context.Error.AddGeneralErrorTag(1701393719u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperation);
			break;
		}
		dsDelta.CustomFields.Clear();
		dsDelta.Audits.Clear();
		dsDelta.Actuals.Clear();
		dsDelta.Lines.Clear();
		return !_context.Error.HasErrors;
	}

	public ReportingResourceTimephasedDataSet ReadTimesheetDaysOff(Guid resUID, DateTime start, DateTime finish)
	{
		ReadTimesheetDaysOffSecurityCheck(resUID, start, finish);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		IReportingResourceSerializer reportingResourceSerializer = new ReportingResourceSerializer(_context.Dal.Operational.Dataedit);
		TimeRange value = new TimeRange(start, finish, 1440);
		ArrayList arrayList = new ArrayList();
		arrayList.Add(value);
		return reportingResourceSerializer.GetResourceTimephasedData(new Guid[1] { resUID }, new bool[1] { true }, ReportingResourceChangeType.TimePhasedCapacity, arrayList, 1440);
	}

	public bool HasApprovalAuthority(Guid ownerUID)
	{
		Guid resId = _context.ResId;
		Tuple<Guid, Guid> key = new Tuple<Guid, Guid>(resId, ownerUID);
		if (approvalAuthorities.TryGetValue(key, out var value))
		{
			return value;
		}
		if (resId == ownerUID)
		{
			bool? flag = null;
			DataSet oneResource = _context.Dal.Operational.Timesheet.GetOneResource(resId);
			if (_context.Error.HasErrors)
			{
				flag = false;
			}
			else if (oneResource.Tables[0].Rows.Count != 0)
			{
				if (oneResource.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"] != DBNull.Value && resId == (Guid)oneResource.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"])
				{
					flag = true;
				}
				else if (oneResource.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"] is DBNull)
				{
					ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
					if (!readOnlySettings.IsNull("WADMIN_TS_FIXED_APPROVAL_ROUTING") && readOnlySettings.GetValue<bool>("WADMIN_TS_FIXED_APPROVAL_ROUTING"))
					{
						flag = true;
					}
				}
			}
			if (flag.HasValue)
			{
				approvalAuthorities.Add(key, flag.Value);
				return flag.Value;
			}
		}
		bool flag2 = _context.Security.GetResourcePermissions(ownerUID)[PSSecurityCategoryPermission.ApproveTimesheets];
		if (!flag2)
		{
			_context.Error.SendTraceTag(947154039u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Permission Check Failed: User {0} does not have category permission {1} on object {2} of type {3}.", resId, PSSecurityCategoryPermission.ApproveTimesheets, ownerUID, PSSecurityObjectType.Resource));
		}
		approvalAuthorities.Add(key, flag2);
		return flag2;
	}

	public TimesheetListDataSet ReadTimesheetsPendingApproval(DateTime start, DateTime finish, Guid[] resUIDs)
	{
		ISet<Guid> resUids = ((resUIDs == null) ? new HashSet<Guid>() : resUIDs.ToSet());
		TimesheetListDataSet timesheetListDataSet = null;
		timesheetListDataSet = _context.Dal.Operational.Timesheet.ReadTimesheetsPendingApproval(_context.ResId, start, finish, resUids, resUIDs == null);
		Guid[] tsUIDs = null;
		QueueStatusDataSet qStatusDS = null;
		QueryJobStatus(timesheetListDataSet, out tsUIDs, out qStatusDS);
		AddJobStatusColumn(timesheetListDataSet, tsUIDs, qStatusDS);
		RemoveTimesheetsInQueue(timesheetListDataSet, tsUIDs, qStatusDS);
		if (!_context.Error.HasErrors)
		{
			return timesheetListDataSet;
		}
		return null;
	}

	public TimesheetListDataSet ReadReviewedTimesheets(DateTime start, DateTime finish, Guid[] resUIDs)
	{
		ISet<Guid> resUids = ((resUIDs == null) ? new HashSet<Guid>() : resUIDs.ToSet());
		TimesheetListDataSet timesheetListDataSet = _context.Dal.Operational.Timesheet.ReadReviewedTimesheets(_context.ResId, start, finish, resUids, resUIDs == null);
		QueryAndAddJobStatusColumn(timesheetListDataSet);
		if (!_context.Error.HasErrors)
		{
			return timesheetListDataSet;
		}
		return null;
	}

	public TimesheetListDataSet ReadTimesheetsToAdjust(DateTime start, DateTime finish, Guid[] resUIDs)
	{
		ISet<Guid> resUids = ((resUIDs == null) ? new HashSet<Guid>() : resUIDs.ToSet());
		TimesheetListDataSet timesheetListDataSet = _context.Dal.Operational.Timesheet.ReadTimesheetsToAdjust(_context.EncodedClaims, _context.ResId, start, finish, resUids, resUIDs == null);
		QueryAndAddJobStatusColumn(timesheetListDataSet);
		if (!_context.Error.HasErrors)
		{
			return timesheetListDataSet;
		}
		return null;
	}

	public void QueueCleanUpTimesheets(DateTime start, DateTime finish)
	{
		_context.Error.SendTraceTag(947154040u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start CleanUpTimesheets(start='{0}', finish='{1}') by resource '{2}'.", new object[3] { start, finish, _context.ResId }));
		if (start < _minDate || start > _maxDate)
		{
			_context.Error.SendTraceTag(1718577712u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Start date {0} out of range", start);
			_context.Error.AddGeneralErrorTag(947154041u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralDateNotValid, "Start Date");
		}
		else if (finish < _minDate || finish > _maxDate)
		{
			_context.Error.SendTraceTag(1718577713u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Finish date {0} out of range", finish);
			_context.Error.AddGeneralErrorTag(947154042u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralDateNotValid, "Finish Date");
		}
		else if (start > finish)
		{
			_context.Error.SendTraceTag(1718577714u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Invalid Date range: start date {0} is later than finish date {1}.", start, finish);
			_context.Error.AddGeneralErrorTag(1702260531u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetInvalidDateRange);
		}
		else
		{
			DataSet timesheetsToCleanUp = _context.Dal.Operational.Timesheet.GetTimesheetsToCleanUp(start.Date, finish.Date);
			DeleteTimesheets(from row in timesheetsToCleanUp.Tables[0].Rows.OfType<DataRow>()
				select row.Field<Guid>("TS_UID"), isCleanUp: true);
		}
		_context.Error.SendTraceTag(947154224u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End CleanUpTimesheets(start='{0}', finish='{1}') by resource '{2}'.", new object[3] { start, finish, _context.ResId }));
	}

	protected bool VerifyColumnsUnchanged(DataTable dt, List<string> columns)
	{
		bool valid = true;
		if (dt == null)
		{
			return valid;
		}
		(from row in dt.Rows.OfType<DataRow>()
			where row.RowState == DataRowState.Modified
			select row).Apply(delegate(DataRow row)
		{
			foreach (string column in columns)
			{
				if (!row[column, DataRowVersion.Current].Equals(row[column, DataRowVersion.Original]))
				{
					if (column == "TS_ACT_FINISH_DATE")
					{
						_context.Error.SendTraceTag(8008577u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "TS_ACT_FINISH_DATE changed unexpectedly: [originalValue={0}][currentValue={1}]", row[column, DataRowVersion.Original], row[column, DataRowVersion.Current]);
					}
					_context.Error.AddRowErrorTag(880435573u, ULSCat.msoulscat_PS_ProjectTimesheet, row, PSErrorID.GeneralReadOnlyColumn, column);
					valid = false;
				}
			}
		});
		return valid;
	}

	private bool VerifyColumnsNotNull(DataTable dt, List<string> columns)
	{
		bool valid = true;
		if (dt == null)
		{
			return valid;
		}
		(from row in dt.Rows.OfType<DataRow>()
			where row.RowState == DataRowState.Modified || row.RowState == DataRowState.Added
			select row).Apply(delegate(DataRow row)
		{
			foreach (string column in columns)
			{
				if (row.IsNull(dt.Columns[column]))
				{
					_context.Error.AddRowErrorTag(880435574u, ULSCat.msoulscat_PS_ProjectTimesheet, row, PSErrorID.GeneralNotNullColumn, column);
					valid = false;
				}
			}
		});
		return valid;
	}

	protected void GetPeriodInfo(Guid periodUID, out DataSet dsPeriod)
	{
		dsPeriod = _adminBO.Value.GetOnePeriod(periodUID);
		if (dsPeriod.Tables[0].Rows.Count == 0)
		{
			_context.Error.SendTraceTag(1718577719u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Period {0} does not exists.", periodUID);
			_context.Error.AddGeneralErrorTag(880435576u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralItemDoesNotExist);
		}
	}

	protected static DateTime GetWeekFinishDate(DateTime today, int weekStartsOn, DateTime periodFinish)
	{
		int num = (int)(today.DayOfWeek - weekStartsOn);
		DateTime dateTime = ((num < 0) ? today.AddDays(-num - 1) : today.AddDays(6 - num));
		if (dateTime > periodFinish)
		{
			dateTime = periodFinish;
		}
		return dateTime.Date;
	}

	private void ProcessPreEventFailure(Guid timesheetUid)
	{
		if (_context.Error.LastError == PSErrorID.GeneralActionCanceledByEventHandler)
		{
			_context.Dal.Operational.Timesheet.UpdateTimesheetComment(timesheetUid, GetLastCanceledEventMessage());
		}
	}

	private string GetLastCanceledEventMessage()
	{
		IEnumerable<PSErrorInfo> source = from errorInfo in _context.Error.GetAllErrors().OfType<PSErrorInfo>().Reverse()
			where errorInfo.ErrId == PSErrorID.GeneralActionCanceledByEventHandler
			select errorInfo;
		if (source.Count() != 0)
		{
			PSErrorInfo pSErrorInfo = source.First();
			if (pSErrorInfo.ErrorAttributes != null && pSErrorInfo.ErrorAttributes.Length > 0)
			{
				return pSErrorInfo.ErrorAttributes[0];
			}
		}
		return PSResourceManager.PSI.GetString("TIMESHEET_ACTION_CANCELED_BY_EVENT");
	}

	private void QueryJobStatus(DataSet ds, out Guid[] tsUIDs, out QueueStatusDataSet qStatusDS)
	{
		int count = ds.Tables[0].Rows.Count;
		tsUIDs = new Guid[count];
		for (int i = 0; i < count; i++)
		{
			if (ds.Tables[0].Rows[i]["TS_UID"] != DBNull.Value)
			{
				ref Guid reference = ref tsUIDs[i];
				reference = (Guid)ds.Tables[0].Rows[i]["TS_UID"];
			}
		}
		qStatusDS = new QueueSystem(_context).ReadJobStatusForCorrelation(tsUIDs);
		for (int num = qStatusDS.Status.Rows.Count - 1; num >= 0; num--)
		{
			QueueConstants.QueueMsgType messageType = (QueueConstants.QueueMsgType)qStatusDS.Status[num].MessageType;
			if (messageType != QueueConstants.QueueMsgType.TimesheetUpdate && messageType != QueueConstants.QueueMsgType.TimesheetSubmit && messageType != QueueConstants.QueueMsgType.TimesheetDelete && messageType != QueueConstants.QueueMsgType.TimesheetReview && messageType != QueueConstants.QueueMsgType.TimesheetRecall)
			{
				qStatusDS.Status[num].Delete();
			}
		}
		qStatusDS.AcceptChanges();
	}

	private static void AddJobStatusColumn(DataSet ds, Guid[] tsUIDs, QueueStatusDataSet qStatusDS)
	{
		int count = ds.Tables[0].Rows.Count;
		ds.Tables[0].Columns.Add(new DataColumn("TS_QUEUE_JOB_STATUS", Type.GetType("System.Int32")));
		ds.Tables[0].Columns.Add(new DataColumn("TS_FAILED_JOB_UID", Type.GetType("System.Guid")));
		ds.Tables[0].Columns.Add(new DataColumn("TS_FAILED_RES_UID", Type.GetType("System.Guid")));
		for (int i = 0; i < count; i++)
		{
			DataRow[] array = qStatusDS.Status.Select(string.Format(CultureInfo.InvariantCulture, "{0} = '{1}' AND {2} = {3}", "CorrelationGUID", tsUIDs[i], "JobCompletionState", 5));
			if (array.Length != 0)
			{
				ds.Tables[0].Rows[i]["TS_QUEUE_JOB_STATUS"] = TimesheetEnum.QueueJobStatus.Failed;
				ds.Tables[0].Rows[i]["TS_FAILED_JOB_UID"] = new Guid(array[0]["JobGUID"].ToString());
				ds.Tables[0].Rows[i]["TS_FAILED_RES_UID"] = new Guid(array[0]["ResourceGUID"].ToString());
				continue;
			}
			array = qStatusDS.Status.Select(string.Format(CultureInfo.InvariantCulture, "{0} = '{1}' AND ({2} = {3} OR {2} = {4} OR {2} = {5})", "CorrelationGUID", tsUIDs[i], "JobCompletionState", 1, 2, 3));
			if (array.Length != 0)
			{
				ds.Tables[0].Rows[i]["TS_QUEUE_JOB_STATUS"] = TimesheetEnum.QueueJobStatus.Pending;
			}
			else
			{
				ds.Tables[0].Rows[i]["TS_QUEUE_JOB_STATUS"] = TimesheetEnum.QueueJobStatus.Passed;
			}
		}
		ds.Tables[0].AcceptChanges();
	}

	private void QueryAndAddJobStatusColumn(DataSet ds)
	{
		Guid[] tsUIDs = null;
		QueueStatusDataSet qStatusDS = null;
		QueryJobStatus(ds, out tsUIDs, out qStatusDS);
		if (!_context.Error.HasErrors)
		{
			AddJobStatusColumn(ds, tsUIDs, qStatusDS);
		}
	}

	private static void RemoveTimesheetsInQueue(TimesheetListDataSet ds, Guid[] tsUIDs, QueueStatusDataSet qStatusDS)
	{
		IEnumerable<Guid> inprocessTS = from dr in qStatusDS.Status.Rows.OfType<QueueStatusDataSet.StatusRow>()
			where tsUIDs.Contains(dr.CorrelationGUID) && (dr.JobCompletionState == 1 || dr.JobCompletionState == 2 || dr.JobCompletionState == 3)
			select dr.CorrelationGUID;
		IEnumerable<TimesheetListDataSet.TimesheetsRow> enumerable = from dr in ds.Timesheets.Rows.OfType<TimesheetListDataSet.TimesheetsRow>()
			where inprocessTS.Contains(dr.TS_UID)
			select dr;
		enumerable.Apply(delegate(TimesheetListDataSet.TimesheetsRow dr)
		{
			dr.Delete();
		});
		ds.Timesheets.AcceptChanges();
	}

	private bool UseDuplicatesRemovedFromProjectsInTimesheet()
	{
		return RemoveDuplicateProjectFromTimesheetDatabaseUpgrade.IsInstalled(_context.Dal);
	}

	protected bool CheckProjectManagerResourceTimeOffPermissions(Guid resUID, DateTime startDate, DateTime finishDate)
	{
		DataSet dataSet = _context.Dal.Operational.Timesheet.CheckProjectManagerResourceTimeOffPermissions(_context.EncodedClaims, _context.ResId, resUID, startDate, finishDate);
		return dataSet.Tables[0].Rows.Count > 0;
	}

	protected void ReadTimesheetDaysOffSecurityCheck(Guid resUID, DateTime? start, DateTime? finish)
	{
		if (resUID != _context.ResId && !_context.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ViewResourceTimesheet] && !CanResourceAcceptTimesheets(_context, _context.ResId) && (!start.HasValue || !finish.HasValue || !CheckProjectManagerResourceTimeOffPermissions(resUID, start.Value, finish.Value)))
		{
			_context.Error.AddGeneralErrorTag(846018676u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	protected bool CreateTimesheetSecurityCheck(TimesheetDataSet dsDelta)
	{
		if (dsDelta.Headers.Count == 0 || dsDelta.Headers[0].RowState != DataRowState.Added)
		{
			_context.Error.SendTraceTag(1718577720u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The data set either specified a timesheet that was updated/deleted or no timesheet was specified.");
			_context.Error.AddGeneralErrorTag(929577014u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperation);
			return false;
		}
		Guid rES_UID = dsDelta.Headers[0].RES_UID;
		if (rES_UID != _context.ResId)
		{
			_context.Error.SendTraceTag(1718577461u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The creator {0} does not have permission to create a timesheet for the resource {1}.", _context.ResId, rES_UID);
			_context.Error.AddGeneralErrorTag(895903850u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		return true;
	}

	protected void ReadTimesheetListSecurityCheck(Guid resUID, int choice)
	{
		if (resUID != _context.ResId && (choice & 0x40) == 0 && !_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourceTimesheet))
		{
			_context.Error.AddGeneralErrorTag(895903851u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	public DataSet DeleteTimesheetActionByTsResUID(Guid tsUID, Guid? tsLineUID, Guid resUID)
	{
		return _context.Dal.Operational.Timesheet.DeleteTimesheetActionByTsResUID(tsUID, tsLineUID, resUID);
	}

	internal TimesheetListDataSet ReadLateTimesheetsTyped(Guid resUID, DateTime today)
	{
		return _context.Dal.Operational.Timesheet.ReadLateTimesheets(resUID, today);
	}

	public void UpdateTimesheetStatusNoResult(Guid tsUID, byte statusEnum, bool controlledByOwner)
	{
		_context.Dal.Operational.Timesheet.UpdateTimesheetStatus(tsUID, statusEnum, controlledByOwner);
	}

	private Dictionary<string, DateTime> GetGridTimePhasedColumns(TimesheetDataSet ds, HeaderInfo headerInfo)
	{
		DataTable dataTable = ds.Tables["Periods"];
		DataTable dataTable2 = ds.Tables["Admin"];
		TimesheetEnum.EntryMode tS_ENTRY_MODE_ENUM = (TimesheetEnum.EntryMode)ds.Headers[0].TS_ENTRY_MODE_ENUM;
		int weekStartsOn = (byte)ds.Headers[0]["TS_WEEK_STARTS_ON"];
		DateTime dateTime = (DateTime)dataTable.Rows[0]["WPRD_START_DATE"];
		DateTime dateTime2 = (DateTime)dataTable.Rows[0]["WPRD_FINISH_DATE"];
		DateTime dateTime3 = dateTime;
		DateTime dateTime4 = dateTime3;
		ReportingResourceTimephasedDataSet reportingResourceTimephasedDataSet = ReadTimesheetDaysOff(ds.Headers[0].RES_UID, dateTime, (dateTime2.Date != dateTime.Date) ? dateTime2 : dateTime2.AddDays(1.0));
		int futureIndex = 0;
		int num = 0;
		Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
		List<DateTime> list = new List<DateTime>();
		List<bool> list2 = new List<bool>();
		while (dateTime3 <= dateTime2)
		{
			dateTime4 = ((tS_ENTRY_MODE_ENUM != TimesheetEnum.EntryMode.Daily) ? GetWeekFinishDate(dateTime3, weekStartsOn, dateTime2).AddDays(1.0) : dateTime3.AddDays(1.0));
			if (PlatformContextUtility.GetCurrentDateTime(_context) > dateTime3)
			{
				futureIndex = num + 1;
			}
			bool item = false;
			if (reportingResourceTimephasedDataSet != null && reportingResourceTimephasedDataSet.ResourceTimephasedData != null)
			{
				for (int i = 0; i < reportingResourceTimephasedDataSet.ResourceTimephasedData.Count; i++)
				{
					if (reportingResourceTimephasedDataSet.ResourceTimephasedData[i] == null)
					{
						throw new ArgumentNullException();
					}
					if (reportingResourceTimephasedDataSet.ResourceTimephasedData[i].TimeByDay >= dateTime3 && reportingResourceTimephasedDataSet.ResourceTimephasedData[i].TimeByDay < dateTime4 && reportingResourceTimephasedDataSet.ResourceTimephasedData[i].Capacity > 0m)
					{
						item = true;
						break;
					}
				}
			}
			list2.Add(item);
			string key = string.Format(CultureInfo.InvariantCulture, "TPD_col{0}", new object[1] { num++ });
			dictionary[key] = dateTime3;
			list.Add(dateTime3);
			dateTime3 = dateTime4;
		}
		list.Add(dateTime3);
		if (!dataTable2.Rows[0].IsNull("WADMIN_TS_IS_FUTURE_REP_ALLOWED") && (bool)dataTable2.Rows[0]["WADMIN_TS_IS_FUTURE_REP_ALLOWED"])
		{
			futureIndex = num + 1;
		}
		if (headerInfo != null)
		{
			headerInfo.TimephasedCount = dictionary.Count;
			headerInfo.FutureIndex = futureIndex;
			headerInfo.HasCaps = list2.ToArray();
			headerInfo.tpStartDates = list.ToArray();
		}
		return dictionary;
	}

	private void AddTimesheetLineActionComments(Guid tsUid, TimesheetDataSet ds)
	{
		DataTable dataTable = ds.Tables["Lines"];
		dataTable.Columns.Add("TS_ACTION_COMMENT", typeof(string));
		Dictionary<Guid, string> comments = (from dr in ds.Tables["Actions"].Rows.OfType<TimesheetDataSet.ActionsRow>()
			where (dr.TS_ACTION_ENUM == 2 || dr.TS_ACTION_ENUM == 3) && dr.GetValue<Guid?>("TS_LINE_UID").HasValue
			select dr).ToDictionary((TimesheetDataSet.ActionsRow dr) => dr.GetValue<Guid>("TS_LINE_UID"), (TimesheetDataSet.ActionsRow dr) => dr.TS_ACTION_COMMENT);
		(from dr in dataTable.Rows.OfType<TimesheetDataSet.LinesRow>()
			where dr.RowState != DataRowState.Deleted
			select dr).Apply(delegate(TimesheetDataSet.LinesRow dr)
		{
			dr["TS_ACTION_COMMENT"] = (comments.ContainsKey(dr.TS_LINE_UID) ? comments[dr.TS_LINE_UID] : string.Empty);
		});
	}

	private static void MarkReadOnlyLines(Timesheet ts, TimesheetDataSet ds)
	{
		ds.Lines.Columns.Add(new DataColumn("TS_LINE_READONLY", typeof(bool)));
		ts.AllLines.Apply(delegate(TimesheetLine line)
		{
			line.SetField("TS_LINE_READONLY", line.ReadOnly);
		});
	}

	private static void MarkAssignmentLines(Timesheet ts, TimesheetDataSet ds)
	{
		if (ds.Lines.HasColumn("TS_LINE_ASSIGNMENTEXISTS"))
		{
			return;
		}
		ds.Lines.Columns.Add(new DataColumn("TS_LINE_ASSIGNMENTEXISTS", typeof(bool)));
		ts.AllLines.Apply(delegate(TimesheetLine line)
		{
			line.SetField("TS_LINE_ASSIGNMENTEXISTS", value: false);
		});
		HashSet<Guid> assnUids = (from row in ds.Tables["Assignments"].Rows.OfType<DataRow>()
			select row.Field<Guid>("ASSN_UID")).ToSet();
		if (assnUids != null && assnUids.Count > 0)
		{
			ts.AllLines.Where((TimesheetLine line) => assnUids.Contains(line.AssignmentUid.Value)).Apply(delegate(TimesheetLine line)
			{
				line.SetField("TS_LINE_ASSIGNMENTEXISTS", value: true);
			});
		}
	}

	public string GetTimesheetForGridJsonFromViewUid(JsGridSerializerArguments gridSerializerArgs, Guid tsUid, Guid viewUid, string changesJson, string viewOptionsJson)
	{
		_context.Error.SendTraceTag(1681418869u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start GetTimesheetForGridJsonFromViewUid for tsUid='{0}'.", new object[1] { tsUid }));
		ViewOptions viewOptions = ViewOptions.FromJson(viewOptionsJson);
		Timesheet timesheet = new TimesheetLoaderForGrid(_context, tsUid, viewOptions).Load();
		if (timesheet == null || !CanUserReadTimesheet(timesheet) || _context.Error.HasErrors)
		{
			return null;
		}
		return SerializeTimesheetForGrid(timesheet, gridSerializerArgs, tsUid, viewUid, changesJson, viewOptions);
	}

	public string CreatePreviewTimesheetForGridJsonFromViewUid(Guid tsUid, Guid periodUid, byte preloadType, JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string viewOptionsJson, string changesJson, string tsName, string tsComments)
	{
		ViewOptions viewOptions = ViewOptions.FromJson(viewOptionsJson);
		Timesheet timesheet = null;
		TimeSheetSettingsAndPeriodDataSet timeSheetSettingsAndPeriodDataSet = ReadTimeSheetSettingsAndPeriod(tsUid, periodUid, null);
		if (timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod.Rows.Count > 0 && timeSheetSettingsAndPeriodDataSet.TimeSheetSettings.Rows.Count > 0 && !timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod[0].IsWPRD_UIDNull())
		{
			if (timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod[0].IsTS_UIDNull())
			{
				new View(_context).ReadViewWithRetry(ViewConstants.ViewType.TIMESHEET, ref viewUid);
				_context.Error.SendTraceTag(7456709u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "No timesheet for period {0}; rendering preview timesheet", periodUid);
				TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
				TimesheetDataSet.HeadersRow headersRow = timesheetDataSet.Headers.NewHeadersRow();
				headersRow.TS_UID = tsUid;
				headersRow.TS_NAME = tsName;
				headersRow.TS_COMMENTS = tsComments;
				headersRow.TS_ENTRY_MODE_ENUM = timeSheetSettingsAndPeriodDataSet.TimeSheetSettings[0].WADMIN_TS_DEF_ENTRY_MODE_ENUM;
				headersRow.WPRD_UID = periodUid;
				headersRow.RES_UID = _context.ResId;
				headersRow.TS_CREATOR_RES_UID = _context.ContextInfo.UserGuid;
				DataSet resourceTimesheetMgr = GetResourceTimesheetMgr(headersRow.RES_UID);
				headersRow.RES_TIMESHEET_MGR_UID = (Guid)resourceTimesheetMgr.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"];
				timesheetDataSet.Headers.AddHeadersRow(headersRow);
				Timesheet timesheet2 = CreatePreviewTimesheet(timesheetDataSet, (TimesheetEnum.PreloadType)preloadType, viewOptions, viewUid);
				if (timesheet2 != null)
				{
					return SerializeTimesheetForGrid(timesheet2, gridSerializerArgs, timesheet2.TimesheetUid, viewUid, changesJson, viewOptions, isPreviewTimesheet: true);
				}
				_context.Error.SendTraceTag(7456710u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.High, "Could not successfully create preview timesheet for period {0}", periodUid);
			}
			else if (timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod[0].TS_UID == tsUid)
			{
				_context.Error.SendTraceTag(7456711u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Found timesheet {0} for period {1}; loading", tsUid, periodUid);
				timesheet = new TimesheetLoaderForGrid(_context, tsUid, viewOptions).Load();
				if (timesheet != null)
				{
					return SerializeTimesheetForGrid(timesheet, gridSerializerArgs, timesheet.TimesheetUid, viewUid, changesJson, viewOptions);
				}
				_context.Error.SendTraceTag(7456712u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.High, "Timesheet {0} should exist, but Load failed", tsUid);
			}
			else
			{
				_context.Error.SendTraceTag(7456713u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.High, "User requested timesheet {0} for period {1}, found timesheet {2}; error.", tsUid, periodUid, timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod[0].TS_UID);
			}
		}
		else
		{
			_context.Error.SendTraceTag(7456714u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.High, "User requested timesheet {0} for period {1}, timesheet and period are both nonexistent; it's possible that no periods have been created.", tsUid, periodUid);
		}
		return string.Empty;
	}

	public string SerializeTimesheetForGrid(Timesheet ts, JsGridSerializerArguments gridSerializerArgs, Guid tsUid, Guid viewUid, string changesJson, ViewOptions viewOptions, bool isPreviewTimesheet = false)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Expected O, but got Unknown
		//IL_0d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Serialize timesheet for Grid", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			string formatStr = $"SerializeTimesheetForGridJsonFromViewUid: SiteId={_context.SiteId} ResId={_context.ResId} ViewId={viewUid}";
			_context.Error.SendTraceTag(7208987u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, formatStr);
			TimesheetDataSet ds = ts.GetDataSet();
			AddTimesheetLineActionComments(tsUid, ds);
			MarkReadOnlyLines(ts, ds);
			MarkAssignmentLines(ts, ds);
			string taskNameNotSpecified = PSResourceManager.PSI.GetString("TIMESHEET_TASK_NAME_NOT_SPECIFIED");
			(from dr in ds.Tables["Lines"].Rows.OfType<TimesheetDataSet.LinesRow>()
				where string.IsNullOrEmpty(dr.Field<string>("TS_LINE_CACHED_ASSIGN_NAME"))
				select dr).Apply(delegate(TimesheetDataSet.LinesRow dr)
			{
				dr["TS_LINE_CACHED_ASSIGN_NAME"] = taskNameNotSpecified;
			});
			(from dr in ds.Tables["Assignments"].Rows.OfType<DataRow>()
				where string.IsNullOrEmpty(dr.Field<string>("TASK_NAME"))
				select dr).Apply(delegate(DataRow dr)
			{
				dr["TASK_NAME"] = taskNameNotSpecified;
			});
			ds.AcceptChanges();
			_context.Error.SendTraceTag(1713424u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, "Start Timesheet.GetTimesheetForGridJsonFromViewUid.PrepareData");
			HeaderInfo headerInfo = new HeaderInfo(ts);
			headerInfo.TiedMode = ts.Settings.AdminSettings.SingleEntryModeEnabled;
			headerInfo.UnverifiedAllowed = ts.Settings.AdminSettings.AllowPersonalTasks;
			headerInfo.HoursPerDay = (float)ts.Settings.AdminSettings.HoursPerDay / 60000f;
			headerInfo.HoursPerWeek = (float)ts.Settings.AdminSettings.HoursPerWeek / 60000f;
			headerInfo.ServerCurrency = ts.Settings.AdminSettings.ServerCurrency;
			headerInfo.UserGuid = _context.ResId;
			headerInfo.PeriodClosed = ts.Period.PeriodState == TimesheetEnum.PeriodState.Closed;
			headerInfo.HasApprovalAuthority = viewOptions.isReviewPage && ts.HasApprovalAuthority;
			headerInfo.ProjectManagerApprovalRequired = ts.Settings.AdminSettings.PMCoordinationApprovalRequired;
			headerInfo.MinHoursPerTS = ts.Settings.AdminSettings.MinHoursPerTimesheet;
			headerInfo.MaxHoursPerTS = ts.Settings.AdminSettings.MaxHoursPerTimesheet;
			headerInfo.MaxHoursPerDay = ts.Settings.AdminSettings.MaxHoursPerDay;
			headerInfo.FixedApprovalRouting = ts.Settings.AdminSettings.FixedApprovalRouting;
			headerInfo.HasNegativeActuals = ts.AllLines.Any((TimesheetLine line) => line.Actuals.Any((Actuals actuals) => actuals.ActualWork < 0m || actuals.OvertimeWork < 0m));
			headerInfo.SubmittedTo = ds.Headers[0].Field<string>("TSUBMIT_TO_RES_NAME");
			headerInfo.ReviewedBy = ds.Headers[0].Field<string>("TPREVIOUS_APPROVER_RES_NAME");
			int num = 0;
			if (ts.ResourceUid == _context.ResId)
			{
				num = 2;
			}
			if (ts.HasAdjusterPermission)
			{
				num |= 0x40;
			}
			DataRow[] array = ds.Actions.Select(string.Format(CultureInfo.InvariantCulture, "{0} = '{1}'", new object[2] { "RES_UID", _context.ResId }));
			if (array.Length != 0)
			{
				num = (((byte)array[0]["TS_ACTION_ENUM"] != 1) ? (num | 0x10) : ((!headerInfo.HasApprovalAuthority) ? (num | 0x20) : (num | 8)));
			}
			headerInfo.UserRole = num;
			headerInfo.CanUserRecall = TimeSheetRecallPermissions.GetInstance(_context.ResId, ds.Headers[0], () => ds.Actions).IsRecallAllowed;
			Dictionary<string, DateTime> gridTimePhasedColumns = GetGridTimePhasedColumns(ds, headerInfo);
			if (_context.Error.HasErrors)
			{
				return null;
			}
			View view = new View(_context);
			ViewManager viewManager = new ViewManager();
			PWAViewReportsDataSet pWAViewReportsDataSet = null;
			pWAViewReportsDataSet = ((!isPreviewTimesheet) ? view.ReadTimesheetViewWithFallback(tsUid, ref viewUid) : view.ReadView(viewUid));
			viewManager.InitViewReportInfo(pWAViewReportsDataSet, viewUid, _context.LCID, normalizeCustomFieldNames: true);
			foreach (PWAViewReportField field in viewManager.Fields)
			{
				if (field.IsCustomField != 0)
				{
					field.SQLName = field.FieldUID.ToString(string.Empty, CultureInfo.InvariantCulture);
				}
			}
			PropertyManager propertyManager = new PropertyManager();
			TimesheetViewPropertyGroup timesheetViewPropertyGroup = new TimesheetViewPropertyGroup();
			propertyManager.Init(viewManager, timesheetViewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture));
			List<string> list = new List<string>();
			List<bool> list2 = new List<bool>();
			if (gridSerializerArgs.SortColumnNames != null)
			{
				list.AddRange(gridSerializerArgs.SortColumnNames);
				list2.AddRange(gridSerializerArgs.SortColumnOrders);
			}
			if (viewManager.SortBy != null)
			{
				list.Add(viewManager.SortBy);
				list2.Add(viewManager.SortByOrder == 1);
			}
			list.Insert(0, "LineType");
			list2.Insert(0, item: false);
			if (viewManager.Fields.Any((PWAViewReportField vf) => vf.SQLName == "TS_LINE_CACHED_ASSIGN_NAME") && !list.Contains("TS_LINE_CACHED_ASSIGN_NAME"))
			{
				list.Add("TS_LINE_CACHED_ASSIGN_NAME");
				list2.Add(item: false);
			}
			if (viewManager.Fields.Any((PWAViewReportField vf) => vf.SQLName == "TS_LINE_CLASS_NAME") && !list.Contains("TS_LINE_CLASS_NAME"))
			{
				list.Add("TS_LINE_CLASS_NAME");
				list2.Add(item: false);
			}
			gridSerializerArgs.SortColumnNames = list.ToArray();
			gridSerializerArgs.SortColumnOrders = list2.ToArray();
			TimesheetQueryInfo queryInfo = new TimesheetQueryInfo(_context, ds, ts.TextConverter, viewOptions, viewManager, headerInfo, gridTimePhasedColumns, TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks));
			gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
			gridSerializerArgs.GanttSchemeUid = viewManager.GanttSchemeUID;
			gridSerializerArgs.SerializeStyles = true;
			gridSerializerArgs.SerializeLookupTableInfo = true;
			ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(queryInfo, timesheetViewPropertyGroup, gridSerializerArgs);
			projectGridSerializerPopulator.EnableChanges(() => DeserializeChanges(changesJson, ts.TextConverter, ds.Tables["CFDefinition"]));
			projectGridSerializerPopulator.PopulateSerializer();
			GridSerializer serializer = projectGridSerializerPopulator.Serializer;
			serializer.GridFields.Where((GridField f) => f.PropertyTypeId == ConversionType.Date.ToString() || f.PropertyTypeId == ConversionType.StartDate.ToString() || f.PropertyTypeId == ConversionType.FinishDate.ToString()).Apply(delegate(GridField f)
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				f.Localizer = (ValueLocalizer)((DataRow row, object toConvert) => queryInfo.GetTextConvForRecord(row).ToString(ConversionType.Date, toConvert));
			});
			serializer.RegisterPropLookupType(new LookupTypeInfo("LineStatusLookupType", (IEnumerable<LookupTypeItem>)queryInfo.LineStatusLookupType));
			if (serializer.GridFieldMap.ContainsKey("TS_LINE_STATUS"))
			{
				serializer.GridFieldMap["TS_LINE_STATUS"].PropertyTypeId = "LineStatusLookupType";
			}
			serializer.GridColumns = queryInfo.BuildColumns();
			serializer.EnablePivotedGridPane(queryInfo.BuildPivotedColumns());
			serializer.AdditionalParams["headerinfo"] = headerInfo;
			serializer.AdditionalParams["commentFormat"] = PSResourceManager.PSI.GetString("TIMESHEET_TRANSACTION_FORMAT");
			serializer.BottomRecordKey = TimesheetConst.const_TotalLineGuid;
			if (headerInfo.TiedMode)
			{
				PermissionBitmask globalPermissions = _context.Security.GetGlobalPermissions();
				headerInfo.CanSelfAssignTasks = globalPermissions[PSSecurityGlobalPermission.SelfAssignTeamTasks];
				serializer.AdditionalParams["canCreateAssignment"] = globalPermissions[PSSecurityGlobalPermission.NewTaskAssignment];
				serializer.AdditionalParams["canReassign"] = globalPermissions[PSSecurityGlobalPermission.ReassignTask];
				serializer.AdditionalParams["summaryTaskMap"] = queryInfo.SummaryTaskMap;
				if (!KillSwitch.AssingmentActualWorkNullCheckKillSwitch_IsActivated)
				{
					List<Guid> assignmentLogList = new List<Guid>();
					serializer.AdditionalParams["assignmentsWithActuals"] = from row in ds.Tables["Assignments"].Rows.OfType<DataRow>().Where(delegate(DataRow row)
						{
							if (row["ASSN_ACT_WORK"] == DBNull.Value || row["ASSN_ACT_WORK"] == null)
							{
								assignmentLogList.Add(row.Field<Guid>("ASSN_UID"));
								return false;
							}
							return row.Field<decimal>("ASSN_ACT_WORK") > 0m;
						})
						select row.Field<Guid>("ASSN_UID");
					if (assignmentLogList.Any())
					{
						_context.Error.SendTraceTag(36315868u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Timesheet.GetTimesheetForGridJsonFromViewUid.PrepareData Assignments {0} have actual work as NULL", PSDBUtility.GuidListToCommaDelimitedString(assignmentLogList));
					}
				}
				else
				{
					serializer.AdditionalParams["assignmentsWithActuals"] = from row in ds.Tables["Assignments"].Rows.OfType<DataRow>()
						where row.Field<decimal>("ASSN_ACT_WORK") > 0m
						select row.Field<Guid>("ASSN_UID");
				}
			}
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			foreach (PWAViewReportField field2 in viewManager.Fields)
			{
				GridField val2 = serializer.GridFieldMap[field2.SQLName];
				if (val2.MultiValue || field2.SQLName.Equals("ASSN_REG_WORK", StringComparison.OrdinalIgnoreCase) || field2.SQLName.Equals("ASSN_IS_CONFIRMED", StringComparison.OrdinalIgnoreCase))
				{
					val2.EditMode = (EditMode)0;
					continue;
				}
				bool flag = false;
				if (field2.IsCustomField == 0)
				{
					if (field2.TableUID == new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}"))
					{
						flag = true;
						list3.Add(field2.SQLName);
					}
					else if (field2.TableUID == new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}"))
					{
						flag = true;
						list4.Add(field2.SQLName);
					}
				}
				if (field2.IsReadOnly || (flag && !ts.Settings.AdminSettings.SingleEntryModeEnabled) || (field2.IsCustomField == 0 && !flag && field2.SQLName != "TS_LINE_COMMENT"))
				{
					val2.EditMode = (EditMode)0;
				}
				else
				{
					val2.EditMode = (EditMode)3;
				}
			}
			serializer.AdditionalParams["assignmentFields"] = list3;
			serializer.AdditionalParams["taskFields"] = list4;
			serializer.AdditionalParams["classesRequireApproval"] = from c in ts.Settings.LineClasses
				where c.ApprovalRequired
				select c.LineUid;
			headerInfo.PeriodStartDate = ts.TextConverter.Date.ToString(ts.Period.Start);
			headerInfo.PeriodEndDate = ts.TextConverter.Date.ToString(ts.Period.Finish);
			headerInfo.TotalWork = ts.TextConverter.Work.ToString(queryInfo.TotalWork);
			serializer.AdditionalParams["PropertyManager"] = propertyManager;
			serializer.IncludeNonGridFields = true;
			SPMonitoredScope val3 = new SPMonitoredScope("Serialize Timesheet to JSon", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				return Serializer.Shared.SerializeToJson((object)serializer);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private ConversionType? GetConversionType(object recordKey, string fieldKey, Dictionary<Guid, byte> conversionTypes)
	{
		if (!Guid.TryParse(fieldKey, out var result))
		{
			return null;
		}
		if (conversionTypes.TryGetValue(result, out var value))
		{
			return (ConversionType)Enum.ToObject(typeof(ConversionType), value);
		}
		return null;
	}

	private NormalizedGridChangeList DeserializeChanges(string changesJson, TextConverter textConv, DataTable cfDefinitions)
	{
		Dictionary<Guid, byte> conversionTypes = cfDefinitions.Rows.OfType<DataRow>().ToDictionary((DataRow row) => row.Field<Guid>("MD_PROP_UID"), (DataRow row) => row.Field<byte>("MD_PROP_TYPE_ENUM"));
		NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(_context, ViewConstants.ViewType.TIMESHEET, textConv);
		normalizedGridChangeList.PopulateFromJson(changesJson, (object recordKey, string fieldKey) => GetConversionType(recordKey, fieldKey, conversionTypes));
		return normalizedGridChangeList;
	}

	public void ProcessGridUpdates(Guid prdUid, Guid tsUid, string changesJson, string viewOptionsJson, bool submit, Guid nextApproverUid, string comment, Guid[] submitLines, string tsName, string tsComment)
	{
		try
		{
			ViewOptions viewOptions = ViewOptions.FromJson(viewOptionsJson);
			Timesheet ts = null;
			if (prdUid == Guid.Empty)
			{
				ts = new TimesheetLoaderForGrid(_context, tsUid, viewOptions).Load();
			}
			else
			{
				TimeSheetSettingsAndPeriodDataSet timeSheetSettingsAndPeriodDataSet = ReadTimeSheetSettingsAndPeriod(tsUid, prdUid, null);
				if (timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod.Rows.Count > 0 && timeSheetSettingsAndPeriodDataSet.TimeSheetSettings.Rows.Count > 0)
				{
					if (timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod[0].IsTS_UIDNull())
					{
						TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
						TimesheetDataSet.HeadersRow headersRow = timesheetDataSet.Headers.NewHeadersRow();
						headersRow.TS_UID = tsUid;
						headersRow.TS_NAME = ((tsName != null) ? tsName : string.Empty);
						headersRow.TS_COMMENTS = ((tsComment != null) ? tsComment : string.Empty);
						headersRow.TS_ENTRY_MODE_ENUM = timeSheetSettingsAndPeriodDataSet.TimeSheetSettings[0].WADMIN_TS_DEF_ENTRY_MODE_ENUM;
						headersRow.WPRD_UID = prdUid;
						headersRow.RES_UID = _context.ResId;
						headersRow.TS_CREATOR_RES_UID = _context.ContextInfo.UserGuid;
						timesheetDataSet.Headers.AddHeadersRow(headersRow);
						CreateTimesheet(timesheetDataSet, TimesheetEnum.PreloadType.Default);
						ts = new TimesheetLoaderForGrid(_context, tsUid, viewOptions).Load();
					}
					else
					{
						if (!(timeSheetSettingsAndPeriodDataSet.TimeSheetPeriod[0].TS_UID == tsUid))
						{
							throw new InvalidOperationException("Cannot edit a timesheet with an incorrect UID");
						}
						ts = new TimesheetLoaderForGrid(_context, tsUid, viewOptions).Load();
					}
				}
			}
			if (ts == null)
			{
				throw new InvalidOperationException("Failed to create or load timesheet");
			}
			ts.TextConverter.Cost.MultiplierEnabled = true;
			NormalizedGridChangeList normalizedGridChangeList = DeserializeChanges(changesJson, ts.TextConverter, ts.GetDataSet().Tables["CFDefinition"]);
			if (normalizedGridChangeList.Any() || viewOptions.newTasks.Any() || viewOptions.importTasks.Any() || viewOptions.removedLines.Any() || ts.AllLines.Any((TimesheetLine line) => line.State == DataRowState.Added) || ts.RejectedAssignmentLines.Any() || ts.RemovedAssignmentLines.Any())
			{
				ts.ApplyChanges(normalizedGridChangeList);
				ts.Save();
			}
			if (_context.Error.HasErrors)
			{
				return;
			}
			string comment2 = string.Format(Thread.CurrentThread.CurrentUICulture, PSResourceManager.PSI.GetString("TIMESHEET_TRANSACTION_FORMAT"), new object[3]
			{
				ts.AuditorName,
				ts.TextConverter.Date.ToString(PlatformContextUtility.GetTodaysDate(_context), DateFormatType.ShortDate),
				comment
			});
			if (submit)
			{
				if (ts.Settings.AdminSettings.FixedApprovalRouting)
				{
					nextApproverUid = ts.ManagerUid;
				}
				ts.RejectedAssignmentLines.Apply(delegate(TimesheetLineData line)
				{
					ts.RemoveTimesheetLine(line.LineUid);
				});
				if (ts.AllLines.Any((TimesheetLine line) => line.ApprovalStatus == TimesheetEnum.LineStatus.Rejected))
				{
					_context.Error.AddGeneralErrorTag(1880083u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetLineInvalidStatus);
				}
				else
				{
					ts.Submit(nextApproverUid, comment2);
				}
			}
			else if (submitLines != null && submitLines.Any())
			{
				ISet<Guid> lineUids = submitLines.ToSet();
				ts.SubmitLines(ts.AllLines.Where((TimesheetLine line) => lineUids.Contains(line.LineUid)), comment2);
			}
		}
		catch (InvalidOperationException ex)
		{
			_context.Error.SendTraceTag(2232721u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, "Timesheet {0} could not be processed for the following reason: {1}", tsUid, ex);
		}
	}
}
internal class Timesheet : TimesheetData
{
	protected class SummedActuals
	{
		public Guid ProjectUid;

		public DateTime FinishDate;

		public decimal ActualValue;

		public decimal OvertimeValue;

		public bool IsManualTask;
	}

	protected const decimal IgnoreMaxHoursValue = 59940000m;

	protected const string ErrorTag = "Timesheet";

	protected Dictionary<Guid, TimesheetLine> _lines = new Dictionary<Guid, TimesheetLine>();

	protected List<TimesheetLineData> _removedLines = new List<TimesheetLineData>();

	protected List<TimesheetLineData> _rejectedLines = new List<TimesheetLineData>();

	private HashSet<Guid> _lockedAssignmentsUids = new HashSet<Guid>();

	private Lazy<bool> _hasApprovalAuthority;

	private Lazy<TimesheetEnum.AuditResType> _auditorType;

	private static PerfmonTimerCountWindow _submitCounter = new PerfmonTimerCountWindow(new PCID[1] { PCID.Timesheets_Submitted_LastHour });

	internal Guid AuditorUid { get; private set; }

	internal string AuditorName { get; private set; }

	public new TimesheetEnum.PreloadType PreloadType
	{
		get
		{
			if (base.PreloadType == TimesheetEnum.PreloadType.Default && Settings.AdminSettings.PreloadType == TimesheetEnum.PreloadType.AdminTimes)
			{
				return TimesheetEnum.PreloadType.AdminTimesAndAssignments;
			}
			return base.PreloadType;
		}
	}

	internal TimesheetEnum.AuditResType AuditorType => _auditorType.Value;

	public bool HasApprovalAuthority => _hasApprovalAuthority.Value;

	private TimeSheet.ViewOptions ViewOptions { get; set; }

	public TimesheetSettings Settings { get; private set; }

	public IPlatformContext Context { get; private set; }

	protected bool AutoApproval { get; set; }

	public bool HasAdjusterPermission => Context.Security.GetResourcePermissions(base.ResourceUid)[PSSecurityCategoryPermission.AdjustTimesheet];

	public TimesheetPeriod Period { get; private set; }

	public TextConverter TextConverter { get; private set; }

	public override bool ExceptionsNeedUpdate
	{
		get
		{
			if (!base.ExceptionsNeedUpdate)
			{
				return LinesHaveExceptions();
			}
			return true;
		}
	}

	public ReadOnlyCollection<TimesheetLine> AllLines => _lines.Values.ToList().AsReadOnly();

	public bool CurrentUserCanUpdate
	{
		get
		{
			if (!(Context.ResId == base.ResourceUid) && !HasAdjusterPermission)
			{
				return Settings.CurrentUserHasLineApprovalAuthority;
			}
			return true;
		}
	}

	public decimal TotalRecordedHours
	{
		get
		{
			decimal hours = 0m;
			_lines.Values.Apply(delegate(TimesheetLine line)
			{
				line.Actuals.Apply(delegate(Actuals actuals)
				{
					hours += actuals.ActualWork + actuals.OvertimeWork + actuals.NonbillableWork + actuals.NonbillableOvertimeWork;
				});
			});
			return hours;
		}
	}

	public IEnumerable<TimesheetLineData> RejectedAssignmentLines => _rejectedLines.Where((TimesheetLineData line) => line.IsStandardLine);

	public IEnumerable<TimesheetLineData> RemovedAssignmentLines => _removedLines.Where((TimesheetLineData line) => line.IsStandardLine);

	public IEnumerable<Guid> RemovedAssignmentUids => RemovedAssignmentLines.Select((TimesheetLineData line) => line.AssignmentUid.Value);

	internal Timesheet(TimesheetDataSet tsDs, TimesheetSettings settings, IPlatformContext context, TimeSheet.ViewOptions viewOptions)
		: base(tsDs)
	{
		Settings = settings;
		Context = context;
		ViewOptions = viewOptions;
		tsDs.Headers.Columns["TS_STATUS_ENUM"].ReadOnly = false;
		tsDs.Lines.Columns["TS_LINE_TASK_HIERARCHY"].ReadOnly = false;
		if (!tsDs.Lines.Columns.Contains("WASSN_LOCKDOWN_BY_MANAGER"))
		{
			tsDs.Lines.Columns.Add(new DataColumn("WASSN_LOCKDOWN_BY_MANAGER", typeof(bool)));
		}
		tsDs.CustomFields.Columns["INDICATOR_VALUE"].ReadOnly = false;
		IDictionary<Guid, DataRow> assignments = new Dictionary<Guid, DataRow>();
		if (tsDs.Tables["Assignments"] != null)
		{
			assignments = tsDs.Tables["Assignments"].BuildIndex((DataRow row2) => row2.Field<Guid>("ASSN_UID"));
			_lockedAssignmentsUids = new HashSet<Guid>(from row2 in tsDs.Tables["Assignments"].AsEnumerable()
				where row2.Field<bool>("WASSN_LOCKDOWN_BY_MANAGER")
				select row2.Field<Guid>("ASSN_UID"));
		}
		if (tsDs.Tables["Auditor"] != null && tsDs.Tables["Auditor"].Rows.Count == 1)
		{
			DataRow row = tsDs.Tables["Auditor"].Rows[0];
			AuditorName = row.Field<string>("RES_NAME");
			AuditorUid = row.Field<Guid>("RES_UID");
			_auditorType = new Lazy<TimesheetEnum.AuditResType>(() => GetAuditResType());
		}
		Dictionary<Guid, IGrouping<Guid, TimesheetDataSet.ActualsRow>> dictionary = (from actual in tsDs.Actuals.OfType<TimesheetDataSet.ActualsRow>()
			group actual by actual.TS_LINE_UID).ToDictionary((IGrouping<Guid, TimesheetDataSet.ActualsRow> actualGroup) => actualGroup.Key);
		Dictionary<Guid, IGrouping<Guid, TimesheetDataSet.CustomFieldsRow>> dictionary2 = (from cf in tsDs.CustomFields.OfType<TimesheetDataSet.CustomFieldsRow>()
			group cf by cf.TS_LINE_UID).ToDictionary((IGrouping<Guid, TimesheetDataSet.CustomFieldsRow> cfGroup) => cfGroup.Key);
		for (int num = 0; num < tsDs.Lines.Count; num++)
		{
			TimesheetDataSet.LinesRow linesRow = tsDs.Lines[num];
			Guid tS_LINE_UID = linesRow.TS_LINE_UID;
			IEnumerable<Actuals> actuals = Enumerable.Empty<Actuals>();
			IEnumerable<TimesheetCustomField> customFields = Enumerable.Empty<TimesheetCustomField>();
			if (dictionary.ContainsKey(tS_LINE_UID))
			{
				actuals = dictionary[tS_LINE_UID].Select((TimesheetDataSet.ActualsRow actualRow) => new Actuals(actualRow, null));
			}
			if (dictionary2.ContainsKey(tS_LINE_UID))
			{
				customFields = dictionary2[tS_LINE_UID].Select((TimesheetDataSet.CustomFieldsRow cfRow) => new TimesheetCustomField(cfRow));
			}
			TimesheetLine timesheetLine = new TimesheetLine(linesRow, actuals, customFields, this);
			bool flag = SyncCurrentAssignmentInfoAndCheckIfValid(timesheetLine, assignments);
			_lines.Add(tS_LINE_UID, timesheetLine);
			if (flag)
			{
				continue;
			}
			timesheetLine.ReadOnly = true;
			if (timesheetLine.ApprovalStatus != TimesheetEnum.LineStatus.Approved && timesheetLine.ApprovalStatus != TimesheetEnum.LineStatus.PendingApproval)
			{
				_rejectedLines.Add(timesheetLine);
				timesheetLine.Actuals.Apply(delegate(Actuals act)
				{
					act.ActualWork = 0m;
					act.NonbillableOvertimeWork = 0m;
					act.NonbillableWork = 0m;
					act.OvertimeWork = 0m;
					act.Planned = 0m;
				});
			}
		}
		AutoApproval = base.ResourceUid == base.ManagerUid || (HasAdjusterPermission && base.ResourceUid != Context.ResId);
		DataRow dataRow = tsDs.Tables["Periods"].Rows.OfType<DataRow>().FirstOrDefault((DataRow row2) => row2.Field<Guid>("WPRD_UID") == base.PeriodUid);
		if (dataRow == null)
		{
			Context.Error.SendTraceTag(653514u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Period {0} does not exist.", base.PeriodUid);
			Context.Error.AddGeneralErrorTag(653515u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralItemDoesNotExist);
			throw new InvalidOperationException("Could not retrieve period for timesheet");
		}
		Period = new TimesheetPeriod(dataRow);
		TextConverter = GetTextConverter();
		_hasApprovalAuthority = new Lazy<bool>(() => GetApprovalAuthority());
	}

	private bool GetApprovalAuthority()
	{
		return new TimeSheet(Context).HasApprovalAuthority(base.ResourceUid);
	}

	private void SyncApprovalStatus(TimesheetLine line, DataRow currentAssignment = null)
	{
		if (!Settings.AdminSettings.PMCoordinationEnabled)
		{
			return;
		}
		if (currentAssignment == null)
		{
			currentAssignment = FindAssignment(line.AssignmentUid.Value)?.AssignmentRow;
		}
		if (currentAssignment != null)
		{
			TimesheetEnum.LineStatus approvalStatus = line.ApprovalStatus;
			approvalStatus = ((currentAssignment.Field<byte?>("WASSN_ACTUALS_PENDING") == 2) ? TimesheetEnum.LineStatus.Rejected : approvalStatus);
			approvalStatus = ((currentAssignment.Field<bool?>("ASSN_RESPONSE_PENDING") == true) ? TimesheetEnum.LineStatus.PendingApproval : approvalStatus);
			approvalStatus = ((!currentAssignment.Field<bool>("WASSN_SEND_UPDATE_NEEDED")) ? approvalStatus : TimesheetEnum.LineStatus.Pending);
			if (line.ApprovalStatus == TimesheetEnum.LineStatus.Rejected && currentAssignment.Field<byte?>("ASSN_TRANS_ACTION_ENUM") == 1)
			{
				approvalStatus = TimesheetEnum.LineStatus.Approved;
			}
			line.ApprovalStatus = approvalStatus;
		}
	}

	private bool SyncCurrentAssignmentInfoAndCheckIfValid(TimesheetLine line, IDictionary<Guid, DataRow> assignments)
	{
		bool result = true;
		if (!assignments.TryGetValue(line.AssignmentUid.Value, out var value))
		{
			if (line.ValidationType == TimesheetEnum.ValidationType.Verified)
			{
				result = false;
			}
		}
		else
		{
			using (BatchedDataEditScope.CreateEditScope(line))
			{
				line.ReadOnly = value.Field<bool>("PROJ_IS_VISIBILITY_MODE");
				if (base.IsTimesheetInProgress)
				{
					line.SetField("WASSN_LOCKDOWN_BY_MANAGER", value.Field<bool>("WASSN_LOCKDOWN_BY_MANAGER"));
					SyncApprovalStatus(line, value);
					if (!line.TaskName.Equals(value.Field<string>("TASK_NAME"), StringComparison.Ordinal) && !value.IsNull("TASK_NAME"))
					{
						line.TaskName = value.Field<string>("TASK_NAME");
					}
				}
			}
		}
		if (base.IsTimesheetInProgress)
		{
			line.RevertUnchangedData();
		}
		return result;
	}

	public string GetResourceNameByUid(Guid resourceUid)
	{
		DataSet dataSet = Context.Dal.Resource.GuidsToNames(new HashSet<Guid> { resourceUid });
		DataTable dataTable = dataSet.Tables[0];
		if (dataTable.Rows.Count == 0)
		{
			Context.Error.AddGeneralErrorTag(9253859u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralItemDoesNotExist, resourceUid);
			return null;
		}
		return dataTable.Rows[0]["RES_NAME"].ToString();
	}

	public TimesheetLine GetLineByUid(Guid lineUid)
	{
		_lines.TryGetValue(lineUid, out var value);
		return value;
	}

	public List<Guid> GetTimesheetLineUids()
	{
		return _lines.Keys.ToList();
	}

	private TimesheetEnum.AuditResType GetAuditResType()
	{
		if (base.Status == TimesheetEnum.Status.InProgress || base.Status == TimesheetEnum.Status.Rejected)
		{
			if (base.ResourceUid != Context.ResId)
			{
				return TimesheetEnum.AuditResType.Invalid;
			}
			if (base.ResourceUid != Context.ContextInfo.UserGuid)
			{
				return TimesheetEnum.AuditResType.Surrogate;
			}
			return TimesheetEnum.AuditResType.Owner;
		}
		TimesheetDataSet.ActionsRow actionsRow = GetDataSet().Actions.OfType<TimesheetDataSet.ActionsRow>().FirstOrDefault();
		if (actionsRow != null && actionsRow.RES_UID == Context.ResId && !actionsRow.TS_ACTION_IS_HISTORY && actionsRow.IsNull("TS_LINE_UID"))
		{
			if (HasApprovalAuthority)
			{
				if (HasAdjusterPermission)
				{
					return TimesheetEnum.AuditResType.FinalApproverAdjuster;
				}
				return TimesheetEnum.AuditResType.FinalApprover;
			}
			if (HasAdjusterPermission)
			{
				return TimesheetEnum.AuditResType.AccepterAdjuster;
			}
			return TimesheetEnum.AuditResType.Accepter;
		}
		if (HasAdjusterPermission || Settings.CurrentUserHasLineApprovalAuthority)
		{
			return TimesheetEnum.AuditResType.Adjuster;
		}
		return TimesheetEnum.AuditResType.Invalid;
	}

	public TimesheetLineClass GetLineClass(Guid lineClassUid)
	{
		return Settings.GetLineClassByUid(lineClassUid);
	}

	protected override TimesheetDataSet.LinesRow AddTimesheetLine(Guid assignmentUid, Guid taskUid, Guid projectUid, Guid lineClassUid, string projectName, string assignmentName, TimesheetEnum.ValidationType validationType, TimesheetEnum.LineStatus lineStatus)
	{
		if (!GetLineClass(lineClassUid).Enabled)
		{
			throw new ArgumentException("Line class is disabled for requested uid: " + lineClassUid);
		}
		return base.AddTimesheetLine(assignmentUid, taskUid, projectUid, lineClassUid, projectName, assignmentName, validationType, lineStatus);
	}

	protected TimesheetLine AddTimesheetLine(Guid assignmentUid, Guid taskUid, Guid projectUid, Guid classUid, TimesheetEnum.ValidationType validationType, Guid lineUid, string taskName, string projectName, string comment)
	{
		TimesheetLine timesheetLine = null;
		switch (validationType)
		{
		case TimesheetEnum.ValidationType.Verified:
			timesheetLine = CreateAssignmentLine(assignmentUid, taskUid, projectUid, classUid, taskName, projectName);
			break;
		case TimesheetEnum.ValidationType.ProjectLevel:
			timesheetLine = CreateProjectLevelLine(projectUid, classUid, projectName);
			break;
		default:
			if (string.IsNullOrEmpty(taskName))
			{
				throw new ArgumentNullException("taskName");
			}
			timesheetLine = ((GetLineClass(classUid).ClassType == TimesheetEnum.LineClassType.Regular) ? CreatePersonalTaskLine(taskName, classUid, (assignmentUid != Guid.Empty) ? assignmentUid : PSUtility.NewSequentialUid(), (taskUid != Guid.Empty) ? taskUid : PSUtility.NewSequentialUid()) : CreateAdministrativeLine(taskName, classUid, addedInTimesheet: true));
			break;
		}
		using (BatchedDataEditScope.CreateEditScope(timesheetLine))
		{
			timesheetLine.LineUid = lineUid;
			timesheetLine.Comment = comment;
			TimesheetLineClass lineClass = GetLineClass(classUid);
			timesheetLine.SetField("TS_LINE_CLASS_TYPE", (byte)lineClass.ClassType);
			timesheetLine.SetField("TS_LINE_CLASS_NAME", lineClass.Name);
		}
		_lines.Add(timesheetLine.LineUid, timesheetLine);
		return timesheetLine;
	}

	public virtual List<TimesheetLine> AddNewLines(IEnumerable<TimeSheet.NewTask> newLines)
	{
		List<TimesheetLine> createdLines = new List<TimesheetLine>();
		using (BatchedDataEditScope.CreateEditScope(this))
		{
			IEnumerable<TimeSheet.NewTask> first = new TimeSheet.NewTask[0];
			if (base.IsTimesheetInProgress)
			{
				first = GetAutoPopulatedTasks(from line in newLines
					where line.catUid == TimesheetConst.const_StandardLineClassGuid
					select line.assnUid);
			}
			first.Concat(newLines.Where((TimeSheet.NewTask line) => IsLineUnique(line.assnUid, line.taskUid, line.projUid, line.catUid))).Apply(delegate(TimeSheet.NewTask line)
			{
				createdLines.Add(ImportTimesheetLine(line));
			});
		}
		return createdLines;
	}

	protected virtual IEnumerable<TimeSheet.NewTask> GetAutoPopulatedTasks(IEnumerable<Guid> userAddedAssignments)
	{
		IEnumerable<TimeSheet.NewTask> result = new TimeSheet.NewTask[0];
		if ((PreloadType & TimesheetEnum.PreloadType.Assignments) == TimesheetEnum.PreloadType.Assignments)
		{
			result = GetNewTasks(userAddedAssignments, GetLineClass(TimesheetConst.const_StandardLineClassGuid), Period.Start, "NewAssignments");
		}
		return result;
	}

	public void ImportActualsAndCustomFields(IEnumerable<Guid> assignmentUids, ISet<Guid> userImported)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet::ImportActualsAndCustomFields");
		try
		{
			HashSet<Guid> uniqueAssignments = new HashSet<Guid>(assignmentUids);
			Dictionary<Guid, TimesheetLine> dictionary = _lines.Values.Where((TimesheetLine line) => uniqueAssignments.Contains(line.AssignmentUid.Value) && line.IsStandardLine && !line.ReadOnly).ToDictionary((TimesheetLine line) => line.AssignmentUid.Value);
			HashSet<Guid> hashSet = dictionary.Keys.ToSet();
			if (dictionary.Any())
			{
				ISqlBatchRequest sqlBatchRequest = Context.Dal.GetSqlBatchRequest("ImportActualsAndCustomFields");
				BatchResultForQuery<DataSet> batchResultForQuery = Context.Dal.Operational.Timesheet.ReadCustomFieldsForAssignments(sqlBatchRequest, hashSet);
				BatchResultForQuery<StatusingPageLoadDataSet> batchResultForQuery2 = Context.Dal.Operational.Statusing.ReadTimePhasedDataForAssignments(sqlBatchRequest, hashSet);
				sqlBatchRequest.ProcessRequests();
				DataSet dataSet = batchResultForQuery.DataSet;
				StatusingPageLoadDataSet dataSet2 = batchResultForQuery2.DataSet;
				ImportActuals(dictionary, userImported, acceptChanges: true, dataSet2);
				ImportCustomFieldsFromDataSet(dictionary, dataSet);
			}
			RemoveLockedEmptyLines();
			RevertUnchangedData();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RemoveLockedEmptyLines()
	{
		AllLines.Apply(delegate(TimesheetLine line)
		{
			if (_lockedAssignmentsUids.Contains(line.AssignmentUid.Value))
			{
				line.ReadOnly = true;
				if (line.Actuals.All((Actuals actual) => actual.ActualWork == 0m && actual.OvertimeWork == 0m))
				{
					RemoveTimesheetLine(line.LineUid);
				}
			}
		});
	}

	private void ImportCustomFieldsFromDataSet(Dictionary<Guid, TimesheetLine> assignmentUidToLine, DataSet customFields)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet::ImportCustomFieldsFromDataSet");
		try
		{
			RolldownCustomFieldValues(customFields.Tables[0], customFields.Tables[1]);
			RolldownCustomFieldValues(customFields.Tables[0], customFields.Tables[2]);
			customFields.Tables[0].Rows.OfType<DataRow>().Apply(delegate(DataRow customFieldRow)
			{
				TimesheetLine line = assignmentUidToLine[customFieldRow.Field<Guid>("ASSN_UID")];
				UpsertCustomField(line, customFieldRow);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void RolldownCustomFieldValues(DataTable target, DataTable source)
	{
		if (source.Rows.Count == 0)
		{
			return;
		}
		var dictionary = target.BuildIndex((DataRow row2) => new
		{
			Assignment = row2.Field<Guid>("ASSN_UID"),
			MdPropUid = row2.Field<Guid>("MD_PROP_UID")
		});
		foreach (DataRow row in source.Rows)
		{
			if (!dictionary.ContainsKey(new
			{
				Assignment = row.Field<Guid>("ASSN_UID"),
				MdPropUid = row.Field<Guid>("MD_PROP_UID")
			}))
			{
				target.ImportRow(row);
			}
		}
		target.AcceptChanges();
	}

	private void ImportActuals(Dictionary<Guid, TimesheetLine> assignmentUidToLine, ISet<Guid> userImported, bool acceptChanges, StatusingPageLoadDataSet pageLoadDataSet)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet::ImportActuals");
		try
		{
			using (BatchedDataEditScope.CreateEditScope(this))
			{
				Statusing statusing = new Statusing(Context);
				Dictionary<Guid, IEnumerable<Guid>> projAssignments = (from line in assignmentUidToLine.Values
					group line by line.ProjectUid).ToDictionary((IGrouping<Guid, TimesheetLine> projGroup) => projGroup.Key, (IGrouping<Guid, TimesheetLine> projGroup) => projGroup.Select((TimesheetLine line) => line.AssignmentUid.Value));
				StatusingTimephasedActualsDataSet timephasedActuals = statusing.ReadStatusTimephasedDataForTimesheetFromDataSet(projAssignments, Period.Start, Period.Finish, (long)TimeSpan.FromDays(1.0).TotalMinutes, pageLoadDataSet);
				ImportActualsFromDataSet(assignmentUidToLine, userImported, acceptChanges, timephasedActuals);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void ImportActualsFromDataSet(Dictionary<Guid, TimesheetLine> assignmentUidToLine, ISet<Guid> userImported, bool acceptChanges, StatusingTimephasedActualsDataSet timephasedActuals)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet::ImportActualsFromDataSet");
		try
		{
			bool importLineClasses = Settings.AdminSettings.ImportAllLineClasses;
			IEnumerable<IGrouping<Guid, StatusingTimephasedActualsDataSet.AssignmentTimephasedDataRow>> enumerable = from row in timephasedActuals.AssignmentTimephasedData.OfType<StatusingTimephasedActualsDataSet.AssignmentTimephasedDataRow>()
				group row by row.AssignmentUID;
			enumerable.Apply(delegate(IGrouping<Guid, StatusingTimephasedActualsDataSet.AssignmentTimephasedDataRow> assignmentGroup)
			{
				TimesheetLine line = assignmentUidToLine[assignmentGroup.Key];
				bool hadActuals = line.ClearBillableActuals(userImported);
				assignmentGroup.Apply(delegate(StatusingTimephasedActualsDataSet.AssignmentTimephasedDataRow importedActuals)
				{
					DateTime date = ((base.EntryMode == TimesheetEnum.EntryMode.Daily) ? importedActuals.TimeByDay : GetWeekStartDate(importedActuals.TimeByDay));
					Actuals actuals = line[date];
					using (BatchedDataEditScope.CreateEditScope(actuals))
					{
						actuals.Planned += importedActuals.AssignmentWork;
						if (userImported.Contains(importedActuals.AssignmentUID))
						{
							if (importLineClasses)
							{
								SumActualsForAssignment(_lines.Values, assignmentGroup.Key, date, out var totalActualWorkForNonStandardLines, out var totalOvertimeWorkForNonStandardLines, out var totalActualNonBillableWorkForAllLines, out var totalOvertimeNonBillableWorkForAllLines);
								actuals.ActualWork += importedActuals.AssignmentActualWork - importedActuals.AssignmentActualOvertimeWork - totalActualWorkForNonStandardLines - totalActualNonBillableWorkForAllLines;
								actuals.OvertimeWork += importedActuals.AssignmentActualOvertimeWork - totalOvertimeWorkForNonStandardLines - totalOvertimeNonBillableWorkForAllLines;
							}
							else
							{
								actuals.ActualWork += importedActuals.AssignmentActualWork - importedActuals.AssignmentActualOvertimeWork - actuals.NonbillableWork;
								actuals.OvertimeWork += importedActuals.AssignmentActualOvertimeWork - actuals.NonbillableOvertimeWork;
							}
						}
						else if (acceptChanges)
						{
							actuals.AcceptChanges();
						}
					}
					if (userImported.Contains(importedActuals.AssignmentUID) && !hadActuals && acceptChanges && actuals.ActualWork == 0m && actuals.OvertimeWork == 0m && Settings.AdminSettings.SingleEntryModeEnabled)
					{
						actuals.AcceptChanges();
					}
				});
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void SumActualsForAssignment(IEnumerable<TimesheetLine> lines, Guid assignmentId, DateTime date, out decimal totalActualWorkForNonStandardLines, out decimal totalOvertimeWorkForNonStandardLines, out decimal totalActualNonBillableWorkForAllLines, out decimal totalOvertimeNonBillableWorkForAllLines)
	{
		totalActualWorkForNonStandardLines = 0m;
		totalOvertimeWorkForNonStandardLines = 0m;
		totalActualNonBillableWorkForAllLines = 0m;
		totalOvertimeNonBillableWorkForAllLines = 0m;
		IEnumerable<TimesheetLine> enumerable = lines.Where((TimesheetLine l) => l.AssignmentUid == assignmentId);
		foreach (TimesheetLine item in enumerable)
		{
			Actuals actuals = item[date];
			totalActualNonBillableWorkForAllLines += actuals.NonbillableWork;
			totalOvertimeNonBillableWorkForAllLines += actuals.NonbillableOvertimeWork;
			if (!item.IsStandardLine)
			{
				totalOvertimeWorkForNonStandardLines += actuals.OvertimeWork;
				totalActualWorkForNonStandardLines += actuals.ActualWork;
			}
		}
	}

	protected TimesheetLine ImportTimesheetLine(TimeSheet.NewTask importedLine)
	{
		return AddTimesheetLine(importedLine.assnUid, importedLine.taskUid, importedLine.projUid, importedLine.catUid, (TimesheetEnum.ValidationType)importedLine.validationType, importedLine.lineUid, GlobalObject.unescape(importedLine.taskName ?? string.Empty), GlobalObject.unescape(importedLine.projName), GlobalObject.unescape(importedLine.comment ?? string.Empty));
	}

	private TimesheetLine CreateProjectLevelLine(Guid projectUid, Guid lineClassUid, string projectName)
	{
		if (!Settings.AdminSettings.AllowProjectLevel)
		{
			throw new InvalidOperationException("Project Level tasks are disabled");
		}
		TimesheetLine timesheetLine = new TimesheetLine(AddTimesheetLine(projectUid, projectUid, projectUid, lineClassUid, projectName, PSResourceManager.PSI.GetString("TIMESHEET_TOPLEVEL_TASK_NAME"), TimesheetEnum.ValidationType.ProjectLevel, TimesheetEnum.LineStatus.NotApplicable), new Actuals[0], new TimesheetCustomField[0], this);
		timesheetLine.SetField("TS_LINE_CLASS_TYPE", (byte)0);
		timesheetLine.lineAddedInTS = false;
		return timesheetLine;
	}

	public TimesheetLine AddProjectLevelLine(Guid projectUid, Guid lineClassUid, string projectName)
	{
		TimesheetLine timesheetLine = CreateProjectLevelLine(projectUid, lineClassUid, projectName);
		_lines.Add(timesheetLine.LineUid, timesheetLine);
		return timesheetLine;
	}

	[Conditional("DEBUG")]
	private void VerifyLineIsUnique(Guid assignmentUid, Guid taskUid, Guid projectUid, Guid lineClassUid)
	{
		if (!IsLineUnique(assignmentUid, taskUid, projectUid, lineClassUid))
		{
			throw new ArgumentException("Assignment line already exists for assignment uid: " + assignmentUid);
		}
	}

	private bool IsLineUnique(Guid assignmentUid, Guid taskUid, Guid projectUid, Guid lineClassUid)
	{
		if (!_lines.Values.Any(delegate(TimesheetLine line)
		{
			if (line.AssignmentUid == assignmentUid)
			{
				Guid? taskUid2 = line.TaskUid;
				Guid guid = taskUid;
				if (taskUid2.HasValue && taskUid2.GetValueOrDefault() == guid && line.ProjectUid == projectUid)
				{
					return line.ClassUid == lineClassUid;
				}
			}
			return false;
		}))
		{
			return true;
		}
		if (projectUid != TimesheetConst.const_AdminTimeProjectGuid)
		{
			return false;
		}
		return GetLineClass(lineClassUid).AllowMultiLine;
	}

	protected void AddTaskData(TimesheetLine line)
	{
		if (line.TaskUid == Guid.Empty || line.ProjectUid == Guid.Empty)
		{
			AssignmentData assignmentData = FindAssignment(line.AssignmentUid.Value);
			line.TaskUid = assignmentData.TaskUid;
			line.ProjectUid = assignmentData.ProjectUid;
		}
		TaskData taskData = FindTask(line.TaskUid.Value);
		if (taskData != null)
		{
			line.SetField("TASK_IS_MANUAL", taskData.TaskIsManual);
			line.SetField("SUMMARY_TASK_START_DATE", taskData.SummaryTaskStartDate);
			line.SetField("SUMMARY_TASK_FINISH_DATE", taskData.SummaryTaskFinishDate);
			line.SetField("PIN_TASK_START_DATE", taskData.PinnedTaskStartDate);
			line.SetField("PIN_TASK_FINISH_DATE", taskData.PinnedTaskFinishDate);
			line.TaskHierarchy = taskData.TaskHierarchy;
		}
	}

	protected virtual TimesheetLine CreateAssignmentLine(Guid assignmentUid, Guid taskUid, Guid projectUid, Guid lineClassUid, string taskName, string projectName)
	{
		TimesheetLine timesheetLine = new TimesheetLine(AddTimesheetLine(assignmentUid, taskUid, projectUid, lineClassUid, projectName, taskName, TimesheetEnum.ValidationType.Verified, Settings.AdminSettings.PMCoordinationEnabled ? TimesheetEnum.LineStatus.Approved : TimesheetEnum.LineStatus.NotApplicable), new Actuals[0], new TimesheetCustomField[0], this);
		using (BatchedDataEditScope.CreateEditScope(timesheetLine))
		{
			AddTaskData(timesheetLine);
			SyncApprovalStatus(timesheetLine);
			return timesheetLine;
		}
	}

	public TimesheetLine AddAssignmentLine(Guid assignmentUid, Guid taskUid, Guid projectUid, Guid lineClassUid, string taskName, string projectName)
	{
		TimesheetLine timesheetLine = CreateAssignmentLine(assignmentUid, taskUid, projectUid, lineClassUid, taskName, projectName);
		_lines.Add(timesheetLine.LineUid, timesheetLine);
		return timesheetLine;
	}

	public TimesheetLine GetStandardLineForAssignment(Guid assignmentUid)
	{
		return _lines.Values.FirstOrDefault((TimesheetLine line) => line.AssignmentUid == assignmentUid && line.IsStandardLine);
	}

	private bool LinesHaveExceptions()
	{
		return _lines.Values.Any(delegate(TimesheetLine line)
		{
			TimesheetLineClass lineClass = GetLineClass(line.ClassUid);
			if (lineClass.ClassType == TimesheetEnum.LineClassType.Regular)
			{
				return false;
			}
			if (line.State == DataRowState.Deleted)
			{
				return true;
			}
			return (!lineClass.ApprovalRequired || AutoApproval) ? line.Actuals.Any((Actuals actual) => actual.State != DataRowState.Unchanged) : (!HaveRecordedActuals(line.Actuals));
		});
	}

	private bool HaveRecordedActuals(IEnumerable<Actuals> actuals)
	{
		return actuals.Any((Actuals actual) => (actual.State == DataRowState.Modified || actual.State == DataRowState.Added) && (actual.ActualWork > 0m || actual.Planned > 0m));
	}

	protected virtual void UpdateRegularLineStatus(TimesheetLine line)
	{
		if (Settings.AdminSettings.PMCoordinationEnabled)
		{
			if (line.State == DataRowState.Added && !line.Actuals.Any((Actuals actuals) => actuals.State != DataRowState.Added))
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.Approved;
			}
			else if ((line.State == DataRowState.Modified && !string.Equals(line.Comment, line.OriginalValues.Comment, StringComparison.Ordinal)) || line.Actuals.Any((Actuals actuals) => actuals.State != DataRowState.Unchanged))
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.Pending;
			}
			else if (line.ApprovalStatus == TimesheetEnum.LineStatus.NotApplicable)
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.Approved;
			}
		}
		else if (line.ApprovalStatus != TimesheetEnum.LineStatus.NotApplicable)
		{
			line.ApprovalStatus = TimesheetEnum.LineStatus.NotApplicable;
		}
	}

	private void UpdateAdministrativeLineStatus(TimesheetLine line)
	{
		if (GetLineClass(line.ClassUid).ApprovalRequired && !AutoApproval)
		{
			if (line.ApprovalStatus != TimesheetEnum.LineStatus.PendingApproval)
			{
				if (HaveRecordedActuals(line.Actuals) || line.ApprovalStatus == TimesheetEnum.LineStatus.Pending)
				{
					line.ApprovalStatus = TimesheetEnum.LineStatus.Pending;
				}
				else
				{
					line.ApprovalStatus = TimesheetEnum.LineStatus.Approved;
				}
			}
		}
		else if (line.ApprovalStatus != TimesheetEnum.LineStatus.Approved)
		{
			line.ApprovalStatus = TimesheetEnum.LineStatus.Approved;
		}
	}

	private void UpdateLineStatus()
	{
		_lines.Values.Apply(delegate(TimesheetLine line)
		{
			if (line.IsRegularAssignmentLine && line.State != DataRowState.Deleted && (AuditorType == TimesheetEnum.AuditResType.Owner || AuditorType == TimesheetEnum.AuditResType.Surrogate))
			{
				UpdateRegularLineStatus(line);
			}
			else if (line.ValidationType == TimesheetEnum.ValidationType.Unverified && line.ProjectUid != TimesheetConst.const_UnverifiedProjectGuid)
			{
				UpdateAdministrativeLineStatus(line);
			}
		});
	}

	private bool VerifyTimesheetHours()
	{
		Dictionary<DateTime, SummedActuals> dailyTotals = new Dictionary<DateTime, SummedActuals>();
		_lines.Values.Apply(delegate(TimesheetLine line)
		{
			line.Actuals.Apply(delegate(Actuals actuals)
			{
				if (!dailyTotals.TryGetValue(actuals.StartDate, out var value))
				{
					value = new SummedActuals
					{
						FinishDate = actuals.FinishDate
					};
					dailyTotals[actuals.StartDate] = value;
				}
				value.ActualValue += actuals.ActualWork + actuals.OvertimeWork + actuals.NonbillableWork + actuals.NonbillableOvertimeWork;
			});
		});
		bool checkMaxDaily = Settings.AdminSettings.MaxHoursPerDay < 59940000m && Settings.AdminSettings.MaxHoursPerDay > 0m;
		bool exceededMax = false;
		decimal totalHours = 0m;
		dailyTotals.Apply(delegate(KeyValuePair<DateTime, SummedActuals> day)
		{
			int num = (day.Value.FinishDate - day.Key).Days + 1;
			if (checkMaxDaily && day.Value.ActualValue > Settings.AdminSettings.MaxHoursPerDay * (decimal)num)
			{
				Context.Error.SendTraceTag(653516u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Timesheet {0} was submitted by resource {1}, which exceeded the allowable maximum hours. (maximum hours per day {2}, submitted hours per day {3})", base.TimesheetUid, Context.ResId, (float)(Settings.AdminSettings.MaxHoursPerDay / 60000m), (float)(day.Value.ActualValue / 60000m));
				Context.Error.AddGeneralErrorTag(653517u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetMaxHourPerDayExceeded, base.TimesheetUid, (float)(Settings.AdminSettings.MaxHoursPerDay / 60000m), (float)(day.Value.ActualValue / 60000m));
				exceededMax = true;
			}
			totalHours += day.Value.ActualValue;
		});
		if (totalHours < Settings.AdminSettings.MinHoursPerTimesheet || (totalHours > Settings.AdminSettings.MaxHoursPerTimesheet && Settings.AdminSettings.MaxHoursPerTimesheet < 59940000m))
		{
			Context.Error.SendTraceTag(653518u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Resource {0} submitted timesheet {1} ({2} hours) which did not meet either the maximum ({3}) and/or minimum hours ({4}) required for an individual timesheet.", Context.ResId, base.TimesheetUid, (float)(totalHours / 60000m), (int)(Settings.AdminSettings.MaxHoursPerTimesheet / 60000m), (float)(Settings.AdminSettings.MinHoursPerTimesheet / 60000m));
			Context.Error.AddGeneralErrorTag(653519u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetHoursPerTSLimitExceeded, (float)(totalHours / 60000m), (float)(Settings.AdminSettings.MinHoursPerTimesheet / 60000m), (int)(Settings.AdminSettings.MaxHoursPerTimesheet / 60000m));
			exceededMax = true;
		}
		return !exceededMax;
	}

	protected void ProcessPreEventFailure()
	{
		string timesheetComment = PSResourceManager.PSI.GetString("TIMESHEET_ACTION_CANCELED_BY_EVENT");
		IEnumerable<PSErrorInfo> source = from errorInfo in Context.Error.GetAllErrors().OfType<PSErrorInfo>().Reverse()
			where errorInfo.ErrId == PSErrorID.GeneralActionCanceledByEventHandler
			select errorInfo;
		if (source.Count() != 0)
		{
			PSErrorInfo pSErrorInfo = source.First();
			if (pSErrorInfo.ErrorAttributes != null && pSErrorInfo.ErrorAttributes.Length > 0)
			{
				timesheetComment = pSErrorInfo.ErrorAttributes[0];
			}
		}
		Context.Dal.Operational.Timesheet.UpdateTimesheetComment(base.TimesheetUid, timesheetComment);
	}

	public void ReviewLines(ISet<Guid> lineUids, TimesheetEnum.Action action, string comment)
	{
		bool needsExceptions = false;
		bool statusChange = false;
		bool autoApprove = false;
		bool reviewedAdministrative = false;
		bool reviewedAssignments = false;
		ReportingResourceDataSet resourceData = Context.Dal.Resource.GetResourceData(Context.ResId);
		string approverName = null;
		if (resourceData != null && resourceData.ResourceData != null && resourceData.ResourceData.Count == 1)
		{
			approverName = (resourceData.ResourceData[0].IsResourceNameNull() ? null : resourceData.ResourceData[0].ResourceName);
		}
		else
		{
			Context.Error.SendTraceTag(6682640u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.High, "Cannot find the approver by res_id: {0} from context", Context.ResId);
		}
		GetDataSet().Lines.AcceptChanges();
		IEnumerable<Guid> enumerable = from l in _lines.Values
			where lineUids.Contains(l.LineUid) && l.ApprovalStatus == TimesheetEnum.LineStatus.PendingApproval && l.AssignmentUid.HasValue
			select l.AssignmentUid.Value;
		StatusTransactionDataSet transactions = Context.Dal.Operational.Statusing.ReadTransactionsByAssnUids(enumerable.ToSet(), new List<int> { 1 });
		_lines.Values.Where((TimesheetLine line) => lineUids.Contains(line.LineUid) && line.ApprovalStatus == TimesheetEnum.LineStatus.PendingApproval).Apply(delegate(TimesheetLine line)
		{
			if (action == TimesheetEnum.Action.Approve)
			{
				bool flag = false;
				if (transactions != null && transactions.Tables.Count > 0 && transactions.Tables[0].Rows.OfType<StatusTransactionDataSet.StatusTransactionsRow>().Count((StatusTransactionDataSet.StatusTransactionsRow r) => r.ASSN_UID.Equals(line.AssignmentUid)) > 1)
				{
					flag = true;
				}
				line.ApprovalStatus = ((!flag) ? TimesheetEnum.LineStatus.Approved : TimesheetEnum.LineStatus.PendingApproval);
			}
			else
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.Rejected;
			}
			if ((line.ApprovalStatus == TimesheetEnum.LineStatus.Approved || line.ApprovalStatus == TimesheetEnum.LineStatus.Rejected) && TimesheetDal.IsModifiedDateDatabaseUpgradeInstalled(Context.Dal))
			{
				line.ModDate = DateTime.UtcNow;
			}
			line.Comment = comment;
			line.ApproverUid = Context.ResId;
			line.ApproverName = approverName;
			if (GetLineClass(line.ClassUid).ClassType != TimesheetEnum.LineClassType.Regular)
			{
				needsExceptions = true;
				reviewedAdministrative = true;
			}
			else
			{
				reviewedAssignments = true;
			}
		});
		Context.Dal.Transact(delegate
		{
			Context.Dal.Operational.Timesheet.UpdateTimesheetLineStatus(GetDataSet().Lines);
			Context.Dal.Operational.Timesheet.UpdateLineTransactions(base.TimesheetUid, lineUids, Context.ResId, System.Convert.ToByte(action), comment);
			if (action == TimesheetEnum.Action.Reject && (reviewedAdministrative || (reviewedAssignments && Settings.AdminSettings.PMCoordinationApprovalRequired)))
			{
				Context.Dal.Operational.Timesheet.ReviewTimesheet(base.TimesheetUid, Context.ResId, 4, 3, comment, clearActions: true);
				base.Status = TimesheetEnum.Status.Rejected;
				statusChange = true;
			}
			else
			{
				bool linesPending = false;
				bool adminLinesPending = false;
				_lines.Values.Apply(delegate(TimesheetLine line)
				{
					if (line.ApprovalStatus == TimesheetEnum.LineStatus.Pending || line.ApprovalStatus == TimesheetEnum.LineStatus.PendingApproval || line.ApprovalStatus == TimesheetEnum.LineStatus.Rejected)
					{
						linesPending = true;
						Context.Error.SendTraceTag(20502595u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Line {0} pending with status {1} for timesheet {2}.", line.LineUid, line.ApprovalStatus, base.TimesheetUid);
						if (GetLineClass(line.ClassUid).ClassType != TimesheetEnum.LineClassType.Regular)
						{
							adminLinesPending = true;
						}
					}
				});
				Context.Error.SendTraceTag(20502596u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Checking to see if timesheet {0} with linesPending={1} and adminLinesPending={2} is ready to by submitted.", base.TimesheetUid, linesPending, adminLinesPending);
				if (base.Status == TimesheetEnum.Status.PendingSubmit && (!linesPending || (!adminLinesPending && !Settings.AdminSettings.PMCoordinationApprovalRequired)))
				{
					base.Status = TimesheetEnum.Status.Submitted;
					Context.Error.SendTraceTag(20502597u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "No pending lines, changing timesheet {0} to Submitted.", base.TimesheetUid);
					new TimeSheet(Context).UpdateTimesheetStatusNoResult(base.TimesheetUid, System.Convert.ToByte(base.Status), controlledByOwner: false);
					Guid nextApproverUid = GetNextApproverUid();
					Context.Error.SendTraceTag(20502598u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The next approver of timesheet {0} is {1}.", base.TimesheetUid, nextApproverUid);
					if (nextApproverUid == base.ResourceUid)
					{
						Context.Error.SendTraceTag(20502599u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Setting autoApprove to true for timesheet {0}.", base.TimesheetUid);
						autoApprove = true;
					}
				}
			}
		});
		QueueSystem.SendTimesheetSaveMessage(Context, base.TimesheetUid);
		if (statusChange)
		{
			Context.Error.SendTraceTag(20502600u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Changing status of timesheet {0} to {1}", base.TimesheetUid, base.Status);
			QueueSystem.SendTimesheetStatusChangeMessage(Context, base.TimesheetUid, base.Status, DateTime.UtcNow, Context.ResId, Context.UserName);
		}
		if (action == TimesheetEnum.Action.Approve && needsExceptions)
		{
			UpdateExceptions(Context);
		}
		if (autoApprove)
		{
			Context.Error.SendTraceTag(20502601u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Calling ReviewTimesheet to auto approve timesheet {0}", base.TimesheetUid);
			if (ReviewTimesheet(TimesheetEnum.Action.Approve, Guid.Empty, PSResourceManager.PSI.GetString("TIMESHEET_REVIEW_AUTO_COMMENT")))
			{
				base.Status = TimesheetEnum.Status.Approved;
			}
		}
		DataSet dataSet = Context.Dal.Operational.Timesheet.ReadMinimalTimesheets(new Guid[1] { base.TimesheetUid }.ToSet());
		if (dataSet.Tables.Contains("Timesheets") && dataSet.Tables["Timesheets"].Rows.Count > 0)
		{
			DataRow row = dataSet.Tables["Timesheets"].Rows[0];
			TimesheetEnum.Status status = (TimesheetEnum.Status)row.Field<byte>("TS_STATUS_ENUM");
			if (status == TimesheetEnum.Status.PendingSubmit && _lines.Values.Where((TimesheetLine line) => line.ApprovalStatus != TimesheetEnum.LineStatus.Approved).Count() == 0)
			{
				Context.Error.SendTraceTag(20502602u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Timesheet {0} is Pending Submit, but all of its lines are approved.", base.TimesheetUid);
			}
			DataSet resourceTimesheetMgr = Context.Dal.Operational.Timesheet.GetResourceTimesheetMgr(base.ResourceUid);
			if (resourceTimesheetMgr.Tables.Count > 0 && resourceTimesheetMgr.Tables[0].Rows.Count > 0 && resourceTimesheetMgr.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"] != DBNull.Value)
			{
				if (status == TimesheetEnum.Status.Submitted && base.ResourceUid == (Guid)resourceTimesheetMgr.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"])
				{
					Context.Error.SendTraceTag(20502603u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Timesheet {0} should be auto approved but it's stuck in submitted state.", base.TimesheetUid);
				}
			}
			else
			{
				Context.Error.SendTraceTag(20502604u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Unable to get timesheet manager for resource {0} when processing timesheet {1}.", base.ResourceUid, base.TimesheetUid);
			}
		}
		else
		{
			Context.Error.SendTraceTag(20502605u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Unable to get status of timesheet {0}", base.TimesheetUid);
		}
	}

	private bool ReviewTimesheet(TimesheetEnum.Action action, Guid nextApproverUid, string comment)
	{
		IEnumerable<Guid> source = new TimeSheet(Context).ReviewTimesheets(new Guid[1] { base.TimesheetUid }, nextApproverUid, comment, action);
		return source.Contains(base.TimesheetUid);
	}

	private void CheckSubmitValid(Guid nextApproverUid)
	{
		if (base.ResourceUid != Context.ResId)
		{
			Context.Error.AddGeneralErrorTag(653520u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
			throw new InvalidOperationException("Only the Timesheet Owner can submit the timesheet");
		}
		if (base.Status != TimesheetEnum.Status.InProgress && base.Status != TimesheetEnum.Status.Rejected)
		{
			Context.Error.SendTraceTag(653521u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Unable to submit the timesheet {0} because it is currently in the {1} state. In order to be submitted a timesheet must either be in the InProgress or Rejected state.", base.TimesheetUid, base.Status);
			Context.Error.AddGeneralErrorTag(653522u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetIncorrectMode, (int)base.Status);
			throw new InvalidOperationException("Timesheet is not InProgress or Rejected and cannot be submitted");
		}
		if (Period.PeriodState == TimesheetEnum.PeriodState.Closed)
		{
			Context.Error.SendTraceTag(653523u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Unable to submit the timesheet {0} because the period {1} is closed.", base.TimesheetUid, Period.PeriodUid);
			Context.Error.AddGeneralErrorTag(653524u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetPeriodClosed);
			throw new InvalidOperationException("Timesheet period is closed");
		}
		bool flag = base.ResourceUid == base.ManagerUid;
		if (nextApproverUid == base.ResourceUid && !flag)
		{
			Context.Error.SendTraceTag(653525u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Resource {0} is listed as next approver for timesheet {1}. Timesheet owner or previous approvers cannot be approver", nextApproverUid, base.TimesheetUid);
			Context.Error.AddGeneralErrorTag(653526u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetInvalidApprover);
			throw new InvalidOperationException("Resource is not own Timesheet Manager and cannot submit to self");
		}
		if (!flag && !Settings.TimesheetManagers.Contains(nextApproverUid))
		{
			Context.Error.SendTraceTag(1414214u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Resource {0} is listed as next approver for timesheet {1}, but is not a valid Timesheet Manager", nextApproverUid, base.TimesheetUid);
			Context.Error.AddGeneralErrorTag(1414215u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetInvalidApprover);
			throw new InvalidOperationException("Resource is not listed as a Timesheet Manager or is inactive");
		}
		if (!VerifyTimesheetHours())
		{
			throw new InvalidOperationException("Timesheet does not meet the minimum or maximum hourly limits");
		}
	}

	public void Submit(Guid nextApproverUid, string comment)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		_submitCounter.UpdateValue(PCID.Timesheets_Submitted_LastHour, 1);
		SPMonitoredScope val = new SPMonitoredScope("Timesheet Submit");
		try
		{
			CheckSubmitValid(nextApproverUid);
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(Context);
			TimesheetPreSubmitEventArgs e = new TimesheetPreSubmitEventArgs(base.TimesheetUid, comment, nextApproverUid);
			e = serverEventManager.Timesheet.FireSubmitting(Context, e);
			comment = e.Comment;
			if (e.Cancel)
			{
				ProcessPreEventFailure();
				return;
			}
			if (e.ApproverUID != nextApproverUid)
			{
				nextApproverUid = e.ApproverUID;
				if (!TimeSheet.CanResourceAcceptTimesheets(Context, nextApproverUid))
				{
					Context.Error.SendTraceTag(1372865u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Resource {0} is listed as next approver for timesheet {1}, but is not a valid Timesheet Manager", nextApproverUid, base.TimesheetUid);
					Context.Error.AddGeneralErrorTag(1372866u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.TimesheetInvalidApprover);
					throw new InvalidOperationException("Next Approver set by event handler is not valid");
				}
				CheckSubmitValid(nextApproverUid);
			}
			Guid[] managerList = null;
			AuditLogger.LogAudit(Context, (SharePointAuditOperation)250, (ProjectEntity)25);
			ProjectUsageLogging.ProjectUsageLogTag(6137049u, ULSCat.msoulscat_PS_ProjectTimesheet, Context, ProjectUsageLogging.Action.Submit, ProjectUsageLogging.Entity.Timesheet, "TS", base.TimesheetUid, "ResUid", Context.ResId, "ApproverUid", nextApproverUid);
			Context.Dal.Transact(delegate
			{
				bool flag = SubmitLinesInternal(_lines.Values, comment, out managerList);
				Context.Error.SendTraceTag(24940567u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "SubmitTimesheet :timesheet {0} still has pending lines {0}", base.TimesheetUid, flag);
				base.Status = (flag ? TimesheetEnum.Status.Submitted : TimesheetEnum.Status.PendingSubmit);
				Context.Dal.Operational.Timesheet.SubmitTimesheet(base.TimesheetUid, Context.ResId, nextApproverUid, System.Convert.ToByte(base.Status), comment);
			});
			ProjectUsageLogging.ProjectUsageSuccessLogTag(6137050u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Submit, ProjectUsageLogging.Entity.Timesheet, "TS");
			QueueSystem.SendTimesheetSaveMessage(Context, base.TimesheetUid);
			serverEventManager.Timesheet.FireSubmitted(Context, new TimesheetPostEventArgs(base.TimesheetUid));
			Context.Error.SendTraceTag(24940568u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Status for timesheet {0} currently is {1} and nextApprover is {2}, ResourceUid is {3}", base.TimesheetUid, base.Status, nextApproverUid, base.ResourceUid);
			if (base.Status == TimesheetEnum.Status.Submitted && nextApproverUid == base.ResourceUid && ReviewTimesheet(TimesheetEnum.Action.Approve, Guid.Empty, PSResourceManager.PSI.GetString("TIMESHEET_REVIEW_AUTO_COMMENT")))
			{
				Context.Error.SendTraceTag(24940569u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "SubmitTimesheet :mark timesheet {0} as autoapproved", base.TimesheetUid);
				base.Status = TimesheetEnum.Status.Approved;
			}
			else
			{
				Context.Error.SendTraceTag(24940570u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Submit :send job to reporting for the new status. TimesheetUid:{0},Status:{1}", base.TimesheetUid, base.Status);
				QueueSystem.SendTimesheetStatusChangeMessage(Context, base.TimesheetUid, base.Status, DateTime.UtcNow, Context.ResId, Context.UserName);
			}
			ScheduleRules(managerList);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SubmitLines(IEnumerable<TimesheetLine> lines, string comment)
	{
		if (base.ResourceUid != Context.ResId)
		{
			Context.Error.AddGeneralErrorTag(653527u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		Guid[] managerList = null;
		Context.Dal.Transact(delegate
		{
			SubmitLinesInternal(lines, comment, out managerList);
		});
		ScheduleRules(managerList);
		QueueSystem.SendTimesheetSaveMessage(Context, base.TimesheetUid);
	}

	protected virtual void ScheduleRules(Guid[] managersUids)
	{
	}

	protected virtual bool SubmitLinesInternal(IEnumerable<TimesheetLine> lines, string comment, out Guid[] statusManagerList)
	{
		if (!Settings.AdminSettings.SingleEntryModeEnabled)
		{
			lines.Where((TimesheetLine line) => line.IsRegularAssignmentLine && line.ApprovalStatus == TimesheetEnum.LineStatus.Pending && line.StatusManagerUid.HasValue && line.StatusManagerUid == Context.ResId).Apply(delegate(TimesheetLine line)
			{
				line.ApprovalStatus = TimesheetEnum.LineStatus.Approved;
			});
		}
		List<TimesheetLine> list = lines.Where((TimesheetLine line) => line.ApprovalStatus == TimesheetEnum.LineStatus.Pending).ToList();
		bool hasPendingAdministrative = false;
		list.Apply(delegate(TimesheetLine line)
		{
			line.ApprovalStatus = TimesheetEnum.LineStatus.PendingApproval;
			if (TimesheetDal.IsModifiedDateDatabaseUpgradeInstalled(Context.Dal))
			{
				line.ModDate = DateTime.UtcNow;
			}
			if (!line.IsRegularAssignmentLine)
			{
				hasPendingAdministrative = true;
			}
		});
		Context.Dal.Operational.Timesheet.UpdateTimesheetLineStatus(GetDataSet().Lines);
		if (list.Any())
		{
			Context.Dal.Operational.Timesheet.SubmitLines(base.TimesheetUid, base.ResourceUid, base.ManagerUid, comment, list.Select((TimesheetLine line) => line.LineUid).ToSet());
		}
		if (hasPendingAdministrative)
		{
			List<NotificationData> listOfNotifications = ResourceSubmitsAdminTimeNotificationData.GetListOfNotifications(Context, null, Context.ResId, base.ResourceName, base.ManagerUid);
			new Notifications(Context).SendNotifications(listOfNotifications, applySubscriptionMatching: true);
		}
		statusManagerList = null;
		Context.Error.SendTraceTag(24940571u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "SubmitLinesInternal :timesheet {0}, hasPendingAdministrative: {1} , PMCoordinationApprovalRequired: {2}", base.TimesheetUid, hasPendingAdministrative, Settings.AdminSettings.PMCoordinationApprovalRequired);
		if (!hasPendingAdministrative)
		{
			return !lines.Any((TimesheetLine line) => line.ApprovalStatus == TimesheetEnum.LineStatus.PendingApproval && (Settings.AdminSettings.PMCoordinationApprovalRequired || !line.IsRegularAssignmentLine));
		}
		return false;
	}

	private bool IsAdjuster()
	{
		return (AuditorType & TimesheetEnum.AuditResType.Adjuster) != 0;
	}

	protected virtual void SaveInternal()
	{
		ULS.SendTraceTag(19801030u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, "Calling  Timesheet SaveInternal with changes made in timesheet: {0}", base.TimesheetUid);
		bool exceptionsNeedUpdate = ExceptionsNeedUpdate;
		UpdateLineStatus();
		Guid adjustmentUid = Audit();
		ISet<Guid> removedAssignmentUids = RemovedAssignmentUids.ToSet();
		ISet<Guid> removedLineUids = _removedLines.Select((TimesheetLineData line) => line.LineUid).ToSet();
		_removedLines.Apply(delegate(TimesheetLineData line)
		{
			DeleteTimesheetLine(line.LineUid);
		});
		AuditLogger.LogAudit(Context, (SharePointAuditOperation)249, (ProjectEntity)25, (ProjectAction)17);
		ProjectUsageLogging.ProjectUsageLogTag(6137051u, ULSCat.msoulscat_PS_ProjectTimesheet, Context, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Timesheet, "TS", base.TimesheetUid, "UserGuid", Context.UserGuid);
		Context.Dal.Transact(delegate
		{
			SaveData(Context, removedLineUids, removedAssignmentUids);
		});
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6137052u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Timesheet, "TS");
		if (IsAdjuster())
		{
			QueueSystem.SendTimesheetAdjustMessage(Context, base.TimesheetUid, adjustmentUid);
		}
		else
		{
			QueueSystem.SendTimesheetSaveMessage(Context, base.TimesheetUid);
		}
		GetDataSet().AcceptChanges();
		if (exceptionsNeedUpdate)
		{
			UpdateExceptions(Context);
		}
	}

	public void Save()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet Save");
		try
		{
			if (!CurrentUserCanUpdate)
			{
				Context.Error.AddGeneralErrorTag(653528u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
				throw new InvalidOperationException("User does not have permission to Save the timesheet");
			}
			TimeSheetState instance = TimeSheetState.GetInstance(this);
			if (base.ResourceUid == Context.ResId && HasAdjusterPermission && !instance.Owner.IsUpdateAllowed && instance.Adjuster.IsUpdateAllowed)
			{
				Context.Error.AddGeneralErrorTag(9274883u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralSecurityAccessDenied);
				throw new InvalidOperationException("User does not have permission to Save the timesheet");
			}
			TimeSheetState.TimeSheetOperations timeSheetOperations = instance.PermissionsByResType(AuditorType);
			if (!timeSheetOperations.IsUpdateAllowed)
			{
				Context.Error.AddGeneralErrorTag(653529u, ULSCat.msoulscat_PS_ProjectTimesheet, PSResourceManager.PSI.GetString(timeSheetOperations.UpdateExplanation), PSErrorID.GeneralInvalidOperation);
				throw new InvalidOperationException(PSResourceManager.PSI.GetString(timeSheetOperations.UpdateExplanation));
			}
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(Context);
			TimesheetPreUpdateEventArgs e = new TimesheetPreUpdateEventArgs(base.TimesheetUid, Context.ResId, (TimesheetDataSet)GetDataSet().GetChanges());
			e = serverEventManager.Timesheet.FireUpdating(Context, e);
			if (e.Cancel)
			{
				ProcessPreEventFailure();
				return;
			}
			SaveInternal();
			serverEventManager.Timesheet.FireUpdated(Context, new TimesheetPostEventArgs(base.TimesheetUid));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected TextConverter GetTextConverter()
	{
		TextConverter textConverter = new TextConverter(Context);
		textConverter.SetCurrency(Settings.AdminSettings.ServerCurrency);
		textConverter.MinutesPerDay = (int)(Settings.AdminSettings.HoursPerDay / 1000m);
		textConverter.MinutesPerWeek = (int)(Settings.AdminSettings.HoursPerWeek / 1000m);
		textConverter.Date.RoundToMinute = false;
		textConverter.Cost.MultiplierEnabled = false;
		WorkFormatType reportingUnits = Settings.AdminSettings.ReportingUnits;
		if (ViewOptions == null)
		{
			textConverter.Work.DefaultFormat = reportingUnits;
		}
		else
		{
			textConverter.Work.DefaultFormat = ((ViewOptions.workFormat == -1) ? reportingUnits : ((WorkFormatType)ViewOptions.workFormat));
			textConverter.Duration.DefaultFormat = (DurationFormatType)ViewOptions.durationFormat;
			textConverter.Date.DefaultFormat = (DateFormatType)ViewOptions.dateFormat;
		}
		return textConverter;
	}

	private DateTime GetWeekStartDate(DateTime weekDate)
	{
		int num = (int)(weekDate.DayOfWeek - base.StartDayOfWeek);
		DateTime dateTime = ((num >= 0) ? weekDate.AddDays(-num) : weekDate.AddDays(-7 - num));
		if (!(dateTime < Period.Start))
		{
			return dateTime.Date;
		}
		return Period.Start;
	}

	private DateTime GetWeekFinishDate(DateTime weekDate)
	{
		int num = (int)(weekDate.DayOfWeek - base.StartDayOfWeek);
		DateTime dateTime = ((num >= 0) ? weekDate.AddDays(6 - num) : (dateTime = weekDate.AddDays(-num - 1)));
		if (!(dateTime > Period.Finish))
		{
			return dateTime.Date;
		}
		return Period.Finish;
	}

	internal TimesheetCustomField CreateCustomField(Guid mdPropUid)
	{
		return new TimesheetCustomField(CreateNewCustomFieldRow(mdPropUid));
	}

	internal Actuals AddNewActuals(TimesheetLine parentLine, DateTime startDate)
	{
		if (startDate < Period.Start || startDate > Period.Finish)
		{
			throw new ArgumentOutOfRangeException("startDate");
		}
		if (base.EntryMode == TimesheetEnum.EntryMode.Weekly && startDate != GetWeekStartDate(startDate))
		{
			throw new ArgumentException("Timesheet is in weekly mode and actual start date must align with week start date");
		}
		DateTime finishDate = ((base.EntryMode == TimesheetEnum.EntryMode.Weekly) ? GetWeekFinishDate(startDate) : startDate.AddDays(1.0).AddSeconds(-1.0));
		return new Actuals(NewActualsRow(parentLine.LineUid, startDate, finishDate), parentLine);
	}

	private TimesheetLine CreateAdministrativeLine(string taskName, Guid adminClassUid, bool addedInTimesheet)
	{
		TimesheetLineClass lineClass = GetLineClass(adminClassUid);
		if (lineClass.ClassType == TimesheetEnum.LineClassType.Regular)
		{
			throw new ArgumentException("Cannot add an Administrative line with a project-level billing category");
		}
		if (!lineClass.AllowMultiLine && AllLines.Any((TimesheetLine line) => line.ClassUid == adminClassUid))
		{
			throw new ArgumentException("Administrative line already exists and class is not set to allow multiple entries");
		}
		TimesheetDataSet.LinesRow linesRow = AddTimesheetLine(adminClassUid, adminClassUid, TimesheetConst.const_AdminTimeProjectGuid, adminClassUid, PSResourceManager.PSI.GetString("TIMESHEET_ADMINTIME_PROJECT_NAME"), string.IsNullOrEmpty(taskName) ? lineClass.Name : taskName, TimesheetEnum.ValidationType.Unverified, lineClass.ApprovalRequired ? TimesheetEnum.LineStatus.Approved : TimesheetEnum.LineStatus.NotApplicable);
		linesRow["TS_LINE_CLASS_TYPE"] = (byte)3;
		linesRow.TS_LINE_ADDED_IN_TS = addedInTimesheet;
		return new TimesheetLine(linesRow, new Actuals[0], new TimesheetCustomField[0], this);
	}

	public TimesheetLine AddAdministrativeLine(string taskName, Guid adminClassUid)
	{
		TimesheetLine timesheetLine = CreateAdministrativeLine(taskName, adminClassUid, addedInTimesheet: false);
		_lines.Add(timesheetLine.LineUid, timesheetLine);
		return timesheetLine;
	}

	internal TimesheetLine AddCarryForwardAdministrativeLine(string className, TimesheetLineData prevLine)
	{
		bool flag = prevLine.lineAddedInTS ?? false;
		string taskName = (flag ? prevLine.TaskName : className);
		TimesheetLine timesheetLine = CreateAdministrativeLine(taskName, prevLine.ClassUid, flag);
		timesheetLine.LineUid = TimesheetData.MakeGuid(prevLine.LineUid, base.TimesheetUid);
		_lines.Add(timesheetLine.LineUid, timesheetLine);
		return timesheetLine;
	}

	private TimesheetLine CreatePersonalTaskLine(string taskName, Guid lineClassUid, Guid assignmentUid, Guid taskUid)
	{
		if (!Settings.AdminSettings.AllowPersonalTasks)
		{
			throw new InvalidOperationException("Personal tasks are not allowed");
		}
		return new TimesheetLine(AddTimesheetLine(assignmentUid, taskUid, TimesheetConst.const_UnverifiedProjectGuid, lineClassUid, PSResourceManager.PSI.GetString("TIMESHEET_LINE_UNVERIFIED_PROJECT_NAME"), taskName, TimesheetEnum.ValidationType.Unverified, TimesheetEnum.LineStatus.NotApplicable), new Actuals[0], new TimesheetCustomField[0], this);
	}

	public TimesheetLine AddPersonalTaskLine(string taskName, Guid lineClassUid)
	{
		TimesheetLine timesheetLine = CreatePersonalTaskLine(taskName, lineClassUid, PSUtility.NewSequentialUid(), PSUtility.NewSequentialUid());
		_lines.Add(timesheetLine.LineUid, timesheetLine);
		return timesheetLine;
	}

	public virtual void ApplyChanges(TimesheetDataSet changes)
	{
		if (changes.Headers.Count > 0)
		{
			TimesheetDataSet.HeadersRow headersRow = changes.Headers[0];
			if (changes.Headers[0].RowState == DataRowState.Modified)
			{
				base.Comment = (headersRow.IsTS_COMMENTSNull() ? string.Empty : headersRow.TS_COMMENTS);
				base.Name = (headersRow.IsTS_NAMENull() ? string.Empty : headersRow.TS_NAME);
			}
		}
		(from row in changes.Lines.OfType<TimesheetDataSet.LinesRow>()
			where row.RowState == DataRowState.Modified
			select row).Apply(delegate(TimesheetDataSet.LinesRow lineRow)
		{
			TimesheetLineData timesheetLineData = new TimesheetLineData(lineRow, DataRowVersion.Current);
			TimesheetLine lineByUid = GetLineByUid(timesheetLineData.LineUid);
			if (lineByUid.ReadOnly)
			{
				Context.Error.AddRowErrorTag(2139015u, ULSCat.msoulscat_PS_ProjectTimesheet, lineRow, PSErrorID.GeneralInvalidOperationOnReadOnlyValue);
			}
			else
			{
				lineByUid.Comment = timesheetLineData.Comment;
				lineByUid.TaskName = timesheetLineData.TaskName;
				lineByUid.ApprovalStatus = timesheetLineData.ApprovalStatus;
			}
		});
		changes.Actuals.OfType<TimesheetDataSet.ActualsRow>().Apply(delegate(TimesheetDataSet.ActualsRow actualsRow)
		{
			ActualsData actualsData = new ActualsData(actualsRow, DataRowVersion.Current, null);
			if (actualsData.State == DataRowState.Modified || actualsData.State == DataRowState.Added)
			{
				TimesheetLine lineByUid = GetLineByUid(actualsData.LineUid);
				if (lineByUid.ReadOnly)
				{
					Context.Error.AddRowErrorTag(2139016u, ULSCat.msoulscat_PS_ProjectTimesheet, actualsRow, PSErrorID.GeneralInvalidOperationOnReadOnlyValue);
				}
				else
				{
					Actuals actuals = lineByUid[actualsData.StartDate];
					actuals.ActualWork = actualsData.ActualWork;
					actuals.NonbillableOvertimeWork = actualsData.NonbillableOvertimeWork;
					actuals.NonbillableWork = actualsData.NonbillableWork;
					actuals.OvertimeWork = actualsData.OvertimeWork;
					actuals.Planned = actualsData.Planned;
					actuals.Comment = actualsData.Comment;
				}
			}
			else if (actualsData.State == DataRowState.Deleted)
			{
				actualsData = new ActualsData(actualsRow, DataRowVersion.Original, null);
				GetLineByUid(actualsData.LineUid)?.DeleteActualsForDate(actualsData.StartDate);
			}
		});
		changes.CustomFields.OfType<TimesheetDataSet.CustomFieldsRow>().Apply(delegate(TimesheetDataSet.CustomFieldsRow customFieldRow)
		{
			TimesheetLine lineByUid = GetLineByUid(customFieldRow.TS_LINE_UID);
			if (lineByUid.ReadOnly)
			{
				Context.Error.AddRowErrorTag(2139017u, ULSCat.msoulscat_PS_ProjectTimesheet, customFieldRow, PSErrorID.GeneralInvalidOperationOnReadOnlyValue);
			}
			else if (customFieldRow.RowState == DataRowState.Added || customFieldRow.RowState == DataRowState.Modified)
			{
				if (lineByUid != null)
				{
					UpsertCustomField(lineByUid, customFieldRow);
				}
			}
			else if (customFieldRow.RowState == DataRowState.Deleted)
			{
				customFieldRow.RejectChanges();
				lineByUid?.DeleteCustomField(customFieldRow.MD_PROP_UID);
			}
		});
		if (Context.Error.HasErrors)
		{
			throw new InvalidOperationException("Attempt to update timesheet failed. Assignments may be on projects in visibility mode or have been removed.");
		}
	}

	private void UpsertCustomField(TimesheetLine line, DataRow customFieldRow)
	{
		Guid mdPropUid = (customFieldRow.Table.Columns.Contains("MD_PROP_UID_SECONDARY") ? customFieldRow.Field<Guid>("MD_PROP_UID_SECONDARY") : customFieldRow.Field<Guid>("MD_PROP_UID"));
		if (HasCustomFieldDefinition(mdPropUid))
		{
			TimesheetCustomField timesheetCustomField = line.CustomFields.FirstOrDefault((TimesheetCustomField cf) => cf.MdPropUid == mdPropUid);
			if (timesheetCustomField == null)
			{
				timesheetCustomField = CreateCustomField(mdPropUid);
				line.AddCustomField(timesheetCustomField);
			}
			timesheetCustomField.ImportValues(customFieldRow);
		}
	}

	public void ApplyChanges(NormalizedGridChangeList changes)
	{
		Dictionary<string, DateTime> gridTimePhasedColumns = GetGridTimePhasedColumns();
		foreach (Change change in changes)
		{
			foreach (Update update in change.Updates)
			{
				PropUpdate val = (PropUpdate)(object)((update is PropUpdate) ? update : null);
				if (val != null)
				{
					ApplyPropertyUpdate(val, gridTimePhasedColumns);
				}
			}
		}
		if (Context.Error.HasErrors)
		{
			throw new InvalidOperationException("Attempt to update timesheet failed. Assignments may be on projects in visibility mode or have been removed.");
		}
	}

	protected virtual bool ApplyPropertyUpdate(PropUpdate propUpdate, Dictionary<string, DateTime> tpColumns)
	{
		Guid guid = (Guid)((Update)propUpdate).RecordKey;
		TimesheetLine lineByUid = GetLineByUid(guid);
		if (lineByUid != null)
		{
			if (Settings.AdminSettings.SingleEntryModeEnabled && Context.ResId != base.ResourceUid && lineByUid.IsRegularAssignmentLine)
			{
				Context.Error.AddGeneralErrorTag(8241434u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperationOnReadOnlyValue);
				return false;
			}
			if (lineByUid.ReadOnly)
			{
				Context.Error.AddGeneralErrorTag(2139018u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralInvalidOperationOnReadOnlyValue);
				return false;
			}
			string text = (propUpdate.NewProp.HasLocalizedValue ? propUpdate.NewProp.LocalizedValue : ((propUpdate.NewProp.DataValue != null) ? propUpdate.NewProp.DataValue.ToString() : string.Empty));
			switch (propUpdate.FieldKey)
			{
			case "TS_LINE_CACHED_ASSIGN_NAME":
				lineByUid.TaskName = GlobalObject.unescape(text);
				return true;
			case "TS_LINE_STATUS":
				lineByUid.ApprovalStatus = (TimesheetEnum.LineStatus)byte.Parse(propUpdate.NewProp.DataValue.ToString(), CultureInfo.InvariantCulture);
				Context.Error.SendTraceTag(19801031u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, "ApplyPropertyUpdate for line {0} status: {1} ", guid, lineByUid.ApprovalStatus);
				return true;
			case "TS_LINE_COMMENT":
				lineByUid.Comment = GlobalObject.unescape(text);
				return true;
			default:
			{
				if (propUpdate.FieldKey.StartsWith("TPD_", StringComparison.OrdinalIgnoreCase) && tpColumns.TryGetValue(propUpdate.FieldKey.Substring(0, propUpdate.FieldKey.Length - 1), out var value))
				{
					Actuals actuals = lineByUid[value];
					if (propUpdate.NewProp.DataValue != null)
					{
						decimal num = (decimal)(double)propUpdate.NewProp.DataValue;
						char c = propUpdate.FieldKey[propUpdate.FieldKey.Length - 1];
						if (lineByUid.IsRegularAssignmentLine && !Settings.AdminSettings.SingleEntryModeEnabled && (c == 'p' || c == 'a' || c == 'o' || c == 'n' || c == 'b'))
						{
							actuals.AcceptChanges();
						}
						switch (c)
						{
						case 'p':
							actuals.Planned = num;
							return true;
						case 'a':
							actuals.ActualWork = num;
							return true;
						case 'o':
							actuals.OvertimeWork = num;
							return true;
						case 'n':
							actuals.NonbillableWork = num;
							return true;
						case 'b':
							actuals.NonbillableOvertimeWork = num;
							return true;
						case 't':
							return true;
						}
					}
				}
				return TimeSheetCustomFieldDataHelper.UpdateCustomFieldData(lineByUid, TextConverter, propUpdate, text);
			}
			}
		}
		return false;
	}

	private Dictionary<string, DateTime> GetGridTimePhasedColumns()
	{
		Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
		DateTime dateTime = Period.Start;
		int num = 0;
		while (dateTime <= Period.Finish)
		{
			string key = string.Format(CultureInfo.InvariantCulture, "TPD_col{0}", new object[1] { num++ });
			dictionary[key] = dateTime;
			dateTime = ((base.EntryMode == TimesheetEnum.EntryMode.Daily) ? dateTime.AddDays(1.0) : GetWeekFinishDate(dateTime).AddDays(1.0));
		}
		return dictionary;
	}

	protected void RevertUnchangedData()
	{
		_lines.Values.Apply(delegate(TimesheetLine line)
		{
			line.RevertUnchangedData();
		});
	}

	public new TimesheetDataSet GetDataSet()
	{
		return base.GetDataSet();
	}

	public void RemoveTimesheetLine(Guid lineUid)
	{
		TimesheetLine lineByUid = GetLineByUid(lineUid);
		if (lineByUid != null)
		{
			TimesheetLineData timesheetLineData = ((lineByUid.State != DataRowState.Added) ? lineByUid.OriginalValues : lineByUid);
			timesheetLineData.ReadOnly = lineByUid.ReadOnly;
			_removedLines.Add(timesheetLineData);
			_lines.Remove(lineUid);
		}
	}

	internal Guid Audit()
	{
		ClearAudits();
		Guid auditUid = Guid.Empty;
		if (Settings.AdminSettings.AuditEnabled || IsAdjuster())
		{
			auditUid = PSUtility.NewSequentialUid();
			AllLines.Apply(delegate(TimesheetLine line)
			{
				line.Actuals.Apply(delegate(Actuals actuals)
				{
					switch (actuals.State)
					{
					case DataRowState.Added:
						AuditNewActuals(auditUid, actuals);
						break;
					case DataRowState.Modified:
						AuditRemoveActuals(auditUid, actuals);
						AuditNewActuals(auditUid, actuals);
						break;
					case DataRowState.Deleted:
						AuditRemoveActuals(auditUid, actuals);
						break;
					}
				});
			});
		}
		return auditUid;
	}
}
