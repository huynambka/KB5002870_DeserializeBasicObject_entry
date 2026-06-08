using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingTableCollectionAmo : DataModelingTable.DataModelingTableCollection
{
	private DataModelingSandboxAmo sandboxImpl;

	private Dictionary<string, DataModelingTable> mapById;

	private object mapByIdLock = new object();

	public override DataModelingTable this[string name]
	{
		get
		{
			lock (mapByIdLock)
			{
				foreach (DataModelingTable value in mapById.Values)
				{
					if (string.Compare(value.Name, name, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return value;
					}
				}
			}
			return null;
		}
	}

	public override int Count
	{
		get
		{
			lock (mapByIdLock)
			{
				return mapById.Count;
			}
		}
	}

	public DataModelingTableCollectionAmo(DataModelingSandboxAmo sandboxImpl)
	{
		Util.DebugVerify(sandboxImpl != null);
		this.sandboxImpl = sandboxImpl;
		sandbox = sandboxImpl.Sandbox;
		mapById = new Dictionary<string, DataModelingTable>(StringComparer.OrdinalIgnoreCase);
		Refresh(refreshPartitions: false);
	}

	public override DataModelingTable GetTableByID(string tableId)
	{
		DataModelingTable value = null;
		lock (mapByIdLock)
		{
			if (string.IsNullOrEmpty(tableId) || !mapById.TryGetValue(tableId, out value))
			{
				return null;
			}
			return value;
		}
	}

	public override string GetNewName(string name)
	{
		return ((NamedComponentCollection)sandboxImpl.Database.Dimensions).GetNewName(name);
	}

	public override string GetSyntacticallyValidName(string name)
	{
		return Utils.GetSyntacticallyValidName(name, typeof(Dimension));
	}

	protected override void Refresh(bool refreshPartitions)
	{
		lock (mapByIdLock)
		{
			Dictionary<string, DataModelingTable> oldMap = new Dictionary<string, DataModelingTable>(mapById, StringComparer.OrdinalIgnoreCase);
			mapById.Clear();
			foreach (DataModelingTable item in ReadTables(refreshPartitions, oldMap))
			{
				Add(item);
			}
		}
	}

	private IEnumerable<DataModelingTable> ReadTables(bool refreshPartitions, Dictionary<string, DataModelingTable> oldMap)
	{
		if (sandboxImpl.Cube == null)
		{
			yield break;
		}
		foreach (MeasureGroup item in (ModelComponentCollection)sandboxImpl.Cube.MeasureGroups)
		{
			MeasureGroup measureGroup = item;
			if (oldMap.TryGetValue(((NamedComponent)measureGroup).ID, out var table))
			{
				((DataModelingTableAmo)table).Refresh(measureGroup);
			}
			else
			{
				table = new DataModelingTableAmo(sandboxImpl, measureGroup);
				if (refreshPartitions)
				{
					table.RefreshPartition();
				}
			}
			yield return table;
		}
	}

	public override void Add(DataModelingTable item)
	{
		lock (mapByIdLock)
		{
			mapById.Add(item.Id, item);
		}
	}

	protected override void RemoveFromModel(DataModelingTable item, SandboxUpdateOptions updateOptions)
	{
		Cube cube = sandboxImpl.Cube;
		DataSourceView val = null;
		string id = item.Id;
		if (cube.Dimensions.Contains(id))
		{
			CubeDimension val2 = cube.Dimensions[id];
			if (val2 != null && val2.Dimension.DataSourceView != null)
			{
				string iD = ((NamedComponent)val2.Dimension.DataSourceView).ID;
				if (sandboxImpl.Database.DataSourceViews.Contains(iD))
				{
					val = sandboxImpl.Database.DataSourceViews[iD];
					Binding source = val2.Dimension.Source;
					DsvTableBinding val3 = (DsvTableBinding)(object)((source is DsvTableBinding) ? source : null);
					if (val3 != null)
					{
						val.Schema.Tables.Remove(val3.TableID);
						if (updateOptions == SandboxUpdateOptions.Default)
						{
							sandboxImpl.UpdateServerObject((MajorObject)(object)val, (UpdateOptions)0);
						}
					}
					else if (val.Schema.Tables.Contains(id))
					{
						val.Schema.Tables.Remove(id);
						if (updateOptions == SandboxUpdateOptions.Default)
						{
							sandboxImpl.UpdateServerObject((MajorObject)(object)val, (UpdateOptions)0);
						}
					}
				}
			}
		}
		cube.Dimensions.Remove(item.Id);
		cube.MeasureGroups.Remove(item.Id);
		sandboxImpl.UpdateServerObject((MajorObject)(object)cube, (UpdateOptions)1);
		if (((ModelComponentCollection)cube.MeasureGroups).Count == 0)
		{
			sandboxImpl.DeleteServerObject((MajorObject)(object)cube);
		}
		else if (val != null && val.Schema.Tables.Count == 0 && ((ModelComponentCollection)cube.Dimensions).Count > 0)
		{
			cube.Source = null;
			sandboxImpl.UpdateServerObject((MajorObject)(object)cube, (UpdateOptions)0);
		}
		sandboxImpl.DeleteServerObject((MajorObject)(object)((DataModelingTableAmo)item).Dimension);
		if (val != null && val.Schema.Tables.Count == 0)
		{
			sandboxImpl.DeleteServerObject((MajorObject)(object)val);
		}
		lock (mapByIdLock)
		{
			mapById.Remove(item.Id);
		}
	}

	public override IEnumerator<DataModelingTable> GetEnumerator()
	{
		return mapById.Values.GetEnumerator();
	}
}
