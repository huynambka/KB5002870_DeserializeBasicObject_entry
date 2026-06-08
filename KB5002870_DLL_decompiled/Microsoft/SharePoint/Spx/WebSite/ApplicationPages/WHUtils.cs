using System.Web;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public static class WHUtils
{
	public static string GetStyleForEditorOnlyMode()
	{
		HttpRequest request = HttpContext.Current.Request;
		if (IsEmailEditMode(request))
		{
			return "display:none;";
		}
		return string.Empty;
	}

	public static bool IsEmailEditMode(HttpRequest request)
	{
		if (request == null)
		{
			return false;
		}
		return request.QueryString["editMode"] == "email";
	}
}
