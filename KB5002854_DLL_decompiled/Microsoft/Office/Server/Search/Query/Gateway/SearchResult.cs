using System.Data;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class SearchResult
{
	public int DocCount { get; internal set; }

	public int DocCountIncludingDuplicates { get; internal set; }

	public int Hits { get; internal set; }

	public long MaxRank { get; internal set; }

	public long TimeUsed { get; internal set; }

	public string TimeToSearch { get; internal set; }

	public DataTable BestBetsAsDataTable { get; internal set; }

	public DataTable VisualBestBetsAsDataTable { get; internal set; }

	public DataTable ItemsAsDataTable { get; internal set; }

	public DataTable RefinersAsDataTable { get; internal set; }

	public DataTable SuggestionsAsDataTable { get; internal set; }

	public DataTable ModificationsAsDataTable { get; internal set; }

	public DataTable KeywordDefinitionAsDataTable { get; internal set; }
}
