using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(BpmPropertyBool))]
[KnownType(typeof(BpmPropertyDate))]
[KnownType(typeof(BpmPropertyDecimal))]
[KnownType(typeof(BpmPropertyHyperlink))]
[KnownType(typeof(BpmPropertyHyperlink2))]
[KnownType(typeof(BpmPropertyList))]
[KnownType(typeof(BpmPropertyLongText))]
[KnownType(typeof(BpmPropertyText))]
[KnownType(typeof(BpmPropertyUser))]
[Serializable]
[XmlInclude(typeof(BpmPropertyBool))]
[XmlInclude(typeof(BpmPropertyDate))]
[XmlInclude(typeof(BpmPropertyDecimal))]
[XmlInclude(typeof(BpmPropertyHyperlink))]
[XmlInclude(typeof(BpmPropertyHyperlink2))]
[XmlInclude(typeof(BpmPropertyList))]
[XmlInclude(typeof(BpmPropertyLongText))]
[XmlInclude(typeof(BpmPropertyText))]
[XmlInclude(typeof(BpmPropertyUser))]
public class BpmPropertyCollection : CollectionBase, ICloneable, IDiffable
{
	private Hashtable table = new Hashtable();

	public virtual BpmProperty this[int index]
	{
		get
		{
			return (BpmProperty)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public virtual BpmProperty this[string uniqueName]
	{
		get
		{
			return table[uniqueName] as BpmProperty;
		}
		set
		{
			Add(value);
		}
	}

	public virtual object Clone()
	{
		BpmPropertyCollection bpmPropertyCollection = new BpmPropertyCollection();
		foreach (BpmProperty item in base.List)
		{
			bpmPropertyCollection.Add((BpmProperty)item.Clone());
		}
		return bpmPropertyCollection;
	}

	public virtual void Add(BpmProperty value)
	{
		if (null != value)
		{
			BpmProperty bpmProperty = table[value.UniqueName] as BpmProperty;
			if (bpmProperty == null)
			{
				base.List.Add(value);
			}
			else
			{
				bpmProperty.CopyFrom(value);
			}
		}
	}

	public virtual BpmProperty ItemAt(int index)
	{
		return (BpmProperty)base.List[index];
	}

	public virtual int IndexOf(BpmProperty value)
	{
		if (null == value)
		{
			throw new ArgumentNullException("value", Helper.GetString("Null_ArgumentValue", Helper.GetCurrentUICulture()));
		}
		return IndexOfUniqueName(value.UniqueName);
	}

	public virtual int IndexOfUniqueName(string uniqueName)
	{
		for (int i = 0; i < base.List.Count; i++)
		{
			if (((BpmProperty)base.List[i]).UniqueName == uniqueName)
			{
				return i;
			}
		}
		return -1;
	}

	public virtual int IndexOfName(string displayName)
	{
		for (int i = 0; i < base.List.Count; i++)
		{
			if (((BpmProperty)base.List[i]).DisplayName == displayName)
			{
				return i;
			}
		}
		return -1;
	}

	public virtual void AddRange(ICollection collection)
	{
		if (collection == null)
		{
			return;
		}
		foreach (BpmProperty item in collection)
		{
			Add(item);
		}
	}

	public virtual void Insert(int index, BpmProperty value)
	{
		base.List.Insert(index, value);
	}

	public virtual bool Contains(BpmProperty value)
	{
		if (null == value)
		{
			throw new ArgumentNullException("value", Helper.GetString("Null_ArgumentValue", Helper.GetCurrentUICulture()));
		}
		return table.ContainsKey(value.UniqueName);
	}

	public virtual void Remove(BpmProperty value)
	{
		if (null != value)
		{
			Remove(value.UniqueName);
		}
	}

	public virtual void Remove(string uniqueName)
	{
		if (BpmProperty.IsInternalProperty(uniqueName))
		{
			return;
		}
		for (int i = 0; i < base.List.Count; i++)
		{
			if (((BpmProperty)base.List[i]).UniqueName == uniqueName)
			{
				base.List.RemoveAt(i);
				break;
			}
		}
	}

	protected override void OnRemove(int index, object value)
	{
		if (value != null)
		{
			table.Remove(((BpmProperty)value).UniqueName);
		}
		base.OnRemove(index, value);
	}

	protected override void OnInsert(int index, object value)
	{
		if (value != null)
		{
			table.Add(((BpmProperty)value).UniqueName, (BpmProperty)value);
		}
		base.OnInsert(index, value);
	}

	protected override void OnSetComplete(int index, object oldValue, object newValue)
	{
		_ = (BpmProperty)oldValue;
		_ = (BpmProperty)newValue;
		if (oldValue != null)
		{
			table.Remove(((BpmProperty)oldValue).UniqueName);
		}
		if (newValue != null)
		{
			table.Add(((BpmProperty)newValue).UniqueName, base.List[index]);
		}
		base.OnSetComplete(index, oldValue, newValue);
	}

	public virtual void CopyTo(BpmPropertyCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.List.Count; i++)
		{
			list.Add((BpmProperty)base.List[i]);
		}
	}

	public virtual void Sort()
	{
		base.InnerList.Sort(new DefaultBpmPropertyComparer());
	}

	public virtual void Sort(IComparer comparer)
	{
		base.InnerList.Sort(comparer);
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is BpmPropertyCollection bpmPropertyCollection))
		{
			throw new ArgumentException(Helper.GetString("ExpectingType_BpmPropertyCollection", Helper.GetCurrentUICulture()), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		Hashtable hashtable = new Hashtable();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				BpmProperty bpmProperty = (BpmProperty)enumerator.Current;
				if (bpmProperty.Visible)
				{
					BpmProperty bpmProperty2 = bpmPropertyCollection[bpmProperty.UniqueName];
					if (bpmProperty2 == null)
					{
						diffCollection.Add(new Diff(bpmProperty.DisplayName, Helper.GetString("OldValueMissing", Helper.GetCurrentUICulture()), bpmProperty.GetFieldsString()));
					}
					else
					{
						diffCollection.AddRange(bpmProperty.Diff(bpmProperty2));
					}
					hashtable.Add(bpmProperty.UniqueName, bpmProperty.UniqueName);
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		foreach (BpmProperty item in bpmPropertyCollection)
		{
			if (item.Visible && hashtable[item.UniqueName] == null)
			{
				diffCollection.Add(new Diff(item.DisplayName, item.GetFieldsString(), Helper.GetString("NewValueMissing", Helper.GetCurrentUICulture())));
			}
		}
		return diffCollection;
	}
}
