using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class NameInfoCollection : List<NameInfo>, ICloneable
{
	public NameInfo this[string uniqueName]
	{
		get
		{
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					NameInfo current = enumerator.Current;
					if (string.Compare(current.UniqueName, uniqueName, StringComparison.Ordinal) == 0)
					{
						return current;
					}
				}
			}
			return null;
		}
	}

	public virtual object Clone()
	{
		NameInfoCollection nameInfoCollection = new NameInfoCollection();
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			NameInfo current = enumerator.Current;
			nameInfoCollection.Add((NameInfo)current.Clone());
		}
		return nameInfoCollection;
	}
}
