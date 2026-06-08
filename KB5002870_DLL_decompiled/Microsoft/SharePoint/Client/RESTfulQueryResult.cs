using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client;

public abstract class RESTfulQueryResult : IEnumerable
{
	private IEnumerable m_data;

	public long? InlineCount { get; set; }

	public string NextPageSkipToken { get; set; }

	public Uri NextLink { get; set; }

	public Uri DeltaLink { get; set; }

	internal RESTfulQueryResult(IEnumerable data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		m_data = data;
	}

	public IEnumerator GetEnumerator()
	{
		return m_data.GetEnumerator();
	}
}
public sealed class RESTfulQueryResult<T> : RESTfulQueryResult, IEnumerable<T>, IEnumerable
{
	private IEnumerable<T> m_data;

	public RESTfulQueryResult(IEnumerable<T> data)
		: base(data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		m_data = data;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public new IEnumerator<T> GetEnumerator()
	{
		return m_data.GetEnumerator();
	}
}
