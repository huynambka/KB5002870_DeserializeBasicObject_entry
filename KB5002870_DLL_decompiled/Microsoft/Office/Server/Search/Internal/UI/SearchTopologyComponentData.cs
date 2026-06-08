using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Office.Server.Search.Administration.Topology;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal class SearchTopologyComponentData
{
	internal const string DataColumnNameAdminComponentState = "adminComponentState";

	internal const string DataColumnNameCrawlComponentState = "crawlComponentState";

	internal const string DataColumnNameContentProcessingComponentState = "contentProcessingComponentState";

	internal const string DataColumnNameAnalyticsProcessingComponentState = "analyticsProcessingComponentState";

	internal const string DataColumnNameQueryProcessingComponentState = "queryProcessingComponentState";

	internal const string DataColumnNameIndexComponentState = "indexComponent{0}State";

	internal const string DataColumnNameAdminCount = "adminCount";

	internal const string DataColumnNameCrawlerCount = "crawlerCount";

	internal const string DataColumnNameContentProcessingCount = "contentProcessingCount";

	internal const string DataColumnNameAnalyticsProcessingCount = "analyticsProcessingEngineCount";

	internal const string DataColumnNameQueryProcessingCount = "queryProcessingCount";

	internal const string DataColumnNameIndexPartitionCount = "indexPartition{0}Count";

	internal const string DataColumnNameServerName = "ServerName";

	private readonly IEnumerable<ISearchComponent> searchComponents;

	private readonly DataTable topologyComponentDataTable;

	private IDictionary<Guid, HealthCheckState> componentStateMapping;

	internal DataTable ComponentDataTable => topologyComponentDataTable;

	internal SearchTopologyComponentData(IEnumerable<ISearchComponent> searchComponents, IDictionary<Guid, HealthCheckState> componentStateMapping)
	{
		this.searchComponents = searchComponents;
		topologyComponentDataTable = new DataTable();
		topologyComponentDataTable.Locale = CultureInfo.InvariantCulture;
		this.componentStateMapping = componentStateMapping;
	}

	internal static uint GetMaximumIndexPartitionOrdinal(IEnumerable<ISearchComponent> components)
	{
		IEnumerable<IndexComponent> source = components.OfType<IndexComponent>();
		if (source.Any())
		{
			return source.Max((IndexComponent indexComponent) => indexComponent.IndexPartitionOrdinal);
		}
		return 1u;
	}

	internal void PopulateComponentColumns()
	{
		topologyComponentDataTable.Columns.Add(new DataColumn("ServerName", typeof(string)));
		CreateComponentDataColumn("adminCount", "adminComponentState");
		CreateComponentDataColumn("crawlerCount", "crawlComponentState");
		CreateComponentDataColumn("contentProcessingCount", "contentProcessingComponentState");
		CreateComponentDataColumn("analyticsProcessingEngineCount", "analyticsProcessingComponentState");
		CreateComponentDataColumn("queryProcessingCount", "queryProcessingComponentState");
		LoadDataTableWithComponentData();
	}

	internal void PopulateIndexPartitionColumns()
	{
		for (uint num = 0u; num <= GetMaximumIndexPartitionOrdinal(searchComponents); num++)
		{
			string columnName = $"indexPartition{num}Count";
			string columnName2 = $"indexComponent{num}State";
			topologyComponentDataTable.Columns.Add(new DataColumn(columnName, typeof(uint))
			{
				DefaultValue = 0
			});
			topologyComponentDataTable.Columns.Add(new DataColumn(columnName2, typeof(HealthCheckState))
			{
				DefaultValue = (object)(HealthCheckState)0
			});
		}
		LoadDataTableWithIndexPartitionData();
	}

	private void CreateComponentDataColumn(string columnNameComponentCount, string columnNameComponentState)
	{
		topologyComponentDataTable.Columns.Add(new DataColumn(columnNameComponentCount, typeof(uint))
		{
			DefaultValue = 0
		});
		topologyComponentDataTable.Columns.Add(new DataColumn(columnNameComponentState, typeof(HealthCheckState))
		{
			DefaultValue = (object)(HealthCheckState)0
		});
	}

	private void LoadDataTableWithComponentData()
	{
		foreach (ISearchComponent item in searchComponents.Where((ISearchComponent component) => component.GetType() != typeof(IndexComponent)))
		{
			DataRow[] array = topologyComponentDataTable.Select(string.Format("{0} = '{1}'", "ServerName", item.ServerName));
			if (array.Any())
			{
				SetDataRowValues(array[0], item);
				continue;
			}
			DataRow dataRow = topologyComponentDataTable.NewRow();
			topologyComponentDataTable.Rows.Add(dataRow);
			dataRow["ServerName"] = item.ServerName;
			SetDataRowValues(dataRow, item);
		}
	}

	private void LoadDataTableWithIndexPartitionData()
	{
		foreach (IndexComponent item in searchComponents.OfType<IndexComponent>())
		{
			DataRow[] array = topologyComponentDataTable.Select(string.Format("{0} = '{1}'", "ServerName", ((ISearchComponent)item).ServerName));
			if (array.Any())
			{
				SetIndexPartitionValues(array[0], item);
				continue;
			}
			DataRow dataRow = topologyComponentDataTable.NewRow();
			topologyComponentDataTable.Rows.Add(dataRow);
			dataRow["ServerName"] = ((ISearchComponent)item).ServerName;
			SetIndexPartitionValues(dataRow, item);
		}
	}

	private void SetDataRowValues(DataRow topologyServerDataRow, ISearchComponent searchComponent)
	{
		if (searchComponent is AdminComponent)
		{
			SetDataCellValues(searchComponent.ComponentId, topologyServerDataRow, "adminComponentState", "adminCount");
		}
		else if (searchComponent is CrawlComponent)
		{
			SetDataCellValues(searchComponent.ComponentId, topologyServerDataRow, "crawlComponentState", "crawlerCount");
		}
		else if (searchComponent is QueryProcessingComponent)
		{
			SetDataCellValues(searchComponent.ComponentId, topologyServerDataRow, "queryProcessingComponentState", "queryProcessingCount");
		}
		else if (searchComponent is ContentProcessingComponent)
		{
			SetDataCellValues(searchComponent.ComponentId, topologyServerDataRow, "contentProcessingComponentState", "contentProcessingCount");
		}
		else if (searchComponent is AnalyticsProcessingComponent)
		{
			SetDataCellValues(searchComponent.ComponentId, topologyServerDataRow, "analyticsProcessingComponentState", "analyticsProcessingEngineCount");
		}
	}

	private void SetIndexPartitionValues(DataRow topologyServerDataRow, ISearchComponent searchComponent)
	{
		IndexComponent indexComponent = (IndexComponent)searchComponent;
		string counterDataColumnName = $"indexPartition{indexComponent.IndexPartitionOrdinal}Count";
		string stateDataColumnName = $"indexComponent{indexComponent.IndexPartitionOrdinal}State";
		SetDataCellValues(searchComponent.ComponentId, topologyServerDataRow, stateDataColumnName, counterDataColumnName);
	}

	private void SetDataCellValues(Guid componentId, DataRow serverDataRow, string stateDataColumnName, string counterDataColumnName)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		uint num = (uint)serverDataRow[counterDataColumnName];
		serverDataRow[counterDataColumnName] = ++num;
		HealthCheckState val = (HealthCheckState)serverDataRow[stateDataColumnName];
		if (!componentStateMapping.TryGetValue(componentId, out var value))
		{
			value = (HealthCheckState)0;
		}
		if (num == 1)
		{
			serverDataRow[stateDataColumnName] = value;
		}
		else if (val != value)
		{
			serverDataRow[stateDataColumnName] = (object)(HealthCheckState)2;
		}
		else if (val == value)
		{
			serverDataRow[stateDataColumnName] = value;
		}
	}
}
