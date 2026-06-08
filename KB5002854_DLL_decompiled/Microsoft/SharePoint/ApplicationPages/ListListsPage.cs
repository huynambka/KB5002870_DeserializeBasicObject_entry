using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListListsPage : SelectListPage
{
	protected override string CookieCurrentId
	{
		get
		{
			return ContextSelector<SPSiteAdministration>.CookieCurrentId;
		}
		set
		{
			ContextSelector<SPSiteAdministration>.CookieCurrentId = value;
		}
	}
}
