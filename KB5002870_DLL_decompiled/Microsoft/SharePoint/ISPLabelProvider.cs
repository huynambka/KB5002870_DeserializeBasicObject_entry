using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

internal interface ISPLabelProvider
{
	ISPLabel GetLabelById(SPSiteSubscription siteSubscription, SPWebApplication webApplication, string labelId);
}
