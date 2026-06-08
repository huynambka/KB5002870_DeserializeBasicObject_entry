using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal abstract class AnalysisViewQueryInfo : Project.ProjectQueryInfo
{
	private static readonly IDictionary<ImportantColumn, string> _importantColumnMap = new Dictionary<ImportantColumn, string>
	{
		{
			ImportantColumn.OutlineText,
			"PROJ_NAME"
		},
		{
			ImportantColumn.Key,
			"PROJ_UID"
		}
	};

	private static readonly IList<FieldDataElement> _requiredProjectSummaryFields = new List<FieldDataElement>
	{
		new FieldDataElement("ProjectSummaries", "PROJ_UID")
		{
			ConversionType = ConversionType.Guid
		},
		new FieldDataElement("ProjectSummaries", "PROJ_TYPE")
		{
			ConversionType = ConversionType.ProjectType
		},
		new FieldDataElement("ProjectSummaries", "PROJ_OPT_CURRENCY_CODE")
		{
			ConversionType = ConversionType.String
		},
		new FieldDataElement("ProjectSummaries", "PROJ_OPT_MINUTES_PER_DAY")
		{
			ConversionType = ConversionType.Long,
			SendData = false
		},
		new FieldDataElement("ProjectSummaries", "PROJ_OPT_MINUTES_PER_WEEK")
		{
			ConversionType = ConversionType.Long,
			SendData = false
		},
		new FieldDataElement("ProjectSummaries", "PROJ_OPT_DAYS_PER_MONTH")
		{
			ConversionType = ConversionType.Long,
			SendData = false
		}
	};

	private static readonly AnalysisViewQueryInfoMissingFields _missingFields = new AnalysisViewQueryInfoMissingFields();

	protected HashSet<Guid> deletedProjects;

	private string _serverCurrency;

	public override string Name => FilterDal.ProjectSummariesViewQuery.ViewName;

	public override string CustomFieldTableName => FilterDal.ProjectSummaryCustomFieldsViewQuery.ViewName;

	public override bool ShouldDoPostSliceCustomFieldsQuery => false;

	public override string SQLName => "MSP_PROJECTS";

	protected override FilterDal.JoinClause[] Joins => new FilterDal.JoinClause[1]
	{
		new FilterDal.JoinClause(FilterDal.JoinType.Inner, FilterDal.SqlObjectReference.GetInstance(base.Store, FilterDal.ProjectSummariesViewQuery.ViewName, base.Context.Dal), "PROJ_UID", FilterDal.SqlObjectReference.GetInstance(base.Store, FilterDal.ProjectSummaryCustomFieldsViewQuery.ViewName, base.Context.Dal))
	};

	protected override Dictionary<string, string> TableNamesMap
	{
		get
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(FilterDal.ProjectSummaryCustomFieldsViewQuery.ViewName, "MSP_PROJECT_SUMMARY_CUSTOM_FIELDS_VIEW");
			return dictionary;
		}
	}

	public override string KeysTableName => FilterDal.ProjectSummaryKeysQuery.ViewName;

	protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[3]
	{
		FilterDal.ProjectSummariesViewQuery.CreateInstance(base.Store, base.Context.Dal),
		FilterDal.ProjectSummaryCustomFieldsViewQuery.CreateInstance(base.Store, base.Context.Dal),
		FilterDal.ProjectSummaryKeysQuery.CreateInstance(base.Store, base.Context.Dal)
	};

	protected override IEnumerable<Guid> FilterObjects => base.ProjectUids;

	public override IDictionary<ImportantColumn, string> ImportantColumnNames => _importantColumnMap;

	public override IList<FieldDataElement> RequiredFields => _requiredProjectSummaryFields;

	public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

	protected override Guid? FilterCategoryPermission => null;

	public override bool GanttEnabled => false;

	protected virtual FieldOrderCollection GroupOrder => null;

	public override bool HierarchyEnabled => false;

	public override bool LinksEnabled => false;

	public string ServerCurrency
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

	protected override IEnumerable<Entity> Entities => new Entity[2]
	{
		EntityCollection.Entities.TaskEntity,
		EntityCollection.Entities.ProjectEntity
	};

	protected override IEnumerable<string> TableNames => new string[2] { "MSP_TASKS", "MSP_TASK_BASELINES" };

	public AnalysisViewQueryInfo(IPlatformContext context, IEnumerable<Guid> projectUids, Filter filter, TimeSpan utcOffset)
		: base(projectUids, context, DataStoreEnum.PublishedStore, null, filter, Guid.Empty, utcOffset)
	{
	}

	protected override DataSet InstantiateDataSet()
	{
		return new ProjectCenterDataSet();
	}

	protected virtual void AdjustSortColumns(GridSerializer serializer, ViewPropertyGroup persistedProperties)
	{
		if (serializer.SortedColumns == null || ((List<FieldOrder>)(object)serializer.SortedColumns).Count == 0 || ((IEnumerable<FieldOrder>)serializer.SortedColumns).Any((FieldOrder sortedColumn) => !serializer.GridColumns.Any((GridColumn gridColumn) => ((BaseGridColumn)gridColumn).ColumnKey == sortedColumn.FieldKey)))
		{
			serializer.SortedColumns = DefaultSort;
		}
		if (persistedProperties != null)
		{
			persistedProperties.SortBy = ((List<FieldOrder>)(object)serializer.SortedColumns)[0].FieldKey;
			persistedProperties.SortByOrder = (((List<FieldOrder>)(object)serializer.SortedColumns)[0].IsDescending ? 1 : 0);
		}
	}

	protected virtual Guid GetGanttSchemeUid(ViewManager viewManager)
	{
		return viewManager.GanttSchemeUID;
	}

	public override TextConverter GetTextConvForProject(Guid projectUid)
	{
		if (deletedProjects == null || !deletedProjects.Contains(projectUid))
		{
			return base.GetTextConvForProject(projectUid);
		}
		return base.GetTextConvForProject(Guid.Empty);
	}

	protected virtual IEnumerable<GridColumn> InitializeGridColumns(IEnumerable<PWAViewReportField> viewFields)
	{
		return SerializerHelpers.GetGridColumns(this, viewFields);
	}

	public virtual GridSerializer InitializeGridSerializer(FieldOrderCollection sortOrder, ViewManager viewManager, ViewPropertyGroup viewProperties)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if ((sortOrder == null || ((List<FieldOrder>)(object)sortOrder).Count == 0) && viewProperties != null && !string.IsNullOrEmpty(viewProperties.SortBy))
		{
			sortOrder = new FieldOrderCollection((IEnumerable<string>)new string[1] { viewProperties.SortBy }, (IEnumerable<bool>)new bool[1] { viewProperties.SortByOrder > 0 });
		}
		FieldOrderCollection val = GroupOrder;
		if (val == null)
		{
			val = new FieldOrderCollection();
		}
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.SortColumnNames = ((IEnumerable<FieldOrder>)sortOrder).Select((FieldOrder item) => item.FieldKey).ToArray();
		jsGridSerializerArguments.SortColumnOrders = ((IEnumerable<FieldOrder>)sortOrder).Select((FieldOrder item) => item.IsDescending).ToArray();
		jsGridSerializerArguments.GroupColumnNames = ((IEnumerable<FieldOrder>)val).Select((FieldOrder item) => item.FieldKey).ToArray();
		jsGridSerializerArguments.GroupColumnOrders = ((IEnumerable<FieldOrder>)val).Select((FieldOrder item) => item.IsDescending).ToArray();
		jsGridSerializerArguments.GanttSchemeUid = GetGanttSchemeUid(viewManager);
		jsGridSerializerArguments.GroupSchemeUid = Microsoft.Office.Project.Server.Library.Admin.GenericGroupSchemeUid;
		jsGridSerializerArguments.SerializeStyles = true;
		jsGridSerializerArguments.SerializeUnfilteredHierarchy = false;
		jsGridSerializerArguments.SerializeLookupTableInfo = false;
		jsGridSerializerArguments.ShowTimeWithDates = false;
		jsGridSerializerArguments.RowFilterXml = null;
		JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(this, viewProperties, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = InitializeGridColumns(viewManager.Fields);
		AdjustSortColumns(serializer, viewProperties);
		return serializer;
	}

	public override CustomFieldDataSet LoadLocalCustomFieldDefinitions()
	{
		return null;
	}

	public override DataSet Query()
	{
		DataSet dataSet = base.Query();
		base.ProjectTable = dataSet.Tables[Name];
		ProjectMain.ConvertCosts((ProjectCenterDataSet)dataSet, toInternal: false, convertCustomFields: true, base.Context, ViewType);
		return dataSet;
	}
}
