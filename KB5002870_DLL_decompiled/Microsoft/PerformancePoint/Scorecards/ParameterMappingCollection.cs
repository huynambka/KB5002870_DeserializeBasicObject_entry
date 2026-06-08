using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(ParameterMapping))]
[Serializable]
[XmlInclude(typeof(ParameterMapping))]
public class ParameterMappingCollection : CollectionBase, ICloneable, IDiffable
{
	private const int NotFound = -1;

	private Hashtable parameterMappingIndex = new Hashtable();

	public ParameterMapping this[int index]
	{
		get
		{
			return (ParameterMapping)base.List[index];
		}
		set
		{
			lock (parameterMappingIndex)
			{
				ParameterMapping parameterMapping = (ParameterMapping)base.List[index];
				string key = CreateParameterMappingKey(parameterMapping);
				if (parameterMappingIndex.ContainsKey(key))
				{
					parameterMappingIndex.Remove(key);
				}
				parameterMappingIndex.Add(CreateParameterMappingKey(value), value);
				base.List[index] = value;
			}
		}
	}

	public new void Clear()
	{
		lock (parameterMappingIndex)
		{
			parameterMappingIndex.Clear();
			base.List.Clear();
		}
	}

	public int Add(ParameterMapping value)
	{
		lock (parameterMappingIndex)
		{
			parameterMappingIndex.Add(CreateParameterMappingKey(value), value);
			return base.List.Add(value);
		}
	}

	public int IndexOf(ParameterMapping value)
	{
		string text = CreateParameterMappingKey(value);
		for (int i = 0; i < base.List.Count; i++)
		{
			if (CreateParameterMappingKey((ParameterMapping)base.List[i]) == text)
			{
				return i;
			}
		}
		return -1;
	}

	public void Insert(int index, ParameterMapping value)
	{
		lock (parameterMappingIndex)
		{
			parameterMappingIndex.Add(CreateParameterMappingKey(value), value);
			base.List.Insert(index, value);
		}
	}

	public void Remove(ParameterMapping value)
	{
		lock (parameterMappingIndex)
		{
			string key = CreateParameterMappingKey(value);
			if (parameterMappingIndex.ContainsKey(key))
			{
				parameterMappingIndex.Remove(key);
			}
			base.List.Remove(value);
		}
	}

	public bool Contains(ParameterMapping value)
	{
		lock (parameterMappingIndex)
		{
			return parameterMappingIndex.ContainsKey(CreateParameterMappingKey(value));
		}
	}

	public void AddRange(ICollection c)
	{
		lock (parameterMappingIndex)
		{
			if (c == null)
			{
				return;
			}
			foreach (object item in c)
			{
				if (item != null && item is ParameterMapping)
				{
					ParameterMapping parameterMapping = (ParameterMapping)item;
					parameterMappingIndex.Add(CreateParameterMappingKey(parameterMapping), parameterMapping);
					base.List.Add(parameterMapping);
				}
			}
		}
	}

	public virtual object Clone()
	{
		ParameterMappingCollection parameterMappingCollection = new ParameterMappingCollection();
		foreach (ParameterMapping inner in base.InnerList)
		{
			parameterMappingCollection.Add((ParameterMapping)inner.Clone());
		}
		return parameterMappingCollection;
	}

	public virtual void CopyTo(ParameterMappingCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((ParameterMapping)base.InnerList[i]);
		}
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ParameterMappingCollection parameterMappingCollection))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		foreach (ParameterMapping item in base.List)
		{
			int num = parameterMappingCollection.IndexOf(item);
			if (-1 != num)
			{
				diffCollection.AddRange(item.Diff(parameterMappingCollection[num]));
			}
			else
			{
				diffCollection.Add(new Diff(ClientResources.GetString("ParameterMappingCollection_SourceColumnName"), ClientResources.GetString("NewValue"), item.SourceColumnName));
			}
		}
		foreach (ParameterMapping item2 in parameterMappingCollection)
		{
			if (!Contains(item2))
			{
				diffCollection.Add(new Diff(ClientResources.GetString("ParameterMappingCollection_SourceColumnName"), item2.SourceColumnName, ClientResources.GetString("ValueDeleted")));
			}
		}
		return diffCollection;
	}

	private static string CreateParameterMappingKey(ParameterMapping parameterMapping)
	{
		if (parameterMapping == null)
		{
			return string.Empty;
		}
		return parameterMapping.Id.ToString();
	}
}
