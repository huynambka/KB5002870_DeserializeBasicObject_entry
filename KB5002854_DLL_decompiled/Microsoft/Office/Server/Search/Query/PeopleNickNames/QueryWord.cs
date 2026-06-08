using System;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal sealed class QueryWord
{
	private string m_queryString;

	public string QueryString
	{
		get
		{
			return m_queryString;
		}
		private set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_queryString = value.Trim().ToUpperInvariant();
			}
		}
	}

	public Guid TenantId { get; private set; }

	public int Lcid { get; private set; }

	public long Start { get; private set; }

	public long End { get; private set; }

	public QueryWord(string query, long start, long end, int lcid, Guid tenantId)
	{
		QueryString = query;
		Start = start;
		End = end;
		Lcid = lcid;
		TenantId = tenantId;
	}
}
