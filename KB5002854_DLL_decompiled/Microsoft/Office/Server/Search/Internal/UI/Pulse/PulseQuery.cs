using System;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.REST;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Internal.UI.Pulse;

internal abstract class PulseQuery
{
	protected const string queryClientType = "PulseWeb";

	private const string graphQueryKey = "GraphQuery";

	private const string graphRankingModelKey = "GraphRankingModel";

	private readonly QueryResultControl resultControl;

	private SPSite Site { get; set; }

	protected string[] ManagedProperties { get; set; }

	protected string QueryTemplate { get; set; }

	protected int RowLimit { get; set; }

	internal PulseQuery(SPSite site, QueryResultControl resultControl)
	{
		Site = site;
		this.resultControl = resultControl;
	}

	internal void ExecuteQuery()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-QueryOnServer-Execute", TaggingUtilities.ReserveTag(8230725u), TaggingUtilities.ReserveTag(8230726u), TaggingUtilities.ReserveTag(8230727u), (SPLogType)0);
		try
		{
			SearchExecutor searchExecutor = new SearchExecutor();
			searchExecutor.ExecuteQueryAsync(CreateQuery()).ContinueWith(delegate(Task<ResultTableCollection> task)
			{
				using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("DelveMeAspx-QueryOnServer-ExecuteTask", TaggingUtilities.ReserveTag(8230728u), TaggingUtilities.ReserveTag(8230729u), TaggingUtilities.ReserveTag(8230730u), (SPLogType)0);
				SearchResult searchResult = null;
				try
				{
					searchResult = ResultMapper.Map(task.Result);
				}
				catch (Exception ex2)
				{
					sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(8230731u), ex2);
					resultControl.CancelResult(this);
					return;
				}
				resultControl.Flush(this, searchResult);
				sPReliabilityMonitor2.Success();
			});
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8230732u), ex);
			resultControl.CancelResult(this);
			return;
		}
		sPReliabilityMonitor.Success();
	}

	private Microsoft.Office.Server.Search.Query.Query CreateQuery()
	{
		KeywordQuery keywordQuery = new KeywordQuery(Site);
		keywordQuery.BypassResultTypes = true;
		keywordQuery.ClientType = "PulseWeb";
		keywordQuery.EnableQueryRules = false;
		keywordQuery.ProcessBestBets = false;
		keywordQuery.ProcessPersonalFavorites = false;
		keywordQuery.QueryTemplate = QueryTemplate;
		keywordQuery.RankingModelId = "0C77DED8-C3EF-466D-929D-905670EA1D72";
		keywordQuery.RowLimit = RowLimit;
		KeywordQuery keywordQuery2 = keywordQuery;
		keywordQuery2.SelectProperties.AddRange(ManagedProperties);
		SetQueryPropertyValue(keywordQuery2, "TitleBasedSummaries", "true");
		SetQueryPropertyValue(keywordQuery2, "GraphQuery", GetGraphQuery());
		SetQueryPropertyValue(keywordQuery2, "GraphRankingModel", GetRankingModel());
		return keywordQuery2;
	}

	private static void SetQueryPropertyValue(KeywordQuery query, string key, string value)
	{
		query.KeywordQueryProperties_Client.SetQueryPropertyValue(key, new QueryPropertyValue
		{
			StrVal = value,
			QueryPropertyValueTypeIndex = 1
		});
	}

	internal long GetQueryHash()
	{
		long num = 0L;
		char[] array = GetQueryHashBaseString().ToLower(CultureInfo.InvariantCulture).ToCharArray();
		foreach (char c in array)
		{
			num ^= (int)(((uint)c << 16) | c);
		}
		return num;
	}

	internal string GetQueryHashBaseString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Join(",", ManagedProperties));
		stringBuilder.Append(",");
		stringBuilder.Append(QueryTemplate);
		return stringBuilder.ToString();
	}

	protected abstract string GetGraphQuery();

	protected abstract string GetRankingModel();
}
