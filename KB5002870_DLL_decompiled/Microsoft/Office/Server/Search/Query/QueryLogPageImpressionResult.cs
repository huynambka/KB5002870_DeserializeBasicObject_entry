using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryLogPageImpressionResult
{
	private List<int> resultTypes;

	public byte BlockType { get; set; }

	public int ResultPosition { get; set; }

	public byte SubResultIndex { get; set; }

	public double Score { get; set; }

	public string Url { get; set; }

	public string Title { get; set; }

	public long DocId { get; set; }

	public string SiteId { get; set; }

	public string WebId { get; set; }

	public string UniqueId { get; set; }

	public string ListId { get; set; }

	public List<int> ResultTypes
	{
		get
		{
			if (resultTypes == null)
			{
				resultTypes = new List<int>();
			}
			return resultTypes;
		}
	}
}
