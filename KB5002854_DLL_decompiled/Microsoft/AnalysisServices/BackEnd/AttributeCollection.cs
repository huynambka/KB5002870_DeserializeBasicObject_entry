using System;
using System.Collections;

namespace Microsoft.AnalysisServices.BackEnd;

internal class AttributeCollection : CollectionBase
{
	private NodeContainer parent;

	public Attribute this[int index] => (Attribute)base.InnerList[index];

	public NodeContainer Parent => parent;

	public AttributeCollection(NodeContainer parent)
	{
		this.parent = parent;
	}

	internal int Add(Attribute attribute)
	{
		attribute.SetParent(parent);
		return base.InnerList.Add(attribute);
	}

	public Attribute GetAttribute(string attributeName)
	{
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Attribute attribute = (Attribute)enumerator.Current;
				if (string.Equals(attribute.Name, attributeName, StringComparison.OrdinalIgnoreCase))
				{
					return attribute;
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
		return null;
	}
}
