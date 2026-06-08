using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CapacityPlanningInfo : TableQueryInfo
{
	private Guid[] _resUids;

	private CapacityPlanningData _capacityPlanningData;

	private CapacityPlanningConsts.SelectedRowType _selectedChartType;

	private CapacityPlanningConsts.TimeScale _timeScale;

	private CapacityPlanningConsts.WorkUnits _workUnit;

	private bool _includeProposedBookings;

	private TextConverter _textConv;

	private IDictionary<ImportantColumn, string> _importantColumnMap;

	private List<GridColumn> gridColumns;

	private List<FieldDataElement> _fields;

	public override string Name => "CapacityPlanning";

	public DateTime StartTime { get; private set; }

	public DateTime EndTime { get; private set; }

	public override bool IncludeSummaryValuesInGroupRollup => true;

	public override bool HierarchyEnabled => false;

	public override bool GanttEnabled => false;

	public override bool LinksEnabled => false;

	public override bool EditingEnabled => false;

	private ICollection<string> TimephasedFieldKeys { get; set; }

	public ICollection<PivotedGridColumn> TimephasedColumns { get; private set; }

	public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "ResourceName" });

	public override string CustomFieldTableName => null;

	protected override IEnumerable<string> TableNames => new string[0];

	protected override IEnumerable<Entity> Entities => new Entity[0];

	public override IDictionary<ImportantColumn, string> ImportantColumnNames
	{
		get
		{
			if (_importantColumnMap == null)
			{
				if (_selectedChartType != CapacityPlanningConsts.SelectedRowType.AssignmentsByProject)
				{
					_importantColumnMap = new Dictionary<ImportantColumn, string>
					{
						{
							ImportantColumn.Key,
							"AssignmentUID"
						},
						{
							ImportantColumn.OutlineText,
							"ProjectName"
						}
					};
				}
				else
				{
					_importantColumnMap = new Dictionary<ImportantColumn, string>
					{
						{
							ImportantColumn.Key,
							"AssignmentUID"
						},
						{
							ImportantColumn.OutlineText,
							"ResourceName"
						}
					};
				}
			}
			return _importantColumnMap;
		}
	}

	public IEnumerable<GridColumn> GridColumns
	{
		get
		{
			if (gridColumns == null)
			{
				BuildGridColumns();
			}
			return gridColumns;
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

	public CapacityPlanningInfo(Guid[] resUids, CapacityPlanningConsts.SelectedRowType selectedChartType, DateTime startTime, DateTime endTime, CapacityPlanningConsts.TimeScale timeScale, CapacityPlanningConsts.WorkUnits workUnit, bool includeProposedBookings, IPlatformContext context, DataStoreEnum store, TextConverter textConv)
		: base(context, store)
	{
		_resUids = resUids;
		_selectedChartType = selectedChartType;
		StartTime = startTime;
		EndTime = endTime;
		_timeScale = timeScale;
		_workUnit = workUnit;
		_includeProposedBookings = includeProposedBookings;
		_textConv = textConv;
	}

	public override TextConverter GetTextConvForRecord(DataRow row)
	{
		return _textConv;
	}

	private void BuildGridColumns()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		gridColumns = new List<GridColumn>();
		GridColumn val = new GridColumn();
		((BaseGridColumn)val).Width = 300;
		val.IsHidable = false;
		switch (_selectedChartType)
		{
		case CapacityPlanningConsts.SelectedRowType.AssignmentsByResource:
		case CapacityPlanningConsts.SelectedRowType.Availability:
		case CapacityPlanningConsts.SelectedRowType.Work:
			val.FieldKey = "ProjectName";
			((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_ASSIGNMENT", base.Context.LanguageCulture);
			break;
		case CapacityPlanningConsts.SelectedRowType.CapacityEngagement:
			val.FieldKey = "ProjectName";
			((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_HEATMAP_RESOURCE_ENGAGEMENTS", base.Context.LanguageCulture);
			break;
		default:
			val.FieldKey = "ResourceName";
			((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_NAME_COLUMN_TITLE", base.Context.LanguageCulture);
			break;
		}
		gridColumns.Add(val);
		if (_selectedChartType != CapacityPlanningConsts.SelectedRowType.CapacityEngagement && Flighting.IsFlightEnabled(base.Context, ExpFeatureId.ProjectServer_CapacityPlanningUtilizationColumn))
		{
			List<GridColumn> list = gridColumns;
			GridColumn val2 = new GridColumn();
			val2.FieldKey = "Utilization";
			((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_UTILIZATION_LABEL", base.Context.LanguageCulture);
			val2.IsHidable = false;
			((BaseGridColumn)val2).Width = 200;
			list.Add(val2);
		}
	}

	public override void PopulateGroupingRows(GridSerializer gs, IEnumerable<GroupingNode> nodes)
	{
		base.PopulateGroupingRows(gs, nodes);
		GroupingNode val = nodes.FirstOrDefault();
		if (val != null)
		{
			IEnumerable<DataColumn> enumerable = from DataColumn column in ((HierarchyNode)val).Row.Table.Columns
				where column.ColumnName.StartsWith("Hidden") || column.ColumnName.Equals("ResourceUID")
				select column;
			{
				foreach (GroupingNode node in nodes)
				{
					if (((HierarchyNode)node).Children.Count == 0)
					{
						continue;
					}
					foreach (DataColumn item in enumerable)
					{
						((HierarchyNode)node).Row[item.ColumnName] = ((HierarchyNode)node).Children[0].Row[item.ColumnName];
					}
					if (((HierarchyNode)node).Children[0].Row["ProjectName"].ToString().Length == 0)
					{
						((HierarchyNode)node).Children.RemoveAt(0);
					}
				}
				return;
			}
		}
		base.Context.Error.SendTraceTag(8246217u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "No grouping nodes.");
	}

	protected void BuildFields()
	{
		_fields = new List<FieldDataElement>();
		_fields.Add(new FieldDataElement(Name, "AssignmentUID", sendLocalized: true, ConversionType.Guid));
		_fields.Add(new FieldDataElement(Name, "ResourceName", sendLocalized: true, ConversionType.String));
		_fields.Add(new FieldDataElement(Name, "ProjectName", sendLocalized: true, ConversionType.String));
		_fields.Add(new FieldDataElement(Name, "RowType", sendLocalized: true, ConversionType.String));
		_fields.Add(new FieldDataElement(Name, "ProjectUid", sendLocalized: true, ConversionType.Guid));
		_fields.Add(new FieldDataElement(Name, "ResourceUid", sendLocalized: true, ConversionType.Guid));
		_fields.Add(new FieldDataElement(Name, "Utilization", sendLocalized: true, ConversionType.String));
		foreach (DataRow row in _capacityPlanningData.Dates.Rows)
		{
			_fields.Add(CreateTimephasedFieldDataElement((string)row["IntervalName"], isRollup: true));
		}
		if (!_capacityPlanningData.AddHiddenColumns)
		{
			return;
		}
		foreach (DataRow row2 in _capacityPlanningData.Dates.Rows)
		{
			_fields.Add(CreateTimephasedFieldDataElement(((string)row2["IntervalName"]).Replace("interval", "Hidden"), isRollup: false));
		}
	}

	private FieldDataElement CreateTimephasedFieldDataElement(string intervalName, bool isRollup)
	{
		FieldDataElement fieldDataElement = new FieldDataElement(Name, intervalName, sendLocalized: true, ConversionType.Work);
		fieldDataElement.EditMode = (EditMode)0;
		FieldDataElement fieldDataElement2 = fieldDataElement;
		if (_workUnit == CapacityPlanningConsts.WorkUnits.Days)
		{
			fieldDataElement2.TextConvFormat = 3;
		}
		else if (_workUnit == CapacityPlanningConsts.WorkUnits.Hours)
		{
			fieldDataElement2.TextConvFormat = 2;
		}
		else if (_workUnit == CapacityPlanningConsts.WorkUnits.FTEs)
		{
			fieldDataElement2.ConversionType = ConversionType.Number;
		}
		if (isRollup)
		{
			fieldDataElement2.RollupType = RollupType.Sum;
		}
		return fieldDataElement2;
	}

	public override DataSet Query()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		ProjectUsageLogging.ProjectUsageLogTag(8246218u, ULSCat.msoulscat_PS_Engagements, base.Context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.Engagement, "PWA", Guid.Empty, "ResourceCount", _resUids.Length, "ViewType", _selectedChartType);
		_capacityPlanningData = new CapacityPlanningData(base.Context);
		DataSet capacityPlanningDataTableForGrid = _capacityPlanningData.GetCapacityPlanningDataTableForGrid(_resUids, StartTime, EndTime, _timeScale, _workUnit, _includeProposedBookings, _selectedChartType);
		TimephasedColumns = new List<PivotedGridColumn>();
		TimephasedFieldKeys = new List<string>();
		if (_capacityPlanningData.Dates != null)
		{
			int count = _capacityPlanningData.Dates.Rows.Count;
			for (int i = 0; i < count; i++)
			{
				DateTime dateTime = (DateTime)_capacityPlanningData.Dates.Rows[i][0];
				string text = (string)_capacityPlanningData.Dates.Rows[i][2];
				PivotedGridColumn val = new PivotedGridColumn();
				((BaseGridColumn)val).ColumnKey = text;
				((BaseGridColumn)val).Name = _textConv.Date.ToString(dateTime.Date, DateFormatType.ShortDate);
				((BaseGridColumn)val).FieldKeys = new string[1] { text };
				((BaseGridColumn)val).Width = 100;
				PivotedGridColumn item = val;
				TimephasedColumns.Add(item);
			}
		}
		else
		{
			base.Context.Error.SendTraceTag(8246219u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "DatesTable is null");
		}
		return capacityPlanningDataTableForGrid;
	}
}
