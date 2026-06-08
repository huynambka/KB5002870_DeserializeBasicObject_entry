using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

public static class ScorecardBeginPointsUpdateUtil
{
	public static DataTable BuildDisplayDataTable(ParameterDefinition parameterDefinition, KpiCollection kpis, GridViewDefinition gridViewDefinition)
	{
		if (gridViewDefinition != null && gridViewDefinition.RootRowHeader != null)
		{
			DataTable dataTable = new DataTable("ParameterData");
			dataTable.Locale = CultureInfo.CurrentCulture;
			AddDisplayCommonColumns(parameterDefinition, dataTable);
			if (parameterDefinition.CustomDefinition == Constants.BeginPoint_Kpi)
			{
				gridViewDefinition.RootRowHeader.LinkAndIndexTreeFromRoot();
				gridViewDefinition.RootColumnHeader.LinkAndIndexTreeFromRoot();
				List<GridHeaderItem> allHeadersInTree = gridViewDefinition.RootRowHeader.GetAllHeadersInTree();
				allHeadersInTree.AddRange(gridViewDefinition.RootColumnHeader.GetAllHeadersInTree());
				StringCollection allProperties = new StringCollection();
				int colIdx = 0;
				AddDisplayExtraColumns(dataTable, kpis, ref allProperties, ref colIdx);
				AddRows(parameterDefinition, dataTable, kpis, allHeadersInTree, allProperties, colIdx);
			}
			else if (parameterDefinition.CustomDefinition == Constants.BeginPoint_ScorecardRowMember || parameterDefinition.CustomDefinition == Constants.BeginPoint_ScorecardColumnMember)
			{
				dataTable.Columns.Add(Constants.MemberUniqueNameColumn);
				dataTable.Columns[Constants.MemberUniqueNameColumn].ExtendedProperties.Add("ShowColumn", true);
			}
			else if (parameterDefinition.CustomDefinition == Constants.BeginPoint_ScorecardCell)
			{
				dataTable.Columns.Add(Constants.ScorecardBeginPointColumnName_Cell);
				dataTable.Columns[Constants.ScorecardBeginPointColumnName_Cell].ExtendedProperties.Add("ShowColumn", true);
			}
			return dataTable;
		}
		return null;
	}

	public static DataTable BuildDisplayDataTableFromProvider(ParameterDefinition parameterDefinition, KpiCollection kpis, GridViewData gridViewData)
	{
		if (gridViewData != null && gridViewData.RootRowHeader != null)
		{
			DataTable dataTable = new DataTable("ParameterData");
			dataTable.Locale = CultureInfo.CurrentCulture;
			AddDisplayCommonColumns(parameterDefinition, dataTable);
			if (parameterDefinition.CustomDefinition == Constants.BeginPoint_Kpi)
			{
				List<GridHeaderItem> allHeadersInTree = gridViewData.RootRowHeader.GetAllHeadersInTree();
				allHeadersInTree.AddRange(gridViewData.RootColumnHeader.GetAllHeadersInTree());
				StringCollection allProperties = new StringCollection();
				int colIdx = 0;
				AddDisplayExtraColumns(dataTable, kpis, ref allProperties, ref colIdx);
				AddRows(parameterDefinition, dataTable, kpis, allHeadersInTree, allProperties, colIdx);
			}
			else if (parameterDefinition.CustomDefinition == Constants.BeginPoint_ScorecardRowMember || parameterDefinition.CustomDefinition == Constants.BeginPoint_ScorecardColumnMember)
			{
				dataTable.Columns.Add(Constants.MemberUniqueNameColumn);
				dataTable.Columns[Constants.MemberUniqueNameColumn].ExtendedProperties.Add("ShowColumn", true);
			}
			else if (parameterDefinition.CustomDefinition == Constants.BeginPoint_ScorecardCell)
			{
				dataTable.Columns.Add(Constants.ScorecardBeginPointColumnName_Cell);
				dataTable.Columns[Constants.ScorecardBeginPointColumnName_Cell].ExtendedProperties.Add("ShowColumn", true);
			}
			return dataTable;
		}
		return null;
	}

	public static DataTable BuildMessageDataTable(ParameterMessage parameterMessage, ParameterMapping parameterMapping, KpiCollection kpis, GridViewData gridViewData, DataTable displayData)
	{
		if (parameterMessage == null)
		{
			throw new ArgumentNullException("parameterMessage");
		}
		if (parameterMapping == null)
		{
			throw new ArgumentNullException("parameterMapping");
		}
		if (displayData == null)
		{
			throw new ArgumentNullException("displayData");
		}
		DataTable dataTable = new DataTable("GetMessageData");
		dataTable.Locale = CultureInfo.CurrentCulture;
		DataTable values = parameterMessage.Values;
		if (parameterMessage.CustomDefinition == Constants.BeginPoint_Kpi)
		{
			if (displayData != null && values != null)
			{
				dataTable = displayData.Clone();
				for (int i = 0; i < values.Rows.Count; i++)
				{
					DataRow dataRow = values.Rows[i];
					string text = dataRow[parameterMessage.KeyColumn] as string;
					for (int j = 0; j < displayData.Rows.Count; j++)
					{
						DataRow dataRow2 = displayData.Rows[j];
						string value = (string)dataRow2[parameterMessage.KeyColumn];
						if (text.Equals(value))
						{
							dataTable.ImportRow(dataRow2);
						}
					}
				}
			}
		}
		else if (parameterMessage.CustomDefinition == Constants.BeginPoint_ScorecardRowMember || parameterMessage.CustomDefinition == Constants.BeginPoint_ScorecardColumnMember)
		{
			bool isColumnFlag = parameterMessage.CustomDefinition == Constants.BeginPoint_ScorecardColumnMember;
			if (values != null)
			{
				AddDisplayCommonColumns(parameterMessage, dataTable);
				dataTable.Columns.Add(Constants.MemberUniqueNameColumn);
				foreach (DataRow row in values.Rows)
				{
					string memberUniqueName = string.Empty;
					string memberDisplayName = string.Empty;
					GetMemberData(gridViewData, (string)row[parameterMessage.KeyColumn], isColumnFlag, ref memberDisplayName, ref memberUniqueName);
					if (!string.IsNullOrEmpty(memberUniqueName))
					{
						dataTable.Rows.Add((string)row[parameterMessage.KeyColumn], string.Empty, memberDisplayName, false.ToString(), memberUniqueName);
					}
				}
			}
		}
		else if (parameterMessage.CustomDefinition == Constants.BeginPoint_ScorecardCell && values != null)
		{
			AddDisplayCommonColumns(parameterMessage, dataTable);
			dataTable.Columns.Add(Constants.ScorecardBeginPointColumnName_Cell);
			dataTable.Columns[Constants.ScorecardBeginPointColumnName_Cell].ExtendedProperties.Add("ShowColumn", true);
			foreach (DataRow row2 in values.Rows)
			{
				string cellData = string.Empty;
				string cellDisplayData = string.Empty;
				GetConnectionDataBlobForPath(gridViewData, (string)row2[parameterMessage.KeyColumn], ref cellData, ref cellDisplayData);
				if (!string.IsNullOrEmpty(cellData))
				{
					dataTable.Rows.Add((string)row2[parameterMessage.KeyColumn], string.Empty, cellDisplayData, false.ToString(), cellData);
				}
			}
		}
		return dataTable;
	}

	public static void AddDisplayCommonColumns(ParameterDefinition parameterDefinition, DataTable dataTable)
	{
		if (parameterDefinition == null)
		{
			throw new ArgumentNullException("parameterDefinition");
		}
		if (dataTable == null)
		{
			throw new ArgumentNullException("dataTable");
		}
		dataTable.Columns.Add(parameterDefinition.KeyColumn);
		dataTable.Columns.Add(parameterDefinition.ParentKeyColumn);
		dataTable.Columns.Add(parameterDefinition.DisplayColumn);
		dataTable.Columns[parameterDefinition.DisplayColumn].ExtendedProperties.Add("ShowColumn", true);
		dataTable.Columns.Add(parameterDefinition.IsDefaultColumn, typeof(bool));
	}

	internal static DataColumn AddDisplayExtraColumn(StringCollection allProperties, DataColumnCollection displayDataColumns, string columnName)
	{
		DataColumn dataColumn = null;
		if (!allProperties.Contains(columnName))
		{
			allProperties.Add(columnName);
			try
			{
				dataColumn = displayDataColumns.Add(columnName);
				dataColumn.ExtendedProperties.Add("ShowColumn", true);
				dataColumn.ExtendedProperties.Add("NotShowColumnForCondVisibility", true);
			}
			catch (DuplicateNameException)
			{
			}
		}
		return dataColumn;
	}

	private static void AddDisplayExtraColumns(DataTable displayData, KpiCollection kpis, ref StringCollection allProperties, ref int colIdx)
	{
		colIdx = displayData.Columns.Count;
		displayData.Columns.Add(Constants.ScorecardBeginPointColumnName_KpiId);
		displayData.Columns[Constants.ScorecardBeginPointColumnName_KpiId].ExtendedProperties.Add("ShowColumn", true);
		displayData.Columns[Constants.ScorecardBeginPointColumnName_KpiId].ExtendedProperties.Add("NotShowColumnForCondVisibility", true);
		colIdx++;
		for (int i = 0; i < kpis.Count; i++)
		{
			if (kpis[i] != null)
			{
				for (int j = 0; j < kpis[i].Properties.Count; j++)
				{
					string displayName = kpis[i].Properties[j].DisplayName;
					AddDisplayExtraColumn(allProperties, displayData.Columns, displayName);
				}
			}
		}
	}

	private static void AddRows(ParameterDefinition parameterDefinition, DataTable displayData, KpiCollection kpis, List<GridHeaderItem> rowHeaders, StringCollection allProperties, int colIdx)
	{
		KpiCollection kpiCollection = new KpiCollection();
		foreach (GridHeaderItem rowHeader in rowHeaders)
		{
			if (rowHeader.HeaderType != ScorecardNodeTypes.Kpi)
			{
				continue;
			}
			Kpi kpi = kpis[rowHeader.LinkedKpiLocation.HashGuid];
			if (kpi == null || kpiCollection.Contains(kpi.Location))
			{
				continue;
			}
			DataRow dataRow = displayData.NewRow();
			dataRow[parameterDefinition.KeyColumn] = kpi.Location.ToString();
			if (rowHeader.UseLinkedElementDisplayText)
			{
				dataRow[parameterDefinition.DisplayColumn] = kpi.Name;
			}
			else
			{
				dataRow[parameterDefinition.DisplayColumn] = rowHeader.DisplayText;
			}
			dataRow[Constants.ScorecardBeginPointColumnName_KpiId] = rowHeader.LinkedKpiLocation.HashGuid;
			for (int i = 0; i < kpi.Properties.Count; i++)
			{
				string displayName = kpi.Properties[i].DisplayName;
				if (allProperties.Contains(displayName))
				{
					dataRow[colIdx + allProperties.IndexOf(displayName)] = kpi.Properties[i].ToString();
				}
			}
			displayData.Rows.Add(dataRow);
			kpiCollection.Add(kpi);
		}
	}

	private static void GetMemberData(GridViewData gridViewData, string path, bool isColumnFlag, ref string memberDisplayName, ref string memberUniqueName)
	{
		GridHeaderItem gridHeaderItem = (isColumnFlag ? gridViewData.RootColumnHeader : gridViewData.RootRowHeader);
		if (gridHeaderItem == null)
		{
			return;
		}
		List<GridHeaderItem> allHeadersInTree = gridHeaderItem.GetAllHeadersInTree();
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			if (item.HeaderType == ScorecardNodeTypes.Member && string.Equals(GridHeaderUtils.GetPathHash(item), path, StringComparison.Ordinal))
			{
				memberUniqueName = item.DimensionMember.UniqueName;
				memberDisplayName = item.DimensionMember.DisplayName;
				break;
			}
		}
	}

	public static void GetConnectionDataBlobForPath(GridViewData gridViewData, string cellPath, ref string cellData, ref string cellDisplayData)
	{
		List<GridHeaderItem> allHeadersInTree = gridViewData.RootRowHeader.GetAllHeadersInTree();
		List<GridHeaderItem> allHeadersInTree2 = gridViewData.RootColumnHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			foreach (GridHeaderItem item2 in allHeadersInTree2)
			{
				string pathHash = GridHeaderUtils.GetPathHash(item2, item);
				if (string.Equals(pathHash, cellPath, StringComparison.OrdinalIgnoreCase))
				{
					cellData = GetConnectionDataByCoordinate(gridViewData, item, item2, ref cellDisplayData);
					return;
				}
			}
		}
	}

	private static string GetConnectionDataByCoordinate(GridViewData gridViewData, GridHeaderItem rowHeader, GridHeaderItem columnHeader, ref string cellDisplayData)
	{
		ConnectionData connectionData = new ConnectionData();
		List<GridHeaderItem> path = rowHeader.GetPath();
		List<GridHeaderItem> path2 = columnHeader.GetPath();
		connectionData = new ConnectionData();
		connectionData.RowSlices = GridHeaderUtils.GridHeaderItemsToMemberCollection(path);
		connectionData.ColumnSlices = GridHeaderUtils.GridHeaderItemsToMemberCollection(path2);
		connectionData.PageFilters = gridViewData.PageFilters;
		connectionData.RowPath = GetStringPath(rowHeader, ignoreEmpty: true);
		connectionData.ColumnPath = GetStringPath(columnHeader, ignoreEmpty: true);
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		list.AddRange(path);
		list.AddRange(path2);
		connectionData.SelectedKpiLocation = GetKpiLocation(rowHeader, columnHeader);
		connectionData.SelectedKpiMeasureId = Guid.Empty;
		KpiMeasure kpiMeasure = null;
		if (!RepositoryLocation.IsNullOrEmpty(connectionData.SelectedKpiLocation))
		{
			Kpi kpi = ClientGlobal.Cache.GetKpi(connectionData.SelectedKpiLocation);
			if (kpi != null)
			{
				GridHeaderItem leafMostHeaderOfType = GridHeaderUtils.GetLeafMostHeaderOfType(list, ScorecardNodeTypes.KpiActual | ScorecardNodeTypes.KpiTarget | ScorecardNodeTypes.ScorecardDetails | ScorecardNodeTypes.DocumentLinks);
				kpiMeasure = GetKpiMeasure(kpi, leafMostHeaderOfType);
				if (kpiMeasure != null)
				{
					connectionData.SelectedKpiMeasureId = kpiMeasure.Guid;
				}
			}
		}
		if (path.Count > 0 && path2.Count > 0)
		{
			GridCell gridCell = gridViewData.Cells[path[path.Count - 1], path2[path2.Count - 1]];
			if (gridCell.HasAnnotation)
			{
				connectionData.Comments = gridCell.CellAnnotation.Comments;
			}
			GridHeaderItem leafMostHeaderOfType2 = GridHeaderUtils.GetLeafMostHeaderOfType(list, ScorecardNodeTypes.KpiTarget);
			if (leafMostHeaderOfType2 != null)
			{
				connectionData.Score = gridCell.Score;
				connectionData.InBand = GetCellBand(gridCell);
				connectionData.ActualValue = GetActualText(GetActualCell(gridViewData, path, path2, kpiMeasure));
			}
			else
			{
				connectionData.ActualValue = GetActualText(gridCell);
			}
			connectionData.TargetValue = gridCell.Value;
			connectionData.VarianceText = GetVarianceText(gridCell);
			cellDisplayData = GetCellDisplayText(gridCell);
		}
		if (path.Count > 0)
		{
			connectionData.RowType = rowHeader.HeaderType;
		}
		if (path2.Count > 0)
		{
			connectionData.ColumnType = columnHeader.HeaderType;
		}
		if (columnHeader.HeaderType == ScorecardNodeTypes.ScorecardDetails)
		{
			connectionData.PropertyDisplayValue = columnHeader.DimensionValue;
		}
		if (path.Count == 0)
		{
			connectionData.IsColumnHeader = true;
			cellDisplayData = columnHeader.DisplayText;
		}
		if (path2.Count == 0)
		{
			connectionData.IsRowHeader = true;
			cellDisplayData = rowHeader.DisplayText;
		}
		FillAggregationAndTrendInfo(list, connectionData);
		return SerializeToString(new XmlSerializer(typeof(ConnectionData)), connectionData);
	}

	private static string GetCellDisplayText(GridCell cell)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (GridDisplayElement displayElement in cell.DisplayElements)
		{
			stringBuilder.Append(displayElement.Text);
			stringBuilder.Append(" ");
		}
		return stringBuilder.ToString().Trim();
	}

	private static RepositoryLocation GetKpiLocation(GridHeaderItem rowHeader, GridHeaderItem columnHeader)
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		list.AddRange(rowHeader.GetPath());
		list.AddRange(columnHeader.GetPath());
		GridHeaderItem gridHeaderItem = GridHeaderUtils.GetLeafMostHeaderOfType(list, ScorecardNodeTypes.Kpi);
		if (gridHeaderItem == null)
		{
			List<GridHeaderItem> allHeadersInTreeBreadthFirst = rowHeader.GetAllHeadersInTreeBreadthFirst();
			gridHeaderItem = GridHeaderUtils.GetRootMostHeaderOfType(allHeadersInTreeBreadthFirst, ScorecardNodeTypes.Kpi);
			if (gridHeaderItem == null)
			{
				allHeadersInTreeBreadthFirst = columnHeader.GetAllHeadersInTreeBreadthFirst();
				gridHeaderItem = GridHeaderUtils.GetRootMostHeaderOfType(allHeadersInTreeBreadthFirst, ScorecardNodeTypes.Kpi);
			}
		}
		if (gridHeaderItem != null)
		{
			return gridHeaderItem.LinkedKpiLocation;
		}
		return new RepositoryLocation();
	}

	private static int GetCellBand(GridCell cell)
	{
		int result = 0;
		if (cell.IsRollupScore)
		{
			foreach (GridDisplayElement displayElement in cell.DisplayElements)
			{
				if (displayElement is GridDisplayElementIndicator)
				{
					result = ((GridDisplayElementIndicator)displayElement).IndicatorBand;
					break;
				}
			}
		}
		else
		{
			result = cell.InBand;
		}
		return result;
	}

	private static void FillAggregationAndTrendInfo(List<GridHeaderItem> path, ConnectionData data)
	{
		GridHeaderItem leafMostHeaderOfType = GridHeaderUtils.GetLeafMostHeaderOfType(path, ScorecardNodeTypes.Aggregate);
		if (leafMostHeaderOfType != null)
		{
			data.IsAggregation = leafMostHeaderOfType.HeaderType == ScorecardNodeTypes.Aggregate;
			data.IsTrend = data.IsAggregation && leafMostHeaderOfType.AggregationType == HeaderAggregationTypes.Trend;
			data.AggregationDisplayName = leafMostHeaderOfType.DisplayText;
		}
	}

	public static string GetStringPath(GridHeaderItem header)
	{
		return GetStringPath(header, ignoreEmpty: false);
	}

	public static string GetStringPath(GridHeaderItem header, bool ignoreEmpty)
	{
		string value = "/";
		StringBuilder stringBuilder = new StringBuilder();
		foreach (GridHeaderItem item in header.GetPath())
		{
			if (!ignoreEmpty || !string.IsNullOrEmpty(item.DisplayText))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(value);
				}
				stringBuilder.Append(item.DisplayText);
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetActualText(GridCell cell)
	{
		if (cell != null)
		{
			foreach (GridDisplayElement displayElement in cell.DisplayElements)
			{
				if (displayElement is GridDisplayElementActual || displayElement is GridDisplayElementTarget || displayElement is GridDisplayElementText)
				{
					return displayElement.Text;
				}
			}
		}
		return string.Empty;
	}

	private static string GetVarianceText(GridCell cell)
	{
		if (cell != null)
		{
			foreach (GridDisplayElement displayElement in cell.DisplayElements)
			{
				if (displayElement is GridDisplayElementVariance)
				{
					return displayElement.Text;
				}
			}
		}
		return string.Empty;
	}

	private static GridCell GetActualCell(GridViewData gridViewData, List<GridHeaderItem> rowPath, List<GridHeaderItem> columnPath, KpiMeasure kpiMeasure)
	{
		GridCell result = null;
		bool flag = false;
		GridHeaderItem leafMostHeaderOfType = GridHeaderUtils.GetLeafMostHeaderOfType(columnPath, ScorecardNodeTypes.KpiActual | ScorecardNodeTypes.KpiTarget);
		if (leafMostHeaderOfType != null)
		{
			columnPath = GetPathToActual(leafMostHeaderOfType, kpiMeasure);
			flag = true;
		}
		else
		{
			leafMostHeaderOfType = GridHeaderUtils.GetLeafMostHeaderOfType(rowPath, ScorecardNodeTypes.KpiActual | ScorecardNodeTypes.KpiTarget);
			if (leafMostHeaderOfType != null)
			{
				rowPath = GetPathToActual(leafMostHeaderOfType, kpiMeasure);
				flag = true;
			}
		}
		if (flag && rowPath != null && columnPath != null && rowPath.Count > 0 && columnPath.Count > 0)
		{
			result = gridViewData.Cells[rowPath[rowPath.Count - 1], columnPath[columnPath.Count - 1]];
		}
		return result;
	}

	private static List<GridHeaderItem> GetPathToActual(GridHeaderItem headerItem, KpiMeasure kpiMeasure)
	{
		List<GridHeaderItem> result = null;
		if (headerItem.HeaderType == ScorecardNodeTypes.KpiActual)
		{
			result = headerItem.GetPath();
		}
		else
		{
			List<GridHeaderItem> allSiblings = headerItem.GetAllSiblings();
			if (kpiMeasure is Target target)
			{
				KpiMeasure kpiMeasure2 = ClientGlobal.Cache.GetKpiMeasure(target.OwnerKpiLocation, target.RelatedActualId);
				foreach (GridHeaderItem item in allSiblings)
				{
					if (item.HeaderType == ScorecardNodeTypes.KpiActual && string.Compare(item.DisplayText, kpiMeasure2.Name.Text, StringComparison.CurrentCulture) == 0)
					{
						result = item.GetPath();
						break;
					}
				}
			}
		}
		return result;
	}

	private static KpiMeasure GetKpiMeasure(Kpi kpi, GridHeaderItem kpiMeasureHeader)
	{
		KpiMeasure result = null;
		if (kpiMeasureHeader != null)
		{
			if (kpiMeasureHeader.HeaderType == ScorecardNodeTypes.KpiTarget)
			{
				result = kpi.Targets.IndexOfNameSafe(kpiMeasureHeader.KpiTargetName);
			}
			else if (kpiMeasureHeader.HeaderType == ScorecardNodeTypes.KpiActual)
			{
				result = kpi.Actuals.IndexOfNameSafe(kpiMeasureHeader.KpiTargetName);
			}
		}
		return result;
	}

	public static string SerializeToString(XmlSerializer serializer, object obj)
	{
		if (serializer == null)
		{
			throw new ArgumentNullException("serializer");
		}
		StringWriter stringWriter = null;
		try
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringWriter = new StringWriter(stringBuilder, CultureInfo.CurrentCulture);
			serializer.Serialize(stringWriter, obj);
			return stringBuilder.ToString();
		}
		finally
		{
			stringWriter?.Close();
		}
	}
}
