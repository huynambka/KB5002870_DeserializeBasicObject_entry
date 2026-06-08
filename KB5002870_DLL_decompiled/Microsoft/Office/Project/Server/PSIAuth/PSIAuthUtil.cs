using System.Web;
using System.Web.Security;

namespace Microsoft.Office.Project.Server.PSIAuth;

internal class PSIAuthUtil
{
	public static readonly string PsUserGuidKey = "PSUserGuid";

	public static readonly string PsUserNameKey = "PSUserName";

	public static readonly string PSTrackingGuidKey = "PSTrackingGuid";

	public static string GetRedirectUrl(HttpContext httpContext)
	{
		if (httpContext.Request.Params["LoginRedirect"] != null)
		{
			return HttpUtility.UrlDecode(httpContext.Request.Params["LoginRedirect"]);
		}
		return "~/default.aspx";
	}

	public static void Signout()
	{
		FormsAuthentication.SignOut();
	}
}
