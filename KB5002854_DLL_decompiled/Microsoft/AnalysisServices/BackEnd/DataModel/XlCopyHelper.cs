using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;

namespace Microsoft.AnalysisServices.BackEnd.DataModel;

public class XlCopyHelper
{
	private class RelationshipData
	{
		public DataModelingColumn FromColumn { get; set; }

		public DataModelingColumn ToColumn { get; set; }

		public bool Active { get; set; }
	}

	private IPowerPivotFacade srcFacade;

	private IPowerPivotFacade destFacade;

	private DataModelingSandbox srcSandbox;

	private DataModelingSandbox destSandbox;

	private DataModelingSandboxAmo srcSandboxImpl;

	private DataModelingSandboxAmo destSandboxImpl;

	public XlCopyHelper(IPowerPivotFacade srcFacade, IPowerPivotFacade destFacade)
	{
		TabularNotImplementedException.ThrowIfTabular(srcFacade.Sandbox, "TODO: TMXLNOW: XlCopyHelper");
		TabularNotImplementedException.ThrowIfTabular(destFacade.Sandbox, "TODO: TMXLNOW: XlCopyHelper");
		this.srcFacade = srcFacade;
		this.destFacade = destFacade;
		srcSandbox = srcFacade.Sandbox;
		destSandbox = destFacade.Sandbox;
		srcSandboxImpl = (DataModelingSandboxAmo)srcFacade.Sandbox.Impl;
		destSandboxImpl = (DataModelingSandboxAmo)destFacade.Sandbox.Impl;
	}

	public XlCopyResult Copy(string[] srcTables)
	{
		XlCopyResult result = new XlCopyResult();
		string[] array = new string[srcTables.Count()];
		CopyDataSources(srcTables, result);
		for (int i = 0; i < srcTables.Count(); i++)
		{
			DataModelingTableAmo srcTable = (DataModelingTableAmo)srcSandbox.Tables[srcTables[i]];
			array[i] = CreateTableFromSourceTable(srcTable, result);
		}
		CopyData(srcTables, array, result);
		return result;
	}

	private XlCopyResult CopyData(string[] srcTables, string[] destTables, XlCopyResult result)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(ObjectComparingUtil.NameComparer);
		int i = 0;
		for (int num = srcTables.Count(); i < num; i++)
		{
			dictionary.Add(srcTables[i], destTables[i]);
		}
		CopyRelationships(dictionary);
		CopyMeasures(dictionary, result);
		CopyHierarchies(dictionary);
		destSandbox.UpdateDatabase();
		CopyTableData(dictionary);
		return result;
	}

	private void CopyRelationships(Dictionary<string, string> tableMap)
	{
		List<RelationshipData> list = new List<RelationshipData>();
		foreach (Relationship item in srcSandbox.Relationships.RelationshipCollection)
		{
			DataModelingColumn fromColumn = item.FromColumn;
			DataModelingColumn toColumn = item.ToColumn;
			if (tableMap.ContainsKey(fromColumn.Table.Name) && tableMap.ContainsKey(toColumn.Table.Name))
			{
				DataModelingTable dataModelingTable = destSandbox.Tables[tableMap[fromColumn.Table.Name]];
				DataModelingTable dataModelingTable2 = destSandbox.Tables[tableMap[toColumn.Table.Name]];
				list.Add(new RelationshipData
				{
					FromColumn = dataModelingTable.Columns[fromColumn.Name],
					ToColumn = dataModelingTable2.Columns[toColumn.Name],
					Active = item.Active
				});
			}
		}
		foreach (RelationshipData item2 in list)
		{
			destSandbox.Relationships.AddRelationship(item2.FromColumn, item2.ToColumn, !item2.Active, SandboxUpdateOptions.DeferredUpdate);
		}
	}

	private void CopyMeasures(Dictionary<string, string> tableMap, XlCopyResult result)
	{
		destSandbox.Measures.SuspendUpdate();
		CopyImplicitMeasures(tableMap, result);
		destSandbox.Measures.CopyExplicitMeasures(srcSandbox.Measures, tableMap, result.skippedMeasures);
		destSandbox.Measures.ResumeUpdate(SandboxUpdateOptions.DeferredUpdate);
	}

	private void CopyImplicitMeasures(Dictionary<string, string> tableMap, XlCopyResult result)
	{
		DataModelingSandbox srcSandbox = this.srcSandbox;
		DataModelingSandbox dataModelingSandbox = destSandbox;
		FilteredView<DataModelingImplicitMeasure, DataModelingMeasure> filteredView = new FilteredView<DataModelingImplicitMeasure, DataModelingMeasure>(srcSandbox.Measures, (DataModelingImplicitMeasure measure) => tableMap.ContainsKey(measure.Table) && measure.AggregatedColumn.IsValid(srcSandbox));
		foreach (DataModelingImplicitMeasure item in filteredView)
		{
			string table = tableMap[item.Table];
			string name = item.AggregatedColumn.Resolve(srcSandbox).Name;
			string empty = string.Empty;
			empty = srcFacade.GenerateDefaultImplicitMeasureName(name, item.Aggregation);
			DataModelingImplicitMeasure implicitMeasure = dataModelingSandbox.Measures.GetImplicitMeasure(table, name, item.Aggregation, dataModelingSandbox, new DataModelingImplicitMeasure[0], empty);
			result.srcMeasures.Add(item.Name);
			result.destMeasures.Add(implicitMeasure.Name);
		}
	}

	private void CopyHierarchy(Hierarchy srcHier, Dimension destDimension)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		Hierarchy val = new Hierarchy(((NamedComponent)srcHier).Name);
		((NamedComponent)val).Description = ((NamedComponent)srcHier).Description;
		foreach (Level item in (ModelComponentCollection)srcHier.Levels)
		{
			Level val2 = item;
			Level val3 = new Level(((NamedComponent)val2).Name);
			val3.SourceAttribute = destDimension.Attributes[((NamedComponent)val2.SourceAttribute).ID];
			val.Levels.Add(val3);
		}
		destDimension.Hierarchies.Add(val);
		destSandbox.DeferredUpdates.RegisterDatabase();
	}

	private void CopyHierarchies(Dictionary<string, string> tableMap)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		foreach (KeyValuePair<string, string> item in tableMap)
		{
			Dimension dimension = ((DataModelingTableAmo)srcSandbox.Tables[item.Key]).Dimension;
			Dimension dimension2 = ((DataModelingTableAmo)destSandbox.Tables[item.Value]).Dimension;
			foreach (Hierarchy item2 in (ModelComponentCollection)dimension.Hierarchies)
			{
				Hierarchy srcHier = item2;
				CopyHierarchy(srcHier, dimension2);
			}
		}
	}

	private void CopyTableData(Dictionary<string, string> tableMap)
	{
		foreach (KeyValuePair<string, string> item in tableMap)
		{
			DataModelingTableAmo tableSrc = (DataModelingTableAmo)srcSandbox.Tables[item.Key];
			DataModelingTableAmo tableDest = (DataModelingTableAmo)destSandbox.Tables[item.Value];
			PushedDataTableImplAmo.CopySourceTable(srcSandboxImpl, tableSrc, destSandboxImpl, tableDest);
		}
	}

	private string CreateTableFromSourceTable(DataModelingTableAmo srcTable, XlCopyResult result)
	{
		Dimension dimension = srcTable.Dimension;
		Dimension val = CopyDimension(srcTable, result);
		result.srcModelTables.Add(((NamedComponent)dimension).Name);
		result.destModelTables.Add(((NamedComponent)val).Name);
		if (srcSandboxImpl.GetSchemaTable(srcTable) != null)
		{
			DataTable dataTable = srcSandboxImpl.GetSchemaTable(srcTable).Clone();
			dataTable.TableName = ((NamedComponent)val).ID;
			val.DataSourceView.Schema.Tables.Add(dataTable);
			string dataSourceID = srcTable.Sandbox.GetDataSourceID(srcTable);
			DataWarehouseUtilities.SetProperty(dataTable, DataWarehouseUtilities.ExtendedProperty.DataSourceID, result.DataSourceIDMap[dataSourceID]);
			string property = DataWarehouseUtilities.GetProperty(dataTable, DataWarehouseUtilities.ExtendedProperty.FriendlyName);
			if (string.Equals(property, ((NamedComponent)dimension).Name))
			{
				DataWarehouseUtilities.SetProperty(dataTable, DataWarehouseUtilities.ExtendedProperty.FriendlyName, ((NamedComponent)val).Name);
			}
			string property2 = DataWarehouseUtilities.GetProperty(dataTable, DataWarehouseUtilities.ExtendedProperty.Description);
			if (string.Equals(property2, ((NamedComponent)dimension).Name))
			{
				DataWarehouseUtilities.SetProperty(dataTable, DataWarehouseUtilities.ExtendedProperty.Description, ((NamedComponent)val).Name);
			}
			CopyDimensionAttributes(dataTable, val, srcTable);
		}
		else
		{
			CopyInternalBasedDimensionAttributes(val, srcTable);
		}
		CopyMeasureGroup(srcTable, val, result);
		destSandbox.Refresh();
		DataModelingTable dataModelingTable = destSandbox.Tables[((NamedComponent)val).Name];
		return dataModelingTable.Name;
	}

	private void CopyDimensionAttributes(DataTable dataTable, Dimension destDim, DataModelingTableAmo srcTable)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		DataModelingCube.AddRowNumberAttribute(dataTable, destDim);
		foreach (DimensionAttribute item in (ModelComponentCollection)srcTable.Dimension.Attributes)
		{
			DimensionAttribute val = item;
			if ((int)val.Type == 237)
			{
				continue;
			}
			DimensionAttribute val2 = val.Clone();
			val2.NameColumn = null;
			val2.KeyColumns.Clear();
			foreach (DataItem item2 in (IEnumerable)val.KeyColumns)
			{
				DataItem val3 = item2;
				if (val3.Source is ColumnBinding)
				{
					val2.KeyColumns.Add(DataModelingUtility.CopyBindingForExcel(val3, dataTable));
				}
				else
				{
					val2.KeyColumns.Add(val3.Clone());
				}
			}
			destDim.Attributes.Add(val2);
		}
		DataModelingUtility.AddRelationships(destDim, 1103);
	}

	private void CopyInternalBasedDimensionAttributes(Dimension destDim, DataModelingTableAmo srcTable)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		foreach (DimensionAttribute item in (ModelComponentCollection)srcTable.Dimension.Attributes)
		{
			DimensionAttribute val = item;
			DimensionAttribute val2 = val.Clone();
			destDim.Attributes.Add(val2);
		}
	}

	private void CopyDataSources(string[] srcTables, XlCopyResult result)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		List<DataSource> list = new List<DataSource>();
		destSandboxImpl.EnsureCube();
		foreach (string name in srcTables)
		{
			DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)srcSandbox.Tables[name];
			string dataSourceID = dataModelingTableAmo.Sandbox.GetDataSourceID(dataModelingTableAmo);
			if (!string.IsNullOrEmpty(dataSourceID))
			{
				DataSource item = srcSandboxImpl.Database.DataSources[dataSourceID];
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			foreach (Partition item3 in (ModelComponentCollection)dataModelingTableAmo.MeasureGroup.Partitions)
			{
				Partition val = item3;
				if (val.Source is QueryBinding)
				{
					QueryBinding val2 = (QueryBinding)val.Source;
					DataSource item2 = srcSandboxImpl.Database.DataSources[val2.DataSourceID];
					if (!list.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
		}
		foreach (DataSource item4 in list)
		{
			DataSource val3 = item4.Clone();
			string text = (((NamedComponent)val3).ID = Guid.NewGuid().ToString());
			string dataSourceID2 = text;
			((NamedComponent)val3).Name = destFacade.CreateValidConnectionName(((NamedComponent)val3).Name, destSandbox);
			result.DataSourceIDMap.Add(((NamedComponent)item4).ID, ((NamedComponent)val3).ID);
			destSandboxImpl.Database.DataSources.Add(val3);
			if (!destSandboxImpl.TryGetDataSourceView(out var dataSourceViewID))
			{
				dataSourceViewID = destSandboxImpl.CreateDataSourceView(dataSourceID2, updateMetaData: false);
			}
			if (destSandboxImpl.Cube.Source == null)
			{
				destSandboxImpl.Cube.Source = new DataSourceViewBinding(dataSourceViewID);
			}
		}
	}

	private Dimension CopyDimension(DataModelingTableAmo srcTable, XlCopyResult result)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		Database database = destSandboxImpl.Database;
		string newName = ((NamedComponentCollection)database.Dimensions).GetNewName(srcTable.Name);
		string newID = ((NamedComponentCollection)database.Dimensions).GetNewID(srcTable.Name + "-" + Guid.NewGuid().ToString());
		Dimension val = database.Dimensions.Add(newName, newID);
		Dimension dimension = srcTable.Dimension;
		val.Type = dimension.Type;
		val.StorageMode = dimension.StorageMode;
		val.UnknownMember = dimension.UnknownMember;
		val.UnknownMemberName = dimension.UnknownMemberName;
		val.ErrorConfiguration = dimension.ErrorConfiguration.Clone();
		if (destSandboxImpl.TryGetDataSourceView(out var dataSourceViewID))
		{
			val.Source = (Binding)new DataSourceViewBinding(dataSourceViewID);
		}
		((ModelComponent)dimension).Annotations.CopyTo(((ModelComponent)val).Annotations);
		return val;
	}

	private void CopyMeasureGroup(DataModelingTableAmo srcTable, Dimension destDim, XlCopyResult result)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected O, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected O, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected O, but got Unknown
		string newName = ((NamedComponentCollection)destSandboxImpl.Cube.MeasureGroups).GetNewName(((NamedComponent)destDim).Name);
		string newID = ((NamedComponentCollection)destSandboxImpl.Cube.MeasureGroups).GetNewID(((NamedComponent)destDim).ID);
		MeasureGroup val = destSandboxImpl.Cube.MeasureGroups.Add(newName, newID);
		MeasureGroup measureGroup = srcTable.MeasureGroup;
		((ModelComponent)measureGroup).Annotations.CopyTo(((ModelComponent)val).Annotations);
		val.StorageMode = measureGroup.StorageMode;
		val.ErrorConfiguration = measureGroup.ErrorConfiguration.Clone();
		Measure val2 = DataModelingCube.AddDefaultMeasure(val);
		val2.Source = DataModelingCube.GetBindableDataItem("TableID");
		DataColumn keyColumn = null;
		if ((int)destDim.KeyAttribute.Type != 237 && srcTable.Columns[((NamedComponent)destDim.KeyAttribute).ID].DataType == OleDbType.Date)
		{
			keyColumn = new DataColumn(((NamedComponent)destDim.KeyAttribute).ID, typeof(DateTime));
		}
		DataModelingCube.AddDimensionToMeasureGroup(destSandboxImpl.Cube, destDim, val, ((NamedComponent)destDim).Name, keyColumn);
		CubeDimension val3 = srcSandboxImpl.Cube.Dimensions[((NamedComponent)srcTable.Dimension).ID];
		CubeDimension val4 = destSandboxImpl.Cube.Dimensions[((NamedComponent)destDim).ID];
		val4.Visible = val3.Visible;
		((ModelComponent)val3).Annotations.CopyTo(((ModelComponent)val4).Annotations);
		foreach (Partition item in (ModelComponentCollection)measureGroup.Partitions)
		{
			Partition val5 = item;
			Partition val6 = val.Partitions.Add(((NamedComponent)destDim).Name, ((NamedComponent)destDim).ID);
			val6.CurrentStorageMode = val5.CurrentStorageMode;
			val6.StorageMode = val5.StorageMode;
			val6.DirectQueryUsage = val5.DirectQueryUsage;
			if (val5.ErrorConfiguration != null)
			{
				val6.ErrorConfiguration = val5.ErrorConfiguration.Clone();
			}
			if (val5.Source != null)
			{
				val6.Source = (TabularBinding)((Binding)val5.Source).Clone();
				if (val6.Source is QueryBinding)
				{
					QueryBinding val7 = (QueryBinding)val6.Source;
					QueryBinding val8 = (QueryBinding)val5.Source;
					val7.DataSourceID = result.DataSourceIDMap[val8.DataSourceID];
				}
				else if (val6.Source is TableBinding)
				{
					TableBinding val9 = (TableBinding)val6.Source;
					TableBinding val10 = (TableBinding)val5.Source;
					val9.DataSourceID = result.DataSourceIDMap[val10.DataSourceID];
				}
			}
			foreach (Annotation item2 in (IEnumerable)((ModelComponent)val5).Annotations)
			{
				Annotation val11 = item2;
				((ModelComponent)val6).Annotations.Add(val11.Name, (val11.Value == null) ? null : val11.Value.Value);
			}
		}
	}
}
