using System.Web;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class CGenUtil
{
	public static string CurrentUser => HttpContext.Current.User.Identity.Name;
}
