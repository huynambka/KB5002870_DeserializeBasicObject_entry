using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web.Http;
using Newtonsoft.Json;

namespace System.Web.OData;

[DataContract]
public abstract class PageResult
{
	private long? _count;

	[DataMember]
	public Uri NextPageLink { get; private set; }

	[DataMember]
	public long? Count
	{
		get
		{
			return _count;
		}
		private set
		{
			if (value.HasValue && value.Value < 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value.Value, 0);
			}
			_count = value;
		}
	}

	protected PageResult(Uri nextPageLink, long? count)
	{
		NextPageLink = nextPageLink;
		Count = count;
	}
}
[DataContract]
[JsonObject]
public class PageResult<T> : PageResult, IEnumerable<T>, IEnumerable
{
	[DataMember]
	public IEnumerable<T> Items { get; private set; }

	public PageResult(IEnumerable<T> items, Uri nextPageLink, long? count)
		: base(nextPageLink, count)
	{
		if (items == null)
		{
			throw Error.ArgumentNull("data");
		}
		Items = items;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return Items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Items.GetEnumerator();
	}
}
