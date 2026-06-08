using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ResourcePlanQueryInfo : FilterDalQueryInfo
{
	private Guid ProjUid;

	private Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits ScaleUnits;

	private DateTime DateRangeFrom;

	private DateTime DateRangeTo;

	private RscConst.RateScale DateRangeUnits;

	private ResourcePlanDataSet ds;

	private TextConverter textConv;

	private static Dictionary<string, string> _tableNamesMap = new Dictionary<string, string>
	{
		{
			"PlanResources",
			FilterDal.ResourcePlanResourceViewQuery.ViewName
		},
		{
			"PlanAssignmentCustomFields",
			FilterDal.ResourcePlanAssignmentCustomFieldsViewQuery.ViewName
		}
	};

	private FieldDataElement[] reqFields = new FieldDataElement[7]
	{
		new FieldDataElement("PlanResources", "PROJ_UID", sendLocalized: false, ConversionType.Guid),
		new FieldDataElement("PlanResources", "ASSN_UID", sendLocalized: false, ConversionType.Guid),
		new FieldDataElement("PlanResources", "RES_UID", sendLocalized: false, ConversionType.Guid),
		new FieldDataElement("PlanResources", "RES_NAME", sendLocalized: false, ConversionType.String)
		{
			EditMode = (EditMode)0
		},
		new FieldDataElement("PlanResources", "ASSN_START_DATE", sendLocalized: false, ConversionType.StartDate)
		{
			EditMode = (EditMode)0
		},
		new FieldDataElement("PlanResources", "ASSN_FINISH_DATE", sendLocalized: false, ConversionType.StartDate)
		{
			EditMode = (EditMode)0
		},
		new FieldDataElement("PlanResources", "ASSN_WORK", sendLocalized: false, ConversionType.Work)
		{
			EditMode = (EditMode)0
		}
	};

	private static FilterDalQueryInfoMissingFields _missingFields = new FilterDalQueryInfoMissingFields(new string[0]);

	private static readonly IDictionary<ImportantColumn, string> importantColumnMap = new Dictionary<ImportantColumn, string>
	{
		{
			ImportantColumn.OutlineText,
			"RES_NAME"
		},
		{
			ImportantColumn.Key,
			"ASSN_UID"
		}
	};

	private List<PivotedGridColumn> timephasedColumns;

	public override string Name => FilterDal.ResourcePlanResourceViewQuery.ViewName;

	public override bool GanttEnabled => false;

	public override bool HierarchyEnabled => false;

	public override bool LinksEnabled => false;

	public override bool EditingEnabled => true;

	public override bool CustomFieldEditingEnabled => true;

	public override bool ShowGraphicalIndicators => false;

	public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "RES_NAME" });

	public override bool UseSecondaryCustomFieldUid => true;

	public override string CustomFieldTableName => FilterDal.ResourcePlanAssignmentCustomFieldsViewQuery.ViewName;

	public TextConverter TextConv
	{
		get
		{
			if (textConv == null)
			{
				textConv = MakeTextConverter(base.Context, ProjUid, ScaleUnits);
			}
			return textConv;
		}
	}

	protected override FilterDal.JoinClause[] Joins => null;

	protected override Dictionary<string, string> TableNamesMap => _tableNamesMap;

	protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[2]
	{
		FilterDal.ResourcePlanResourceViewQuery.CreateInstance(DataStoreEnum.PublishedStore, base.Context.Dal),
		FilterDal.ResourcePlanAssignmentCustomFieldsViewQuery.CreateInstance(DataStoreEnum.PublishedStore, base.Context.Dal)
	};

	public override string SQLName => "MSP_RESOURCE_PLAN_ASSIGNMENTS";

	protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.RESPLAN;

	public override IList<FieldDataElement> RequiredFields => reqFields.ToList();

	public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

	public override IDictionary<ImportantColumn, string> ImportantColumnNames => importantColumnMap;

	protected override Guid? FilterCategoryPermission => null;

	protected override IEnumerable<Guid> FilterObjects => new Guid[1] { ProjUid };

	public override IEnumerable<Guid> ProjectTableQueryUids => new Guid[1] { ProjUid };

	public IEnumerable<PivotedGridColumn> TimephasedColumns
	{
		get
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Expected O, but got Unknown
			if (timephasedColumns == null)
			{
				int num = ds.PlanResources.Columns.Count - ds.Dates.Rows.Count;
				int index = 0;
				timephasedColumns = new List<PivotedGridColumn>(ds.Dates.Rows.Count);
				for (int i = num; i < ds.PlanResources.Columns.Count; i++)
				{
					DataColumn dataColumn = ds.PlanResources.Columns[i];
					if (!ds.Dates[index].IntervalName.Equals(dataColumn.ColumnName))
					{
						index = FindIntervalRowIndex(dataColumn.ToString());
					}
					string name = TextConv.Date.ToString(ds.Dates[index].StartDate, DateFormatType.ShortDate);
					List<PivotedGridColumn> list = timephasedColumns;
					PivotedGridColumn val = new PivotedGridColumn();
					((BaseGridColumn)val).ColumnKey = "T_" + dataColumn.ColumnName;
					((BaseGridColumn)val).Name = name;
					((BaseGridColumn)val).FieldKeys = new string[1] { dataColumn.ColumnName };
					((BaseGridColumn)val).Width = 80;
					list.Add(val);
				}
			}
			return timephasedColumns;
		}
	}

	public ResourcePlanQueryInfo(IPlatformContext context, Filter filter, Guid projUid, Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits scaleUnits, DateTime dateRangeFrom, DateTime dateRangeTo, RscConst.RateScale dateRangeUnits)
		: base(context, filter)
	{
		ProjUid = projUid;
		DateRangeFrom = dateRangeFrom;
		DateRangeTo = dateRangeTo;
		ScaleUnits = scaleUnits;
		DateRangeUnits = dateRangeUnits;
	}

	public override CustomFieldDataSet LoadLocalCustomFieldDefinitions()
	{
		return new CustomFieldDataSet();
	}

	public static TextConverter MakeTextConverter(IPlatformContext Context, Guid ProjUid, Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits scaleUnits)
	{
		TextConverter textConverter = new TextConverter(Context);
		Project project = new Project(Context);
		using (ProjectDataSet projectDataSet = project.ReadProjectEntities(ProjUid, 1, DataStoreEnum.WorkingStore))
		{
			if (projectDataSet.Project.Count > 0)
			{
				ProjectDataSet.ProjectRow projectRow = projectDataSet.Project[0];
				if (!projectRow.IsPROJ_OPT_MINUTES_PER_DAYNull() && TextConverter.IsMinutesPerDayValid(projectRow.PROJ_OPT_MINUTES_PER_DAY))
				{
					textConverter.MinutesPerDay = projectRow.PROJ_OPT_MINUTES_PER_DAY;
				}
				if (!projectRow.IsPROJ_OPT_MINUTES_PER_WEEKNull() && TextConverter.IsMinutesPerWeekValid(projectRow.PROJ_OPT_MINUTES_PER_WEEK))
				{
					textConverter.MinutesPerWeek = projectRow.PROJ_OPT_MINUTES_PER_WEEK;
				}
				if (!projectRow.IsPROJ_OPT_DAYS_PER_MONTHNull() && TextConverter.IsDaysPerMonthValid(projectRow.PROJ_OPT_DAYS_PER_MONTH))
				{
					textConverter.DaysPerMonth = projectRow.PROJ_OPT_DAYS_PER_MONTH;
				}
			}
		}
		textConverter.Duration.DefaultFormat = ((scaleUnits == Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits.Hours) ? DurationFormatType.Hours : DurationFormatType.Days);
		textConverter.Work.DefaultFormat = ((scaleUnits == Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits.Days) ? WorkFormatType.Days : WorkFormatType.Hours);
		textConverter.SetCurrency(project.GetProjectCurrency(ProjUid));
		textConverter.Cost.MultiplierEnabled = false;
		return textConverter;
	}

	public override TextConverter GetTextConvForRecord(DataRow row)
	{
		return TextConv;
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
		return new CustomFieldUtility(base.Context, base.Store).LoadCustomFieldDefinitionsForProjects(new Guid[1] { ProjUid }, mdPropUids);
	}

	protected override DataSet InstantiateDataSet()
	{
		ResourcePlanDataSet resourcePlanDataSet = new ResourcePlanDataSet();
		resourcePlanDataSet.PlanResources.ASSN_UIDColumn.ExtendedProperties.Add("Keep", true);
		resourcePlanDataSet.PlanResources.RES_UIDColumn.ExtendedProperties.Add("Keep", true);
		resourcePlanDataSet.Utilization.ExtendedProperties.Add("Keep", true);
		foreach (DataColumn column in resourcePlanDataSet.Utilization.Columns)
		{
			column.ExtendedProperties.Add("Keep", true);
		}
		resourcePlanDataSet.Dates.ExtendedProperties.Add("Keep", true);
		foreach (DataColumn column2 in resourcePlanDataSet.Dates.Columns)
		{
			column2.ExtendedProperties.Add("Keep", true);
		}
		new Resource(base.Context).AddFakeResourceColumns(resourcePlanDataSet.PlanResources, base.Filter);
		return resourcePlanDataSet;
	}

	public void GetUtilizationData(out int utilization, out DateTime? utilizationDate, out string serializedUtilizationDate)
	{
		utilization = -1;
		serializedUtilizationDate = string.Empty;
		utilizationDate = null;
		if (ds != null && ds.Utilization.Rows.Count >= 1)
		{
			ResourcePlanDataSet.UtilizationRow utilizationRow = ds.Utilization[0];
			utilization = utilizationRow.RESPLAN_UTILIZATION_TYPE;
			if (!utilizationRow.IsRESPLAN_UTILIZATION_DATENull())
			{
				utilizationDate = utilizationRow.RESPLAN_UTILIZATION_DATE;
				serializedUtilizationDate = JsonUtility.SerializeDateTime(utilizationRow.RESPLAN_UTILIZATION_DATE);
			}
		}
	}

	public override DataSet Query()
	{
		ds = (ResourcePlanDataSet)base.Query();
		SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(base.Context, DataStoreEnum.WorkingStore, clearErrors: false);
		svrDataEditSRA.AddTimephasedDataToResourcePlansDS(ProjUid, ds, DateRangeFrom, DateRangeTo, (short)DateRangeUnits, ScaleUnits == Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits.FTEs);
		if (ds.Utilization.Rows.Count < 1)
		{
			ResourcePlanDataSet.UtilizationRow utilizationRow = ds.Utilization.NewUtilizationRow();
			utilizationRow.PROJ_UID = ProjUid;
			utilizationRow.RESPLAN_UTILIZATION_TYPE = 0;
			ds.Utilization.Rows.Add(utilizationRow);
		}
		MakeReadOnlyCustomFields();
		return ds;
	}

	private int FindIntervalRowIndex(string IntervalName)
	{
		for (int i = 0; i < ds.Dates.Rows.Count; i++)
		{
			if (ds.Dates[i].IntervalName.Equals(IntervalName))
			{
				return i;
			}
		}
		return -1;
	}

	protected override IEnumerable<FieldDataElement> BuildFields()
	{
		IEnumerable<FieldDataElement> first = base.BuildFields();
		IList<FieldDataElement> list = new List<FieldDataElement>(ds.Dates.Rows.Count);
		int num = ds.PlanResources.Columns.Count - ds.Dates.Rows.Count;
		for (int i = num; i < ds.PlanResources.Columns.Count; i++)
		{
			DataColumn dataColumn = ds.PlanResources.Columns[i];
			list.Add(new FieldDataElement(Name, dataColumn.ColumnName, sendLocalized: true, (ScaleUnits == Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits.FTEs) ? ConversionType.Number : ConversionType.Duration, sendData: false));
		}
		return first.Concat(list);
	}

	private void MakeReadOnlyCustomFields()
	{
		if (Fields.Sum((FieldDataElement f) => f.IsCustomField ? 1 : 0) <= 0)
		{
			return;
		}
		CustomFields customFields = new CustomFields(base.Context);
		CustomFieldDataSet customFieldDataSet = customFields.ReadCustomFields(string.Empty, autoCheckOut: false);
		foreach (FieldDataElement field in Fields)
		{
			if (field.IsCustomField)
			{
				if (Guid.TryParse(field.FieldName, out var result) && customFieldDataSet.CustomFields.FindByMD_PROP_UID(result) == null)
				{
					field.EditMode = (EditMode)0;
				}
			}
			else if (field.FieldName != "ASSN_BOOKING_TYPE" && !field.FieldName.StartsWith("Interval"))
			{
				field.EditMode = (EditMode)0;
			}
		}
	}
}
