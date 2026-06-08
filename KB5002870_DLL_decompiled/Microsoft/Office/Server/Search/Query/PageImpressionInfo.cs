using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PageImpressionInfo
{
	public long PageImpressionId { get; set; }

	public short PartitionBucket { get; set; }

	public PageImpressionInfo()
	{
		PageImpressionId = -1L;
		PartitionBucket = -1;
	}
}
