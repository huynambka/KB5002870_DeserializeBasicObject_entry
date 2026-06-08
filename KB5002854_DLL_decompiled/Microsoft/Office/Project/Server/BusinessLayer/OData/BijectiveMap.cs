using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class BijectiveMap<TDomain, TRange> : IEnumerable<KeyValuePair<TDomain, TRange>>, IEnumerable
{
	private Dictionary<TDomain, TRange> DomainToRange = new Dictionary<TDomain, TRange>();

	private Dictionary<TRange, TDomain> RangeToDomain = new Dictionary<TRange, TDomain>();

	public int Count => DomainToRange.Count;

	public Dictionary<TDomain, TRange>.KeyCollection Domain => DomainToRange.Keys;

	public Dictionary<TRange, TDomain>.KeyCollection Range => RangeToDomain.Keys;

	public void Add(TDomain domain, TRange range)
	{
		DomainToRange.Add(domain, range);
		RangeToDomain.Add(range, domain);
	}

	public bool ContainsLeft(TDomain domain)
	{
		return DomainToRange.ContainsKey(domain);
	}

	public bool ContainsRight(TRange range)
	{
		return RangeToDomain.ContainsKey(range);
	}

	public bool TryGetDomain(TDomain key, out TRange value)
	{
		return DomainToRange.TryGetValue(key, out value);
	}

	public bool TryGetRange(TRange key, out TDomain value)
	{
		return RangeToDomain.TryGetValue(key, out value);
	}

	public void Clear()
	{
		DomainToRange.Clear();
		RangeToDomain.Clear();
	}

	public IEnumerator<KeyValuePair<TDomain, TRange>> GetEnumerator()
	{
		return DomainToRange.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return DomainToRange.GetEnumerator();
	}
}
