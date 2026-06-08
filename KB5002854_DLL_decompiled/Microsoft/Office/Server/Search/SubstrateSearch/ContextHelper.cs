using System.Web;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class ContextHelper
{
	private const string Referer = "Referer";

	internal static string GetLoginName(this SPContext context)
	{
		if (context == null || context.Web == null || context.Web.CurrentUser == null)
		{
			return null;
		}
		return ((SPPrincipal)context.Web.CurrentUser).LoginName;
	}

	internal static string GetReferer()
	{
		if (HttpContext.Current == null || HttpContext.Current.Request == null || HttpContext.Current.Request.Headers == null)
		{
			return null;
		}
		return HttpContext.Current.Request.Headers["Referer"];
	}
}
