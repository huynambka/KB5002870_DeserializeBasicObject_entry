using System.Web;
using System.Web.UI;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SPSCommon
{
	private static bool ShouldStopProcessingRequest(Page page)
	{
		try
		{
			if (page != null && page.Response != null)
			{
				return !page.Response.IsClientConnected;
			}
			return false;
		}
		catch (HttpException)
		{
			return false;
		}
	}

	public static void StopProcessingRequestIfNotNeeded(Page page)
	{
		if (ShouldStopProcessingRequest(page))
		{
			page.Response.End();
		}
	}
}
