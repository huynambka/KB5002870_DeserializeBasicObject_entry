using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal class AvailabilityQueryInfo : PlannerNonViewQueryInfo
{
	private const int DateColumnsStartIndex = 3;

	private static readonly IDictionary<ImportantColumn, string> importantColumnMap = new Dictionary<ImportantColumn, string>
	{
		{
			ImportantColumn.OutlineText,
			Planner.RoleNameColumnName
		},
		{
			ImportantColumn.ParentKey,
			Planner.ParentKeyColumnName
		},
		{
			ImportantColumn.Key,
			Planner.RowKeyColumnName
		}
	};

	private DataSet dataSet;

	private TimeScaleClass.TimeScale timeScale;

	private int lastDateColumnIndex;

	public override bool HierarchyEnabled => true;

	public override IDictionary<ImportantColumn, string> ImportantColumnNames => importantColumnMap;

	public override string Name => "AVAILABILITY";

	private IEnumerable<PivotedGridColumn> TimephasedColumns
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			List<PivotedGridColumn> list = new List<PivotedGridColumn>();
			for (int i = 3; i <= lastDateColumnIndex; i++)
			{
				DataColumn dataColumn = dataSet.Tables[Name].Columns[i];
				PivotedGridColumn val = new PivotedGridColumn();
				((BaseGridColumn)val).ColumnKey = "T_" + dataColumn.ColumnName;
				((BaseGridColumn)val).Name = Optimizer.SQLDateToPeriodName(dataColumn.ColumnName, base.Context, timeScale);
				((BaseGridColumn)val).FieldKeys = new string[1] { dataColumn.ColumnName };
				((BaseGridColumn)val).Width = 60;
				list.Add(val);
			}
			return list;
		}
	}

	public AvailabilityQueryInfo(DataSet dataSet, IPlatformContext context, TimeScaleClass.TimeScale timeScale)
		: base(context)
	{
		this.dataSet = dataSet;
		this.timeScale = timeScale;
	}

	protected override IEnumerable<FieldDataElement> BuildFields()
	{
		List<FieldDataElement> list = new List<FieldDataElement>();
		list.Add(new FieldDataElement(Name, Planner.RoleNameColumnName, sendLocalized: true, ConversionType.String));
		for (int i = 3; i <= lastDateColumnIndex; i++)
		{
			list.Add(new FieldDataElement(Name, dataSet.Tables[Name].Columns[i].ColumnName, sendLocalized: true, ConversionType.Number));
		}
		for (int j = 0; j < 3; j++)
		{
			list.Add(new FieldDataElement(Name, "DummyCol" + j.ToString(CultureInfo.InvariantCulture), sendLocalized: true, ConversionType.String));
		}
		list.Add(new FieldDataElement(Name, Planner.RowKeyColumnName, sendLocalized: false, ConversionType.Long));
		return list;
	}

	private void AddColumnsToDataTable()
	{
		DataTable dataTable = dataSet.Tables[Name];
		dataTable.Columns.Add(Planner.ParentKeyColumnName, typeof(Guid));
		for (int i = 0; i < 3; i++)
		{
			dataTable.Columns.Add("DummyCol" + i.ToString(CultureInfo.InvariantCulture), typeof(string));
		}
		lastDateColumnIndex = dataTable.Columns.Count - 5;
	}

	protected override IEnumerable<GridColumn> InitializeGridColumns()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>(4);
		GridColumn val = new GridColumn();
		val.FieldKey = Planner.RoleNameColumnName;
		((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("PLANNER_REQ_AVAIL_NAME_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val).Width = 200;
		val.IsHidable = false;
		list.Add(val);
		for (int i = 0; i < 3; i++)
		{
			GridColumn val2 = new GridColumn();
			val2.FieldKey = "DummyCol" + i.ToString(CultureInfo.InvariantCulture);
			((BaseGridColumn)val2).Name = string.Empty;
			((BaseGridColumn)val2).Width = 84;
			val2.IsHidable = false;
			list.Add(val2);
		}
		return list;
	}

	public override GridSerializer InitializeGridSerializer(FieldOrderCollection sortOrder, ViewPropertyGroup viewProperties)
	{
		GridSerializer val = base.InitializeGridSerializer(sortOrder, viewProperties);
		val.EnablePivotedGridPane(TimephasedColumns);
		return val;
	}

	public override DataSet Query()
	{
		DataTable dataTable = dataSet.Tables[Name];
		AddColumnsToDataTable();
		DataRow dataRow = dataTable.NewRow();
		dataRow[Planner.RowKeyColumnName] = Planner.RolesGroupUid;
		dataRow[Planner.RoleNameColumnName] = PSResourceManager.PSI.GetString("PLANNER_ROLES_ROW_NAME", base.Context.LanguageCulture);
		dataRow[Planner.ParentKeyColumnName] = Planner.RolesGroupUid;
		for (int i = 3; i <= lastDateColumnIndex; i++)
		{
			dataRow[i] = 0.0;
			foreach (DataRow row in dataTable.Rows)
			{
				if (!row.IsNull(i))
				{
					dataRow[i] = (decimal)dataRow[i] + (decimal)row[i];
				}
				row[Planner.ParentKeyColumnName] = Planner.RolesGroupUid;
			}
		}
		dataTable.Rows.Add(dataRow);
		dataTable.AcceptChanges();
		return dataSet;
	}
}
