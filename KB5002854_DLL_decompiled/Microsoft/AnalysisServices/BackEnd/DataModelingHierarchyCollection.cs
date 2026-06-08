using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingHierarchyCollection : DataModelingObjectCollection<DataModelingHierarchy>
{
	private const string EMPTY_HIERARCHY_NAMES = "UnnamedHierarchies";

	private const string NODE_HIERARCHY_NAME_COLLECTION = "HierarchyNames";

	private const string NODE_HIERARCHY_NAME = "Value";

	private DataModelingTable table;

	internal DataModelingTable Table => table;

	public DataModelingHierarchyCollection(DataModelingSandbox sandboxInput, DataModelingTable tableInput)
		: base(sandboxInput)
	{
		table = tableInput;
		base.Sandbox.SuspendImpact();
		Load();
		base.Sandbox.ResumeImpact();
	}

	protected override void WriteToServer(bool updateAmo)
	{
		if (base.Sandbox.IsEmpty)
		{
			return;
		}
		IEnumerable<string> enumerable = this.Select((DataModelingHierarchy h) => h.Name);
		foreach (string name in enumerable)
		{
			Func<string, bool> predicate = (string n) => string.CompareOrdinal(n, name) == 0;
			if (enumerable.Where(predicate).Count() > 1)
			{
				throw new InvalidOperationException(StorageSR.DuplicateHierarchyName(name));
			}
		}
		int clientCompatLevel = base.Sandbox.ClientCompatLevel;
		IWriter<ICollection<DataModelingHierarchy>, DataModelingHierarchy> hierarchyCollectionWriter = DMHierarchyReaderWriterFactory.GetHierarchyCollectionWriter(Table, clientCompatLevel, (CompatibilityType)0);
		hierarchyCollectionWriter.WriteToServer(this, base.Sandbox);
	}

	protected override IEnumerable<DataModelingHierarchy> ReadFromServer()
	{
		IReader<DataModelingHierarchyCollection, DataModelingHierarchy> hierarchyCollectionReader = DMHierarchyReaderWriterFactory.GetHierarchyCollectionReader(base.Sandbox, (CompatibilityType)0);
		return hierarchyCollectionReader.ReadFromServer(this, base.Sandbox);
	}

	protected override void OnItemAdded(DataModelingHierarchy newItem)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		base.Sandbox.RegisterImpactCreate(new ObjectPath(new string[4] { "Tables", table.Name, "Hierarchies", newItem.Name }));
		base.OnItemAdded(newItem);
	}

	protected override void OnItemRemoved(DataModelingHierarchy item)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		base.Sandbox.RegisterImpactDelete(new ObjectPath(new string[4] { "Tables", table.Name, "Hierarchies", item.Name }));
		if (item.TabularHierarchy != null && ((NamedMetadataObjectCollection<Hierarchy, Table>)(object)item.TabularHierarchy.Table.Hierarchies).ContainsName(item.Name))
		{
			((NamedMetadataObjectCollection<Hierarchy, Table>)(object)item.TabularHierarchy.Table.Hierarchies).Remove(item.Name);
		}
		foreach (DataModelingPerspective item2 in base.Sandbox.Perspectives.Where((DataModelingPerspective p) => p.Contains(item)))
		{
			item2.Remove(item);
		}
		base.OnItemRemoved(item);
	}

	protected override void OnItemPropertyChanged(DataModelingHierarchy item, PropertyValueChangedEventArgs e)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00d4: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => item.Name))) == 0)
		{
			base.Sandbox.RegisterImpactMove(new ObjectPath(new string[4]
			{
				"Tables",
				table.Name,
				"Hierarchies",
				(string)e.OldValue
			}), new ObjectPath(new string[4] { "Tables", table.Name, "Hierarchies", item.Name }));
			base.OnItemPropertyChanged(item, e);
			return;
		}
		string text = null;
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => item.Description))) == 0)
		{
			text = "Description";
		}
		if (string.IsNullOrEmpty(text))
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[4] { "Tables", table.Name, "Hierarchies", item.Name }));
		}
		else
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", table.Name, "Hierarchies", item.Name, text }));
		}
		base.OnItemPropertyChanged(item, e);
	}

	public bool ContainsName(string hierarchyName)
	{
		if (string.IsNullOrEmpty(hierarchyName))
		{
			return false;
		}
		using (IEnumerator<DataModelingHierarchy> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataModelingHierarchy current = enumerator.Current;
				if (string.Compare(current.Name, hierarchyName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void UpdateTableName(string oldName, string newName)
	{
		SuspendUpdate();
		using (IEnumerator<DataModelingHierarchy> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataModelingHierarchy current = enumerator.Current;
				if (string.CompareOrdinal(current.TableName, oldName) == 0)
				{
					current.TableName = newName;
				}
			}
		}
		ResumeUpdate(SandboxUpdateOptions.DeferredUpdate);
	}

	internal void RemoveLevelsInvolving(DataModelingColumn modelingColumn)
	{
		ColumnRef columnRef = new ColumnRef(modelingColumn);
		Dictionary<DataModelingHierarchy, List<DataModelingHierarchyLevel>> dictionary = new Dictionary<DataModelingHierarchy, List<DataModelingHierarchyLevel>>();
		using (IEnumerator<DataModelingHierarchy> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataModelingHierarchy current = enumerator.Current;
				foreach (DataModelingHierarchyLevel level in current.Levels)
				{
					if (columnRef == level.ColumnRef)
					{
						List<DataModelingHierarchyLevel> value = null;
						if (!dictionary.TryGetValue(current, out value))
						{
							value = new List<DataModelingHierarchyLevel>();
						}
						value.Add(level);
						dictionary[current] = value;
					}
				}
			}
		}
		foreach (DataModelingHierarchy key in dictionary.Keys)
		{
			foreach (DataModelingHierarchyLevel item in dictionary[key])
			{
				key.RemoveLevel(item);
			}
		}
	}
}
