using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public enum PeopleResultsView
{
	[Resources("", "", "SearchResults_CRRelevance")]
	Relevance,
	[Resources("", "", "SearchResults_PCRSocialDistance")]
	SocialDistance,
	[Resources("", "", "SearchResults_PCRName")]
	Name
}
