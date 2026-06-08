using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridViewTransformReferenceCollection : List<GridViewTransformReference>, IDiffable
{
	public GridViewTransformReference GetItemById(string id)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GridViewTransformReference current = enumerator.Current;
				if (current.Id == id)
				{
					return current;
				}
			}
		}
		return null;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridViewTransformReferenceCollection oldCollection))
		{
			throw new ArgumentException(ClientResources.GetString("ExpectingObject_TypeGridViewTransformReferenceCollection"), "oldValue");
		}
		Helper.GetNameDelegate getNameDelegate = delegate(object o)
		{
			GridViewTransformReference gridViewTransformReference = (GridViewTransformReference)o;
			return gridViewTransformReference.Id;
		};
		return Helper.CheckGenericCollectionDiff(this, oldCollection, getNameDelegate);
	}
}
