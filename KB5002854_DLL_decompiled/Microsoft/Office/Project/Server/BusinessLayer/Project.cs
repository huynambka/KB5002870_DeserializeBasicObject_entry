using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Cil;
using Microsoft.JScript;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.GlobalEnums;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.Server.Utility.JsGrid.ScheduleWebPartEditUtil;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Project : BusinessObject
{
	internal enum UpdateValidation
	{
		Validate,
		OnlyValidate,
		SkipValidate
	}

	internal enum UpdateEngine
	{
		ServerSideProject,
		ProjectCalculationService,
		ServerSideProjectWithoutScheduling,
		ServerSideProjectWithPCSScheduling
	}

	internal class WebNCResult
	{
		public ProjectEditState ProjectEditState { get; set; }

		public NodeConsistencyChangesInfo UpdatesResults { get; set; }
	}

	internal class ProjectQueryInfoMissingFields : FilterDalQueryInfoMissingFields
	{
	}

	internal class ProjectCenterQueryInfoMissingFields : ProjectQueryInfoMissingFields
	{
		public ProjectCenterQueryInfoMissingFields()
		{
			UnionWith(new TaskTableQueryInfoMissingFields());
			UnionWith(TaskTableQueryInfo.TaskRequiredFields.ToSet((FieldDataElement el) => el.FieldName));
			Add("RES_PLAN_EXISTS");
			Add("WOBJ_ISSUE_REF_CNT");
			Add("WOBJ_RISK_REF_CNT");
			Add("WOBJ_DOC_REF_CNT");
		}
	}

	public abstract class ProjectQueryInfo : FilterDalQueryInfo
	{
		public enum Indicator
		{
			ProjTypeFromSharePoint = 1,
			ProjTypeNormalProject,
			ProjTypeMasterProject,
			Issue,
			Risk,
			Document
		}

		private IDictionary<Guid, TextConverter> _textConvByProject = new Dictionary<Guid, TextConverter>();

		protected Project _project;

		private TextConverter _textConv;

		private string _serverCurrency;

		private string ServerCurrency
		{
			get
			{
				if (_serverCurrency == null)
				{
					_serverCurrency = new Admin(base.Context).GetServerCurrency();
				}
				return _serverCurrency;
			}
		}

		public bool DisableGantt { get; protected set; }

		public Guid GanttSchemeUid { get; protected set; }

		public TimeSpan UtcOffset { get; protected set; }

		protected override IEnumerable<Guid> FilterObjects => null;

		public override bool SupportsSummaryTasks => false;

		public override bool ShouldDoPostSliceCustomFieldsQuery => true;

		public string GetCurrencyCodeForProject(Guid projectUid)
		{
			if (!base.ProjectInfo.TryGetValue(projectUid, out var value))
			{
				return new Admin(base.Context).GetServerCurrency();
			}
			return (string)value["PROJ_OPT_CURRENCY_CODE"];
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			Guid? guid = row["PROJ_UID"] as Guid?;
			return GetTextConvForProject(guid.HasValue ? guid.Value : Guid.Empty);
		}

		public Tuple<int, int> GetDefaultWorkDayStartAndEnd()
		{
			DataSet enterpriseProjetCalendarOptions = base.Context.Dal.Operational.Project.GetEnterpriseProjetCalendarOptions();
			return new Tuple<int, int>((int)((DateTime)enterpriseProjetCalendarOptions.Tables[0].Rows[0]["PROJ_OPT_DEF_START_TIME"]).TimeOfDay.TotalMinutes, (int)((DateTime)enterpriseProjetCalendarOptions.Tables[0].Rows[0]["PROJ_OPT_DEF_FINISH_TIME"]).TimeOfDay.TotalMinutes);
		}

		private void TrySetProjectOption<T>(T value, Predicate<T> isValueValid, Action<T> setOptionValue)
		{
			if (isValueValid(value))
			{
				setOptionValue(value);
			}
		}

		public virtual TextConverter GetTextConvForProject(Guid projectUid)
		{
			if (!_textConvByProject.ContainsKey(projectUid))
			{
				string text = null;
				DataRow dataRow;
				if (projectUid == Guid.Empty || !base.ProjectInfo.ContainsKey(projectUid))
				{
					DataSet enterpriseProjetCalendarOptions = base.Context.Dal.Operational.Project.GetEnterpriseProjetCalendarOptions();
					dataRow = enterpriseProjetCalendarOptions.Tables[0].Rows[0];
					text = ServerCurrency;
				}
				else
				{
					dataRow = base.ProjectInfo[projectUid];
					text = dataRow.Field<string>("PROJ_OPT_CURRENCY_CODE");
				}
				double num = -1.0;
				double num2 = -1.0;
				if (dataRow.Table.Columns.Contains("PROJ_OPT_DEF_START_TIME") && dataRow.Table.Columns.Contains("PROJ_OPT_DEF_FINISH_TIME"))
				{
					num = dataRow.Field<DateTime>("PROJ_OPT_DEF_START_TIME").TimeOfDay.TotalSeconds;
					num2 = dataRow.Field<DateTime>("PROJ_OPT_DEF_FINISH_TIME").TimeOfDay.TotalSeconds;
				}
				int value = dataRow.GetValue<int>("PROJ_OPT_MINUTES_PER_DAY");
				int value2 = dataRow.GetValue<int>("PROJ_OPT_MINUTES_PER_WEEK");
				int value3 = dataRow.GetValue<int>("PROJ_OPT_DAYS_PER_MONTH");
				if (_textConv == null || (num != -1.0 && _textConv.Configuration.DateDefaultStartSecs != num) || (num2 != -1.0 && _textConv.Configuration.DateDefaultFinishSecs != num2) || value != _textConv.MinutesPerDay || value2 != _textConv.MinutesPerWeek || value3 != _textConv.DaysPerMonth || text != _textConv.Configuration.CurrencyCode)
				{
					TextConverter textConv = new TextConverter(base.Context);
					textConv.Configuration.UtcOffsetTicks = UtcOffset.Ticks;
					_textConvByProject.Add(projectUid, textConv);
					textConv.Configuration.DateDefaultStartSecs = num;
					textConv.Configuration.DateDefaultFinishSecs = num2;
					if (textConv.IsCurrencyCodeValid(text))
					{
						textConv.SetCurrency(text);
					}
					else
					{
						base.Context.Error.SendTraceTag(22053858u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Currency code '{0}' is invalid for project {1} - defaulting to server currency '{2}' for text converter", text, projectUid, ServerCurrency);
						textConv.SetCurrency(ServerCurrency);
					}
					TrySetProjectOption(value, TextConverter.IsMinutesPerDayValid, delegate(int minutesPerDay)
					{
						textConv.MinutesPerDay = minutesPerDay;
					});
					TrySetProjectOption(value2, TextConverter.IsMinutesPerWeekValid, delegate(int minutesPerWeek)
					{
						textConv.MinutesPerWeek = minutesPerWeek;
					});
					TrySetProjectOption(value3, TextConverter.IsDaysPerMonthValid, delegate(int daysPerMonth)
					{
						textConv.DaysPerMonth = daysPerMonth;
					});
					textConv.Cost.MultiplierEnabled = false;
					return textConv;
				}
				_textConvByProject.Add(projectUid, _textConv);
				return _textConv;
			}
			return _textConvByProject[projectUid];
		}

		public override CustomFieldDefinitionCollection LoadCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
		{
			return new CustomFieldUtility(base.Context, base.Store).LoadCustomFieldDefinitionsForProjects(base.ProjectUids, mdPropUids);
		}

		public override DataSet Query()
		{
			DataSet dataSet = base.Query();
			if (dataSet.Tables[Name].HasColumn("PROJ_UID"))
			{
				dataSet.Tables[Name].Columns["PROJ_UID"].DefaultValue = ((base.ProjectUids != null) ? base.ProjectUids.FirstOrDefault() : Guid.Empty);
			}
			if (ManualFieldsEnabled && dataSet.Tables[Name].HasColumn("TASK_IS_MANUAL"))
			{
				dataSet.Tables[Name].Columns["TASK_IS_MANUAL"].DefaultValue = false;
			}
			return dataSet;
		}

		public override CustomFieldDataSet LoadLocalCustomFieldDefinitions()
		{
			throw new NotImplementedException();
		}

		public override DateTime[] GetEarliestAndLatestDates()
		{
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(base.Context);
			DateTime dateTime = currentDateTime.Subtract(new TimeSpan(14, 0, 0, 0));
			DateTime dateTime2 = currentDateTime.Add(new TimeSpan(14, 0, 0, 0));
			if (base.MainTable.Rows != null)
			{
				DataRow[] source = base.MainTable.Rows.OfType<DataRow>().ToArray();
				DataColumn startColumn = base.MainTable.Columns[ImportantColumnNames[ImportantColumn.Start]];
				long? num = source.Select(delegate(DataRow dr)
				{
					DateTime? dateTime3 = dr[startColumn] as DateTime?;
					return (!dateTime3.HasValue) ? ((long?)null) : new long?(dateTime3.Value.Ticks);
				}).Min<long?>();
				if (num.HasValue)
				{
					dateTime = new DateTime(num.Value);
				}
				DataColumn finishColumn = base.MainTable.Columns[ImportantColumnNames[ImportantColumn.Finish]];
				long? num2 = source.Select(delegate(DataRow dr)
				{
					DateTime? dateTime3 = dr[finishColumn] as DateTime?;
					return (!dateTime3.HasValue) ? ((long?)null) : new long?(dateTime3.Value.Ticks);
				}).Max<long?>();
				if (num2.HasValue)
				{
					dateTime2 = new DateTime(num2.Value);
				}
				if (num.HasValue && !num2.HasValue)
				{
					dateTime2 = dateTime.Add(new TimeSpan(28, 0, 0, 0));
				}
				else if (num2.HasValue && !num.HasValue)
				{
					dateTime = dateTime2.Subtract(new TimeSpan(28, 0, 0, 0));
				}
			}
			return new DateTime[2] { dateTime, dateTime2 };
		}

		protected static void AddIndicatorColumnData(DataTable dt)
		{
			DataColumn column = dt.Columns.Add("Indicators", typeof(IEnumerable<Indicator>));
			DataColumn column2 = dt.Columns["WOBJ_ISSUE_REF_CNT"];
			DataColumn column3 = dt.Columns["WOBJ_RISK_REF_CNT"];
			DataColumn column4 = dt.Columns["WOBJ_DOC_REF_CNT"];
			DataColumn column5 = dt.Columns["PROJ_TYPE"];
			DataColumn dataColumn = dt.Columns["PROJ_IS_VISIBILITY_MODE"];
			foreach (DataRow row in dt.Rows)
			{
				int? num = row[column2] as int?;
				int? num2 = row[column3] as int?;
				int? num3 = row[column4] as int?;
				int? num4 = row[column5] as int?;
				bool flag = dataColumn != null && !row.IsNull(dataColumn) && (bool)row[dataColumn];
				List<Indicator> list = new List<Indicator>();
				if (num4.HasValue)
				{
					if (num4.Value == 6)
					{
						list.Add(Indicator.ProjTypeMasterProject);
					}
					else if (num4.Value == 0 || num4.Value == 5)
					{
						if (flag)
						{
							list.Add(Indicator.ProjTypeFromSharePoint);
						}
						else
						{
							list.Add(Indicator.ProjTypeNormalProject);
						}
					}
				}
				if (num.HasValue && num.Value > 0)
				{
					list.Add(Indicator.Issue);
				}
				if (num2.HasValue && num2.Value > 0)
				{
					list.Add(Indicator.Risk);
				}
				if (num3.HasValue && num3.Value != 0)
				{
					list.Add(Indicator.Document);
				}
				if (list.Count != 0)
				{
					row[column] = list;
				}
			}
		}

		public ProjectQueryInfo(IEnumerable<Guid> projectUids, IPlatformContext context, DataStoreEnum store, Project project, Filter filter, Guid ganttSchemeUid, TimeSpan utcOffset, bool showGanttChart = true)
			: base(context, store, filter)
		{
			_textConv = null;
			_serverCurrency = null;
			_project = project;
			base.ProjectUids = projectUids;
			DisableGantt = !showGanttChart || object.Equals(ganttSchemeUid, Guid.Empty);
			GanttSchemeUid = ganttSchemeUid;
			UtcOffset = utcOffset;
		}
	}

	public class ProjectCenterQueryInfo : ProjectQueryInfo
	{
		private static List<FieldDataElement> _requiredProjectSummaryFields;

		private bool _indicatorRequiredPreSlice = true;

		private ProjectCenterQueryInfoMissingFields _missingFields = new ProjectCenterQueryInfoMissingFields();

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		public override string Name => FilterDal.ProjectSummariesViewQuery.ViewName;

		public override string KeysTableName => FilterDal.ProjectSummaryKeysQuery.ViewName;

		public override string CustomFieldTableName => FilterDal.ProjectSummaryCustomFieldsViewQuery.ViewName;

		public override string SQLName => "MSP_PROJECTS";

		protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.PORTFOLIO;

		public override bool ManualFieldsEnabled => false;

		protected override bool InstrumentQuery => true;

		public override IList<FieldDataElement> RequiredFields
		{
			get
			{
				if (_requiredProjectSummaryFields == null)
				{
					List<FieldDataElement> list = new List<FieldDataElement>();
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_UID")
					{
						ConversionType = ConversionType.Guid
					});
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_OPT_MINUTES_PER_DAY")
					{
						ConversionType = ConversionType.Long,
						SendData = false
					});
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_OPT_MINUTES_PER_WEEK")
					{
						ConversionType = ConversionType.Long,
						SendData = false
					});
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_OPT_DAYS_PER_MONTH")
					{
						ConversionType = ConversionType.Long,
						SendData = false
					});
					list.Add(new FieldDataElement("ProjectSummaries", "TASK_SUMMARY_PROGRESS_DATE")
					{
						ConversionType = ConversionType.Date,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ProjectSummaries", "TASK_IS_MILESTONE")
					{
						ConversionType = ConversionType.YesNo,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ProjectSummaries", "TASK_HYPERLINK_HREF")
					{
						ConversionType = ConversionType.HyperlinkHRef,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ProjectSummaries", "TASK_PCT_COMP")
					{
						ConversionType = ConversionType.Percent,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ProjectSummaries", "TASK_OUTLINE_LEVEL")
					{
						ConversionType = ConversionType.Long
					});
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_TYPE")
					{
						ConversionType = ConversionType.ProjectType
					});
					list.Add(new FieldDataElement("ProjectSummaries", "TASK_START_DATE")
					{
						ConversionType = ConversionType.StartDate,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ProjectSummaries", "TASK_FINISH_DATE")
					{
						ConversionType = ConversionType.FinishDate,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ProjectSummaries", "TASK_DUR_FMT")
					{
						ConversionType = ConversionType.Long,
						SendData = false
					});
					list.Add(new FieldDataElement("ProjectSummaries", "WSTS_SERVER_UID")
					{
						ConversionType = ConversionType.Guid
					});
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_OPT_CURRENCY_CODE")
					{
						ConversionType = ConversionType.String
					});
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_ACTIVE_RISK_COUNT")
					{
						ConversionType = ConversionType.Long
					});
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_ACTIVE_ISSUE_COUNT")
					{
						ConversionType = ConversionType.Long
					});
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_TOTAL_DOC_COUNT")
					{
						ConversionType = ConversionType.Long
					});
					list.Add(new FieldDataElement("ProjectSummaries", "WOBJ_ISSUE_REF_CNT")
					{
						ConversionType = ConversionType.Long,
						SendData = true
					});
					list.Add(new FieldDataElement("ProjectSummaries", "WOBJ_RISK_REF_CNT")
					{
						ConversionType = ConversionType.Long,
						SendData = true
					});
					list.Add(new FieldDataElement("ProjectSummaries", "WOBJ_DOC_REF_CNT")
					{
						ConversionType = ConversionType.Long,
						SendData = true
					});
					list.Add(new FieldDataElement("ProjectSummaries", "PROJ_IS_VISIBILITY_MODE")
					{
						ConversionType = ConversionType.BOOL
					});
					list.Add(new FieldDataElement("ProjectSummaries", "LandingUrl")
					{
						ConversionType = ConversionType.String,
						SelectData = false
					});
					list.Add(new FieldDataElement("ProjectSummaries", "LandingUrlType")
					{
						ConversionType = ConversionType.String,
						SelectData = false
					});
					_requiredProjectSummaryFields = list;
				}
				return _requiredProjectSummaryFields;
			}
		}

		public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new ConcurrentDictionary<ImportantColumn, string>(new KeyValuePair<ImportantColumn, string>[5]
					{
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.OutlineText, "PROJ_NAME"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Key, "PROJ_UID"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Finish, "TASK_FINISH_DATE"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Start, "TASK_START_DATE"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.ProjectType, "PROJ_TYPE")
					});
				}
				return _importantColumnMap;
			}
		}

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "PROJ_NAME" });

		public override bool GanttEnabled => !base.DisableGantt;

		public override GanttSourceType GanttSource => GanttSourceType.Task;

		public override bool HierarchyEnabled => false;

		public override bool LinksEnabled => false;

		protected override Guid? FilterCategoryPermission => PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter;

		protected override FilterDal.JoinClause[] Joins => null;

		protected override Dictionary<string, string> TableNamesMap
		{
			get
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(FilterDal.ProjectSummaryCustomFieldsViewQuery.ViewName, "MSP_PROJECT_SUMMARY_CUSTOM_FIELDS_VIEW_#NOLOCK");
				return dictionary;
			}
		}

		protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[3]
		{
			FilterDal.ProjectSummariesViewQuery.CreateInstance(base.Store, base.Context.Dal),
			FilterDal.ProjectSummaryCustomFieldsViewQuery.CreateInstance(base.Store, base.Context.Dal),
			FilterDal.ProjectSummaryKeysQuery.CreateInstance(base.Store, base.Context.Dal)
		};

		public override bool ShouldDoPostSliceIntrinsicFieldsQuery => true;

		protected override DataSet InstantiateDataSet()
		{
			return new ProjectCenterDataSet();
		}

		public override IEnumerable<string> GetRequiredPreSliceFields(IEnumerable<string> requiredFields)
		{
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add("PROJ_OPT_CURRENCY_CODE");
			hashSet.Add("PROJ_OPT_MINUTES_PER_DAY");
			hashSet.Add("PROJ_OPT_MINUTES_PER_WEEK");
			hashSet.Add("PROJ_OPT_DAYS_PER_MONTH");
			HashSet<string> hashSet2 = hashSet;
			if (GanttEnabled && GanttSource != GanttSourceType.None)
			{
				hashSet2.UnionWith(new string[2]
				{
					ImportantColumnNames[ImportantColumn.Start],
					ImportantColumnNames[ImportantColumn.Finish]
				});
			}
			if (requiredFields.Contains("Indicators"))
			{
				hashSet2.UnionWith(new string[5] { "WOBJ_ISSUE_REF_CNT", "WOBJ_RISK_REF_CNT", "WOBJ_DOC_REF_CNT", "PROJ_TYPE", "PROJ_IS_VISIBILITY_MODE" });
			}
			else
			{
				_indicatorRequiredPreSlice = false;
			}
			return hashSet2;
		}

		public override DataSet Query()
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("ProjectCenterQueryInfo.Query", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				if (!new Security(base.Context).CheckUserGlobalPermission(PSSecurityGlobalPermission.ViewProjectCenter))
				{
					return null;
				}
				ProjectCenterDataSet projectCenterDataSet = (ProjectCenterDataSet)base.Query();
				if (_indicatorRequiredPreSlice)
				{
					ProjectQueryInfo.AddIndicatorColumnData(projectCenterDataSet.ProjectSummaries);
				}
				base.ProjectUids = (from dr in projectCenterDataSet.ProjectSummaries.Rows.OfType<ProjectCenterDataSet.ProjectSummariesRow>()
					select dr.PROJ_UID).ToArray();
				base.ProjectTable = projectCenterDataSet.ProjectSummaries;
				ProjectMain.ConvertCosts(projectCenterDataSet, toInternal: false, convertCustomFields: true, base.Context, ViewType);
				return projectCenterDataSet;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		public void PostProcessDataTable(DataTable dt)
		{
			if (dt != null)
			{
				if (!_indicatorRequiredPreSlice)
				{
					ProjectQueryInfo.AddIndicatorColumnData(dt);
				}
				InjectLandingUrls(dt);
			}
			else
			{
				base.Context.Error.SendTraceTag(22053859u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "PostProcessDataTable - DataTable is null, skipping post processing");
			}
		}

		private void InjectLandingUrls(DataTable dt)
		{
			IEnumerable<DataRow> enumerable = from r in dt.Rows.OfType<DataRow>()
				where (r["PROJ_UID"] as Guid?).HasValue
				select r;
			IEnumerable<Guid> enumerable2 = enumerable.Select((DataRow row) => row.Field<Guid>("PROJ_UID"));
			DataColumn column = new DataColumn("LandingUrl", typeof(string));
			DataColumn column2 = new DataColumn("LandingUrlType", typeof(string));
			dt.Columns.Add(column);
			dt.Columns.Add(column2);
			try
			{
				DrilldownRouting drilldownRouting = new DrilldownRouting(base.Context);
				IReadOnlyDictionary<Guid, RoutingUrl> projectLandingUrls = drilldownRouting.GetProjectLandingUrls(enumerable2, useProjectVisibilityMode: true);
				foreach (DataRow item in enumerable)
				{
					RoutingUrl routingUrl = projectLandingUrls[item.Field<Guid>("PROJ_UID")];
					if (routingUrl != null)
					{
						item.SetField(column, routingUrl.Url);
						item.SetField(column2, routingUrl.UrlType.ToString());
					}
				}
			}
			catch (Exception exception)
			{
				base.Context.Error.SendExceptionTag(6333261u, ULSCat.msoulscat_PS_ProjectOperations, exception, "InjectLandingUrls failed.");
			}
		}

		public ProjectCenterQueryInfo(IPlatformContext context, DataStoreEnum store, Project project, Filter filter, Guid ganttSchemeUid, TimeSpan utcOffset, bool showGanttChart = true)
			: base(null, context, store, project, filter, ganttSchemeUid, utcOffset, showGanttChart)
		{
		}
	}

	protected class ProjectCenterViewPropertyGroup : ViewPropertyGroup
	{
	}

	[DataContract]
	private class UpdateTeamAdd
	{
		[DataMember]
		public Guid Uid { get; set; }

		[DataMember]
		public int BT { get; set; }

		[DataMember]
		public string Name { get; set; }
	}

	[DataContract]
	private class UpdateTeamReplace
	{
		[DataMember]
		public Guid OldUid { get; set; }

		[DataMember]
		public Guid NewUid { get; set; }

		[DataMember]
		public int BT { get; set; }

		[DataMember]
		public string Name { get; set; }
	}

	[DataContract]
	private class UpdateTeamBTChange
	{
		[DataMember]
		public Guid Uid { get; set; }

		[DataMember]
		public int BT { get; set; }
	}

	[DataContract]
	private class UpdateTeamRemove
	{
		[DataMember]
		public Guid Uid { get; set; }
	}

	[DataContract]
	private class UpdateTeamUpdates
	{
		[DataMember]
		public IList<UpdateTeamAdd> Adds { get; set; }

		[DataMember]
		public IList<UpdateTeamReplace> Replaces { get; set; }

		[DataMember]
		public IList<UpdateTeamRemove> Removes { get; set; }

		[DataMember]
		public IList<UpdateTeamBTChange> BTChanges { get; set; }
	}

	internal enum EnterpriseEntitiesSyncTypeNeeded
	{
		None,
		NonSchedule,
		Schedule
	}

	internal class DrilldownQueryInfoMissingFields : ProjectQueryInfoMissingFields
	{
	}

	internal class TaskTableQueryInfoMissingFields : DrilldownQueryInfoMissingFields
	{
		public TaskTableQueryInfoMissingFields()
		{
			for (int i = 0; i < 11; i++)
			{
				Add("TB_BASE_WORK_" + i);
				Add("TB_BASE_COST_" + i);
				Add("TB_BASE_DUR_" + i);
				Add("TB_BASE_DUR_FMT_" + i);
				Add("TB_BASE_EST_DUR_" + i);
				Add("TB_BASE_DUR_IS_ESTIMATE_" + i);
				Add("TB_BASE_FINISH_" + i);
				Add("TB_BASE_START_" + i);
				Add("TB_BASE_EST_FINISH_" + i);
				Add("TB_BASE_EST_START_" + i);
				Add("TB_BASE_BUDGET_WORK_" + i);
				Add("TB_BASE_BUDGET_COST_" + i);
				Add("TB_BASE_COMMITMENT_START_" + i);
				Add("TB_BASE_COMMITMENT_FINISH_" + i);
			}
			Add("TASK_OPTINDX");
			Add("TASK_COMMITMENT_START");
			Add("TASK_COMMITMENT_FINISH");
			Add("TASK_COMMITMENT_GUID");
			Add("TASK_COMMITMENT_TYPE");
			Add("TASK_WINPROJ_UNIQUE_ID");
			Add("TASK_CAL_NAME");
			Add("TASK_START_SLACK");
			Add("ASSN_UPDATE_NEEDED");
			Add("ASSN_IS_CONFIRMED");
			Add("TASK_IS_PROJECT_SUMMARY");
			Add("TASK_IS_ACTIVE");
			Add("ASSN_TEAM_STATUS_PENDING");
			Add("RES_NAMES");
			Add("RES_INITIALS");
			Add("TASK_HYPERLINK_HREF");
			Add("TASK_DURATION_IS_ELAPSED");
			Add("PROJ_PROP_TITLE");
			Add("TASK_STATUS_MANAGER_NAME");
		}
	}

	internal class AssignmentTableQueryInfoMissingFields : DrilldownQueryInfoMissingFields
	{
		public AssignmentTableQueryInfoMissingFields()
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
			Add("ASSN_OWNER_NAME");
			Add("ASSN_TEAM_STATUS_PENDING");
			Add("ASSN_IS_CONFIRMED");
			Add("RES_IS_TEAM");
			Add("ASSN_TEAM_STATUS_PENDING_SAVED");
			Add("TASK_ID");
			Add("TASK_SUMMARY_NAME");
			Add("ASSN_STATUS_MANAGER_NAME");
		}
	}

	internal class ResourceTableQueryInfoMissingFields : DrilldownQueryInfoMissingFields
	{
		public ResourceTableQueryInfoMissingFields()
		{
			for (int i = 0; i < 11; i++)
			{
				Add("RB_BASE_WORK_" + i);
				Add("RB_BASE_COST_" + i);
				Add("RB_BASE_BUDGET_WORK_" + i);
				Add("RB_BASE_BUDGET_COST_" + i);
			}
			Add("BASE_CAL_NAME");
			Add("RES_WINPROJ_UNIQUE_ID");
			Add("RES_NAME");
			Add("RES_DEF_ASSN_OWNER_NAME");
			Add("RES_HIRE_DATE");
			Add("RES_TERMINATION_DATE");
			Add("RES_TIMESHEET_MGR_NAME");
			Add("RES_AVAIL_TO");
			Add("RES_AVAIL_FROM");
			Add("ASSN_TEAM_STATUS_PENDING");
			Add("ASSN_UPDATE_NEEDED");
			Add("ASSN_RESPONSE_PENDING");
			Add("ASSN_IS_CONFIRMED");
			Add("RES_MAX_UNITS");
			Add("RES_OVT_RATE");
			Add("RES_STD_RATE");
			Add("RES_COST_PER_USE");
			Add("RES_EXCHANGE_SYNC");
			Add("RES_CAL_OOF_EXCHANGE_SYNC");
		}
	}

	internal class ProjectDrilldownViewPropertyGroup : ViewPropertyGroup
	{
		[PWAProperty(PersistenceType.Never)]
		public IEnumerable<string> NCFields { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public int TableType { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool ExpandSubprojects { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int GanttZoomLevel { get; set; }

		public ProjectDrilldownViewPropertyGroup()
		{
			GanttZoomLevel = 3;
		}
	}

	internal abstract class DrilldownQueryInfo : ProjectQueryInfo
	{
		private static IDictionary<Guid, ProjectTableType> _guidTypeMap;

		private bool? _isMasterProject = null;

		protected string sessionInfo;

		private CalcServiceProxy _calcServiceProxy;

		private static Guid tasksViewUsePCSKillSwitch = new Guid("f065d383-774d-4137-aecf-4fffa5c3546b");

		private static IList<string> serverFields = new List<string> { "PROJ_UID", "PROJ_TYPE", "WOBJ_DOC_REF_CNT", "WOBJ_ISSUE_REF_CNT", "WOBJ_RISK_REF_CNT" };

		internal static IList<string> linkFields = new List<string> { "LINK_UID", "LINK_PRED_UID", "LINK_SUCC_UID", "LINK_TYPE", "LINK_LAG", "LINK_LAG_FMT" };

		public static IDictionary<Guid, ProjectTableType> TableUidTypeMap
		{
			get
			{
				if (_guidTypeMap == null)
				{
					_guidTypeMap = new Dictionary<Guid, ProjectTableType>();
					_guidTypeMap[new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}")] = ProjectTableType.Assignment;
					_guidTypeMap[new Guid("{C8C72436-F730-4443-B82B-52341ABFF84C}")] = ProjectTableType.Resource;
					_guidTypeMap[new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}")] = ProjectTableType.Task;
				}
				return _guidTypeMap;
			}
		}

		protected CustomFieldDefinitionCollection CustomFieldDefinitions { get; private set; }

		protected DataTable PCSUnfilteredHierarchyTable { get; set; }

		public abstract ProjectTableType Type { get; }

		public override bool HasProjectUid => true;

		public bool IsMasterProject
		{
			get
			{
				if (!_isMasterProject.HasValue)
				{
					if (base.ProjectUids.Skip(1).Any())
					{
						_isMasterProject = true;
					}
					else if (base.ProjectInfo.ContainsKey(base.ProjectUids.First()))
					{
						_isMasterProject = base.ProjectInfo[base.ProjectUids.First()].Field<int>("PROJ_IS_MASTER_PROJECT") > 0;
					}
					else
					{
						_isMasterProject = base.Context.Dal.Working.Project.IsMasterProject(base.ProjectUids.First());
					}
				}
				return _isMasterProject.Value;
			}
		}

		public IDictionary<Guid, Guid> ExpandedSubProjUidToTaskUidMap { get; protected set; }

		public IDictionary<Guid, Guid> UnexpandedSubProjUidToTaskUidMap { get; protected set; }

		protected override Guid? FilterCategoryPermission => null;

		protected override IEnumerable<Guid> FilterObjects => base.ProjectUids;

		protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.PROJECT;

		public override bool SupportsSummaryTasks => true;

		public override Guid LocalCustomFieldProjectUid => base.ProjectUids.First();

		public override string CostCustomFieldCurrency => GetCurrencyCodeForProject(base.ProjectUids.First());

		public bool EditPossible { get; set; }

		public bool UsePCS { get; private set; }

		public override IEnumerable<Guid> ProjectTableQueryUids => base.ProjectUids;

		public override bool AllowTimeInDatePicker => false;

		public override IEnumerable<Guid> AdditionalCustomFieldDefinitionsToLoad
		{
			get
			{
				HashSet<Guid> mdPropUids = new HashSet<Guid>();
				VisitFilterFieldOperators(base.Filter.Criteria, delegate(Filter.FieldOperator fieldop)
				{
					if (fieldop.Field is Filter.CustomField)
					{
						mdPropUids.Add(Guid.Parse(fieldop.Field.FieldName));
					}
				});
				return mdPropUids;
			}
		}

		protected override DataSet InstantiateDataSet()
		{
			return new ProjectDataSet();
		}

		protected virtual bool EnsurePermissions()
		{
			bool flag = true;
			Security security = new Security(base.Context);
			flag = security.CheckUserGlobalPermission(PSSecurityGlobalPermission.ViewProjectView);
			if (flag && IsMasterProject)
			{
				flag = security.CheckUserObjectListPermission(PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter, PSSecurityObjectType.Project, base.ProjectUids.ToArray());
			}
			return flag;
		}

		public override DataSet Query()
		{
			if (!EnsurePermissions())
			{
				ULS.SendTraceTag(1618123u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "There was a permissions error when attempting to query the data set!");
				return null;
			}
			DataSet dataSet = base.Query();
			if (Type == ProjectTableType.Task && dataSet.Tables[Name].Rows.Count > 0)
			{
				bool flag = UsePCS;
				if (SPKillSwitch.IsActivated(tasksViewUsePCSKillSwitch, "12/21/2017", "ProjectServer_ViewUsePCSKillSwitch"))
				{
					flag = System.Convert.ToBoolean(dataSet.Tables[Name].Rows[0]["WSS_LISTITEM_UID"]);
				}
				if (flag)
				{
					AddIssuesRisksDocumentsData(dataSet);
					ProjectQueryInfo.AddIndicatorColumnData(dataSet.Tables[Name]);
				}
				else if ((from row in dataSet.Tables[Name].Rows.OfType<DataRow>()
					where row.Field<bool>("WSS_LISTITEM_UID")
					select row).Any())
				{
					AddIssuesRisksDocumentsData(dataSet);
					ProjectQueryInfo.AddIndicatorColumnData(dataSet.Tables[Name]);
				}
			}
			if (!UsePCS)
			{
				ProjectMain.ConvertCosts((ProjectDataSet)dataSet, toInternal: false, convertCustomFields: true, base.Context, ViewType);
			}
			if (UsePCS)
			{
				FixPCSDateColumns((ProjectDataSet)dataSet);
			}
			return dataSet;
		}

		private void FixPCSDateColumns(ProjectDataSet projectDataSet)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("FixPCSDateColumns", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				if (projectDataSet != null)
				{
					FixPCSDateColumns(projectDataSet.Project);
					FixPCSDateColumns(projectDataSet.Task);
					FixPCSDateColumns(projectDataSet.ProjectResource);
					FixPCSDateColumns(projectDataSet.Assignment);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private void FixPCSDateColumns(DataTable projectDataTable)
		{
			if (projectDataTable == null)
			{
				return;
			}
			IEnumerable<DataColumn> enumerable = from col in projectDataTable.Columns.OfType<DataColumn>()
				where ConversionTypeManager.GetConversionType(base.Context, col.ColumnName, ViewType) == ConversionType.Date || ConversionTypeManager.GetConversionType(base.Context, col.ColumnName, ViewType) == ConversionType.StartDate || ConversionTypeManager.GetConversionType(base.Context, col.ColumnName, ViewType) == ConversionType.FinishDate
				select col;
			DataRow[] rows = projectDataTable.Rows.OfType<DataRow>().ToArray();
			foreach (DataColumn item in enumerable)
			{
				ConvertDateColumn(rows, item);
			}
			TimeSpan timeSpan = DateTime.UtcNow - DateTime.Now;
			IEnumerable<DataColumn> enumerable2 = from col in projectDataTable.Columns.OfType<DataColumn>()
				where ConversionTypeManager.GetConversionType(base.Context, col.ColumnName, ViewType) == ConversionType.UTCDate
				select col;
			foreach (DataColumn item2 in enumerable2)
			{
				foreach (DataRow row in projectDataTable.Rows)
				{
					if (row[item2] != DBNull.Value)
					{
						row[item2] = (DateTime)row[item2] + timeSpan;
					}
				}
			}
		}

		private void ConvertDateColumn(DataRow[] rows, DataColumn dc)
		{
			if (rows == null || dc == null)
			{
				return;
			}
			bool readOnly = dc.ReadOnly;
			dc.ReadOnly = false;
			foreach (DataRow dataRow in rows)
			{
				if (dataRow.RowState != DataRowState.Deleted && !dataRow.IsNull(dc) && object.Equals(dataRow[dc], Microsoft.Office.Project.Library.Constants.BadDate2))
				{
					dataRow[dc] = string.Empty;
				}
			}
			dc.ReadOnly = readOnly;
		}

		public DrilldownQueryInfo(Guid masterProjUid, IEnumerable<Guid> subProjUids, IPlatformContext context, DataStoreEnum store, Project project, Filter filter, Guid ganttSchemeUid, string sessionInfo, CalcServiceProxy calcServiceProxy, TimeSpan utcOffset)
			: base(new Guid[1] { masterProjUid }.Concat(subProjUids), context, store, project, filter, ganttSchemeUid, utcOffset)
		{
			EditPossible = base.Store == DataStoreEnum.WorkingStore && !string.IsNullOrWhiteSpace(sessionInfo);
			this.sessionInfo = sessionInfo;
			_calcServiceProxy = calcServiceProxy;
			if (EditPossible && calcServiceProxy != null)
			{
				if (sessionInfo == PcsSessionInfo.SessionIdForInitialView)
				{
					UsePCS = false;
				}
				else
				{
					UsePCS = true;
				}
			}
			if (EditPossible)
			{
				if (UsePCS)
				{
					executyQueryAction = BuildDataSetFromPCS;
					ULS.SendTraceTag(8433858u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "SWP in Edit mode - getting data from PCS.");
				}
				else
				{
					ULS.SendTraceTag(8433859u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "SWP in Edit mode - for initial view load, get the data from draft store.");
				}
			}
		}

		internal static string[] GetFieldNames(Filter.FieldCollection fieldCollection, string tableName, string customFieldTableName)
		{
			return (from field in fieldCollection
				where (field.TableName == tableName || field.TableName == customFieldTableName) && !serverFields.Contains(field.FieldName)
				select field.FieldName).ToArray();
		}

		private void BuildDataSetFromPCS(DataSet r, FilterDal filterDal, Filter.FieldCollection fieldCollection)
		{
			string[] fieldNames = GetFieldNames(fieldCollection, Name, CustomFieldTableName);
			Guid projectUid = base.ProjectUids.First();
			List<Guid> customFieldUids;
			DataSet dataSet = _project.ReadProjectData(sessionInfo, projectUid, fieldNames, Type, CustomFieldDefinitions, base.Filter, out customFieldUids, _calcServiceProxy, LinksEnabled);
			InsertProjectUidColumn(projectUid, dataSet.Tables[Project.MainTable]);
			DataTable dataTable = r.Tables[Name];
			PrepareForTableCopy(dataSet.Tables[Project.MainTable], dataTable);
			PSDBUtility.CopyDataTable(dataSet.Tables[Project.MainTable], dataTable);
			if (dataTable.Columns.Contains("PREDS"))
			{
				dataTable.Columns.Remove("PREDS");
			}
			if (LinksEnabled)
			{
				InsertProjectUidColumn(projectUid, dataSet.Tables[DependencyTable]);
				dataTable = r.Tables["Dependency"];
				dataTable.Constraints.Clear();
				dataTable.Columns.Clear();
				PSDBUtility.CopyDataTable(dataSet.Tables[DependencyTable], dataTable);
			}
			if (customFieldUids != null && customFieldUids.Any())
			{
				string keyColumn = ImportantColumnNames[ImportantColumn.Key];
				IEnumerable<Guid> keys = from row in r.Tables[Name].Rows.OfType<DataRow>()
					select row.Field<Guid>(keyColumn);
				EntityType entityTypeFromTableType = EngineUtil.GetEntityTypeFromTableType(Type);
				DataTable dataTable2 = _project.ReadProjectCustomFieldData(sessionInfo, projectUid, keys, customFieldUids, CustomFieldDefinitions, entityTypeFromTableType, _calcServiceProxy);
				dataTable = r.Tables[CustomFieldTableName];
				PrepareForTableCopy(dataTable2, dataTable);
				PSDBUtility.CopyDataTable(dataTable2, dataTable);
			}
			if (Type == ProjectTableType.Task)
			{
				PCSUnfilteredHierarchyTable = dataSet.Tables[HierarchyTable];
			}
		}

		private void AddIssuesRisksDocumentsData(DataSet projectData)
		{
			if (Type != ProjectTableType.Task)
			{
				ULS.SendTraceTag(2375682u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "We should not be using this method for any view other than the Task Views");
				return;
			}
			Guid projUid = base.ProjectUids.First();
			DataSet dataSet = base.Context.Dal.Reporting.ReportingProject.ReadProjectIssuesAndRisks(projUid);
			if (dataSet.Tables.Count == 0)
			{
				ULS.SendTraceTag(2375683u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "We should have at least one table here");
				return;
			}
			DataTable dataTable = dataSet.Tables[0];
			DataTable dataTable2 = projectData.Tables[Name];
			if (!dataTable2.Columns.Contains("WOBJ_ISSUE_REF_CNT"))
			{
				dataTable2.Columns.Add("WOBJ_ISSUE_REF_CNT", typeof(int));
			}
			if (!dataTable2.Columns.Contains("WOBJ_RISK_REF_CNT"))
			{
				dataTable2.Columns.Add("WOBJ_RISK_REF_CNT", typeof(int));
			}
			if (!dataTable2.Columns.Contains("WOBJ_DOC_REF_CNT"))
			{
				dataTable2.Columns.Add("WOBJ_DOC_REF_CNT", typeof(int));
			}
			DataColumn dataColumn = dataTable2.Columns["WOBJ_ISSUE_REF_CNT"];
			DataColumn dataColumn2 = dataTable2.Columns["WOBJ_RISK_REF_CNT"];
			DataColumn dataColumn3 = dataTable2.Columns["WOBJ_DOC_REF_CNT"];
			bool readOnly = dataColumn.ReadOnly;
			bool readOnly2 = dataColumn2.ReadOnly;
			bool readOnly3 = dataColumn3.ReadOnly;
			dataColumn.ReadOnly = false;
			dataColumn2.ReadOnly = false;
			dataColumn3.ReadOnly = false;
			List<Guid> list = new List<Guid>();
			List<Guid> list2 = new List<Guid>();
			foreach (DataRow row in dataTable.Rows)
			{
				Guid value = row.GetValue<Guid>("TaskUID");
				int? num = row["RelationshipTypeID"] as int?;
				if (num.HasValue)
				{
					WebObjectDatabaseRelationshipType value2 = (WebObjectDatabaseRelationshipType)num.Value;
					if (value2 == WebObjectDatabaseRelationshipType.IssueToTaskGeneral)
					{
						list.Add(value);
					}
					if (value2 == WebObjectDatabaseRelationshipType.RiskToTaskGeneral)
					{
						list2.Add(value);
					}
				}
			}
			foreach (DataRow row2 in dataTable2.Rows)
			{
				Guid value3 = row2.GetValue<Guid>("TASK_UID");
				row2[dataColumn] = (list.Contains(value3) ? 1 : 0);
				row2[dataColumn2] = (list2.Contains(value3) ? 1 : 0);
				row2[dataColumn3] = 0;
			}
			dataColumn.ReadOnly = readOnly;
			dataColumn2.ReadOnly = readOnly2;
			dataColumn3.ReadOnly = readOnly3;
		}

		internal static void PrepareForTableCopy(DataTable dtFrom, DataTable dtTo)
		{
			dtTo.Constraints.Clear();
			dtTo.Columns.OfType<DataColumn>().Apply(delegate(DataColumn dc)
			{
				dc.AllowDBNull = true;
			});
			dtFrom.Columns.OfType<DataColumn>().Apply(delegate(DataColumn dc)
			{
				if (dtTo.Columns.Contains(dc.ColumnName))
				{
					dtTo.Columns.Remove(dc.ColumnName);
				}
			});
		}

		internal static void InsertProjectUidColumn(Guid projectUid, DataTable dt)
		{
			if (!dt.Columns.Contains("PROJ_UID"))
			{
				dt.Columns.Add(new DataColumn("PROJ_UID", typeof(Guid)));
			}
			foreach (DataRow row in dt.Rows)
			{
				row["PROJ_UID"] = projectUid;
			}
		}

		public override DataTable QueryPostSliceCustomFields(IEnumerable<Guid> keys, CustomFieldDefinitionCollection cfDefs)
		{
			if (!UsePCS)
			{
				return base.QueryPostSliceCustomFields(keys, cfDefs);
			}
			DataTable result = null;
			if (base.PostSliceCustomFieldNames.Any())
			{
				EntityType entityTypeFromTableType = EngineUtil.GetEntityTypeFromTableType(Type);
				Guid projectUid = base.ProjectUids.First();
				Guid[] customFields = base.PostSliceCustomFieldNames.Select((string name) => new Guid(name)).ToArray();
				result = _project.ReadProjectCustomFieldData(sessionInfo, projectUid, keys, customFields, cfDefs, entityTypeFromTableType, _calcServiceProxy);
			}
			return result;
		}

		public override CustomFieldDefinitionCollection LoadCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
		{
			CustomFieldDefinitions = base.LoadCustomFieldDefinitions(mdPropUids);
			return CustomFieldDefinitions;
		}

		private void VisitFilterFieldOperators(Filter.IOperator op, Action<Filter.FieldOperator> action)
		{
			if (op is Filter.FieldOperator obj)
			{
				action(obj);
			}
			else
			{
				if (!(op is Filter.LogicalOperator logicalOperator))
				{
					return;
				}
				foreach (Filter.IOperator operand in logicalOperator.Operands)
				{
					VisitFilterFieldOperators(operand, action);
				}
			}
		}
	}

	internal class TaskTableQueryInfo : DrilldownQueryInfo
	{
		private bool _isTaskIdSwapped;

		private bool _showProjectSummaryTask;

		private static readonly TaskTableQueryInfoMissingFields _missingFields = new TaskTableQueryInfoMissingFields();

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		public override string Name => FilterDal.TasksBaseViewQuery._ViewName;

		public override string CustomFieldTableName => FilterDal.TaskCustomFieldsViewQuery.ViewName;

		public override bool ManualFieldsEnabled => true;

		private DataTable UnfilteredHierarchyTable { get; set; }

		public override string SQLName => "MSP_TASKS";

		public static IList<FieldDataElement> TaskRequiredFields
		{
			get
			{
				List<FieldDataElement> list = new List<FieldDataElement>();
				list.Add(new FieldDataElement("Task", "TASK_IS_SUMMARY")
				{
					ConversionType = ConversionType.YesNo
				});
				list.Add(new FieldDataElement("Task", "TASK_ID")
				{
					ConversionType = ConversionType.Long
				});
				list.Add(new FieldDataElement("Task", "TASK_PARENT_UID")
				{
					ConversionType = ConversionType.Guid
				});
				list.Add(new FieldDataElement("Task", "PROJ_UID")
				{
					ConversionType = ConversionType.Guid
				});
				list.Add(new FieldDataElement("Task", "TASK_UID")
				{
					ConversionType = ConversionType.Guid
				});
				list.Add(new FieldDataElement("Task", "TASK_OUTLINE_LEVEL")
				{
					ConversionType = ConversionType.Long
				});
				list.Add(new FieldDataElement("Task", "TASK_START_DATE")
				{
					ConversionType = ConversionType.StartDate
				});
				list.Add(new FieldDataElement("Task", "TASK_FINISH_DATE")
				{
					ConversionType = ConversionType.FinishDate
				});
				list.Add(new FieldDataElement("Task", "PROJ_TYPE")
				{
					ConversionType = ConversionType.ProjectType
				});
				list.Add(new FieldDataElement("Task", "TASK_EXT_PROJ_UID")
				{
					ConversionType = ConversionType.Guid
				});
				list.Add(new FieldDataElement("Task", "TASK_IS_EXTERNAL")
				{
					ConversionType = ConversionType.YesNo
				});
				list.Add(new FieldDataElement("Task", "TASK_IS_MANUAL")
				{
					ConversionType = ConversionType.TaskMode
				});
				list.Add(new FieldDataElement("Task", "TASK_DUR_FMT")
				{
					ConversionType = ConversionType.Long,
					SendData = false
				});
				list.Add(new FieldDataElement("Task", "PREDS")
				{
					ConversionType = ConversionType.Link,
					SendLocalized = true
				});
				list.Add(new FieldDataElement("Task", "TASK_IS_ACTIVE")
				{
					ConversionType = ConversionType.YesNo
				});
				list.Add(new FieldDataElement("Task", "TASK_IS_SUBPROJ")
				{
					ConversionType = ConversionType.YesNo
				});
				list.Add(new FieldDataElement("Task", "TASK_TYPE")
				{
					ConversionType = ConversionType.TaskType,
					SendData = false
				});
				list.Add(new FieldDataElement("Task", "TASK_CAL_UID")
				{
					ConversionType = ConversionType.Guid,
					SendData = false
				});
				list.Add(new FieldDataElement("Task", "WSS_LISTITEM_UID")
				{
					ConversionType = ConversionType.YesNo,
					SendData = false
				});
				list.Add(new FieldDataElement("Dependency", "LINK_PRED_UID")
				{
					ConversionType = ConversionType.Guid,
					SendData = false
				});
				list.Add(new FieldDataElement("Dependency", "LINK_SUCC_UID")
				{
					ConversionType = ConversionType.Guid,
					SendData = false
				});
				list.Add(new FieldDataElement("Dependency", "LINK_TYPE")
				{
					ConversionType = ConversionType.Long,
					SendData = false
				});
				list.Add(new FieldDataElement("Dependency", "LINK_UID")
				{
					ConversionType = ConversionType.Guid,
					SendData = false
				});
				list.Add(new FieldDataElement("Dependency", "PROJ_UID")
				{
					ConversionType = ConversionType.Guid
				});
				list.Add(new FieldDataElement("Dependency", "LINK_LAG_FMT")
				{
					ConversionType = ConversionType.Guid,
					SendData = false
				});
				list.Add(new FieldDataElement("Dependency", "LINK_LAG")
				{
					ConversionType = ConversionType.Guid,
					SendData = false
				});
				return list;
			}
		}

		public override IList<FieldDataElement> RequiredFields => TaskRequiredFields;

		public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

		public bool ContainsTasksWithTaskCalendars { get; protected set; }

		public HashSet<Guid> NullTaskUids { get; private set; }

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new ConcurrentDictionary<ImportantColumn, string>(new KeyValuePair<ImportantColumn, string>[11]
					{
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Finish, "TASK_FINISH_DATE"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.OutlineText, "TASK_NAME"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.ParentKey, "TASK_PARENT_UID"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Start, "TASK_START_DATE"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Key, "TASK_UID"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.IsCritical, "TASK_IS_CRITICAL"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.IsMilestone, "TASK_IS_MILESTONE"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.IsSummary, "TASK_IS_SUMMARY"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.IsExternal, "TASK_IS_EXTERNAL"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.OutlineLevel, "TASK_OUTLINE_LEVEL"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Predecessors, "PREDS")
					});
				}
				return _importantColumnMap;
			}
		}

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "TASK_ID" });

		public override bool GanttEnabled => !base.DisableGantt;

		public override GanttSourceType GanttSource => GanttSourceType.Task;

		public override bool HierarchyEnabled => true;

		public override bool EditingEnabled => base.EditPossible;

		public override bool CustomFieldEditingEnabled => EditingEnabled;

		public override bool LinksEnabled => true;

		public override bool PresenceEnabled => !EditingEnabled;

		public override IDictionary<string, string> PresenceDisplayNameToIdentifierFieldMap
		{
			get
			{
				IDictionary<string, string> presenceDisplayNameToIdentifierFieldMap = base.PresenceDisplayNameToIdentifierFieldMap;
				presenceDisplayNameToIdentifierFieldMap["RES_NAMES"] = "WRES_EMAILS";
				return presenceDisplayNameToIdentifierFieldMap;
			}
		}

		protected override FilterDal.JoinClause[] Joins => new FilterDal.JoinClause[1]
		{
			new FilterDal.JoinClause(FilterDal.JoinType.Inner, FilterDal.SqlObjectReference.GetInstance(base.Store, base.Store.GetSchemaName(base.Context.Dal) + ".MSP_DEPENDENCY_VIEW", "Dep", base.Context.Dal), "LINK_PRED_UID", FilterDal.SqlObjectReference.GetInstance(base.Store, FilterDal.TasksBaseViewQuery._ViewName, base.Context.Dal), "TASK_UID")
		};

		protected override Dictionary<string, string> TableNamesMap
		{
			get
			{
				if (base.Store == DataStoreEnum.WorkingStore)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("Dependency", DataStoreEnum.WorkingStore.GetSchemaName(base.Context.Dal) + ".MSP_DEPENDENCY_VIEW");
					dictionary.Add("TaskCustomFields", DataStoreEnum.WorkingStore.GetSchemaName(base.Context.Dal) + ".MSP_TASK_CUSTOM_FIELD_VALUES");
					return dictionary;
				}
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary2.Add("Dependency", DataStoreEnum.PublishedStore.GetSchemaName(base.Context.Dal) + ".MSP_DEPENDENCY_VIEW");
				dictionary2.Add("TaskCustomFields", DataStoreEnum.PublishedStore.GetSchemaName(base.Context.Dal) + ".MSP_TASK_CUSTOM_FIELD_VALUES");
				return dictionary2;
			}
		}

		protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[2]
		{
			CreateTasksPublishedViewQueryInstance(),
			FilterDal.TaskCustomFieldsViewQuery.CreateInstance(base.Store, base.Context.Dal)
		};

		public override ProjectTableType Type => ProjectTableType.Task;

		public override bool HasUnfilteredHierarchy => true;

		protected override Filter.FieldCollection GetFieldsForQuery(Filter.FieldCollection f)
		{
			f = base.GetFieldsForQuery(f);
			Filter.FieldBase fieldBase = f.Where((Filter.FieldBase field) => string.Equals(field.FieldName, "PREDS", StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
			if (fieldBase != null)
			{
				f.Remove(fieldBase);
			}
			if (EditingEnabled && f.Any((Filter.FieldBase field) => string.Equals(field.FieldName, "TASK_ID", StringComparison.OrdinalIgnoreCase)))
			{
				f.Add(new Filter.Field(Name, "TASK_OPTINDX"));
			}
			return f;
		}

		private FilterDal.SelectQuery CreateTasksPublishedViewQueryInstance()
		{
			if (base.Store == DataStoreEnum.PublishedStore)
			{
				return FilterDal.TasksPublishedViewQuery.CreateInstance(base.Store, base.Context.Dal);
			}
			return FilterDal.TasksWorkingViewQuery.CreateInstance(DataStoreEnum.PublishedStore, base.Context.Dal);
		}

		public override string GetStyleForRow(DataRow dr)
		{
			bool? flag = dr["TASK_IS_SUMMARY"] as bool?;
			bool? flag2 = dr["TASK_IS_EXTERNAL"] as bool?;
			if (!flag2.HasValue || !flag2.Value)
			{
				if (!flag.HasValue || !flag.Value)
				{
					return null;
				}
				return "Summary";
			}
			return "External";
		}

		public override DataTable GetUnfilteredHierarchyTable()
		{
			return UnfilteredHierarchyTable;
		}

		private void LoadUnfilteredHierarchy()
		{
			Guid guid = base.ProjectUids.First();
			IEnumerable<Guid> enumerable = base.ProjectUids.Skip(1);
			DataTable dataTable = ReadTaskHierarchy(guid, enumerable);
			DataColumn taskIdCol = dataTable.Columns["TASK_ID"];
			DataColumn taskUidCol = dataTable.Columns["TASK_UID"];
			DataColumn parentTaskIdCol = dataTable.Columns["PARENT_TASK_ID"];
			DataColumn taskExtProjUidCol = dataTable.Columns["TASK_EXT_PROJ_UID"];
			DataColumn projUidCol = dataTable.Columns["PROJ_UID"];
			DataColumn isSubprojCol = dataTable.Columns["TASK_IS_SUBPROJ"];
			DataRow[] array = (from dr in dataTable.Rows.OfType<DataRow>()
				orderby dr.Field<int>(taskIdCol)
				select dr).ToArray();
			array.Apply(delegate(DataRow dr)
			{
				if (!dr.IsNull(parentTaskIdCol) && dr.Field<int>(parentTaskIdCol) == -1)
				{
					dr[parentTaskIdCol] = DBNull.Value;
				}
			});
			NullTaskUids = (from dr in array
				where dr.IsNull(parentTaskIdCol)
				select dr.Field<Guid>("TASK_UID")).ToSet();
			if (array.Any() && !enumerable.Any())
			{
				int num = 0;
				for (int num2 = array.Length - 1; num2 >= 0; num2--)
				{
					if (array[num2].IsNull(parentTaskIdCol))
					{
						array[num2][parentTaskIdCol] = num;
					}
					num = array[num2].Field<int>(parentTaskIdCol);
				}
			}
			Dictionary<object, IGrouping<object, DataRow>> tasksByProj = (from dr in array
				group dr by dr[projUidCol]).ToDictionary((IGrouping<object, DataRow> group) => group.Key);
			int taskId = -1;
			Action<Guid, int> ProcessProject = null;
			ProcessProject = delegate(Guid projUid, int masterProjectParentTaskId)
			{
				if (tasksByProj.ContainsKey(projUid))
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int> { { 0, masterProjectParentTaskId } };
					foreach (DataRow item in tasksByProj[projUid].OrderBy((DataRow dr) => dr.Field<int>(taskIdCol)))
					{
						int key = item.Field<int>(taskIdCol);
						int? num3 = item.Field<int?>(parentTaskIdCol);
						DataRowExtensions.SetField(value: dictionary[key] = ++taskId, row: item, column: taskIdCol);
						item.SetField(parentTaskIdCol, dictionary[num3 ?? 0]);
						Guid? guid2 = item.Field<Guid?>(taskExtProjUidCol);
						if (guid2.HasValue && (bool)item[isSubprojCol])
						{
							ProcessProject(guid2.Value, taskId);
						}
					}
				}
			};
			ProcessProject(guid, 0);
			if (base.IsMasterProject)
			{
				DataRow[] source = array.Where((DataRow dr) => (bool)dr[isSubprojCol]).ToArray();
				HashSet<Guid> subprojUidSet = enumerable.ToSet();
				base.UnexpandedSubProjUidToTaskUidMap = source.Where((DataRow dr) => !subprojUidSet.Contains((Guid)dr[taskExtProjUidCol])).ToDictionary((DataRow dr) => (Guid)dr[taskExtProjUidCol], (DataRow dr) => (Guid)dr[taskUidCol]);
				base.ExpandedSubProjUidToTaskUidMap = source.Where((DataRow dr) => subprojUidSet.Contains((Guid)dr[taskExtProjUidCol])).ToDictionary((DataRow dr) => (Guid)dr[taskExtProjUidCol], (DataRow dr) => (Guid)dr[taskUidCol]);
			}
			if (dataTable.DefaultView.Count > 0)
			{
				try
				{
					dataTable.DefaultView.Sort = "TASK_ID";
					parentTaskIdCol.AllowDBNull = true;
					dataTable.DefaultView[0][parentTaskIdCol.ColumnName] = DBNull.Value;
					dataTable.Columns.Remove(taskIdCol);
					dataTable.Columns.Remove(taskExtProjUidCol);
					dataTable.Columns.Remove(projUidCol);
					dataTable = dataTable.DefaultView.ToTable();
					dataTable.Columns["TASK_UID"].ColumnName = "Key";
					dataTable.Columns["PARENT_TASK_ID"].ColumnName = "Parent";
				}
				catch (ArgumentNullException ex)
				{
					ULS.SendTraceTag(2455303u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "ArgumentNullException while loading Unfiltered Hierarchy. Exception Message: {0}.The number of rows in the DataView is: {1}. The number of columns in the Data Table is: {2}. The Sort column is {3}.", ex.Message, dataTable.DefaultView.Count, dataTable.Columns.Count, dataTable.DefaultView.Sort);
					throw;
				}
				catch (NullReferenceException ex2)
				{
					ULS.SendTraceTag(2455304u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "NullReferenceException while loading Unfiltered Hierarchy. Exception Message: {0}.The number of rows in the DataView is: {1}. The number of columns in the Data Table is: {2}. The Sort column is {3}.", ex2.Message, dataTable.DefaultView.Count, dataTable.Columns.Count, dataTable.DefaultView.Sort);
					throw;
				}
				catch (Exception)
				{
					throw;
				}
			}
			UnfilteredHierarchyTable = dataTable;
		}

		private DataTable ReadTaskHierarchy(Guid masterProj, IEnumerable<Guid> subProjs)
		{
			if (base.EditPossible && base.PCSUnfilteredHierarchyTable != null)
			{
				return base.PCSUnfilteredHierarchyTable;
			}
			if (base.Store == DataStoreEnum.PublishedStore && ReadProjectInfoForSchedulePageWithNoLockDatabaseUpgrade.IsInstalled(base.Context.Dal))
			{
				return base.DAL.Project.ReadTaskHierarchyWithNoLock(masterProj, subProjs.ToSet()).Tables[0];
			}
			return base.DAL.Project.ReadTaskHierarchy(masterProj, subProjs.ToSet()).Tables[0];
		}

		public override DataSet Query()
		{
			if (base.IsMasterProject)
			{
				base.EditPossible = false;
			}
			DataSet dataSet = base.Query();
			if (dataSet == null)
			{
				return dataSet;
			}
			LoadUnfilteredHierarchy();
			DataTable dataTable = dataSet.Tables[Name];
			List<string> list = new List<string>();
			list.Add("RES_INITIALS");
			IList<string> list2 = list;
			if (EditingEnabled)
			{
				dataTable.Columns.Remove("TASK_ID");
				dataTable.Columns["TASK_OPTINDX"].ColumnName = "TASK_ID";
				_isTaskIdSwapped = true;
			}
			if (!base.UsePCS)
			{
				list2.Add("RES_NAMES");
				list2.Add("WRES_EMAILS");
			}
			DeserializeMultiValueDataForColumns(dataTable, list2, (string str) => str.Split(new char[1] { '[' }, StringSplitOptions.None));
			return dataSet;
		}

		private void DeserializeMultiValueDataForColumns<T>(DataTable mainTable, IEnumerable<string> listColumns, Func<string, IEnumerable<T>> getEnumerable)
		{
			foreach (string listColumn in listColumns)
			{
				if (mainTable.Columns.Contains(listColumn))
				{
					string listColumnString = mainTable.GetTemporaryColumnName();
					mainTable.Columns[listColumn].ColumnName = listColumnString;
					mainTable.Columns.Add(listColumn, typeof(object));
					mainTable.Rows.OfType<DataRow>().Apply(delegate(DataRow dr)
					{
						string text = dr[listColumnString] as string;
						dr.SetField(mainTable.Columns[listColumn], (!string.IsNullOrEmpty(text)) ? getEnumerable(text) : null);
					});
					mainTable.Columns.Remove(listColumnString);
				}
			}
		}

		public override ConversionType GetConversionType(string fieldName)
		{
			if (!string.Equals(fieldName, "TASK_ID", StringComparison.OrdinalIgnoreCase) || !_isTaskIdSwapped)
			{
				return base.GetConversionType(fieldName);
			}
			return ConversionType.Double;
		}

		internal IEnumerable<Guid> GetParentKeysForExpandedSubproj(Guid projUid)
		{
			List<Guid> list = null;
			if (base.ExpandedSubProjUidToTaskUidMap != null)
			{
				DataRow dataRow = (from dr in UnfilteredHierarchyTable.Rows.OfType<DataRow>()
					where (Guid)dr["Key"] == base.ExpandedSubProjUidToTaskUidMap[projUid]
					select dr).FirstOrDefault();
				if (dataRow != null)
				{
					list = new List<Guid>();
					while (true)
					{
						int? num2;
						int? num = (num2 = ((!dataRow.IsNull("Parent")) ? ((int?)dataRow["Parent"]) : ((int?)null)));
						if (!num.HasValue)
						{
							break;
						}
						list.Add((Guid)UnfilteredHierarchyTable.Rows[num2.Value]["Key"]);
						dataRow = UnfilteredHierarchyTable.Rows[num2.Value];
					}
				}
			}
			return list;
		}

		public override bool ShouldIncludeRow(DataRow row, OrderInfo inf)
		{
			bool result = true;
			if (((inf.GroupInfo != null && ((List<FieldOrder>)(object)inf.GroupInfo).Count > 0) || !_showProjectSummaryTask) && row["PROJ_UID"].Equals(base.ProjectUids.First()) && (row["TASK_PARENT_UID"].Equals(row["TASK_UID"]) || (row.Table.Columns.Contains("TASK_IS_PROJECT_SUMMARY") && !row.IsNull("TASK_IS_PROJECT_SUMMARY") && row["TASK_IS_PROJECT_SUMMARY"] is bool && (bool)row["TASK_IS_PROJECT_SUMMARY"])))
			{
				result = false;
			}
			return result;
		}

		public static void CorrectTaskOutlineLevelsForMasterProjects(DataTable taskTable, string parentUidColName, string childUidColName, string outlineLevelColName, string projTypeColName)
		{
			if (taskTable.Rows.Count <= 0)
			{
				return;
			}
			DataColumn outlineLevelCol = taskTable.Columns[outlineLevelColName];
			DataColumn taskUidCol = taskTable.Columns[childUidColName];
			DataColumn taskParentUidCol = taskTable.Columns[parentUidColName];
			DataColumn projTypeCol = (string.IsNullOrEmpty(projTypeColName) ? null : taskTable.Columns[projTypeColName]);
			Guid obj = Guid.Empty;
			var tree = taskTable.Rows.OfType<DataRow>().ToDictionary((DataRow dr) => (Guid)dr[taskUidCol], (DataRow dr) => new
			{
				Parent = (dr[taskParentUidCol] as Guid?),
				Children = new List<Guid>(),
				Row = dr
			});
			foreach (var item in tree)
			{
				if (!item.Value.Parent.HasValue || item.Key == item.Value.Parent.Value)
				{
					obj = item.Key;
				}
				else
				{
					tree[item.Value.Parent.Value].Children.Add(item.Key);
				}
			}
			int adjustment = 0;
			Action<Guid> AdjustOutlineLevel = null;
			AdjustOutlineLevel = delegate(Guid taskUid)
			{
				DataRow row = tree[taskUid].Row;
				int num = (int)row[outlineLevelCol];
				row[outlineLevelCol] = num + adjustment;
				if ((projTypeCol == null && !row.IsNull(taskParentUidCol)) || (projTypeCol != null && !row.IsNull(projTypeCol) && (int)row[projTypeCol] == 5))
				{
					adjustment += num;
					tree[taskUid].Children.Apply(AdjustOutlineLevel);
					adjustment -= num;
				}
				else
				{
					tree[taskUid].Children.Apply(AdjustOutlineLevel);
				}
			};
			outlineLevelCol.ReadOnly = false;
			AdjustOutlineLevel(obj);
			outlineLevelCol.ReadOnly = true;
		}

		public TaskTableQueryInfo(Guid masterProjUid, IEnumerable<Guid> subProjUids, bool showProjectSummaryTask, IPlatformContext context, DataStoreEnum store, Project project, Filter filter, Guid ganttSchemeUID, string sessionInfo, CalcServiceProxy calcServiceProxy, TimeSpan utcOffset)
			: base(masterProjUid, subProjUids, context, store, project, filter, ganttSchemeUID, sessionInfo, calcServiceProxy, utcOffset)
		{
			_showProjectSummaryTask = showProjectSummaryTask;
		}
	}

	private class AssignmentTableQueryInfo : DrilldownQueryInfo
	{
		private static readonly AssignmentTableQueryInfoMissingFields _missingFields = new AssignmentTableQueryInfoMissingFields();

		private static List<FieldDataElement> _requiredAssignmentFields;

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		public override bool EditingEnabled => base.EditPossible;

		public override string Name => FilterDal.AssignmentsViewQuery.ViewName;

		public override string CustomFieldTableName => FilterDal.AssignmentCustomFieldsViewQuery.ViewName;

		public override string SQLName => "MSP_ASSIGNMENTS";

		public override ProjectTableType Type => ProjectTableType.Assignment;

		public override bool ShowGraphicalIndicators => false;

		public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

		public override IList<FieldDataElement> RequiredFields
		{
			get
			{
				if (_requiredAssignmentFields == null)
				{
					List<FieldDataElement> list = new List<FieldDataElement>();
					list.Add(new FieldDataElement(Name, "ASSN_PCT_WORK_COMPLETE")
					{
						ConversionType = ConversionType.Percent,
						SendLocalized = true
					});
					list.Add(new FieldDataElement(Name, "TASK_IS_MILESTONE")
					{
						ConversionType = ConversionType.YesNo,
						SendLocalized = true
					});
					list.Add(new FieldDataElement(Name, "AssignmentHyperlinkHref")
					{
						ConversionType = ConversionType.HyperlinkHRef,
						SendLocalized = true
					});
					list.Add(new FieldDataElement(Name, "TASK_IS_CRITICAL")
					{
						ConversionType = ConversionType.YesNo,
						SendLocalized = true
					});
					list.Add(new FieldDataElement(Name, "RES_MATERIAL_LABEL")
					{
						ConversionType = ConversionType.String
					});
					list.Add(new FieldDataElement(Name, "ASSN_UID")
					{
						ConversionType = ConversionType.Guid
					});
					_requiredAssignmentFields = list;
				}
				return _requiredAssignmentFields;
			}
		}

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new ConcurrentDictionary<ImportantColumn, string>(new KeyValuePair<ImportantColumn, string>[5]
					{
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Finish, "ASSN_FINISH_DATE"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.OutlineText, "TASK_NAME"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Start, "ASSN_START_DATE"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Key, "ASSN_UID"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Predecessors, "PREDS")
					});
				}
				return _importantColumnMap;
			}
		}

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "TASK_NAME" });

		public override bool GanttEnabled => !base.DisableGantt;

		public override GanttSourceType GanttSource => GanttSourceType.Assignment;

		public override bool HierarchyEnabled => false;

		public override bool LinksEnabled => false;

		public override bool UseSecondaryCustomFieldUid => true;

		protected override FilterDal.JoinClause[] Joins => null;

		protected override Dictionary<string, string> TableNamesMap
		{
			get
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("AssignmentCustomFields", base.Store.GetSchemaName(base.Context.Dal) + ".MSP_ASSIGNMENT_CUSTOM_FIELDS_VIEW");
				return dictionary;
			}
		}

		protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[2]
		{
			FilterDal.AssignmentsViewQuery.CreateInstance(base.Store, base.Context.Dal),
			FilterDal.AssignmentCustomFieldsViewQuery.CreateInstance(base.Store, base.Context.Dal)
		};

		public override DataSet Query()
		{
			if (base.IsMasterProject)
			{
				base.EditPossible = false;
			}
			base.Filter.Fields.Add(new Filter.Field(Name, "RES_UID"));
			Filter.IOperator obj = new Filter.FieldOperator(Filter.FieldOperationType.NotEqual, "RES_UID", ProjectMain.UnassignedGuid);
			base.Filter.Criteria = ((base.Filter.Criteria != null) ? new Filter.LogicalOperator(Filter.LogicalOperationType.And, base.Filter.Criteria, obj) : obj);
			return base.Query();
		}

		public AssignmentTableQueryInfo(Guid masterProjUid, IEnumerable<Guid> subProjUids, IPlatformContext context, DataStoreEnum store, Project project, Filter filter, Guid ganttSchemeUid, string sessionInfo, CalcServiceProxy calcServiceProxy, TimeSpan utcOffset)
			: base(masterProjUid, subProjUids, context, store, project, filter, ganttSchemeUid, sessionInfo, calcServiceProxy, utcOffset)
		{
		}
	}

	private class ResourceTableQueryInfo : DrilldownQueryInfo
	{
		private static List<FieldDataElement> _requiredProjectResourceFields;

		private static readonly ResourceTableQueryInfoMissingFields _missingFields = new ResourceTableQueryInfoMissingFields();

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		public override string Name => FilterDal.ProjectResourceViewQuery.ViewName;

		public override string CustomFieldTableName => FilterDal.ProjectResourceCustomFieldsViewQuery.ViewName;

		public override ProjectTableType Type => ProjectTableType.Resource;

		public override string SQLName => "MSP_RESOURCES";

		public override IList<FieldDataElement> RequiredFields
		{
			get
			{
				if (_requiredProjectResourceFields == null)
				{
					List<FieldDataElement> list = new List<FieldDataElement>();
					list.Add(new FieldDataElement(Name, "RES_HYPERLINK_HREF")
					{
						ConversionType = ConversionType.HyperlinkHRef,
						SendLocalized = true
					});
					list.Add(new FieldDataElement(Name, "RES_MATERIAL_LABEL")
					{
						ConversionType = ConversionType.String,
						SendLocalized = true
					});
					list.Add(new FieldDataElement(Name, "RES_NAME")
					{
						ConversionType = ConversionType.String
					});
					list.Add(new FieldDataElement(Name, "RES_UID")
					{
						ConversionType = ConversionType.Guid
					});
					list.Add(new FieldDataElement(Name, "CORE_RES_TYPE")
					{
						ConversionType = ConversionType.CoreResourceType
					});
					_requiredProjectResourceFields = list;
				}
				return _requiredProjectResourceFields;
			}
		}

		public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new ConcurrentDictionary<ImportantColumn, string>(new KeyValuePair<ImportantColumn, string>[2]
					{
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.OutlineText, "RES_NAME"),
						new KeyValuePair<ImportantColumn, string>(ImportantColumn.Key, "RES_UID")
					});
				}
				return _importantColumnMap;
			}
		}

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "RES_NAME" });

		public override bool GanttEnabled => !base.DisableGantt;

		public override bool HierarchyEnabled => false;

		public override bool LinksEnabled => false;

		public override bool EditingEnabled => base.EditPossible;

		protected override FilterDal.JoinClause[] Joins => null;

		protected override Dictionary<string, string> TableNamesMap
		{
			get
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(FilterDal.ProjectResourceCustomFieldsViewQuery.ViewName, base.Store.GetSchemaName(base.Context.Dal) + ".MSP_PROJECT_RESOURCE_CUSTOM_FIELDS_VIEW");
				return dictionary;
			}
		}

		protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[2]
		{
			FilterDal.ProjectResourceViewQuery.CreateInstance(base.Store, base.Context.Dal),
			FilterDal.ProjectResourceCustomFieldsViewQuery.CreateInstance(base.Store, base.Context.Dal)
		};

		public override DataSet Query()
		{
			ProjectDataSet projectDataSet = (ProjectDataSet)base.Query();
			ClearValuesBasedOnResourceType(projectDataSet);
			return projectDataSet;
		}

		private static void ClearValuesBasedOnResourceType(ProjectDataSet data)
		{
			DataColumn[] array = new DataColumn[3]
			{
				data.ProjectResource.Columns["RES_MAX_UNITS"],
				data.ProjectResource.Columns["RES_OVT_RATE"],
				data.ProjectResource.Columns["BASE_CAL_NAME"]
			};
			DataColumn[] array2 = new DataColumn[33]
			{
				data.ProjectResource.Columns["RES_STD_RATE"],
				data.ProjectResource.Columns["RES_COST_PER_USE"],
				data.ProjectResource.Columns["RES_WORK"],
				data.ProjectResource.Columns["RES_ACT_WORK"],
				data.ProjectResource.Columns["RES_OVT_WORK"],
				data.ProjectResource.Columns["RES_REM_WORK"],
				data.ProjectResource.Columns["RES_REG_WORK"],
				data.ProjectResource.Columns["RES_ACT_OVT_WORK"],
				data.ProjectResource.Columns["RES_REM_OVT_WORK"],
				data.ProjectResource.Columns["RES_WORK_VAR"],
				data.ProjectResource.Columns["RES_BUDGET_WORK"],
				data.ProjectResource.Columns["RB_BASE_WORK_0"],
				data.ProjectResource.Columns["RB_BASE_WORK_1"],
				data.ProjectResource.Columns["RB_BASE_WORK_2"],
				data.ProjectResource.Columns["RB_BASE_WORK_3"],
				data.ProjectResource.Columns["RB_BASE_WORK_4"],
				data.ProjectResource.Columns["RB_BASE_WORK_5"],
				data.ProjectResource.Columns["RB_BASE_WORK_6"],
				data.ProjectResource.Columns["RB_BASE_WORK_7"],
				data.ProjectResource.Columns["RB_BASE_WORK_8"],
				data.ProjectResource.Columns["RB_BASE_WORK_9"],
				data.ProjectResource.Columns["RB_BASE_WORK_10"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_0"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_1"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_2"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_3"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_4"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_5"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_6"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_7"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_8"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_9"],
				data.ProjectResource.Columns["RB_BASE_BUDGET_WORK_10"]
			};
			foreach (DataColumn item in array2.Concat(array))
			{
				if (item != null)
				{
					item.ReadOnly = false;
				}
			}
			foreach (ProjectDataSet.ProjectResourceRow row in data.ProjectResource.Rows)
			{
				Microsoft.Office.Project.Server.Library.Resource.CoreType value = (Microsoft.Office.Project.Server.Library.Resource.CoreType)row.GetValue<int>("CORE_RES_TYPE");
				if (value == Microsoft.Office.Project.Server.Library.Resource.CoreType.Cost)
				{
					DataColumn[] array3 = array2;
					foreach (DataColumn dataColumn in array3)
					{
						if (dataColumn != null)
						{
							row[dataColumn] = DBNull.Value;
						}
					}
				}
				if (value != Microsoft.Office.Project.Server.Library.Resource.CoreType.Cost && value != Microsoft.Office.Project.Server.Library.Resource.CoreType.Material)
				{
					continue;
				}
				DataColumn[] array4 = array;
				foreach (DataColumn dataColumn2 in array4)
				{
					if (dataColumn2 != null)
					{
						row[dataColumn2] = DBNull.Value;
					}
				}
			}
		}

		public ResourceTableQueryInfo(Guid masterProjUid, IEnumerable<Guid> subProjUids, IPlatformContext context, DataStoreEnum store, Project project, Filter filter, string sessionInfo, CalcServiceProxy calcServiceProxy, TimeSpan utcOffset)
			: base(masterProjUid, subProjUids, context, store, project, filter, Guid.Empty, sessionInfo, calcServiceProxy, utcOffset)
		{
		}
	}

	internal class IndicatorComparer : IComparer<object>, IComparer<ProjectQueryInfo.Indicator>
	{
		public int Compare(object x, object y)
		{
			ProjectQueryInfo.Indicator? indicator = x as ProjectQueryInfo.Indicator?;
			ProjectQueryInfo.Indicator? indicator2 = y as ProjectQueryInfo.Indicator?;
			if (indicator.HasValue || indicator2.HasValue)
			{
				if (indicator.HasValue)
				{
					if (indicator2.HasValue)
					{
						return Compare(indicator.Value, indicator2.Value);
					}
					return 1;
				}
				return -1;
			}
			return 0;
		}

		public int Compare(ProjectQueryInfo.Indicator x, ProjectQueryInfo.Indicator y)
		{
			return x - y;
		}

		public int Compare(object x, object y, bool strict)
		{
			return Compare(x, y);
		}
	}

	private static class DefaultValueManager
	{
		private static IDictionary<Type, object> DefaultValues = new Dictionary<Type, object>
		{
			{
				typeof(DateTime),
				null
			},
			{
				typeof(int),
				0
			},
			{
				typeof(short),
				(short)0
			},
			{
				typeof(TimeSpan),
				default(TimeSpan)
			},
			{
				typeof(decimal),
				0.0
			},
			{
				typeof(double),
				0.0
			},
			{
				typeof(bool),
				false
			},
			{
				typeof(ITaskLink),
				null
			}
		};

		private static IDictionary<string, object> TaskFieldsWithCustomDefaultValues = new Dictionary<string, object>
		{
			{
				"TASK_CONSTRAINT_TYPE",
				(short)0
			},
			{ "TASK_DUR_IS_EST", true },
			{
				"TASK_FIXED_COST_ACCRUAL",
				(short)3
			},
			{ "TASK_IS_EFFORT_DRIVEN", true },
			{ "TASK_LEVELING_ADJUSTS_ASSN", true },
			{ "TASK_OUTLINE_LEVEL", 1 },
			{ "TASK_PRIORITY", 500 },
			{ "TASK_IS_ACTIVE", true }
		};

		private static HashSet<string> TaskFieldsWithTypeDefaultValues = new HashSet<string>(new string[46]
		{
			"TASK_ACT_COST", "TASK_ACT_DUR", "TASK_ACT_FINISH", "TASK_ACT_OVT_COST", "TASK_ACT_OVT_WORK", "TASK_ACT_START", "TASK_ACT_WORK", "TASK_BUDGET_COST", "TASK_BUDGET_WORK", "TASK_CONSTRAINT_DATE",
			"TASK_COST", "TASK_DEADLINE", "TASK_FIXED_COST", "TASK_IGNORES_RES_CAL", "TASK_IS_EXTERNAL", "TASK_IS_MARKED", "TASK_IS_MILESTONE", "TASK_IS_ROLLED_UP", "TASK_IS_SUMMARY", "TASK_OVT_COST",
			"TASK_OVT_WORK", "TASK_PCT_COMP", "TASK_PCT_WORK_COMP", "TASK_PHY_PCT_COMP", "TASK_REG_WORK", "TASK_REM_COST", "TASK_REM_OVT_COST", "TASK_REM_OVT_WORK", "TASK_REM_WORK", "TASK_RESUME_DATE",
			"TASK_STOP_DATE", "TASK_TYPE", "TASK_WORK", "TASK_EARLY_FINISH", "TASK_EARLY_START", "TASK_FINISH_SLACK", "TASK_FREE_SLACK", "TASK_IS_CRITICAL", "TASK_IS_OVERALLOCATED", "TASK_LATE_FINISH",
			"TASK_LATE_START", "TASK_LEVELING_DELAY", "TASK_PRELEVELED_FINISH", "TASK_PRELEVELED_START", "TASK_START_SLACK", "TASK_TOTAL_SLACK"
		});

		public static Change GetDefaultValuesForTask(IPlatformContext ctx, TextConverter converter)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected O, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Expected O, but got Unknown
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Expected O, but got Unknown
			Change val = new Change();
			val.ChangeNumber = 0;
			Change val2 = val;
			foreach (string taskFieldsWithTypeDefaultValue in TaskFieldsWithTypeDefaultValues)
			{
				ConversionType? fieldConversionType = ctx.GetFieldConversionType(taskFieldsWithTypeDefaultValue, ViewConstants.ViewType.PROJECT);
				val2.Updates.Add((Update)new PropUpdate((object)null, taskFieldsWithTypeDefaultValue, new Prop(true, false, DefaultValues[TextConverter.GetSystemType(fieldConversionType.Value)], (string)null)));
			}
			foreach (string key in TaskFieldsWithCustomDefaultValues.Keys)
			{
				if (TaskFieldsWithTypeDefaultValues.Contains(key))
				{
					throw new InvalidOperationException("Invalid static data");
				}
				val2.Updates.Add((Update)new PropUpdate((object)null, key, new Prop(true, false, TaskFieldsWithCustomDefaultValues[key], (string)null)));
			}
			NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(ctx, ViewConstants.ViewType.PROJECT, converter, timeStampFieldsInLocalTime: true);
			normalizedGridChangeList.Populate((IEnumerable<Change>)(object)new Change[1] { val2 });
			return normalizedGridChangeList.First();
		}
	}

	public class LocalCustomFieldDefinitionRetriever
	{
		private Dictionary<Guid, CustomFieldDefinition> m_cfCache = new Dictionary<Guid, CustomFieldDefinition>();

		private IPlatformContext m_context;

		private Guid m_projectUid;

		public LocalCustomFieldDefinitionRetriever(IPlatformContext context, Guid projectUid)
		{
			m_projectUid = projectUid;
			m_context = context;
		}

		public CustomFieldDefinition GetDefinition(Guid cfUid)
		{
			if (cfUid != Guid.Empty && CustomFields.IsLocalCustomField(cfUid))
			{
				if (m_cfCache.ContainsKey(cfUid))
				{
					return m_cfCache[cfUid];
				}
				CustomFieldDefinitionCollection customFieldDefinitionCollection = new CustomFieldUtility(m_context, DataStoreEnum.WorkingStore).LoadCustomFieldDefinitionsForProjects(new Guid[1] { m_projectUid }, new Guid[1] { cfUid });
				CustomFieldDefinition customFieldDefinition = customFieldDefinitionCollection.GetLocalCFDefinition(m_projectUid, cfUid);
				if (customFieldDefinition == null)
				{
					customFieldDefinition = new CustomFieldDefinition(new DefaultLocalCustomFieldDefinition(cfUid), null);
				}
				return m_cfCache[cfUid] = customFieldDefinition;
			}
			return null;
		}
	}

	public const int MaxLwpTaskCount = 100;

	private const string PROJ_WSS_LIST_NAME = "PROJ_WSS_LIST_NAME";

	private const string PROJ_WSS_LIST_GUID = "PROJ_WSS_LIST_GUID";

	private const string PROJ_LAST_CHANGE_TOKEN = "PROJ_LAST_CHANGE_TOKEN";

	private const string PROJ_HAS_MPP_IN_DOCLIB = "PROJ_HAS_MPP_IN_DOCLIB";

	internal const string PWAMODE_BYPASS_VALIDATION = "PWAMODE_BYPASS_VALIDATION";

	internal const string OVERRIDE_EDITLINK = "OVERRIDE_EDITLINK";

	private const string IndicatorColumnName = "Indicators";

	public const int DefaultMaxItemsCount = 1000;

	public const string SecurityAccessDeniedFmt = "ResId: {0} does not have permission {1} ";

	internal const string projectSummaryCustomFieldsView = "MSP_PROJECT_SUMMARY_CUSTOM_FIELDS_VIEW";

	internal const string projectSummaryCustomFieldsViewNoLock = "MSP_PROJECT_SUMMARY_CUSTOM_FIELDS_VIEW_#NOLOCK";

	private const string CurrentDate = "CUR_DATE";

	private const string ReadLockTimeout = "READ_LOCK_TIMEOUT";

	private const string WriteLockTimeout = "WRITE_LOCK_TIMEOUT";

	internal const string READLASTPDPSTATUS_DATASET = "ProjectStatusDataSet";

	internal const string READLASTPDPSTATUS_TABLENAMESPACE = "Microsoft.Office.Project.Server";

	internal const string READLASTPDPSTATUS_AMOUNTOFWORK = "AmountOfWorkTable";

	internal const string READLASTPDPSTATUS_AMOUNTOFWORK_CANCELED = "Canceled";

	internal const string READLASTPDPSTATUS_AMOUNTOFWORK_REMAINING = "Remaining";

	internal const string READLASTPDPSTATUS_PROJECTSTATUS = "ProjectStatusTable";

	internal const string READLASTPDPSTATUS_PROJECTSTATUS_OPERATION = "Operation";

	internal const string READLASTPDPSTATUS_PROJECTSTATUS_PDP_UID = "PDPUid";

	private string pwaAssemblyFullName;

	private string listUpdaterClassFullName;

	private readonly Lazy<Security> _securityWorkerObject;

	internal bool _validateRequiredFields;

	private static FormatterConverter _formatterConverter = new FormatterConverter();

	private static Guid[] _readprojectCategoryPermissions = new Guid[3]
	{
		PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter,
		PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter,
		PSSecurityCategoryPermission.OpenProject
	};

	internal static string MainTable = "MainTable";

	internal static string DependencyTable = "Dependency";

	internal static string HierarchyTable = "HierarchyTable";

	private static readonly HashSet<string> _fieldsToAlwaysSerialize = new HashSet<string>(new string[7] { "TASK_PARENT_UID", "TASK_OPTINDX", "TASK_IS_SUMMARY", "TASK_IS_MILESTONE", "TASK_IS_CRITICAL", "PREDS", "SUCCESSORS" });

	private Guid activeMonitorProjectGuid = new Guid("79F82735-71EB-455C-8480-1B8A6B56006C");

	private string activeMonitorProjectName = "Active Monitoring Project - 79F82735-71EB-455C-8480-1B8A6B56006C";

	private Guid activeMonitorTaskGuid = new Guid("8FB00684-110B-4DE7-9068-47E3CE3B2B8B");

	private string activeMonitorTaskName = "Active Monitoring Task - 8FB00684-110B-4DE7-9068-47E3CE3B2B8B";

	public IPlatformContext Context => _context;

	internal static IEnumerable<Guid> ReadProjectCategoryPermissions => _readprojectCategoryPermissions;

	public Project(IPlatformContext context)
		: base(context)
	{
		_validateRequiredFields = true;
		Func<Security> valueFactory = () => new Security(_context);
		_securityWorkerObject = new Lazy<Security>(valueFactory);
		pwaAssemblyFullName = GetType().Assembly.FullName.Replace("Microsoft.Office.Project.Server", "Microsoft.Office.Project.Server.PWA").Replace(" ", "");
		if (!pwaAssemblyFullName.Contains("PWA"))
		{
			_context.Error.AddGeneralErrorTag(2434122u, ULSCat.msoulscat_PS_ProjectReporting, "Project", PSErrorID.GeneralInvalidObject);
		}
		listUpdaterClassFullName = "Microsoft.Office.Project.PWA.WSSEventReceivers.PSDBUpdater";
	}

	public Security GetSecurityWorkerObject()
	{
		return _securityWorkerObject.Value;
	}

	internal bool IsDataStoreValid(DataStoreEnum dataStore)
	{
		if (dataStore != DataStoreEnum.PublishedStore && dataStore != DataStoreEnum.WorkingStore)
		{
			_context.Error.AddGeneralErrorTag(913059939u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralInvalidDataStore);
			return false;
		}
		return true;
	}

	private DAL.StoreDal GetDataStore(DataStoreEnum dataStore)
	{
		DAL.StoreDal result = null;
		if (dataStore == DataStoreEnum.PublishedStore)
		{
			result = _context.Dal.Operational;
		}
		if (dataStore == DataStoreEnum.WorkingStore)
		{
			result = _context.Dal.Working;
		}
		return result;
	}

	private ProjectDal GetProjectDataStore(DataStoreEnum dataStore)
	{
		ProjectDal result = null;
		if (dataStore == DataStoreEnum.PublishedStore)
		{
			result = _context.Dal.Operational.Project;
		}
		if (dataStore == DataStoreEnum.WorkingStore)
		{
			result = _context.Dal.Working.Project;
		}
		return result;
	}

	internal bool ValidateSession(Guid projectUid, Guid sessionUid)
	{
		Guid sessionID = Guid.Empty;
		string sessionDescription = "";
		if (projectUid == Guid.Empty)
		{
			return true;
		}
		int count = _context.Error.Count;
		ProjectMain.VerifyProjectCheckedOut(_context, _context.ResId, projectUid, DataStoreEnum.WorkingStore);
		if (count != _context.Error.Count)
		{
			if (_context.Error.HasGeneralError(PSErrorID.ProjectDoesNotExist.ToString()))
			{
				_context.Error.ClearAllGeneralErrors();
				_context.Error.AddGeneralErrorTag(913059940u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNotFound);
			}
			return false;
		}
		_context.Dal.Working.Project.GetSessionInfo(projectUid, ref sessionID, ref sessionDescription);
		if (sessionUid == Guid.Empty || sessionUid != sessionID)
		{
			_context.Error.AddGeneralErrorTag(913059941u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSessionInvalid);
			return false;
		}
		return true;
	}

	internal static bool VerifyRowState(ProjectDataSet dataset, int flags)
	{
		flags = ~flags;
		for (int i = 0; i < dataset.Tables.Count; i++)
		{
			for (int j = 0; j < dataset.Tables[i].Rows.Count; j++)
			{
				DataTable dataTable = dataset.Tables[i];
				if (!(dataTable is ProjectDataSet.ProjectCustomFieldsDataTable) && !(dataTable is ProjectDataSet.TaskCustomFieldsDataTable) && !(dataTable is ProjectDataSet.ProjectResourceCustomFieldsDataTable) && !(dataTable is ProjectDataSet.AssignmentCustomFieldsDataTable) && ((uint)dataTable.Rows[j].RowState & (uint)flags) != 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal bool IsValidData(Guid projectUid, ProjectDataSet dataset, bool isNew)
	{
		if (!ProjectMain.HasData(_context, dataset))
		{
			return false;
		}
		int num = _context.Dal.Operational.Admin.GetMaxSSPBatchSize();
		if (num < 0)
		{
			num = 1000;
		}
		int num2 = 0;
		foreach (DataTable table in dataset.Tables)
		{
			if (!table.TableName.Contains("CustomFields"))
			{
				num2 += table.Rows.Count;
			}
		}
		if (num2 > num)
		{
			_context.Error.AddGeneralErrorTag(929524583u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectExceededItemsLimit, num2);
			return false;
		}
		ProjectValidate projectValidate = new ProjectValidate(_context);
		projectValidate.ValidateData(projectUid, dataset, isNew, validateCustomFields: true, _validateRequiredFields);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		if (!isNew)
		{
			Guid projectSummaryTask = Guid.Empty;
			_context.Dal.Working.Project.GetProjectSummaryTask(projectUid, ref projectSummaryTask);
			if (projectSummaryTask != Guid.Empty)
			{
				ProjectDataSet.TaskRow taskRow = dataset.Task.FindByTASK_UIDPROJ_UID(projectSummaryTask, projectUid);
				if (taskRow != null)
				{
					foreach (DataColumn column in taskRow.Table.Columns)
					{
						if (!taskRow.IsNull(column.Ordinal) && column.ColumnName != "TASK_UID" && column.ColumnName != "PROJ_UID" && column.ColumnName != "TASK_LOCKDOWN_BY_MANAGER")
						{
							_context.Error.AddRowErrorTag(913059942u, ULSCat.msoulscat_PS_ProjectOperations, taskRow, PSErrorID.TaskCannotModifyProjectSummary);
							return false;
						}
					}
				}
			}
		}
		return true;
	}

	internal bool HelperCreateProjectAndCheckOut(Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool bypassValidation, bool bypassOwnerValidation, out Guid projectUid, out string projectName)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HelperCreateProjectAndCheckOut");
		try
		{
			projectUid = ProjectMain.GetProjectUid(dataset);
			projectName = ProjectMain.GetProjectName(dataset, projectUid);
			if (projectUid == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(913733474u, ULSCat.msoulscat_PS_ProjectOperations, "PROJ_UID", PSErrorID.ProjectIDInvalid);
				return false;
			}
			if (VerifyRowState(dataset, 4))
			{
				_context.Error.AddGeneralErrorTag(913733475u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralOnlyInsertsAllowed);
				return false;
			}
			if (!bypassValidation && (!IsValidData(projectUid, dataset, isNew: true) || validateOnly))
			{
				return false;
			}
			if (_context.Dal.Operational.Project.CheckProjectHasOwners(projectUid) || _context.Dal.Working.Project.CheckProjectExists(projectUid))
			{
				_context.Error.AddGeneralErrorTag(926363755u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectAlreadyExists);
				return false;
			}
			ProjectDataSet projectDataSet = new ProjectDataSet();
			projectDataSet.Project.ImportRow(dataset.Project[0]);
			projectDataSet.AcceptChanges();
			projectDataSet.Project[0].SetAdded();
			for (int i = 0; i < dataset.Project.Rows.Count; i++)
			{
				dataset.Project.Rows[i].Delete();
			}
			dataset.Project.AcceptChanges();
			_context.Dal.Operational.Project.CreateOrUpdateProjectOwnerForSecurity(projectUid, _context.ResId);
			ProjectMain.SSPCalcMode sSPCalcMode;
			if (!Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS))
			{
				sSPCalcMode = ProjectMain.SSPCalcMode.FullCalc;
				if (ProjectMain.HasData(_context, dataset) && ProjectMain.ValidGuid(_context, projectUid))
				{
					sSPCalcMode &= ~ProjectMain.SSPCalcMode.CustomFieldFormula;
				}
			}
			else
			{
				sSPCalcMode = ProjectMain.SSPCalcMode.CustomFieldFormula;
				if (dataset.ProjectCustomFields != null && dataset.ProjectCustomFields.Rows.Count > 0)
				{
					foreach (DataRow row in dataset.ProjectCustomFields.Rows)
					{
						projectDataSet.ProjectCustomFields.ImportRow(row);
					}
					projectDataSet.ProjectCustomFields.AcceptChanges();
					foreach (DataRow projectCustomField in projectDataSet.ProjectCustomFields)
					{
						projectCustomField.SetAdded();
					}
					for (int j = 0; j < dataset.ProjectCustomFields.Rows.Count; j++)
					{
						dataset.ProjectCustomFields.Rows[j].Delete();
					}
					dataset.ProjectCustomFields.AcceptChanges();
				}
			}
			using (ProjectMain projectMain = new ProjectMain(_context))
			{
				if (!projectMain.HandleProject(projectDataSet, projectUid, sSPCalcMode, _context.ResId, _context.UserName, isNew: true, addColumns: true, ProjectMain.ProjectLocks.CreateStub, !bypassValidation, fCheckProtectedActuals: true, fAllowAddEntRes: false, fOptIndexRecalced: false, Guid.Empty, Guid.Empty) && !_context.Dal.Working.Project.CheckProjectExists(projectUid))
				{
					_context.Dal.Operational.Security.RemoveProjectFromOwnersTable(projectUid);
				}
			}
			if (_context.Error.HasErrors)
			{
				return false;
			}
			CheckOutProject(projectUid, sessionUid, sessionDescription, bypassOwnerValidation, ignoreDocLibMpps: false, ignoreExistence: false, Microsoft.Office.Project.Server.Library.Project.ProjectType.Void);
			if (_context.Error.HasErrors)
			{
				return false;
			}
			return true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected bool HasPermission(Guid projectUid, params Guid[] permissions)
	{
		return HasPermission(projectUid, fErrorOnNoPermissions: true, permissions);
	}

	private bool HasPermission(Guid projectUid, bool fErrorOnNoPermissions, params Guid[] permissions)
	{
		if (projectUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(913733476u, ULSCat.msoulscat_PS_ProjectOperations, "PROJ_UID", PSErrorID.ProjectIDInvalid);
			return false;
		}
		bool flag = false;
		if (permissions != null && permissions.Length > 0)
		{
			flag = _context.Security.AccessCheckProjectAnyOf(permissions, projectUid);
			if (!flag && fErrorOnNoPermissions)
			{
				_context.Error.AddGeneralErrorTag(913059945u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied, permissions[0]);
			}
		}
		return flag;
	}

	public bool CheckOutProjectWithResult(Guid projectUid, Guid sessionUid, string sessionDescription)
	{
		bool result = true;
		CheckOutProject(projectUid, sessionUid, sessionDescription);
		if (_context.Error.HasErrors)
		{
			result = false;
			if (_context.Error.Count == 1)
			{
				if (_context.Error.LastError == PSErrorID.CICOAlreadyCheckedOutInSameSession)
				{
					result = true;
					_context.Error.ClearAllErrors();
				}
				if (_context.Error.LastError == PSErrorID.CICOCheckedOutInOtherSession || _context.Error.LastError == PSErrorID.CICOCheckedOutToOtherUser)
				{
					_context.Error.ClearAllErrors();
				}
			}
		}
		return result;
	}

	public void CheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription)
	{
		CheckOutProject(projectUid, sessionUid, sessionDescription, bypassOwnerValidation: false, ignoreDocLibMpps: false, ignoreExistence: false, Microsoft.Office.Project.Server.Library.Project.ProjectType.Void);
	}

	public void CheckOutProject2(Guid projectUid, Guid sessionUid, string sessionDescription, bool ignoreDocLibMpps)
	{
		CheckOutProject(projectUid, sessionUid, sessionDescription, bypassOwnerValidation: false, ignoreDocLibMpps, ignoreExistence: false, Microsoft.Office.Project.Server.Library.Project.ProjectType.Void);
	}

	internal void CheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription, bool bypassOwnerValidation, bool ignoreDocLibMpps, bool ignoreExistence, Microsoft.Office.Project.Server.Library.Project.ProjectType projectType)
	{
		if (!ignoreExistence && !_context.Dal.Operational.Project.CheckProjectHasOwners(projectUid))
		{
			_context.Error.AddGeneralErrorTag(959787875u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projectUid);
			return;
		}
		if (projectType == Microsoft.Office.Project.Server.Library.Project.ProjectType.Void)
		{
			projectType = (Microsoft.Office.Project.Server.Library.Project.ProjectType)_context.Dal.Working.Project.GetProjectType(projectUid);
		}
		if (projectType == Microsoft.Office.Project.Server.Library.Project.ProjectType.Template)
		{
			if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.SaveProjectTemplate))
			{
				_context.Error.AddGeneralErrorTag(959787876u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
				_context.Error.AddGeneralErrorTag(959787877u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectCheckoutFailed);
				return;
			}
		}
		else
		{
			if (!bypassOwnerValidation && !HasPermission(projectUid, PSSecurityCategoryPermission.SaveProject, PSSecurityCategoryPermission.EditProjectProperties, PSSecurityCategoryPermission.BuildTeamOnProject))
			{
				_context.Error.AddGeneralErrorTag(959787878u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralCategoryPermissionDenied);
				return;
			}
			if (!ignoreDocLibMpps && HasMppInDocLib(projectUid))
			{
				_context.Error.AddGeneralErrorTag(1445916u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.CICOCannotCheckOutVisibilityModeProjectWithMppInDocLib);
				return;
			}
		}
		ProjectMain.CheckoutProject(_context, _context.ResId, projectUid, sessionUid, sessionDescription, DataStoreEnum.WorkingStore);
	}

	public void QueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription)
	{
		bool flag = false;
		bool flag2 = false;
		if (projectUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(913059946u, ULSCat.msoulscat_PS_ProjectOperations, "PROJ_UID", PSErrorID.ProjectIDInvalid);
			return;
		}
		if (jobUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(926363756u, ULSCat.msoulscat_PS_ProjectOperations, "Queue", PSErrorID.GeneralQueueInvalidJobUID);
			return;
		}
		if (!ProjectMain.VerifyProjectCheckedOut(_context, null, projectUid, DataStoreEnum.WorkingStore, addErr: true))
		{
			if (_context.Error.HasGeneralError(PSErrorID.CICONotCheckedOut.ToString()))
			{
				_context.Error.ClearAllErrors();
			}
			return;
		}
		if (force)
		{
			flag = new Security(_context).CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageCheckIns);
			if (!flag)
			{
				DataSet dataSet = _context.Dal.Working.Security.ReadProjectOwner(projectUid);
				if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0 && (Guid)dataSet.Tables[0].Rows[0]["RES_UID"] == _context.ResId)
				{
					flag = true;
				}
				if (!flag)
				{
					int count = _context.Error.Count;
					ProjectMain.VerifyProjectCheckedOut(_context, _context.ResId, projectUid, DataStoreEnum.WorkingStore);
					if (count != _context.Error.Count)
					{
						_context.Error.ClearAllGeneralErrors();
						_context.Error.AddGeneralErrorTag(913059947u, ULSCat.msoulscat_PS_ProjectOperations, "SECURITY", PSErrorID.GeneralSecurityAccessDenied, $"User {_context.ResId} does not have permission to check in project {projectUid}");
						return;
					}
					flag2 = true;
				}
			}
		}
		else
		{
			DataSet dataSet2 = _context.Dal.Working.Security.ReadProjectOwner(projectUid);
			if (dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0 && (Guid)dataSet2.Tables[0].Rows[0]["RES_UID"] == _context.ResId)
			{
				flag = true;
			}
			if (!flag)
			{
				int count2 = _context.Error.Count;
				ProjectMain.VerifyProjectCheckedOut(_context, _context.ResId, projectUid, DataStoreEnum.WorkingStore);
				if (count2 != _context.Error.Count)
				{
					_context.Error.ClearAllGeneralErrors();
					_context.Error.AddGeneralErrorTag(913059948u, ULSCat.msoulscat_PS_ProjectOperations, "SECURITY", PSErrorID.GeneralSecurityAccessDenied, $"User {_context.ResId} does not have permission to check in project {projectUid}");
					return;
				}
			}
		}
		if (flag || flag2 || ValidateSession(projectUid, sessionUid))
		{
			CheckinAProject(jobUid, projectUid, sessionUid, force, skipStatusingUpdates: false);
		}
	}

	private bool AnalyzeEnterpriseProjectType(ProjectDataSet dataset, out Guid projectTemplateUid, WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow = null)
	{
		projectTemplateUid = Guid.Empty;
		if (projectTypeRow == null)
		{
			projectTypeRow = ((dataset.Project.ENTERPRISE_PROJECT_TYPE_UIDColumn != null && !dataset.Project[0].IsENTERPRISE_PROJECT_TYPE_UIDNull()) ? GetWorkflowTypeForProjectType(dataset.Project[0].ENTERPRISE_PROJECT_TYPE_UID) : GetDefaultEPT(_context));
		}
		if (projectTypeRow == null)
		{
			_context.Error.SendTraceTag(896742201u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "There is no default enterprise project type");
			return false;
		}
		if (projectTypeRow.IsENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull())
		{
			return false;
		}
		projectTemplateUid = projectTypeRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID;
		return true;
	}

	internal static WorkflowDataSet.EnterpriseProjectTypeRow GetDefaultEPT(IPlatformContext context)
	{
		Workflow workflow = new Workflow(context);
		WorkflowDataSet workflowDataSet = workflow.ReadEnterpriseProjectTypeList();
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow item in workflowDataSet.EnterpriseProjectType)
		{
			if (item.IS_DEFAULT_PROJECT_TYPE)
			{
				return item;
			}
		}
		return null;
	}

	private bool ValidateProjectDataSetForEnterpriseData(ProjectDataSet dataset)
	{
		bool flag = false;
		if (dataset.Task.Count > 0)
		{
			_context.Error.SendTraceTag(1633760368u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, " ProjectDataSet.Task table is not empty");
			flag = true;
		}
		if (dataset.TaskCustomFields.Count > 0)
		{
			_context.Error.SendTraceTag(1633760369u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, " ProjectDataSet.TaskCustomFields table is not empty");
			flag = true;
		}
		if (dataset.ProjectResource.Count > 0)
		{
			_context.Error.SendTraceTag(1633760370u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, " ProjectDataSet.ProjectResource table is not empty");
			flag = true;
		}
		if (dataset.ProjectResourceCustomFields.Count > 0)
		{
			_context.Error.SendTraceTag(1633760371u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, " ProjectDataSet.ProjectResourceCustomFields table is not empty");
			flag = true;
		}
		if (dataset.Assignment.Count > 0)
		{
			_context.Error.SendTraceTag(1633760372u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, " ProjectDataSet.Assignment table is not empty");
			flag = true;
		}
		if (dataset.AssignmentCustomFields.Count > 0)
		{
			_context.Error.SendTraceTag(1633760373u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, " ProjectDataSet.AssignmentCustomFields table is not empty");
			flag = true;
		}
		if (dataset.Dependency.Count > 0)
		{
			_context.Error.SendTraceTag(1647471157u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, " ProjectDataSet.Dependency table is not empty");
			flag = true;
		}
		if (flag)
		{
			_context.Error.AddGeneralErrorTag(896743022u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.EnterpriseProjectTypeInvalidData);
			return false;
		}
		if (dataset.Project.Count == 0)
		{
			throw new ArgumentException("Project row required");
		}
		ProjectDataSet.ProjectRow projectRow = dataset.Project[0];
		foreach (DataColumn column in dataset.Project.Columns)
		{
			if (!(column.ColumnName == "PROJ_UID") && !(column.ColumnName == "PROJ_NAME") && !(column.ColumnName == "WPROJ_DESCRIPTION") && !(column.ColumnName == "PROJ_INFO_START_DATE") && !(column.ColumnName == "ProjectOwnerID") && !(column.ColumnName == "ENTERPRISE_PROJECT_TYPE_UID") && !(column.ColumnName == "PROJ_TYPE") && !(column.ColumnName == "PROJ_OPT_CURRENCY_CODE") && !(column.ColumnName == "PROJ_OPT_CURRENCY_SYMBOL") && !(column.ColumnName == "PROJ_OPT_CURRENCY_DIGITS") && !(column.ColumnName == "PROJ_OPT_CURRENCY_POSITION") && !(column.ColumnName == "IDEA_WEB_UID") && !(column.ColumnName == "IDEA_LIST_UID") && !(column.ColumnName == "IDEA_ITEM_ID") && !(column.ColumnName == "PROJ_UTILIZATION_TYPE") && !projectRow.IsNull(column))
			{
				_context.Error.AddGeneralErrorTag(896743023u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.EnterpriseProjectTypeInvalidData);
				return false;
			}
		}
		return true;
	}

	private ProjectDataSet CreateDataSetFromTemplate(Guid projectPlanTemplateUid, string projectName, bool checkPermissions)
	{
		using ProjectMain project = new ProjectMain(_context);
		ProjectTemplate projectTemplate = new ProjectTemplate(project);
		ProjectDataSet projectDataSet = projectTemplate.CreateProjectFromTemplate(projectPlanTemplateUid, projectName, checkPermissions);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		if (projectDataSet == null || projectDataSet.Project.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(930112306u, ULSCat.msoulscat_PS_ProjectOperations, "CreateProjectFromTemplate", PSErrorID.ProjectTemplateNotFound);
			return null;
		}
		return projectDataSet;
	}

	private void MergeDataSets(ref ProjectDataSet dataset, ProjectDataSet datasetFromTemplate)
	{
		Guid pROJ_UID = dataset.Project[0].PROJ_UID;
		datasetFromTemplate.Project[0].PROJ_UID = pROJ_UID;
		if (!dataset.Project[0].IsWPROJ_DESCRIPTIONNull())
		{
			datasetFromTemplate.Project[0].WPROJ_DESCRIPTION = dataset.Project[0].WPROJ_DESCRIPTION;
		}
		datasetFromTemplate.Project[0].ProjectOwnerID = (dataset.Project[0].IsProjectOwnerIDNull() ? _context.ResId : dataset.Project[0].ProjectOwnerID);
		foreach (DataTable table in datasetFromTemplate.Tables)
		{
			if (!table.Columns.Contains("PROJ_UID"))
			{
				continue;
			}
			foreach (DataRow row in table.Rows)
			{
				row["PROJ_UID"] = pROJ_UID;
			}
		}
		Dictionary<Guid, List<ProjectDataSet.ProjectCustomFieldsRow>> dictionary = new Dictionary<Guid, List<ProjectDataSet.ProjectCustomFieldsRow>>(dataset.ProjectCustomFields.Count);
		foreach (ProjectDataSet.ProjectCustomFieldsRow projectCustomField in dataset.ProjectCustomFields)
		{
			if (dictionary.TryGetValue(projectCustomField.MD_PROP_UID, out var value))
			{
				value.Add(projectCustomField);
				continue;
			}
			value = new List<ProjectDataSet.ProjectCustomFieldsRow>();
			value.Add(projectCustomField);
			dictionary.Add(projectCustomField.MD_PROP_UID, value);
		}
		for (int num = datasetFromTemplate.ProjectCustomFields.Count - 1; num >= 0; num--)
		{
			if (dictionary.ContainsKey(datasetFromTemplate.ProjectCustomFields[num].MD_PROP_UID))
			{
				datasetFromTemplate.ProjectCustomFields[num].Delete();
			}
		}
		foreach (KeyValuePair<Guid, List<ProjectDataSet.ProjectCustomFieldsRow>> item in dictionary)
		{
			List<ProjectDataSet.ProjectCustomFieldsRow> value2 = item.Value;
			for (int i = 0; i < value2.Count; i++)
			{
				datasetFromTemplate.ProjectCustomFields.ImportRow(value2[i]);
			}
		}
		dataset = datasetFromTemplate;
	}

	private T SuppressRequiredCustomFieldValidation<T>(Func<T> action)
	{
		bool validateRequiredFields = _validateRequiredFields;
		_validateRequiredFields = false;
		try
		{
			return action();
		}
		finally
		{
			_validateRequiredFields = validateRequiredFields;
		}
	}

	public void QueueCreateProject_WithoutRequiredCF(Guid jobUid, ProjectDataSet dataset, bool validateOnly)
	{
		SuppressRequiredCustomFieldValidation(delegate
		{
			QueueCreateProject(jobUid, dataset, validateOnly);
			return 0;
		});
	}

	public void QueueCreateProjectAndCheckOut_WithoutRequiredCF(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly)
	{
		SuppressRequiredCustomFieldValidation(delegate
		{
			QueueCreateProjectAndCheckOut(jobUid, sessionUid, sessionDescription, dataset, validateOnly);
			return 0;
		});
	}

	public int QueueCreateProjectAndCheckOut2_WithoutRequiredCF(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject)
	{
		return SuppressRequiredCustomFieldValidation(() => QueueCreateProject(jobUid, dataset, validateOnly, publishProject, bypassOwnerValidation: true, keepCheckedOut: true, sessionUid, sessionDescription));
	}

	public void QueueUpdateProject_WithoutRequiredCF(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		SuppressRequiredCustomFieldValidation(delegate
		{
			QueueUpdateProject(jobUid, sessionUid, dataset, validateOnly);
			return 0;
		});
	}

	public void QueueUpdateProject2_WithoutRequiredCF(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		SuppressRequiredCustomFieldValidation(delegate
		{
			QueueUpdateProject2(jobUid, sessionUid, dataset, validateOnly);
			return 0;
		});
	}

	public void QueueCreateProject(Guid jobUid, ProjectDataSet dataset, bool validateOnly)
	{
		QueueCreateProject(jobUid, dataset, validateOnly, publishProject: false, bypassOwnerValidation: false, keepCheckedOut: false, Guid.Empty, string.Empty);
	}

	public void QueueCreateProjectAndCheckOut(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly)
	{
		bool publishProject = false;
		AnalyticParameters[] analyticValues = new AnalyticParameters[2]
		{
			new AnalyticParameters("ProjUID", dataset.Project[0].PROJ_UID.ToInvariantString()),
			new AnalyticParameters("JobUID", jobUid.ToInvariantString())
		};
		_context.Error.SendAnalyticsTag(4060120u, ULSTraceLevel.Medium, "Creating a Project from PSI-QueueCreateProjectAndCheckout (through CSOM).", analyticValues);
		QueueCreateProject(jobUid, dataset, validateOnly, publishProject, bypassOwnerValidation: false, keepCheckedOut: true, sessionUid, sessionDescription);
	}

	public int QueueCreateProjectAndCheckOut2(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject)
	{
		return QueueCreateProject(jobUid, dataset, validateOnly, publishProject, bypassOwnerValidation: true, keepCheckedOut: true, sessionUid, sessionDescription);
	}

	private int QueueCreateProject(Guid jobUid, ProjectDataSet dataset, bool validateOnly, bool publishProject, bool bypassOwnerValidation, bool keepCheckedOut, Guid sessionUid, string sessionDescription)
	{
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected O, but got Unknown
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected O, but got Unknown
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Expected O, but got Unknown
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Expected O, but got Unknown
		dataset = (ProjectDataSet)dataset.Copy();
		int result = 0;
		try
		{
			if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.NewProject))
			{
				_context.Error.AddGeneralErrorTag(929524587u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied, $"ResId: {_context.ResId} does not have permission {PSSecurityGlobalPermission.NewProject} ");
				return result;
			}
			Guid jobUid2 = PSUtility.NewSequentialUid();
			Guid jobUid3 = PSUtility.NewSequentialUid();
			Guid jobUID = PSUtility.NewSequentialUid();
			if (publishProject)
			{
				jobUid3 = jobUid;
			}
			else if (!keepCheckedOut)
			{
				jobUID = jobUid;
			}
			else
			{
				jobUid2 = jobUid;
			}
			FixupProjectType(dataset);
			if (sessionUid == Guid.Empty)
			{
				sessionUid = PSUtility.NewSequentialUid();
			}
			if (string.IsNullOrEmpty(sessionDescription))
			{
				sessionDescription = "QueueCreateProject";
			}
			int num = 0;
			Guid guid = Guid.Empty;
			bool flag = true;
			ProjectDataSet.ProjectRow projectRow = ((dataset != null && dataset.Project != null && dataset.Project.Count > 0) ? dataset.Project[0] : null);
			if (projectRow != null)
			{
				if (!projectRow.IsPROJ_TYPENull() && projectRow.PROJ_TYPE != -1)
				{
					num = projectRow.PROJ_TYPE;
				}
				if (dataset.Project.ENTERPRISE_PROJECT_TYPE_UIDColumn != null && !projectRow.IsENTERPRISE_PROJECT_TYPE_UIDNull())
				{
					guid = dataset.Project[0].ENTERPRISE_PROJECT_TYPE_UID;
				}
				if (dataset.Project.PROJ_IS_TASK_LISTColumn != null && projectRow.Field<bool?>("PROJ_IS_TASK_LIST") == true)
				{
					flag = false;
				}
			}
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = null;
			SPMonitoredScope val = new SPMonitoredScope("Determining project EPT");
			try
			{
				if (guid == Guid.Empty)
				{
					enterpriseProjectTypeRow = GetDefaultEPT(_context);
					guid = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID;
					dataset.Project.ENTERPRISE_PROJECT_TYPE_UIDColumn.ReadOnly = false;
					projectRow.ENTERPRISE_PROJECT_TYPE_UID = guid;
				}
				else
				{
					enterpriseProjectTypeRow = GetWorkflowTypeForProjectType(guid);
				}
				if (enterpriseProjectTypeRow != null)
				{
					if (flag)
					{
						flag = enterpriseProjectTypeRow.IS_MANAGED_PROJECT;
					}
					else if (!enterpriseProjectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull())
					{
						_context.AddGeneralErrorTag(2434639u, ULSCat.msoulscat_PS_ProjectOperations, "QueueCreateProject", PSErrorID.WorkflowCannotStartWorkflow);
						return result;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			bool flag2 = false;
			ProjectDataSet projectDataSet = null;
			Guid projectTemplateUid = Guid.Empty;
			ProjectDataSet projectDataSet2 = null;
			Guid projectUid = Guid.Empty;
			SPMonitoredScope val2 = new SPMonitoredScope("Reading project template information");
			try
			{
				if (num == 0)
				{
					flag2 = AnalyzeEnterpriseProjectType(dataset, out projectTemplateUid, enterpriseProjectTypeRow);
					if (flag2)
					{
						projectDataSet2 = new ProjectDataSet();
						projectDataSet2.Project.ImportRow(dataset.Project[0]);
						if (!projectDataSet2.Project[0].IsPROJ_INFO_START_DATENull())
						{
							projectDataSet2.Project[0].PROJ_INFO_START_DATE = DateTime.MinValue;
							projectDataSet2.AcceptChanges();
							projectDataSet2.Project[0].PROJ_INFO_START_DATE = dataset.Project[0].PROJ_INFO_START_DATE;
						}
						else
						{
							projectDataSet2.AcceptChanges();
							projectDataSet2.Project[0].PROJ_INFO_START_DATE = PlatformContextUtility.GetTodaysDate(_context);
						}
						projectUid = ProjectMain.GetProjectUid(dataset);
						if (!IsValidData(dataset.Project[0].PROJ_UID, dataset, isNew: true))
						{
							return 0;
						}
						if (!ValidateProjectDataSetForEnterpriseData(dataset))
						{
							return 0;
						}
						projectDataSet = ((!KillSwitch.SkipOpenProjectTemplatePermissionCheckKillSwitch_IsActivated) ? CreateDataSetFromTemplate(projectTemplateUid, dataset.Project.FindByPROJ_UID(projectUid).PROJ_NAME, checkPermissions: false) : CreateDataSetFromTemplate(projectTemplateUid, dataset.Project.FindByPROJ_UID(projectUid).PROJ_NAME, !bypassOwnerValidation));
						if (projectDataSet == null)
						{
							return 0;
						}
						MergeDataSets(ref dataset, projectDataSet);
						if (dataset.Project.Columns.Contains("PROJ_WRITE_LOCK_DATE"))
						{
							dataset.Project.Columns.Remove("PROJ_WRITE_LOCK_DATE");
						}
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (IsProjectIdentifierAvailable(_context, dataset))
			{
				SPMonitoredScope val3 = new SPMonitoredScope("Generating Project Id from EPT");
				try
				{
					dataset.Project[0].PROJ_IDENTIFIER = GenerateProjectIdentifier(guid, _context);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			ProjectDataSet projectDataSetForEvent = (ProjectDataSet)dataset.Copy();
			if (HelperCreateProjectAndCheckOut(sessionUid, sessionDescription, dataset, validateOnly, flag2, bypassOwnerValidation, out projectUid, out var projectName))
			{
				if (flag2)
				{
					RemoveDuplicateProjectSummaryTask(projectUid, ref dataset);
				}
				using (BatchQueueNotification.GetInstance(_context))
				{
					ProjectMain.AddToProjectQueue(_context, projectUid, sessionUid, dataset, deleteOnError: true, jobUid2, flag2, projectTemplateUid, QueueConstants.QueueMsgType.ProjectCreate, projectName, projectDataSetForEvent, flag2);
					if (projectDataSet2 != null)
					{
						bool flag3 = Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS);
						ProjectDataSet deltaFromDataset = ProjectMain.GetDeltaFromDataset(projectDataSet2, _context, !flag3);
						UpdateValidation validation = UpdateValidation.Validate;
						if (bypassOwnerValidation)
						{
							validation = UpdateValidation.SkipValidate;
						}
						else if (validateOnly)
						{
							validation = UpdateValidation.OnlyValidate;
						}
						if (flag3)
						{
							UpdateProjectCore(PSUtility.NewSequentialUid(), sessionUid, projectDataSet2, deltaFromDataset, projectUid, validation, UpdateEngine.ServerSideProjectWithPCSScheduling);
						}
						else
						{
							UpdateProjectCore(PSUtility.NewSequentialUid(), sessionUid, projectDataSet2, deltaFromDataset, projectUid, validation, UpdateEngine.ServerSideProject);
						}
					}
					bool flag4 = false;
					if (ProjectDetailPages.PDP_SESSION_GUID == sessionUid)
					{
						PermissionBitmask projectPermissions = _context.Security.GetProjectPermissions(projectUid);
						if (projectPermissions[PSSecurityCategoryPermission.OpenProject])
						{
							if (!projectPermissions[PSSecurityCategoryPermission.SaveProject] && !projectPermissions[PSSecurityCategoryPermission.EditProjectProperties])
							{
								CheckinAProject(jobUID, projectUid, ProjectDetailPages.PDP_SESSION_GUID, force: true, skipStatusingUpdates: true);
								flag4 = true;
							}
						}
						else
						{
							result = 1;
							CheckinAProject(jobUID, projectUid, ProjectDetailPages.PDP_SESSION_GUID, force: true, skipStatusingUpdates: true);
							flag4 = true;
						}
					}
					if (enterpriseProjectTypeRow != null && projectUid != Guid.Empty)
					{
						WorkflowDataSet workflowDataSet = new WorkflowDataSet();
						WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = workflowDataSet.WorkflowInstance.NewWorkflowInstanceRow();
						workflowInstanceRow.PROJ_UID = projectUid;
						workflowInstanceRow.ENTERPRISE_PROJECT_TYPE_UID = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID;
						workflowInstanceRow.ENTERPRISE_PROJECT_TYPE_NAME = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME;
						workflowDataSet.WorkflowInstance.AddWorkflowInstanceRow(workflowInstanceRow);
						_context.Dal.Operational.Workflow.UpdateWorkflowInstanceViaADONET(workflowDataSet);
					}
					if (publishProject)
					{
						SPMonitoredScope val4 = new SPMonitoredScope("Creating publish job");
						try
						{
							ProjectSiteConfiguration projSiteConfig = new ProjectSiteConfiguration(string.Empty, flag ? WSS.PWSManagedFeatureUid : WSS.PWSVisibilityFeatureUid);
							QueuePublish(jobUid3, projectUid, fullPublish: false, projSiteConfig, PSSecurityCategoryPermission.PublishProject, bypassOwnerValidation);
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					if (!keepCheckedOut && !flag4)
					{
						CheckinAProject(jobUID, projectUid, sessionUid, force: false, skipStatusingUpdates: true);
					}
					QueueSystem queueSystem = new QueueSystem(_context);
					try
					{
						SPMonitoredScope val5 = new SPMonitoredScope("Creating workflow start job");
						try
						{
							Sender queueSender = queueSystem.GetQueueSender();
							queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.WorkflowStartWorkflow, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, PSUtility.NewSequentialUid());
							queueSender.Send(new WorkflowStartWorkflowMessage(projectUid, Workflow.SaveServiceCredentials(), guid));
							queueSender.EndMessageGroup();
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					}
					catch (Exception ex)
					{
						_context.Error.SendTraceTag(1953132650u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Enqueue of Start Workflow failed for project: {0}", projectUid);
						_context.Error.SendTraceTag(1953132651u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
					}
				}
			}
			else
			{
				_context.Error.SendTraceTag(2103059u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "QueueCreateProject(): HelperCreateProjectAndCheckOut check failed. ProjectUid:{0}", projectUid);
			}
		}
		catch (SqlException ex2)
		{
			_context.Error.SendTraceTag(562065u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "SqlException when creating project: {0}", ex2);
			_context.Error.AddGeneralErrorTag(562066u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectOperationException);
		}
		return result;
	}

	internal static string GenerateProjectIdentifier(Guid enterpriseProjectTypeGuid, IPlatformContext context)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GenerateNewProjectId", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			string projectIdentifier = null;
			context.Dal.Transact(delegate
			{
				projectIdentifier = context.Dal.Working.Project.GenerateProjectIdentifier(enterpriseProjectTypeGuid);
			}, delegate
			{
				context.Error.SendTraceTag(8753417u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Failed to generate a project ID for the new project. EPT GUID: {0}", enterpriseProjectTypeGuid.ToString());
			});
			return projectIdentifier;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private WorkflowDataSet.EnterpriseProjectTypeRow GetWorkflowTypeForProjectType(Guid enterpriseProjectTypeUid)
	{
		WorkflowDataSet.EnterpriseProjectTypeRow result = null;
		Workflow workflow = new Workflow(_context);
		WorkflowDataSet workflowDataSet = workflow.ReadEnterpriseProjectType(enterpriseProjectTypeUid);
		if (workflowDataSet.EnterpriseProjectType.Count > 0)
		{
			result = workflowDataSet.EnterpriseProjectType[0];
		}
		return result;
	}

	private void RemoveDuplicateProjectSummaryTask(Guid projectUid, ref ProjectDataSet dataset)
	{
		Guid projectSummaryTask = Guid.Empty;
		_context.Dal.Working.Project.GetProjectSummaryTask(projectUid, ref projectSummaryTask);
		if (projectSummaryTask == Guid.Empty)
		{
			return;
		}
		ProjectDataSet.TaskRow taskRow = null;
		foreach (ProjectDataSet.TaskRow item in dataset.Task)
		{
			if (item.TASK_UID == item.TASK_PARENT_UID)
			{
				taskRow = item;
				break;
			}
		}
		if (taskRow == null)
		{
			return;
		}
		foreach (ProjectDataSet.TaskCustomFieldsRow taskCustomField in dataset.TaskCustomFields)
		{
			if (taskCustomField.TASK_UID == taskRow.TASK_UID)
			{
				taskCustomField.TASK_UID = projectSummaryTask;
			}
		}
		foreach (ProjectDataSet.AssignmentRow item2 in dataset.Assignment)
		{
			if (item2.TASK_UID == taskRow.TASK_UID)
			{
				item2.TASK_UID = projectSummaryTask;
			}
		}
		taskRow.Delete();
	}

	public void QueueAddToProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		FixupProjectType(dataset);
		Guid projectUid = ProjectMain.GetProjectUid(dataset);
		string projectName = ProjectMain.GetProjectName(dataset, projectUid);
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.SaveProject))
		{
			_context.Error.AddGeneralErrorTag(1714649450u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralCategoryPermissionDenied, projectUid, PSSecurityCategoryPermission.SaveProject);
		}
		else if (VerifyRowState(dataset, 4))
		{
			_context.Error.AddGeneralErrorTag(913059951u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralOnlyInsertsAllowed);
		}
		else if (dataset.Project.Count != 0)
		{
			_context.Error.AddGeneralErrorTag(913059952u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectCannotAdd);
		}
		else if (ValidateSession(projectUid, sessionUid) && IsValidData(projectUid, dataset, isNew: true) && !validateOnly)
		{
			ProjectMain.AddToProjectQueue(_context, projectUid, sessionUid, dataset, deleteOnError: false, jobUid, bAllowEntRes: true, Guid.Empty, QueueConstants.QueueMsgType.ProjectUpdate, projectName, dataset);
		}
	}

	private void DeleteProject(Guid projectUid, bool isDeleteWorking, Guid jobUid, bool fDelWSS)
	{
		if (isDeleteWorking)
		{
			ProjectMain.CheckoutProject(_context, _context.ResId, projectUid, PSUtility.NewSequentialUid(), "description", DataStoreEnum.WorkingStore);
			if (_context.Error.HasGeneralErrors)
			{
				switch (_context.Error.LastError)
				{
				case PSErrorID.ProjectDoesNotExist:
				case PSErrorID.CICOAlreadyCheckedOutToYou:
				case PSErrorID.CICONotCheckedOut:
				case PSErrorID.CICOCheckedOutInOtherSession:
				case PSErrorID.CICOAlreadyCheckedOutInSameSession:
					_context.Error.ClearAllGeneralErrors();
					break;
				}
				if (_context.Error.HasGeneralErrors)
				{
					return;
				}
			}
		}
		AuditLogger.LogAudit(Context, (SharePointAuditOperation)216, (ProjectEntity)13, (ProjectAction)9);
		DeletePublishedProject(projectUid, jobUid, fDelWSS);
		jobUid = PSUtility.NewSequentialUid();
		if (isDeleteWorking)
		{
			DeleteWorkingProject(projectUid, jobUid);
		}
	}

	private void CheckIfAnyGlobal(Guid[] projectUids)
	{
		bool flag = false;
		DataSet globalUID = _context.Dal.Operational.Project.GetGlobalUID();
		if (globalUID != null && globalUID.Tables != null && globalUID.Tables[0].Rows != null)
		{
			Guid guid = (Guid)globalUID.Tables[0].Rows[0][0];
			for (int i = 0; i < projectUids.Length; i++)
			{
				if (flag)
				{
					break;
				}
				if (projectUids[i] == guid)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			_context.Error.AddGeneralErrorTag(913059953u, ULSCat.msoulscat_PS_ProjectOperations, "Global could not be deleted", PSErrorID.ProjectGlobalCannotBeDeleted);
		}
	}

	public void QueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth)
	{
		try
		{
			if (jobUid == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(959787884u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralQueueInvalidJobUID);
				return;
			}
			if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.CleanupProjectServerDatabase))
			{
				foreach (Guid guid in projectUids)
				{
					if (!GetSecurityWorkerObject().CheckUserProjectPermission(guid, PSSecurityCategoryPermission.DeleteProject))
					{
						_context.Error.AddArrayItemErrorTag(946105960u, ULSCat.msoulscat_PS_ProjectOperations, guid, "DeleteProject", PSErrorID.GeneralSecurityAccessDenied, $"ResId: {_context.ResId} does not have permission {PSSecurityCategoryPermission.DeleteProject} ");
						return;
					}
				}
			}
			CheckIfAnyGlobal(projectUids);
			if (_context.Error.HasErrors)
			{
				return;
			}
			Project project = new Project(_context);
			for (int j = 0; j < projectUids.Length; j++)
			{
				project.DeleteProject(projectUids[j], deleteBoth, jobUid, deleteWSS);
				if (_context.Error.HasGeneralErrors)
				{
					PSErrorInfo[] allGeneralErrors = _context.Error.GetAllGeneralErrors();
					if (allGeneralErrors != null)
					{
						PSErrorInfo[] array = allGeneralErrors;
						foreach (PSErrorInfo pSErrorInfo in array)
						{
							_context.Error.AddArrayItemErrorTag(946105961u, ULSCat.msoulscat_PS_ProjectOperations, projectUids[j], "projectUids", pSErrorInfo.ErrId, pSErrorInfo.ErrorAttributes);
						}
						_context.Error.ClearAllGeneralErrors();
					}
				}
				jobUid = PSUtility.NewSequentialUid();
			}
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(929524589u, ULSCat.msoulscat_PS_ProjectOperations, "QueueDeleteProjects", PSErrorID.ProjectDeleteException, ex);
		}
	}

	public void QueueRenameProject(Guid jobUid, Guid sessionUid, Guid projectUid, string name)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.SaveProject))
		{
			return;
		}
		ProjectDataSet projectDataSet = new ProjectDataSet();
		ProjectDataSet.ProjectRow projectRow = projectDataSet.Project.NewProjectRow();
		projectRow.PROJ_UID = projectUid;
		projectDataSet.Project.AddProjectRow(projectRow);
		projectDataSet.AcceptChanges();
		projectRow.PROJ_NAME = name;
		bool validateRequiredFields = _validateRequiredFields;
		_validateRequiredFields = false;
		try
		{
			if (!IsValidData(projectUid, projectDataSet, isNew: false))
			{
				return;
			}
		}
		finally
		{
			_validateRequiredFields = validateRequiredFields;
		}
		ProjectQueueSender.ProcessMessage(_context, ProjectMain.GetProjectUid(projectDataSet), QueueConstants.QueueMsgType.ProjectRename, new ProjectRenameMessage(projectDataSet, sessionUid, projectUid), new JobTicket(jobUid, _context.TrackingId, ProjectMain.GetProjectUid(projectDataSet)));
	}

	public ProjectDataSet ReadProject(Guid projectUid, DataStoreEnum dataStore)
	{
		return ReadProjectInternal(projectUid, dataStore, checkPermissions: true);
	}

	public ProjectDataSet ReadProjectForCSOM(Guid projectUid, DataStoreEnum dataStore)
	{
		ProjectDataSet projectDataSet = ReadProjectInternal(projectUid, dataStore, checkPermissions: true);
		if (projectDataSet != null)
		{
			ComputeWorkspaceUrlsForProjects(projectDataSet);
		}
		return projectDataSet;
	}

	internal ProjectDataSet ReadProjectInternal(Guid projectUid, DataStoreEnum dataStore, bool checkPermissions)
	{
		if (!IsDataStoreValid(dataStore) || projectUid == Guid.Empty)
		{
			return null;
		}
		DAL.StoreDal dataStore2 = GetDataStore(dataStore);
		int projectType = dataStore2.Project.GetProjectType(projectUid);
		if (checkPermissions && (projectType == -1 || (projectType == 2 && !GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional)) || (projectType != 2 && !HasPermission(projectUid, PSSecurityCategoryPermission.OpenProject))))
		{
			return null;
		}
		if (projectType == 0 || projectType == 1 || projectType == 5 || projectType == 2 || projectType == 6)
		{
			if (dataStore2.Project.ProjectHasWriteLock(projectUid, ignoreWritePendingLock: false))
			{
				_context.Error.AddGeneralErrorTag(959787885u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProject", PSErrorID.ProjectHasWriteLock);
				return null;
			}
			ProjectDataSet projectDataSet = dataStore2.Project.ReadProject(projectUid, 511);
			projectDataSet.AcceptChanges();
			ComputeWorkspaceUrlsForProjects(projectDataSet);
			return PrepareSingleProjectDataSetForExternalReaders(projectDataSet);
		}
		return null;
	}

	private ProjectDataSet PrepareSingleProjectDataSetForExternalReaders(ProjectDataSet dataset)
	{
		ProjectMain.SetLocalIDs(dataset);
		ProjectMain.SetOutlineNumbers(dataset);
		ProjectMain.ConvertCosts(dataset, toInternal: false, convertCustomFields: false, Context, ViewConstants.ViewType.PROJECT);
		ProjectMain.SyncFreeFormFields(dataset);
		dataset.AcceptChanges();
		ProjectMain.MarkFieldsAsReadonly(dataset);
		return dataset;
	}

	public ProjectDataSet ReadProjectEntities(Guid projectUid, int ProjectEntityType, DataStoreEnum dataStore)
	{
		if (!IsDataStoreValid(dataStore))
		{
			_context.Error.AddGeneralErrorTag(959787888u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProjectEntities", PSErrorID.GeneralInvalidDataStore);
			return null;
		}
		DAL.StoreDal dataStore2 = GetDataStore(dataStore);
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("ReadProjectEntities");
		BatchResultForQuery<ProjectDataSet> batchResultForQuery = dataStore2.Project.ReadProject(sqlBatchRequest, projectUid, ProjectEntityType);
		ProjectDalBase.ProjectHasWriteLock_BatchResult projectHasWriteLock_BatchResult = dataStore2.Project.ProjectHasWriteLock(sqlBatchRequest, projectUid, ignoreWritePendingLock: false);
		sqlBatchRequest.ProcessRequests();
		if (!ValidateProjectForRead(projectUid, ProjectEntityType, dataStore, batchResultForQuery.DataSet, projectHasWriteLock_BatchResult.HasWriteLock) || !CanUserReadProjectEntities(batchResultForQuery.DataSet.Project[0].PROJ_TYPE, projectUid))
		{
			return null;
		}
		return UpdateProjectDataSetAfterRead(batchResultForQuery.DataSet);
	}

	public ProjectDataSet ReadWorkingProjectEntitiesForPDP(Guid projectUid)
	{
		PDPDataProvider pDPDataProvider = new PDPDataProvider(_context, projectUid);
		if (!ValidateProjectForRead(projectUid, 1, DataStoreEnum.WorkingStore, pDPDataProvider.ProjectDS, pDPDataProvider.ProjectHasWriteLock) || !CanUserReadProjectEntities(pDPDataProvider.ProjectType, projectUid))
		{
			return null;
		}
		return UpdateProjectDataSetAfterRead(pDPDataProvider.ProjectDS);
	}

	internal ProjectDataSet UpdateProjectDataSetAfterRead(ProjectDataSet dataset)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("UpdateProjectDataSetAfterRead", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ProjectMain.SetLocalIDs(dataset);
			ProjectMain.SetOutlineNumbers(dataset);
			ProjectMain.ConvertCosts(dataset, toInternal: false, convertCustomFields: false, Context, ViewConstants.ViewType.PROJECT);
			dataset.AcceptChanges();
			ProjectMain.MarkFieldsAsReadonly(dataset);
			return dataset;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal bool ValidateProjectForRead(Guid projectUid, int ProjectEntityType, DataStoreEnum dataStore, ProjectDataSet projectDS, bool hasWriteLock)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ValidateProjectForRead", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (projectUid == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(959787886u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProjectEntities", PSErrorID.ProjectIDInvalid);
				return false;
			}
			if (ProjectEntityType < 1 || ProjectEntityType > 8191)
			{
				_context.Error.AddGeneralErrorTag(959787887u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProjectEntities", PSErrorID.GeneralNumberInvalid);
				return false;
			}
			if (!IsDataStoreValid(dataStore))
			{
				_context.Error.AddGeneralErrorTag(2381465u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProjectEntities", PSErrorID.GeneralInvalidDataStore);
				return false;
			}
			if (projectDS == null || projectDS.Project.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(6354254u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProjectEntities", PSErrorID.ProjectNotFound);
				return false;
			}
			int pROJ_TYPE = projectDS.Project[0].PROJ_TYPE;
			switch (pROJ_TYPE)
			{
			case -1:
				_context.Error.AddGeneralErrorTag(959787889u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProjectEntities", PSErrorID.ProjectNotFound);
				return false;
			default:
				if (pROJ_TYPE != 6)
				{
					_context.Error.AddGeneralErrorTag(959787892u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProjectEntities", PSErrorID.ProjectTypeInvalid);
					return false;
				}
				break;
			case 0:
			case 1:
			case 2:
			case 5:
				break;
			}
			if (hasWriteLock)
			{
				_context.Error.AddGeneralErrorTag(959787891u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProjectEntities", PSErrorID.ProjectHasWriteLock);
				return false;
			}
			return true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool CanUserReadProjectEntities(int projectType, Guid projectUid, bool fErrorOnNoPermissions = true)
	{
		switch (projectType)
		{
		case 2:
			return _context.Security.AccessCheckGlobalAnyOf(new Guid[2]
			{
				PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional,
				PSSecurityGlobalPermission.NewProject
			});
		case 1:
			if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.NewProject))
			{
				return HasPermission(projectUid, fErrorOnNoPermissions, PSSecurityCategoryPermission.OpenProject);
			}
			return true;
		default:
			return HasPermission(projectUid, fErrorOnNoPermissions, PSSecurityCategoryPermission.OpenProject);
		}
	}

	public ProjectDataSet ReadProjectOnlyInfo(Guid projectUid)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.OpenProject, PSSecurityCategoryPermission.EditProjectProperties))
		{
			return null;
		}
		DAL dal = _context.Dal;
		int projectType = dal.Working.Project.GetProjectType(projectUid);
		ProjectDataSet projectDataSet = ((projectType != 0 && projectType != 1 && projectType != 5 && projectType != 6) ? new ProjectDataSet() : dal.Working.Project.ReadProject(projectUid, 33));
		projectDataSet.Project.Columns["PROJ_TYPE"].ReadOnly = true;
		projectDataSet.Project.Columns["PROJ_INFO_SCHED_FROM"].ReadOnly = true;
		return projectDataSet;
	}

	public void QueueUpdateProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		UpdateValidation validation = (validateOnly ? UpdateValidation.OnlyValidate : UpdateValidation.Validate);
		UpdateEngine engine = UpdateEngine.ServerSideProject;
		if (Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS))
		{
			engine = UpdateEngine.ServerSideProjectWithPCSScheduling;
		}
		UpdateProjectInternal(jobUid, sessionUid, dataset, validation, engine);
	}

	public void QueueUpdateProjectNoScheduling(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool higherPriority = false)
	{
		UpdateProjectInternal(jobUid, sessionUid, dataset, UpdateValidation.Validate, UpdateEngine.ServerSideProjectWithoutScheduling, higherPriority);
	}

	public void QueueUpdateProject2(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		if (dataset.Project.Rows.OfType<ProjectDataSet.ProjectRow>().Any((ProjectDataSet.ProjectRow r) => r.PROJ_TYPE == 6))
		{
			_context.Error.AddGeneralErrorTag(17090520u, ULSCat.msoulscat_PS_ProjectCalcService, "Master projects not supported", PSErrorID.ProjectTypeInvalid);
		}
		else
		{
			UpdateProjectInternal(jobUid, sessionUid, dataset, validateOnly ? UpdateValidation.OnlyValidate : UpdateValidation.Validate, UpdateEngine.ProjectCalculationService);
		}
	}

	internal void UpdateProjectInternal(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, UpdateValidation validation, UpdateEngine engine, bool higherPriority = false)
	{
		Guid projectUid = ProjectMain.GetProjectUid(dataset);
		int projectType = _context.Dal.Working.Project.GetProjectType(projectUid);
		if (projectType == 1 && !GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.SaveProjectTemplate))
		{
			_context.Error.AddGeneralErrorTag(959787893u, ULSCat.msoulscat_PS_ProjectSecurity, "SaveProjectTemplate", PSErrorID.SecurityInvalidGlobalPermission);
		}
		else
		{
			if (!HasPermission(projectUid, PSSecurityCategoryPermission.SaveProject))
			{
				return;
			}
			dataset.Project.GetChanges(DataRowState.Added | DataRowState.Modified)?.AsEnumerable().Apply(delegate(DataRow r)
			{
				if (string.IsNullOrEmpty(r.Field<string>("PROJ_NAME")))
				{
					_context.Error.AddGeneralErrorTag(8185547u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNameMissing);
				}
			});
			if (engine == UpdateEngine.ServerSideProject || engine == UpdateEngine.ServerSideProjectWithoutScheduling)
			{
				ProjectMain.ValidateReadOnlyColumns(_context, dataset, fClearColumns: true, fNew: false);
				if (_context.Error.HasErrors)
				{
					return;
				}
			}
			ProjectDataSet projectDataSet = null;
			projectDataSet = ((!Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS)) ? ProjectMain.GetDeltaFromDataset(dataset, _context, nullOutReadonly: true) : ProjectMain.GetDeltaFromDataset(dataset, _context, nullOutReadonly: false));
			if (ProjectMain.HasData(_context, projectDataSet))
			{
				if ((engine == UpdateEngine.ServerSideProject || engine == UpdateEngine.ServerSideProjectWithoutScheduling) && VerifyRowState(projectDataSet, 18))
				{
					_context.Error.AddGeneralErrorTag(913059956u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralOnlyUpdatesAllowed);
				}
				else
				{
					UpdateProjectCore(jobUid, sessionUid, dataset, projectDataSet, projectUid, validation, engine, higherPriority);
				}
			}
		}
	}

	private void UpdateProjectCore(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, ProjectDataSet deltaDataset, Guid projectUid, UpdateValidation validation, UpdateEngine engine, bool higherPriority = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		object obj = null;
		SPMonitoredScope val = new SPMonitoredScope("UpdateProjectCore");
		try
		{
			if (!ValidateSession(projectUid, sessionUid))
			{
				return;
			}
			if (engine != UpdateEngine.ProjectCalculationService)
			{
				if (IsProjectInVisibilityMode(_context, projectUid))
				{
					Guid[] md_prop_uids = (from row in deltaDataset.ProjectCustomFields.Rows.OfType<ProjectDataSet.ProjectCustomFieldsRow>()
						select (row.RowState != DataRowState.Deleted) ? row.MD_PROP_UID : ((Guid)row["MD_PROP_UID", DataRowVersion.Original])).ToArray();
					CustomFields customFields = new CustomFields(_context);
					CustomFieldDataSet cfDs = customFields.ReadCustomFieldsByMdPropUids(md_prop_uids, autoCheckOut: false);
					int num = deltaDataset.ProjectCustomFields.Rows.OfType<ProjectDataSet.ProjectCustomFieldsRow>().Count(delegate(ProjectDataSet.ProjectCustomFieldsRow row)
					{
						Guid mD_PROP_UID = ((row.RowState == DataRowState.Deleted) ? ((Guid)row["MD_PROP_UID", DataRowVersion.Original]) : row.MD_PROP_UID);
						CustomFieldDataSet.CustomFieldsRow customFieldsRow = cfDs.CustomFields.FindByMD_PROP_UID(mD_PROP_UID);
						return customFieldsRow == null || customFieldsRow.IsMD_PROP_IS_EDITABLE_IN_VISIBILITYNull() || !customFieldsRow.MD_PROP_IS_EDITABLE_IN_VISIBILITY;
					});
					if (num > 0)
					{
						_context.Error.AddGeneralErrorTag(1414284u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectCannotUpdateDueToVisibilityMode);
						return;
					}
				}
				ProjectDal.SetReadOnlyColumns(deltaDataset);
				Guid projectUid2 = ProjectMain.GetProjectUid(deltaDataset);
				if (projectUid != projectUid2)
				{
					_context.Error.AddGeneralErrorTag(913059957u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectMultipleProjectsInvalid);
					return;
				}
				if (validation != UpdateValidation.SkipValidate && (!IsValidData(projectUid, deltaDataset, isNew: false) || validation == UpdateValidation.OnlyValidate))
				{
					return;
				}
				ProjectMain.RemoveEnterpriseResources(_context, deltaDataset);
			}
			obj = engine switch
			{
				UpdateEngine.ProjectCalculationService => new ProjectUpdate2Message(dataset, projectUid, sessionUid), 
				UpdateEngine.ServerSideProject => new ProjectUpdateMessage(deltaDataset, projectUid, ProjectMain.SSPCalcMode.FullCalc), 
				UpdateEngine.ServerSideProjectWithoutScheduling => new ProjectUpdateMessage(deltaDataset, projectUid, ProjectMain.SSPCalcMode.CustomFieldFormula), 
				UpdateEngine.ServerSideProjectWithPCSScheduling => new ProjectUpdateWithPCSMessage(deltaDataset, projectUid, sessionUid, ProjectMain.SSPCalcMode.FullCalc), 
				_ => null, 
			};
			if (obj == null)
			{
				_context.Error.SendTraceTag(17077086u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Wrong engine value : {0}", (int)engine);
			}
			else
			{
				ProjectQueueSender.ProcessMessage(_context, ProjectMain.GetProjectUid(dataset), QueueConstants.QueueMsgType.ProjectUpdate, obj, new JobTicket(jobUid, _context.TrackingId, ProjectMain.GetProjectUid(dataset)), higherPriority);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void QueueDeleteFromProject(Guid jobUid, Guid sessionUid, Guid projectUid, Guid[] projectEntityUids)
	{
		if (HasPermission(projectUid, PSSecurityCategoryPermission.SaveProject))
		{
			if (projectUid == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(913059958u, ULSCat.msoulscat_PS_ProjectOperations, "PROJ_UID", PSErrorID.ProjectIDInvalid);
			}
			else if (ValidateSession(projectUid, sessionUid) && projectEntityUids.Length != 0)
			{
				ProjectQueueSender.ProcessMessage(_context, projectUid, QueueConstants.QueueMsgType.ProjectUpdate, new ProjectDeleteFromMessage(projectUid, projectEntityUids), new JobTicket(jobUid, _context.TrackingId, projectUid));
			}
		}
	}

	public ProjectTeamDataSet ReadProjectTeam(Guid projectUid)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.BuildTeamOnProject))
		{
			return null;
		}
		DAL dal = _context.Dal;
		int projectType = dal.Working.Project.GetProjectType(projectUid);
		ProjectTeamDataSet projectTeamDataSet;
		if (projectType == 0 || projectType == 6 || projectType == 5)
		{
			projectTeamDataSet = dal.Working.Project.ReadProjectTeam(projectUid);
			Hashtable hashtable = new Hashtable(projectTeamDataSet.ProjectTeam.Rows.Count);
			for (int i = 0; i < projectTeamDataSet.ProjectTeam.Rows.Count; i++)
			{
				hashtable[projectTeamDataSet.ProjectTeam[i].RES_UID] = projectTeamDataSet.ProjectTeam[i];
			}
			Hashtable hashtable2 = new Hashtable(projectTeamDataSet.ProjectTeam.Rows.Count);
			using ProjectMain project = new ProjectMain(_context);
			using ProjectTeam projectTeam = new ProjectTeam(project);
			projectTeam.DetermineResourcesWithActuals(projectUid, hashtable, hashtable2);
			foreach (Guid key in hashtable2.Keys)
			{
				((ProjectTeamDataSet.ProjectTeamRow)hashtable2[key]).RES_HAS_ACTUALS = true;
			}
		}
		else
		{
			_context.Error.AddGeneralErrorTag(913059959u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNotFound);
			projectTeamDataSet = new ProjectTeamDataSet();
		}
		projectTeamDataSet.ProjectTeam.Columns["RES_HAS_ACTUALS"].ReadOnly = true;
		return projectTeamDataSet;
	}

	public ProjectTeamDataSet ReadSyncProjectTeam(Guid projectUid)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.BuildTeamOnProject))
		{
			return null;
		}
		if (projectUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(929524590u, ULSCat.msoulscat_PS_ProjectOperations, "PROJ_UID", PSErrorID.ProjectIDInvalid);
			return null;
		}
		ProjectTeamDataSet projectTeamDataSet = _context.Dal.Working.Project.ReadSyncProjectTeam(projectUid);
		if (projectTeamDataSet != null && projectTeamDataSet.ProjectTeam.Rows.Count > 0)
		{
			Hashtable hashtable = new Hashtable(projectTeamDataSet.ProjectTeam.Rows.Count);
			for (int i = 0; i < projectTeamDataSet.ProjectTeam.Rows.Count; i++)
			{
				hashtable[projectTeamDataSet.ProjectTeam[i].RES_UID] = projectTeamDataSet.ProjectTeam[i];
			}
			Hashtable hashtable2 = new Hashtable(projectTeamDataSet.ProjectTeam.Rows.Count);
			using ProjectMain project = new ProjectMain(_context);
			using ProjectTeam projectTeam = new ProjectTeam(project);
			projectTeam.DetermineResourcesWithActuals(projectUid, hashtable, hashtable2);
			foreach (Guid key in hashtable2.Keys)
			{
				((ProjectTeamDataSet.ProjectTeamRow)hashtable2[key]).RES_HAS_ACTUALS = true;
			}
		}
		if (projectTeamDataSet != null)
		{
			projectTeamDataSet.ProjectTeam.Columns["RES_HAS_ACTUALS"].ReadOnly = true;
		}
		return projectTeamDataSet;
	}

	public void QueueUpdateProjectTeam(Guid JobUid, Guid sessionUid, Guid projectUid, ProjectTeamDataSet dataset)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.BuildTeamOnProject))
		{
			return;
		}
		ProjectTeamDataSet projectTeamDataSet = ((dataset == null) ? null : ((ProjectTeamDataSet)dataset.GetChanges()));
		if (projectTeamDataSet == null || projectTeamDataSet.ProjectTeam.Count == 0 || !ValidateSession(projectUid, sessionUid))
		{
			return;
		}
		using ProjectMain project = new ProjectMain(_context);
		using ProjectTeam projectTeam = new ProjectTeam(project);
		projectTeam.UpdateProjectTeam(projectUid, projectTeamDataSet, JobUid, sessionUid);
	}

	public ProjectContextDataSet ReadSchedulingContext(Guid[] projectUids, Guid[] resourceUids)
	{
		if (projectUids == null || projectUids.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(929524591u, ULSCat.msoulscat_PS_ProjectOperations, "projectUids", PSErrorID.ProjectIDInvalid);
			return null;
		}
		for (int i = 0; i < projectUids.Length; i++)
		{
			if (!HasPermission(projectUids[i], PSSecurityCategoryPermission.OpenProject))
			{
				return null;
			}
		}
		return ReadSchedulingContext(projectUids, resourceUids, validateProject: false);
	}

	public ProjectContextDataSet ReadSchedulingContext(Guid[] projectUids, Guid[] resourceUids, bool validateProject)
	{
		using ProjectMain project = new ProjectMain(_context);
		ProjectContext projectContext = new ProjectContext(project);
		ScheduleContext scheduleContext = projectContext.DetermineContext(projectUids, resourceUids);
		Hashtable relatedProjects = scheduleContext.GetRelatedProjects();
		DataSet entityNames = _context.Dal.Working.Project.GetEntityNames(Guid.Empty, relatedProjects.Keys.Cast<Guid>().ToSet());
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < entityNames.Tables[0].Rows.Count; i++)
		{
			hashtable[(Guid)entityNames.Tables[0].Rows[i]["UID"]] = entityNames.Tables[0].Rows[i]["NAME"];
		}
		ProjectContextDataSet projectContextDataSet = new ProjectContextDataSet();
		scheduleContext.FillDataset(_context, projectContextDataSet, hashtable, validateProject);
		return projectContextDataSet;
	}

	public bool CheckProjectExistsInWorkingStore(Guid projectUid)
	{
		Security securityWorkerObject = GetSecurityWorkerObject();
		if (!securityWorkerObject.CheckUserGlobalPermission(PSSecurityGlobalPermission.ViewResourcePlan) && !securityWorkerObject.CheckUserProjectPermission(projectUid, PSSecurityCategoryPermission.OpenProject) && !securityWorkerObject.CheckUserProjectPermission(projectUid, PSSecurityCategoryPermission.BuildTeamOnProject))
		{
			_context.Error.AddGeneralErrorTag(960000116u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied, $"ResId: {_context.ResId} does not have permission {PSSecurityCategoryPermission.BuildTeamOnProject} ");
			return false;
		}
		return _context.Dal.Working.Project.CheckProjectExists(projectUid);
	}

	public string GetProjectNameFromProjectUid(Guid projectUid, DataStoreEnum dataStore)
	{
		if (!IsDataStoreValid(dataStore))
		{
			return string.Empty;
		}
		bool flag = _context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ViewProjectCenter,
			PSSecurityGlobalPermission.ViewTeamBuilder
		});
		bool flag2 = _context.Security.AccessCheckProjectAnyOf(new Guid[2]
		{
			PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter,
			PSSecurityCategoryPermission.BuildTeamOnProject
		}, projectUid);
		if (!flag || !flag2)
		{
			_context.Error.AddGeneralErrorTag(1702114166u, ULSCat.msoulscat_PS_ProjectOperations, "Access Denied.", PSErrorID.GeneralSecurityAccessDenied);
			return string.Empty;
		}
		DataSet projectNameFromProjectUid = GetProjectDataStore(dataStore).GetProjectNameFromProjectUid(projectUid);
		if (projectNameFromProjectUid != null && projectNameFromProjectUid.Tables[0].Rows.Count > 0)
		{
			return projectNameFromProjectUid.Tables[0].Rows[0].Field<string>("PROJ_NAME");
		}
		_context.Error.AddGeneralErrorTag(913059960u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNotFound);
		return string.Empty;
	}

	public string GetProjectCurrency(Guid projectUid)
	{
		string text = null;
		if (HasPermission(projectUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter, PSSecurityCategoryPermission.EditProjectProperties))
		{
			text = _context.Dal.Working.Admin.GetProjectCurrency(projectUid);
		}
		if (text != null)
		{
			return text;
		}
		return string.Empty;
	}

	public string[] ProcessProjectsToOpenFromProjectCenter(Guid[] projectUids, bool openReadOnly)
	{
		List<string> list = new List<string>();
		bool flag = false;
		foreach (Guid value in projectUids)
		{
			int num = ProcessProjectToOpenFromProjectCenter(value, list, projectUids.Length == 1, openReadOnly);
			flag = flag || num < 0;
		}
		list.Insert(0, flag ? "1" : "0");
		return list.ToArray();
	}

	private int ProcessProjectToOpenFromProjectCenter(Guid? projectUid, List<string> result, bool singleton, bool openReadOnly)
	{
		int result2 = -3;
		try
		{
			if (projectUid.HasValue)
			{
				Security security = new Security(_context);
				if (security.CheckUserObjectPermission(projectUid.Value, PSSecurityObjectType.Project, PSSecurityCategoryPermission.OpenProject))
				{
					string text = GetProjectNameFromProjectUid(projectUid.Value, DataStoreEnum.PublishedStore);
					if (!singleton && (openReadOnly || ShouldSilentlyOpenReadOnly(projectUid.Value)))
					{
						text += "(R/O)";
					}
					result.Add(text);
					result2 = 0;
				}
				else
				{
					result.Add("");
					result2 = -1;
				}
			}
			else
			{
				result2 = -2;
			}
		}
		catch
		{
			result.Add("");
		}
		return result2;
	}

	private bool ShouldSilentlyOpenReadOnly(Guid projUid)
	{
		if (!ProjectMain.IsProjectCheckedOut(_context, projUid, DataStoreEnum.WorkingStore))
		{
			return HasMppInDocLib(projUid);
		}
		return true;
	}

	public char ReadServerListSeparator()
	{
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
		return readOnlySettings.GetValue<string>("WADMIN_LIST_SEPARATOR")[0];
	}

	public int GetServerTrackingMethodInfo()
	{
		return ProjectMain.GetServerTrackingMethodInfo(_context);
	}

	public DataSet ReadProjectsWSSData()
	{
		Admin admin = new Admin(_context);
		DataSet allProjectsWSSInfo = admin.GetAllProjectsWSSInfo();
		DataTable dataTable = allProjectsWSSInfo.Tables[0];
		if (0 < dataTable.Rows.Count)
		{
			Guid[] allProjectsResCanAccess = GetSecurityWorkerObject().GetAllProjectsResCanAccess(PSSecurityCategoryPermission.OpenProject, null);
			if (allProjectsResCanAccess == null || 0 >= allProjectsResCanAccess.Length)
			{
				dataTable.Clear();
			}
			else
			{
				Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>(allProjectsResCanAccess.Length);
				for (int i = 0; i < allProjectsResCanAccess.Length; i++)
				{
					dictionary.Add(allProjectsResCanAccess[i], null);
				}
				for (int num = dataTable.Rows.Count - 1; num >= 0; num--)
				{
					DataRow dataRow = dataTable.Rows[num];
					if (dataRow["WPROJ_STS_SUBWEB_NAME"] is DBNull || !dictionary.ContainsKey((Guid)dataRow["PROJ_UID"]))
					{
						dataTable.Rows.Remove(dataRow);
					}
				}
			}
			allProjectsWSSInfo.AcceptChanges();
		}
		return allProjectsWSSInfo;
	}

	public ProjectDataSet ReadProjectSet(DataStoreEnum dataStore)
	{
		if (!IsDataStoreValid(dataStore))
		{
			return null;
		}
		ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(_context, dataStore);
		ProjectDataSet projectSet = projectDal.GetProjectSet();
		ProjectDataSet.ProjectDataTable project = projectSet.Project;
		if (0 < project.Rows.Count)
		{
			Guid[] allProjectsResCanAccess = GetSecurityWorkerObject().GetAllProjectsResCanAccess(PSSecurityCategoryPermission.OpenProject, null);
			if (allProjectsResCanAccess == null || 0 >= allProjectsResCanAccess.Length)
			{
				project.Clear();
			}
			else
			{
				Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>(allProjectsResCanAccess.Length);
				for (int i = 0; i < allProjectsResCanAccess.Length; i++)
				{
					dictionary.Add(allProjectsResCanAccess[i], null);
				}
				for (int num = project.Count - 1; num >= 0; num--)
				{
					ProjectDataSet.ProjectRow projectRow = project[num];
					if (!dictionary.ContainsKey(projectRow.PROJ_UID))
					{
						project.RemoveProjectRow(projectRow);
					}
				}
			}
		}
		projectSet.AcceptChanges();
		return projectSet;
	}

	public ProjectDataSet ReadProjects(Guid[] projectUids, DataStoreEnum dataStore)
	{
		if (!IsDataStoreValid(dataStore))
		{
			return new ProjectDataSet();
		}
		if (projectUids == null && projectUids.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(17913024u, ULSCat.msoulscat_PS_ProjectOperations, "ReadProjects", PSErrorID.ProjectIDInvalid);
			return new ProjectDataSet();
		}
		ISet<Guid> securityTrimmedProjectIds = GetSecurityTrimmedProjectIds(projectUids);
		if (securityTrimmedProjectIds.Count == 0)
		{
			return new ProjectDataSet();
		}
		ProjectDataSet projects;
		if (UpdateSVPAndCVPCalculationInReadProjectDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			projects = GetDataStore(dataStore).Project.ReadProjects1(securityTrimmedProjectIds);
		}
		else
		{
			projects = GetDataStore(dataStore).Project.ReadProjects_Obsolete(securityTrimmedProjectIds);
		}
		ProjectDataSet result = new ProjectDataSet();
		(from r in projects.Project.OfType<ProjectDataSet.ProjectRow>()
			select r.PROJ_UID).ToSet().Apply(delegate(Guid id)
		{
			result.Merge(PrepareSingleProjectDataSetForExternalReaders(projects.ExtractSingleProject(id)));
		});
		return result;
	}

	internal static void AddVisibilityColumns(ProjectDataSet.ProjectDataTable dt)
	{
		dt.Columns.Add("PROJ_WSS_LIST_NAME", typeof(string));
		dt.Columns.Add("PROJ_WSS_LIST_GUID", typeof(Guid));
		dt.Columns.Add("PROJ_HAS_MPP_IN_DOCLIB", typeof(bool));
	}

	internal void SetVisibilityModeColumns(ProjectDataSet.ProjectRow dr)
	{
		RunActionWithProjectWorkspaceWeb(_context, dr.PROJ_UID, delegate(SPWeb web)
		{
			bool flag = web.Features[WSS.PWSVisibilityFeatureUid] != null;
			((ProjectDataSet.ProjectDataTable)dr.Table).PROJ_IS_TASK_LISTColumn.ReadOnly = false;
			dr.PROJ_IS_TASK_LIST = flag;
			((ProjectDataSet.ProjectDataTable)dr.Table).PROJ_IS_TASK_LISTColumn.ReadOnly = true;
			if (flag)
			{
				SPList taskList = AdminProjectSiteAllocator.GetTaskList(web);
				if (taskList != null)
				{
					dr["PROJ_WSS_LIST_NAME"] = taskList.Title;
					dr["PROJ_WSS_LIST_GUID"] = taskList.ID;
					dr["PROJ_LAST_CHANGE_TOKEN"] = taskList.CurrentChangeToken;
					dr["PROJ_HAS_MPP_IN_DOCLIB"] = AdminProjectSiteAllocator.HasMppInDocLib(taskList);
				}
			}
		});
	}

	public DataSet ReadProjectsForAddTask()
	{
		return _context.Dal.Operational.Project.GetProjectsForResource(_context.EncodedClaims, _context.ResId);
	}

	public DataSet ReadTopLevelSummaryTasksForProject(Guid projectUid, DataStoreEnum dataStore)
	{
		if (!GetSecurityWorkerObject().CheckOnProjectTeam(projectUid))
		{
			_context.Error.AddGeneralErrorTag(913733477u, ULSCat.msoulscat_PS_ProjectOperations, "User has attempted to request task data for a project which they are not a team member of.", PSErrorID.GeneralSecurityAccessDenied, null);
			return null;
		}
		if (!IsDataStoreValid(dataStore))
		{
			return new DataSet();
		}
		DataSet topLevelSummaryTasksForProject = GetDataStore(dataStore).Project.GetTopLevelSummaryTasksForProject(projectUid);
		if (topLevelSummaryTasksForProject != null)
		{
			ProjectDataSet projectDataSet = _context.Dal.Operational.Project.ReadProject(projectUid, 1024);
			if (projectDataSet != null && projectDataSet.Project.Rows.Count > 0)
			{
				topLevelSummaryTasksForProject.Tables.Add("Defaults");
				topLevelSummaryTasksForProject.Tables["Defaults"].Columns.AddRange(new string[3] { "PROJ_OPT_MINUTES_PER_DAY", "PROJ_OPT_MINUTES_PER_WEEK", "PROJ_OPT_DAYS_PER_MONTH" }.Select((string colName) => new DataColumn(colName, typeof(int))
				{
					AllowDBNull = true
				}).ToArray());
				ProjectDataSet.ProjectRow projectRow = (ProjectDataSet.ProjectRow)projectDataSet.Project.Rows[0];
				DataRow dataRow = topLevelSummaryTasksForProject.Tables["Defaults"].NewRow();
				dataRow["PROJ_OPT_MINUTES_PER_DAY"] = projectRow.PROJ_OPT_MINUTES_PER_DAY;
				dataRow["PROJ_OPT_MINUTES_PER_WEEK"] = projectRow.PROJ_OPT_MINUTES_PER_WEEK;
				dataRow["PROJ_OPT_DAYS_PER_MONTH"] = projectRow.PROJ_OPT_DAYS_PER_MONTH;
				topLevelSummaryTasksForProject.Tables["Defaults"].Rows.Add(dataRow);
				topLevelSummaryTasksForProject.AcceptChanges();
			}
		}
		return topLevelSummaryTasksForProject;
	}

	public DataSet ReadMyAvailableTasksByProject(Guid projectUid, Guid taskID)
	{
		if (!GetSecurityWorkerObject().CheckOnProjectTeam(projectUid))
		{
			_context.Error.AddGeneralErrorTag(926363758u, ULSCat.msoulscat_PS_ProjectOperations, "User has attempted to read available tasks for a project which they are not a team member of.", PSErrorID.GeneralSecurityAccessDenied, null);
			return null;
		}
		return _context.Dal.Operational.Project.GetAvailableTasksForResIDByProject(projectUid, _context.ResId, taskID);
	}

	public DeletedAssignmentsDataSet ReadDeletedAssignments(DateTime deletedDate)
	{
		if (deletedDate < PSDBUtility.SqlMinDateTime)
		{
			_context.Error.AddGeneralErrorTag(8693663u, ULSCat.msoulscat_PS_ProjectStatus, "Date too old", PSErrorID.AssignmentDeletedDateTooOld, null);
			return null;
		}
		return _context.Dal.Operational.Project.ReadDeletedAssignments(deletedDate);
	}

	internal void AcquireReadLock(Guid projGuid, DataStoreEnum dataStore)
	{
		_context.Error.SendTraceTag(1573785u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Entering Project.AcquireReadLock: dataStore={0}", dataStore);
		ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(_context, dataStore);
		DataSet ds = projectDal.AcquireReadLock(projGuid);
		ValidateReadLockForDataSet(ds, projGuid, dataStore);
	}

	internal void ValidateReadLockForDataSet(DataSet ds, Guid projGuid, DataStoreEnum dataStore, bool validateExistence = true)
	{
		if (ds == null || ds.Tables == null || ds.Tables.Count <= 0)
		{
			return;
		}
		DataTable dataTable = ds.Tables[0];
		if (dataTable.Rows.Count == 0)
		{
			if (validateExistence)
			{
				_context.Error.AddGeneralErrorTag(913059961u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
			}
			return;
		}
		DataRow dataRow = dataTable.Rows[0];
		DateTime dateTime = (DateTime)dataRow["CUR_DATE"];
		if (!dataRow.IsNull("PROJ_WRITE_LOCK_DATE"))
		{
			DateTime dateTime2 = (DateTime)dataRow["PROJ_WRITE_LOCK_DATE"];
			TimeSpan timeSpan = new TimeSpan(0, 0, (int)dataRow["WRITE_LOCK_TIMEOUT"]);
			if (dateTime2 + timeSpan > dateTime)
			{
				_context.Error.AddGeneralErrorTag(913059962u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectHasWriteLock.ToString(), PSErrorID.ProjectHasWriteLock);
				return;
			}
		}
		if (!dataRow.IsNull("PROJ_WRITE_PENDING_DATE"))
		{
			DateTime dateTime3 = (DateTime)dataRow["PROJ_WRITE_PENDING_DATE"];
			TimeSpan timeSpan2 = new TimeSpan(0, 0, (int)dataRow["WRITE_LOCK_TIMEOUT"]);
			if (dateTime3 + timeSpan2 > dateTime)
			{
				_context.Error.AddGeneralErrorTag(913060144u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectHasPendingWriteLock.ToString(), PSErrorID.ProjectHasPendingWriteLock);
				return;
			}
		}
		ULS.ShipAssertTag(929524592u, ULSCat.msoulscat_PS_ProjectOperations, false, string.Format(CultureInfo.InvariantCulture, "Should not get here: projGuid {0}, store {1}, currentDate {2}, writeLockDate {3}, writePendingDate {4}", projGuid, dataStore, dateTime, dataRow["PROJ_WRITE_LOCK_DATE"], dataRow["PROJ_WRITE_PENDING_DATE"]));
	}

	internal void CheckReadLockForDataSet(DataSet ds, Guid projGuid, DataStoreEnum dataStore, bool checkExistence = true)
	{
		if (ds == null || ds.Tables == null || 0 >= ds.Tables.Count || !ds.Tables[0].HasColumn("PROJ_READ_LOCK_DATE"))
		{
			return;
		}
		DataTable dataTable = ds.Tables[0];
		if (dataTable.Rows.Count == 0)
		{
			if (checkExistence)
			{
				_context.Error.AddGeneralErrorTag(913060147u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
			}
			return;
		}
		DataRow dataRow = dataTable.Rows[0];
		if (dataRow.IsNull("PROJ_READ_LOCK_DATE"))
		{
			_context.Error.AddGeneralErrorTag(913060148u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectHasNoReadLock.ToString(), PSErrorID.ProjectHasNoReadLock);
			return;
		}
		ULS.ShipAssertTag(929524594u, ULSCat.msoulscat_PS_ProjectOperations, false, string.Format(CultureInfo.InvariantCulture, "Should not get here: projGuid {0}, store {1}, readLockDate {2}", new object[3]
		{
			projGuid,
			dataStore,
			dataRow["PROJ_READ_LOCK_DATE"]
		}));
	}

	internal void ReleaseReadLock(Guid projGuid, DataStoreEnum dataStore)
	{
		_context.Error.SendTraceTag(1573786u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Entering Project.ReleaseReadLock: dataStore={0}", dataStore);
		ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(_context, dataStore);
		DataSet ds = projectDal.ReleaseReadLock(projGuid);
		CheckReadLockForDataSet(ds, projGuid, dataStore);
	}

	internal void AcquireWriteLock(Guid projGuid, Guid resGuid, Guid sessionGuid, bool getPendingLock, DataStoreEnum dataStore, bool ignoreCheckout)
	{
		_context.Error.SendTraceTag(1573787u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Entering Project.AcquireWriteLock: sessionGuid={0}, getPendingLock={1}, dataStore={2}, ignoreCheckout={3}", sessionGuid, getPendingLock, dataStore, ignoreCheckout);
		ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(_context, dataStore);
		DataSet dataSet = projectDal.AcquireWriteLock(projGuid, resGuid, sessionGuid, getPendingLock, ignoreCheckout);
		if (dataSet == null || dataSet.Tables == null || 0 >= dataSet.Tables.Count)
		{
			return;
		}
		DataTable dataTable = dataSet.Tables[0];
		if (dataTable.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(913060149u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
			return;
		}
		DataRow dataRow = dataTable.Rows[0];
		if (dataRow.IsNull("PROJ_CHECKOUTBY"))
		{
			_context.Error.AddGeneralErrorTag(913060150u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICONotCheckedOut.ToString(), PSErrorID.CICONotCheckedOut);
			return;
		}
		Guid guid = (Guid)dataRow["PROJ_CHECKOUTBY"];
		Guid guid2 = (Guid)dataRow["PROJ_SESSION_UID"];
		if (guid != resGuid)
		{
			_context.Error.AddGeneralErrorTag(913060151u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutToOtherUser.ToString(), PSErrorID.CICOCheckedOutToOtherUser);
			return;
		}
		if (guid2 != sessionGuid)
		{
			_context.Error.AddGeneralErrorTag(913060152u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutInOtherSession.ToString(), PSErrorID.CICOCheckedOutInOtherSession);
			return;
		}
		DateTime dateTime = (DateTime)dataRow["CUR_DATE"];
		if (!dataRow.IsNull("PROJ_READ_LOCK_DATE"))
		{
			DateTime dateTime2 = (DateTime)dataRow["PROJ_READ_LOCK_DATE"];
			TimeSpan timeSpan = new TimeSpan(0, 0, (int)dataRow["READ_LOCK_TIMEOUT"]);
			if (dateTime2 + timeSpan > dateTime)
			{
				_context.Error.AddGeneralErrorTag(913060153u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectHasReadLock.ToString(), PSErrorID.ProjectHasReadLock);
				return;
			}
		}
		ULS.ShipAssertTag(929524595u, ULSCat.msoulscat_PS_ProjectOperations, false, string.Format(CultureInfo.InvariantCulture, "Should not get here: projGuid {0}, store {1}, currentDate {2}, readLockDate {3}, checkoutBy {4}, session {5}", projGuid, dataStore, dateTime, dataRow["PROJ_READ_LOCK_DATE"], guid, guid2));
	}

	internal void CheckWriteLockForDataSet(DataSet ds, Guid projGuid, Guid resGuid, Guid sessionGuid, DataStoreEnum dataStore, bool ignoreCheckout, bool checkExistence = true)
	{
		if (ds == null || ds.Tables == null || 0 >= ds.Tables.Count || !ds.Tables[0].HasColumn("PROJ_READ_LOCK_DATE"))
		{
			return;
		}
		DataTable dataTable = ds.Tables[0];
		if (dataTable.Rows.Count == 0)
		{
			if (checkExistence)
			{
				_context.Error.AddGeneralErrorTag(929524596u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
			}
			return;
		}
		DataRow dataRow = dataTable.Rows[0];
		if (dataRow.IsNull("PROJ_CHECKOUTBY"))
		{
			_context.Error.AddGeneralErrorTag(929524597u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICONotCheckedOut.ToString(), PSErrorID.CICONotCheckedOut);
			return;
		}
		Guid guid = (Guid)dataRow["PROJ_CHECKOUTBY"];
		Guid guid2 = (Guid)dataRow["PROJ_SESSION_UID"];
		if (guid != resGuid)
		{
			_context.Error.AddGeneralErrorTag(929524598u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutToOtherUser.ToString(), PSErrorID.CICOCheckedOutToOtherUser);
			return;
		}
		if (guid2 != sessionGuid)
		{
			_context.Error.AddGeneralErrorTag(929524599u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutInOtherSession.ToString(), PSErrorID.CICOCheckedOutInOtherSession);
			return;
		}
		if (dataRow.IsNull("PROJ_WRITE_LOCK_DATE"))
		{
			_context.Error.AddGeneralErrorTag(929524600u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectHasNoWriteLock.ToString(), PSErrorID.ProjectHasNoWriteLock);
			return;
		}
		ULS.ShipAssertTag(929524601u, ULSCat.msoulscat_PS_ProjectOperations, false, string.Format(CultureInfo.InvariantCulture, "Should not get here: projGuid {0}, store {1}, writeLockDate {2}, checkoutBy {3}, session {4}", projGuid, dataStore, dataRow["PROJ_WRITE_LOCK_DATE"], guid, guid2));
	}

	internal void UpdateWriteLock(Guid projGuid, Guid resGuid, Guid sessionGuid, DataStoreEnum dataStore, bool ignoreCheckout)
	{
		_context.Error.SendTraceTag(1573788u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Entering Project.UpdateWriteLock: sessionGuid={0}, dataStore={1}, ignoreCheckout={2}", sessionGuid, dataStore, ignoreCheckout);
		ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(_context, dataStore);
		DataSet ds = projectDal.UpdateWriteLock(projGuid, resGuid, sessionGuid, acquireWritePendingLock: false, ignoreCheckout);
		CheckWriteLockForDataSet(ds, projGuid, resGuid, sessionGuid, dataStore, ignoreCheckout);
	}

	internal void ReleaseWriteLock(Guid projGuid, Guid resGuid, Guid sessionGuid, DataStoreEnum dataStore, bool ignoreCheckout)
	{
		_context.Error.SendTraceTag(1573789u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Entering Project.ReleaseWriteLock: sessionGuid={0}, dataStore={1}, ignoreCheckout={2}", sessionGuid, dataStore, ignoreCheckout);
		ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(_context, dataStore);
		DataSet dataSet = projectDal.ReleaseWriteLock(projGuid, resGuid, sessionGuid, ignoreCheckout);
		if (dataSet == null || dataSet.Tables == null || 0 >= dataSet.Tables.Count)
		{
			return;
		}
		DataTable dataTable = dataSet.Tables[0];
		if (dataTable.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(913060193u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
			return;
		}
		DataRow dataRow = dataTable.Rows[0];
		if (dataRow.IsNull("PROJ_CHECKOUTBY"))
		{
			_context.Error.AddGeneralErrorTag(913060194u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICONotCheckedOut.ToString(), PSErrorID.CICONotCheckedOut);
			return;
		}
		Guid guid = (Guid)dataRow["PROJ_CHECKOUTBY"];
		Guid guid2 = (Guid)dataRow["PROJ_SESSION_UID"];
		if (guid != resGuid)
		{
			_context.Error.AddGeneralErrorTag(913060195u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutToOtherUser.ToString(), PSErrorID.CICOCheckedOutToOtherUser);
			return;
		}
		if (guid2 != sessionGuid)
		{
			_context.Error.AddGeneralErrorTag(913060196u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutInOtherSession.ToString(), PSErrorID.CICOCheckedOutInOtherSession);
			return;
		}
		if (dataRow.IsNull("PROJ_WRITE_LOCK_DATE"))
		{
			_context.Error.AddGeneralErrorTag(913060197u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectHasNoWriteLock.ToString(), PSErrorID.ProjectHasNoWriteLock);
			return;
		}
		ULS.ShipAssertTag(929524602u, ULSCat.msoulscat_PS_ProjectOperations, false, string.Format(CultureInfo.InvariantCulture, "Should not get here: projGuid {0}, store {1}, writeLockDate {2}, checkoutBy {3}, session {4}", projGuid, dataStore, dataRow["PROJ_WRITE_LOCK_DATE"], guid, guid2));
	}

	public ProjectRelationsDataSet CheckMaster(Guid masterprojectUid, Guid childprojectUid)
	{
		if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional))
		{
			_context.Error.AddGeneralErrorTag(913060198u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		if (masterprojectUid != Guid.Empty && !GetSecurityWorkerObject().CheckUserProjectPermission(masterprojectUid, PSSecurityCategoryPermission.OpenProject))
		{
			_context.Error.AddGeneralErrorTag(913060199u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		if (childprojectUid != Guid.Empty && !GetSecurityWorkerObject().CheckUserProjectPermission(childprojectUid, PSSecurityCategoryPermission.OpenProject))
		{
			_context.Error.AddGeneralErrorTag(913060200u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		ProjectRelationsDataSet projectRelationsDataSet = new ProjectRelationsDataSet();
		if (masterprojectUid == Guid.Empty && childprojectUid != Guid.Empty)
		{
			DataSet parentsOfProject = _context.Dal.Operational.Project.GetParentsOfProject(childprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, parentsOfProject, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InPublishedMaster);
			DataSet hierarchyConflicts = _context.Dal.Operational.Project.GetHierarchyConflicts(childprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, hierarchyConflicts, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InPublishedMaster);
			DataSet parentsOfProject2 = _context.Dal.Working.Project.GetParentsOfProject(childprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, parentsOfProject2, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InWorkingMaster);
			DataSet hierarchyConflicts2 = _context.Dal.Working.Project.GetHierarchyConflicts(childprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, hierarchyConflicts2, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InWorkingMaster);
		}
		else if (masterprojectUid != Guid.Empty && childprojectUid == Guid.Empty)
		{
			DataSet hierarchyConflicts3 = _context.Dal.Operational.Project.GetHierarchyConflicts(masterprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, hierarchyConflicts3, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InPublishedMaster);
			DataSet hierarchyConflicts4 = _context.Dal.Working.Project.GetHierarchyConflicts(masterprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, hierarchyConflicts4, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InWorkingMaster);
		}
		else if (masterprojectUid != Guid.Empty && childprojectUid != Guid.Empty)
		{
			DataSet extraParentsOfProject = _context.Dal.Operational.Project.GetExtraParentsOfProject(childprojectUid, masterprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, extraParentsOfProject, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InPublishedMaster);
			DataSet hierarchyConflicts5 = _context.Dal.Operational.Project.GetHierarchyConflicts(childprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, hierarchyConflicts5, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InPublishedMaster);
			DataSet extraParentsOfProject2 = _context.Dal.Working.Project.GetExtraParentsOfProject(childprojectUid, masterprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, extraParentsOfProject2, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InWorkingMaster);
			DataSet hierarchyConflicts6 = _context.Dal.Working.Project.GetHierarchyConflicts(childprojectUid);
			AddDataToRelationsTable(projectRelationsDataSet, hierarchyConflicts6, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InWorkingMaster);
		}
		else
		{
			_context.Error.AddGeneralErrorTag(913060201u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralRequestInvalidParameter);
		}
		return projectRelationsDataSet;
	}

	private static void AddDataToRelationsTable(ProjectRelationsDataSet rDS, DataSet ds, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship relation)
	{
		ProjectRelationsDataSet.ProjectRelationsDataTable projectRelations = rDS.ProjectRelations;
		DataTable dataTable = ds.Tables["projects"];
		foreach (DataRow row in dataTable.Rows)
		{
			Guid projectUID = (Guid)row["PROJ_UID"];
			Guid relatedProjectUID = (Guid)row["PARENT_PROJ_UID"];
			Microsoft.Office.Project.Server.Library.Project.ProjectType projType = (Microsoft.Office.Project.Server.Library.Project.ProjectType)row["PROJ_TYPE"];
			Microsoft.Office.Project.Server.Library.Project.ProjectType projType2 = (Microsoft.Office.Project.Server.Library.Project.ProjectType)row["PARENT_PROJ_TYPE"];
			if (IsProjectTypeValidForPublishing(projType) && IsProjectTypeValidForPublishing(projType2))
			{
				DataRow[] array = projectRelations.Select(string.Format(CultureInfo.InvariantCulture, "projectUid = '{0}' and RelatedprojectUid = '{1}'", new object[2]
				{
					projectUID.ToString(string.Empty, CultureInfo.InvariantCulture),
					relatedProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture)
				}));
				if (array.Length == 0)
				{
					projectRelations.AddProjectRelationsRow(projectUID, (string)row["PROJ_NAME"], relatedProjectUID, (string)row["PARENT_PROJ_NAME"], (int)relation);
				}
			}
		}
	}

	private static bool IsProjectTypeValidForPublishing(Microsoft.Office.Project.Server.Library.Project.ProjectType projType)
	{
		for (int i = 0; i < Microsoft.Office.Project.Server.Library.Project.PublishableProjects().Length; i++)
		{
			if (Microsoft.Office.Project.Server.Library.Project.PublishableProjects()[i] == projType)
			{
				return true;
			}
		}
		return false;
	}

	public ProjectRelationsDataSet QueuePublishSummary(Guid jobUid, Guid projectUid)
	{
		ProjectRelationsDataSet result = new ProjectRelationsDataSet();
		try
		{
			if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.EditProjectProperties, projectUid) && !_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectUid))
			{
				_context.Error.AddGeneralErrorTag(946564969u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
				return null;
			}
			_context.Dal.Working.Project.GetLatestRevisionCounter(projectUid, out var _, out var revRank);
			int revRank2 = -1;
			if (_context.Dal.Operational.Project.CheckProjectExists(projectUid))
			{
				_context.Dal.Operational.Project.GetLatestSummaryRevisionCounter(projectUid, out var _, out revRank2);
			}
			if (revRank > revRank2)
			{
				return QueuePublish(jobUid, projectUid, fullPublish: true, "", PSSecurityCategoryPermission.SaveProject);
			}
			try
			{
				PublishAProjectSummary(jobUid, projectUid);
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(946564970u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
				_context.Error.SendTraceTag(946564971u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", "Summary Publish failed");
				_context.Error.AddGeneralErrorTag(946564972u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.ProjectPublishSummaryEnqueueFailure, projectUid);
			}
		}
		catch (Exception ex2)
		{
			_context.Error.SendTraceTag(946564973u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex2);
			_context.Error.SendTraceTag(946564974u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", "Summary Publish failed");
			_context.Error.AddGeneralErrorTag(946564975u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.ProjectPublishSummaryFailed);
		}
		return result;
	}

	private void PublishAProjectSummary(Guid jobUID, Guid projectUid)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			PSUtility.NewSequentialUid();
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ProjectPublishSummary, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, jobUID);
			queueSender.Send(new PublishProjectSummaryMessage(projectUid, _context.ResId, PSUtility.NewSequentialUid()));
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(913060206u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Enqueue of publish failed for project: {0}", projectUid);
			_context.Error.SendTraceTag(913060207u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
			throw;
		}
	}

	public ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL)
	{
		return QueuePublish(jobUid, projectUid, fullPublish, WssURL, PSSecurityCategoryPermission.PublishProject);
	}

	public ProjectRelationsDataSet QueuePublishWinProj(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL)
	{
		WssSettingsDataSet.WssAdminRow wssAdminRow = new Admin(Context).ReadWssSettingsWinProj().WssAdmin[0];
		if (wssAdminRow.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION == 1)
		{
			_context.Error.SendTraceTag(22378590u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "QueuePublishWinProj: Attempting to hack URL for project {0}", projectUid);
			WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypesByProjectUIDList(new HashSet<Guid> { projectUid }, "");
			if (workflowDataSet.EnterpriseProjectType.Rows.Count == 0)
			{
				_context.Error.SendTraceTag(22378591u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "QueuePublishWinProj: Could not find EPT for project {0}", projectUid);
				return QueuePublish(jobUid, projectUid, fullPublish, WssURL, PSSecurityCategoryPermission.PublishProject);
			}
			byte aUTO_CREATE_SUBWEBS = workflowDataSet.EnterpriseProjectType[0].AUTO_CREATE_SUBWEBS;
			string projectNameFromProjectUid = GetProjectNameFromProjectUid(projectUid, DataStoreEnum.WorkingStore);
			switch (aUTO_CREATE_SUBWEBS)
			{
			case 2:
				_context.Error.SendTraceTag(22378592u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "QueuePublishWinProj: AdminCreateSubWeb.Disabled");
				WssURL = string.Empty;
				break;
			case 1:
				_context.Error.SendTraceTag(22378593u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "QueuePublishWinProj: AdminCreateSubWeb.Automatic");
				WssURL = HackUrl(WssURL, workflowDataSet.EnterpriseProjectType[0].WSTS_SERVER_UID, workflowDataSet.EnterpriseProjectType[0].WSS_SERVER_URL, wssAdminRow.WADMIN_CURRENT_STS_SERVER_UID, wssAdminRow.WADMIN_DEFAULT_SITE_COLLECTION, projectNameFromProjectUid);
				break;
			case 0:
				_context.Error.SendTraceTag(22378594u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "QueuePublishWinProj: AdminCreateSubWeb.Manual");
				if (!string.IsNullOrEmpty(WssURL))
				{
					WssURL = HackUrl(WssURL, workflowDataSet.EnterpriseProjectType[0].WSTS_SERVER_UID, workflowDataSet.EnterpriseProjectType[0].WSS_SERVER_URL, wssAdminRow.WADMIN_CURRENT_STS_SERVER_UID, wssAdminRow.WADMIN_DEFAULT_SITE_COLLECTION, projectNameFromProjectUid);
				}
				break;
			}
		}
		_context.Error.SendTraceTag(22378595u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "QueuePublishWinProj: Publishing project {0} with URL {1}", projectUid, WssURL);
		return QueuePublish(jobUid, projectUid, fullPublish, WssURL, PSSecurityCategoryPermission.PublishProject);
	}

	private string HackUrl(string originalUrl, Guid serverUid, string eptUrl, Guid defaultSiteServerUid, string defaultSiteCollection, string projectName)
	{
		_context.Error.SendTraceTag(22378624u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "HackUrl: originalUrl:{0} serverUid:{1} eptUrl:{2} projectName:{3}", originalUrl, serverUid, PIIUtility.FormatForPIIScrub(eptUrl), PIIUtility.FormatForPIIScrub(projectName));
		string text = ((!string.IsNullOrEmpty(originalUrl)) ? GetWorkspaceUrl(originalUrl, serverUid, eptUrl ?? string.Empty, defaultSiteServerUid, defaultSiteCollection ?? string.Empty, projectName) : GetWorkspaceUrl(serverUid, SPUtility.ConcatUrls(eptUrl ?? string.Empty, projectName)));
		_context.Error.SendTraceTag(22378625u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Hack Project URL from [{0}] to [{1}]", originalUrl, text);
		return text;
	}

	private ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL, Guid categoryPermission)
	{
		return QueuePublish(jobUid, projectUid, fullPublish, new ProjectSiteConfiguration(WssURL), categoryPermission, bypassOwnerValidation: false, addIdeaListLink: false);
	}

	internal ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, ProjectSiteConfiguration projSiteConfig, Guid categoryPermission, bool bypassOwnerValidation)
	{
		return QueuePublish(jobUid, projectUid, fullPublish, projSiteConfig, categoryPermission, bypassOwnerValidation, addIdeaListLink: false);
	}

	internal ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, ProjectSiteConfiguration projSiteConfig, Guid categoryPermission, bool bypassOwnerValidation, bool addIdeaListLink)
	{
		if (_context.IsReadOnly)
		{
			_context.Error.AddGeneralErrorTag(628033u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.GeneralDalDatabaseIsReadOnly.ToString(), PSErrorID.GeneralDalDatabaseIsReadOnly);
			_context.Error.SendTraceTag(927379u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Cannot publish project since server is in RO mode for Project={0} and job={1}", projectUid, jobUid);
			return null;
		}
		ULS.ShipAssertTag(2103060u, ULSCat.msoulscat_PS_ProjectOperations, projectUid != Guid.Empty, "QueuePublish: cannot publish project with empty Guid ProjectUid");
		_context.Error.SendTraceTag(2103061u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Entering QueuePublish ProjectUid:{0}, CatePerm:{1}", projectUid, categoryPermission);
		if (projectUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(2103062u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectIDInvalid);
			return null;
		}
		ProjectRelationsDataSet projectRelationsDataSet = new ProjectRelationsDataSet();
		bool flag = true;
		bool flag2 = false;
		try
		{
			DataSet hierarchy = _context.Dal.Working.Project.GetHierarchy(projectUid);
			DataTable dataTable = hierarchy.Tables["projects"];
			ISet<Guid> subprojs = null;
			if (dataTable.Rows.Count > 1)
			{
				subprojs = (from dataRow3 in dataTable.Rows.OfType<DataRow>()
					select (Guid)dataRow3["CHILD_PROJ_UID"]).ToSet();
				if (!FilterProjectListForExistingProjectsDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.PublishSkipDeletedSubProjectKillSwitch_IsActivated)
				{
					if (!_context.Dal.Working.Project.CheckProjectsExist(subprojs))
					{
						_context.Error.AddGeneralErrorTag(1336341u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectSubProjectNotFound);
						return null;
					}
				}
				else
				{
					DataSet dataSet = _context.Dal.Working.Project.FilterForExistingProjects(subprojs);
					subprojs = (from dataRow3 in dataSet.Tables[0].Rows.OfType<DataRow>()
						select (Guid)dataRow3["Item"]).ToSet();
					IEnumerable<DataRow> source = from r in dataTable.AsEnumerable()
						where subprojs.Contains((Guid)r["CHILD_PROJ_UID"])
						select r;
					dataTable = source.CopyToDataTable();
				}
			}
			bool flag3 = true;
			if (!bypassOwnerValidation)
			{
				_context.Error.SendTraceTag(1094984u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Checking if user has permission to publish projects");
				foreach (DataRow row2 in dataTable.Rows)
				{
					if (!GetSecurityWorkerObject().CheckUserProjectPermission((Guid)row2["CHILD_PROJ_UID"], categoryPermission))
					{
						_context.Error.AddGeneralErrorTag(913060202u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
						return null;
					}
					_context.Error.SendTraceTag(1094985u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "User has permission to publish project {0}", row2["CHILD_PROJ_UID"]);
				}
			}
			if (dataTable.Rows.Count > 1)
			{
				_context.Error.SendTraceTag(1094986u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Project {0} has subprojects, locking heirarchy for publish", projectUid);
				int num = _context.Dal.Working.Project.LockHierarchyForPublish(projectUid);
				if (num == -1)
				{
					if (!RetryLockHierarchyWhenNoPublishJobPending(projectUid, subprojs))
					{
						flag = false;
					}
				}
				else
				{
					flag2 = true;
				}
				DataSet pendPubHierarchyConflicts = _context.Dal.Working.Project.GetPendPubHierarchyConflicts(projectUid);
				if (pendPubHierarchyConflicts.Tables["projects"].Rows.Count > 0)
				{
					flag = false;
					AddDataToRelationsTable(projectRelationsDataSet, pendPubHierarchyConflicts, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InPublishedMaster);
					_context.Error.SendTraceTag(1094988u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "There are conflicts with projects pending publish for project {0}", projectUid);
				}
				DataSet workPubHierarchyConflicts = _context.Dal.Working.Project.GetWorkPubHierarchyConflicts(projectUid);
				if (workPubHierarchyConflicts.Tables["projects"].Rows.Count > 0)
				{
					flag = false;
					AddDataToRelationsTable(projectRelationsDataSet, workPubHierarchyConflicts, Microsoft.Office.Project.Server.Library.Project.ProjectRelationship.InPublishedMaster);
					_context.Error.SendTraceTag(1094989u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "There are conflicts with projects already published for project {0}", projectUid);
				}
			}
			if (flag)
			{
				Guid jobUID = jobUid;
				bool isMaster = true;
				foreach (DataRow row3 in dataTable.Rows)
				{
					Guid guid = (Guid)row3["CHILD_PROJ_UID"];
					try
					{
						bool shouldSpawnCreateWssSiteMessage;
						if (projSiteConfig != null && projSiteConfig.ProjectModeFeatureUID == WSS.PWSVisibilityFeatureUid)
						{
							shouldSpawnCreateWssSiteMessage = true;
						}
						else
						{
							string value = projSiteConfig?.URL;
							AdminCreateSubWeb projectAutoCreateSubwebPolicy = GetProjectAutoCreateSubwebPolicy(projectUid);
							bool flag4 = projectAutoCreateSubwebPolicy == AdminCreateSubWeb.Automatic;
							shouldSpawnCreateWssSiteMessage = projectAutoCreateSubwebPolicy != AdminCreateSubWeb.Disabled && (flag4 || !string.IsNullOrEmpty(value));
						}
						DataSet wSSInfoForProjUID = _context.Dal.Operational.Admin.GetWSSInfoForProjUID(guid);
						if (wSSInfoForProjUID != null && wSSInfoForProjUID.Tables[0].Rows.Count == 1)
						{
							DataRow row = wSSInfoForProjUID.Tables[0].Rows[0];
							if (!string.IsNullOrEmpty(row.Field<string>("WPROJ_STS_SUBWEB_NAME")))
							{
								shouldSpawnCreateWssSiteMessage = false;
							}
						}
						PublishAProject(jobUID, guid, fullPublish, projSiteConfig, isMaster, addIdeaListLink, shouldSpawnCreateWssSiteMessage);
					}
					catch (Exception ex)
					{
						_context.Error.SendTraceTag(913733478u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
						_context.Error.SendTraceTag(913733479u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", "Publish failed");
						_context.Error.AddGeneralErrorTag(913733480u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.ProjectPublishEnqueueFailure, guid);
					}
					jobUID = PSUtility.NewSequentialUid();
					isMaster = false;
				}
			}
		}
		catch (Exception ex2)
		{
			_context.Error.SendTraceTag(913060203u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex2);
			_context.Error.SendTraceTag(913060204u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", "Publish failed");
			_context.Error.AddGeneralErrorTag(913060205u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.ProjectPublishFailed);
		}
		finally
		{
			if (flag2 && !flag)
			{
				_context.Error.SendTraceTag(1094990u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Unlocking heirarchy for project {0}", projectUid);
				_context.Dal.Working.Project.UnlockHierarchyForPublish(projectUid);
				_context.Error.SendTraceTag(1094991u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Unlocked heirarchy for project {0}", projectUid);
			}
		}
		return projectRelationsDataSet;
	}

	private bool RetryLockHierarchyWhenNoPublishJobPending(Guid projectUid, ISet<Guid> subprojs)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		int jobCount = queueSystem.GetJobCount(subprojs.Union(new Guid[1] { projectUid }).ToArray(), new QueueConstants.GroupState[7]
		{
			QueueConstants.GroupState.Blocked,
			QueueConstants.GroupState.LockedForReceiving,
			QueueConstants.GroupState.LockedForSending,
			QueueConstants.GroupState.OnHold,
			QueueConstants.GroupState.ReadyForLaunch,
			QueueConstants.GroupState.Sleeping,
			QueueConstants.GroupState.Unlocked
		}, new QueueConstants.QueueMsgType[1] { QueueConstants.QueueMsgType.ProjectPublish });
		_context.Error.SendTraceTag(24991905u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Number of ProjectPublish jobs : {0}", jobCount);
		bool flag = false;
		if (jobCount <= 0)
		{
			_context.Error.SendTraceTag(24991906u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Unlocking heirarchy for project {0} - no pending publish jobs, unlock to unblock publishing", projectUid);
			_context.Dal.Working.Project.UnlockHierarchyForPublish(projectUid);
			_context.Error.SendTraceTag(24991907u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Retry locking heirarchy for project {0}", projectUid);
			flag = _context.Dal.Working.Project.LockHierarchyForPublish(projectUid) != -1;
			_context.Error.SendTraceTag(24991936u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Retry locking heirarchy for project {0} {1}", projectUid, flag ? "succeeded" : "failed");
		}
		if (!flag)
		{
			_context.Error.SendTraceTag(24991937u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Unable to get a lock on project {0} heirarchy", projectUid);
		}
		return flag;
	}

	private void SpawnNotificationJob(QueueSystem queueSystem, Guid projectUid)
	{
		if (new Admin(_context).IsEmailNotificationEnabled())
		{
			Guid jobUID = PSUtility.NewSequentialUid();
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PublishNotifications, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, jobUID);
			queueSender.Send(new ProjectPublishSendNotificationMessage(projectUid));
			queueSender.EndMessageGroup();
		}
		else
		{
			_context.Error.SendTraceTag(8443344u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Email Notification is not enabled for the pwa site:{0}, Not creating email notification queue job for projectUid: {1}", _context.Site.Url, projectUid);
		}
	}

	private void PublishAProject(Guid jobUID, Guid projectUid, bool fullPublish, ProjectSiteConfiguration projSiteConfig, bool isMaster, bool addIdeaListLink, bool shouldSpawnCreateWssSiteMessage)
	{
		_context.Error.SendTraceTag(1094992u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Entering Publish a Project for projectUid: {0}", projectUid);
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			SpawnNotificationJob(queueSystem, projectUid);
			Guid sessionUID = PSUtility.NewSequentialUid();
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ProjectPublish, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, jobUID);
			queueSender.Send(new VerifyWorkingProjectExistsMessage(projectUid));
			string text = projSiteConfig?.URL;
			Guid projectModeFeatureUID = projSiteConfig?.ProjectModeFeatureUID ?? Guid.Empty;
			queueSender.Send(new ProjectPublishParamsMessage(projectUid, fullPublish, text, projectModeFeatureUID));
			queueSender.Send(new CheckWssSiteExistsMessage());
			if (shouldSpawnCreateWssSiteMessage && !string.IsNullOrEmpty(text))
			{
				queueSender.Send(new CheckValidWssUrlMessage(projectUid, text));
			}
			queueSender.Send(new GetPublishRevCounterProjectPublishMessage(projectUid));
			queueSender.Send(new VerifyPublishedProjectExistsMessage(projectUid));
			queueSender.Send(new GetProjectTypeMessage());
			queueSender.Send(new CheckProjectCurrencyPolicyMessage());
			queueSender.Send(new ProjectPrePublishEventMessage());
			queueSender.Send(new AcquireWriteLockMessage(projectUid, _context.ResId, sessionUID));
			queueSender.Send(new FullPublishDeleteMessage(0));
			queueSender.Send(new GetPublishRevCounterProjectPublishMessage(projectUid));
			queueSender.Send(new PublishProjectMessage(0));
			if (isMaster)
			{
				queueSender.Send(new UpdatePublishStaleFlagMessage());
			}
			queueSender.Send(new UpdateSRAMessage(projectUid));
			queueSender.Send(new SetAssignmentsSavedConflictFlagMessage());
			queueSender.Send(new SubwebFixupMessage());
			queueSender.Send(new ConflictResolutionMessage());
			queueSender.Send(new BuildTaskHierarchyMessage());
			queueSender.Send(new SetLastPublishedMessage());
			queueSender.Send(new UpdateWSSCountersMessage());
			queueSender.Send(new FixupLinksFieldMessage());
			queueSender.Send(new FixupOlpDataMessage());
			queueSender.Send(new ReleaseWriteLockMessage(projectUid, _context.ResId, sessionUID));
			queueSender.Send(new SetPublishStatusMessage(0));
			queueSender.Send(new ProjectPostPublishEventMessage());
			queueSender.Send(new SpawnRDSMessage(new JobTicket(PSUtility.NewSequentialUid(), _context.TrackingId, projectUid), ReportingProjectPublishType.ProjectPublish));
			if (shouldSpawnCreateWssSiteMessage)
			{
				queueSender.Send(new SpawnCreateWssSiteMessage(new JobTicket(PSUtility.NewSequentialUid(), _context.TrackingId, projectUid)));
			}
			if (!IsProjectInVisibilityMode(_context, projectUid) && IsTaskSyncSettingTurnedOn(projectUid))
			{
				queueSender.Send(new SpawnUpdateTaskListMessage());
			}
			if (addIdeaListLink)
			{
				queueSender.Send(new AddIdeaListLinkMessage());
			}
			queueSender.Send(new MiscellaneousPublishMessage());
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(946564976u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Enqueue of publish failed for project: {0}", projectUid);
			_context.Error.SendTraceTag(946564977u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
			throw;
		}
		_context.Error.SendTraceTag(1094993u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Successfully enqueued Publish Message. Leaving PublishAProject for project: {0}", projectUid);
	}

	private void CheckinAProject(Guid jobUID, Guid projectUid, Guid sessionUid, bool force, bool skipStatusingUpdates)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("Checking in project");
		try
		{
			try
			{
				SharePointAuditOperation operation = (SharePointAuditOperation)(force ? 217 : 213);
				ProjectAction value = (ProjectAction)(force ? 11 : 4);
				AuditLogger.LogAudit(Context, operation, (ProjectEntity)13, value);
				SendCheckinMessageGroup(jobUID, projectUid, sessionUid, force, skipStatusingUpdates);
			}
			catch (CorrelationBlockedException)
			{
				if (force)
				{
					_context.Error.SendTraceTag(930112307u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Cancelling correlation for force checkin for project: {0}", projectUid);
					_context.Error.ClearAllErrors();
					QueueSystem queueSystem = new QueueSystem(_context);
					queueSystem.CancelCorrelation(projectUid, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
					SendCheckinMessageGroup(jobUID, projectUid, sessionUid, force: true, skipStatusingUpdates);
					return;
				}
				throw;
			}
		}
		catch (Exception ex2)
		{
			_context.Error.SendTraceTag(930112308u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Enqueue of project checkin failed for project: {0}", projectUid);
			_context.Error.SendTraceTag(930112309u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex2);
			_context.Error.AddGeneralErrorTag(959787895u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectCheckinFailed.ToString(), PSErrorID.ProjectCheckinFailed, projectUid);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void EnsureProjectIsNotLoadedInPcs(Guid projectUid)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		PcsWorkersDataSet pcsWorkerForProject = _context.Dal.Operational.Project.GetPcsWorkerForProject(projectUid);
		if (pcsWorkerForProject.PcsWorkers.Count > 0)
		{
			Guid sERVER_UID = pcsWorkerForProject.PcsWorkers[0].SERVER_UID;
			SPServer val = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[sERVER_UID];
			PsiServiceInstance psiServiceInstance = (((SPPersistedObject)(object)val == (SPPersistedObject)null) ? null : ((SPPersistedObjectCollection<SPServiceInstance>)(object)val.ServiceInstances).GetValue<PsiServiceInstance>());
			if ((SPPersistedObject)(object)psiServiceInstance == (SPPersistedObject)null || (int)((SPPersistedObject)psiServiceInstance).Status != 0)
			{
				_context.Error.SendTraceTag(9220545u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "EnsureProjectIsNotLoadedInPcs, PCS session for project {0} exists in database but pointing to an invalid server {1}, clearing it.", projectUid, sERVER_UID);
				ForceCloseProjectActiveSession(projectUid);
			}
			else
			{
				_context.Error.SendTraceTag(9220546u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "EnsureProjectIsNotLoadedInPcs, PCS session  for project {0} exists in database with server {1}, clearing it.", projectUid, sERVER_UID);
				ForceCloseProjectActiveSession(projectUid, sERVER_UID);
			}
		}
	}

	private void SendCheckinMessageGroup(Guid jobUID, Guid projectUid, Guid sessionUid, bool force, bool skipStatusingUpdates = false)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ProjectCheckIn, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, jobUID);
		queueSender.Send(new ProjectCheckinParamsMessage(projectUid, _context.ResId, sessionUid, force, Workflow.SaveServiceCredentials()));
		queueSender.Send(new FailIfNotCheckedOutMessage(projectUid, _context.ResId, sessionUid, force, force));
		queueSender.Send(new ProjectCheckinAcquireProjectWriteLockMessage());
		if (!skipStatusingUpdates)
		{
			queueSender.Send(new ProjectCheckinApplyStatusUpdatesMessage());
		}
		queueSender.Send(new ProjectCheckinCleanupProjectDataMessage());
		queueSender.Send(new ProjectCheckinReleaseProjectWriteLockMessage());
		queueSender.Send(new ProjectCheckinMessage());
		queueSender.Send(new ProjectCheckinFireCheckinPostEventMessage());
		queueSender.EndMessageGroup();
	}

	internal void DeletePublishedProject(Guid projectUid, Guid jobUid, bool fDelWSS)
	{
		bool flag;
		do
		{
			flag = false;
			try
			{
				SendDeletePublishedProjectMessageGroup(projectUid, jobUid, fDelWSS);
			}
			catch (CorrelationBlockedException)
			{
				_context.Error.SendTraceTag(946105962u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Delete project encountered correlationBlockedException. Cancelling the correlation: projectUID: {0}", projectUid);
				flag = true;
				_context.Error.ClearAllErrors();
			}
			if (flag)
			{
				QueueSystem queueSystem = new QueueSystem(_context);
				queueSystem.CancelCorrelation(projectUid, cancelSendIncompleteJobs: false, cancelProcessingJobs: false);
			}
		}
		while (flag);
	}

	internal void SendDeletePublishedProjectMessageGroup(Guid projectUid, Guid jobUid, bool fDelWSS)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		Sender queueSender = queueSystem.GetQueueSender();
		try
		{
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ProjectDelete, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, jobUid);
			queueSender.Send(new ProjectDeleteParamsMessage(projectUid));
			queueSender.Send(new GetProjectNameMessage(projectUid, DataStoreEnum.PublishedStore));
			queueSender.Send(new GetWssSiteInfoMessage(projectUid));
			queueSender.Send(new ProjectPreDeleteEventMessage(DataStoreEnum.PublishedStore));
			queueSender.Send(new AdjustTimeSheetForDeletedProjectMessage(projectUid));
			queueSender.Send(new DeleteSRAMessage());
			queueSender.Send(new CleanupSecurityProjectCategoryMessage());
			queueSender.Send(new RemoveIdeaListLinkMessage());
			queueSender.Send(new DeletePublishedProjectMessage());
			queueSender.Send(new CleanupProjectOwnersMessage());
			queueSender.Send(new ProjectPostDeleteEventMessage(DataStoreEnum.PublishedStore));
			queueSender.Send(new SpawnRDSProjectDeleteMessage());
			if (fDelWSS)
			{
				queueSender.Send(new SpawnDeleteWssSiteMessage(new JobTicket(PSUtility.NewSequentialUid(), _context.TrackingId, projectUid)));
			}
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(913060208u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Enqueue of delete failed for project: {0}", projectUid);
			_context.Error.SendTraceTag(913060209u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
			throw;
		}
	}

	internal void DeleteWorkingProject(Guid projectUid, Guid jobUid)
	{
		bool flag;
		do
		{
			flag = false;
			try
			{
				SendDeleteWorkingProjectMessageGroup(projectUid, jobUid);
			}
			catch (CorrelationBlockedException)
			{
				_context.Error.SendTraceTag(946105963u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Delete project encountered correlationBlockedException. Cancelling the correlation: projectUID: {0}", projectUid);
				flag = true;
				_context.Error.ClearAllErrors();
			}
			if (flag)
			{
				QueueSystem queueSystem = new QueueSystem(_context);
				queueSystem.CancelCorrelation(projectUid, cancelSendIncompleteJobs: false, cancelProcessingJobs: false);
			}
		}
		while (flag);
	}

	internal void SendDeleteWorkingProjectMessageGroup(Guid projectUid, Guid jobUid)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ProjectDelete, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, jobUid);
			queueSender.Send(new ProjectDeleteParamsMessage(projectUid));
			queueSender.Send(new GetProjectNameMessage(projectUid, DataStoreEnum.WorkingStore));
			queueSender.Send(new ProjectPreDeleteEventMessage(DataStoreEnum.WorkingStore));
			queueSender.Send(new DeleteEngagmentsMessage());
			queueSender.Send(new ProjectDeleteOLPMessage());
			queueSender.Send(new DeleteProjectWorkflowMessage(projectUid, Workflow.SaveServiceCredentials()));
			queueSender.Send(new ProjectDeleteStatusingMessage());
			queueSender.Send(new CleanupSecurityProjectCategoryMessage());
			queueSender.Send(new DeleteWorkingProjectMessage());
			queueSender.Send(new CleanupProjectOwnersMessage());
			queueSender.Send(new ProjectPostDeleteEventMessage(DataStoreEnum.WorkingStore));
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(913060210u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Enqueue of delete failed for project: {0}", projectUid);
			_context.Error.SendTraceTag(913060211u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
			throw;
		}
	}

	internal static bool FixupProjectType(ProjectDataSet projDS)
	{
		bool result = false;
		if (projDS != null && projDS.Project != null && projDS.Project.Count > 0)
		{
			for (int i = 0; i < projDS.Project.Count; i++)
			{
				if (!projDS.Project[i].IsPROJ_TYPENull() && 4 == projDS.Project[i].PROJ_TYPE)
				{
					result = true;
					projDS.Project[i].PROJ_TYPE = 0;
				}
			}
		}
		return result;
	}

	public string GenerateGuids(uint count)
	{
		return Serializer.Shared.SerializeToJson((object)(from i in Enumerable.Range(0, (int)Math.Min(count, 1000u))
			select PSUtility.NewSequentialUid()));
	}

	private static void LoadProjectCenterProperties(ProjectCenterViewPropertyGroup properties, Filter filter, ProjectCenterQueryInfo info)
	{
		SerializerHelpers.FilterFieldSetIntersect(properties.Fields, filter.Fields);
		properties.FilterXml = string.Format(CultureInfo.InvariantCulture, "<![CDATA[{0}]]>", new object[1] { filter.GetXml() });
	}

	protected string[] GetBaselineLastSavedStrings(string sessionIdToken, TextConverter textConv, CalcServiceProxy calcServiceProxy)
	{
		BaselineData baselineData = calcServiceProxy.GetBaselineData(sessionIdToken);
		string[] array = new string[baselineData.lastSavedDates.Count];
		int num = 0;
		foreach (int lastSavedDate in baselineData.lastSavedDates)
		{
			string text = PSResourceManager.PSI.GetString($"PROJ_DRILLDOWN_BASELINE_{num}");
			if (lastSavedDate >= 0)
			{
				DateTime dateTime = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime((uint)lastSavedDate);
				array[num] = string.Format(PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_BASELINE_METADATA_FORMAT"), text, textConv.Date.ToString(dateTime));
			}
			else
			{
				array[num] = text;
			}
			num++;
		}
		return array;
	}

	protected string[] GetBaselineLastSavedStringsWithoutActualDate(Guid projUid, TextConverter textConv)
	{
		string[] array = new string[11];
		for (int i = 0; i < 11; i++)
		{
			array[i] = PSResourceManager.PSI.GetString($"PROJ_DRILLDOWN_BASELINE_{i}");
		}
		return array;
	}

	public virtual string GetProjectCenterProjectsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, bool showInsertedProjects, bool clearPersistedProperties)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		AuditLogger.LogAudit(Context, (SharePointAuditOperation)212, (ProjectEntity)13, (ProjectAction)1);
		TimeSpan utcOffset = TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks);
		string text = $"GetProjectCenterProjectsForGridJson: SiteId={_context.SiteId} ResId={_context.ResId} ViewId={viewUid}";
		SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ViewManager viewManager = new ViewManager();
			viewManager.ViewType = ViewConstants.ViewType.PORTFOLIO;
			PWAViewReportsDataSet viewReportDS = new View(_context).ReadViewWithRetry(ViewConstants.ViewType.PORTFOLIO, ref viewUid);
			if (!viewManager.InitViewReportInfo(viewReportDS, viewUid, _context.LCID, normalizeCustomFieldNames: true))
			{
				return null;
			}
			Filter filter = viewManager.CreateFilterObject();
			if (!showInsertedProjects)
			{
				if (filter.Criteria != null)
				{
					filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, filter.Criteria, new Filter.FieldOperator(Filter.FieldOperationType.NotEqual, "PROJ_TYPE", 5));
				}
				else
				{
					filter.Criteria = new Filter.FieldOperator(Filter.FieldOperationType.NotEqual, "PROJ_TYPE", 5);
				}
			}
			ProjectCenterViewPropertyGroup projectCenterViewPropertyGroup = new ProjectCenterViewPropertyGroup();
			PropertyManager propertyManager = new PropertyManager();
			_context.Error.SendTraceTag(4580802u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "GetProjectCenterProjectsForGridJson:Populating the PropertyManager for View Id = {0}", viewUid);
			propertyManager.Init(viewManager, projectCenterViewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture), clearPersistedProperties);
			ProjectCenterQueryInfo projectCenterQueryInfo = new ProjectCenterQueryInfo(_context, (DataStoreEnum)store, this, filter, viewManager.GanttSchemeUID, utcOffset, gridSerializerArgs.ShowGanttChart);
			gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
			gridSerializerArgs.GanttSchemeUid = viewManager.GanttSchemeUID;
			gridSerializerArgs.SerializeStyles = true;
			ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(projectCenterQueryInfo, projectCenterViewPropertyGroup, gridSerializerArgs);
			projectGridSerializerPopulator.PopulateSerializer();
			GridSerializer serializer = projectGridSerializerPopulator.Serializer;
			serializer.EnableAutoFilterEntryGeneration = true;
			serializer.GridColumns = SerializerHelpers.GetGridColumns(projectCenterQueryInfo, projectCenterViewPropertyGroup.Fields);
			AddIndicatorColumn(serializer, isProjectCenter: true);
			LoadProjectCenterProperties(projectCenterViewPropertyGroup, filter, projectCenterQueryInfo);
			serializer.AdditionalParams["PropertyManager"] = propertyManager;
			if (gridSerializerArgs.ShowGanttChart)
			{
				Tuple<int, int> defaultWorkDayStartAndEnd = projectCenterQueryInfo.GetDefaultWorkDayStartAndEnd();
				serializer.AdditionalParams["workDayStart"] = defaultWorkDayStartAndEnd.Item1;
				serializer.AdditionalParams["workDayEnd"] = defaultWorkDayStartAndEnd.Item2;
			}
			serializer.PostProcess = projectCenterQueryInfo.PostProcessDataTable;
			return Serializer.Shared.SerializeToJson((object)serializer);
		}
		catch (Exception ex)
		{
			_context.SendTraceTag(4580803u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "GetProjectCenterProjectsForGridJson threw exception for View Id = {0}. Exception: {1}", viewUid, ex);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void GetProjectCenterProjects_SecuritySprocsWithLogging(Guid viewUid)
	{
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		if (!Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ProjectSecuritySprocInstrumentationExperiment))
		{
			return;
		}
		DataSet dataSet;
		TimeSpan timeSpan;
		if (SqlSecurityInstrumentationExperimentDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			DateTime now = DateTime.Now;
			dataSet = _context.Dal.Security.GetTimingDataForAllObjectsUserCanViewByViewId(_context.EncodedClaims, _context.ResId, PSSecurityObjectType.Project, PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter, viewUid, _context.CorrelationId);
			timeSpan = DateTime.Now - now;
		}
		else
		{
			try
			{
				DateTime now2 = DateTime.Now;
				dataSet = _context.Dal.Security.GetTimingDataForAllObjectsUserCanViewByViewIdJobletInjected(_context.EncodedClaims, _context.ResId, PSSecurityObjectType.Project, PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter, viewUid, _context.CorrelationId);
				timeSpan = DateTime.Now - now2;
			}
			catch (SqlException ex)
			{
				_context.SendTraceTag(24462022u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Unable to get timings from instrumented security sprocs/functions due to SQLException: {0}", ex);
				return;
			}
		}
		if (dataSet == null || dataSet.Tables.Count <= 0)
		{
			return;
		}
		_context.SendTraceTag(24462023u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Replaying project center security evaluation for res {0} through instrumented sprocs took {1}ms.", _context.ResId, timeSpan.TotalMilliseconds);
		DataColumn[] source = dataSet.Tables[0].Columns.OfType<DataColumn>().Skip(1).ToArray();
		DataColumn column = dataSet.Tables[0].Columns["StartUtc"];
		DataColumn column2 = dataSet.Tables[0].Columns["EndUtc"];
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			double totalMilliseconds = ((DateTime)row[column2] - (DateTime)row[column]).TotalMilliseconds;
			QosErrorType val = (QosErrorType)((totalMilliseconds >= 500.0) ? 4 : 0);
			string errorCode = (((int)val != 0) ? ">= 500ms" : "< 500ms");
			string operationIdSuffix = "MSP_WEB_SP_SEC_GetAllObjectsUserCanViewByViewID_Instrumented_" + (string)row["Description"];
			string formatStr = $"{totalMilliseconds}ms: " + string.Join(", ", source.Select((DataColumn col) => $"{col.ColumnName}: {row[col]}"));
			_context.SendTraceTag(24462024u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, formatStr);
			GenevaLogger.LogGenevaEvent(_context, SPFeatureId.Project_Service, operationIdSuffix, (int)totalMilliseconds, val, errorCode);
		}
	}

	public virtual string SyncTeamWithResourcePlan(Guid projUid, Guid sessionUid, bool checkInProject)
	{
		ProjectTeamDataSet projectTeamDataSet = ReadSyncProjectTeam(projUid);
		ResourcePlanDataSet resourcesInPlan = new ResourcePlan(_context).GetResourcesInPlan(projUid);
		foreach (ResourcePlanDataSet.PlanResourcesRow row in resourcesInPlan.PlanResources.Rows)
		{
			if (projectTeamDataSet.ProjectTeam.FindByRES_UIDPROJ_UID(row.RES_UID, projUid) == null)
			{
				ProjectTeamDataSet.ProjectTeamRow projectTeamRow = projectTeamDataSet.ProjectTeam.NewProjectTeamRow();
				projectTeamRow.NEW_RES_UID = row.RES_UID;
				projectTeamRow.RES_UID = row.RES_UID;
				projectTeamRow.RES_BOOKING_TYPE = row.ASSN_BOOKING_TYPE;
				projectTeamRow.PROJ_UID = projUid;
				projectTeamDataSet.ProjectTeam.AddProjectTeamRow(projectTeamRow);
			}
		}
		return UpdateTeamAndCheckInProject(projectTeamDataSet, projUid, sessionUid, checkInProject);
	}

	public virtual string UpdateTeam(string updatesJson, Guid projUid, Guid sessionUid, bool checkInProject)
	{
		ProjectTeamDataSet projectTeamDataSet = ReadSyncProjectTeam(projUid);
		PSUtility.DeserializeObjectFromJson<UpdateTeamUpdates>(updatesJson, null, out var createdObject);
		createdObject.Adds.Apply(delegate(UpdateTeamAdd add)
		{
			add.Name = GlobalObject.unescape(add.Name);
		});
		createdObject.Replaces.Apply(delegate(UpdateTeamReplace replace)
		{
			replace.Name = GlobalObject.unescape(replace.Name);
		});
		IList<ProjectTeamDataSet.ProjectTeamRow> list = new List<ProjectTeamDataSet.ProjectTeamRow>();
		HashSet<Guid> hashSet = new HashSet<Guid>(createdObject.Removes.Select((UpdateTeamRemove remove) => remove.Uid));
		Dictionary<Guid, UpdateTeamReplace> dictionary = createdObject.Replaces.ToDictionary((UpdateTeamReplace replace) => replace.OldUid, (UpdateTeamReplace replace) => replace);
		Dictionary<Guid, int> dictionary2 = createdObject.BTChanges.ToDictionary((UpdateTeamBTChange btchange) => btchange.Uid, (UpdateTeamBTChange btchange) => btchange.BT);
		foreach (ProjectTeamDataSet.ProjectTeamRow item in projectTeamDataSet.ProjectTeam)
		{
			Guid rES_UID = item.RES_UID;
			if (hashSet.Contains(rES_UID))
			{
				list.Add(item);
			}
			else if (dictionary.ContainsKey(rES_UID))
			{
				item.NEW_RES_UID = dictionary[rES_UID].NewUid;
				item.RES_BOOKING_TYPE = dictionary[rES_UID].BT;
			}
			else if (dictionary2.ContainsKey(rES_UID))
			{
				item.RES_BOOKING_TYPE = dictionary2[rES_UID];
			}
		}
		list.Apply(delegate(ProjectTeamDataSet.ProjectTeamRow row)
		{
			row.Delete();
		});
		foreach (UpdateTeamAdd add in createdObject.Adds)
		{
			if (!projectTeamDataSet.ProjectTeam.Rows.Contains(new object[2] { add.Uid, projUid }))
			{
				ProjectTeamDataSet.ProjectTeamRow projectTeamRow2 = projectTeamDataSet.ProjectTeam.NewProjectTeamRow();
				projectTeamRow2.RES_NAME = add.Name;
				projectTeamRow2.RES_UID = add.Uid;
				projectTeamRow2.NEW_RES_UID = add.Uid;
				projectTeamRow2.RES_BOOKING_TYPE = add.BT;
				projectTeamRow2.PROJ_UID = projUid;
				projectTeamDataSet.ProjectTeam.Rows.Add(projectTeamRow2);
			}
		}
		return UpdateTeamAndCheckInProject(projectTeamDataSet, projUid, sessionUid, checkInProject);
	}

	private string UpdateTeamAndCheckInProject(ProjectTeamDataSet teamDS, Guid projUid, Guid sessionUid, bool checkInProject)
	{
		Guid guid = PSUtility.NewSequentialUid();
		QueueUpdateProjectTeam(guid, sessionUid, projUid, (ProjectTeamDataSet)teamDS.GetChanges());
		if (checkInProject)
		{
			guid = PSUtility.NewSequentialUid();
			QueueCheckInProject(guid, projUid, force: false, sessionUid, "Checking in project");
		}
		return SerializerHelpers.SerializeWithoutCompressedGuids(guid);
	}

	public virtual string GetProjectDetailsForGridJson(string sessionIdToken, JsGridSerializerArguments gridSerializerArgs, Guid projUid, Guid[] subProjUids, int storeId, string changesJson, bool firstTaskViewLoad, bool showProjectSummaryTask, Guid viewUid, bool? expandSubprojects, bool clearPersistedProperties)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Expected O, but got Unknown
		AuditLogger.LogAudit(Context, (SharePointAuditOperation)212, (ProjectEntity)13, (ProjectAction)1);
		string text = $"GetProjectDetailsForGridJson: SiteId={_context.SiteId} ResId={_context.ResId} ViewId={viewUid}";
		SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			try
			{
				if (storeId != 0 && storeId != 1)
				{
					_context.Error.AddGeneralErrorTag(5825558u, ULSCat.msoulscat_PS_ProjectOperations, "store", PSErrorID.GeneralInvalidDataStore);
					return string.Empty;
				}
				if (storeId == 0 && !IsMasterProject(projUid) && string.IsNullOrEmpty(sessionIdToken))
				{
					_context.Error.AddGeneralErrorTag(4784650u, ULSCat.msoulscat_PS_ProjectOperations, "sessionIdToken", PSErrorID.ProjectPCSSessionInvalid);
					return string.Empty;
				}
				if (gridSerializerArgs == null)
				{
					ULS.SendTraceTag(5825559u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Grid Serializer Arguments cannot be null");
					return string.Empty;
				}
				if (projUid == Guid.Empty)
				{
					_context.Error.AddGeneralErrorTag(4784651u, ULSCat.msoulscat_PS_ProjectOperations, "projUid", PSErrorID.ProjectIDInvalid);
					return string.Empty;
				}
				if (viewUid == Guid.Empty)
				{
					ULS.SendTraceTag(5825560u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "View Guid is Empty");
				}
				bool flag = GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.OpenProject);
				bool flag2 = GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ViewProjectView) && GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter);
				if (!flag && !flag2)
				{
					_context.Error.AddGeneralErrorTag(1702197557u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
					return string.Empty;
				}
				ViewManager viewManager = new ViewManager();
				if (!viewManager.InitViewReportInfo(new View(_context).ReadView(viewUid), viewUid, _context.LCID, normalizeCustomFieldNames: true))
				{
					ULS.SendTraceTag(4784652u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Unable to initialize the View Manager");
					return string.Empty;
				}
				HandlePredecessorsColumn(viewManager.Fields);
				Filter filter = viewManager.CreateFilterObject();
				ProjectDrilldownViewPropertyGroup projectDrilldownViewPropertyGroup = new ProjectDrilldownViewPropertyGroup();
				PropertyManager propMgr = new PropertyManager();
				propMgr.Init(viewManager, projectDrilldownViewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture), clearPersistedProperties);
				IEnumerable<Guid> actualSubprojectUids = subProjUids;
				if (string.IsNullOrEmpty(gridSerializerArgs.HierarchyStateJson))
				{
					actualSubprojectUids = ((expandSubprojects.HasValue ? expandSubprojects.Value : projectDrilldownViewPropertyGroup.ExpandSubprojects) ? GetProjectHeirarchy(projUid, gridSerializerArgs.ViewOutlineLevel.HasValue ? gridSerializerArgs.ViewOutlineLevel.Value : projectDrilldownViewPropertyGroup.ViewOutlineLevel).Except(new Guid[1] { projUid }) : new Guid[0]);
				}
				ProjectTableType projectTableType = (DrilldownQueryInfo.TableUidTypeMap.ContainsKey(viewManager.TableUID.Value) ? DrilldownQueryInfo.TableUidTypeMap[viewManager.TableUID.Value] : ProjectTableType.None);
				if (projectTableType != ProjectTableType.Task && projectTableType != ProjectTableType.Assignment && projectTableType != ProjectTableType.Resource)
				{
					ULS.SendTraceTag(4784653u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Schedule Web Part does not handle the a Table Type equal to {0}", projectTableType.ToString());
					return string.Empty;
				}
				if (firstTaskViewLoad && projectTableType != ProjectTableType.Task)
				{
					ULS.SendTraceTag(4784654u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "How can this be the First Task View load and the Table Type is equal to {0}", projectTableType.ToString());
					firstTaskViewLoad = false;
				}
				CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
				try
				{
					DrilldownQueryInfo info = GetProjectDrilldownQueryInfo(projectTableType, projUid, actualSubprojectUids, showProjectSummaryTask, _context, (DataStoreEnum)storeId, filter, viewManager.GanttSchemeUID, gridSerializerArgs.DisableGantt, sessionIdToken, calcServiceProxy, TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks));
					ULS.SendTraceTag(4784655u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Created DrilldownQueryInfo for a Table Type equal to {0}", projectTableType.ToString());
					gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
					gridSerializerArgs.GanttSchemeUid = viewManager.GanttSchemeUID;
					gridSerializerArgs.SerializeLookupTableInfo = true;
					gridSerializerArgs.SerializeUnfilteredHierarchy = firstTaskViewLoad;
					gridSerializerArgs.HideTopOutlineLevel = info is TaskTableQueryInfo && !showProjectSummaryTask;
					TextConverter textConv = new TextConverter(Context);
					textConv.Configuration = info.GetTextConvForProject(projUid).Configuration.Clone();
					textConv.Configuration.DateDefaultFormat = ((!gridSerializerArgs.ShowTimeWithDates) ? DateFormatType.ShortDate : DateFormatType.ShortDateTime);
					ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(info, projectDrilldownViewPropertyGroup, gridSerializerArgs);
					projectGridSerializerPopulator.PopulateSerializer();
					projectGridSerializerPopulator.Serializer.MultiValueSeparator = ReadServerListSeparator().ToString();
					GridSerializer gs = projectGridSerializerPopulator.Serializer;
					ULS.SendTraceTag(4784656u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Successfully populated the Serializer for a Table Type equal to {0}", projectTableType.ToString());
					gs.GridColumns = SerializerHelpers.GetGridColumns(info, projectDrilldownViewPropertyGroup.Fields);
					SerializerHelpers.UpdateFields(gs.GridFieldMap, projectDrilldownViewPropertyGroup.Fields);
					if (info.Type == ProjectTableType.Task)
					{
						AddIndicatorColumn(gs, isProjectCenter: false);
					}
					gs.EnableAutoFilterEntryGeneration = true;
					LoadProjectDrilldownProps(gs.GridFieldMap, projectDrilldownViewPropertyGroup, filter, info);
					gs.AdditionalParams["nonTaskData"] = (object)(JsonGenerator)delegate(Serializer baseSerializer)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
						//IL_01a6: Invalid comparison between Unknown and I4
						//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
						//IL_0226: Unknown result type (might be due to invalid IL or missing references)
						//IL_022c: Invalid comparison between Unknown and I4
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
						if ((int)gs.Mode == 0 && info.ProjectInfo.ContainsKey(projUid))
						{
							dictionary2["bActualCostsEditable"] = info.ProjectInfo[projUid].Field<bool>("PROJ_OPT_CALC_ACT_COSTS");
							dictionary2["bNewTasksAreManual"] = info.ProjectInfo[projUid].Field<bool>("PROJ_NEW_TASKS_ARE_MANUAL");
							dictionary2["bIsMasterProject"] = info.IsMasterProject;
							dictionary2["generalScheduleErrMsg"] = PSResourceManager.PSI.GetString("SCHEDULING_GENERAL_ERROR");
							Guid[] array = new Guid[200];
							for (int i = 0; i < array.Length; i++)
							{
								ref Guid reference = ref array[i];
								reference = PSUtility.NewSequentialUid();
							}
							dictionary2["guids"] = array;
							DateTime dateTime = info.ProjectInfo[projUid].Field<DateTime>("PROJ_OPT_DEF_START_TIME");
							DateTime dateTime2 = info.ProjectInfo[projUid].Field<DateTime>("PROJ_OPT_DEF_FINISH_TIME");
							dictionary2["workDayStart"] = (int)dateTime.TimeOfDay.TotalMinutes;
							dictionary2["workDayEnd"] = (int)dateTime2.TimeOfDay.TotalMinutes;
						}
						if ((int)gs.Mode == 1 || (int)gs.Mode == 0)
						{
							dictionary2["bEditEnabledInCurrentView"] = info.EditingEnabled;
							if (info.EditingEnabled && firstTaskViewLoad)
							{
								dictionary2["taskDefaultValues"] = DefaultValueManager.GetDefaultValuesForTask(Context, info.GetTextConvForProject(projUid));
							}
						}
						if ((int)gs.Mode != 3 && info.ExpandedSubProjUidToTaskUidMap != null)
						{
							dictionary2["linkifiedTasks"] = info.UnexpandedSubProjUidToTaskUidMap.Values;
							dictionary2["externalProjUids"] = info.UnexpandedSubProjUidToTaskUidMap.Keys;
							dictionary2["subprojUids"] = actualSubprojectUids;
						}
						if (info.EditingEnabled)
						{
							if (info.UsePCS)
							{
								dictionary2["baselineLastSavedStrings"] = GetBaselineLastSavedStrings(sessionIdToken, textConv, calcServiceProxy);
							}
							else
							{
								dictionary2["baselineLastSavedStrings"] = GetBaselineLastSavedStringsWithoutActualDate(projUid, textConv);
							}
						}
						dictionary2["textConvConfig"] = textConv.Configuration.Serialize();
						dictionary2["viewProps"] = propMgr;
						return SerializerHelpers.SerializeWithoutCompressedGuids(baseSerializer, dictionary2);
					};
					if (firstTaskViewLoad)
					{
						gs.AdditionalParams["nullTaskKeys"] = ((TaskTableQueryInfo)info).NullTaskUids;
					}
					if (info.EditingEnabled && firstTaskViewLoad)
					{
						AddAssignmentPropTypeInfo(gs, projUid, info.UsePCS, sessionIdToken, calcServiceProxy);
					}
					if (gs.GridFieldMap.ContainsKey("RES_NAMES"))
					{
						HandleTaskAssignmentColumn(gs, projUid, info.EditingEnabled);
					}
					CustomizeGridSerializer(gs);
					bool flag3 = DrilldownQueryInfo.TableUidTypeMap.ContainsKey(viewManager.TableUID.Value) && DrilldownQueryInfo.TableUidTypeMap[viewManager.TableUID.Value] == ProjectTableType.Assignment;
					if ((info.EditingEnabled || (flag3 && info.EditPossible)) && gs.GridFieldMap.ContainsKey("TASK_ID"))
					{
						gs.GridFieldMap["TASK_ID"].SerializeDataValue = !flag3;
						gs.GridFieldMap["TASK_ID"].SerializeLocalizedValue = flag3;
						TurnOffAutoFilterForColumn(gs, "TASK_ID");
						if (flag3 && gs.GridColumnMap.ContainsKey("TASK_ID"))
						{
							gs.GridColumnMap["TASK_ID"].IsSortable = false;
						}
					}
					if (info.Type == ProjectTableType.Task && (gridSerializerArgs.GroupColumnNames == null || !gridSerializerArgs.GroupColumnNames.Any()))
					{
						gs.PostProcess = delegate(DataTable dt)
						{
							ComputeHierarchyUpdates(dt, gs, (TaskTableQueryInfo)info, actualSubprojectUids);
						};
					}
					if (firstTaskViewLoad && info is TaskTableQueryInfo && info.Store == DataStoreEnum.WorkingStore && !info.EditPossible && info.IsMasterProject)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendLine(PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_EDIT_NOT_SUPPORTED_MESSAGE", _context.LanguageCulture));
						stringBuilder.AppendLine();
						stringBuilder.AppendLine(PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_EDIT_NOT_SUPPORTED_MASTER_PROJECT", _context.LanguageCulture));
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						dictionary["title"] = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_EDIT_NOT_SUPPORTED_TITLE", _context.LanguageCulture);
						dictionary["message"] = stringBuilder.ToString();
						gs.AdditionalParams["editUnsupportedInPwa"] = dictionary;
					}
					if (info.EditPossible)
					{
						ULS.SendTraceTag(4784657u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Editing ENABLED in Schedule Web Part");
					}
					else
					{
						ULS.SendTraceTag(4784658u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Editing DISABLED in Schedule Web Part");
					}
					string text2 = SerializerHelpers.SerializeWithCompressedGuids(gs);
					if (string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(4784659u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Failed to return valid data for Schedule Web Part");
					}
					else
					{
						ULS.SendTraceTag(4784660u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Successfully returning valid data for Schedule Web Part");
					}
					return text2;
				}
				finally
				{
					if (calcServiceProxy != null)
					{
						((IDisposable)calcServiceProxy).Dispose();
					}
				}
			}
			catch (PcsManagerException pcsExcep)
			{
				HandlePcsManagerException("GetProjectDetailsForGridJson", projUid, pcsExcep);
			}
			catch (ScheduleWebPartException)
			{
				_context.Error.AddGeneralErrorTag(902088u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectCannotComunicateWithPCS);
			}
			ULS.SendTraceTag(4784661u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Failed to return valid data for Schedule Web Part");
			return string.Empty;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public string GetProjectInfoForCalloutJson(Guid projUid)
	{
		_context.Error.SendTraceTag(3982415u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Entering GetProjectInfoForCalloutJson: ProjUid = {0}", projUid);
		ULS.SendTraceTag(3768866u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetProjectInfoForCalloutJson called for [ProjUid={0}][SiteId={1}][ResUid={2}]", projUid, _context.Site.ID, _context.ResId);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (!GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter) && !GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.OpenProject))
		{
			_context.Error.AddGeneralErrorTag(3768867u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied, $"ResId: {_context.ResId} does not have permission {PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter} ");
			return null;
		}
		_context.Error.SendTraceTag(3982416u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "GetProjectInfoForCalloutJson: user has required perms");
		ProjectDataSet projectDataSet = _context.Dal.Operational.Project.ReadProjectInfoForCallout(projUid);
		_context.Error.SendTraceTag(3982418u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "GetProjectInfoForCalloutJson: ReadProjectInfoForCallout returned from db");
		if (projectDataSet.Tables.Count == 0 || projectDataSet.Tables[0].Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(3768897u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectDoesNotExist, projUid);
			return null;
		}
		DataRow row = projectDataSet.Tables[0].Rows[0];
		dictionary["LastPublished"] = row.GetValue<DateTime>("WPROJ_LAST_PUB");
		dictionary["WorkflowStage"] = row.GetValue<string>("WS_STAGE_NAME");
		dictionary["OwnerName"] = row.GetValue<string>("OwnerName");
		dictionary["OwnerEmail"] = row.GetValue<string>("OwnerEmail");
		dictionary["OwnerUid"] = row.GetValue<Guid?>("OwnerUid") ?? Guid.Empty;
		dictionary["CheckedOutName"] = row.GetValue<string>("CheckedOutName");
		dictionary["CheckedOutEmail"] = row.GetValue<string>("CheckedOutEmail");
		dictionary["CheckedOutUid"] = row.GetValue<Guid?>("CheckedOutUid") ?? Guid.Empty;
		dictionary["HasIssuesList"] = row.GetValue<Guid?>("WPROJ_ISSUE_LIST_NAME").HasValue;
		dictionary["HasRisksList"] = row.GetValue<Guid?>("WPROJ_RISK_LIST_NAME").HasValue;
		dictionary["HasWssSite"] = row.GetValue<Guid?>("WSTS_SERVER_UID").HasValue && row.GetValue<string>("WPROJ_STS_SUBWEB_NAME").Length != 0;
		dictionary["ActiveIssues"] = row.GetValue<int>("ActiveIssueCount");
		dictionary["ActiveRisks"] = row.GetValue<int>("ActiveRiskCount");
		_context.Error.SendTraceTag(3982419u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "GetProjectInfoForCalloutJson: Getting the project specific permissions");
		dictionary["HasShareProjectPerm"] = GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.ManageBasicProjectSecurity);
		dictionary["HasDeleteProjectPerm"] = GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.CleanupProjectServerDatabase) && GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.DeleteProject);
		_context.Error.SendTraceTag(3982420u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Leaving GetProjectInfoForCalloutJson");
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	public string GetProjectInfoForHeatmapCalloutJson(Guid projUid, double capacity, double totalEngagements, int workUnits)
	{
		_context.Error.SendTraceTag(8778191u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Entering GetProjectInfoForHeatmapCalloutJson: ProjUid = {0}", projUid);
		ULS.SendTraceTag(8778192u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetProjectInfoForHeatmapCalloutJson called for [ProjUid={0}][SiteId={1}][ResUid={2}]", projUid, _context.Site.ID, _context.ResId);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		ProjectDataSet projectDataSet = _context.Dal.Operational.Project.ReadProjectInfoForCallout(projUid);
		_context.Error.SendTraceTag(8778193u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "GetProjectInfoForHeatmapCalloutJson: ReadProjectInfoForCallout returned from db");
		TextConverter textConverter = new TextConverter(Context);
		double num = capacity - totalEngagements;
		dictionary["DifferenceValue"] = num;
		switch (workUnits)
		{
		case 0:
			textConverter.Work.DefaultFormat = WorkFormatType.Hours;
			dictionary["Difference"] = textConverter.Work.ToString(num, textConverter.Work.DefaultFormat);
			break;
		case 1:
			textConverter.Work.DefaultFormat = WorkFormatType.Days;
			dictionary["Difference"] = textConverter.Work.ToString(num, textConverter.Work.DefaultFormat);
			break;
		case 2:
			textConverter.Work.DefaultFormat = WorkFormatType.None;
			dictionary["Difference"] = textConverter.Work.ToString(num.ToString(), textConverter.Work.DefaultFormat);
			break;
		}
		if (projectDataSet == null || projectDataSet.Tables.Count == 0 || projectDataSet.Tables[0].Rows.Count == 0)
		{
			if (projUid != Guid.Empty)
			{
				_context.Error.SendTraceTag(9253889u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, $"Project UID='{projUid}' {PSErrorID.ProjectDoesNotExist}");
			}
			return Serializer.Shared.SerializeToJson((object)dictionary);
		}
		DataRow row = projectDataSet.Tables[0].Rows[0];
		dictionary["OwnerName"] = row.GetValue<string>("OwnerName");
		dictionary["OwnerEmail"] = row.GetValue<string>("OwnerEmail");
		_context.Error.SendTraceTag(8778195u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Leaving GetProjectInfoForHeatmapCalloutJson");
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	private static void CustomizeGridSerializer(GridSerializer gs)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		if (gs.GridFieldMap.ContainsKey("TASK_OUTLINE_LEVEL"))
		{
			gs.GridFieldMap["TASK_OUTLINE_LEVEL"].EditMode = (EditMode)0;
		}
		if (gs.GridFieldMap.ContainsKey("RES_INITIALS"))
		{
			gs.GridFieldMap["RES_INITIALS"].MultiValue = true;
		}
		if (gs.GridFieldMap.ContainsKey("PREDS"))
		{
			gs.GridFieldMap["PREDS"].MultiValue = true;
			gs.GridFieldMap["PREDS"].CustomComparer = new ValueComparer(TaskLink.CompareTaskLinks);
			if (gs.GridColumnMap.ContainsKey("PREDS"))
			{
				gs.GridColumnMap["PREDS"].IsSortable = false;
			}
			TurnOffAutoFilterForColumn(gs, "PREDS");
		}
	}

	public virtual int GetProjectIsPublished(Guid projectUid)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.EditProjectProperties, PSSecurityCategoryPermission.ManageResourcePlan))
		{
			_context.Error.AddGeneralErrorTag(913060402u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied, $"ResId: {_context.ResId} does not have permission {PSSecurityCategoryPermission.EditProjectProperties} ", $"ResId: {_context.ResId} does not have permission {PSSecurityCategoryPermission.ManageResourcePlan} ");
			return 0;
		}
		DataSet projectPublishRevCounters = _context.Dal.Operational.Project.GetProjectPublishRevCounters(projectUid);
		if (projectPublishRevCounters.Tables.Count == 0 || projectPublishRevCounters.Tables[0].Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(913060403u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectDoesNotExist, projectUid);
			return 0;
		}
		DataRow dataRow = projectPublishRevCounters.Tables[0].Rows[0];
		if ((int)dataRow["PROJ_CURRENT_REV_COUNTER"] != (int)dataRow["PublishedRevCounter"] && (int)dataRow["PROJ_CURRENT_REV_COUNTER"] != (int)dataRow["PublishedSummaryRevCounter"])
		{
			return 0;
		}
		return 1;
	}

	public Guid GetEnterpriseGlobalProjectUID()
	{
		DAL dal = _context.Dal;
		ProjectDal project = dal.Operational.Project;
		return project.GetEnterpriseGlobalProjectUID();
	}

	public void ForceCheckInEnterpriseGlobalProject()
	{
		Guid enterpriseGlobalProjectUID = GetEnterpriseGlobalProjectUID();
		ProjectMain.CheckinProject(_context, _context.ResId, enterpriseGlobalProjectUID, Guid.Empty, force: true, DataStoreEnum.PublishedStore);
	}

	internal static bool IsProjectSite(SPWeb web)
	{
		if (!((IEnumerable<SPFeature>)web.Features).Any((SPFeature feature) => feature.DefinitionId == WSS.WssProjectWorkspaceFeatureUid))
		{
			return ((IEnumerable)web.Lists).OfType<SPList>().Any((SPList list) => list.TemplateFeatureId == WSS.HierarchyTasksListFeatureUid);
		}
		return true;
	}

	public virtual void UpdateProjectWorkspaceAddress(Guid projectUid, string newWebName, Guid newWSSServerUID)
	{
		UpdateProjectWorkspaceAddress(projectUid, newWebName, newWSSServerUID, synchronizeSitePermissions: true);
	}

	internal void UpdateProjectWorkspaceAddress(Guid projectUid, string newWebName, Guid newWSSServerUID, bool synchronizeSitePermissions)
	{
		_context.Error.SendTraceTag(929524788u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "UpdateProjectWorkspaceAddress: Creating roles for project Uid = {0}", projectUid);
		Admin admin = new Admin(_context);
		if (!admin.TryGetWssInfoFromProjectUid(projectUid, out var _))
		{
			_context.Error.AddGeneralErrorTag(929524790u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Invalid Project UID was passed in", PSErrorID.WSSInvalidProjectUID, projectUid);
			return;
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)194, (ProjectEntity)13);
		if (newWSSServerUID == Guid.Empty)
		{
			_context.Error.SendTraceTag(929524791u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EditProjectWorkspaceAddress: Unliking workspace address for project {0}", projectUid);
			DeleteProjectWorkspaceAddress(projectUid);
		}
		else
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			WssWorkspaceAddressUpdatingEventArgs e = serverEventManager.Project.FireWssWorkspaceAddressUpdating(_context, new WssWorkspaceAddressUpdatingEventArgs(projectUid, newWebName, newWSSServerUID));
			if ((e != null && e.Cancel) || _context.Error.HasErrors)
			{
				_context.Error.SendTraceTag(1681209198u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Leaving UpdateProjectWorkspaceAddress");
				return;
			}
			SharePointWrapper sharePointWrapper = new SharePointWrapper(_context);
			if (!ValidateWorkspaceUrl(newWSSServerUID, projectUid, newWebName, sharePointWrapper, out var fullWebUrl, out var roleUsers))
			{
				return;
			}
			AddOrChangeProjectWorkspaceAddress(projectUid, newWebName, newWSSServerUID, sharePointWrapper, fullWebUrl, roleUsers, synchronizeSitePermissions);
			serverEventManager.Project.FireWssWorkspaceAddressUpdated(_context, new WssWorkspaceAddressUpdatedEventArgs(newWSSServerUID, newWebName, projectUid));
		}
		_context.Error.SendTraceTag(1681209199u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Leaving UpdateProjectWorkspaceAddress");
	}

	internal bool ValidateWorkspaceUrl(Guid newSPSiteUid, Guid projectUid, string newWebName, ISharePointWrapper SharePointHelper, out string fullWebUrl, out bool roleUsers)
	{
		WssSettingsDataSet wssSettingsDataSet = new Admin(_context).ReadWssSettings();
		ProjectSiteAdminSettings projectSiteAdminSettings = new ProjectSiteAdminSettings(wssSettingsDataSet.WssAdmin[0]);
		roleUsers = projectSiteAdminSettings.ForceSyncProjectUsersToProjectSite;
		fullWebUrl = GetWorkspaceUrl(newSPSiteUid, newWebName);
		if (projectSiteAdminSettings.ForceProjectSitesIntoSPSiteHostingProjectData)
		{
			Guid eptFromProject = _context.Dal.Project.GetEptFromProject(projectUid);
			ProjectSiteCollectionDefaultSettings projectSiteCollectionDefaultSettings = new ProjectSiteCollectionDefaultSettings(_context.Dal, eptFromProject);
			Guid siteCollectionGuid = projectSiteCollectionDefaultSettings.GetSiteCollectionGuid();
			string siteCollectionUrl = projectSiteCollectionDefaultSettings.GetSiteCollectionUrl();
			if (!SharePointHelper.CheckIfUrlIsInDefaultSiteCollection(fullWebUrl, siteCollectionGuid, siteCollectionUrl))
			{
				_context.Error.AddGeneralErrorTag(1681221684u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Web is not a child of the default site collection", PSErrorID.WSSWebIsNotUnderDefaultCollection, projectUid, fullWebUrl);
				return false;
			}
		}
		return true;
	}

	internal AdminCreateSubWeb GetProjectAutoCreateSubwebPolicy(Guid projectUid)
	{
		return (AdminCreateSubWeb)_context.Dal.Project.GetAutoCreateSubweb(projectUid);
	}

	internal void AddOrChangeProjectWorkspaceAddress(Guid projectUid, string newWebName, Guid newWSSServerUID, ISharePointWrapper spHelper, string wssServerUrl, bool roleUsers, bool synchronizeSitePermissions)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		Admin adminEntity = new Admin(_context);
		if (string.IsNullOrEmpty(newWebName))
		{
			newWebName = "/";
		}
		_context.Error.SendTraceTag(929524792u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "AddOrChangeProjectWorkspaceAddress: Updating workspace address for project {0}. New url is {1}", projectUid, wssServerUrl);
		if (!spHelper.WSSWebExists(wssServerUrl))
		{
			_context.Error.AddGeneralErrorTag(929524793u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Web does not exist", PSErrorID.WSSWebDoesNotExist, projectUid, wssServerUrl);
			return;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Expected O, but got Unknown
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Invalid comparison between Unknown and I4
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Invalid comparison between Unknown and I4
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Expected O, but got Unknown
			SPSite val = new SPSite(wssServerUrl, SPUserToken.SystemAccount);
			try
			{
				string text = ((wssServerUrl.Length != val.Url.Length) ? wssServerUrl.Substring(val.Url.Length + 1) : string.Empty);
				if (newWSSServerUID != val.ID)
				{
					newWSSServerUID = val.ID;
				}
				SPWeb val2 = val.OpenWeb(text);
				try
				{
					if (Guid.TryParse(val2.AllProperties["MSPWAPROJUID"] as string, out var result))
					{
						if (result != Guid.Empty && result != projectUid && adminEntity.TryGetWssInfoFromProjectUid(result, out var _) && ProjectWorkspaceNameExistsInPSDB(adminEntity, newWebName))
						{
							_context.Error.AddGeneralErrorTag(929524833u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Web is already linked to another project", PSErrorID.WSSSpWebAlreadyLinkedToProject, projectUid, val2.Url);
							return;
						}
					}
					else
					{
						result = Guid.Empty;
					}
					if (!SPSite.ValidateDomainCompatibility(_context.Site, val))
					{
						_context.Error.AddGeneralErrorTag(1718826545u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Project Site linking failed because the subscription ID of this site collection and the subscription of the target site collection do not match.", PSErrorID.WSSSpWebAlreadyLinkedToProject, projectUid, val2.Url);
						return;
					}
					if (!IsProjectSite(val2))
					{
						_context.Error.AddGeneralErrorTag(929524834u, ULSCat.msoulscat_PS_ProjectOperations, "Web is not a valid Project Workspace web", PSErrorID.WSSWebIsNotProjectWorkspace, projectUid, val2.Url);
						return;
					}
					UnlinkProjectFromSpWeb(projectUid, result != projectUid);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				SPWeb val3 = val.OpenWeb(text);
				try
				{
					SPSite val4 = new SPSite(_context.Site.ID, _context.UrlZone, SPUserToken.SystemAccount);
					try
					{
						AdminProjectSiteAllocator.AssociateWorkspaceWithProject(_context.Error, val3, val4, projectUid);
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
					try
					{
						if (val3.Features[WSS.WssProjectWorkspaceFeatureUid] == null)
						{
							val3.Features.Add(WSS.WssProjectWorkspaceFeatureUid);
						}
					}
					catch (Exception exception)
					{
						_context.Error.SendExceptionTag(4564736u, ULSCat.msoulscat_PS_ProjectOperations, exception);
					}
					Guid guid = Guid.Empty;
					Guid guid2 = Guid.Empty;
					foreach (SPList item in (SPBaseCollection)val3.Lists)
					{
						SPList val5 = item;
						if ((int)val5.BaseTemplate == 1100)
						{
							((SPSecurableObject)val5).ResetRoleInheritance();
							guid = val5.ID;
						}
						else if ((int)val5.BaseTemplate == 1101)
						{
							((SPSecurableObject)val5).ResetRoleInheritance();
							guid2 = val5.ID;
						}
					}
					if (val3.Features[WSS.PWSVisibilityFeatureUid] == null && val3.Features[WSS.PWSManagedFeatureUid] == null)
					{
						((StringDictionary)(object)val3.Properties)["PWAMODE_BYPASS_VALIDATION"] = "1";
						try
						{
							val3.Features.Add(WSS.PWSManagedFeatureUid);
						}
						catch (DuplicateNameException)
						{
							_context.Error.SendTraceTag(4564737u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "AddOrChangeProjectWorkspaceAddress: Project Uid={0}, new Wss Server Uid={1}, workspace Url={2}, PWSmanagedFeature is already activated.", projectUid, newWSSServerUID, val3.Url);
						}
						((StringDictionary)(object)val3.Properties).Remove("PWAMODE_BYPASS_VALIDATION");
					}
					_context.Error.SendTraceTag(929524837u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "AddOrChangeProjectWorkspaceAddress: updating Project Server DB. Project Uid={0}, new Wss Server Uid={1}, workspace Url={2}, Issues list Uid={3}, Risks list Uid={4}", projectUid, newWSSServerUID, val3.Url, guid, guid2);
					_context.Dal.Operational.Admin.UpdateDBCreateDeleteSPWeb(newWSSServerUID, newWebName, projectUid, guid, guid2, 0, 0, 0, 0, wssRemoved: false);
					try
					{
						SPList[] array = ((IEnumerable)val3.GetListsOfType((SPBaseType)1)).OfType<SPList>().ToArray();
						SPList[] array2 = array;
						foreach (SPList val6 in array2)
						{
							SPEventReceiverDefinition val7 = val6.EventReceivers.Add();
							val7.Name = "ListAddedEventReceiver";
							val7.Synchronization = (SPEventReceiverSynchronization)1;
							val7.Type = (SPEventReceiverType)10001;
							val7.SequenceNumber = 4000;
							val7.Assembly = pwaAssemblyFullName;
							val7.Class = listUpdaterClassFullName;
							val7.Update();
							val7 = val6.EventReceivers.Add();
							val7.Name = "ItemUpdatedEventReceiver";
							val7.Synchronization = (SPEventReceiverSynchronization)1;
							val7.Type = (SPEventReceiverType)10002;
							val7.SequenceNumber = 4001;
							val7.Assembly = pwaAssemblyFullName;
							val7.Class = listUpdaterClassFullName;
							val7.Update();
							val7 = val6.EventReceivers.Add();
							val7.Name = "ItemDeletedEventReceiver";
							val7.Synchronization = (SPEventReceiverSynchronization)1;
							val7.Type = (SPEventReceiverType)10003;
							val7.SequenceNumber = 4002;
							val7.Assembly = pwaAssemblyFullName;
							val7.Class = listUpdaterClassFullName;
							val7.Update();
						}
					}
					catch (Exception exception2)
					{
						_context.Error.SendExceptionTag(2434123u, ULSCat.msoulscat_PS_ProjectOperations, exception2);
					}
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
		});
		_context.Security.RunWithElevatedProjectServerPermissions(delegate
		{
			if (!_context.Error.HasErrors && synchronizeSitePermissions && roleUsers)
			{
				new Admin(_context).QueueSynchronizeMembershipForWssSite(projectUid, PSUtility.NewSequentialUid());
			}
			QueueSynchronizeProjectWorkspace(PSUtility.NewSequentialUid(), projectUid, forceFullSync: true);
		});
	}

	private static bool ProjectWorkspaceNameExistsInPSDB(Admin adminEntity, string webName)
	{
		DataSet allProjectsWSSInfo = adminEntity.GetAllProjectsWSSInfo();
		if (allProjectsWSSInfo == null || allProjectsWSSInfo.Tables[0].Rows.Count < 1)
		{
			return false;
		}
		foreach (DataRow row in allProjectsWSSInfo.Tables[0].Rows)
		{
			if (webName.Equals(PSDataTable.GetColumnAsString(row, "WPROJ_STS_SUBWEB_NAME"), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	internal void SetPwsProperties(Guid projectUid)
	{
		RunActionWithProjectWorkspaceWeb(projectUid, delegate(SPWeb web)
		{
			AdminProjectSiteAllocator.AssociateWorkspaceWithProject(_context.Error, web, _context.Site, projectUid);
		});
	}

	internal void DeleteProjectWorkspaceAddress(Guid projectUid)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		WssWorkspaceAddressDeletingEventArgs e = serverEventManager.Project.FireWssWorkspaceAddressDeleting(_context, new WssWorkspaceAddressDeletingEventArgs(projectUid));
		if ((e == null || !e.Cancel) && !_context.Error.HasErrors)
		{
			UnlinkProjectFromSpWeb(projectUid, removeOLPLinks: true);
			_context.Dal.Operational.Admin.UpdateDBCreateDeleteSPWeb(Guid.Empty, string.Empty, projectUid, Guid.Empty, Guid.Empty, 0, 0, 0, 0, wssRemoved: true);
			_context.Dal.Operational.Project.UpdateProjectMode(projectUid, mode: false);
			serverEventManager.Project.FireWssWorkspaceAddressDeleted(_context, new WssWorkspaceAddressDeletedEventArgs(projectUid));
		}
	}

	public DataTable ReadIssueAndRiskDataFromReportingStore(PWSListTemplateType templateType)
	{
		DataSet dataSet = null;
		ULS.SendTraceTag(2360258u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, $"Running ReadIssueAndRiskDataFromReportingStore for resource uid {_context.ResId}");
		switch (templateType)
		{
		case PWSListTemplateType.Issues:
			dataSet = _context.Dal.Reporting.ReportingProject.ReadResourceIssues(_context.ResId);
			break;
		case PWSListTemplateType.Risks:
			dataSet = _context.Dal.Reporting.ReportingProject.ReadResourceRisks(_context.ResId);
			break;
		default:
			_context.Error.AddGeneralErrorTag(1987733346u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "templateType", PSErrorID.GeneralRequestInvalidParameter);
			return null;
		}
		DataTable dataTable = new DataTable("GridTable", "Microsoft.Office.Project.Server");
		DataColumn dataColumn = dataTable.Columns.Add("ProjId", typeof(Guid));
		DataColumn column = dataTable.Columns.Add("ProjName", typeof(string));
		DataColumn column2 = dataTable.Columns.Add("Active", typeof(int));
		DataColumn column3 = dataTable.Columns.Add("Postponed", typeof(int));
		DataColumn column4 = dataTable.Columns.Add("Closed", typeof(int));
		dataTable.PrimaryKey = new DataColumn[1] { dataColumn };
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			Guid guid = (Guid)row["ProjId"];
			DataRow dataRow2 = dataTable.Rows.Find(guid);
			if (dataRow2 == null)
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[dataColumn] = guid;
				dataRow2[column] = row["ProjName"].ToString();
				dataRow2[column2] = 0;
				dataRow2[column3] = 0;
				dataRow2[column4] = 0;
				dataTable.Rows.Add(dataRow2);
			}
			switch (GetIssueRiskStatusNumber(row["Status"].ToString()))
			{
			case 1:
				dataRow2[column2] = (int)row["Count"];
				break;
			case 2:
				dataRow2[column3] = (int)row["Count"];
				break;
			case 3:
				dataRow2[column4] = (int)row["Count"];
				break;
			}
		}
		return dataTable;
	}

	private static int GetIssueRiskStatusNumber(string status)
	{
		string[] array = status.Split('(', ')');
		try
		{
			return (array.Length > 1) ? int.Parse(array[1], CultureInfo.InvariantCulture.NumberFormat) : 0;
		}
		catch (FormatException)
		{
			return 0;
		}
		catch (OverflowException)
		{
			return 0;
		}
	}

	public virtual DataSet GetDataForPWSWebPart(PWSWebPartViewType viewType)
	{
		DataSet dataSet = null;
		switch (viewType)
		{
		case PWSWebPartViewType.AllWorkspaces:
			dataSet = _context.Dal.Operational.Project.GetAllProjectsForPWSWebPart(_context.EncodedClaims, _context.ResId, PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter);
			break;
		case PWSWebPartViewType.OwnedWorkspaces:
			dataSet = _context.Dal.Operational.Project.GetMyProjectsForPWSWebPart(_context.ResId);
			break;
		default:
			_context.Error.AddGeneralErrorTag(929524840u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Project", PSErrorID.GeneralRequestInvalidParameter);
			break;
		}
		if (dataSet == null)
		{
			return null;
		}
		dataSet.Tables[0].Columns.Add("WSS_WORKSPACE_URL");
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			row["WSS_WORKSPACE_URL"] = GetWorkspaceUrl(row.Field<Guid>("WSTS_SERVER_UID"), row.Field<string>("WPROJ_STS_SUBWEB_NAME"));
		}
		return dataSet;
	}

	internal string GetWorkspaceUrl(Guid serverUid, string subwebName)
	{
		string text = new SharePointWrapper(_context).GetWssServerRootUrlFromWssServerUid(serverUid);
		if (string.IsNullOrEmpty(text))
		{
			text = "<unknown server>";
		}
		return SPUtility.ConcatUrls(text, subwebName ?? "");
	}

	internal string GetWorkspaceUrl(string originalUrl, Guid serverUid, string eptUrl, Guid defaultSiteServerUid, string defaultSiteCollection, string projectName)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		string wssServerRootUrlFromWssServerUid = new SharePointWrapper(_context).GetWssServerRootUrlFromWssServerUid(serverUid);
		if (string.IsNullOrEmpty(wssServerRootUrlFromWssServerUid))
		{
			wssServerRootUrlFromWssServerUid = "<unknown server>";
			return SPUtility.ConcatUrls(wssServerRootUrlFromWssServerUid, eptUrl);
		}
		string text = SPUtility.ConcatUrls(wssServerRootUrlFromWssServerUid, eptUrl);
		if (originalUrl.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			return originalUrl;
		}
		SPSite val = new SPSite(defaultSiteServerUid);
		string text2;
		try
		{
			if (string.IsNullOrEmpty(val.Url))
			{
				text2 = string.Empty;
			}
			text2 = val.Url;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (string.IsNullOrEmpty(text2))
		{
			return SPUtility.ConcatUrls("<unknown server>", defaultSiteCollection);
		}
		return GetMappedWorkspaceUrl(originalUrl, text, SPUtility.ConcatUrls(text2, defaultSiteCollection), projectName);
	}

	internal string GetMappedWorkspaceUrl(string originalUrl, string fullEptUrl, string fullDefaultSiteUrl, string projectName)
	{
		if (originalUrl.StartsWith(fullEptUrl, StringComparison.OrdinalIgnoreCase))
		{
			return originalUrl;
		}
		if (originalUrl.StartsWith(fullDefaultSiteUrl, StringComparison.OrdinalIgnoreCase))
		{
			string text = originalUrl.Substring(fullDefaultSiteUrl.Length);
			return SPUtility.ConcatUrls(fullEptUrl, text);
		}
		return SPUtility.ConcatUrls(fullEptUrl, projectName);
	}

	internal static Guid GetWorkspaceId(string workspaceUrl)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Guid workspaceId = Guid.Empty;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			try
			{
				SPSite val = new SPSite(workspaceUrl, SPUserToken.SystemAccount);
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						if (val2 != null && val2.Exists)
						{
							workspaceId = val2.ID;
						}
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
			catch
			{
				ULS.SendTraceTag(3453325u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Unable to retrieve SPWeb for {0}", workspaceUrl);
			}
		});
		return workspaceId;
	}

	public virtual DataSet PWSGetAllTasks(Guid projectUid)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			return null;
		}
		return _context.Dal.Operational.Project.PWSGetAllTasks(projectUid);
	}

	public virtual DataSet PWSGetMyTasks(Guid projectUid)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			return null;
		}
		return _context.Dal.Operational.Project.PWSGetMyTasks(projectUid, _context.ResId);
	}

	public virtual DataSet PWSGetTaskDetails(Guid projectUid, Guid taskUid)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			return null;
		}
		return _context.Dal.Operational.Project.PWSGetTaskDetails(taskUid);
	}

	public string PWSReadTaskName(Guid projectUid, Guid taskUid)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			return string.Empty;
		}
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadTaskName(taskUid);
		if (dataSet.Tables.Count != 1 || dataSet.Tables[0].Rows.Count != 1)
		{
			_context.Error.AddGeneralErrorTag(959788131u, ULSCat.msoulscat_PS_ProjectOperations, "Task not found for the project in published database.", PSErrorID.TaskNotFound);
			return null;
		}
		DataRow row = dataSet.Tables[0].Rows[0];
		return PSDataTable.GetColumnAsString(row, "TASK_NAME");
	}

	public virtual void UpdateProjectWorkspaceCounters(Guid projectUid)
	{
		RunActionWithProjectWorkspaceWeb(projectUid, delegate(SPWeb web)
		{
			int pWSListItemCount = GetPWSListItemCount(web, PWSListTemplateType.Documents);
			int pWSListItemCount2 = GetPWSListItemCount(web, PWSListTemplateType.Issues);
			int pWSListItemCount3 = GetPWSListItemCount(web, PWSListTemplateType.Risks);
			_context.Dal.Operational.Project.UpdatePWSCounters(projectUid, pWSListItemCount, pWSListItemCount2, pWSListItemCount3);
		});
	}

	private void RunActionWithProjectWorkspaceWeb(Guid projectUid, Action<SPWeb> method)
	{
		RunActionWithProjectWorkspaceWeb(_context, projectUid, method);
	}

	internal static void RunActionWithProjectWorkspaceWeb(IPlatformContext context, Guid projectUid, Action<SPWeb> method)
	{
		TryRunActionWithProjectWorkspaceWebInternal(context, projectUid, method, noThrow: false, null);
	}

	internal static bool TryRunActionWithProjectWorkspaceWeb(IPlatformContext context, Guid projectUid, Action<SPWeb> method, DataRow row = null)
	{
		return TryRunActionWithProjectWorkspaceWebInternal(context, projectUid, method, noThrow: true, row);
	}

	private static bool TryRunActionWithProjectWorkspaceWebInternal(IPlatformContext context, Guid projectUid, Action<SPWeb> method, bool noThrow, DataRow row)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		string wssFullURL = GetWSSFullUrl(context, projectUid, row);
		if (string.IsNullOrEmpty(wssFullURL))
		{
			ULS.SendTraceTag(19977945u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "TryRunActionWithProjectWorkspaceWebInternal: Skipping action because there is no workspace URL for project {0}", projectUid);
			return false;
		}
		ULS.SendTraceTag(19977946u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "TryRunActionWithProjectWorkspaceWebInternal: Attempting to open workspace web {0} to run action on project {1}", wssFullURL, projectUid);
		bool result = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			try
			{
				SPSite val = new SPSite(wssFullURL, SPUserToken.SystemAccount);
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						if (val2 != null && val2.Exists)
						{
							ULS.SendTraceTag(19977947u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "TryRunActionWithProjectWorkspaceWebInternal: Successfully opened workspace web at {0}, running action on project {1}", wssFullURL, projectUid);
							method(val2);
							ULS.SendTraceTag(19977948u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "TryRunActionWithProjectWorkspaceWebInternal: Finished running action on workspace web {0} for project {1}", wssFullURL, projectUid);
							result = true;
						}
						else
						{
							ULS.SendTraceTag(19977949u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "TryRunActionWithProjectWorkspaceWebInternal: Could not open workspace web at {0}, skipping action on project {1}", wssFullURL, projectUid);
							if (!noThrow)
							{
								string message = string.Format(CultureInfo.InvariantCulture, "TryRunActionWithProjectWorkspaceWebInternal: Workspace web {0} for specified project uid {1} was null or non-existent", new object[2] { wssFullURL, projectUid });
								throw new InvalidOperationException(message);
							}
							result = false;
						}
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
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(19977950u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "TryRunActionWithProjectWorkspaceWebInternal: Could not open SPSite associated with workspace url {0} for project {1}", wssFullURL, projectUid);
				if (noThrow)
				{
					result = false;
					return;
				}
				throw new InvalidOperationException(ex.Message, ex);
			}
		});
		return result;
	}

	private static string GetWSSFullUrl(IPlatformContext context, Guid projectUid, DataRow row)
	{
		if (row == null)
		{
			Admin admin = new Admin(context);
			if (!admin.TryGetServerRootURL(projectUid, out var wssServerRootUrl, out var webName))
			{
				context.Error.SendTraceTag(959788132u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "RunActionWithProjectWorkspaceWeb: Wss web does not exist for project {0}", projectUid);
				return null;
			}
			return wssServerRootUrl + "/" + webName;
		}
		return row["WSS_WORKSPACE_URL"] as string;
	}

	private static int GetPWSListItemCount(SPWeb web, PWSListTemplateType templateType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		int totalCount = 0;
		foreach (SPList item in (SPBaseCollection)web.Lists)
		{
			SPList val = item;
			if ((int)val.BaseTemplate != (int)templateType)
			{
				continue;
			}
			if (templateType != PWSListTemplateType.Documents)
			{
				if (!val.Fields.ContainsField("Status"))
				{
					ULS.SendTraceTag(8451652u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "GetPWSListItemCount - Skipping list without Status field : {0}", val.Title);
					continue;
				}
				SPQuery val2 = new SPQuery();
				val2.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Status\"/>";
				val2.ViewAttributes = "Scope=\"Recursive\"";
				val2.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>";
				val2.RowLimit = 2000u;
				ContentIterator contentIterator = new ContentIterator();
				try
				{
					contentIterator.ProcessListItems(val, val2, delegate(SPListItemCollection items)
					{
						totalCount += ((IEnumerable)items).Cast<SPListItem>().Count(delegate(SPListItem item)
						{
							object obj = ((SPItem)item)["Status"];
							if (obj != null)
							{
								string text = obj.ToString();
								if (!string.IsNullOrEmpty(text) && text.Contains("(1)"))
								{
									return true;
								}
							}
							return false;
						});
					}, null);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7997021u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Got exception while getting number of items from a SPWeb, exception: {0}", ex);
					throw;
				}
			}
			else
			{
				totalCount += val.ItemCount;
			}
		}
		return totalCount;
	}

	protected void UnlinkProjectFromSpWeb(Guid projectUid, bool removeOLPLinks)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		Admin admin = new Admin(_context);
		if (!admin.TryGetServerRootURL(projectUid, out var wssServerRootUrl, out var webName))
		{
			_context.Error.SendTraceTag(598556u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "UnlinkProjectFromSpWeb: could not get server root url for workspace address {0} for project {1}", wssServerRootUrl, projectUid);
			return;
		}
		string wssFullUrl = new Uri(wssServerRootUrl + "/" + webName).ToString();
		_context.Error.SendTraceTag(929524841u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "UnlinkProjectFromSpWeb: Unlinking workspace address {0} for project {1}", wssFullUrl, projectUid);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Expected O, but got Unknown
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected O, but got Unknown
			SPSite val = new SPSite(wssFullUrl, SPUserToken.SystemAccount);
			try
			{
				string text = wssFullUrl.Substring(val.Url.Length);
				string text2 = "/";
				text = text.Trim(text2.ToCharArray());
				SPWeb val2 = val.OpenWeb(text);
				try
				{
					if (val2.Exists)
					{
						List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
						foreach (SPList item in (SPBaseCollection)val2.Lists)
						{
							SPList val3 = item;
							foreach (SPEventReceiverDefinition item2 in (SPBaseCollection)val3.EventReceivers)
							{
								SPEventReceiverDefinition val4 = item2;
								if (string.Equals(val4.Assembly.Replace(" ", ""), pwaAssemblyFullName, StringComparison.OrdinalIgnoreCase) && string.Equals(val4.Class, listUpdaterClassFullName, StringComparison.OrdinalIgnoreCase))
								{
									list.Add(val4);
								}
							}
						}
						foreach (SPEventReceiverDefinition item3 in list)
						{
							item3.Delete();
						}
						if (val2.Features[WSS.PWSManagedFeatureUid] != null)
						{
							((StringDictionary)(object)val2.Properties)["PWAMODE_BYPASS_VALIDATION"] = "1";
							val2.Features.Remove(WSS.PWSManagedFeatureUid);
							((StringDictionary)(object)val2.Properties).Remove("PWAMODE_BYPASS_VALIDATION");
						}
						if (val2.Features[WSS.PWSVisibilityFeatureUid] != null)
						{
							((StringDictionary)(object)val2.Properties)["PWAMODE_BYPASS_VALIDATION"] = "1";
							val2.Features.Remove(WSS.PWSVisibilityFeatureUid);
							((StringDictionary)(object)val2.Properties).Remove("PWAMODE_BYPASS_VALIDATION");
						}
						ClearSiteProperties(val2);
					}
					else
					{
						_context.Error.SendTraceTag(959788134u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "UnlinkProjectFromSpWeb: The workspace {0} does not exist for project {1}", wssFullUrl, projectUid);
					}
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
		});
		if (removeOLPLinks)
		{
			QueueSynchronizeProjectWorkspace(PSUtility.NewSequentialUid(), projectUid, forceFullSync: true);
		}
	}

	protected void ClearSiteProperties(SPWeb web)
	{
		AdminProjectSiteAllocator.DisassociatedWorkspaceFromProjectServer(_context.Error, web);
	}

	public void FixupSubweb(Guid projUid, int revCounter)
	{
		TryRunActionWithProjectWorkspaceWeb(_context, projUid, delegate
		{
			Admin admin = new Admin(_context);
			WssSettingsDataSet wssSettingsDataSet = admin.ReadWssSettings();
			ProjectSiteAdminSettings projectSiteAdminSettings = new ProjectSiteAdminSettings(wssSettingsDataSet.WssAdmin[0]);
			if (projectSiteAdminSettings.ForceSyncProjectUsersToProjectSite)
			{
				admin.QueueSynchronizeMembershipForWssSite(projUid, PSUtility.NewSequentialUid(), revCounter);
			}
		});
	}

	internal void FixupContentTypes(Guid projUid)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId cidProjectIssue = default(SPContentTypeId);
		ref SPContentTypeId reference = ref cidProjectIssue;
		reference = new SPContentTypeId("0x0100DD9A1416BBC74a968F6E648718051133");
		SPContentTypeId cidProjectDocument = default(SPContentTypeId);
		ref SPContentTypeId reference2 = ref cidProjectDocument;
		reference2 = new SPContentTypeId("0x0101008A98423170284beeB635F43C3CF4E98B");
		RunActionWithProjectWorkspaceWeb(projUid, delegate(SPWeb web)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Expected O, but got Unknown
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Expected O, but got Unknown
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Expected O, but got Unknown
			foreach (SPList item in (SPBaseCollection)web.Lists)
			{
				SPList val = item;
				if ((int)val.BaseTemplate == 1100 || (int)val.BaseTemplate == 101)
				{
					SPContentTypeId val2 = SPContentTypeId.Empty;
					string text = string.Empty;
					foreach (SPContentType item2 in (SPBaseCollection)val.ContentTypes)
					{
						SPContentType val3 = item2;
						SPContentTypeId id = val3.Id;
						SPContentTypeId parent = ((SPContentTypeId)(ref id)).Parent;
						if ((parent == SPBuiltInContentTypeId.Issue && val3.Id != cidProjectIssue) || (parent == SPBuiltInContentTypeId.Document && val3.Id != cidProjectDocument))
						{
							val2 = val3.Id;
						}
						else if (parent != SPBuiltInContentTypeId.Folder)
						{
							text = val3.Name;
						}
					}
					if (val2 != SPContentTypeId.Empty && !string.IsNullOrEmpty(text))
					{
						SPQuery val4 = new SPQuery();
						string text2 = null;
						int num = 2000;
						while (num == 2000)
						{
							val4.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ContentType\"/>";
							val4.RowLimit = 2000u;
							val4.ViewAttributes = "Scope=\"Recursive\"";
							val4.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>";
							SPListItemCollectionPosition listItemCollectionPosition = new SPListItemCollectionPosition(text2);
							val4.ListItemCollectionPosition = listItemCollectionPosition;
							SPListItemCollection items = val.GetItems(val4);
							text2 = items.ListItemCollectionPosition.PagingInfo;
							List<SPListItem> list = new List<SPListItem>();
							foreach (SPListItem item3 in (SPBaseCollection)items)
							{
								SPListItem val5 = item3;
								((SPItem)val5)["ContentType"] = text;
								list.Add(val5);
							}
							foreach (SPListItem item4 in list)
							{
								((SPItem)item4).Update();
							}
							num = ((SPBaseCollection)items).Count;
						}
						val.ContentTypes.Delete(val2);
					}
				}
			}
		});
	}

	internal void FixupLinksField(Guid projUid)
	{
		Guid linksFieldUid = default(Guid);
		ref Guid reference = ref linksFieldUid;
		reference = new Guid("21DEA678-5F82-4916-A658-89328C8DA88D");
		RunActionWithProjectWorkspaceWeb(projUid, delegate(SPWeb web)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Invalid comparison between Unknown and I4
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Invalid comparison between Unknown and I4
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Invalid comparison between Unknown and I4
			if (web.Site.CompatibilityLevel >= 15)
			{
				List<SPField> list = new List<SPField>();
				foreach (SPList item in (SPBaseCollection)web.Lists)
				{
					SPList val = item;
					if (((int)val.BaseTemplate == 1100 || (int)val.BaseTemplate == 101 || (int)val.BaseTemplate == 1101) && val.Fields.Contains(linksFieldUid))
					{
						list.Add(val.Fields[linksFieldUid]);
					}
				}
				list.Apply(delegate(SPField field)
				{
					field.Delete();
				});
			}
		});
	}

	protected string ReadServerTimelineDataInternal(Guid timelineType)
	{
		if (!ServerTL.supportedTimelines.Contains(timelineType))
		{
			_context.Error.AddGeneralErrorTag(1574740u, ULSCat.msoulscat_PS_ProjectServerTimeline, string.Format(CultureInfo.InvariantCulture, "ReadServerTimeLineDataInternal() called with unexpected TL type {0}", new object[1] { timelineType }), PSErrorID.TimelineViewDataDoesNotExist);
			return string.Empty;
		}
		DataSet dataSet = _context.Dal.Operational.Project.ReadProjectFEProps(Guid.Empty, ServerTL.ServerTimelineUID, timelineType);
		if (dataSet.Tables[0].Rows.Count == 0)
		{
			return string.Empty;
		}
		return dataSet.Tables[0].Rows[0]["PFE_PROPERTIES"].ToString();
	}

	private HashSet<Guid> GetTLIds(string formattingXML)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		if (!string.IsNullOrEmpty(formattingXML))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(formattingXML));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (!(xmlTextReader.Name == "t") && !(xmlTextReader.Name == "ft") && !(xmlTextReader.Name == "m"))
				{
					continue;
				}
				string attribute = xmlTextReader.GetAttribute("id");
				string attribute2 = xmlTextReader.GetAttribute("onTL");
				if (string.IsNullOrEmpty(attribute) || !(attribute != "0") || string.IsNullOrEmpty(attribute2) || !(attribute2 == "1"))
				{
					continue;
				}
				try
				{
					Guid guid = new Guid(attribute);
					if (guid != Guid.Empty && !hashSet.Contains(guid))
					{
						hashSet.Add(guid);
					}
				}
				catch (FormatException exception)
				{
					_context.Error.SendExceptionTag(4548301u, ULSCat.msoulscat_PS_ProjectServerTimeline, exception, "Incorrect guid format for element name=[{0}] id=[{1}] formattingXml=[{2}]", xmlTextReader.Name, attribute, formattingXML);
					throw;
				}
			}
		}
		return hashSet;
	}

	public string ReadServerTimelineDataForJSON(Guid projUid, DataStoreEnum storeId)
	{
		string text = string.Empty;
		string candidateTLData = string.Empty;
		if (projUid == Guid.Empty)
		{
			candidateTLData = ReadServerTimelineDataInternal(ServerTL.ProjectCenterUID);
			text = "Timeline Name Placeholder";
		}
		else
		{
			ProjectDal project = GetDataStore(storeId).Project;
			DataSet dataSet = ((storeId != DataStoreEnum.PublishedStore || !ReadProjectInfoForSchedulePageWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? project.GetDefaultTimelineViewData(projUid) : project.GetDefaultTimelineViewDataWithNoLock(projUid));
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				candidateTLData = dataSet.Tables[0].Rows[0]["PFE_PROPERTIES"].ToString();
				if (TimelineConverter.TLDataLightVerificationAndCanonicalization(ref candidateTLData))
				{
					text = dataSet.Tables[0].Rows[0]["PFE_OBJECT_NAME"].ToString();
				}
				else
				{
					candidateTLData = string.Empty;
				}
			}
		}
		List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["Formatting"] = candidateTLData;
		list.Add(dictionary);
		HashSet<Guid> tLIds = GetTLIds(candidateTLData);
		if (tLIds.Count > 0)
		{
			ProjectDataSet projectDataSet = ReadProjectsForTimeline(tLIds.ToArray());
			foreach (DataRow row in projectDataSet.Project.Rows)
			{
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary2["PROJ_UID"] = _formatterConverter.ToString(row["PROJ_UID"]);
				dictionary2["TASK_CHECK_UID"] = _formatterConverter.ToString(row["TASK_CHECK_UID"]);
				dictionary2["PROJ_NAME"] = _formatterConverter.ToString(row["PROJ_NAME"]);
				dictionary2["TASK_IS_MILESTONE"] = _formatterConverter.ToString(row["TASK_IS_MILESTONE"]);
				string value = _formatterConverter.ToString(row["TASK_START_DATE"]);
				if (!string.IsNullOrEmpty(value))
				{
					dictionary2["TASK_START_DATE"] = value;
				}
				value = _formatterConverter.ToString(row["TASK_FINISH_DATE"]);
				if (!string.IsNullOrEmpty(value))
				{
					dictionary2["TASK_FINISH_DATE"] = value;
				}
				list.Add(dictionary2);
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = PSResourceManager.PSI.GetString("TIMELINESYNC_DFLT_VIEWNAME");
		}
		return text + "**!**" + Serializer.Shared.SerializeToJson((object)list);
	}

	public void UpdateServerTimelineData(Guid timelineType, string tlData)
	{
		if (ServerTL.supportedTimelines.Contains(timelineType))
		{
			try
			{
				XDocument.Parse(tlData);
				string viewname = "Server Timeline";
				_context.Dal.Operational.Project.UpdateProjectFEProps(Guid.Empty, ServerTL.ServerTimelineUID, viewname, timelineType, tlData);
				return;
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(800404u, ULSCat.msoulscat_PS_ProjectServerTimeline, ULSTraceLevel.Verbose, "Bad XML from Timeline, Guid {0}, message {1}", timelineType, ex);
				return;
			}
		}
		_context.Error.AddGeneralErrorTag(1574741u, ULSCat.msoulscat_PS_ProjectServerTimeline, string.Format(CultureInfo.InvariantCulture, "UpdateServerTimelineData() called with unexpected TL type {0}", new object[1] { timelineType }), PSErrorID.TimelineViewDataDoesNotExist);
	}

	public ProjectDataSet ReadProjectList()
	{
		ProjectDataSet projectDataSet = _context.Dal.Operational.Security.ReadProjectOwnerList();
		ProjectDataSet[] array = new ProjectDataSet[3]
		{
			_context.Dal.Operational.Project.ReadProjectList(),
			_context.Dal.Working.Project.ReadProjectList(),
			_context.Dal.Versions.Project.ReadProjectList()
		};
		ProjectDataSet projectDataSet2 = new ProjectDataSet();
		foreach (ProjectDataSet.ProjectRow item in projectDataSet.Project)
		{
			for (int i = 0; i < array.Length; i++)
			{
				ProjectDataSet.ProjectRow projectRow2 = array[i].Project.FindByPROJ_UID(item.PROJ_UID);
				if (projectRow2 != null)
				{
					ProjectDataSet.ProjectRow projectRow3 = projectDataSet2.Project.NewProjectRow();
					projectRow3.PROJ_UID = projectRow2.PROJ_UID;
					projectRow3.PROJ_NAME = projectRow2.PROJ_NAME;
					if (projectRow2.Table.Columns.Contains("PROJ_TYPE") && projectRow3.Table.Columns.Contains("PROJ_TYPE") && !projectRow2.IsNull("PROJ_TYPE"))
					{
						projectRow3.PROJ_TYPE = projectRow2.PROJ_TYPE;
					}
					projectDataSet2.Project.AddProjectRow(projectRow3);
					break;
				}
			}
		}
		return projectDataSet2;
	}

	public ProjectDataSet ReadProjectSummaries(Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum store)
	{
		_context.Error.SendTraceTag(19170134u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "ReadProjectSummaries for types ({0}) and store '{1}'.", string.Join(",", projectTypes), store);
		List<string> list = new List<string>();
		list.Add("PROJ_UID");
		list.Add("PROJ_NAME");
		list.Add("PROJ_TYPE");
		list.Add("PROJ_CHECKOUTBY");
		list.Add("PROJ_CHECKOUTDATE");
		list.Add("PROJ_SESSION_UID");
		list.Add("PROJ_SESSION_DESCRIPTION");
		list.Add("CREATED_DATE");
		list.Add("PROJ_LAST_SAVED");
		list.Add("PROJ_WINPROJ_VERSION_NUMBER");
		list.Add("WPROJ_LAST_PUB");
		list.Add("PROJ_UTILIZATION_TYPE");
		list.Add("PROJ_UTILIZATION_DATE");
		list.Add("PROJ_IDENTIFIER");
		list.Add("ENTERPRISE_PROJECT_TYPE_UID");
		list.Add("PHASE_UID");
		list.Add("STAGE_UID");
		list.Add("OPTIMIZER_DECISION");
		list.Add("PLANNER_DECISION");
		list.Add("PLANNER_START_DATE");
		list.Add("PLANNER_END_DATE");
		list.Add("WSTS_SERVER_UID");
		list.Add("WPROJ_STS_SUBWEB_NAME");
		List<string> projectSummaryFields = list;
		ProjectDataSet draftProjects = new ProjectDataSet();
		ProjectDataSet publishedProjects = new ProjectDataSet();
		Filter filter = FilterTemplateForProjectSummaryFields.GetFilter(projectTypes, projectSummaryFields);
		ReadProjectSummariesWithFilter(out draftProjects, out publishedProjects, null, projectTypes, new DataStoreEnum[1] { store }, filter.GetXml());
		return store switch
		{
			DataStoreEnum.WorkingStore => draftProjects, 
			DataStoreEnum.PublishedStore => publishedProjects, 
			_ => throw new ArgumentException("Only WorkingStore or PublishedStore are supported.", "store"), 
		};
	}

	public void ReadProjectSummariesWithFilter(out ProjectDataSet draftProjects, out ProjectDataSet publishedProjects, Guid[] projectUids, Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum[] stores, string filterXml)
	{
		draftProjects = new ProjectDataSet();
		publishedProjects = new ProjectDataSet();
		if (stores == null || stores.Length == 0 || stores.Contains(DataStoreEnum.VersionsStore) || stores.Contains(DataStoreEnum.ReportingStore) || stores.Contains(DataStoreEnum.DiagnosticStore) || stores.Contains(DataStoreEnum.TypeStore))
		{
			throw new ArgumentException("stores");
		}
		if (projectTypes == null || projectTypes.Length == 0)
		{
			throw new ArgumentException("projectTypes");
		}
		ISet<Guid> set = null;
		if (projectUids != null && projectUids.Length > 0)
		{
			set = GetSecurityTrimmedProjectIds(projectUids);
		}
		else
		{
			Security security = new Security(_context);
			Guid[] allProjectsResCanAccess = security.GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter, null);
			Guid[] allProjectsResCanAccess2 = security.GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter, null);
			Guid[] allProjectsResCanAccess3 = security.GetAllProjectsResCanAccess(PSSecurityCategoryPermission.OpenProject, null);
			set = allProjectsResCanAccess.Union(allProjectsResCanAccess2).Union(allProjectsResCanAccess3).ToSet();
		}
		if (set != null && set.Count > 0)
		{
			ReadProjectSummariesUsingFilter(out draftProjects, out publishedProjects, set, projectTypes, stores, filterXml);
			if (draftProjects != null)
			{
				ComputeWorkspaceUrlsForProjects(draftProjects);
			}
			if (publishedProjects != null)
			{
				ComputeWorkspaceUrlsForProjects(publishedProjects);
			}
		}
	}

	private ISet<Guid> GetSecurityTrimmedProjectIds(Guid[] projectUids)
	{
		IDictionary<Guid, PermissionBitmask> projectPermissions = _context.Security.GetProjectPermissions(projectUids.ToSet());
		return (from r in projectPermissions.AsEnumerable()
			where ReadProjectCategoryPermissions.Any((Guid g) => r.Value[g])
			select r.Key).ToSet();
	}

	private void ReadProjectSummariesUsingFilter(out ProjectDataSet draftProjects, out ProjectDataSet publishedProjects, ISet<Guid> actualProjectUids, Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum[] stores, string filterXml)
	{
		draftProjects = null;
		publishedProjects = null;
		Filter filter = new Filter();
		try
		{
			filter.ReadXml(XmlReader.Create(new StringReader(filterXml)));
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(17049692u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex.Message, PSErrorID.ProjectFilterInvalid);
			return;
		}
		Dictionary<string, string> tableMappings;
		using (ProjectDataSet projectDataSet = new ProjectDataSet())
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(projectDataSet.Project.TableName, FilterDal.ProjectStatusViewQuery.ViewName);
			dictionary.Add(projectDataSet.ProjectCustomFields.TableName, "MSP_PROJECT_SUMMARY_CUSTOM_FIELDS_VIEW");
			tableMappings = dictionary;
		}
		if (stores.Length == 1)
		{
			if (stores.Contains(DataStoreEnum.WorkingStore))
			{
				draftProjects = GetProjectsWithFilterDAL(DataStoreEnum.WorkingStore, actualProjectUids, filter, tableMappings);
			}
			if (stores.Contains(DataStoreEnum.PublishedStore))
			{
				publishedProjects = GetProjectsWithFilterDAL(DataStoreEnum.PublishedStore, actualProjectUids, filter, tableMappings);
			}
		}
		else
		{
			if (!stores.Contains(DataStoreEnum.WorkingStore) || !stores.Contains(DataStoreEnum.PublishedStore))
			{
				return;
			}
			publishedProjects = GetProjectsWithFilterDAL(DataStoreEnum.PublishedStore, actualProjectUids, filter, tableMappings);
			if (!KillSwitch.draftProjectsInCSOMKillSwitch_IsActivated)
			{
				draftProjects = GetProjectsWithFilterDAL(DataStoreEnum.WorkingStore, actualProjectUids, filter, tableMappings);
				return;
			}
			HashSet<Guid> allowedProjectUids = (from p in publishedProjects.Project.OfType<ProjectDataSet.ProjectRow>()
				select p.PROJ_UID).ToSet();
			filter.Criteria = null;
			filter.Options = null;
			draftProjects = GetProjectsWithFilterDAL(DataStoreEnum.WorkingStore, allowedProjectUids, filter, tableMappings);
		}
	}

	private void ComputeWorkspaceUrlsForProjects(ProjectDataSet projects)
	{
		if (projects == null)
		{
			throw new ArgumentNullException("projects");
		}
		if (projects.Project.Columns.Contains("WSTS_SERVER_UID") && projects.Project.Columns.Contains("WPROJ_STS_SUBWEB_NAME"))
		{
			SharePointWrapper spWrapper = new SharePointWrapper(_context);
			ISet<Guid> source = (from r in projects.Project.AsEnumerable()
				where r.Field<Guid?>("WSTS_SERVER_UID").HasValue
				select r.Field<Guid>("WSTS_SERVER_UID")).ToSet();
			Dictionary<Guid, string> serverUrls = source.AsEnumerable().ToDictionary((Guid uid) => uid, (Guid uid) => spWrapper.GetWssServerRootUrlFromWssServerUid(uid));
			if (!projects.Project.Columns.Contains("PROJ_WORKSPACE_FULL_URL"))
			{
				projects.Project.Columns.Add("PROJ_WORKSPACE_FULL_URL", typeof(string));
			}
			(from r in projects.Project.AsEnumerable()
				where r.Field<Guid?>("WSTS_SERVER_UID").HasValue
				where !string.IsNullOrEmpty(r.Field<string>("WPROJ_STS_SUBWEB_NAME"))
				select r).Apply(delegate(DataRow r)
			{
				r["PROJ_WORKSPACE_FULL_URL"] = SPUrlUtility.CombineUrl(serverUrls[r.Field<Guid>("WSTS_SERVER_UID")], r.Field<string>("WPROJ_STS_SUBWEB_NAME"));
			});
			projects.AcceptChanges();
		}
	}

	private ProjectDataSet GetProjectsWithFilterDAL(DataStoreEnum dataStore, ISet<Guid> allowedProjectUids, Filter logicalFilter, Dictionary<string, string> tableMappings)
	{
		_context.Error.SendTraceTag(17049693u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for ReadProjectSummariesUsingFilter {0}", dataStore);
		ProjectDataSet projectDataSet = new ProjectDataSet();
		using FilterDal.QueryState queryState = new FilterDal.QueryState(dataStore, projectDataSet, logicalFilter, projectDataSet.ProjectCustomFields.TableName, tableMappings, null, _context.EncodedClaims, _context.ResId, _context.Dal);
		string entityUidsParamName = queryState.CreateUniqueGuidArrayParameter(allowedProjectUids, DataStoreEnum.TypeStore.GetSchemaName(_context.Dal));
		queryState.Factory.AddQueryTemplate(FilterDal.ProjectStatusViewQuery.CreateInstance(dataStore, _context.Dal, entityUidsParamName));
		FilterDal filterDal = new FilterDal(_context.Dal, dataStore);
		filterDal.FillDataSet(queryState);
		return projectDataSet;
	}

	public string GetLastCreatedProjectNameOwnedByCurrentUser()
	{
		DataSet dataSet = _context.Dal.Operational.Project.ReadLastCreatedProjNameByOwner(_context.ResId);
		if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			return dataSet.Tables[0].Rows[0].Field<string>("PROJ_NAME");
		}
		return string.Empty;
	}

	public void AcquireNextRevisionCounter(Guid projUid, out int revRank, out int revCount)
	{
		revCount = 0;
		revRank = 0;
		_context.Dal.Working.Project.AcquireNextRevisionCounter(projUid, out revRank, out revCount);
	}

	public static void SetCurrentProjectRevisionCounter(IPlatformContext context, Guid projUid, int revRank, int revCount)
	{
		context.Dal.Working.Project.SetCurrentProjectRevisionCounter(projUid, revCount, revRank);
	}

	public static void AcquireNextRevisionCounter(IPlatformContext context, Guid projUid, out int revRank, out int revCount)
	{
		revCount = 0;
		revRank = 0;
		context.Dal.Working.Project.AcquireNextRevisionCounter(projUid, out revRank, out revCount);
	}

	public void QueueSynchronizeProjectWorkspace(Guid jobUid, Guid projectUid, bool forceFullSync)
	{
		_context.Error.SendTraceTag(930112354u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "[RDS] QueueSynchronizeProjectWorkspace: Entering PSI method. Project Uid={0}", projectUid);
		if (!GetSecurityWorkerObject().CheckUserProjectPermission(projectUid, PSSecurityCategoryPermission.PublishProject))
		{
			_context.Error.AddGeneralErrorTag(930112355u, ULSCat.msoulscat_PS_ProjectReporting, "Project", PSErrorID.GeneralSecurityAccessDenied, $"User:{_context.ResId} without project publish permission tries to synchronize the WSS data in RDB");
			return;
		}
		bool flag = false;
		try
		{
			QueueSystem.SendSynchronizeProjectWorkspaceMessage(jobUid, _context, projectUid, forceFullSync);
		}
		catch (CorrelationBlockedException)
		{
			_context.Error.SendTraceTag(4564738u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Synchronize project workspace encountered correlationBlockedException. Cancelling the correlation: projectUID: {0}", projectUid);
			flag = true;
			_context.Error.ClearAllErrors();
		}
		if (flag)
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			queueSystem.CancelCorrelation(projectUid, cancelSendIncompleteJobs: false, cancelProcessingJobs: false);
			QueueSystem.SendSynchronizeProjectWorkspaceMessage(jobUid, _context, projectUid, forceFullSync);
		}
	}

	public void QueueSynchronizeSPList(Guid jobUid, Guid projectUid, PWSListTemplateType templateType)
	{
		_context.Error.SendTraceTag(1987733347u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "[RDS] QueueSynchronizeSPList: Entering PSI method. Project Uid={0}", projectUid);
		if (templateType == PWSListTemplateType.Issues || templateType == PWSListTemplateType.Risks || templateType == PWSListTemplateType.Documents)
		{
			QueueSystem.SendSynchronizeSPList(jobUid, _context, projectUid, templateType);
		}
		else
		{
			_context.Error.AddGeneralErrorTag(1987733351u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "templateType", PSErrorID.GeneralRequestInvalidParameter);
		}
	}

	public ProjectDataSet ReadPublishableProjectList()
	{
		return _context.Dal.Operational.Project.ReadPublishableProjects(_context.EncodedClaims, _context.ResId);
	}

	public int ReadProjectCount()
	{
		return _context.Dal.Project.ReadProjectCount();
	}

	public ProjectDataSet ReadProjectListForTimeline()
	{
		ProjectDataSet projectDataSet = _context.Dal.Operational.Project.ReadProjectList();
		IDictionary<Guid, object> dictionary = PSDBUtility.SetFromEnumerable(new Security(_context).GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter, null));
		for (int num = projectDataSet.Project.Rows.Count - 1; num >= 0; num--)
		{
			if (!dictionary.ContainsKey(projectDataSet.Project[num].PROJ_UID))
			{
				projectDataSet.Project.RemoveProjectRow(projectDataSet.Project[num]);
			}
		}
		return projectDataSet;
	}

	public void SaveTasksForTimeline(Guid projectUid, string viewName, string tlViewData)
	{
		if (!GetSecurityWorkerObject().CheckUserObjectPermission(projectUid, PSSecurityObjectType.Project, PSSecurityCategoryPermission.SaveProject))
		{
			_context.Error.AddGeneralErrorTag(1049868u, ULSCat.msoulscat_PS_ProjectServerTimeline, "Project", PSErrorID.GeneralSecurityAccessDenied, $"ResId: {_context.ResId} does not have permission {PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter} ");
			return;
		}
		try
		{
			_context.Dal.Working.Project.SaveTimelineViewData(projectUid, viewName, tlViewData, projPublishedAndCheckedin: false);
		}
		catch (SqlException exception)
		{
			_context.Error.SendExceptionTag(1054292u, ULSCat.msoulscat_PS_ProjectServerTimeline, exception, "Can't save XML from Timeline, Project Guid {0}", projectUid);
			throw;
		}
	}

	public ProjectDataSet ReadProjectsForTimeline(Guid[] projectsUid)
	{
		ProjectDataSet projectDataSet = _context.Dal.Operational.Project.ReadProjectsForTimeline(projectsUid.ToSet());
		Guid? guid = null;
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (DataRow row in projectDataSet.Project.Rows)
		{
			guid = row["TASK_CHECK_UID"] as Guid?;
			if (guid.HasValue)
			{
				hashSet.Add(guid.Value);
			}
		}
		IDictionary<Guid, PermissionBitmask> projectPermissions = _context.Security.GetProjectPermissions(hashSet);
		foreach (DataRow row2 in projectDataSet.Project.Rows)
		{
			guid = row2["TASK_CHECK_UID"] as Guid?;
			if (!guid.HasValue || !projectPermissions.ContainsKey(guid.Value) || !projectPermissions[guid.Value][PSSecurityCategoryPermission.OpenProject])
			{
				row2.Delete();
			}
		}
		projectDataSet.Project.AcceptChanges();
		return projectDataSet;
	}

	public DataSet ReadTasksForTimeline(Guid projectUid, string viewName, int storeId)
	{
		if (!GetSecurityWorkerObject().CheckUserObjectPermission(projectUid, PSSecurityObjectType.Project, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			_context.Error.AddGeneralErrorTag(846868532u, ULSCat.msoulscat_PS_ProjectServerTimeline, "Project", PSErrorID.GeneralSecurityAccessDenied, $"ResId: {_context.ResId} does not have permission {PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter} ");
			return null;
		}
		ProjectDal project = GetDataStore((DataStoreEnum)storeId).Project;
		DataSet dataSet = new DataSet();
		DataSet timelineViewData = project.GetTimelineViewData(projectUid, viewName);
		if (timelineViewData.Tables.Count != 0)
		{
			if (timelineViewData.Tables[0].Rows.Count == 0)
			{
				DataRow dataRow = timelineViewData.Tables[0].NewRow();
				dataRow["PFE_PROPERTIES"] = string.Empty;
				timelineViewData.Tables[0].Rows.Add(dataRow);
			}
			else
			{
				string candidateTLData = timelineViewData.Tables[0].Rows[0]["PFE_PROPERTIES"].ToString();
				if (!TimelineConverter.TLDataLightVerificationAndCanonicalization(ref candidateTLData))
				{
					candidateTLData = string.Empty;
				}
				timelineViewData.Tables[0].Rows[0][0] = candidateTLData;
				timelineViewData.AcceptChanges();
			}
			DataTable dataTable = timelineViewData.Tables[0].Clone();
			dataTable.TableName = "ViewData";
			dataTable.ImportRow(timelineViewData.Tables[0].Rows[0]);
			dataSet.Tables.Add(dataTable);
		}
		DataSet projectsEarliestAndLatestDates = project.GetProjectsEarliestAndLatestDates(projectUid);
		if (projectsEarliestAndLatestDates.Tables.Count != 0)
		{
			if (projectsEarliestAndLatestDates.Tables[0].Rows.Count == 0)
			{
				DataRow row = projectsEarliestAndLatestDates.Tables[0].NewRow();
				projectsEarliestAndLatestDates.Tables[0].Rows.Add(row);
			}
			DataTable dataTable2 = projectsEarliestAndLatestDates.Tables[0].Clone();
			dataTable2.TableName = "ProjectLifetimeData";
			dataTable2.Columns["EARLIEST"].DateTimeMode = DataSetDateTime.Unspecified;
			dataTable2.Columns["LATEST"].DateTimeMode = DataSetDateTime.Unspecified;
			dataTable2.ImportRow(projectsEarliestAndLatestDates.Tables[0].Rows[0]);
			dataSet.Tables.Add(dataTable2);
		}
		return dataSet;
	}

	public DataSet ReadProjectsFiltered(string filter)
	{
		filter = PSDBUtility.EscapeWildcardChars(filter);
		return _context.Dal.Operational.Project.ReadProjectsFiltered("%" + filter + "%");
	}

	public DataSet GuidsToNames(Guid[] resGuids)
	{
		return _context.Dal.Operational.Project.GuidsToNames(resGuids.ToSet());
	}

	public Guid GetEnterpriseStandardCalendarUid()
	{
		Guid guid = Guid.Empty;
		CalendarTableDataSet enterpriseStandardCalendar = _context.Dal.Operational.Project.GetEnterpriseStandardCalendar();
		if (enterpriseStandardCalendar != null && enterpriseStandardCalendar.Calendars.Count > 0)
		{
			guid = enterpriseStandardCalendar.Calendars[0].CAL_UID;
		}
		ULS.ShipAssertTag(1667327026u, ULSCat.msoulscat_PS_ProjectOperations, guid != Guid.Empty, "Failed to get the Enterprise Global's Standard Calendar");
		return guid;
	}

	public ImportResult[] QueueImportTaskLists(TaskListImportInfo[] taskListImportInfo)
	{
		if (taskListImportInfo == null)
		{
			throw new ArgumentNullException("taskListImportInfo");
		}
		ImportResult[] array = new ImportResult[taskListImportInfo.Length];
		List<PSErrorID> list = new List<PSErrorID>();
		ProjectDataSet projectDataSet = _context.Dal.Operational.Project.ReadProjectList();
		HashSet<string> projectNamesEncountered = (from r in projectDataSet.Project.OfType<ProjectDataSet.ProjectRow>()
			select r.PROJ_NAME.ToLowerInvariant()).ToSet();
		for (int num = 0; num < taskListImportInfo.Length; num++)
		{
			array[num].JobUid = QueueImportTaskList(taskListImportInfo[num], list, projectNamesEncountered);
			array[num].ErrorList = list.ToArray();
			list.Clear();
		}
		return array;
	}

	private Guid QueueImportTaskList(TaskListImportInfo info, List<PSErrorID> errorsEncountered, ISet<string> projectNamesEncountered)
	{
		Guid guid = ((info.ProjectUniqueId == default(Guid)) ? PSUtility.NewSequentialUid() : info.ProjectUniqueId);
		Guid guid2 = PSUtility.NewSequentialUid();
		if (info.ProjectName.Length > Microsoft.Office.Project.Server.Library.Project.MAX_PROJECT_NAME_LEN)
		{
			errorsEncountered.Add(PSErrorID.ProjectNameTooLong);
		}
		if (info.ProjectName.IndexOfAny(Microsoft.Office.Project.Server.Library.Project.InvalidCharacters()) != -1)
		{
			errorsEncountered.Add(PSErrorID.ProjectNameInvalid);
		}
		if (projectNamesEncountered.Contains(info.ProjectName.ToLowerInvariant()))
		{
			errorsEncountered.Add(PSErrorID.ProjectNameAlreadyExists);
		}
		if (string.IsNullOrEmpty(info.ProjectName))
		{
			errorsEncountered.Add(PSErrorID.ProjectNameMissing);
		}
		if (errorsEncountered.Count > 0)
		{
			return Guid.Empty;
		}
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ProjectImportTaskList, QueueConstants.QueueMsgPriority.MediumLowPriority, guid, guid2);
			queueSender.Send(new ProjectImportTaskListMessage(guid, info));
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1414285u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex, "Caught an exception enqueuing the ProjectImportTaskList job!  WebUID: {0}, ListUID: {1}, ProjectUID: {2}, Project Name: {3}, JobUID: {4}", info.WebUniqueId, info.ListUniqueId, guid, PIIUtility.FormatForPIIScrub(info.ProjectName), guid2);
			throw;
		}
		projectNamesEncountered.Add(info.ProjectName);
		return guid2;
	}

	public string[] MakeProjectNamesUnique(string[] projectNames)
	{
		if (projectNames.Length == 0)
		{
			return projectNames;
		}
		List<string> list = new List<string>();
		ProjectDataSet projectDataSet = _context.Dal.Operational.Project.ReadProjectList();
		foreach (ProjectDataSet.ProjectRow item in projectDataSet.Project)
		{
			list.Add(item.PROJ_NAME.ToLowerInvariant());
		}
		int num = 0;
		string text = projectNames[0];
		int num2 = 1;
		string format = PSResourceManager.PSI.GetString("IMPORT_FORMAT_MAKEUNIQUE");
		while (num < projectNames.Length)
		{
			if (list.Contains(text.ToLowerInvariant()))
			{
				text = string.Format(format, projectNames[num], num2++);
				continue;
			}
			for (int i = 0; i < num; i++)
			{
				if (projectNames[i].Contains(text.ToLowerInvariant()))
				{
					text = string.Format(format, projectNames[num], num2++);
				}
			}
			projectNames[num] = text;
			num++;
			if (num < projectNames.Length)
			{
				text = projectNames[num];
			}
			num2 = 1;
		}
		return projectNames;
	}

	public bool IsMasterProject(Guid projectUid)
	{
		DataSet projectInfo = _context.Dal.Working.Project.GetProjectInfo(projectUid);
		if (projectInfo == null || projectInfo.Tables == null || projectInfo.Tables.Count == 0 || projectInfo.Tables[0].Rows == null || projectInfo.Tables[0].Rows.Count == 0)
		{
			return false;
		}
		DataRow row = projectInfo.Tables[0].Rows[0];
		return row.Field<int>("PROJ_IS_MASTER_PROJECT") == 1;
	}

	public void GetProjectVisibilityInformation(Guid projectUid, out bool isProjectInVisMode, out bool hasMppInDocLib)
	{
		hasMppInDocLib = HasMppInDocLib(projectUid, out isProjectInVisMode);
	}

	public bool IsProjectInVisibilityMode(Guid projectUid)
	{
		if (projectUid == Guid.Empty)
		{
			return false;
		}
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.OpenProject, projectUid))
		{
			return false;
		}
		return IsProjectInVisibilityMode(_context, projectUid);
	}

	internal static bool IsProjectInVisibilityMode(IPlatformContext context, Guid projectUid, DataRow row = null)
	{
		bool inVisibilityMode = false;
		TryRunActionWithProjectWorkspaceWeb(context, projectUid, delegate(SPWeb workspaceWeb)
		{
			inVisibilityMode = workspaceWeb.Features[WSS.PWSVisibilityFeatureUid] != null;
		}, row);
		return inVisibilityMode;
	}

	internal bool IsTaskSyncSettingTurnedOn(Guid projectUid)
	{
		return _context.Dal.Project.GetTaskListSyncFlag(projectUid);
	}

	public bool HasMppInDocLib(Guid projectUID)
	{
		bool hasMppInDocLib = false;
		TryRunActionWithProjectWorkspaceWeb(_context, projectUID, delegate(SPWeb web)
		{
			hasMppInDocLib = AdminProjectSiteAllocator.HasMppInDocLib(web);
		});
		return hasMppInDocLib;
	}

	internal bool HasMppInDocLib(Guid projectUID, out bool inVisibilityMode, DataRow row = null)
	{
		bool fInVisibilityMode = false;
		bool hasMppInDocLib = false;
		TryRunActionWithProjectWorkspaceWeb(_context, projectUID, delegate(SPWeb web)
		{
			fInVisibilityMode = web.Features[WSS.PWSVisibilityFeatureUid] != null;
			if (fInVisibilityMode)
			{
				hasMppInDocLib = AdminProjectSiteAllocator.HasMppInDocLib(web);
			}
		}, row);
		inVisibilityMode = fInVisibilityMode;
		return hasMppInDocLib;
	}

	internal bool IsProjectSiteAlreadyInUse(SPWeb web, out Guid projUidForWeb)
	{
		if (!GetMatchingProjectDataForWorkspace(_context.Site.ID, web, out projUidForWeb, out var pwaUrlForWeb))
		{
			return false;
		}
		Admin admin = new Admin(_context);
		if (!admin.TryGetWssInfoFromProjectUid(projUidForWeb, out var projectDataSet))
		{
			ULS.SendTraceTag(1454863u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "The site {0} used to be the workspace for project {1} in the Project Server instance at {2}, but it no longer is.", web.Url, projUidForWeb, pwaUrlForWeb);
			return false;
		}
		DataRow row = projectDataSet.Tables[0].Rows[0];
		SharePointWrapper sharePointWrapper = new SharePointWrapper(_context);
		Guid? guid = row.Field<Guid?>("WSTS_SERVER_UID");
		if (!guid.HasValue)
		{
			ULS.SendTraceTag(2360843u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Project {0} is no longer associated with workspace", projUidForWeb);
			return false;
		}
		Uri wssVirtualServerUriObjectFromWssServerUid = sharePointWrapper.GetWssVirtualServerUriObjectFromWssServerUid(guid.Value);
		string spWebUrl = SPUtility.ConcatUrls(sharePointWrapper.GetWssServerRootUrlFromUriObject(wssVirtualServerUriObjectFromWssServerUid), row.Field<string>("WPROJ_STS_SUBWEB_NAME") ?? "");
		return IsWebStillValidWorkspace(_context, web, projUidForWeb, pwaUrlForWeb, spWebUrl);
	}

	internal static bool GetMatchingProjectDataForWorkspace(Guid currentSiteId, SPWeb web, out Guid projUidForWeb, out string pwaUrlForWeb)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		pwaUrlForWeb = null;
		if (!Guid.TryParse(web.AllProperties["MSPWAPROJUID"] as string, out projUidForWeb))
		{
			return false;
		}
		pwaUrlForWeb = web.AllProperties["PWAURL"] as string;
		if (string.IsNullOrEmpty(pwaUrlForWeb))
		{
			ULS.ShipAssertTag(1454860u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, !string.IsNullOrEmpty(pwaUrlForWeb), "Web at {0} has a Project UID ({1}) but no PWA URL.  Assuming that the web is not a workspace.", web.Url, projUidForWeb);
			return false;
		}
		try
		{
			SPSite val = new SPSite(pwaUrlForWeb);
			try
			{
				if (val.ID != currentSiteId)
				{
					ULS.SendTraceTag(1454861u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "The site {0} appears to be the workspace for project {1} in the Project Server instance at {2}.  If that's not true, clear the {3} and {4} properties on the site.", web.Url, projUidForWeb, pwaUrlForWeb, "PWAURL", "MSPWAPROJUID");
					return true;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1454862u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "The site {0} appears to be the workspace for project {1} in the Project Server instance at {2}, but {2} can't be resolved.  Assuming it's gone.", web.Url, projUidForWeb, pwaUrlForWeb);
			return false;
		}
		return true;
	}

	internal static bool IsWebStillValidWorkspace(IPlatformContext context, SPWeb web, Guid projUidForWeb, string pwaUrlForWeb, string spWebUrl)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		try
		{
			SPSite val = new SPSite(spWebUrl);
			try
			{
				if (val.ID != web.Site.ID)
				{
					return false;
				}
				SPWeb val2 = val.PJOpenWeb();
				try
				{
					if (val2 != null && val2.Exists && web.ID == val2.ID)
					{
						return true;
					}
					return false;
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
		catch (SPException)
		{
			ULS.SendTraceTag(1454865u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "The site {0} used to be the workspace for project {1} in the Project Server instance at {2} but project {1} is now using {3}, which can't be resolved.  Assuming {0} is not a workspace.", web.Url, projUidForWeb, pwaUrlForWeb, spWebUrl);
			return false;
		}
	}

	internal static bool IsProjectIdentifierAvailable(IPlatformContext context, ProjectDataSet projDS)
	{
		return projDS.Project.HasColumn("PROJ_IDENTIFIER");
	}

	public string GetProjectInfoforTextConvertor(string projectUid)
	{
		Guid projUid = new Guid(projectUid);
		Guid[] categoryPermissionUids = new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ManageResourcePlan
		};
		if (!_context.Security.AccessCheckProjectAnyOf(categoryPermissionUids, projUid))
		{
			_context.Error.AddGeneralErrorTag(36500616u, ULSCat.msoulscat_PS_ProjectOperations, "GetProjectInfoforTextConvertor", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		ProjectDataSet projectInfo = _context.Dal.Working.Project.GetProjectInfo(projUid);
		if (projectInfo == null || projectInfo.Tables == null || projectInfo.Tables.Count == 0 || projectInfo.Tables[0].Rows == null || projectInfo.Tables[0].Rows.Count == 0)
		{
			return null;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		DataRow dataRow = projectInfo.Tables[0].Rows[0];
		dictionary["PROJ_UID"] = dataRow["PROJ_UID"];
		dictionary["PROJ_OPT_CALC_ACT_COSTS"] = dataRow["PROJ_OPT_CALC_ACT_COSTS"];
		dictionary["PROJ_OPT_CURRENCY_CODE"] = dataRow["PROJ_OPT_CURRENCY_CODE"];
		dictionary["PROJ_OPT_MINUTES_PER_DAY"] = dataRow["PROJ_OPT_MINUTES_PER_DAY"];
		dictionary["PROJ_OPT_MINUTES_PER_WEEK"] = dataRow["PROJ_OPT_MINUTES_PER_WEEK"];
		dictionary["PROJ_OPT_DAYS_PER_MONTH"] = dataRow["PROJ_OPT_DAYS_PER_MONTH"];
		dictionary["PROJ_OPT_DEF_START_TIME"] = dataRow["PROJ_OPT_DEF_START_TIME"];
		dictionary["PROJ_OPT_DEF_FINISH_TIME"] = dataRow["PROJ_OPT_DEF_FINISH_TIME"];
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	public ProjectCenterDataSet ReadPDPIntrinsicAndCustomFieldsForProject(Guid projectUid, Guid[] propUids, Guid pdpUid, Guid webPartUid)
	{
		if (!GetSecurityWorkerObject().CheckUserProjectPermission(projectUid, PSSecurityCategoryPermission.OpenProject))
		{
			_context.Error.AddGeneralErrorTag(1819948088u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		bool isCheckedOutByYouInThisSession;
		DAL.StoreDal dalStore = GetDalStore(projectUid, out isCheckedOutByYouInThisSession);
		ProjectCenterDataSet projectCenterDataSet = dalStore.Project.ReadPDPIntrinsicAndCustomFieldValues(projectUid, propUids.ToSet());
		if (isCheckedOutByYouInThisSession)
		{
			MergePendingPDPChanges.GetInstance(projectUid, pdpUid, webPartUid, _context).MergeChanges(projectCenterDataSet);
		}
		return projectCenterDataSet;
	}

	private DAL.StoreDal GetDalStore(Guid projectUid, out bool isCheckedOutByYouInThisSession)
	{
		PDPDataProvider pDPDataProvider = new PDPDataProvider(_context, projectUid);
		ProjectCheckedOutDataSet checkedOutDS = pDPDataProvider.CheckedOutDS;
		isCheckedOutByYouInThisSession = checkedOutDS.CheckedOut.Count > 0 && !checkedOutDS.CheckedOut[0].IsPROJ_SESSION_UIDNull() && !checkedOutDS.CheckedOut[0].IsPROJ_CHECKOUTBYNull() && checkedOutDS.CheckedOut[0].PROJ_CHECKOUTBY == _context.ResId && checkedOutDS.CheckedOut[0].PROJ_SESSION_UID == ProjectDetailPages.PDP_SESSION_GUID;
		return isCheckedOutByYouInThisSession ? _context.Dal.Working : _context.Dal.Operational;
	}

	internal bool ValidateBeforeReadPDPIntrinsicAndCustomFieldsForProject(Guid projectUid, Guid pdpUid, Guid webPartUid, out DAL.StoreDal dalStore, out bool isCheckedOutByYouInThisSession)
	{
		dalStore = _context.Dal.Operational;
		isCheckedOutByYouInThisSession = false;
		if (!GetSecurityWorkerObject().CheckUserProjectPermission(projectUid, PSSecurityCategoryPermission.OpenProject))
		{
			_context.Error.AddGeneralErrorTag(2381466u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		dalStore = GetDalStore(projectUid, out isCheckedOutByYouInThisSession);
		return true;
	}

	internal ProjectCenterDataSet AfterBatchReadPDPIntrinsicAndCustomFieldsForProject(Guid projectUid, Guid pdpUid, Guid webPartUid, bool isCheckedOutByYouInThisSession, Guid pendingJobUid, ProjectCenterDataSet pds)
	{
		if (isCheckedOutByYouInThisSession)
		{
			MergePendingPDPChanges.GetInstance(projectUid, pdpUid, webPartUid, _context).MergeChanges(pds, pendingJobUid);
		}
		return pds;
	}

	public void QueueUpdatePDPProjectCF(ProjectDataSet inDataSet, Guid pdpUid, Guid webPartUid)
	{
		Guid guid = Guid.Empty;
		if (inDataSet != null && inDataSet.Project != null && inDataSet.Project.Count > 0)
		{
			guid = inDataSet.Project[0].PROJ_UID;
		}
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.EditProjectProperties, guid) && !_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, guid))
		{
			_context.Error.AddGeneralErrorTag(1819948089u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		Guid guid2 = _context.Dal.Working.Project.GetprojectUidFromProjectName(inDataSet.Project[0].PROJ_NAME);
		if (!guid2.Equals(Guid.Empty) && !guid2.Equals(guid))
		{
			_context.Error.AddGeneralErrorTag(1819948129u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNameAlreadyExists, inDataSet.Project[0].PROJ_NAME);
			return;
		}
		ProjectMain.VerifyProjectCheckedOut(_context, _context.ResId, guid, DataStoreEnum.WorkingStore);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ProjectDataSet projectDataSet = null;
		projectDataSet = ((!Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS)) ? ProjectMain.GetDeltaFromDataset(inDataSet, _context, nullOutReadonly: true) : ProjectMain.GetDeltaFromDataset(inDataSet, _context, nullOutReadonly: false));
		if (!ProjectMain.HasData(_context, projectDataSet))
		{
			return;
		}
		bool flag = false;
		if (projectDataSet.Project.Count > 0 && projectDataSet.Project[0].RowState == DataRowState.Modified && !projectDataSet.Project[0].IsPROJ_INFO_START_DATENull() && !projectDataSet.Project[0].PROJ_INFO_START_DATE.Equals(projectDataSet.Project[0]["PROJ_INFO_START_DATE", DataRowVersion.Original]))
		{
			flag = true;
		}
		if (VerifyRowState(projectDataSet, 18))
		{
			_context.Error.AddGeneralErrorTag(1819948130u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralOnlyUpdatesAllowed);
			return;
		}
		Guid guid3 = PSUtility.NewSequentialUid();
		ProjectDal.SetReadOnlyColumns(projectDataSet.Project, new ProjectDataSet.ProjectDataTable());
		bool validateRequiredFields = _validateRequiredFields;
		_validateRequiredFields = false;
		try
		{
			if (!IsValidData(guid, projectDataSet, isNew: false))
			{
				return;
			}
		}
		finally
		{
			_validateRequiredFields = validateRequiredFields;
		}
		EnsureProjectIsNotLoadedInPcs(guid);
		object message = ((!flag) ? new ProjectUpdateMessage(projectDataSet, guid, ProjectMain.SSPCalcMode.CustomFieldFormula) : ((!Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS)) ? ((object)new ProjectUpdate2Message(inDataSet, guid, ProjectDetailPages.PDP_SESSION_GUID)) : ((object)new ProjectUpdateWithPCSMessage(projectDataSet, guid, ProjectDetailPages.PDP_SESSION_GUID, ProjectMain.SSPCalcMode.FullCalc))));
		_context.Dal.Working.Project.UpdatePDPQueueJobUid(guid, pdpUid, webPartUid, guid3);
		ProjectQueueSender.ProcessMessage(_context, guid, QueueConstants.QueueMsgType.ProjectUpdate, message, new JobTicket(guid3, _context.TrackingId, guid));
		QueuePublishSummary(PSUtility.NewSequentialUid(), guid);
	}

	public void QueueUpdatePDPProjectVisibilityMode(Guid jobUid, Guid projectUid, ProjectDataSet dataset)
	{
		bool validateRequiredFields = _validateRequiredFields;
		_validateRequiredFields = false;
		Guid sessionUid = PSUtility.NewSequentialUid();
		try
		{
			CheckOutProject(projectUid, sessionUid, "Queue Update Visibility Mode");
			if (!_context.Error.HasErrors)
			{
				QueueUpdateProjectNoScheduling(jobUid, sessionUid, dataset);
				QueuePublish(jobUid, projectUid, fullPublish: false, string.Empty);
				QueueCheckInProject(jobUid, projectUid, force: false, sessionUid, "Queue Update Visibility Mode");
			}
		}
		finally
		{
			_validateRequiredFields = validateRequiredFields;
		}
	}

	public void UpdateLastPDPSaved(Guid projectUid, Guid pdpUid)
	{
		if (_context.Security.AccessCheckProject(PSSecurityCategoryPermission.EditProjectProperties, projectUid) || _context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectUid))
		{
			_context.Dal.Working.Project.UpdatePDPQueueJobUid(projectUid, pdpUid, pdpUid, null);
		}
	}

	public DataSet ReadLastPdpSavedAndCheckinStatus(Guid projectUid, bool includePDPStatus)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ReadLastPdpSavedAndCheckinStatus", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			PDPDataProvider pDPDataProvider = new PDPDataProvider(_context, projectUid);
			QueueStatusDataSet queueStatus = pDPDataProvider.QueueStatus;
			DataSet dataSet = new DataSet("ProjectStatusDataSet");
			DataTable dataTable = dataSet.Tables.Add("AmountOfWorkTable", "Microsoft.Office.Project.Server");
			DataColumn column = dataTable.Columns.Add("Canceled", typeof(bool));
			DataColumn column2 = dataTable.Columns.Add("Remaining", typeof(int));
			DataRow dataRow = dataTable.NewRow();
			List<QueueStatusDataSet.StatusRow> source = (from r in queueStatus.Status.Rows.OfType<QueueStatusDataSet.StatusRow>()
				where PDPQueueUtil.MessagesUsedInSaving.Contains((QueueConstants.QueueMsgType)r.MessageType)
				select r).ToList();
			dataRow[column2] = source.Count((QueueStatusDataSet.StatusRow r) => PDPQueueUtil.StatesThatIndicateSaving.Contains(GetJobState(r)));
			QueueStatusDataSet.StatusRow statusRow = (from r in source
				where PDPQueueUtil.StatesThatIndicateCanceling.Contains(GetJobState(r))
				orderby r.QueuePosition descending, r.GroupPriority descending
				select r).FirstOrDefault();
			dataRow[column] = statusRow != null && GetJobState(statusRow) != QueueConstants.JobState.Success;
			dataTable.Rows.Add(dataRow);
			DataTable dataTable2 = dataSet.Tables.Add("ProjectStatusTable", "Microsoft.Office.Project.Server");
			DataColumn column3 = dataTable2.Columns.Add("Operation", typeof(int));
			DataColumn column4 = dataTable2.Columns.Add("PDPUid", typeof(Guid));
			if (includePDPStatus)
			{
				List<QueueStatusDataSet.StatusRow> source2 = (from r in queueStatus.Status.Rows.OfType<QueueStatusDataSet.StatusRow>()
					where PDPQueueUtil.MessagesUsedInPDPStatus.Contains((QueueConstants.QueueMsgType)r.MessageType) && PDPQueueUtil.StatesThatIndicatePDPStatus.Contains(GetJobState(r))
					select r).ToList();
				if (source2.Any((QueueStatusDataSet.StatusRow row) => row.MessageType == 21))
				{
					dataRow = dataTable2.NewRow();
					dataRow[column3] = 21;
					dataRow[column4] = Guid.Empty;
					dataTable2.Rows.Add(dataRow);
				}
				if (source2.Any((QueueStatusDataSet.StatusRow row) => row.MessageType == 28))
				{
					PDPQueueJobDataSet pDPQueueJobDataSet = _context.Dal.Working.Project.ReadPDPQueueJobUid(projectUid, null, null);
					if (pDPQueueJobDataSet.QueueJobInfo.Count > 0 && !pDPQueueJobDataSet.QueueJobInfo[0].IsQUEUE_JOB_UIDNull())
					{
						dataRow = dataTable2.NewRow();
						dataRow[column3] = 28;
						dataRow[column4] = pDPQueueJobDataSet.QueueJobInfo[0].PDP_UID;
						dataTable2.Rows.Add(dataRow);
					}
				}
			}
			return dataSet;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private QueueConstants.JobState GetJobState(QueueStatusDataSet.StatusRow row)
	{
		QueueConstants.GroupState groupState = (QueueConstants.GroupState)row.GroupState;
		if (QueueConstants.GroupStateMap.ContainsKey(groupState))
		{
			return (QueueConstants.JobState)QueueConstants.GroupStateMap[groupState];
		}
		return QueueConstants.JobState.Unknown;
	}

	private bool IsProjectWaitingForInput(Guid projectUid)
	{
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowStatus(projectUid, readPhasesAndStages: true);
		if (workflowDataSet == null || workflowDataSet.WorkflowStatus == null || workflowDataSet.WorkflowStatus.Rows == null || workflowDataSet.WorkflowStatus.Rows.Count == 0)
		{
			return true;
		}
		foreach (WorkflowDataSet.WorkflowStatusRow item in workflowDataSet.WorkflowStatus)
		{
			if (Microsoft.Office.Project.Server.Library.Workflow.IsInStage((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)item.STAGE_STATUS) || Microsoft.Office.Project.Server.Library.Workflow.IsWorkflowCompleted((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)item.STAGE_STATUS))
			{
				return item.STAGE_STATUS == System.Convert.ToInt32(Microsoft.Office.Project.Server.Library.Workflow.StageStatus.WaitingForInput);
			}
		}
		return false;
	}

	private Guid GetLastVisiblePdpUidForProject(Guid projectUid)
	{
		string propname = "PDPPages_LastViewed_PDP_For_" + projectUid.ToString(string.Empty, CultureInfo.InvariantCulture);
		Admin admin = new Admin(_context);
		object userProperty = admin.GetUserProperty(propname);
		if (userProperty == null)
		{
			return Guid.Empty;
		}
		if (!IsProjectWaitingForInput(projectUid))
		{
			return Guid.Empty;
		}
		return Guid.Parse(userProperty.ToString());
	}

	private SPListItem GetCurrentPdpItem(SPList pdpsList, Guid currentPDPUid)
	{
		try
		{
			return pdpsList.GetItemByUniqueId(currentPDPUid);
		}
		catch (ArgumentException)
		{
			_context.Error.SendTraceTag(1819948131u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Invalid PDP encountered: PDP Unique Id = {0}", currentPDPUid);
			return null;
		}
	}

	public ProjectImpactDataSet ReadProjectImpactsForPWA(Guid projectUid, Guid pdpUid, Guid webPartUid)
	{
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.OpenProject))
		{
			return null;
		}
		bool flag = false;
		ProjectMain.VerifyProjectCheckedOut(_context, _context.ResId, projectUid, ProjectDetailPages.PDP_SESSION_GUID, DataStoreEnum.WorkingStore, ignoreUser: false, ignoreSession: false);
		if (!_context.Error.HasGeneralErrors)
		{
			flag = true;
		}
		_context.Error.ClearAllGeneralErrors();
		if (flag)
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			PDPQueueJobDataSet pdpQueueJobDS = _context.Dal.Working.Project.ReadPDPQueueJobUid(projectUid, pdpUid, webPartUid);
			Guid pendingJobId = pdpQueueJobDS.GetPendingJobId();
			if (pendingJobId != Guid.Empty)
			{
				object obj = queueSystem.ReadQueueMessage(pendingJobId, 2);
				if (obj != null)
				{
					return ((UpdateProjectImpactValuesMessage)obj).ProjImpactDS;
				}
			}
			return _context.Dal.Working.Project.ReadProjectImpactValues(projectUid, _context.LCID);
		}
		return _context.Dal.Operational.Project.ReadProjectImpactValuesFromPublished(projectUid, _context.LCID);
	}

	public void QueueUpdateProjectImpactsForPWA(Guid jobUid, Guid sessionUid, ProjectImpactDataSet projectImpactDataSet, Guid pdpUid, Guid webPartUid)
	{
		if (projectImpactDataSet == null || projectImpactDataSet.ProjectImpactValues == null || projectImpactDataSet.ProjectImpactValues.Count < 1)
		{
			_context.Error.AddGeneralErrorTag(1819948134u, ULSCat.msoulscat_PS_ProjectOperations, "QueueUpdateProjectImpactsForPWA: jobUid, projectImpactDataSet, projectImpactDataSet.ProjectImpactValues", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		Guid pROJ_UID = projectImpactDataSet.ProjectImpactValues[0].PROJ_UID;
		_context.Error.SendTraceTag(1819948135u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "QueueUpdateProjectImpactsForPWA: Project Uid = {0}", pROJ_UID);
		foreach (ProjectImpactDataSet.ProjectImpactValuesRow projectImpactValue in projectImpactDataSet.ProjectImpactValues)
		{
			if (!pROJ_UID.Equals(projectImpactValue.PROJ_UID))
			{
				_context.Error.AddGeneralErrorTag(1819948137u, ULSCat.msoulscat_PS_ProjectOperations, "QueueUpdateProjectImpactsForPWA: projectUID not same accross all dataset rows", PSErrorID.SecurityInvalidProjectUidRef);
				return;
			}
		}
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.EditProjectProperties, pROJ_UID) && !_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, pROJ_UID))
		{
			_context.Error.AddGeneralErrorTag(1819948138u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		bool flag = IsProjectInVisibilityMode(pROJ_UID);
		if (flag)
		{
			CheckOutProject(pROJ_UID, sessionUid, "UpdateProjectImpactValues in visibilty mode");
		}
		else if (!ValidateSession(pROJ_UID, sessionUid))
		{
			return;
		}
		Workflow workflow = new Workflow(_context);
		int num = workflow.ReadStrategicImpactBehaviorForCurrentWorkflowStage(pROJ_UID);
		if (num == 2)
		{
			foreach (ProjectImpactDataSet.ProjectImpactValuesRow projectImpactValue2 in projectImpactDataSet.ProjectImpactValues)
			{
				if (Guid.Empty.Equals(projectImpactValue2.LT_STRUCT_UID))
				{
					_context.Error.AddGeneralErrorTag(1819948139u, ULSCat.msoulscat_PS_ProjectOperations, "QueueUpdateProjectImpactsForPWA: strategic impact rating is required", PSErrorID.ProjectDetailPagesStrategicImpactRatingRequired);
					return;
				}
			}
		}
		projectImpactDataSet.ProjectImpactValues.AcceptChanges();
		ProjectImpactDataSet projectImpactDataSet2 = _context.Dal.Working.Project.ReadProjectImpactValues(pROJ_UID, _context.LCID);
		foreach (ProjectImpactDataSet.ProjectImpactValuesRow projectImpactValue3 in projectImpactDataSet.ProjectImpactValues)
		{
			ProjectImpactDataSet.ProjectImpactValuesRow projectImpactValuesRow4 = projectImpactDataSet2.ProjectImpactValues.FindByPROJ_UIDDRIVER_UID(pROJ_UID, projectImpactValue3.DRIVER_UID);
			if (projectImpactValuesRow4 == null)
			{
				if (!Guid.Empty.Equals(projectImpactValue3.LT_STRUCT_UID))
				{
					projectImpactDataSet2.ProjectImpactValues.AddProjectImpactValuesRow(pROJ_UID, projectImpactValue3.DRIVER_UID, projectImpactValue3.LT_STRUCT_UID);
				}
			}
			else if (Guid.Empty.Equals(projectImpactValue3.LT_STRUCT_UID))
			{
				projectImpactValuesRow4.Delete();
			}
			else if (!projectImpactValue3.LT_STRUCT_UID.Equals(projectImpactValuesRow4.LT_STRUCT_UID))
			{
				projectImpactValuesRow4.LT_STRUCT_UID = projectImpactValue3.LT_STRUCT_UID;
			}
		}
		_context.Dal.Working.Project.UpdatePDPQueueJobUid(pROJ_UID, pdpUid, webPartUid, jobUid);
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PDPUpdateProjectImpacts, QueueConstants.QueueMsgPriority.StandardPriority, pROJ_UID, jobUid);
			queueSender.Send(new UpdateProjectImpactValuesMessage(pROJ_UID, projectImpactDataSet2));
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1819948140u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Enqueue of UpdateProjectImpactValues failed for project: {0}" + pROJ_UID);
			_context.Error.SendTraceTag(1819948141u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
		}
		QueuePublishSummary(PSUtility.NewSequentialUid(), pROJ_UID);
		if (flag)
		{
			QueueCheckInProject(jobUid, pROJ_UID, force: false, sessionUid, "UpdateProjectImpactValues in visibilty mode");
		}
	}

	public void HandleUpdateProjectImpactValues(Guid projectUid, ProjectImpactDataSet projectImpactDataSet)
	{
		_context.Dal.Working.Project.UpdateProjectImpactValuesViaADONET(projectUid, projectImpactDataSet);
	}

	public DataSet ValidateRequiredProjectSummaryData(Guid projectUid, int validationLevel)
	{
		DataSet dataSet = new DataSet();
		if (!HasPermission(projectUid, PSSecurityCategoryPermission.OpenProject))
		{
			return dataSet;
		}
		if (!Enum.IsDefined(typeof(ProjectSummaryDataValidationLevel), validationLevel))
		{
			return dataSet;
		}
		if (validationLevel == 0)
		{
			return dataSet;
		}
		if ((validationLevel & 1) == 1)
		{
			DataSet dataSet2 = _context.Dal.Working.Project.ReadPDPRequiredCustomFieldsWithNoValue(projectUid);
			if (dataSet2 != null)
			{
				dataSet.Tables.Add(dataSet2.Tables["CustomFields"].Copy());
			}
		}
		if ((validationLevel & 2) == 2)
		{
			Workflow workflow = new Workflow(_context);
			int num = workflow.ReadStrategicImpactBehaviorForCurrentWorkflowStage(projectUid);
			if (num == 2)
			{
				ProjectImpactDataSet projectImpactDataSet = _context.Dal.Working.Project.ReadProjectImpactValues(projectUid, _context.LCID);
				DataTable dataTable = projectImpactDataSet.Drivers.Clone();
				dataTable.TableName = "Drivers";
				foreach (ProjectImpactDataSet.DriversRow driver in projectImpactDataSet.Drivers)
				{
					if (projectImpactDataSet.ProjectImpactValues.FindByPROJ_UIDDRIVER_UID(projectUid, driver.DRIVER_UID) == null)
					{
						dataTable.ImportRow(driver);
					}
				}
				dataSet.Tables.Add(dataTable);
			}
		}
		return dataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsForPDP(Guid projectUid)
	{
		if (!HasPermission(projectUid, false, PSSecurityCategoryPermission.OpenProject))
		{
			return new CustomFieldDataSet();
		}
		PDPDataProvider pDPDataProvider = new PDPDataProvider(_context, projectUid);
		return pDPDataProvider.CustomFieldDS;
	}

	public string OpenProjectForPjNextEdit(Guid projectUid, Guid? pcsServerId, out OpenProjectState openProjectState)
	{
		return OpenProjectWithViewUidInternal(projectUid, Guid.Empty, pcsServerId, out openProjectState, clearUndoStack: false);
	}

	public string OpenProject(Guid projectUid, Guid? pcsServerId, out OpenProjectState openProjectState)
	{
		return OpenProjectWithViewUid(projectUid, Guid.Empty, pcsServerId, out openProjectState);
	}

	public string OpenProjectWithViewUid(Guid projectUid, Guid viewUid, Guid? pcsServerId, out OpenProjectState openProjectState)
	{
		return OpenProjectWithViewUidInternal(projectUid, viewUid, pcsServerId, out openProjectState);
	}

	public string OpenProjectWithViewUidInternal(Guid projectUid, Guid viewUid, Guid? pcsServerId, out OpenProjectState openProjectState, bool clearUndoStack = true)
	{
		openProjectState = default(OpenProjectState);
		string result = string.Empty;
		string text = string.Empty;
		ProjectUsageLogging.ProjectUsageLogTag(6051584u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Open, ProjectUsageLogging.Entity.Project, "SWP", projectUid);
		try
		{
			if (_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
			{
				PSSecurityGlobalPermission.ViewProjectView,
				PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional
			}) && _context.Security.AccessCheckProjectAnyOf(new Guid[2]
			{
				PSSecurityCategoryPermission.OpenProject,
				PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
			}, projectUid))
			{
				EngineSessionState sessionState = EngineSessionState.Initialized;
				using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, pcsServerId))
				{
					if (viewUid == Guid.Empty)
					{
						result = calcServiceProxy.OpenProjectRemappedProject(projectUid, projectUid, ref sessionState, EngineSessionType.SWP, clearUndoStack);
					}
					else
					{
						GetProjectDataInfo projectDataInfoForViewSelection = GetProjectDataInfoForViewSelection(viewUid);
						result = calcServiceProxy.OpenProjectRemappedProjectWithViewSelection(projectUid, projectUid, projectDataInfoForViewSelection, ref sessionState, EngineSessionType.SWP, clearUndoStack);
					}
				}
				openProjectState.ReConnected = sessionState.HasFlag(EngineSessionState.Reconnected);
				openProjectState.IsDocumentDirty = sessionState.HasFlag(EngineSessionState.DocumentIsDirty);
				openProjectState.EditingTimeout = ProjectCalcService.Local.Settings.EditingSessionTimeout;
				ProjectUsageLogging.ProjectUsageLogTag(6051585u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Open, ProjectUsageLogging.Entity.Project, "SWP", projectUid, "IsReconnect", openProjectState.ReConnected, "IsDocDirty", openProjectState.IsDocumentDirty, "EditingTimeout", openProjectState.EditingTimeout);
			}
			else
			{
				text = $"User {_context.ResId}  does not have sufficient permissions to open project {projectUid}.";
				ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051586u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Open, ProjectUsageLogging.Entity.Project, "SWP", text);
				_context.Error.AddGeneralErrorTag(1622415u, ULSCat.msoulscat_PS_ProjectCalcService, "Project", PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		catch (PcsManagerException ex)
		{
			if (ex.InnerException is SqlServerPcsException)
			{
				ProjectUsageLogging.ProjectUsageFailureLogTag(6164993u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Open, ProjectUsageLogging.Entity.Project, "SWP", ex.InnerException.Message);
			}
			else
			{
				text = $"Engine : Communication with the worker failed for project Id: {projectUid}. PcsManageException message: {ex.ToString()}";
				ULS.SendExceptionTag(1410147u, ULSCat.msoulscat_PS_ProjectCalcService, ex, text);
				_context.Error.AddGeneralErrorTag(1323082u, ULSCat.msoulscat_PS_ProjectCalcService, "Project", PSErrorID.ProjectCannotComunicateWithPCS);
			}
		}
		finally
		{
			if (!string.IsNullOrEmpty(text))
			{
				ProjectUsageLogging.ProjectUsageFailureLogTag(6051587u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Open, ProjectUsageLogging.Entity.Project, "SWP", text);
				ULSEvent.eventPcsManagerRequestFailedToOpenProject.Send(projectUid.ToString("D", CultureInfo.InvariantCulture), text);
			}
			else if (_context.Error.HasErrors)
			{
				ProjectUsageLogging.ProjectUsageFailureLogTag(6051588u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Open, ProjectUsageLogging.Entity.Project, "SWP", _context.Error.LastError.ToString());
				ULSEvent.eventPcsManagerRequestFailedToOpenProject.Send(projectUid.ToString("D", CultureInfo.InvariantCulture), _context.Error.LastError.ToString());
			}
			else
			{
				ProjectUsageLogging.ProjectUsageSuccessLogTag(6051589u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Open, ProjectUsageLogging.Entity.Project, "SWP");
			}
		}
		return result;
	}

	private GetProjectDataInfo GetProjectDataInfoForViewSelection(Guid viewUid)
	{
		GetProjectDataInfo result = null;
		ViewManager viewManager = new ViewManager();
		if (!viewManager.InitViewReportInfo(new View(_context).ReadView(viewUid), viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			ULS.SendTraceTag(8433856u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Unable to initialize the View Manager");
		}
		else
		{
			string MainTableName;
			string CFTableName;
			Filter filter = viewManager.CreateFilterObject(out MainTableName, out CFTableName);
			List<Guid> list = new List<Guid>();
			foreach (PWAViewReportField field in viewManager.Fields)
			{
				if (field.IsCustomField > 0)
				{
					list.Add(field.FieldUID);
				}
			}
			ProjectTableType projectTableType = (DrilldownQueryInfo.TableUidTypeMap.ContainsKey(viewManager.TableUID.Value) ? DrilldownQueryInfo.TableUidTypeMap[viewManager.TableUID.Value] : ProjectTableType.None);
			EntityType entityTypeFromTableType = EngineUtil.GetEntityTypeFromTableType(projectTableType);
			string[] fieldNames = DrilldownQueryInfo.GetFieldNames(filter.Fields, MainTableName, CFTableName);
			CustomFieldDefinitionCollection customFieldDefinitions = new CustomFieldUtility(_context, DataStoreEnum.WorkingStore).LoadEnterpriseCustomFieldDefinitions(list);
			result = BuildProjectInfoForRead(fieldNames, projectTableType, customFieldDefinitions, entityTypeFromTableType, null, projectTableType == ProjectTableType.Task, out var _);
		}
		return result;
	}

	public string GetProjectActiveSession(Guid projectUid)
	{
		if (!_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ViewProjectView,
			PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional
		}) || !_context.Security.AccessCheckProjectAnyOf(new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
		}, projectUid))
		{
			_context.Error.AddGeneralErrorTag(1422144u, ULSCat.msoulscat_PS_ProjectCalcService, "Project : GetProjectActiveSession : General Security Access Denied", PSErrorID.GeneralSecurityAccessDenied);
			return string.Empty;
		}
		_context.Error.SendTraceTag(641111u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "GetProjectActiveSession called by user {0} on project {1}", _context.ResId, projectUid);
		PcsWorkersDataSet pcsWorkerForProject = _context.Dal.Operational.Project.GetPcsWorkerForProject(projectUid);
		if (pcsWorkerForProject.PcsWorkers.Count > 0 && pcsWorkerForProject.PcsWorkers[0].RES_UID == _context.ResId)
		{
			PcsWorkersDataSet.PcsWorkersRow pcsWorkersRow = pcsWorkerForProject.PcsWorkers[0];
			PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(new PcsSessionData(_context.SiteId, projectUid, _context.ResId, Guid.Empty), pcsWorkersRow.SERVER_UID);
			string text = pcsSessionInfo.Serialize();
			_context.Error.SendTraceTag(8433857u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Session for project {0} in site {1} is {2}", projectUid, _context.SiteId, text);
			return text;
		}
		return string.Empty;
	}

	public bool IsPCSSessionValid(string sessionIdToken, Guid projectUid)
	{
		if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ViewProjectView) || !_context.Security.AccessCheckProjectAnyOf(new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
		}, projectUid))
		{
			_context.Error.AddGeneralErrorTag(1422147u, ULSCat.msoulscat_PS_ProjectCalcService, "Project : IsPCSSessionValid : General Security Access Denied", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		return calcServiceProxy.IsPCSSessionValid(sessionIdToken);
	}

	public void ForceCloseProjectActiveSession(Guid projectUid)
	{
		ForceCloseProjectActiveSession(projectUid, null);
	}

	public void ForceCloseProjectActiveSession(Guid projectUid, Guid? pcsServerId)
	{
		if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ViewProjectView) || !HasPermission(projectUid, PSSecurityCategoryPermission.OpenProject) || !HasPermission(projectUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			_context.Error.AddGeneralErrorTag(2131486u, ULSCat.msoulscat_PS_ProjectCalcService, "Project : ForceCloseProjectActiveSession : General Security Access Denied", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		ULS.SendTraceTag(1422148u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "ForceCloseProjectActiveSession is called by user {0} on project {1}", _context.ResId, projectUid);
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, pcsServerId);
		calcServiceProxy.ForceCloseProjectActiveSession(projectUid);
	}

	public void SaveProject(string sessionIdToken, Guid projectUid, Guid jobGuid, Guid sessionUid)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6051590u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Project, "SWP", projectUid, "SessionTokenID", sessionIdToken);
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectUid))
		{
			string errorInformation = $"User {_context.ResId}  does not have sufficient permissions to open project {projectUid}.";
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051591u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Project, "SWP", errorInformation);
			return;
		}
		if (_context.IsReadOnly)
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051592u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Project, "SWP", "The server is in read only mode.");
			_context.Error.AddGeneralErrorTag(2152669u, ULSCat.msoulscat_PS_ProjectOperations, "Server is read-only", PSErrorID.GeneralDalDatabaseIsReadOnly);
			return;
		}
		if (!ProjectMain.VerifyProjectCheckedOut(_context, _context.ResId, projectUid, DataStoreEnum.WorkingStore, addErr: true))
		{
			string errorInformation2 = $"Project {projectUid} is not checked out to the current user {_context.ResId}";
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051593u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Project, "SWP", errorInformation2);
			return;
		}
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		if (serverEventManager.HasEventHandlerFor(PSEventID.ProjectUpdatingScheduledProject))
		{
			UpdatingPwaProjectEventArgs e = FirePreSaveEvent(sessionIdToken, projectUid, serverEventManager, calcServiceProxy);
			if ((e != null && e.Cancel) || _context.Error.HasErrors)
			{
				_context.Error.AddGeneralErrorTag(2188814u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.GeneralActionCanceledByEventHandler.ToString(), PSErrorID.GeneralActionCanceledByEventHandler, e.CancelReason, "ProjectUpdatingPwaProject");
				string failureInformation = $"Save Cancelled due to event handler 'ProjectUpdatingPwaProject' due to {e.CancelReason}";
				ProjectUsageLogging.ProjectUsageFailureLogTag(6051594u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Project, "SWP", failureInformation);
				return;
			}
		}
		try
		{
			EngineSessionState sessionState = EngineSessionState.OpenedProject;
			calcServiceProxy.SaveProject(sessionIdToken, jobGuid, sessionUid, saveSync: false, ref sessionState);
			ProjectUsageLogging.ProjectUsageSuccessLogTag(6051595u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Project, "SWP");
		}
		catch (PcsManagerException ex)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(6051596u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Project, "SWP", ex.ToString());
			HandlePcsManagerException("SaveProject", projectUid, ex);
		}
	}

	private UpdatingPwaProjectEventArgs FirePreSaveEvent(string sessionIdToken, Guid projectUid, ServerEventManager sem, CalcServiceProxy calcServiceProxy)
	{
		SWPUpdateDataSet sWPUpdateDataSet = new SWPUpdateDataSet();
		calcServiceProxy.CaptureViewState(sessionIdToken);
		CustomFieldDataSet customFieldDataSet = _context.Dal.Operational.CustomField.ReadCustomFields();
		CustomFieldDefinitionCollection customFieldDefinitionCollection = new CustomFieldDefinitionCollection();
		customFieldDefinitionCollection.AddEnterpriseCFDefinitions(from cfRow in customFieldDataSet.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
			select new CustomFieldDefinition(new DataRowCustomFieldDataProvider(cfRow, isEnterprise: true), null));
		Func<CustomFieldDataSet.CustomFieldsRow, bool> cfRowSelector = (CustomFieldDataSet.CustomFieldsRow cfRow) => cfRow.MD_ENT_TYPE_UID == EntityCollection.Entities.TaskEntity.Uid;
		FillDataForPreSaveEvent(sessionIdToken, projectUid, sWPUpdateDataSet.Task, ProjectTableType.Task, calcServiceProxy);
		FillCustomFieldDataForPreSaveEvent(sessionIdToken, projectUid, sWPUpdateDataSet.Task, "TASK_UID", sWPUpdateDataSet.TaskCustomFields, customFieldDataSet, customFieldDefinitionCollection, cfRowSelector, EntityType.Task, calcServiceProxy);
		SWPUpdateDataSet.TaskRow taskRow = sWPUpdateDataSet.Task.OfType<SWPUpdateDataSet.TaskRow>().FirstOrDefault((SWPUpdateDataSet.TaskRow taskRow2) => taskRow2.TASK_UID == taskRow2.TASK_PARENT_UID);
		if (taskRow != null)
		{
			IEnumerable<Guid> customFields = from cfRow in customFieldDataSet.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
				where cfRow.MD_ENT_TYPE_UID == EntityCollection.Entities.ProjectEntity.Uid
				select cfRow.MD_PROP_UID;
			DataTable dataTable = ReadProjectCustomFieldData(sessionIdToken, projectUid, new Guid[1] { taskRow.TASK_UID }, customFields, customFieldDefinitionCollection, EntityType.Task, calcServiceProxy);
			dataTable.Columns.Remove("TASK_UID");
			PSDBUtility.CopyDataTable(dataTable, sWPUpdateDataSet.ProjectCustomFields);
		}
		cfRowSelector = (CustomFieldDataSet.CustomFieldsRow cfRow) => cfRow.MD_ENT_TYPE_UID == EntityCollection.Entities.ResourceEntity.Uid;
		FillDataForPreSaveEvent(sessionIdToken, projectUid, sWPUpdateDataSet.ProjectResource, ProjectTableType.Resource, calcServiceProxy);
		FillCustomFieldDataForPreSaveEvent(sessionIdToken, projectUid, sWPUpdateDataSet.ProjectResource, "RES_UID", sWPUpdateDataSet.ProjectResourceCustomFields, customFieldDataSet, customFieldDefinitionCollection, cfRowSelector, EntityType.Resource, calcServiceProxy);
		cfRowSelector = (CustomFieldDataSet.CustomFieldsRow cfRow) => cfRow.MD_ENT_TYPE_UID == EntityCollection.Entities.ResourceEntity.Uid || cfRow.MD_ENT_TYPE_UID == EntityCollection.Entities.TaskEntity.Uid;
		FillDataForPreSaveEvent(sessionIdToken, projectUid, sWPUpdateDataSet.Assignment, ProjectTableType.Assignment, calcServiceProxy);
		FillCustomFieldDataForPreSaveEvent(sessionIdToken, projectUid, sWPUpdateDataSet.Assignment, "ASSN_UID", sWPUpdateDataSet.AssignmentCustomFields, customFieldDataSet, customFieldDefinitionCollection, cfRowSelector, EntityType.Assignment, calcServiceProxy);
		FillDataForPreSaveEvent(sessionIdToken, projectUid, sWPUpdateDataSet.Dependency, ProjectTableType.Constraint, calcServiceProxy);
		calcServiceProxy.RestoreViewState(sessionIdToken);
		UpdatingPwaProjectEventArgs e = new UpdatingPwaProjectEventArgs(projectUid, sWPUpdateDataSet);
		return sem.Project.FireUpdatingPwaProject(_context, e);
	}

	private void FillCustomFieldDataForPreSaveEvent(string sessionIdToken, Guid projectUid, DataTable keysTable, string keyColumn, DataTable cfTable, CustomFieldDataSet cfDs, CustomFieldDefinitionCollection cfDefs, Func<CustomFieldDataSet.CustomFieldsRow, bool> cfRowSelector, EntityType entityType, CalcServiceProxy calcServiceProxy)
	{
		IEnumerable<Guid> keys = from dr in keysTable.Rows.OfType<DataRow>()
			select dr.GetValue<Guid>(keyColumn);
		IEnumerable<Guid> customFields = from cfRow in cfDs.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
			where cfRowSelector(cfRow)
			select cfRow.MD_PROP_UID;
		DataTable sourceTable = ReadProjectCustomFieldData(sessionIdToken, projectUid, keys, customFields, cfDefs, entityType, calcServiceProxy);
		PSDBUtility.CopyDataTable(sourceTable, cfTable);
	}

	private void FillDataForPreSaveEvent(string sessionIdToken, Guid projectUid, DataTable dt, ProjectTableType tableType, CalcServiceProxy calcServiceProxy)
	{
		string[] fieldNames = (from dc in dt.Columns.OfType<DataColumn>()
			select dc.ColumnName).ToArray();
		List<Guid> customFieldUids;
		DataSet dataSet = ReadProjectData(sessionIdToken, projectUid, fieldNames, tableType, null, null, out customFieldUids, calcServiceProxy);
		PSDBUtility.CopyDataTable(dataSet.Tables[MainTable], dt);
	}

	public void CloseProject(string sessionIdToken, Guid projectUid)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6051597u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Close, ProjectUsageLogging.Entity.Project, "SWP", projectUid, "SessionTokenID", sessionIdToken);
		if (!_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ViewProjectView,
			PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional
		}) || !_context.Security.AccessCheckProjectAnyOf(new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
		}, projectUid))
		{
			string errorInformation = $"User {_context.ResId} does not have sufficient permissions to close project {projectUid}";
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051598u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Close, ProjectUsageLogging.Entity.Project, "SWP", errorInformation);
			return;
		}
		if (_context.IsReadOnly)
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051599u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Close, ProjectUsageLogging.Entity.Project, "SWP", "Server is in read only mode");
			_context.Error.AddGeneralErrorTag(2152670u, ULSCat.msoulscat_PS_ProjectOperations, "Server is read-only", PSErrorID.GeneralDalDatabaseIsReadOnly);
			return;
		}
		using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken))
		{
			EngineSessionState sessionState = EngineSessionState.OpenedProject;
			calcServiceProxy.CloseProject(sessionIdToken, projectUid, ref sessionState);
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6051600u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Close, ProjectUsageLogging.Entity.Project, "SWP");
	}

	public string SetOrClearBaseline(string sessionIdToken, Guid projectUid, string serializedTextConverterConfiguration, int changeNumber, int baselineNum, bool clear)
	{
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		if (clear)
		{
			ProjectUsageLogging.ProjectUsageLogTag(6051601u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", projectUid, "EditOperation", "Clear Baseline", "SessionTokenID", sessionIdToken, "Baseline number", baselineNum);
		}
		else
		{
			ProjectUsageLogging.ProjectUsageLogTag(6051602u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", projectUid, "EditOperation", "Set Baseline", "SessionTokenID", sessionIdToken, "Baseline number", baselineNum);
		}
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectUid))
		{
			string errorInformation = $"User {_context.ResId} does not have sufficient permissions to edit baseline {baselineNum} on project {projectUid}";
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051603u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", errorInformation);
			return string.Empty;
		}
		if (_context.IsReadOnly)
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051604u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", "Server is in read only mode");
			_context.Error.AddGeneralErrorTag(2152671u, ULSCat.msoulscat_PS_ProjectOperations, "Server is read-only", PSErrorID.GeneralDalDatabaseIsReadOnly);
			return string.Empty;
		}
		try
		{
			UpdateResult updateResult = new UpdateResult();
			CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
			try
			{
				updateResult = ((!clear) ? calcServiceProxy.SetBaseline(sessionIdToken, baselineNum, changeNumber) : calcServiceProxy.ClearBaseline(sessionIdToken, baselineNum, changeNumber));
				Change val = new Change();
				val.ChangeNumber = changeNumber;
				IDictionary<Guid, ProjectTableType> dictionary = new Dictionary<Guid, ProjectTableType>();
				IDictionary<string, object> scheduleMessageInfo = new Dictionary<string, object>();
				IDictionary<string, object> scheduleErrorInfo = new Dictionary<string, object>();
				Action<List<SingleDataChange>> resultsSetter = delegate(List<SingleDataChange> listOfResults)
				{
					calcServiceProxy.SetFormulaCustomFieldResults(sessionIdToken, listOfResults, changeNumber);
				};
				HandleFormulaCalcRequest(updateResult.formulaRequest, val, dictionary, scheduleMessageInfo, resultsSetter);
				ExtractChangeFromChangesData(updateResult.changesData, val, dictionary);
				IList<Change> list = new List<Change>();
				list.Add(val);
				JsGridChangeUtil.FilterOutPropUpdatesNotInView(_context, ViewConstants.ViewType.PROJECT, list, (string f) => _fieldsToAlwaysSerialize.Contains(f) || TextConvFormatSource.IsFormatField(f));
				TextConverter textConverter = new TextConverter(Context);
				textConverter.Configuration.ApplySerialized(serializedTextConverterConfiguration);
				NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(_context, ViewConstants.ViewType.PROJECT, textConverter);
				normalizedGridChangeList.Populate(list);
				list = normalizedGridChangeList.ToList();
				string[] baselineLastSavedStrings = GetBaselineLastSavedStrings(sessionIdToken, textConverter, calcServiceProxy);
				ScheduleWebPartErrorsAndMessages.GetSchedulingErrorInfo(_context, updateResult.schedError, changeNumber, scheduleErrorInfo);
				ScheduleWebPartErrorsAndMessages.GetSchedulingMessageInfo(_context, updateResult.schedMessage, scheduleMessageInfo);
				string jsonFromChanges = GetJsonFromChanges(list, dictionary, string.Empty, compressGuids: true, scheduleErrorInfo, scheduleMessageInfo, baselineLastSavedStrings);
				if (clear)
				{
					ProjectUsageLogging.ProjectUsageSuccessLogTag(6051605u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP");
				}
				else
				{
					ProjectUsageLogging.ProjectUsageSuccessLogTag(6051606u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP");
				}
				return jsonFromChanges;
			}
			finally
			{
				if (calcServiceProxy != null)
				{
					((IDisposable)calcServiceProxy).Dispose();
				}
			}
		}
		catch (PcsManagerException ex)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(6051607u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", "Error Setting/Clearing baseline with exception: " + ex.ToString());
			HandlePcsManagerException("SetOrClearBaseline", projectUid, ex);
		}
		return string.Empty;
	}

	public string GetBaselineDataFromPcsWorker(string sessionIdToken, bool showTimeWithDates)
	{
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		TextConverter textConverter = new TextConverter(Context);
		textConverter.Configuration.DateDefaultFormat = ((!showTimeWithDates) ? DateFormatType.ShortDate : DateFormatType.ShortDateTime);
		return string.Join(";", GetBaselineLastSavedStrings(sessionIdToken, textConverter, calcServiceProxy));
	}

	public void Undo(string sessionIdToken, Guid projectUid, int changeNumber)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6051608u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", projectUid, "EditOperation", "Undo", "SessionTokenID", sessionIdToken, "ChangeNumber", changeNumber);
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectUid))
		{
			string errorInformation = $"User {_context.ResId} does not have sufficient permissions to edit project {projectUid}";
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051609u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", errorInformation);
			return;
		}
		if (_context.IsReadOnly)
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051610u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", "Server is in read only mode");
			_context.Error.AddGeneralErrorTag(2152672u, ULSCat.msoulscat_PS_ProjectOperations, "Server is read-only", PSErrorID.GeneralDalDatabaseIsReadOnly);
			return;
		}
		try
		{
			using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken))
			{
				calcServiceProxy.Undo(sessionIdToken, changeNumber);
			}
			ProjectUsageLogging.ProjectUsageSuccessLogTag(6051611u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP");
		}
		catch (PcsManagerException ex)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(6051612u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", ex.ToString());
			HandlePcsManagerException("Undo", projectUid, ex);
		}
	}

	public void Redo(string sessionIdToken, Guid projectUid, int changeNumber)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6051613u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", projectUid, "EditOperation", "Redo", "SessionTokenID", sessionIdToken, "ChangeNumber", changeNumber);
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectUid))
		{
			string errorInformation = $"User {_context.ResId} does not have sufficient permissions to edit on project {projectUid}";
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051614u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", errorInformation);
			return;
		}
		if (_context.IsReadOnly)
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051615u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", "Server is in read only mode");
			_context.Error.AddGeneralErrorTag(2152673u, ULSCat.msoulscat_PS_ProjectOperations, "Server is read-only", PSErrorID.GeneralDalDatabaseIsReadOnly);
			return;
		}
		try
		{
			using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken))
			{
				calcServiceProxy.Redo(sessionIdToken, changeNumber);
			}
			ProjectUsageLogging.ProjectUsageSuccessLogTag(6051616u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP");
		}
		catch (PcsManagerException ex)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(6051617u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", ex.ToString());
			HandlePcsManagerException("Redo", projectUid, ex);
		}
	}

	public string ModifyProject(string sessionIdToken, Guid projectUid, string changesJson, string keyTableTypeMapJson, string updatedAssnInfoMapJson, bool compressGuids, string serializedTextConverterConfiguration)
	{
		string result = string.Empty;
		ProjectUsageLogging.ProjectUsageLogTag(6051618u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", projectUid, "SessionTokenID", sessionIdToken, "EditOperation", "ProjectEdit");
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectUid))
		{
			string errorInformation = $"User {_context.ResId} does not have sufficient permissions to edit project {projectUid}";
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051619u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", errorInformation);
			return result;
		}
		if (_context.IsReadOnly)
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051648u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", "Server is in read only mode");
			_context.Error.AddGeneralErrorTag(2152674u, ULSCat.msoulscat_PS_ProjectOperations, "Server is read-only", PSErrorID.GeneralDalDatabaseIsReadOnly);
			return result;
		}
		try
		{
			TextConverter textConverter = new TextConverter(Context);
			textConverter.Configuration.ApplySerialized(serializedTextConverterConfiguration);
			LocalCustomFieldDefinitionRetriever localCustomFieldDefinitionRetriever = new LocalCustomFieldDefinitionRetriever(_context, projectUid);
			IEnumerable<Change> userChangesFromJson = JsGridChangeUtil.GetUserChangesFromJson(_context, changesJson, ViewConstants.ViewType.PROJECT);
			if (userChangesFromJson == null)
			{
				ProjectUsageLogging.ProjectUsageFailureLogTag(6051649u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", "Invalid JSon Changes");
				_context.Error.AddGeneralErrorTag(1155973u, ULSCat.msoulscat_PS_ProjectOperations, "Invalid json changes", PSErrorID.ProjectParametersInvalid);
				return string.Empty;
			}
			IList<Change> resultingChanges = null;
			IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap = null;
			IDictionary<string, object> scheduleErrorInfo = null;
			IDictionary<string, object> scheduleMessageInfo = null;
			using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken))
			{
				ProcessChanges(sessionIdToken, userChangesFromJson, localCustomFieldDefinitionRetriever.GetDefinition, keyTableTypeMapJson, updatedAssnInfoMapJson, out resultingChanges, out resultingKeyTableTypeMap, out scheduleErrorInfo, out scheduleMessageInfo, textConverter, calcServiceProxy);
			}
			JsGridChangeUtil.FilterOutPropUpdatesNotInView(_context, ViewConstants.ViewType.PROJECT, resultingChanges, (string f) => _fieldsToAlwaysSerialize.Contains(f) || TextConvFormatSource.IsFormatField(f));
			NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(_context, ViewConstants.ViewType.PROJECT, textConverter, timeStampFieldsInLocalTime: true);
			normalizedGridChangeList.Populate(resultingChanges);
			resultingChanges = normalizedGridChangeList.ToList();
			result = GetJsonFromChanges(resultingChanges, resultingKeyTableTypeMap, updatedAssnInfoMapJson, compressGuids, scheduleErrorInfo, scheduleMessageInfo);
		}
		catch (InvalidOperationException ex)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(6051650u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", ex.GetStringForULS());
			ULS.SendTraceTag(307590u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "ModifyProject failed to apply the changes, error:{0}", ex);
			throw;
		}
		catch (PcsManagerException ex2)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(6051651u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", ex2.GetStringForULS());
			HandlePcsManagerException("ModifyProject", projectUid, ex2);
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6051652u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP");
		return result;
	}

	private void ProcessChanges(string sessionIdToken, IEnumerable<Change> changes, Func<Guid, CustomFieldDefinition> localCfRetriever, string keyTableTypeMapJson, string updatedAssnInfoMapJson, out IList<Change> resultingChanges, out IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap, out IDictionary<string, object> scheduleErrorInfo, out IDictionary<string, object> scheduleMessageInfo, TextConverter textConv, CalcServiceProxy calcServiceProxy)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		IDictionary<Guid, ProjectTableType> keyTableTypeMap = SerializerHelpers.DeserializeDictionary<Guid, ProjectTableType>(keyTableTypeMapJson);
		IDictionary<Guid, AssignmentUpdateInfo> updatedAssnInfoMap = SerializerHelpers.DeserializeDictionary<Guid, AssignmentUpdateInfo>(updatedAssnInfoMapJson);
		resultingChanges = new List<Change>();
		resultingKeyTableTypeMap = new Dictionary<Guid, ProjectTableType>();
		scheduleErrorInfo = new Dictionary<string, object>();
		scheduleMessageInfo = new Dictionary<string, object>();
		foreach (Change change in changes)
		{
			Change val = new Change();
			val.ChangeNumber = change.ChangeNumber;
			ProcessChange(sessionIdToken, change, localCfRetriever, keyTableTypeMap, updatedAssnInfoMap, val, resultingKeyTableTypeMap, scheduleErrorInfo, scheduleMessageInfo, textConv, calcServiceProxy);
			if (scheduleErrorInfo.Count != 0)
			{
				break;
			}
			resultingChanges.Add(val);
		}
	}

	private void ProcessChange(string sessionIdToken, Change change, Func<Guid, CustomFieldDefinition> localCfRetriever, IDictionary<Guid, ProjectTableType> keyTableTypeMap, IDictionary<Guid, AssignmentUpdateInfo> updatedAssnInfoMap, Change resultingChange, IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap, IDictionary<string, object> scheduleErrorInfo, IDictionary<string, object> scheduleMessageInfo, TextConverter textConv, CalcServiceProxy calcServiceProxy)
	{
		IEnumerable<Update> inserts;
		IEnumerable<Update> deletes;
		IEnumerable<Update> second = CombineAssignmentUpdates(change.Updates.Where((Update upd) => (int)upd.Type == 0 || (int)upd.Type == 3), updatedAssnInfoMap, keyTableTypeMap, out inserts, out deletes);
		IEnumerable<Update> second2 = OrderLevelUpdates(change.Updates.Where((Update upd) => (int)upd.Type == 1));
		IEnumerable<Update> second3 = (from upd in change.Updates.OfType<PropUpdate>()
			where string.Equals(upd.FieldKey, "TASK_IS_MANUAL", StringComparison.OrdinalIgnoreCase)
			select upd).OfType<Update>();
		IEnumerable<Update> second4 = change.Updates.Where((Update upd) => (int)upd.Type == 2);
		IEnumerable<Update> updates = inserts.Concat(second).Concat(second2).Concat(second3)
			.Concat(second4)
			.Concat(deletes);
		ProcessUpdates(sessionIdToken, updates, localCfRetriever, keyTableTypeMap, updatedAssnInfoMap, change.ChangeNumber, resultingChange, resultingKeyTableTypeMap, scheduleErrorInfo, scheduleMessageInfo, textConv, calcServiceProxy);
	}

	private void ProcessUpdates(string sessionIdToken, IEnumerable<Update> updates, Func<Guid, CustomFieldDefinition> localCfRetriever, IDictionary<Guid, ProjectTableType> keyTableTypeMap, IDictionary<Guid, AssignmentUpdateInfo> updatedAssnInfoMap, int changeNumber, Change resultingChange, IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap, IDictionary<string, object> scheduleErrorInfo, IDictionary<string, object> scheduleMessageInfo, TextConverter textConv, CalcServiceProxy calcServiceProxy)
	{
		HashSet<Update> hashSet = new HashSet<Update>();
		foreach (Update update in updates)
		{
			if (!hashSet.Contains(update))
			{
				hashSet.Add(update);
				ProcessUpdate(sessionIdToken, update, localCfRetriever, keyTableTypeMap, updatedAssnInfoMap, changeNumber, resultingChange, resultingKeyTableTypeMap, scheduleErrorInfo, scheduleMessageInfo, textConv, calcServiceProxy);
				if (scheduleErrorInfo.Count != 0)
				{
					break;
				}
			}
		}
	}

	private void ProcessUpdate(string sessionIdToken, Update update, Func<Guid, CustomFieldDefinition> localCfRetriever, IDictionary<Guid, ProjectTableType> keyTableTypeMap, IDictionary<Guid, AssignmentUpdateInfo> updatedAssnInfoMap, int changeNumber, Change resultingChange, IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap, IDictionary<string, object> scheduleErrorInfo, IDictionary<string, object> scheduleMessageInfo, TextConverter textConv, CalcServiceProxy calcServiceProxy)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected I4, but got Unknown
		Guid key = (Guid)update.RecordKey;
		ProjectTableType value;
		ProjectTableType? projectTableType = (keyTableTypeMap.TryGetValue(key, out value) ? new ProjectTableType?(value) : ((ProjectTableType?)null));
		if (!projectTableType.HasValue)
		{
			return;
		}
		UpdateResult updateResult = null;
		UpdateType type = update.Type;
		switch ((int)type)
		{
		case 2:
			updateResult = ProcessPropertyChange(sessionIdToken, update, localCfRetriever, projectTableType.Value, changeNumber, textConv, calcServiceProxy);
			break;
		case 0:
			updateResult = ProcessInsertChange(sessionIdToken, update, projectTableType.Value, changeNumber, updatedAssnInfoMap, calcServiceProxy);
			break;
		case 3:
			updateResult = ProcessDeleteChange(sessionIdToken, update, projectTableType.Value, changeNumber, calcServiceProxy);
			break;
		case 1:
			updateResult = ProcessLevelChange(sessionIdToken, update, projectTableType.Value, changeNumber, calcServiceProxy);
			break;
		default:
			_context.Error.AddGeneralErrorTag(320075u, ULSCat.msoulscat_PS_ProjectCalcService, "Project : ProcessUpdate : Update Type Not Supported", PSErrorID.GeneralInvalidValue);
			return;
		}
		if (updateResult != null)
		{
			ScheduleWebPartErrorsAndMessages.GetSchedulingErrorInfo(_context, updateResult.schedError, changeNumber, scheduleErrorInfo);
			if (scheduleErrorInfo.Count != 0)
			{
				if (!(scheduleErrorInfo["messages"] is List<string> list))
				{
					return;
				}
				{
					foreach (string item in list)
					{
						string errorInformation = $"Project : ProcessUpdate : Encountered a Scheduling Engine Error while processing change number {changeNumber}, Error Message: {item}";
						ProjectUsageLogging.ProjectUsageExpectedErrorTag(6051653u, ULSCat.msoulscat_PS_ProjectCalcService, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "SWP", errorInformation);
					}
					return;
				}
			}
			ScheduleWebPartErrorsAndMessages.GetSchedulingMessageInfo(_context, updateResult.schedMessage, scheduleMessageInfo);
			Action<List<SingleDataChange>> resultsSetter = delegate(List<SingleDataChange> listOfResults)
			{
				calcServiceProxy.SetFormulaCustomFieldResults(sessionIdToken, listOfResults, changeNumber);
			};
			HandleFormulaCalcRequest(updateResult.formulaRequest, resultingChange, resultingKeyTableTypeMap, scheduleMessageInfo, resultsSetter);
			ExtractChangeFromChangesData(updateResult.changesData, resultingChange, resultingKeyTableTypeMap);
		}
		else
		{
			ULS.SendTraceTag(1323085u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Project : ProcessUpdate : We did not receive any updates back from the worker");
		}
	}

	private UpdateResult ProcessPropertyChange(string sessionIdToken, Update update, Func<Guid, CustomFieldDefinition> localCfRetriever, ProjectTableType tableType, int changeNumber, TextConverter textConv, CalcServiceProxy calcServiceProxy)
	{
		PropUpdate val = (PropUpdate)(object)((update is PropUpdate) ? update : null);
		if (val != null)
		{
			Guid guid = (Guid)((Update)val).RecordKey;
			string fieldKey = val.FieldKey;
			Prop newProp = val.NewProp;
			EntityType entityTypeFromTableType = EngineUtil.GetEntityTypeFromTableType(tableType);
			if (entityTypeFromTableType != EntityType.Invalid)
			{
				BaseValue workerData = null;
				int winProjPid = 0;
				if (DataConverter.TryConvertToWorkerData(_context, entityTypeFromTableType, guid, fieldKey, newProp, localCfRetriever, ref winProjPid, ref workerData, textConv))
				{
					ProjectUsageLogging.ProjectUsageLogTag(6051654u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Update, GetUsageEntity(entityTypeFromTableType), "SWP", guid, "EditOperation", "PropertyUpdate", "SessionTokenID", sessionIdToken, "PropertyId", fieldKey, "ChangeNumber", changeNumber);
					return calcServiceProxy.ApplyChange(sessionIdToken, entityTypeFromTableType, guid, new BatchDataChange((uint)winProjPid, workerData), changeNumber);
				}
			}
		}
		return null;
	}

	private UpdateResult ProcessInsertChange(string sessionIdToken, Update update, ProjectTableType tableType, int changeNumber, IDictionary<Guid, AssignmentUpdateInfo> updatedAssnInfoMap, CalcServiceProxy calcServiceProxy)
	{
		InsertRecordUpdate val = (InsertRecordUpdate)(object)((update is InsertRecordUpdate) ? update : null);
		if (val != null)
		{
			switch (tableType)
			{
			case ProjectTableType.Task:
			{
				Guid guid2 = (Guid)((Update)val).RecordKey;
				Guid guid3 = (Guid)val.AfterRecordKey;
				int newOutlineLevel = val.NewOutlineLevel;
				ProjectUsageLogging.ProjectUsageLogTag(6051655u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Task, "SWP", guid2, "SessionTokenID", sessionIdToken, "Outline Level", newOutlineLevel, "Previous Task", guid3, "ChangeNumber", changeNumber);
				CreateTaskValue baseValue2 = new CreateTaskValue(guid2, guid3, newOutlineLevel, _context.ResId);
				return calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Task, guid2, new OperationChange(baseValue2), changeNumber);
			}
			case ProjectTableType.Assignment:
			{
				Guid guid = (Guid)((Update)val).RecordKey;
				Guid taskUid = updatedAssnInfoMap[guid].TaskUid;
				Guid resUid = updatedAssnInfoMap[guid].ResUid;
				ProjectUsageLogging.ProjectUsageLogTag(6051656u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "SWP", guid, "SessionTokenID", sessionIdToken, "Task ID", taskUid, "Resource ID", resUid, "ChangeNumber", changeNumber);
				CreateAssignmentValue baseValue = new CreateAssignmentValue(guid, taskUid, resUid);
				return calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Assignment, guid, new OperationChange(baseValue), changeNumber);
			}
			case ProjectTableType.Resource:
				throw new NotImplementedException();
			}
			_context.Error.AddGeneralErrorTag(307592u, ULSCat.msoulscat_PS_ProjectCalcService, "Project : ProcessInsertChange : Table Type Not Supported", PSErrorID.GeneralInvalidValue);
		}
		return null;
	}

	private UpdateResult ProcessDeleteChange(string sessionIdToken, Update update, ProjectTableType tableType, int changeNumber, CalcServiceProxy calcServiceProxy)
	{
		RemoveRecordUpdate val = (RemoveRecordUpdate)(object)((update is RemoveRecordUpdate) ? update : null);
		if (val != null)
		{
			Guid guid = (Guid)((Update)val).RecordKey;
			EntityType entityTypeFromTableType = EngineUtil.GetEntityTypeFromTableType(tableType);
			if (entityTypeFromTableType != EntityType.Invalid && entityTypeFromTableType != EntityType.Project)
			{
				ProjectUsageLogging.ProjectUsageLogTag(6051657u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Delete, GetUsageEntity(entityTypeFromTableType), "SWP", guid, "SessionTokenID", sessionIdToken, "ChangeNumber", changeNumber);
				DeleteEntityValue baseValue = new DeleteEntityValue(entityTypeFromTableType, guid);
				return calcServiceProxy.ApplyChange(sessionIdToken, entityTypeFromTableType, guid, new OperationChange(baseValue), changeNumber);
			}
		}
		return null;
	}

	private UpdateResult ProcessLevelChange(string sessionIdToken, Update update, ProjectTableType tableType, int changeNumber, CalcServiceProxy calcServiceProxy)
	{
		OutlineLevelUpdate val = (OutlineLevelUpdate)(object)((update is OutlineLevelUpdate) ? update : null);
		if (val != null && tableType == ProjectTableType.Task)
		{
			Guid guid = (Guid)((Update)val).RecordKey;
			if (val.LevelDelta > 0)
			{
				ProjectUsageLogging.ProjectUsageLogTag(6051658u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Task, "SWP", guid, "EditOperation", "Indent", "SessionTokenID", sessionIdToken, "ChangeNumber", changeNumber);
				MoteTaskValue baseValue = new MoteTaskValue(guid, fDemote: true);
				return calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Task, guid, new OperationChange(baseValue), changeNumber);
			}
			ProjectUsageLogging.ProjectUsageLogTag(6051659u, ULSCat.msoulscat_PS_ProjectCalcService, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Task, "SWP", guid, "EditOperation", "Outdent", "SessionTokenID", sessionIdToken, "ChangeNumber", changeNumber);
			MoteTaskValue baseValue2 = new MoteTaskValue(guid, fDemote: false);
			return calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Task, guid, new OperationChange(baseValue2), changeNumber);
		}
		return null;
	}

	private IEnumerable<Update> OrderLevelUpdates(IEnumerable<Update> updates)
	{
		List<Update> list = new List<Update>();
		List<Update> list2 = new List<Update>();
		foreach (OutlineLevelUpdate item in updates.OfType<OutlineLevelUpdate>())
		{
			if (item.LevelDelta > 0)
			{
				list.Add((Update)(object)item);
			}
			else
			{
				list2.Add((Update)(object)item);
			}
		}
		list2.Reverse();
		return list.Concat(list2);
	}

	private IEnumerable<Update> CombineAssignmentUpdates(IEnumerable<Update> updates, IDictionary<Guid, AssignmentUpdateInfo> updatedAssnInfoMap, IDictionary<Guid, ProjectTableType> keyTableTypeMap, out IEnumerable<Update> inserts, out IEnumerable<Update> deletes)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		List<Update> list = new List<Update>();
		List<Update> list2 = new List<Update>();
		List<Update> list3 = new List<Update>();
		foreach (Update update in updates)
		{
			Guid guid = (Guid)update.RecordKey;
			if (updatedAssnInfoMap.ContainsKey(guid))
			{
				AssignmentUpdateInfo assnInfo = updatedAssnInfoMap[guid];
				AssnUpdateType updateType = (((int)update.Type != 0) ? AssnUpdateType.Remove : AssnUpdateType.Add);
				AssignedResource item = new AssignedResource(updateType, guid, assnInfo.ResUid);
				Update val = list.FirstOrDefault((Update upd) => (Guid)upd.RecordKey == assnInfo.TaskUid);
				if (val != null)
				{
					int index = list.IndexOf(val);
					Update obj = list[index];
					(((PropUpdate)((obj is PropUpdate) ? obj : null)).NewProp.DataValue as IList<AssignedResource>).Add(item);
				}
				else
				{
					Prop val2 = new Prop(true, false, (object)new List<AssignedResource> { item }, (string)null);
					PropUpdate item2 = new PropUpdate((object)assnInfo.TaskUid, "RES_NAMES", val2);
					list.Add((Update)(object)item2);
				}
				keyTableTypeMap[assnInfo.TaskUid] = ProjectTableType.Task;
			}
			else if ((int)update.Type == 0)
			{
				list2.Add(update);
			}
			else
			{
				list3.Add(update);
			}
		}
		inserts = list2;
		deletes = list3;
		return list;
	}

	internal void HandleFormulaCalcRequest(FormulaRecalcRequest formulaRecalcRequest, Change resultingChange, IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap, IDictionary<string, object> scheduleMessageInfo, Action<List<SingleDataChange>> resultsSetter)
	{
		HandleFormulaCalcRequest(_context, formulaRecalcRequest, resultingChange, resultingKeyTableTypeMap, scheduleMessageInfo, resultsSetter);
	}

	internal static void HandleFormulaCalcRequest(IPlatformContext context, FormulaRecalcRequest formulaRecalcRequest, Change resultingChange, IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap, IDictionary<string, object> scheduleMessageInfo, Action<List<SingleDataChange>> resultsSetter)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		if (formulaRecalcRequest == null || formulaRecalcRequest.valuesToEvaluate == null || formulaRecalcRequest.valuesToEvaluate.Count == 0)
		{
			return;
		}
		try
		{
			SWPFormulaDataProvider sWPFormulaDataProvider = new SWPFormulaDataProvider(context, formulaRecalcRequest);
			FormulaEvaluator formulaEvaluator = new FormulaEvaluator(sWPFormulaDataProvider);
			formulaEvaluator.Evaluate(context);
			IDictionary<FormulaFieldInfo, object> formulaResults = sWPFormulaDataProvider.GetFormulaResults();
			List<SingleDataChange> list = new List<SingleDataChange>();
			foreach (KeyValuePair<FormulaFieldInfo, object> item in formulaResults)
			{
				int fieldId = (int)item.Key.FieldId;
				Guid nodeUid = item.Key.NodeUid;
				int entityId = item.Key.EntityId;
				object value = item.Value;
				CustomFieldDescription customFieldDescription = sWPFormulaDataProvider.GetCustomFieldDescription(fieldId);
				if (customFieldDescription == null)
				{
					continue;
				}
				if (resultingKeyTableTypeMap != null)
				{
					resultingKeyTableTypeMap[customFieldDescription.customFieldUid] = EngineUtil.GetTableTypeFromEntityType((EntityType)entityId);
				}
				if ((fieldId & 0xE0000000u) != 0)
				{
					string text = $"{customFieldDescription.customFieldUid}_GI";
					if (resultingChange != null)
					{
						resultingChange.Updates.Add((Update)new PropUpdate((object)nodeUid, text, new Prop(true, false, value, (string)null)));
					}
				}
				else if (!(customFieldDescription.lookupTableUid != Guid.Empty))
				{
					BaseValue data = CreateBaseValueForCustomFieldType(ref value, (CustomField.LocalType)customFieldDescription.fieldType);
					list.Add(new SingleDataChange
					{
						data = data,
						PID = (uint)fieldId,
						row = nodeUid,
						entityType = (EntityType)entityId
					});
					if (resultingChange != null)
					{
						resultingChange.Updates.Add((Update)new PropUpdate((object)nodeUid, customFieldDescription.customFieldUid.ToString(null, CultureInfo.InvariantCulture), new Prop(true, false, value, (string)null)));
					}
				}
			}
			ULS.SendTraceTag(2380184u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Going to set {0} formula values", list.Count);
			resultsSetter(list);
		}
		catch (Exception ex)
		{
			context.Error.SendTraceTag(1644243u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Failure processing formula evaluation! {0}", ex);
			string allFormulasForLogging = GetAllFormulasForLogging(formulaRecalcRequest);
			context.Error.SendTraceTag(1644244u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Custom field formulas: {0}", PIIUtility.FormatForPIIScrub(allFormulasForLogging));
		}
	}

	private static BaseValue CreateBaseValueForCustomFieldType(ref object value, CustomField.LocalType cfType)
	{
		BaseValue result = null;
		if (value == null)
		{
			return null;
		}
		switch (cfType)
		{
		case CustomField.LocalType.Date:
		case CustomField.LocalType.FinishDate:
		case CustomField.LocalType.StartDate:
			if (value is DateTime)
			{
				value = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime((DateTime)value);
			}
			result = PCSTypeConverter<LongConverter>.Instance.Convert(value);
			break;
		case CustomField.LocalType.Duration:
		{
			LongValue longValue = (LongValue)PCSTypeConverter<LongConverter>.Instance.Convert(value);
			longValue.data *= 10L;
			value = longValue.data;
			result = longValue;
			break;
		}
		case CustomField.LocalType.Flag:
			result = PCSTypeConverter<BooleanConverter>.Instance.Convert(value);
			break;
		case CustomField.LocalType.Number:
			result = (DoubleValue)PCSTypeConverter<DoubleConverter>.Instance.Convert(value);
			break;
		case CustomField.LocalType.Cost:
		{
			DoubleValue doubleValue = (DoubleValue)PCSTypeConverter<DoubleConverter>.Instance.Convert(value);
			doubleValue.data *= 100.0;
			result = doubleValue;
			break;
		}
		case CustomField.LocalType.Text:
			result = PCSTypeConverter<StringConverter>.Instance.Convert(value);
			break;
		}
		return result;
	}

	private static string GetAllFormulasForLogging(FormulaRecalcRequest formulaRecalcRequest)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CustomFieldDescription cfDescription in formulaRecalcRequest.cfDescriptions)
		{
			stringBuilder.AppendFormat("Formula for {0} = {1}\t", cfDescription.customFieldPid, cfDescription.formula);
		}
		return stringBuilder.ToString();
	}

	private void ExtractChangeFromChangesData(ChangesData changesData, Change resultingChange, IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		if (changesData == null || changesData.changes == null)
		{
			return;
		}
		GetCFandLUTdescriptionFromChangesData(changesData, out var cfPidToUidMapping, out var lookupTableValues);
		TextConverter textConverter = new TextConverter(_context);
		textConverter.SetCurrency(new Admin(Context).GetServerCurrency());
		foreach (BaseChange change in changesData.changes)
		{
			if (change == null)
			{
				continue;
			}
			if (change is DeleteChange)
			{
				resultingChange.Updates.Add((Update)new RemoveRecordUpdate((object)change.row));
				resultingKeyTableTypeMap[change.row] = EngineUtil.GetTableTypeFromEntityType(change.entityType);
			}
			else if (change is SingleDataChange && change is SingleDataChange { data: { } data } singleDataChange)
			{
				if (data.Simple)
				{
					ExtractChangeFromPropertyChange(singleDataChange.row, singleDataChange.entityType, singleDataChange.PID, data.GetData(), resultingChange, resultingKeyTableTypeMap, cfPidToUidMapping, lookupTableValues);
				}
				else if (data is FreeformValue data2)
				{
					ExtractChangeFromDurationOrDateChange(singleDataChange, data2, resultingChange);
					resultingKeyTableTypeMap[singleDataChange.row] = EngineUtil.GetTableTypeFromEntityType(EntityType.Task);
				}
				else if (data is LinkValue linkValue)
				{
					ExtractChangeFromLinkPropertyChange(singleDataChange, linkValue, resultingChange);
					resultingKeyTableTypeMap[singleDataChange.row] = EngineUtil.GetTableTypeFromEntityType(EntityType.Task);
				}
				else if (data is AssignedResourcesValue assnRscValues)
				{
					ExtractChangeFromAssignedResorucesValue(singleDataChange, assnRscValues, textConverter, resultingChange, resultingKeyTableTypeMap);
				}
				else if (data is LookUpTableValue { data: not null } lookUpTableValue)
				{
					ExtractChangeFromPropertyChange(singleDataChange.row, singleDataChange.entityType, singleDataChange.PID, lookUpTableValue, resultingChange, resultingKeyTableTypeMap, cfPidToUidMapping, lookupTableValues);
				}
			}
		}
	}

	private static void ExtractChangeFromAssignedResorucesValue(SingleDataChange dataChange, AssignedResourcesValue assnRscValues, TextConverter textConv, Change resultingChange, IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		if (dataChange.entityType == EntityType.Task && assnRscValues.data != null)
		{
			object empty = string.Empty;
			empty = assnRscValues.data.Select(delegate(AssignedResource t)
			{
				ResourceNameInfo rscNameInfo = new ResourceNameInfo(t.name, t.units, ConvertPCSResType(t.type), t.matLabel, t.rateScale, t.cost, t.isBudget);
				return textConv.ResourceNames.PrintResourceName(rscNameInfo);
			}).ToArray();
			resultingChange.Updates.Add((Update)new PropUpdate((object)dataChange.row, "RES_NAMES", new Prop(true, false, empty, (string)null)));
			resultingKeyTableTypeMap[dataChange.row] = EngineUtil.GetTableTypeFromEntityType(EntityType.Task);
		}
	}

	private static void ExtractChangeFromLinkPropertyChange(SingleDataChange dataChange, LinkValue linkValue, Change resultingChange)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (dataChange.entityType != EntityType.Task)
		{
			return;
		}
		List<TaskLink> list = new List<TaskLink>();
		bool flag = dataChange.PID == 188743727;
		if (linkValue.data != null)
		{
			foreach (Link datum in linkValue.data)
			{
				object obj;
				if (datum.lag == 0)
				{
					obj = null;
				}
				else
				{
					GridDuration gridDuration = new GridDuration();
					gridDuration.Value = datum.lag;
					gridDuration.Format = (DurationFormatType)Enum.ToObject(typeof(DurationFormatType), datum.lagFormat);
					obj = gridDuration;
				}
				GridDuration lagDuration = (GridDuration)obj;
				TaskLink taskLink = new TaskLink();
				taskLink.Key = (flag ? datum.predGuid : datum.succGuid);
				taskLink.Type = (LinkType)Enum.ToObject(typeof(LinkType), datum.linkType);
				taskLink.LagDuration = lagDuration;
				taskLink.OptIdx = 0.0;
				TaskLink item = taskLink;
				list.Add(item);
			}
		}
		resultingChange.Updates.Add((Update)new PropUpdate((object)dataChange.row, flag ? "PREDS" : "SUCCESSORS", new Prop(true, false, (object)list, (string)null)));
	}

	private static void ExtractChangeFromPropertyChange(Guid row, EntityType entityType, uint PID, object data, Change resultingChange, IDictionary<Guid, ProjectTableType> resultingKeyTableTypeMap, Dictionary<uint, CustomFieldDescription> cfDescMapping, Dictionary<uint, Dictionary<Guid, object>> lookupTableValues)
	{
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Expected O, but got Unknown
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Expected O, but got Unknown
		Property property = null;
		switch (entityType)
		{
		case EntityType.Project:
			property = EntityCollection.Entities.ProjectEntity.GetProperty((int)PID);
			break;
		case EntityType.Task:
			property = EntityCollection.Entities.TaskEntity.GetProperty((int)PID);
			break;
		case EntityType.Resource:
			property = EntityCollection.Entities.ResourceEntity.GetProperty((int)PID);
			break;
		case EntityType.Assignment:
			property = EntityCollection.Entities.AssignmentEntity.GetProperty((int)PID);
			break;
		default:
			ULS.SendTraceTag(307595u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Project : ExtractChangeFromPropertyChange : Invalid Entity Type" + entityType);
			break;
		}
		LookUpTableValue lookUpTableValue = null;
		if (property == null || (CustomFields.IsLocalCustomField((int)PID) && cfDescMapping.ContainsKey(PID)))
		{
			if (!cfDescMapping.ContainsKey(PID))
			{
				ULS.SendTraceTag(1716618u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Could find property for PID {0}", PID);
				return;
			}
			CustomFieldDescription customFieldDescription = cfDescMapping[PID];
			property = new Property((PropertyType)customFieldDescription.fieldType, (int)PID, customFieldDescription.customFieldUid.ToString("D", CultureInfo.InvariantCulture));
			if ((data as Guid?).HasValue)
			{
				return;
			}
			lookUpTableValue = data as LookUpTableValue;
			if (lookUpTableValue != null)
			{
				if (lookUpTableValue.data == null || lookUpTableValue.data.First() == Guid.Empty)
				{
					return;
				}
				if (!lookupTableValues.ContainsKey(customFieldDescription.customFieldPid))
				{
					ULS.SendTraceTag(2406039u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Missing lookup table value list for PID {0}", PID);
					return;
				}
				foreach (Guid datum in lookUpTableValue.data)
				{
					if (!lookupTableValues[customFieldDescription.customFieldPid].ContainsKey(datum))
					{
						ULS.SendTraceTag(1716620u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Missing lookup table value for custom field update: PID {0} ValueUid {1}", PID, datum);
						return;
					}
				}
				if (customFieldDescription.isMultiValued)
				{
					data = lookUpTableValue.data.Select((Guid ltValue) => new LookupTableGridValue
					{
						itemUid = ltValue,
						itemValue = lookupTableValues[PID][ltValue]
					}).ToList();
				}
				else
				{
					LookupTableGridValue lookupTableGridValue = new LookupTableGridValue();
					lookupTableGridValue.itemUid = lookUpTableValue.data.First();
					lookupTableGridValue.itemValue = lookupTableValues[PID][lookUpTableValue.data.First()];
					data = lookupTableGridValue;
				}
			}
		}
		string text = property.DatabaseColumnName;
		if (ManualFieldUtil.IsBaselineManualField(text))
		{
			text = ManualFieldUtil.ManKeyToEstKey(text);
		}
		if (CustomFields.IsLocalCustomField(property.WinprojPid))
		{
			text = CustomFields.ConvertMdPropIdToMdPropUId(property.WinprojPid).ToString("D", CultureInfo.InvariantCulture);
		}
		if (text == null)
		{
			ULS.SendTraceTag(307596u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Project : ExtractChangeFromPropertyChange : Null Database Column Name");
			return;
		}
		if (lookUpTableValue == null)
		{
			data = ConvertWinProjDataToJSSerializer(property, data);
		}
		Prop val = new Prop(true, false, data, (string)null);
		resultingChange.Updates.Add((Update)new PropUpdate((object)row, text, val));
		resultingKeyTableTypeMap[row] = EngineUtil.GetTableTypeFromEntityType(entityType);
	}

	private static void ExtractChangeFromDurationOrDateChange(SingleDataChange dataChange, FreeformValue data, Change resultingChange)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		if (dataChange.entityType != EntityType.Task)
		{
			return;
		}
		Property property = EntityCollection.Entities.TaskEntity.GetProperty((int)dataChange.PID);
		Entity entityFromEntityType = EngineUtil.GetEntityFromEntityType(dataChange.entityType);
		string text = property.DatabaseColumnName;
		if (ManualFieldUtil.IsBaselineTextField(text))
		{
			text = ManualFieldUtil.ManTextKeyToManKey(text);
			string baselineTableNameFromEntityType = EngineUtil.GetBaselineTableNameFromEntityType(dataChange.entityType);
			property = entityFromEntityType.GetProperty(baselineTableNameFromEntityType + "." + text);
		}
		Prop val = null;
		string text2 = data.text;
		long data2 = data.data;
		if (text2 != null)
		{
			if (!ManualFieldUtil.IsBaselineManualField(text))
			{
				text = ManualFieldUtil.ManKeyToTextKey(text);
			}
			val = new Prop(true, true, (object)text2, text2);
		}
		else
		{
			object value = data2;
			value = ConvertWinProjDataToJSSerializer(property, value);
			if (data is Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue)
			{
				short format = (data as Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue).format;
				GridDuration gridDuration = new GridDuration();
				gridDuration.Value = (int)value;
				gridDuration.Format = (DurationFormatType)Enum.ToObject(typeof(DurationFormatType), format);
				value = gridDuration;
			}
			val = new Prop(true, false, value, (string)null);
		}
		resultingChange.Updates.Add((Update)new PropUpdate((object)dataChange.row, text, val));
	}

	private static void GetCFandLUTdescriptionFromChangesData(ChangesData changesData, out Dictionary<uint, CustomFieldDescription> cfPidToUidMapping, out Dictionary<uint, Dictionary<Guid, object>> lookupTableValues)
	{
		cfPidToUidMapping = new Dictionary<uint, CustomFieldDescription>();
		if (changesData.cfDescs != null)
		{
			cfPidToUidMapping = changesData.cfDescs.ToDictionary((CustomFieldDescription entry) => entry.customFieldPid);
		}
		lookupTableValues = new Dictionary<uint, Dictionary<Guid, object>>();
		if (changesData.ltDescs == null)
		{
			return;
		}
		foreach (LookupTableDescription ltDesc in changesData.ltDescs)
		{
			Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
			Guid[] array = ltDesc.itemUids.ToArray();
			BaseValue[] array2 = ltDesc.itemValues.ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				dictionary[array[num]] = array2[num].GetData();
			}
			lookupTableValues.Add(ltDesc.lookupTablePid, dictionary);
		}
	}

	private string GetJsonFromChanges(IList<Change> changes, IDictionary<Guid, ProjectTableType> tableChangesMap, string updatedAssnInfoMapJson, bool compressGuids, IDictionary<string, object> scheduleErrorInfo, IDictionary<string, object> scheduleMessageInfo, string[] baselineLastSavedStrings = null)
	{
		IDictionary<Guid, AssignmentUpdateInfo> value = SerializerHelpers.DeserializeDictionary<Guid, AssignmentUpdateInfo>(updatedAssnInfoMapJson);
		object value2 = null;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("tableChangesMap", tableChangesMap);
		dictionary.Add("changes", changes);
		dictionary.Add("assnInfo", value);
		dictionary.Add("scheduleErrorInfo", (scheduleErrorInfo.Count != 0) ? scheduleErrorInfo : null);
		dictionary.Add("scheduleMessageInfo", (scheduleMessageInfo.Count != 0) ? scheduleMessageInfo : null);
		dictionary.Add("invalidPropUpdates", value2);
		Dictionary<string, object> dictionary2 = dictionary;
		if (baselineLastSavedStrings != null)
		{
			dictionary2["baselineLastSavedStrings"] = baselineLastSavedStrings;
		}
		if (!compressGuids)
		{
			return SerializerHelpers.SerializeWithoutCompressedGuids(dictionary2);
		}
		return SerializerHelpers.SerializeWithCompressedGuids(dictionary2);
	}

	internal DataSet ReadProjectData(string sessionIdToken, Guid projectUid, string[] fieldNames, ProjectTableType tableType, CustomFieldDefinitionCollection customFieldDefinitions, Filter filter, out List<Guid> customFieldUids, CalcServiceProxy calcServiceProxy, bool readLinks = false)
	{
		EntityType entityTypeFromTableType = EngineUtil.GetEntityTypeFromTableType(tableType);
		ViewFilter pCSFilter = GetPCSFilter(projectUid, customFieldDefinitions, filter, entityTypeFromTableType);
		GetProjectDataInfo projectInfo = BuildProjectInfoForRead(fieldNames, tableType, customFieldDefinitions, entityTypeFromTableType, pCSFilter, readLinks, out customFieldUids);
		ProjectData projectData = null;
		try
		{
			projectData = calcServiceProxy.ReadProjectData(sessionIdToken, projectInfo);
		}
		catch (PcsManagerException pcsExcep)
		{
			HandlePcsManagerException("ReadProjectData", projectUid, pcsExcep);
		}
		if (projectData == null)
		{
			throw new ScheduleWebPartLoadException("Failed to get data from PCS");
		}
		return BuildDataSetForProjectData(projectUid, readLinks, entityTypeFromTableType, projectData);
	}

	private static Dictionary<ProjectTableType, List<uint>> ConvertFieldNamesToPIDs(string[] fieldNames, EntityType entityType, CustomFieldDefinitionCollection customFieldDefinitions, out Dictionary<ProjectTableType, List<Guid>> projectTableTypeCustomFieldUidsMap)
	{
		Dictionary<ProjectTableType, List<uint>> dictionary = new Dictionary<ProjectTableType, List<uint>>();
		projectTableTypeCustomFieldUidsMap = new Dictionary<ProjectTableType, List<Guid>>();
		List<string> list = fieldNames.ToList();
		List<EntityType> list2 = new List<EntityType>();
		list2.Add(entityType);
		if (entityType == EntityType.Assignment)
		{
			list2.Add(EntityType.Resource);
			list2.Add(EntityType.Task);
			string indexColumnFromEntityType = EngineUtil.GetIndexColumnFromEntityType(EntityType.Task);
			string indexColumnFromEntityType2 = EngineUtil.GetIndexColumnFromEntityType(EntityType.Resource);
			if (!list.Contains(indexColumnFromEntityType))
			{
				list.Add(indexColumnFromEntityType);
			}
			if (!list.Contains(indexColumnFromEntityType2))
			{
				list.Add(indexColumnFromEntityType2);
			}
		}
		foreach (EntityType item in list2)
		{
			List<uint> list3 = new List<uint>();
			Entity entityFromEntityType = EngineUtil.GetEntityFromEntityType(item);
			ProjectTableType tableTypeFromEntityType = EngineUtil.GetTableTypeFromEntityType(item);
			string tableNameFromEntityType = EngineUtil.GetTableNameFromEntityType(item);
			string baselineTableNameFromEntityType = EngineUtil.GetBaselineTableNameFromEntityType(item);
			List<Guid> list4 = new List<Guid>();
			List<string> fieldNamesDone = new List<string>();
			foreach (string item2 in list)
			{
				Property property = entityFromEntityType.GetProperty(tableNameFromEntityType + "." + item2);
				if (property != null)
				{
					list3.Add((uint)property.WinprojPid);
					fieldNamesDone.Add(item2);
					continue;
				}
				if (!string.IsNullOrEmpty(baselineTableNameFromEntityType))
				{
					string empty = string.Empty;
					empty = (ManualFieldUtil.IsBaselineManualField(item2) ? ManualFieldUtil.ManKeyToTextKey(item2) : ((!ManualFieldUtil.IsBaselineEstimatedField(item2)) ? item2 : ManualFieldUtil.ManEstKeyToManKey(item2)));
					property = entityFromEntityType.GetProperty(baselineTableNameFromEntityType + "." + empty);
					if (property != null)
					{
						list3.Add((uint)property.WinprojPid);
						fieldNamesDone.Add(item2);
						continue;
					}
				}
				for (int i = 0; i < entityFromEntityType.Properties.Count; i++)
				{
					if (entityFromEntityType.Properties[i].DatabaseColumnName == item2)
					{
						property = entityFromEntityType.Properties[i];
						break;
					}
				}
				if (customFieldDefinitions != null && PSUtility.TryParseGuid(item2, out var guid))
				{
					list4.Add(guid);
					fieldNamesDone.Add(item2);
				}
				else if (property != null)
				{
					list3.Add((uint)property.WinprojPid);
					fieldNamesDone.Add(item2);
				}
			}
			list.RemoveAll((string x) => fieldNamesDone.Contains(x));
			list3 = list3.Distinct().ToList();
			dictionary.Add(tableTypeFromEntityType, list3);
			projectTableTypeCustomFieldUidsMap.Add(tableTypeFromEntityType, list4);
		}
		foreach (string item3 in list)
		{
			ULS.SendTraceTag(1069148u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Engine : ReadProjectData : Failed to convert column {0} to a PID", item3);
		}
		return dictionary;
	}

	internal DataTable ReadProjectCustomFieldData(string sessionInfo, Guid projectUid, IEnumerable<Guid> keys, IEnumerable<Guid> customFields, CustomFieldDefinitionCollection cfDefs, EntityType entityType, CalcServiceProxy calcServiceProxy)
	{
		bool useSecondaryPid = entityType == EntityType.Assignment;
		Dictionary<Guid, Guid> secondaryToPrimaryUidMap = new Dictionary<Guid, Guid>();
		List<Tuple<Guid, int>> source = BuildCustomFieldUidAndPidMapping(customFields, cfDefs, useSecondaryPid, secondaryToPrimaryUidMap);
		Dictionary<int, Guid> dictionary = source.ToDictionary((Tuple<Guid, int> pid) => pid.Item2, (Tuple<Guid, int> pid) => pid.Item1);
		ProjectData projectData = new ProjectData();
		if (source.Any())
		{
			projectData = calcServiceProxy.ReadProjectCustomFieldData(sessionInfo, keys.ToArray(), dictionary.Keys.ToArray(), entityType);
			if (projectData == null)
			{
				throw new ScheduleWebPartLoadException("Failed to get data from PCS");
			}
		}
		string indexColumnFromEntityType = EngineUtil.GetIndexColumnFromEntityType(entityType);
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("PROJ_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn(indexColumnFromEntityType, typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("CUSTOM_FIELD_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("MD_PROP_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("MD_PROP_ID", typeof(int)));
		dataTable.Columns.Add(new DataColumn("FIELD_TYPE_ENUM", typeof(byte)));
		dataTable.Columns.Add(new DataColumn("FLAG_VALUE", typeof(bool)));
		dataTable.Columns.Add(new DataColumn("DUR_VALUE", typeof(int)));
		dataTable.Columns.Add(new DataColumn("NUM_VALUE", typeof(double)));
		dataTable.Columns.Add(new DataColumn("DUR_FMT", typeof(byte)));
		dataTable.Columns.Add(new DataColumn("DATE_VALUE", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("CODE_VALUE", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("TEXT_VALUE", typeof(string)));
		dataTable.Columns.Add(new DataColumn("INDICATOR_VALUE", typeof(int)));
		Dictionary<Tuple<Guid, int>, int> dictionary2 = new Dictionary<Tuple<Guid, int>, int>();
		if (projectData != null && projectData.data != null)
		{
			ProjectTableData projectTableData = projectData.data.Single((ProjectTableData x) => x.tableType == PCSTableType.CustomFieldTable);
			if (projectTableData.data != null)
			{
				foreach (Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData datum in projectTableData.data)
				{
					IEnumerator<int> enumerator2 = projectTableData.pids.GetEnumerator();
					foreach (BaseValue value2 in datum.values)
					{
						if (!enumerator2.MoveNext())
						{
							break;
						}
						if (value2 == null)
						{
							continue;
						}
						int current3 = enumerator2.Current;
						if (value2.Simple)
						{
							object data = value2.GetData();
							if ((current3 & 0x80000000u) != 0)
							{
								dictionary2.Add(new Tuple<Guid, int>(datum.row, (int)((long)current3 & 0x7FFFFFFFL)), (int)(long)data);
							}
							else
							{
								CreateCustomFieldValueRow(cfDefs, projectUid, indexColumnFromEntityType, dataTable, dictionary, datum, current3, data, secondaryToPrimaryUidMap);
							}
						}
						else
						{
							if (!(value2 is LookUpTableValue { data: not null } lookUpTableValue))
							{
								continue;
							}
							foreach (Guid datum2 in lookUpTableValue.data)
							{
								CreateCustomFieldValueRow(cfDefs, projectUid, indexColumnFromEntityType, dataTable, dictionary, datum, current3, datum2, secondaryToPrimaryUidMap);
							}
						}
					}
				}
			}
		}
		foreach (DataRow row in dataTable.Rows)
		{
			Guid item = row.Field<Guid>(indexColumnFromEntityType);
			int item2 = row.Field<int>("MD_PROP_ID");
			if (dictionary2.TryGetValue(new Tuple<Guid, int>(item, item2), out var value) && value != -1)
			{
				row["INDICATOR_VALUE"] = value;
			}
		}
		ConversionTypeManager.ConvertCustomFieldCosts(dataTable, toInternal: false);
		return dataTable;
	}

	private static List<Tuple<Guid, int>> BuildCustomFieldUidAndPidMapping(IEnumerable<Guid> customFields, CustomFieldDefinitionCollection cfDefs, bool useSecondaryPid, Dictionary<Guid, Guid> secondaryToPrimaryUidMap)
	{
		List<Tuple<Guid, int>> list = new List<Tuple<Guid, int>>();
		foreach (Guid customField in customFields)
		{
			if (CustomFields.IsLocalCustomField(customField))
			{
				list.Add(new Tuple<Guid, int>(customField, CustomFields.ConvertMdPropUidToMdPropId(customField)));
				continue;
			}
			CustomFieldDefinition enterpriseCFDefinition = cfDefs.GetEnterpriseCFDefinition(customField);
			if (!useSecondaryPid)
			{
				list.Add(new Tuple<Guid, int>(customField, enterpriseCFDefinition.PropId));
				continue;
			}
			Guid? guid = ((enterpriseCFDefinition.Uid != customField) ? new Guid?(enterpriseCFDefinition.Uid) : enterpriseCFDefinition.SecondaryUid);
			int? num = ((enterpriseCFDefinition.Uid != customField) ? new int?(enterpriseCFDefinition.PropId) : enterpriseCFDefinition.SecondaryPropId);
			if (num.HasValue)
			{
				list.Add(new Tuple<Guid, int>(guid.Value, num.Value));
				secondaryToPrimaryUidMap.Add(guid.Value, customField);
			}
		}
		return list;
	}

	private static void CreateCustomFieldValueRow(CustomFieldDefinitionCollection cfDefs, Guid projectUid, string indexColumn, DataTable dt, Dictionary<int, Guid> pidToUidDic, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData entData, int pid, object value, Dictionary<Guid, Guid> secondaryToPrimaryUidMap)
	{
		DataRow dataRow = dt.NewRow();
		Guid guid = pidToUidDic[pid];
		dataRow["PROJ_UID"] = projectUid;
		dataRow[indexColumn] = entData.row;
		dataRow["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
		dataRow["MD_PROP_UID"] = guid;
		dataRow["MD_PROP_ID"] = pid;
		CustomFieldDefinition customFieldDefinition;
		if (CustomFields.IsLocalCustomField(guid))
		{
			customFieldDefinition = cfDefs.GetLocalCFDefinition(projectUid, guid);
			if (customFieldDefinition == null)
			{
				customFieldDefinition = new CustomFieldDefinition(new DefaultLocalCustomFieldDefinition(guid), null);
			}
		}
		else
		{
			customFieldDefinition = cfDefs.GetEnterpriseCFDefinition(guid);
			if (customFieldDefinition == null && secondaryToPrimaryUidMap.ContainsKey(guid))
			{
				customFieldDefinition = cfDefs.GetEnterpriseCFDefinition(secondaryToPrimaryUidMap[guid]);
			}
		}
		if (customFieldDefinition == null)
		{
			return;
		}
		dataRow["FIELD_TYPE_ENUM"] = (byte)customFieldDefinition.ConvType.Value;
		string columnName = string.Empty;
		if ((customFieldDefinition.LookupTableUid.HasValue && customFieldDefinition.LookupTableUid.Value != Guid.Empty) || CustomFields.IsOutlineCodeCustomField(customFieldDefinition.PropId))
		{
			columnName = "CODE_VALUE";
		}
		else
		{
			switch ((int)customFieldDefinition.ConvType.Value)
			{
			case 9:
				columnName = "NUM_VALUE";
				break;
			case 4:
			case 27:
			case 57:
			{
				columnName = "DATE_VALUE";
				long num = (long)value;
				if (num == -1)
				{
					return;
				}
				value = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime((uint)num);
				break;
			}
			case 6:
				columnName = "DUR_VALUE";
				break;
			case 17:
				columnName = "FLAG_VALUE";
				break;
			case 15:
				columnName = "NUM_VALUE";
				break;
			case 21:
				columnName = "TEXT_VALUE";
				break;
			}
		}
		dataRow[columnName] = value;
		dt.Rows.Add(dataRow);
	}

	public string CheckMissingRequiredCustomFields(string sessionIdToken, Guid projectUid)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectUid))
		{
			return null;
		}
		try
		{
			_context.Error.SendTraceTag(2152030u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CheckMissingRequiredCustomFields called by user {0} on project {1}", _context.ResId, projectUid);
			IEnumerable<Guid> enumerable;
			using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken))
			{
				enumerable = calcServiceProxy.CheckMissingRequiredCustomFields(sessionIdToken);
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (enumerable != null && enumerable.Any())
			{
				foreach (Guid item in enumerable)
				{
					EnterpriseCustomViewField enterpriseViewFieldByMdPropUid = _context.GetEnterpriseViewFieldByMdPropUid(item);
					if (enterpriseViewFieldByMdPropUid == null)
					{
						_context.Error.SendTraceTag(2152031u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Custom field definition was not found. CfUid = {0}", item);
					}
					else
					{
						stringBuilder.Append("\u2002\u2002•\u2002\u2002" + enterpriseViewFieldByMdPropUid.Name + Environment.NewLine);
					}
				}
				string format = PSResourceManager.PSI.GetString("SCHEDULING_REQUIRED_CF_MISSING_ERROR");
				format = string.Format(format, Environment.NewLine + stringBuilder.ToString() + Environment.NewLine);
				return SerializerHelpers.SerializeWithoutCompressedGuids(format);
			}
		}
		catch (PcsManagerException pcsExcep)
		{
			HandlePcsManagerException("CheckMissingRequiredCustomFields", projectUid, pcsExcep);
		}
		return string.Empty;
	}

	private ViewFilter GetPCSFilter(Guid projectUid, CustomFieldDefinitionCollection customFieldDefinitions, Filter filter, EntityType entityType)
	{
		Entity entity = EngineUtil.GetEntityFromEntityType(entityType);
		Func<Filter.FieldBase, Property> convertFieldToProperty = delegate(Filter.FieldBase field)
		{
			ProjectTableType tableTypeFromEntityType = EngineUtil.GetTableTypeFromEntityType(entityType);
			Dictionary<ProjectTableType, List<Guid>> projectTableTypeCustomFieldUidsMap;
			Dictionary<ProjectTableType, List<uint>> dictionary = ConvertFieldNamesToPIDs(new string[1] { field.FieldName }, entityType, customFieldDefinitions, out projectTableTypeCustomFieldUidsMap);
			if (dictionary[tableTypeFromEntityType] != null && dictionary[tableTypeFromEntityType].Count > 0)
			{
				return entity.GetProperty((int)dictionary[tableTypeFromEntityType][0]);
			}
			if (projectTableTypeCustomFieldUidsMap[tableTypeFromEntityType] != null && projectTableTypeCustomFieldUidsMap[tableTypeFromEntityType].Count > 0)
			{
				Guid guid = projectTableTypeCustomFieldUidsMap[tableTypeFromEntityType][0];
				if (CustomFields.IsLocalCustomField(guid))
				{
					return entity.GetProperty(CustomFields.ConvertMdPropUidToMdPropId(guid));
				}
				CustomFieldDefinition enterpriseCFDefinition = customFieldDefinitions.GetEnterpriseCFDefinition(projectTableTypeCustomFieldUidsMap[tableTypeFromEntityType][0]);
				if (enterpriseCFDefinition == null)
				{
					return (Property)null;
				}
				return CreateFakePropertyForCustomField(enterpriseCFDefinition);
			}
			return (Property)null;
		};
		EngineView engineView = new EngineView(convertFieldToProperty, customFieldDefinitions);
		ViewFilter result = null;
		if (filter != null)
		{
			try
			{
				result = engineView.ConvertToPCSFilter(filter.Criteria);
			}
			catch (Filter.InvalidFilterException ex)
			{
				ULS.SendTraceTag(1644246u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Invalid filter when reading project {0}: {1}", projectUid, ex.ToString());
			}
		}
		return result;
	}

	private static GetProjectDataInfo BuildProjectInfoForRead(string[] fieldNames, ProjectTableType tableType, CustomFieldDefinitionCollection customFieldDefinitions, EntityType entityType, ViewFilter viewFilter, bool readLinks, out List<Guid> customFieldUids)
	{
		GetProjectDataInfo getProjectDataInfo = new GetProjectDataInfo();
		Dictionary<ProjectTableType, List<Guid>> projectTableTypeCustomFieldUidsMap;
		Dictionary<ProjectTableType, List<uint>> dictionary = ConvertFieldNamesToPIDs(fieldNames, entityType, customFieldDefinitions, out projectTableTypeCustomFieldUidsMap);
		Dictionary<ProjectTableType, List<Guid>> projectTableTypeCustomFieldUidsMap2;
		Dictionary<ProjectTableType, List<uint>> dictionary2 = ConvertFieldNamesToPIDs(DrilldownQueryInfo.linkFields.ToArray(), EntityType.Constraint, null, out projectTableTypeCustomFieldUidsMap2);
		foreach (ProjectTableType key in dictionary.Keys)
		{
			if (dictionary[key].Count != 0)
			{
				ViewFilter viewFilter2 = ((key == tableType) ? viewFilter : null);
				bool flag = ((key == tableType) ? true : false);
				string filterString = "";
				if (flag && viewFilter2 != null && viewFilter2.filterOperator != null)
				{
					PcsFilter pcsFilter = new PcsFilter();
					filterString = pcsFilter.BuildFilterString(viewFilter2);
				}
				GetProjectTableDataInfo item = new GetProjectTableDataInfo(dictionary[key].ToArray(), EngineUtil.GetEntityTypeFromTableType(key), filterString, flag);
				getProjectDataInfo.data.Add(item);
			}
		}
		if (readLinks)
		{
			GetProjectTableDataInfo item2 = new GetProjectTableDataInfo(dictionary2[ProjectTableType.Constraint].ToArray(), EntityType.Constraint, null, setView: false);
			getProjectDataInfo.data.Add(item2);
		}
		customFieldUids = projectTableTypeCustomFieldUidsMap[tableType];
		return getProjectDataInfo;
	}

	private DataSet BuildDataSetForProjectData(Guid projectUid, bool readLinks, EntityType entityType, ProjectData projData)
	{
		DataSet dataSet = new DataSet();
		DataTable table = BuildDataTableForProjectMainData(entityType, projData);
		dataSet.Tables.Add(table);
		if (readLinks)
		{
			DataTable table2 = BuildDataTableForProjectLinkData(projData);
			dataSet.Tables.Add(table2);
		}
		if (entityType == EntityType.Task)
		{
			DataTable table3 = BuildDataTableForTaskHierarchyData(projectUid, projData);
			dataSet.Tables.Add(table3);
		}
		return dataSet;
	}

	private DataTable BuildDataTableForProjectMainData(EntityType entityType, ProjectData projData)
	{
		DataTable dataTable = BuildDataTableForProjectData(entityType, projData);
		switch (entityType)
		{
		case EntityType.Assignment:
		{
			DataTable dtContributingTable = BuildDataTableForProjectData(EntityType.Resource, projData);
			DataTable dtContributingTable2 = BuildDataTableForProjectData(EntityType.Task, projData);
			dataTable = CopyDataToMainTable(dataTable, dtContributingTable, EntityType.Resource);
			dataTable = CopyDataToMainTable(dataTable, dtContributingTable2, EntityType.Task);
			break;
		}
		default:
			_ = 3;
			break;
		case EntityType.Task:
			break;
		}
		dataTable.TableName = MainTable;
		return dataTable;
	}

	private DataTable BuildDataTableForProjectData(EntityType entityType, ProjectData projData)
	{
		DataTable dataTable = new DataTable();
		if (projData != null && projData.data != null)
		{
			ProjectTableData projectTableData = projData.data.SingleOrDefault((ProjectTableData x) => x.tableType == EngineUtil.GetPCSTableTypeFromEntityType(entityType));
			if (projectTableData == null)
			{
				return dataTable;
			}
			dataTable = GenerateDataTableForProjectData(entityType, projectTableData);
			ExtractProjectData(projectTableData, entityType, dataTable);
		}
		return dataTable;
	}

	private DataTable BuildDataTableForProjectLinkData(ProjectData projData)
	{
		DataTable dataTable = new DataTable();
		if (projData != null && projData.data != null)
		{
			ProjectTableData projectTableData = projData.data.Single((ProjectTableData x) => x.tableType == PCSTableType.DependencyTable);
			if (projectTableData == null)
			{
				return dataTable;
			}
			dataTable = GenerateDataTableForProjectLinkData();
			ExtractProjectLinksData(projectTableData, dataTable);
		}
		return dataTable;
	}

	private DataTable BuildDataTableForTaskHierarchyData(Guid projectUid, ProjectData projData)
	{
		DataTable dataTable = new DataTable();
		if (projData != null && projData.data != null)
		{
			ProjectTableData projectTableData = projData.data.Single((ProjectTableData x) => x.tableType == PCSTableType.HierarchyTable);
			if (projectTableData == null)
			{
				return dataTable;
			}
			dataTable = GenerateDataTableForTaskHierarchyData();
			ExtractTaskHierarchyData(projectTableData, projectUid, dataTable);
		}
		return dataTable;
	}

	private static DataTable GenerateDataTableForProjectData(EntityType entityType, ProjectTableData projData)
	{
		Entity entityFromEntityType = EngineUtil.GetEntityFromEntityType(entityType);
		DataTable dataTable = new DataTable();
		if (projData == null || projData.pids == null)
		{
			return dataTable;
		}
		DataColumn dataColumn = new DataColumn(EngineUtil.GetIndexColumnFromEntityType(entityType), typeof(Guid));
		dataTable.Columns.Add(dataColumn);
		dataTable.PrimaryKey = new DataColumn[1] { dataColumn };
		foreach (int pid in projData.pids)
		{
			Property property = entityFromEntityType.GetProperty(pid);
			if (property == null)
			{
				continue;
			}
			string text = property.DatabaseColumnName;
			if (text != null && !dataTable.Columns.Contains(text))
			{
				dataTable.Columns.Add(new DataColumn(text, typeof(object)));
			}
			string text2 = string.Empty;
			if (ManualFieldUtil.IsBaselineManualField(text))
			{
				text2 = ManualFieldUtil.ManKeyToEstKey(text);
			}
			else if (ManualFieldUtil.IsBaselineTextField(text))
			{
				text2 = ManualFieldUtil.ManTextKeyToManKey(text);
				text = text2;
			}
			else if (ManualFieldUtil.IsManualField(text))
			{
				text2 = ManualFieldUtil.ManKeyToTextKey(text);
			}
			if (!string.IsNullOrEmpty(text2) && !dataTable.Columns.Contains(text2))
			{
				dataTable.Columns.Add(new DataColumn(text2, typeof(object)));
			}
			if (ManualFieldUtil.IsDurationField(text))
			{
				string text3 = ManualFieldUtil.ManKeyToFormatKey(text);
				if (!string.IsNullOrEmpty(text3) && !dataTable.Columns.Contains(text3))
				{
					dataTable.Columns.Add(new DataColumn(text3, typeof(object)));
				}
			}
		}
		return dataTable;
	}

	private static DataTable GenerateDataTableForProjectLinkData()
	{
		DataTable dt = new DataTable(DependencyTable);
		DrilldownQueryInfo.linkFields.Apply(delegate(string columnName)
		{
			dt.Columns.Add(new DataColumn(columnName, typeof(object)));
		});
		return dt;
	}

	private static DataTable GenerateDataTableForTaskHierarchyData()
	{
		DataTable dataTable = new DataTable(HierarchyTable);
		dataTable.Columns.Add(new DataColumn("TASK_ID", typeof(object)));
		dataTable.Columns.Add(new DataColumn("TASK_UID", typeof(object)));
		dataTable.Columns.Add(new DataColumn("PARENT_TASK_ID", typeof(object)));
		dataTable.Columns.Add(new DataColumn("PROJ_UID", typeof(object)));
		dataTable.Columns.Add(new DataColumn("TASK_EXT_PROJ_UID", typeof(object)));
		dataTable.Columns.Add(new DataColumn("TASK_IS_SUBPROJ", typeof(object)));
		return dataTable;
	}

	private void ExtractProjectData(ProjectTableData projData, EntityType entityType, DataTable dt)
	{
		if (projData == null || projData.data == null)
		{
			return;
		}
		Entity entityFromEntityType = EngineUtil.GetEntityFromEntityType(entityType);
		TextConverter textConv = new TextConverter(_context);
		textConv.SetCurrency(new Admin(Context).GetServerCurrency());
		foreach (Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData datum in projData.data)
		{
			DataRow dataRow = dt.NewRow();
			dataRow[EngineUtil.GetIndexColumnFromEntityType(entityType)] = datum.row;
			IEnumerator<int> enumerator2 = projData.pids.GetEnumerator();
			foreach (BaseValue value3 in datum.values)
			{
				if (!enumerator2.MoveNext())
				{
					break;
				}
				int current3 = enumerator2.Current;
				Property property = entityFromEntityType.GetProperty(current3);
				if (property == null)
				{
					continue;
				}
				string text = property.DatabaseColumnName;
				if (value3.Simple)
				{
					if (ManualFieldUtil.IsBaselineManualField(text))
					{
						text = ManualFieldUtil.ManKeyToEstKey(text);
					}
					object data = value3.GetData();
					data = ConvertWinProjDataToJSSerializer(property, data);
					dataRow[text] = data;
				}
				else if (value3 is FreeformValue)
				{
					if (ManualFieldUtil.IsBaselineTextField(text))
					{
						text = ManualFieldUtil.ManTextKeyToManKey(text);
						string baselineTableNameFromEntityType = EngineUtil.GetBaselineTableNameFromEntityType(EntityType.Task);
						property = entityFromEntityType.GetProperty(baselineTableNameFromEntityType + "." + text);
					}
					FreeformValue freeformValue = value3 as FreeformValue;
					string text2 = freeformValue.text;
					long data2 = freeformValue.data;
					if (text2 != null)
					{
						string columnName = ManualFieldUtil.ManKeyToTextKey(text);
						dataRow[columnName] = text2;
						continue;
					}
					object value = ConvertWinProjDataToJSSerializer(property, data2);
					dataRow[text] = value;
					if (value3 is Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue)
					{
						string text3 = ManualFieldUtil.ManKeyToFormatKey(text);
						if (!string.IsNullOrEmpty(text3))
						{
							dataRow[text3] = (value3 as Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue).format;
						}
					}
				}
				else
				{
					if (!(value3 is AssignedResourcesValue))
					{
						continue;
					}
					AssignedResourcesValue assignedResourcesValue = value3 as AssignedResourcesValue;
					object value2 = string.Empty;
					if (assignedResourcesValue.data != null)
					{
						value2 = assignedResourcesValue.data.Select(delegate(AssignedResource t)
						{
							ResourceNameInfo rscNameInfo = new ResourceNameInfo(t.name, t.units, ConvertPCSResType(t.type), t.matLabel, t.rateScale, t.cost, t.isBudget);
							return textConv.ResourceNames.PrintResourceName(rscNameInfo, fSkipPrintLabel: true);
						}).ToArray();
					}
					dataRow[text] = value2;
				}
			}
			dt.Rows.Add(dataRow);
		}
	}

	private void ExtractProjectLinksData(ProjectTableData projLinkData, DataTable dt)
	{
		if (projLinkData == null || projLinkData.data == null)
		{
			return;
		}
		Entity constraintEntity = EntityCollection.Entities.ConstraintEntity;
		foreach (Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData datum in projLinkData.data)
		{
			DataRow dataRow = dt.NewRow();
			IEnumerator<int> enumerator2 = projLinkData.pids.GetEnumerator();
			foreach (BaseValue value in datum.values)
			{
				if (!enumerator2.MoveNext())
				{
					break;
				}
				int current3 = enumerator2.Current;
				Property property = constraintEntity.GetProperty(current3);
				if (property != null)
				{
					string databaseColumnName = property.DatabaseColumnName;
					if (value.Simple)
					{
						object data = value.GetData();
						data = ConvertWinProjDataToJSSerializer(property, data);
						dataRow[databaseColumnName] = data;
					}
				}
			}
			dt.Rows.Add(dataRow);
		}
	}

	private void ExtractTaskHierarchyData(ProjectTableData projData, Guid projectUid, DataTable dt)
	{
		if (projData == null || projData.data == null)
		{
			return;
		}
		foreach (Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData datum in projData.data)
		{
			DataRow dataRow = dt.NewRow();
			IEnumerator<int> enumerator2 = projData.pids.GetEnumerator();
			foreach (BaseValue value in datum.values)
			{
				if (!enumerator2.MoveNext())
				{
					break;
				}
				int current3 = enumerator2.Current;
				Property property = CreateFakePropertyForHierarchy(current3);
				if (property != null)
				{
					string databaseColumnName = property.DatabaseColumnName;
					if (value.Simple)
					{
						object data = value.GetData();
						data = ConvertWinProjDataToJSSerializer(property, data);
						dataRow[databaseColumnName] = data;
					}
				}
			}
			dataRow["TASK_UID"] = datum.row;
			dataRow["PROJ_UID"] = projectUid;
			dt.Rows.Add(dataRow);
		}
	}

	private static DataTable CopyDataToMainTable(DataTable dtMainTable, DataTable dtContributingTable, EntityType primaryKeyEntityType)
	{
		if (dtContributingTable.Rows.Count == 0)
		{
			return dtMainTable;
		}
		DataTable dataTable = new DataTable();
		foreach (DataColumn column in dtMainTable.Columns)
		{
			if (!dataTable.Columns.Contains(column.ColumnName))
			{
				dataTable.Columns.Add(new DataColumn(column.ColumnName, column.DataType));
			}
		}
		foreach (DataColumn column2 in dtContributingTable.Columns)
		{
			if (!dataTable.Columns.Contains(column2.ColumnName))
			{
				dataTable.Columns.Add(new DataColumn(column2.ColumnName, column2.DataType));
			}
		}
		foreach (DataRow row in dtMainTable.Rows)
		{
			DataRow dataRow2 = dataTable.NewRow();
			foreach (DataColumn column3 in dtMainTable.Columns)
			{
				dataRow2[column3.ColumnName] = row[column3.ColumnName];
			}
			DataRow dataRow3 = dtContributingTable.Rows.Find(row[EngineUtil.GetIndexColumnFromEntityType(primaryKeyEntityType)]);
			if (dataRow3 != null)
			{
				foreach (DataColumn column4 in dtContributingTable.Columns)
				{
					dataRow2[column4.ColumnName] = dataRow3[column4.ColumnName];
				}
			}
			dataTable.Rows.Add(dataRow2);
		}
		return dataTable;
	}

	private static Microsoft.Office.Project.Server.Library.Resource.CoreType ConvertPCSResType(ResourceType resourceType)
	{
		return resourceType switch
		{
			ResourceType.Cost => Microsoft.Office.Project.Server.Library.Resource.CoreType.Cost, 
			ResourceType.Material => Microsoft.Office.Project.Server.Library.Resource.CoreType.Material, 
			ResourceType.Work => Microsoft.Office.Project.Server.Library.Resource.CoreType.Work, 
			_ => throw new ArgumentException("invalid resource type"), 
		};
	}

	internal static object ConvertWinProjDataToJSSerializer(Property prop, object value)
	{
		try
		{
			switch (prop.Type)
			{
			case PropertyType.DateEng96:
			case PropertyType.FinishDateEng96:
			{
				long num = (long)value;
				if (num == -1)
				{
					return null;
				}
				return Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime((uint)num);
			}
			case PropertyType.PercentEng96:
			case PropertyType.DurationEng96:
			case PropertyType.WordEng96:
			case PropertyType.LinkEng96:
			case PropertyType.ElapedDurEng96:
				return (int)(long)value;
			case PropertyType.UnitsEng96:
				return (double)value * 10000.0;
			case PropertyType.CostEng96:
				return (double)value / 100.0;
			case PropertyType.ExIdEng96:
				return (int)(long)value;
			}
		}
		catch (InvalidCastException)
		{
			ULS.SendTraceTag(307599u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Project : Failed to convert value {0} for property {1}", prop.DatabaseColumnName, PIIUtility.FormatForPIIScrub(value));
		}
		return value;
	}

	private Property CreateFakePropertyForCustomField(CustomFieldDefinition cfDef)
	{
		PropertyType propertyType = PropertyType.NotSure;
		return new Property(cfDef.ConvType switch
		{
			ConversionType.Date => PropertyType.DateEng96, 
			ConversionType.FinishDate => PropertyType.FinishDateEng96, 
			ConversionType.StartDate => PropertyType.DateEng96, 
			ConversionType.Duration => PropertyType.DurationEng96, 
			ConversionType.YesNo => PropertyType.YesNoEng96, 
			ConversionType.Number => PropertyType.NumberEng96, 
			ConversionType.String => PropertyType.StringEng96, 
			ConversionType.Cost => PropertyType.CostEng96, 
			_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unsupported custom field type '{0}'", new object[1] { cfDef.ConvType })), 
		}, cfDef.PropId, string.Empty, string.Empty, 0, VarEnum.VT_UNKNOWN, string.Empty, Classification.Unclassified, isFixedLength: false, mayDefer: false);
	}

	private Property CreateFakePropertyForHierarchy(int pid)
	{
		string databaseColumnName = string.Empty;
		PropertyType propertyType = PropertyType.NotSure;
		switch (pid)
		{
		case 188743815:
			databaseColumnName = "PARENT_TASK_ID";
			propertyType = PropertyType.WordEng96;
			break;
		case 188743703:
			databaseColumnName = "TASK_ID";
			propertyType = PropertyType.WordEng96;
			break;
		case 188743811:
			databaseColumnName = "TASK_IS_SUBPROJ";
			break;
		case 188744849:
			databaseColumnName = "TASK_EXT_PROJ_UID";
			break;
		}
		return new Property(propertyType, pid, string.Empty, databaseColumnName, 0, VarEnum.VT_UNKNOWN, string.Empty, Classification.Unclassified, isFixedLength: false, mayDefer: false);
	}

	public bool IsActiveMonitorProjectWorking()
	{
		if (_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ViewProjectView,
			PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional
		}))
		{
			if (!_context.Dal.Working.Project.CheckProjectNameExists(activeMonitorProjectName))
			{
				ProjectDataSet projectDataSet = new ProjectDataSet();
				ProjectDataSet.ProjectRow projectRow = projectDataSet.Project.NewProjectRow();
				projectRow.PROJ_UID = activeMonitorProjectGuid;
				projectRow.PROJ_NAME = activeMonitorProjectName;
				projectDataSet.Project.AddProjectRow(projectRow);
				ProjectDataSet.TaskRow taskRow = projectDataSet.Task.NewTaskRow();
				taskRow.TASK_UID = activeMonitorTaskGuid;
				taskRow.TASK_NAME = activeMonitorTaskName;
				taskRow.PROJ_UID = activeMonitorProjectGuid;
				projectDataSet.Task.AddTaskRow(taskRow);
				if (!SavePublishActiveMonitorProject(projectDataSet))
				{
					return false;
				}
			}
			string empty = string.Empty;
			if (_context.Security.AccessCheckProjectAnyOf(new Guid[2]
			{
				PSSecurityCategoryPermission.OpenProject,
				PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
			}, activeMonitorProjectGuid))
			{
				try
				{
					ULS.SendTraceTag(3725459u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Active Monitoring: Opening the Active Monitoring Project");
					EngineSessionState sessionState = EngineSessionState.Initialized;
					using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, (Guid?)null);
					empty = calcServiceProxy.OpenProjectRemappedProject(activeMonitorProjectGuid, activeMonitorProjectGuid, ref sessionState, EngineSessionType.SWP);
					if (string.IsNullOrEmpty(empty))
					{
						ULS.SendTraceTag(6354260u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "IsActiveMonitorProjectWorking - Session token is null for project {0}", activeMonitorProjectGuid);
						_context.Error.AddGeneralErrorTag(6354261u, ULSCat.msoulscat_PS_ProjectCalcService, "Project", PSErrorID.ProjectPCSSessionInvalid);
						return false;
					}
					ULS.SendTraceTag(3725460u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Active Monitoring: Creating a task in the Active Monitoring Project");
					Guid guid = PSUtility.NewSequentialUid();
					Guid taskAfterGuid = activeMonitorTaskGuid;
					int outlineLevel = 1;
					int num = 1;
					CreateTaskValue baseValue = new CreateTaskValue(guid, taskAfterGuid, outlineLevel, _context.ResId);
					calcServiceProxy.ApplyChange(empty, EntityType.Task, guid, new OperationChange(baseValue), num++);
					ULS.SendTraceTag(3725461u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Active Monitoring: Deleting a task in the Active Monitoring Project");
					DeleteEntityValue baseValue2 = new DeleteEntityValue(EntityType.Task, guid);
					calcServiceProxy.ApplyChange(empty, EntityType.Task, guid, new OperationChange(baseValue2), num++);
					ULS.SendTraceTag(3725462u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Active Monitoring: Closing the Active Monitoring Project");
					calcServiceProxy.CloseProject(empty, activeMonitorProjectGuid, ref sessionState);
				}
				catch (PcsManagerException ex)
				{
					if (ex.InnerException is SqlServerPcsException)
					{
						ULS.SendTraceTag(6164994u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "IsActiveMonitorProjectWorking - {0}: {1}", ex, ex.InnerException);
					}
					else
					{
						ULS.SendExceptionTag(3725463u, ULSCat.msoulscat_PS_ProjectCalcService, ex, "Active Monitoring: Communication with the worker failed");
						_context.Error.AddGeneralErrorTag(3725464u, ULSCat.msoulscat_PS_ProjectCalcService, "Project", PSErrorID.ProjectCannotComunicateWithPCS);
					}
					return false;
				}
			}
			return true;
		}
		_context.Error.AddGeneralErrorTag(3725465u, ULSCat.msoulscat_PS_ProjectCalcService, "Project", PSErrorID.GeneralSecurityAccessDenied);
		return false;
	}

	private bool SavePublishActiveMonitorProject(ProjectDataSet projectDataSet)
	{
		Project project = new Project(_context);
		Guid guid = PSUtility.NewSequentialUid();
		project.QueueCreateProject_WithoutRequiredCF(guid, projectDataSet, validateOnly: false);
		ULS.SendTraceTag(3725455u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Active Monitoring: Called QueueCreateProject");
		if (!ActiveMonitorQueueJob(guid))
		{
			ULS.SendTraceTag(3725456u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Active Monitoring: Project Taking too long to Create");
			return false;
		}
		Guid guid2 = PSUtility.NewSequentialUid();
		project.QueuePublish(guid2, projectDataSet.Project[0].PROJ_UID, fullPublish: true, new ProjectSiteConfiguration(string.Empty), PSSecurityCategoryPermission.PublishProject, bypassOwnerValidation: false, addIdeaListLink: true);
		ULS.SendTraceTag(3725457u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Active Monitoring: Called QueuePublish");
		if (!ActiveMonitorQueueJob(guid2))
		{
			ULS.SendTraceTag(3725458u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Active Monitoring: Project Taking too long to Publish");
			return false;
		}
		return true;
	}

	private bool ActiveMonitorQueueJob(Guid jobId)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		DateTime utcNow = DateTime.UtcNow;
		string errorString;
		while (queueSystem.GetJobCompletionState(jobId, out errorString) != QueueConstants.JobState.Success)
		{
			if ((DateTime.UtcNow - utcNow).TotalMinutes > 1.0)
			{
				return false;
			}
			Thread.Sleep(20);
		}
		return true;
	}

	private void HandlePcsManagerException(string operationName, Guid projectUid, PcsManagerException pcsExcep)
	{
		if (pcsExcep.InnerException is InvalidSessionException ex)
		{
			ULS.SendTraceTag(1683602u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Invalid session! Worker = {0} - TrackingId = {1} - InnerException = {2} - Exception {3}", ex.WorkerGuid, ex.TrackingGuid, ex, pcsExcep);
			_context.Error.AddGeneralErrorTag(1683603u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ProjectPCSSessionInvalid.ToString(), PSErrorID.ProjectPCSSessionInvalid);
			return;
		}
		if (pcsExcep.InnerException is SqlServerPcsException)
		{
			ULS.SendTraceTag(6164995u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "{0}-{1}: {2}", operationName, pcsExcep, pcsExcep.InnerException);
			return;
		}
		if (pcsExcep.InnerException is WorkerLoadFailedException ex3)
		{
			ULS.SendTraceTag(7743315u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Woker load failed! : {0}", ex3);
			_context.Error.AddGeneralErrorTag(7743316u, ULSCat.msoulscat_PS_ProjectCalcService, ex3.ErrorID.ToString(), ex3.ErrorID);
			return;
		}
		if (!KillSwitch.RemoveUserNameLoggingKillSwitch_IsActivated)
		{
			ULS.SendTraceTag(1683604u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "{0} failed to communicate with the PCS worker for project Id: {1} for user: {2} -- Exception: {3}", operationName, projectUid, _context.ResId, pcsExcep);
		}
		else
		{
			ULS.SendTraceTag(35997027u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "{0} failed to communicate with the PCS worker for project Id: {1} for username: {2} -- Exception: {3}", operationName, projectUid, PIIUtility.FormatForPIIScrub(_context.UserName), pcsExcep);
		}
		_context.Error.AddGeneralErrorTag(1683605u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ProjectCannotComunicateWithPCS.ToString(), PSErrorID.ProjectCannotComunicateWithPCS);
	}

	private ProjectUsageLogging.Entity GetUsageEntity(EntityType entityType)
	{
		return entityType switch
		{
			EntityType.Task => ProjectUsageLogging.Entity.Task, 
			EntityType.Resource => ProjectUsageLogging.Entity.Resource, 
			EntityType.Assignment => ProjectUsageLogging.Entity.Assignment, 
			EntityType.Project => ProjectUsageLogging.Entity.Project, 
			EntityType.Constraint => ProjectUsageLogging.Entity.Task, 
			_ => ProjectUsageLogging.Entity.Project, 
		};
	}

	internal void LoadProjectDrilldownProps(IDictionary<string, GridField> gridFields, ProjectDrilldownViewPropertyGroup fields, Filter f, DrilldownQueryInfo info)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		SerializerHelpers.FilterFieldSetIntersect(fields.Fields, f.Fields);
		fields.NCFields = FieldEditingInfo.Shared.ReadWriteTaskFieldsWithNC.Concat(FieldEditingInfo.Shared.ReadWriteAssnFields);
		foreach (Filter.FieldBase field in f.Fields)
		{
			if (field is Filter.CustomField)
			{
				continue;
			}
			FieldEditType fieldEditType = FieldEditingInfo.Shared.GetFieldEditType(field.FieldName, info.EditingEnabled && info.ProtectedActuals);
			if (fieldEditType != FieldEditType.ReadOnly)
			{
				ConversionType? conversionType = ConversionTypeManager.GetConversionType(_context, field.FieldName, ViewConstants.ViewType.PROJECT);
				if (!conversionType.HasValue || TextConverter.GetSystemType(conversionType.Value) == null)
				{
					fieldEditType = FieldEditType.ReadOnly;
				}
			}
			gridFields[field.FieldName].EditMode = (EditMode)((info.EditingEnabled && (fieldEditType == FieldEditType.ReadWrite || fieldEditType == FieldEditType.ReadWriteWithNodeConsistency)) ? 3 : 0);
			if (info.Type == ProjectTableType.Assignment && (int)gridFields[field.FieldName].EditMode != 0 && !FieldEditingInfo.Shared.ReadWriteAssnFields.Contains(field.FieldName))
			{
				gridFields[field.FieldName].EditMode = (EditMode)0;
			}
			if (info.Type == ProjectTableType.Resource && (int)gridFields[field.FieldName].EditMode != 0)
			{
				gridFields[field.FieldName].EditMode = (EditMode)0;
			}
		}
		fields.FilterXml = string.Format(CultureInfo.InvariantCulture, "<![CDATA[{0}]]>", new object[1] { f.GetXml() });
		fields.TableType = (int)info.Type;
	}

	private DrilldownQueryInfo GetProjectDrilldownQueryInfo(ProjectTableType type, Guid masterProjUid, IEnumerable<Guid> subProjUids, bool showProjectSummaryTask, IPlatformContext context, DataStoreEnum store, Filter filter, Guid ganttSchemeUid, bool disableGantt, string sessionInfo, CalcServiceProxy calcServiceProxy, TimeSpan utcOffset)
	{
		DrilldownQueryInfo result = null;
		Guid guid = (disableGantt ? Guid.Empty : ganttSchemeUid);
		switch (type)
		{
		case ProjectTableType.Task:
			result = new TaskTableQueryInfo(masterProjUid, subProjUids, showProjectSummaryTask, context, store, this, filter, guid, sessionInfo, calcServiceProxy, utcOffset);
			break;
		case ProjectTableType.Assignment:
			result = new AssignmentTableQueryInfo(masterProjUid, subProjUids, context, store, this, filter, guid, sessionInfo, calcServiceProxy, utcOffset);
			break;
		case ProjectTableType.Resource:
			result = new ResourceTableQueryInfo(masterProjUid, subProjUids, context, store, this, filter, sessionInfo, calcServiceProxy, utcOffset);
			break;
		default:
			ULS.SendTraceTag(4784662u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Schedule Web Part does not handle the a Table Type equal to {0}", type.ToString());
			break;
		}
		return result;
	}

	private static void ComputeHierarchyUpdates(DataTable trimmedTable, GridSerializer gs, TaskTableQueryInfo info, IEnumerable<Guid> subProjUids)
	{
		if (info.IsMasterProject)
		{
			IDictionary<Guid, DataRow> idx = trimmedTable.BuildIndex(delegate(DataRow dr)
			{
				Guid? guid = dr[gs.KeyColumnName] as Guid?;
				return (!guid.HasValue) ? Guid.Empty : guid.Value;
			});
			gs.AdditionalParams["HierarchyUpdates"] = (from taskUid in subProjUids.SelectMany((Guid projUid) => info.GetParentKeysForExpandedSubproj(projUid))
				where idx.ContainsKey(taskUid)
				select taskUid).ToDictionary((Guid taskUid) => taskUid, (Guid taskUid) => idx[taskUid][gs.HierarchyDescendantCountColumnName], ignoreMultipleEntries: true);
		}
	}

	internal static void TurnOffAutoFilterForColumn(GridSerializer gs, string columnKey)
	{
		if (gs.GridColumnMap.ContainsKey(columnKey))
		{
			gs.GridColumnMap[columnKey].IsAutoFilterable = false;
		}
	}

	internal void AddIndicatorColumn(GridSerializer gs, bool isProjectCenter)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected O, but got Unknown
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Expected O, but got Unknown
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected O, but got Unknown
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected O, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected O, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected O, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		string text = "IndicatorLookupType";
		GridField val = new GridField();
		val.FieldKey = "Indicators";
		val.EditMode = (EditMode)0;
		val.MultiValue = true;
		val.SerializeDataValue = true;
		val.PropertyTypeId = text;
		val.CustomComparer = new ValueComparer(new IndicatorComparer().Compare);
		GridField val2 = val;
		gs.GridFields = ((IEnumerable<GridField>)(object)new GridField[1] { val2 }).Concat(gs.GridFields).ToArray();
		if (!gs.GridColumnMap.ContainsKey("Indicators"))
		{
			GridColumn val3 = new GridColumn();
			((BaseGridColumn)val3).ColumnKey = val2.FieldKey;
			((BaseGridColumn)val3).Name = PSResourceManager.PSI.GetString("PROJ_SHARED_INDICATORS_TOOLTIP", Context.LanguageCulture);
			((BaseGridColumn)val3).ImgSrc = PsSharePointUtils.GetWssImagePath(Context.Site, "info16by16.gif");
			val3.IsAutoFilterable = false;
			((BaseGridColumn)val3).Width = 30;
			GridColumn val4 = val3;
			gs.GridColumns = ((IEnumerable<GridColumn>)(object)new GridColumn[1] { val4 }).Concat(gs.GridColumns).ToArray();
		}
		string pwaImagePath = PsSharePointUtils.GetPwaImagePath(Context.Site, string.Empty);
		if (isProjectCenter)
		{
			LookupTypeItem[] array = (LookupTypeItem[])(object)new LookupTypeItem[6];
			LookupTypeItem val5 = new LookupTypeItem((object)ProjectQueryInfo.Indicator.ProjTypeFromSharePoint, PSResourceManager.PSI.GetString("PROJ_CENTER_PROJECT_FROM_SHAREPOINT_TOOLTIP_ALT", Context.LanguageCulture));
			val5.ImageUrl = pwaImagePath + "CenterSPProject.png";
			array[0] = val5;
			LookupTypeItem val6 = new LookupTypeItem((object)ProjectQueryInfo.Indicator.ProjTypeNormalProject, PSResourceManager.PSI.GetString("PROJ_CENTER_ENTERPRISE_PROJECT_TOOLTIP_ALT", Context.LanguageCulture));
			val6.ImageUrl = pwaImagePath + "CenterNormalProject.png";
			array[1] = val6;
			LookupTypeItem val7 = new LookupTypeItem((object)ProjectQueryInfo.Indicator.ProjTypeMasterProject, PSResourceManager.PSI.GetString("PROJ_CENTER_MASTER_PROJECT_TOOLTIP_ALT", Context.LanguageCulture));
			val7.ImageUrl = pwaImagePath + "CenterMasterProject.png";
			array[2] = val7;
			LookupTypeItem val8 = new LookupTypeItem((object)ProjectQueryInfo.Indicator.Issue, PSResourceManager.PSI.GetString("PROJ_CENTER_ISSUES_TOOLTIP", Context.LanguageCulture));
			val8.ImageUrl = pwaImagePath + "PWAIssue.gif";
			array[3] = val8;
			LookupTypeItem val9 = new LookupTypeItem((object)ProjectQueryInfo.Indicator.Risk, PSResourceManager.PSI.GetString("PROJ_CENTER_RISKS_TOOLTIP", Context.LanguageCulture));
			val9.ImageUrl = pwaImagePath + "PWARisks.gif";
			array[4] = val9;
			LookupTypeItem val10 = new LookupTypeItem((object)ProjectQueryInfo.Indicator.Document, PSResourceManager.PSI.GetString("PROJ_CENTER_DOCUMENTS_TOOLTIP", Context.LanguageCulture));
			val10.ImageUrl = pwaImagePath + "PWADocuments.gif";
			array[5] = val10;
			LookupTypeInfo val11 = new LookupTypeInfo(text, (IEnumerable<LookupTypeItem>)array);
			val11.ShowImage = true;
			val11.ShowText = false;
			gs.RegisterPropLookupType(val11);
		}
		else
		{
			LookupTypeItem[] array2 = (LookupTypeItem[])(object)new LookupTypeItem[3];
			LookupTypeItem val12 = new LookupTypeItem((object)ProjectQueryInfo.Indicator.Issue, PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_ISSUES_TOOLTIP", Context.LanguageCulture));
			val12.ImageUrl = pwaImagePath + "PWAIssue.gif";
			array2[0] = val12;
			LookupTypeItem val13 = new LookupTypeItem((object)ProjectQueryInfo.Indicator.Risk, PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_RISKS_TOOLTIP", Context.LanguageCulture));
			val13.ImageUrl = pwaImagePath + "PWARisks.gif";
			array2[1] = val13;
			LookupTypeItem val14 = new LookupTypeItem((object)ProjectQueryInfo.Indicator.Document, PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_DOCUMENTS_TOOLTIP", Context.LanguageCulture));
			val14.ImageUrl = pwaImagePath + "PWADocuments.gif";
			array2[2] = val14;
			LookupTypeInfo val15 = new LookupTypeInfo(text, (IEnumerable<LookupTypeItem>)array2);
			val15.ShowImage = true;
			val15.ShowText = false;
			gs.RegisterPropLookupType(val15);
		}
	}

	private static void HandlePredecessorsColumn(IEnumerable<PWAViewReportField> fields)
	{
		fields.Apply(delegate(PWAViewReportField field)
		{
			if (field.FieldUID == ViewFieldUid.TaskPredecessors)
			{
				field.SQLName = "PREDS";
				field.IsCustomField = 0;
				field.ConvType = 25;
			}
		});
	}

	private static string GetResourceAssignmentPropTypeName(Guid projectUid)
	{
		return ProjectGridSerializerPopulator.GeneratePropertyTypeId(ConversionType.String, $"{projectUid}_assignableResources", null);
	}

	private void HandleTaskAssignmentColumn(GridSerializer gs, Guid projectUid, bool useCustomPropType)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (useCustomPropType)
		{
			gs.GridFieldMap["RES_NAMES"].PropertyTypeId = GetResourceAssignmentPropTypeName(projectUid);
		}
		gs.GridFieldMap["RES_NAMES"].CustomComparer = new ValueComparer(new PJLocalStringComparer(_context).Compare);
		gs.GridFieldMap["RES_NAMES"].SerializeDataValue = false;
		gs.GridFieldMap["RES_NAMES"].MultiValue = true;
	}

	private void AddAssignmentPropTypeInfo(GridSerializer gs, Guid projectUid, bool usePcsEngine, string sessionIdToken, CalcServiceProxy calcServiceProxy)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		IDictionary<Guid, string> assignableResourcesForProject = GetAssignableResourcesForProject(projectUid, usePcsEngine, sessionIdToken, calcServiceProxy);
		List<LookupTypeItem> list = ((IEnumerable<KeyValuePair<Guid, string>>)assignableResourcesForProject).Select((Func<KeyValuePair<Guid, string>, LookupTypeItem>)((KeyValuePair<Guid, string> entry) => new LookupTypeItem((object)entry.Key, entry.Value))).OrderBy((LookupTypeItem lui) => lui.LocalString, new PJLocalStringComparer(_context)).ToList();
		LookupTypeInfo val = new LookupTypeInfo(GetResourceAssignmentPropTypeName(projectUid), (IEnumerable<LookupTypeItem>)list);
		val.ShowImage = false;
		val.ShowText = true;
		val.LimitToList = true;
		LookupTypeInfo val2 = val;
		gs.RegisterPropLookupType(val2);
		gs.AdditionalParams["assignmentPropTypeName"] = GetResourceAssignmentPropTypeName(projectUid);
		IDictionary<Guid, ProjectTeam.TaskAssignmentInfo> dictionary;
		if (usePcsEngine)
		{
			dictionary = BuildAssignmentInfoFromPcs(sessionIdToken, calcServiceProxy);
		}
		else
		{
			using ProjectMain project = new ProjectMain(_context);
			dictionary = new ProjectTeam(project).GetAssignmentInfo(projectUid);
		}
		foreach (ProjectTeam.TaskAssignmentInfo value in dictionary.Values)
		{
			value.Assignments = value.Assignments.Where((KeyValuePair<Guid, Guid> kvp) => kvp.Value != WinConst.s_unassigned_guid).ToDictionary((KeyValuePair<Guid, Guid> kvp) => kvp.Key, (KeyValuePair<Guid, Guid> kvp) => kvp.Value);
		}
		gs.AdditionalParams["assignmentInfo"] = dictionary;
	}

	private IDictionary<Guid, ProjectTeam.TaskAssignmentInfo> BuildAssignmentInfoFromPcs(string sessionIdToken, CalcServiceProxy calcServiceProxy)
	{
		IDictionary<Guid, ProjectTeam.TaskAssignmentInfo> dictionary = new Dictionary<Guid, ProjectTeam.TaskAssignmentInfo>();
		IEnumerable<TaskAssignmentInfo> assignmentInfo = calcServiceProxy.GetAssignmentInfo(sessionIdToken);
		if (assignmentInfo != null)
		{
			foreach (TaskAssignmentInfo item in assignmentInfo)
			{
				ProjectTeam.TaskAssignmentInfo taskAssignmentInfo = new ProjectTeam.TaskAssignmentInfo();
				taskAssignmentInfo.AnyActuals = item.anyActuals;
				taskAssignmentInfo.Assignments = new Dictionary<Guid, Guid>();
				if (item.assnUids != null && item.assnUids != null)
				{
					IEnumerator<Guid> enumerator2 = item.assnUids.GetEnumerator();
					IEnumerator<Guid> enumerator3 = item.resUids.GetEnumerator();
					bool flag = enumerator2.MoveNext();
					bool flag2 = enumerator3.MoveNext();
					while (flag && flag2)
					{
						taskAssignmentInfo.Assignments.Add(enumerator2.Current, enumerator3.Current);
						flag = enumerator2.MoveNext();
						flag2 = enumerator3.MoveNext();
					}
				}
				dictionary.Add(item.taskUid, taskAssignmentInfo);
			}
		}
		return dictionary;
	}

	private IDictionary<Guid, string> GetAssignableResourcesForProject(Guid projectUid, bool usePcsEngine, string sessionIdToken, CalcServiceProxy calcServiceProxy)
	{
		DataTable dataTable;
		if (usePcsEngine)
		{
			GetProjectDataInfo getProjectDataInfo = new GetProjectDataInfo();
			GetProjectTableDataInfo item = new GetProjectTableDataInfo(new uint[2] { 205521624u, 205520897u }, EntityType.Resource, null, setView: false);
			getProjectDataInfo.data.Add(item);
			ProjectData projectData = calcServiceProxy.ReadProjectData(sessionIdToken, getProjectDataInfo);
			ProjectTableData projData = projectData.data.Single((ProjectTableData x) => x.tableType == PCSTableType.ResourceTable);
			dataTable = GenerateDataTableForProjectData(EntityType.Resource, projData);
			ExtractProjectData(projData, EntityType.Resource, dataTable);
		}
		else
		{
			DataSet allAssignableResourcesOnProject = _context.Dal.Operational.Resource.GetAllAssignableResourcesOnProject(Context.EncodedClaims, Context.ResId, projectUid);
			dataTable = allAssignableResourcesOnProject.Tables[0];
		}
		return (from row in dataTable.Rows.OfType<DataRow>()
			where row.Field<Guid>("RES_UID") != WinConst.s_unassigned_guid
			select row).ToDictionary((DataRow row) => row.Field<Guid>("RES_UID"), (DataRow row) => row.Field<string>("RES_NAME"));
	}

	public Guid[] GetProjectHeirarchy(Guid projectUid, int outlineLev)
	{
		List<Guid> list = new List<Guid>();
		IDictionary<Guid, object> dictionary = PSDBUtility.SetFromEnumerable(new Security(_context).GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter, null));
		if (dictionary.ContainsKey(projectUid))
		{
			try
			{
				DataTable dataTable = _context.Dal.Operational.Project.GetHierarchyOutline(projectUid, -1).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					TaskTableQueryInfo.CorrectTaskOutlineLevelsForMasterProjects(dataTable, "PARENT_PROJ_UID", "CHILD_PROJ_UID", "TASK_OUTLINE_LEVEL", null);
					foreach (DataRow row in dataTable.Rows)
					{
						if ((outlineLev == -1 || (int)row["TASK_OUTLINE_LEVEL"] <= outlineLev) && dictionary.ContainsKey((Guid)row["CHILD_PROJ_UID"]))
						{
							list.Add((Guid)row["CHILD_PROJ_UID"]);
						}
					}
				}
			}
			catch (Exception ex)
			{
				_context.Error.AddGeneralErrorTag(1819948154u, ULSCat.msoulscat_PS_ProjectOperations, "GetProjectHeirarchy", PSErrorID.ProjectOperationException, ex);
			}
		}
		return list.ToArray();
	}
}
