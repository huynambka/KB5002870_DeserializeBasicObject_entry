using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

public enum QueryType
{
	[Resources("", "", "SiteRegQueryWebPart_QueryType_BestBets_PropertyName")]
	BestBets,
	[Resources("", "", "SiteRegQueryWebPart_QueryType_NewestSites_PropertyName")]
	NewestSites,
	[Resources("", "", "SiteRegQueryWebPart_QueryType_MySites_PropertyName")]
	MySites
}
