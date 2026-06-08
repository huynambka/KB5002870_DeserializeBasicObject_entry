using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(ParameterDefinition))]
[Serializable]
[XmlInclude(typeof(ParameterDefinition))]
public class ParameterDefinitionCollection : CollectionBase, ICloneable, IDiffable
{
	private const int NotFound = -1;

	private object classLock = new object();

	private Hashtable parameterDefinitionIndex = new Hashtable();

	public ParameterDefinition this[int index]
	{
		get
		{
			lock (classLock)
			{
				return (ParameterDefinition)base.List[index];
			}
		}
		set
		{
			lock (classLock)
			{
				ParameterDefinition parameterDefinition = (ParameterDefinition)base.List[index];
				string key = CreateParameterDefinitionKey(parameterDefinition);
				if (parameterDefinitionIndex.ContainsKey(key))
				{
					parameterDefinitionIndex.Remove(key);
				}
				parameterDefinitionIndex.Add(CreateParameterDefinitionKey(value), value);
				base.List[index] = value;
			}
		}
	}

	public new void Clear()
	{
		lock (classLock)
		{
			parameterDefinitionIndex.Clear();
			base.List.Clear();
		}
	}

	public int Add(ParameterDefinition value)
	{
		lock (classLock)
		{
			parameterDefinitionIndex.Add(CreateParameterDefinitionKey(value), value);
			return base.List.Add(value);
		}
	}

	public int IndexOf(ParameterDefinition value)
	{
		lock (classLock)
		{
			string text = CreateParameterDefinitionKey(value);
			for (int i = 0; i < base.List.Count; i++)
			{
				if (CreateParameterDefinitionKey((ParameterDefinition)base.List[i]) == text)
				{
					return i;
				}
			}
			return -1;
		}
	}

	public void Insert(int index, ParameterDefinition value)
	{
		lock (classLock)
		{
			parameterDefinitionIndex.Add(CreateParameterDefinitionKey(value), value);
			base.List.Insert(index, value);
		}
	}

	public void Remove(ParameterDefinition value)
	{
		lock (classLock)
		{
			string key = CreateParameterDefinitionKey(value);
			if (parameterDefinitionIndex.ContainsKey(key))
			{
				parameterDefinitionIndex.Remove(key);
			}
			base.List.Remove(value);
		}
	}

	public bool Contains(ParameterDefinition value)
	{
		lock (classLock)
		{
			return parameterDefinitionIndex.ContainsKey(CreateParameterDefinitionKey(value));
		}
	}

	public void AddRange(ICollection c)
	{
		lock (classLock)
		{
			if (c == null)
			{
				return;
			}
			foreach (object item in c)
			{
				if (item != null && item is ParameterDefinition)
				{
					ParameterDefinition parameterDefinition = (ParameterDefinition)item;
					parameterDefinitionIndex.Add(CreateParameterDefinitionKey(parameterDefinition), parameterDefinition);
					base.List.Add(parameterDefinition);
				}
			}
		}
	}

	public virtual object Clone()
	{
		lock (classLock)
		{
			ParameterDefinitionCollection parameterDefinitionCollection = new ParameterDefinitionCollection();
			foreach (ParameterDefinition inner in base.InnerList)
			{
				parameterDefinitionCollection.Add((ParameterDefinition)inner.Clone());
			}
			return parameterDefinitionCollection;
		}
	}

	public virtual void CopyTo(ParameterDefinitionCollection list, int index)
	{
		lock (classLock)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			for (int i = index; i < base.InnerList.Count; i++)
			{
				list.Add((ParameterDefinition)base.InnerList[i]);
			}
		}
	}

	public DiffCollection Diff(object oldValue)
	{
		lock (classLock)
		{
			if (!(oldValue is ParameterDefinitionCollection parameterDefinitionCollection))
			{
				throw new NotSupportedException();
			}
			DiffCollection diffCollection = new DiffCollection();
			foreach (ParameterDefinition item in base.List)
			{
				int num = parameterDefinitionCollection.IndexOf(item);
				if (-1 != num)
				{
					diffCollection.AddRange(item.Diff(parameterDefinitionCollection[num]));
				}
				else
				{
					diffCollection.Add(new Diff(ClientResources.GetString("ParameterDefinition_ParameterUniqueName"), ClientResources.GetString("NewValue"), item.ParameterUniqueName));
				}
			}
			foreach (ParameterDefinition item2 in parameterDefinitionCollection)
			{
				if (!parameterDefinitionIndex.ContainsKey(CreateParameterDefinitionKey(item2)))
				{
					diffCollection.Add(new Diff(ClientResources.GetString("ParameterDefinition_ParameterUniqueName"), item2.ParameterUniqueName, ClientResources.GetString("ValueDeleted")));
				}
			}
			return diffCollection;
		}
	}

	private static string CreateParameterDefinitionKey(ParameterDefinition parameterDefinition)
	{
		if (parameterDefinition == null || string.IsNullOrEmpty(parameterDefinition.ParameterUniqueName))
		{
			return string.Empty;
		}
		return parameterDefinition.ParameterUniqueName;
	}
}
