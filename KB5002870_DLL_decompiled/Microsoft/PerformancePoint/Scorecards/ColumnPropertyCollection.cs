using System;
using System.Collections;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(ColumnProperty))]
[KnownType(typeof(TargetColumnProperty))]
[Serializable]
[XmlInclude(typeof(ColumnProperty))]
[XmlInclude(typeof(TargetColumnProperty))]
internal class ColumnPropertyCollection : CollectionBase, ICloneable, IDiffable
{
	public ColumnProperty this[int index]
	{
		get
		{
			return (ColumnProperty)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public int Add(ColumnProperty value)
	{
		return base.List.Add(value);
	}

	public int IndexOf(ColumnProperty value)
	{
		return base.List.IndexOf(value);
	}

	public int IndexOf(string propertyDisplayName)
	{
		for (int i = 0; i < base.List.Count; i++)
		{
			if (((ColumnProperty)base.List[i]).PropertyDisplayName == propertyDisplayName)
			{
				return i;
			}
		}
		return -1;
	}

	public void Insert(int index, ColumnProperty value)
	{
		base.List.Insert(index, value);
	}

	public void Remove(ColumnProperty value)
	{
		base.List.Remove(value);
	}

	public bool Contains(ColumnProperty value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		ColumnPropertyCollection columnPropertyCollection = new ColumnPropertyCollection();
		foreach (ColumnProperty inner in base.InnerList)
		{
			columnPropertyCollection.Add((ColumnProperty)inner.Clone());
		}
		return columnPropertyCollection;
	}

	public virtual void CopyTo(ColumnPropertyCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((ColumnProperty)base.InnerList[i]);
		}
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ColumnPropertyCollection columnPropertyCollection))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Hashtable hashtable = new Hashtable();
		int num = 0;
		foreach (ColumnProperty item in base.List)
		{
			int num2 = columnPropertyCollection.IndexOf(item.PropertyDisplayName);
			if (num2 != -1)
			{
				if (num != num2)
				{
					diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, Helper.GetString("ColumnProperty_Column", Helper.GetCurrentUICulture()), new object[1] { item.PropertyDisplayName }), Helper.GetString("Moved", Helper.GetCurrentUICulture()), Helper.GetString("Moved", Helper.GetCurrentUICulture())));
				}
				ColumnProperty oldValue2 = columnPropertyCollection[num2];
				diffCollection.AddRange(item.Diff(oldValue2));
			}
			else
			{
				diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, Helper.GetString("ColumnProperty_Column", Helper.GetCurrentUICulture()), new object[1] { item.PropertyDisplayName }), Helper.GetString("OldValueMissing", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture())));
			}
			hashtable.Add(item.PropertyDisplayName, item.PropertyDisplayName);
			num++;
		}
		foreach (ColumnProperty item2 in columnPropertyCollection)
		{
			object obj = hashtable[item2.PropertyDisplayName];
			if (obj == null)
			{
				diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, "Column '{0}'", new object[1] { item2.PropertyDisplayName }), Helper.GetString("SeeItem", Helper.GetCurrentUICulture()), Helper.GetString("NewValueMissing", Helper.GetCurrentUICulture())));
			}
		}
		return diffCollection;
	}
}
