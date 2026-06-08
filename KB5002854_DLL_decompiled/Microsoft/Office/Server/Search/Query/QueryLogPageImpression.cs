using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryLogPageImpression
{
	private List<QueryLogPageImpressionBlock> searchBlocks;

	private List<QueryLogPageImpressionResult> searchResults;

	public string QueryString { get; set; }

	public DateTime SearchTime { get; set; }

	public Guid SiteGuid { get; set; }

	public Guid WebGuid { get; set; }

	public bool AdvancedSearch { get; set; }

	public bool SuggestedQuery { get; set; }

	public string DidYouMean { get; set; }

	public bool ContinuedSession { get; set; }

	public int LCID { get; set; }

	public Guid SessionId { get; set; }

	public string UserName { get; set; }

	public Guid TenantId { get; set; }

	public int ClientType { get; set; }

	public Guid OriginalSourceId { get; set; }

	public long BasePageImpressionId { get; set; }

	public Guid[] QueryRules { get; set; }

	public string Refiners { get; set; }

	public List<QueryLogPageImpressionBlock> Blocks
	{
		get
		{
			if (searchBlocks == null)
			{
				searchBlocks = new List<QueryLogPageImpressionBlock>();
			}
			return searchBlocks;
		}
	}

	public List<QueryLogPageImpressionResult> Results
	{
		get
		{
			if (searchResults == null)
			{
				searchResults = new List<QueryLogPageImpressionResult>();
			}
			return searchResults;
		}
	}
}
