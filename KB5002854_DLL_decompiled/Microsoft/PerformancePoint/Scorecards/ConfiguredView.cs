using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ConfiguredView : SecondClassElement
{
	private ToolbarOptions toolbarOptions = new ToolbarOptions();

	private RepositoryLocation dataSourceLocation = RepositoryLocation.Empty();

	private bool allowAnnotations = true;

	private bool allowShowDetails = true;

	private bool alwaysShowAnnotationCellFlags;

	private bool enableTextwrap;

	private bool allowDynamicRowMemberExpansion = true;

	private bool allowDynamicColumnMemberExpansion = true;

	private bool allowRowDrill = true;

	private bool allowColumnDrill = true;

	private bool expandToFitWidth;

	private bool allowStatusFilter = true;

	private bool allowFilter = true;

	private bool allowSort = true;

	private bool hideScorecard;

	private bool showStatusFiltersByDefault;

	private GridViewDefinition gridViewDefinition = new GridViewDefinition();

	private StatusFilterCollection statusFilters = new StatusFilterCollection();

	private ScorecardEmptyRowsFilterMode emptyRowsFilterMode;

	[XmlAttribute]
	public virtual bool AllowStatusFilter
	{
		get
		{
			return allowStatusFilter;
		}
		set
		{
			allowStatusFilter = value;
		}
	}

	[XmlAttribute]
	public virtual bool AllowFilter
	{
		get
		{
			return allowFilter;
		}
		set
		{
			allowFilter = value;
		}
	}

	[XmlAttribute]
	public virtual bool AllowSort
	{
		get
		{
			return allowSort;
		}
		set
		{
			allowSort = value;
		}
	}

	[XmlElement]
	public StatusFilterCollection StatusFilters
	{
		get
		{
			return statusFilters;
		}
		set
		{
			statusFilters = value;
		}
	}

	[XmlElement]
	public ToolbarOptions ToolbarOptions
	{
		get
		{
			return toolbarOptions;
		}
		set
		{
			toolbarOptions = value;
		}
	}

	[XmlElement]
	public virtual RepositoryLocation DataSourceLocation
	{
		get
		{
			return dataSourceLocation;
		}
		set
		{
			dataSourceLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlAttribute]
	public virtual bool AllowAnnotations
	{
		get
		{
			return allowAnnotations;
		}
		set
		{
			allowAnnotations = value;
		}
	}

	[XmlAttribute]
	public virtual ScorecardEmptyRowsFilterMode EmptyRowsFilterMode
	{
		get
		{
			return emptyRowsFilterMode;
		}
		set
		{
			emptyRowsFilterMode = value;
		}
	}

	[XmlAttribute]
	public virtual bool AllowShowDetails
	{
		get
		{
			return allowShowDetails;
		}
		set
		{
			allowShowDetails = value;
		}
	}

	[XmlAttribute]
	public virtual bool EnableTextwrap
	{
		get
		{
			return enableTextwrap;
		}
		set
		{
			enableTextwrap = value;
		}
	}

	[XmlAttribute]
	public virtual bool AllowDynamicRowMemberExpansion
	{
		get
		{
			return allowDynamicRowMemberExpansion;
		}
		set
		{
			allowDynamicRowMemberExpansion = value;
			if (!allowDynamicRowMemberExpansion)
			{
				AssignExpandedPropertyToHeader(GridViewDefinition.RootRowHeader);
			}
		}
	}

	[XmlAttribute]
	public virtual bool AllowDynamicColumnMemberExpansion
	{
		get
		{
			return allowDynamicColumnMemberExpansion;
		}
		set
		{
			allowDynamicColumnMemberExpansion = value;
			if (!allowDynamicColumnMemberExpansion)
			{
				AssignExpandedPropertyToHeader(GridViewDefinition.RootColumnHeader);
			}
		}
	}

	[XmlAttribute]
	public virtual bool AllowRowDrill
	{
		get
		{
			return allowRowDrill;
		}
		set
		{
			allowRowDrill = value;
		}
	}

	[XmlAttribute]
	public virtual bool AllowColumnDrill
	{
		get
		{
			return allowColumnDrill;
		}
		set
		{
			allowColumnDrill = value;
		}
	}

	[XmlAttribute]
	public bool AlwaysShowAnnotationCellFlags
	{
		get
		{
			return alwaysShowAnnotationCellFlags;
		}
		set
		{
			alwaysShowAnnotationCellFlags = value;
		}
	}

	[XmlAttribute]
	public virtual bool ExpandToFitWidth
	{
		get
		{
			return expandToFitWidth;
		}
		set
		{
			expandToFitWidth = value;
		}
	}

	[XmlAttribute]
	public virtual bool HideScorecard
	{
		get
		{
			return hideScorecard;
		}
		set
		{
			hideScorecard = value;
		}
	}

	[XmlAttribute]
	public virtual bool ShowStatusFiltersByDefault
	{
		get
		{
			return showStatusFiltersByDefault;
		}
		set
		{
			showStatusFiltersByDefault = value;
		}
	}

	[XmlElement]
	public GridViewDefinition GridViewDefinition
	{
		get
		{
			return gridViewDefinition;
		}
		set
		{
			gridViewDefinition = value;
		}
	}

	public void AssignExpandedPropertyToHeader(GridHeaderItem header)
	{
		if ((header.HeaderType == ScorecardNodeTypes.Member || header.HeaderType == ScorecardNodeTypes.NamedSet) && header.IsConsideredLeafHeader())
		{
			header.IsCollapsed = false;
		}
		if (header.IsLeaf)
		{
			return;
		}
		foreach (GridHeaderItem child in header.Children)
		{
			AssignExpandedPropertyToHeader(child);
		}
	}

	public List<RepositoryLocation> GetKpiLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		List<GridHeaderItem> list2 = GridHeaderUtils.FilterHeadersByType(gridViewDefinition.RootRowHeader.GetAllHeadersInTree(), ScorecardNodeTypes.Kpi);
		foreach (GridHeaderItem item in list2)
		{
			if (!list.Contains(item.LinkedKpiLocation) && !RepositoryLocation.IsNullOrEmpty(item.LinkedKpiLocation))
			{
				list.Add(item.LinkedKpiLocation);
			}
		}
		List<GridHeaderItem> list3 = GridHeaderUtils.FilterHeadersByType(gridViewDefinition.RootColumnHeader.GetAllHeadersInTree(), ScorecardNodeTypes.Kpi);
		foreach (GridHeaderItem item2 in list3)
		{
			if (!list.Contains(item2.LinkedKpiLocation) && !RepositoryLocation.IsNullOrEmpty(item2.LinkedKpiLocation))
			{
				list.Add(item2.LinkedKpiLocation);
			}
		}
		return list;
	}

	public List<RepositoryLocation> GetIndicatorLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		List<GridHeaderItem> allHeadersInTree = gridViewDefinition.RootRowHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			if (item.HeaderType == ScorecardNodeTypes.Aggregate && !RepositoryLocation.IsNullOrEmpty(item.TrendIndicatorLocation) && !list.Contains(item.TrendIndicatorLocation))
			{
				list.Add(item.TrendIndicatorLocation);
			}
			if (!RepositoryLocation.IsNullOrEmpty(item.OverrideIndicatorLocation) && !list.Contains(item.OverrideIndicatorLocation))
			{
				list.Add(item.OverrideIndicatorLocation);
			}
		}
		allHeadersInTree = gridViewDefinition.RootColumnHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item2 in allHeadersInTree)
		{
			if (item2.HeaderType == ScorecardNodeTypes.Aggregate && !RepositoryLocation.IsNullOrEmpty(item2.TrendIndicatorLocation) && !list.Contains(item2.TrendIndicatorLocation))
			{
				list.Add(item2.TrendIndicatorLocation);
			}
			if (!RepositoryLocation.IsNullOrEmpty(item2.OverrideIndicatorLocation) && !list.Contains(item2.OverrideIndicatorLocation))
			{
				list.Add(item2.OverrideIndicatorLocation);
			}
		}
		if (gridViewDefinition != null && !RepositoryLocation.IsNullOrEmpty(gridViewDefinition.DefaultRollupIndicatorLocation) && !list.Contains(gridViewDefinition.DefaultRollupIndicatorLocation))
		{
			list.Add(gridViewDefinition.DefaultRollupIndicatorLocation);
		}
		return list;
	}

	private VersionInfoCollection GetDependencyVersions(IGlobalCache localCache)
	{
		VersionInfoCollection versionInfoCollection = new VersionInfoCollection();
		KpiCollection kpiCollection = new KpiCollection();
		foreach (RepositoryLocation kpiLocation in GetKpiLocations())
		{
			Kpi kpi = localCache.GetKpi(kpiLocation);
			if (kpi != null)
			{
				kpiCollection.Add(kpi);
			}
		}
		foreach (Kpi item in kpiCollection)
		{
			VersionInfo versionInfo = new VersionInfo();
			versionInfo.Location = item.Location;
			versionInfo.Version = item.Version.Clone() as ElementVersion;
			versionInfo.VersionType = VersionType.Kpi;
			if (!versionInfoCollection.Contains(versionInfo))
			{
				versionInfoCollection.Add(versionInfo);
			}
			foreach (KpiMeasure actual in item.Actuals)
			{
				if (RepositoryLocation.IsNullOrEmpty(actual.DataSourceLocation))
				{
					continue;
				}
				DataSource dataSource = localCache.GetDataSource(actual.DataSourceLocation);
				versionInfo = new VersionInfo();
				versionInfo.VersionType = VersionType.DataSource;
				if (dataSource != null)
				{
					versionInfo.Location = dataSource.Location;
					versionInfo.Version = dataSource.Version.Clone() as ElementVersion;
					if (!versionInfoCollection.Contains(versionInfo))
					{
						versionInfoCollection.Add(versionInfo);
					}
				}
			}
			foreach (Target target in item.Targets)
			{
				if (!RepositoryLocation.IsNullOrEmpty(target.DataSourceLocation))
				{
					DataSource dataSource2 = localCache.GetDataSource(target.DataSourceLocation);
					versionInfo = new VersionInfo();
					if (dataSource2 != null)
					{
						versionInfo.Location = dataSource2.Location;
						versionInfo.Version = dataSource2.Version.Clone() as ElementVersion;
						versionInfo.VersionType = VersionType.DataSource;
						if (!versionInfoCollection.Contains(versionInfo))
						{
							versionInfoCollection.Add(versionInfo);
						}
					}
				}
				if (RepositoryLocation.IsNullOrEmpty(target.IndicatorLocation))
				{
					continue;
				}
				versionInfo = new VersionInfo();
				Indicator indicator = localCache.GetIndicator(target.IndicatorLocation);
				if (indicator != null)
				{
					versionInfo.Location = indicator.Location;
					versionInfo.Version = indicator.Version.Clone() as ElementVersion;
					versionInfo.VersionType = VersionType.Indicator;
					if (!versionInfoCollection.Contains(versionInfo))
					{
						versionInfoCollection.Add(versionInfo);
					}
				}
			}
		}
		return versionInfoCollection;
	}

	public string GetDependencyVersionIdentifier(IGlobalCache localCache)
	{
		StringBuilder stringBuilder = new StringBuilder();
		VersionInfoCollection dependencyVersions = GetDependencyVersions(localCache);
		foreach (VersionInfo item in dependencyVersions)
		{
			switch (item.VersionType)
			{
			case VersionType.DataSource:
				stringBuilder.Append("DS");
				break;
			case VersionType.Indicator:
				stringBuilder.Append("I");
				break;
			case VersionType.Kpi:
				stringBuilder.Append("K");
				break;
			default:
				stringBuilder.Append("FCO");
				break;
			}
			stringBuilder.Append("_");
			stringBuilder.Append(item.Version);
		}
		return stringBuilder.ToString();
	}

	public static ConfiguredView CreateDefaultConfiguredView()
	{
		ConfiguredView configuredView = new ConfiguredView();
		configuredView.Guid = Guid.NewGuid();
		configuredView.Name.Text = Helper.GetString("ConfiguredView_DefaultView", Helper.GetCurrentUICulture());
		return configuredView;
	}

	public override object Clone()
	{
		ConfiguredView configuredView = new ConfiguredView();
		configuredView.CopyFrom(this);
		configuredView.toolbarOptions = (ToolbarOptions)toolbarOptions.Clone();
		configuredView.statusFilters = (StatusFilterCollection)statusFilters.Clone();
		configuredView.dataSourceLocation = dataSourceLocation;
		configuredView.allowAnnotations = allowAnnotations;
		configuredView.allowShowDetails = allowShowDetails;
		configuredView.alwaysShowAnnotationCellFlags = alwaysShowAnnotationCellFlags;
		configuredView.enableTextwrap = enableTextwrap;
		configuredView.expandToFitWidth = expandToFitWidth;
		configuredView.hideScorecard = hideScorecard;
		configuredView.showStatusFiltersByDefault = showStatusFiltersByDefault;
		configuredView.allowDynamicRowMemberExpansion = allowDynamicRowMemberExpansion;
		configuredView.allowDynamicColumnMemberExpansion = allowDynamicColumnMemberExpansion;
		configuredView.allowRowDrill = allowRowDrill;
		configuredView.allowColumnDrill = allowColumnDrill;
		configuredView.GridViewDefinition = (GridViewDefinition)gridViewDefinition.Clone();
		configuredView.emptyRowsFilterMode = emptyRowsFilterMode;
		configuredView.allowSort = allowSort;
		configuredView.allowStatusFilter = allowStatusFilter;
		configuredView.allowFilter = allowFilter;
		return configuredView;
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ConfiguredView configuredView))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(configuredView);
		if (!configuredView.dataSourceLocation.Equals(dataSourceLocation))
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_DataSource", Helper.GetCurrentUICulture()), configuredView.dataSourceLocation.ToString(), dataSourceLocation.ToString()));
		}
		if (configuredView.allowAnnotations != allowAnnotations)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AllowAnnotations", Helper.GetCurrentUICulture()), configuredView.allowAnnotations.ToString(), allowAnnotations.ToString()));
		}
		if (configuredView.allowShowDetails != allowShowDetails)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AllowShowDetails", Helper.GetCurrentUICulture()), configuredView.allowShowDetails.ToString(), allowShowDetails.ToString()));
		}
		if (configuredView.alwaysShowAnnotationCellFlags != alwaysShowAnnotationCellFlags)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AlwaysShowAnnotationCellFlags", Helper.GetCurrentUICulture()), configuredView.alwaysShowAnnotationCellFlags.ToString(), alwaysShowAnnotationCellFlags.ToString()));
		}
		if (configuredView.expandToFitWidth != expandToFitWidth)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_ExpandToFitWidth", Helper.GetCurrentUICulture()), configuredView.expandToFitWidth.ToString(), expandToFitWidth.ToString()));
		}
		if (configuredView.hideScorecard != hideScorecard)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_HideScorecard", Helper.GetCurrentUICulture()), configuredView.hideScorecard.ToString(), hideScorecard.ToString()));
		}
		if (configuredView.showStatusFiltersByDefault != showStatusFiltersByDefault)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_ShowStatusFiltersByDefault", Helper.GetCurrentUICulture()), configuredView.showStatusFiltersByDefault.ToString(), showStatusFiltersByDefault.ToString()));
		}
		if (configuredView.enableTextwrap != enableTextwrap)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_enableCellWrap", Helper.GetCurrentUICulture()), configuredView.enableTextwrap.ToString(), enableTextwrap.ToString()));
		}
		if (configuredView.emptyRowsFilterMode != emptyRowsFilterMode)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_EmptyRowsFilterMode", Helper.GetCurrentUICulture()), configuredView.emptyRowsFilterMode.ToString(), emptyRowsFilterMode.ToString()));
		}
		if (configuredView.allowDynamicRowMemberExpansion != allowDynamicRowMemberExpansion)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AllowDynamicRowCellExpansion", Helper.GetCurrentUICulture()), configuredView.allowDynamicRowMemberExpansion.ToString(), allowDynamicRowMemberExpansion.ToString()));
		}
		if (configuredView.allowDynamicColumnMemberExpansion != allowDynamicColumnMemberExpansion)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AllowDynamicColumnCellExpansion", Helper.GetCurrentUICulture()), configuredView.allowDynamicColumnMemberExpansion.ToString(), allowDynamicColumnMemberExpansion.ToString()));
		}
		if (configuredView.allowRowDrill != allowRowDrill)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AllowRowDrill", Helper.GetCurrentUICulture()), configuredView.allowRowDrill.ToString(), allowRowDrill.ToString()));
		}
		if (configuredView.allowColumnDrill != allowColumnDrill)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AllowColumnDrill", Helper.GetCurrentUICulture()), configuredView.allowColumnDrill.ToString(), allowColumnDrill.ToString()));
		}
		if (configuredView.allowFilter != allowFilter)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AllowFilter", Helper.GetCurrentUICulture()), configuredView.allowFilter.ToString(), allowFilter.ToString()));
		}
		if (configuredView.allowStatusFilter != allowStatusFilter)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AllowStatusFilter", Helper.GetCurrentUICulture()), configuredView.allowStatusFilter.ToString(), allowStatusFilter.ToString()));
		}
		if (configuredView.allowSort != allowSort)
		{
			diffCollection.Add(new Diff(Helper.GetString("ConfiguredView_AllowSort", Helper.GetCurrentUICulture()), configuredView.allowSort.ToString(), allowSort.ToString()));
		}
		diffCollection.AddRange(toolbarOptions.Diff(configuredView.toolbarOptions));
		diffCollection.AddRange(statusFilters.Diff(configuredView.statusFilters));
		diffCollection.AddRange(GridViewDefinition.Diff(configuredView.GridViewDefinition));
		return diffCollection;
	}

	public override void Validate()
	{
		gridViewDefinition.Validate();
	}
}
