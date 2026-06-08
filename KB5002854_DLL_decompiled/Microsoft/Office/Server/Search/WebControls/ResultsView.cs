using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public enum ResultsView
{
	[Resources("", "", "SearchResults_CRRelevance")]
	Relevance,
	[Resources("", "", "SearchResults_CRDate")]
	Modified_Date
}
