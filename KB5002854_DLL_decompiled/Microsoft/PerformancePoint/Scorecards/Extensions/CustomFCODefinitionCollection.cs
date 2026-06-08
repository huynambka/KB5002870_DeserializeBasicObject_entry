using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards.Extensions;

[KnownType(typeof(CustomFCODefinition))]
[Serializable]
public class CustomFCODefinitionCollection : CollectionBase, ICloneable
{
	private string stringRepresentation;

	private bool stringRepresentationIsDirty = true;

	public CustomFCODefinition this[int index]
	{
		get
		{
			return (CustomFCODefinition)base.List[index];
		}
		set
		{
			base.List[index] = value;
			stringRepresentationIsDirty = true;
		}
	}

	public int Add(CustomFCODefinition value)
	{
		stringRepresentationIsDirty = true;
		return base.List.Add(value);
	}

	public int IndexOf(CustomFCODefinition value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, CustomFCODefinition value)
	{
		stringRepresentationIsDirty = true;
		base.List.Insert(index, value);
	}

	public void Remove(CustomFCODefinition value)
	{
		stringRepresentationIsDirty = true;
		base.List.Remove(value);
	}

	public bool Contains(CustomFCODefinition value)
	{
		return base.List.Contains(value);
	}

	public void AddRange(ICollection c)
	{
		stringRepresentationIsDirty = true;
		base.InnerList.AddRange(c);
	}

	public virtual object Clone()
	{
		CustomFCODefinitionCollection customFCODefinitionCollection = new CustomFCODefinitionCollection();
		foreach (CustomFCODefinition inner in base.InnerList)
		{
			customFCODefinitionCollection.Add((CustomFCODefinition)inner.Clone());
		}
		return customFCODefinitionCollection;
	}

	public virtual void CopyTo(CustomFCODefinitionCollection list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		for (int i = index; i < base.InnerList.Count; i++)
		{
			list.Add((CustomFCODefinition)base.InnerList[i]);
		}
	}

	public override string ToString()
	{
		if (stringRepresentationIsDirty)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			foreach (CustomFCODefinition inner in base.InnerList)
			{
				if (flag)
				{
					stringBuilder.Append(",");
				}
				else
				{
					flag = true;
				}
				stringBuilder.Append(inner.Type);
				stringBuilder.Append("-");
				stringBuilder.Append(inner.SubType);
			}
			stringRepresentation = stringBuilder.ToString();
			stringRepresentationIsDirty = false;
		}
		return stringRepresentation;
	}
}
