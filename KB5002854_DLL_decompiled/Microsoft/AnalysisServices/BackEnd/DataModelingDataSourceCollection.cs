using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingDataSourceCollection : ICollection<DataModelingDataSource>, IEnumerable<DataModelingDataSource>, IEnumerable, IDisposable
{
	private readonly DataModelingSandbox sandbox;

	private Dictionary<string, DataModelingDataSource> mapById;

	private Dictionary<string, DataModelingDataSource> mapByName;

	private List<DataModelingDataSource> dataSourceList;

	private ISandboxDataSourceHandler handler;

	private bool disposed;

	public DataModelingDataSource this[int index] => dataSourceList[index];

	public DataModelingDataSource this[string name]
	{
		get
		{
			if (mapByName.TryGetValue(name, out var value))
			{
				return value;
			}
			return null;
		}
	}

	public int Count => dataSourceList.Count;

	public bool IsReadOnly => false;

	public DataModelingDataSourceCollection(DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
		dataSourceList = new List<DataModelingDataSource>();
		if (sandbox.IsTabularMetadata)
		{
			handler = new SandboxDataSourceHandlerTabular();
		}
		else
		{
			handler = new SandboxDataSourceHandlerUdm();
		}
		Refresh();
	}

	internal void OnRename(DataModelingDataSource ds, string newName)
	{
		Util.DebugVerify(mapById[ds.ID] == ds);
		Util.DebugVerify(mapByName[ds.Name] == ds);
		mapByName.Remove(ds.Name);
		mapByName.Add(newName, ds);
		if (ds is DataModelingDataSourceTabular)
		{
			mapById.Remove(ds.ID);
			mapById.Add(newName, ds);
		}
	}

	internal bool ContainsID(string id)
	{
		return GetDataSourceByID(id) != null;
	}

	internal DataModelingDataSource GetDataSourceByID(string id)
	{
		if (mapById.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	internal void Refresh()
	{
		lock (this)
		{
			Dictionary<string, DataModelingDataSource> oldMap = mapById;
			mapById = new Dictionary<string, DataModelingDataSource>(StringComparer.Ordinal);
			mapByName = new Dictionary<string, DataModelingDataSource>(StringComparer.InvariantCultureIgnoreCase);
			dataSourceList.Clear();
			foreach (DataModelingDataSource item in handler.ReadDataSources(sandbox, oldMap))
			{
				Add(item);
			}
		}
	}

	internal DataModelingDataSource Add(DataSource amoDataSource)
	{
		DataModelingDataSource dataModelingDataSource = new DataModelingDataSourceAmo((DataModelingSandboxAmo)sandbox.Impl, amoDataSource);
		Add(dataModelingDataSource);
		return dataModelingDataSource;
	}

	internal DataModelingDataSource Add(DataSource tomDataSource)
	{
		DataModelingDataSource dataModelingDataSource = new DataModelingDataSourceTabular((DataModelingSandboxTabular)sandbox.Impl, tomDataSource);
		Add(dataModelingDataSource);
		return dataModelingDataSource;
	}

	internal void RemoveFromCollection(string dataSourceID)
	{
		if (mapById.TryGetValue(dataSourceID, out var value))
		{
			dataSourceList.Remove(value);
			mapById.Remove(dataSourceID);
			mapByName.Remove(value.Name);
		}
	}

	public void Add(DataModelingDataSource dataSource)
	{
		dataSourceList.Add(dataSource);
		mapById[dataSource.ID] = dataSource;
		mapByName[dataSource.Name] = dataSource;
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	public bool Contains(DataModelingDataSource dataSource)
	{
		if (dataSource != null && mapByName.TryGetValue(dataSource.Name, out var value))
		{
			return value == dataSource;
		}
		return false;
	}

	public void CopyTo(DataModelingDataSource[] array, int arrayIndex)
	{
		dataSourceList.CopyTo(array, arrayIndex);
	}

	public bool Remove(DataModelingDataSource item)
	{
		return sandbox.DeleteDataSource(item.ID);
	}

	public IEnumerator<DataModelingDataSource> GetEnumerator()
	{
		return dataSourceList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return dataSourceList.GetEnumerator();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && dataSourceList != null)
			{
				dataSourceList.Clear();
				dataSourceList = null;
			}
			disposed = true;
		}
	}
}
