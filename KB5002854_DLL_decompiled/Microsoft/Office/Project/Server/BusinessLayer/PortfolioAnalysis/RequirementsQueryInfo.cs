using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal class RequirementsQueryInfo : PlannerViewQueryInfo
{
	private const int DateColumnsStartIndex = 11;

	private IDictionary<ImportantColumn, string> importantColumnMap = new Dictionary<ImportantColumn, string>
	{
		{
			ImportantColumn.OutlineText,
			"PROJ_NAME"
		},
		{
			ImportantColumn.Key,
			"PROJ_UID"
		},
		{
			ImportantColumn.ParentKey,
			Planner.ParentKeyColumnName
		}
	};

	private DataSet requirementsAvailabilityDataSet;

	private int lastDateColumnIndex;

	protected override IEnumerable<Guid> DeletedProjectUids => from row in RequirementsTable.Rows.OfType<DataRow>()
		where row.IsNull("PROJ_NAME")
		select (Guid)row["PROJ_UID"];

	public override bool EditingEnabled => false;

	protected override FieldOrderCollection GroupOrder => null;

	public override bool HierarchyEnabled => true;

	public override IDictionary<ImportantColumn, string> ImportantColumnNames => importantColumnMap;

	private IEnumerable<PivotedGridColumn> TimephasedColumns
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected O, but got Unknown
			List<PivotedGridColumn> list = new List<PivotedGridColumn>();
			for (int i = 11; i <= lastDateColumnIndex; i++)
			{
				string columnName = RequirementsTable.Columns[i].ColumnName;
				PivotedGridColumn val = new PivotedGridColumn();
				((BaseGridColumn)val).ColumnKey = "T_" + columnName;
				((BaseGridColumn)val).Name = Optimizer.SQLDateToPeriodName(columnName, base.Context, timeScale);
				((BaseGridColumn)val).FieldKeys = new string[1] { columnName };
				((BaseGridColumn)val).Width = 60;
				list.Add(val);
			}
			return list;
		}
	}

	private DataTable RequirementsTable => requirementsAvailabilityDataSet.Tables["REQUIREMENTS"];

	public RequirementsQueryInfo(IPlatformContext context, IEnumerable<Guid> projectUids, Filter filter, DataSet requirementsAvailabilityDataSet, TimeScaleClass.TimeScale timeScale, DateTime horizonStartDate, DateTime horizonEndDate, LookupTableMultiLangDataSet lookupTableDataSet, Guid? forcedInAliasLookupTable, Guid? forcedOutAliasLookupTable, TimeSpan utcOffset)
		: base(context, projectUids, filter, timeScale, horizonStartDate, horizonEndDate, lookupTableDataSet, forcedInAliasLookupTable, forcedOutAliasLookupTable, utcOffset)
	{
		this.requirementsAvailabilityDataSet = requirementsAvailabilityDataSet;
		lastDateColumnIndex = RequirementsTable.Columns.Count - 3;
	}

	protected override void AddPortfolioColumnsToDataSet(DataSet dataSet)
	{
		base.AddPortfolioColumnsToDataSet(dataSet);
		DataTable dataTable = dataSet.Tables[Name];
		dataTable.Columns.Add(Planner.StartDateColumnName, typeof(DateTime));
		dataTable.Columns.Add(Planner.ParentKeyColumnName, typeof(Guid));
		dataTable.Columns.Add(Planner.TotalRequirementsColumnName, typeof(double));
		dataTable.Columns.Add(Planner.TotalDeficitColumnName, typeof(double));
		dataTable.Columns.Add("_GRIDROWSTYLEID", typeof(object));
		for (int i = 11; i <= lastDateColumnIndex; i++)
		{
			DataColumn dataColumn = RequirementsTable.Columns[i];
			dataTable.Columns.Add(dataColumn.ColumnName, dataColumn.DataType);
		}
	}

	protected override void AddPortfolioColumnValues(DataSet dataSet)
	{
		DataTable dataTable = dataSet.Tables[Name];
		DataTable dataTable2 = dataSet.Tables[CustomFieldTableName];
		List<DataRow> list = new List<DataRow>();
		List<DataRow> list2 = new List<DataRow>();
		DataRow dataRow = dataTable.NewRow();
		dataRow["PROJ_NAME"] = PSResourceManager.PSI.GetString("PLANNER_PROJECTS_IN_SOL_CAPTION", base.Context.LanguageCulture);
		dataRow[Planner.ParentKeyColumnName] = Planner.SelectedProjectsGroupUid;
		dataRow[Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName] = 0.0;
		dataRow["_GRIDROWSTYLEID"] = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.GroupSelected;
		dataRow[Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName] = (byte)1;
		dataRow["PROJ_UID"] = Planner.SelectedProjectsGroupUid;
		DataRow dataRow2 = dataTable.NewRow();
		dataRow2["PROJ_NAME"] = PSResourceManager.PSI.GetString("PLANNER_PROJECTS_OUT_SOL_CAPTION", base.Context.LanguageCulture);
		dataRow2[Planner.ParentKeyColumnName] = Planner.UnselectedProjectsGroupUid;
		dataRow2[Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName] = 0.0;
		dataRow2["_GRIDROWSTYLEID"] = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.GroupUnselected;
		dataRow2[Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName] = (byte)0;
		dataRow2["PROJ_UID"] = Planner.UnselectedProjectsGroupUid;
		for (int i = 11; i <= lastDateColumnIndex; i++)
		{
			string columnName = RequirementsTable.Columns[i].ColumnName;
			dataRow[columnName] = 0.0;
			dataRow2[columnName] = 0.0;
		}
		int num = 0;
		int num2 = 0;
		foreach (DataRow row in RequirementsTable.Rows)
		{
			Guid projectUid = (Guid)row["PROJ_UID"];
			DataRow dataRow4 = dataTable.Rows.Find(projectUid);
			dataRow4[Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName] = row["STATUS"];
			bool flag = (Microsoft.Office.Project.Server.Library.Optimizer.DecisionResult)dataRow4[Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName] == Microsoft.Office.Project.Server.Library.Optimizer.DecisionResult.In;
			DataRow dataRow5;
			if (flag)
			{
				dataRow5 = dataRow;
				num++;
			}
			else
			{
				dataRow5 = dataRow2;
				num2++;
			}
			if (dataRow4.IsNull(Planner.ParentKeyColumnName))
			{
				dataRow4[Planner.ParentKeyColumnName] = dataRow5["PROJ_UID"];
				dataRow4[Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName] = row["FORCE_ALIAS_LT_STRUCT_UID"];
				dataRow4[Planner.OriginalStartDateColumnName] = row["ORIGINAL_START_DATE"];
				dataRow4[Planner.StartDateColumnName] = row["NEW_START_DATE"];
				dataRow4[Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName] = (double)row["PRIORITY"] * 100.0;
				dataRow5[Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName] = (double)dataRow5[Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName] + (double)dataRow4[Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName];
			}
			if (row.IsNull(Planner.RoleNameColumnName))
			{
				continue;
			}
			DataRow dataRow6 = dataTable.NewRow();
			foreach (DataColumn column in dataTable.Columns)
			{
				dataRow6[column] = dataRow4[column];
			}
			dataRow6["PROJ_NAME"] = row[Planner.RoleNameColumnName];
			dataRow6[Planner.ParentKeyColumnName] = dataRow4["PROJ_UID"];
			dataRow6["PROJ_UID"] = row["REQUIREMENT_UID"];
			if (!flag)
			{
				dataRow6[Planner.TotalDeficitColumnName] = row[Planner.TotalDeficitColumnName];
			}
			dataRow6[Planner.TotalRequirementsColumnName] = row[Planner.TotalRequirementsColumnName];
			for (int j = 11; j <= lastDateColumnIndex; j++)
			{
				string columnName2 = RequirementsTable.Columns[j].ColumnName;
				dataRow6[columnName2] = row[columnName2];
				dataRow4[columnName2] = (dataRow4.IsNull(columnName2) ? ((decimal)dataRow6[columnName2]) : ((decimal)dataRow4[columnName2] + (decimal)dataRow6[columnName2]));
				dataRow5[columnName2] = (decimal)dataRow5[columnName2] + (decimal)dataRow6[columnName2];
			}
			list.Add(dataRow6);
			dataRow4[Planner.TotalRequirementsColumnName] = (dataRow4.IsNull(Planner.TotalRequirementsColumnName) ? ((double)dataRow6[Planner.TotalRequirementsColumnName]) : ((double)dataRow4[Planner.TotalRequirementsColumnName] + (double)dataRow6[Planner.TotalRequirementsColumnName]));
			if (!flag)
			{
				dataRow4[Planner.TotalDeficitColumnName] = (dataRow4.IsNull(Planner.TotalDeficitColumnName) ? ((double)dataRow6[Planner.TotalDeficitColumnName]) : ((double)dataRow4[Planner.TotalDeficitColumnName] + (double)dataRow6[Planner.TotalDeficitColumnName]));
			}
			IEnumerable<DataRow> enumerable = from row in dataTable2.Rows.OfType<DataRow>()
				where row.Field<Guid>("PROJ_UID") == projectUid
				select row;
			foreach (DataRow customFieldRow in enumerable)
			{
				DataRow newRow = dataTable2.NewRow();
				dataTable2.Columns.OfType<DataColumn>().Apply(delegate(DataColumn column2)
				{
					newRow[column2] = customFieldRow[column2];
				});
				newRow["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
				newRow["PROJ_UID"] = dataRow6.Field<Guid>("PROJ_UID");
				list2.Add(newRow);
			}
		}
		if (num != 0)
		{
			list.Add(dataRow);
		}
		if (num2 != 0)
		{
			list.Add(dataRow2);
		}
		foreach (DataRow item in list)
		{
			dataTable.Rows.Add(item);
		}
		foreach (DataRow item2 in list2)
		{
			dataTable2.Rows.Add(item2);
		}
		dataTable.AcceptChanges();
	}

	protected override IEnumerable<FieldDataElement> BuildFields()
	{
		List<FieldDataElement> list = new List<FieldDataElement>();
		list.Add(new FieldDataElement(Name, Planner.StartDateColumnName)
		{
			ConversionType = ConversionType.StartDate,
			EditMode = (EditMode)3,
			SendLocalized = true
		});
		list.Add(new FieldDataElement(Name, Planner.TotalRequirementsColumnName)
		{
			ConversionType = ConversionType.Number,
			EditMode = (EditMode)0,
			SendLocalized = true
		});
		list.Add(new FieldDataElement(Name, Planner.TotalDeficitColumnName)
		{
			ConversionType = ConversionType.Number,
			EditMode = (EditMode)0,
			SendLocalized = true
		});
		list.Add(new FieldDataElement(Name, "LT_STRUCT_UID")
		{
			ConversionType = ConversionType.Guid,
			EditMode = (EditMode)0
		});
		List<FieldDataElement> list2 = list;
		for (int i = 11; i <= lastDateColumnIndex; i++)
		{
			string columnName = RequirementsTable.Columns[i].ColumnName;
			list2.Add(new FieldDataElement(Name, columnName)
			{
				ConversionType = ConversionType.Number,
				EditMode = (EditMode)0,
				SendLocalized = true
			});
		}
		return base.BuildFields().Concat(list2);
	}

	public override TextConverter GetTextConvForProject(Guid projectUid)
	{
		if (!(projectUid == Planner.SelectedProjectsGroupUid) && !(projectUid == Planner.UnselectedProjectsGroupUid))
		{
			return base.GetTextConvForProject(projectUid);
		}
		return base.GetTextConvForProject(Guid.Empty);
	}

	public override GridSerializer InitializeGridSerializer(FieldOrderCollection sortOrder, ViewManager viewManager, ViewPropertyGroup viewProperties)
	{
		GridSerializer val = base.InitializeGridSerializer(sortOrder, viewManager, viewProperties);
		val.GridFieldMap[Planner.StartDateColumnName].AssociateWithLookupTypeInfo(dateLookupType);
		((BaseGridColumn)val.GridColumnMap["PROJ_NAME"]).Name = PSResourceManager.PSI.GetString("PLANNER_REQ_AVAIL_NAME_CAPTION", base.Context.LanguageCulture);
		val.EnablePivotedGridPane(TimephasedColumns);
		return val;
	}

	protected override IList<GridColumn> InitializePortfolioGridColumns()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		IList<GridColumn> list = base.InitializePortfolioGridColumns();
		GridColumn val = new GridColumn();
		val.FieldKey = Planner.StartDateColumnName;
		((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("PLANNER_START_DATE_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val).Width = 75;
		val.IsHidable = false;
		list.Add(val);
		GridColumn val2 = new GridColumn();
		val2.FieldKey = Planner.TotalRequirementsColumnName;
		((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("PLANNER_TOTAL_REQUIREMENTS_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val2).Width = 84;
		val2.IsHidable = false;
		list.Add(val2);
		GridColumn val3 = new GridColumn();
		val3.FieldKey = Planner.TotalDeficitColumnName;
		((BaseGridColumn)val3).Name = PSResourceManager.PSI.GetString("PLANNER_TOTAL_DEFICIT_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val3).Width = 84;
		val3.IsHidable = false;
		list.Add(val3);
		return list;
	}
}
