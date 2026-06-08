using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryLogPageImpressionBlock
{
	public enum ExtNovelDupe : byte
	{
		Dupe,
		Novel,
		ExternalSource
	}

	public byte BlockSet { get; set; }

	public byte BlockType { get; set; }

	public short QueryConditionRuleType { get; set; }

	public int BlockPosition { get; set; }

	public long TotalResultsCount { get; set; }

	public short ResultsOrder { get; set; }

	public ExtNovelDupe ExternalNovelOrDupe { get; set; }

	public int NumResults
	{
		get
		{
			long totalResultsCount = TotalResultsCount;
			if (totalResultsCount >= 5)
			{
				return 5;
			}
			if (totalResultsCount >= 3)
			{
				return 3;
			}
			return (int)totalResultsCount;
		}
	}

	public int QueryHash { get; set; }

	public bool Clicked { get; set; }

	public DateTime TimeStamp { get; set; }

	public Guid TenantId { get; set; }

	public Guid BlockId { get; set; }

	public QueryLogPageImpressionBlock()
	{
		BlockType = byte.MaxValue;
	}
}
