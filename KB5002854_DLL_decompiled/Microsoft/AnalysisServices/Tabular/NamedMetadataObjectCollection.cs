using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.AnalysisServices.Tabular;

public abstract class NamedMetadataObjectCollection<T, P> : MetadataObjectCollection<T, P>, INamedMetadataObjectCollection, IMetadataObjectCollection, INotifyObjectIdChange, ITxObject, INotifyObjectNameChange where T : NamedMetadataObject where P : MetadataObject
{
	internal new class Body : MetadataObjectCollection<T, P>.Body
	{
		internal Dictionary<string, T> MapByName { get; private set; }

		internal StringComparerInfo stringComparerInfo { get; private set; }

		public Body(NamedMetadataObjectCollection<T, P> owner)
			: base((MetadataObjectCollection<T, P>)owner)
		{
			MapByName = new Dictionary<string, T>(StringComparer.CurrentCultureIgnoreCase);
			stringComparerInfo = new StringComparerInfo(CultureInfo.CurrentCulture, ignoreCase: true);
		}

		internal Body(NamedMetadataObjectCollection<T, P> owner, StringComparerInfo comparerInfo)
			: base((MetadataObjectCollection<T, P>)owner)
		{
			if (comparerInfo != null)
			{
				MapByName = new Dictionary<string, T>(StringComparer.Create(comparerInfo.CultureInfo, comparerInfo.IgnoreCase));
				stringComparerInfo = comparerInfo;
			}
			else
			{
				MapByName = new Dictionary<string, T>(StringComparer.CurrentCultureIgnoreCase);
				stringComparerInfo = new StringComparerInfo(CultureInfo.CurrentCulture, ignoreCase: true);
			}
		}

		internal void CopyFrom(Body other, CopyContext context)
		{
			base.CopyFrom(other, context);
			MapByName = new Dictionary<string, T>(other.MapByName, other.MapByName.Comparer);
			stringComparerInfo = other.stringComparerInfo;
		}

		internal bool CanUpdateCultureInfo(StringComparerInfo comparerInfo)
		{
			Dictionary<string, T> dictionary = new Dictionary<string, T>(StringComparer.Create(comparerInfo.CultureInfo, comparerInfo.IgnoreCase));
			foreach (string key in MapByName.Keys)
			{
				if (dictionary.ContainsKey(key))
				{
					return false;
				}
				dictionary[key] = MapByName[key];
			}
			return true;
		}

		internal void UpdateCultureInfo(StringComparerInfo comparerInfo)
		{
			if (!stringComparerInfo.Equals(comparerInfo))
			{
				MapByName = new Dictionary<string, T>(MapByName, StringComparer.Create(comparerInfo.CultureInfo, comparerInfo.IgnoreCase));
				stringComparerInfo = comparerInfo;
			}
		}

		internal bool CanUpdateCultureInfo(string culture, string collation)
		{
			StringComparerInfo stringComparer = DdlUtil.GetStringComparer(culture, collation);
			return CanUpdateCultureInfo(stringComparer);
		}

		internal void UpdateCultureInfo(string culture, string collation)
		{
			StringComparerInfo stringComparer = DdlUtil.GetStringComparer(culture, collation);
			UpdateCultureInfo(stringComparer);
		}

		internal override void CopyFrom(MetadataObjectCollection<T, P>.Body other, CopyContext context)
		{
			CopyFrom((Body)other, context);
		}
	}

	private Body body;

	internal override MetadataObjectCollection<T, P>.Body _Body
	{
		get
		{
			return body;
		}
		set
		{
			body = (Body)value;
		}
	}

	public T this[string name]
	{
		get
		{
			if (body.MapByName.ContainsKey(name))
			{
				return body.MapByName[name];
			}
			throw new ArgumentException(TomSR.Exception_ObjectWithNameNotExistInCollection(name), "name");
		}
	}

	internal MetadataObjectCollection<T, P>.Body CreateBody(StringComparerInfo comparerInfo)
	{
		return new Body(this, comparerInfo);
	}

	internal override MetadataObjectCollection<T, P>.Body CreateBody()
	{
		return new Body(this);
	}

	internal override void CopyFrom(MetadataObjectCollection<T, P> other, CopyContext copyContext)
	{
		CopyCulture((NamedMetadataObjectCollection<T, P>)other);
		base.CopyFrom(other, copyContext);
	}

	internal override void CompareWith(MetadataObjectCollection<T, P> other, CopyContext copyContext, Action<T> invokeOnRemoved, Action<T> invokeOnAdded, Action<T, T> invokeOnMatching)
	{
		NamedMetadataObjectCollection<T, P> namedMetadataObjectCollection = (NamedMetadataObjectCollection<T, P>)other;
		bool flag = (copyContext.Flags & CopyFlags.IncludeObjectIds) == CopyFlags.IncludeObjectIds;
		bool flag2 = (copyContext.Flags & CopyFlags.Incremental) == CopyFlags.Incremental;
		invokeOnRemoved = invokeOnRemoved ?? ((Action<T>)delegate
		{
		});
		invokeOnAdded = invokeOnAdded ?? ((Action<T>)delegate
		{
		});
		invokeOnMatching = invokeOnMatching ?? ((Action<T, T>)delegate
		{
		});
		if (!flag2)
		{
			List<T> list = new List<T>();
			using (IEnumerator<T> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					T current = enumerator.Current;
					if (flag && !current.Id.IsNull)
					{
						if (!namedMetadataObjectCollection.Contains(current.Id))
						{
							list.Add(current);
						}
					}
					else if (!namedMetadataObjectCollection.ContainsName(current.Name))
					{
						list.Add(current);
					}
				}
			}
			foreach (T item in list)
			{
				invokeOnRemoved(item);
			}
		}
		foreach (T item2 in namedMetadataObjectCollection)
		{
			T current3 = item2;
			Utils.Verify(!flag || !current3.Id.IsNull, "If we compare collections using Ids, then objects in 'other' collection must have Ids");
			if (flag && !current3.Id.IsNull && Contains(current3.Id))
			{
				invokeOnMatching(base[current3.Id], current3);
			}
			else if (ContainsName(current3.Name))
			{
				invokeOnMatching(this[current3.Name], current3);
			}
			else
			{
				invokeOnAdded(current3);
			}
		}
	}

	private void CopyCulture(NamedMetadataObjectCollection<T, P> other)
	{
		if (!GetStringComparerInfo().Equals(other.GetStringComparerInfo()))
		{
			body.UpdateCultureInfo(other.GetStringComparerInfo());
		}
	}

	internal NamedMetadataObjectCollection(ObjectType itemType, P parent, StringComparerInfo comparerInfo)
		: base(itemType, parent)
	{
		body = new Body(this, comparerInfo);
	}

	internal NamedMetadataObjectCollection(ObjectType itemType, P parent)
		: base(itemType, parent)
	{
		body = new Body(this);
	}

	public void Remove(string name)
	{
		CheckCanRemove(name, out var metadataObject);
		OnItemRemoving(metadataObject);
		body.List.Remove(metadataObject);
		body.Hashset.Remove(metadataObject);
		body.MapByName.Remove(name);
		if (metadataObject.Id != ObjectId.Null)
		{
			body.MapById.Remove(metadataObject.Id);
		}
		OnItemRemoved(metadataObject);
	}

	private void CheckCanRemove(string name, out T metadataObject)
	{
		if (!body.MapByName.TryGetValue(name, out metadataObject))
		{
			throw new ArgumentException(TomSR.Exception_ObjectWithNameNotExistInCollection(name), "name");
		}
		ValidateCanRemove(metadataObject);
	}

	public T Find(string name)
	{
		if (!body.MapByName.ContainsKey(name))
		{
			return null;
		}
		return body.MapByName[name];
	}

	public bool Contains(string name)
	{
		return body.MapByName.ContainsKey(name);
	}

	public string GetNewName()
	{
		return GetNewName(Utils.GetDefaultNameForObjectType(base.ItemType));
	}

	public string GetNewName(string namePrefix)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (string.IsNullOrEmpty(namePrefix))
		{
			throw new ArgumentNullException("namePrefix");
		}
		namePrefix = Utils.GetSyntacticallyValidName(namePrefix, base.ItemType);
		if (!ContainsName(namePrefix))
		{
			return namePrefix;
		}
		StringGenerator val = new StringGenerator(namePrefix, Utils.GetMaxNameLengthForObjectType(base.ItemType));
		for (string next = val.Next; next != null; next = val.Next)
		{
			string error = null;
			if (Utils.IsSyntacticallyValidName(next, base.ItemType, out error) && !ContainsName(next))
			{
				return next;
			}
		}
		throw new TomInternalException($"Could not generate new name for object type '{base.ItemType.ToString()}' and prefix '{namePrefix}'");
	}

	internal void UpdateCultureInfo(string culture, string collation)
	{
		body.UpdateCultureInfo(culture, collation);
	}

	internal bool IsCultureInfoChanged(string culture, string collation)
	{
		return !GetStringComparerInfo().Equals(DdlUtil.GetStringComparer(culture, collation));
	}

	internal bool CanUpdateCultureInfo(string culture, string collation)
	{
		return body.CanUpdateCultureInfo(culture, collation);
	}

	internal StringComparerInfo GetStringComparerInfo()
	{
		return body.stringComparerInfo;
	}

	public bool ContainsName(string name)
	{
		return body.MapByName.ContainsKey(name);
	}

	void INotifyObjectNameChange.NotifyNameChanging(NamedMetadataObject obj, string newName)
	{
		Utils.Verify(obj is T);
		if (!Contains((T)obj))
		{
			return;
		}
		if (!body.MapByName.Comparer.Equals(obj.Name, newName) && body.MapByName.ContainsKey(newName))
		{
			throw new ArgumentException(TomSR.Exception_CollectionAlreadyContainsObjectWithKey(newName));
		}
		ObjectChangeTracker.RegisterCollectionChanging(this);
		foreach (MetadataObject nameLinkedObject in obj.GetNameLinkedObjects())
		{
			Utils.Verify(nameLinkedObject.ParentCollection != null);
			ObjectChangeTracker.RegisterCollectionChanging(nameLinkedObject.ParentCollection);
		}
	}

	void INotifyObjectNameChange.NotifyNameChanged(NamedMetadataObject obj, string oldName)
	{
		Utils.Verify(obj is T);
		if (Contains((T)obj))
		{
			body.MapByName.Remove(oldName);
			body.MapByName[obj.Name] = (T)obj;
		}
	}

	MetadataObject INamedMetadataObjectCollection.Find(string name)
	{
		return Find(name);
	}

	void INamedMetadataObjectCollection.UpdateCultureInfo(string culture, string collation)
	{
		UpdateCultureInfo(culture, collation);
	}

	bool INamedMetadataObjectCollection.CanUpdateCultureInfo(string culture, string collation)
	{
		return CanUpdateCultureInfo(culture, collation);
	}

	bool INamedMetadataObjectCollection.IsCultureInfoChanged(string culture, string collation)
	{
		return IsCultureInfoChanged(culture, collation);
	}

	internal override void ValidateCanAdd(T item)
	{
		if (item.Name != null && body.MapByName.ContainsKey(item.Name))
		{
			throw new ArgumentException(TomSR.Exception_ItemAlreadyPresentInCollection(item.Name));
		}
		base.ValidateCanAdd(item);
	}

	internal override void OnItemAdding(T item)
	{
		if (string.IsNullOrEmpty(item.Name))
		{
			if (item is CalculatedTableColumn)
			{
				((CalculatedTableColumn)(object)item).InferredName = GetNewName();
			}
			else
			{
				string newName = GetNewName();
				item.Name = newName;
			}
		}
		if (body.MapByName.ContainsKey(item.Name))
		{
			throw new ArgumentException(TomSR.Exception_ItemAlreadyPresentInCollection(item.Name));
		}
		base.OnItemAdding(item);
	}

	internal override void OnItemAdded(T item)
	{
		base.OnItemAdded(item);
		body.MapByName[item.Name] = item;
	}

	internal override void OnItemRemoving(T item)
	{
		base.OnItemRemoving(item);
	}

	internal override void OnItemRemoved(T item)
	{
		base.OnItemRemoved(item);
		body.MapByName.Remove(item.Name);
	}
}
