using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class TabularObjectCollectionImpl<TOMItem, TOMParent, DataModelingObject> where TOMItem : NamedMetadataObject where TOMParent : MetadataObject where DataModelingObject : ITabularDataModelingObject<TOMItem>
{
	private ITabularDataModelingObjectCollection<TOMItem, DataModelingObject> parentColl;

	private NamedMetadataObjectCollection<TOMItem, TOMParent> tabularCollection;

	private DataModelingSandboxTabular sandbox;

	private List<DataModelingObject> list;

	public DataModelingObject this[int index] => list[index];

	public int Count => list.Count;

	public TabularObjectCollectionImpl(ITabularDataModelingObjectCollection<TOMItem, DataModelingObject> parentColl, NamedMetadataObjectCollection<TOMItem, TOMParent> tabularCollection, DataModelingSandboxTabular sandbox)
	{
		this.parentColl = parentColl;
		this.tabularCollection = tabularCollection;
		this.sandbox = sandbox;
		Populate();
	}

	private void Populate()
	{
		list = new List<DataModelingObject>();
		if (parentColl == null)
		{
			return;
		}
		foreach (TOMItem item2 in (MetadataObjectCollection<TOMItem, TOMParent>)(object)tabularCollection)
		{
			DataModelingObject item = parentColl.CreateItem(item2);
			list.Add(item);
		}
	}

	public void Refresh()
	{
		List<DataModelingObject> source = list;
		list = new List<DataModelingObject>();
		foreach (TOMItem item in (MetadataObjectCollection<TOMItem, TOMParent>)(object)tabularCollection)
		{
			Func<DataModelingObject, bool> predicate = (DataModelingObject o) => (object)o.Object == (object)item;
			DataModelingObject val = source.FirstOrDefault(predicate);
			if (val != null)
			{
				val.RefreshFromMetadata();
			}
			else
			{
				val = parentColl.CreateItem(item);
			}
			list.Add(val);
		}
	}

	public void RemoveFromCollection(DataModelingObject item)
	{
		Util.DebugVerify(list.Contains(item));
		list.Remove(item);
	}

	public void RemoveFromModel(DataModelingObject item)
	{
		Util.DebugVerify(list.Contains(item));
		((MetadataObjectCollection<TOMItem, TOMParent>)(object)tabularCollection).Remove(item.Object);
		RemoveFromCollection(item);
	}

	public void RemoveFromModel(IEnumerable<DataModelingObject> items)
	{
		foreach (DataModelingObject item in items)
		{
			Util.DebugVerify(list.Contains(item));
			((MetadataObjectCollection<TOMItem, TOMParent>)(object)tabularCollection).Remove(item.Object);
			RemoveFromCollection(item);
		}
	}

	public void AddToCollection(DataModelingObject item)
	{
		Util.DebugVerify(!list.Contains(item));
		Util.DebugVerify(((MetadataObjectCollection<TOMItem, TOMParent>)(object)tabularCollection).Contains(item.Object));
		list.Add(item);
	}

	public void ItemRenamed(string oldName, string newName)
	{
	}

	public static string GetNewName(string name, IEnumerable<string> existingNames)
	{
		return ObjectComparingUtil.GenerateUniqueName(name, existingNames, 1);
	}

	public static string GetSyntacticallyValidName(string name)
	{
		return Utils.GetSyntacticallyValidName(name, typeof(TOMItem));
	}

	public string GetNewName(string name)
	{
		return GetNewName(name, list.Select((DataModelingObject tbl) => tbl.Name));
	}

	public DataModelingObject FindByName(string name)
	{
		return list.FirstOrDefault((DataModelingObject obj) => TabularNames.NameComparer.Equals(obj.Name, name));
	}

	public DataModelingObject FindByID(string id)
	{
		throw new InvalidOperationException("1200 models no longer support IDs");
	}

	public IEnumerator<DataModelingObject> GetEnumerator()
	{
		return list.GetEnumerator();
	}
}
