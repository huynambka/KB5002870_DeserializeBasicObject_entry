using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryLogPageClick
{
	public long PageImpressionId { get; set; }

	public short PartitionBucket { get; set; }

	public byte BlockType { get; set; }

	public int ResultPosition { get; set; }

	public byte SubResultIndex { get; set; }

	public QueryLogClickType ClickType { get; set; }

	public DateTime ClickTime { get; set; }

	internal Guid TenantId { get; set; }
}
