using System.Web;

namespace Microsoft.Office.Server.WebControls;

internal class CGenUtil
{
	public static string CurrentUser => HttpContext.Current.User.Identity.Name;
}
