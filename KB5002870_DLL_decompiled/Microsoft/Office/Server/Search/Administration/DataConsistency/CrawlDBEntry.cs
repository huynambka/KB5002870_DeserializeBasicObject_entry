using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public sealed class CrawlDBEntry : IComparable<CrawlDBEntry>
{
	private const int DeletedErrorLevel = 0;

	private const int DeletedErrorId = 2;

	public long DocId { get; private set; }

	public Guid TenantId { get; private set; }

	public int ErrorLevel { get; private set; }

	public int ErrorId { get; private set; }

	public CrawlDBEntry(long docId, Guid tenantId, int errorLevel, int errorId)
	{
		DocId = docId;
		TenantId = tenantId;
		ErrorLevel = errorLevel;
		ErrorId = errorId;
	}

	public static CrawlDBEntry DeletedCrawlDBEntry(long docId)
	{
		return new CrawlDBEntry(docId, DataConsistencyUtils.MaintenanceTenantGuid, 0, 2);
	}

	public int CompareTo(CrawlDBEntry other)
	{
		return DocId.CompareTo(other.DocId);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "({0}, {1}, {2}, {3})", DocId, TenantId, ErrorLevel, ErrorId);
	}

	public override bool Equals(object obj)
	{
		if (obj is CrawlDBEntry other)
		{
			return CompareTo(other) == 0;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return DocId.GetHashCode();
	}
}
