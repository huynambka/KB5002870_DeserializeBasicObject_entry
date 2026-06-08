using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListWebApplicationsPage : SelectWebApplicationPage
{
	protected override string CookieCurrentId
	{
		get
		{
			return ContextSelector<SPWebApplication>.CookieCurrentId;
		}
		set
		{
			ContextSelector<SPWebApplication>.CookieCurrentId = value;
		}
	}
}
