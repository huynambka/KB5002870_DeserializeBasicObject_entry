using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingColumnCollectionAmo : DataModelingColumnCollection
{
	private Dictionary<string, DataModelingColumn> idColumnDict;

	private List<DataModelingColumn> columnList;

	private Dictionary<string, DataModelingColumn> nameColumnDict;

	private bool disposed;

	private List<IDataModelingColumn> viewList;

	public override DataModelingColumn this[int index] => columnList[index];

	public override DataModelingColumn this[string name]
	{
		get
		{
			DataModelingColumn value = null;
			if (nameColumnDict.TryGetValue(name, out value))
			{
				return value;
			}
			return null;
		}
	}

	internal new DataModelingTableAmo Table => (DataModelingTableAmo)base.Table;

	internal DataModelingSandbox Sandbox => Table.Sandbox;

	internal DataModelingSandboxAmo SandboxImpl => Table.SandboxImpl;

	public override IList<IDataModelingColumn> ColumnsView => viewList;

	public override int Count => columnList.Count;

	public DataModelingColumnCollectionAmo(DataModelingTable table)
		: base(table)
	{
		idColumnDict = new Dictionary<string, DataModelingColumn>(StringComparer.OrdinalIgnoreCase);
		columnList = new List<DataModelingColumn>();
		viewList = new List<IDataModelingColumn>();
		nameColumnDict = new Dictionary<string, DataModelingColumn>();
		LoadColumns();
	}

	public override DataModelingColumn GetByID(string columnId)
	{
		if (string.IsNullOrEmpty(columnId) || !idColumnDict.ContainsKey(columnId))
		{
			return null;
		}
		return idColumnDict[columnId];
	}

	public override string GetNewName(string name)
	{
		throw new NotSupportedException();
	}

	public static DataModelingColumnAmo CreateColumn(DimensionAttribute attribute, DataModelingTableAmo tableInput)
	{
		bool isCalculated = DataModelingColumnAmo.IsAttributeCalculated(attribute);
		DataModelingColumnAmo dataModelingColumnAmo = new DataModelingColumnAmo(tableInput, ((NamedComponent)attribute).ID, isCalculated, isNewCalculated: false);
		dataModelingColumnAmo.Refresh();
		return dataModelingColumnAmo;
	}

	public override void RefreshFromMetadata()
	{
	}

	public override void ColumnRenamed(string oldName, string value)
	{
		if (!string.IsNullOrEmpty(oldName))
		{
			DataModelingColumn value2 = null;
			if (nameColumnDict.TryGetValue(oldName, out value2))
			{
				nameColumnDict.Remove(oldName);
			}
			if (!string.IsNullOrEmpty(value))
			{
				nameColumnDict[value] = value2;
			}
		}
	}

	private void AddColumn(DataModelingColumn column)
	{
		idColumnDict.Add(column.Id, column);
		columnList.Add(column);
		if (!column.IsRowNumber)
		{
			viewList.Add(column);
		}
		nameColumnDict.Add(column.Name, column);
	}

	protected override void RemoveFromCollection(DataModelingColumn column)
	{
		idColumnDict.Remove(column.Id);
		columnList.Remove(column);
		if (!column.IsRowNumber)
		{
			viewList.Remove(column);
		}
		nameColumnDict.Remove(column.Name);
	}

	protected override void RemoveAfterFailedAdd(DataModelingColumn column)
	{
		string name = column.Name;
		base.RemoveAfterFailedAdd(column);
		Table.Dimension.Attributes.Remove(column.Id);
		idColumnDict.Remove(column.Id);
		columnList.Remove(column);
		if (!column.IsRowNumber)
		{
			viewList.Remove(column);
		}
		nameColumnDict.Remove(name);
	}

	private void LoadColumns()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Dimension dimension = Table.Dimension;
		if (dimension == null)
		{
			return;
		}
		foreach (DimensionAttribute item2 in (ModelComponentCollection)dimension.Attributes)
		{
			DimensionAttribute attribute = item2;
			DataModelingColumn item = CreateColumn(attribute, Table);
			Add(item);
		}
	}

	public override void Add(DataModelingColumn item)
	{
		AddColumn(item);
	}

	public override void Clear()
	{
		idColumnDict.Clear();
		columnList.Clear();
		viewList.Clear();
		nameColumnDict.Clear();
	}

	protected override void RemoveFromSandboxAndMetadata(DataModelingColumn column)
	{
		RemoveDSVColumn((DataModelingColumnAmo)column);
		RemoveFromSandbox(column);
		Table.Dimension.Attributes.Remove(column.Id);
		Table.CubeDimension.Attributes.Remove(column.Id);
		SandboxImpl.UpdateServerObject((MajorObject)(object)Table.Dimension, (UpdateOptions)1);
		SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube, (UpdateOptions)1);
	}

	public override bool Remove(IEnumerable<DataModelingColumn> items)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		bool result = base.Remove(items);
		if (!DataModelingSandbox.IsCalledFromExcel && ((ModelComponentCollection)Table.Dimension.Attributes).Count == 1 && (int)Table.Dimension.Attributes[0].Type == 237)
		{
			Sandbox.CommitUpdates();
			Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Delete, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
			{
				((ProcessableMajorObject)Table.Dimension).Process((ProcessType)6);
			});
		}
		return result;
	}

	private void RemoveDSVColumn(DataModelingColumnAmo column)
	{
		Binding source = column.Table.Dimension.Source;
		DsvTableBinding val = (DsvTableBinding)(object)((source is DsvTableBinding) ? source : null);
		Binding source2 = column.Attribute.KeyColumns[0].Source;
		ColumnBinding val2 = (ColumnBinding)(object)((source2 is ColumnBinding) ? source2 : null);
		if (val != null && val2 != null)
		{
			SandboxImpl.TryGetDataSourceView(out var dataSourceViewID);
			DataSourceView val3 = SandboxImpl.Database.DataSourceViews[dataSourceViewID];
			DataTable dataTable = val3.Schema.Tables[val.TableID];
			dataTable.Columns.Remove(val2.ColumnID);
			if (!DataModelingSandbox.IsCalledFromExcel)
			{
				SandboxImpl.UpdateServerObject((MajorObject)(object)val3);
			}
			else
			{
				Sandbox.DeferredUpdates.RegisterDatabase();
			}
		}
	}

	public override IEnumerator<DataModelingColumn> GetEnumerator()
	{
		return columnList.GetEnumerator();
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				if (idColumnDict != null)
				{
					idColumnDict.Clear();
				}
				if (nameColumnDict != null)
				{
					nameColumnDict.Clear();
				}
				if (columnList != null)
				{
					columnList.Clear();
				}
				if (viewList != null)
				{
					viewList.Clear();
				}
			}
			disposed = true;
		}
		base.Dispose(disposing);
	}
}
