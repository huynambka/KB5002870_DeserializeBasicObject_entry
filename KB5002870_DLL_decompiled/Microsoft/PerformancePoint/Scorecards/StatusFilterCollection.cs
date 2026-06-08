using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class StatusFilterCollection : List<StatusFilter>, ICloneable, IDiffable, IEqualityComparer<StatusFilter>, IValidate
{
	public object Clone()
	{
		StatusFilterCollection statusFilterCollection = new StatusFilterCollection();
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			StatusFilter current = enumerator.Current;
			statusFilterCollection.Add((StatusFilter)current.Clone());
		}
		return statusFilterCollection;
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is StatusFilterCollection statusFilterCollection))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		if (base.Count != statusFilterCollection.Count)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("StatusFilterCollection_Count"), statusFilterCollection.Count.ToString(CultureInfo.CurrentCulture), base.Count.ToString(CultureInfo.CurrentCulture)));
			return diffCollection;
		}
		int num = 0;
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			StatusFilter current = enumerator.Current;
			diffCollection.AddRange(current.Diff(statusFilterCollection[num]));
			num++;
		}
		return diffCollection;
	}

	public bool Equals(StatusFilter x, StatusFilter y)
	{
		if (x == null || y == null)
		{
			throw new NotSupportedException();
		}
		if (x.IndicatorLocationGuid == y.IndicatorLocationGuid)
		{
			return x.BandIndex == y.BandIndex;
		}
		return false;
	}

	public int GetHashCode(StatusFilter obj)
	{
		if (obj == null)
		{
			return 0;
		}
		return obj.BandIndex * obj.IndicatorLocationGuid.GetHashCode();
	}

	public void Validate()
	{
		for (int i = 0; i < base.Count; i++)
		{
			base[i].Validate();
		}
	}
}
