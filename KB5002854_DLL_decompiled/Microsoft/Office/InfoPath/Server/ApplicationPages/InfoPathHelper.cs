using System.Web;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

internal static class InfoPathHelper
{
	internal static void EnsureFrameOptionsHeader(HttpContext context)
	{
		if (context != null && context.Items != null && !context.Items.Contains("FrameOptionsHeaderSet"))
		{
			context.Response.AddHeader("X-FRAME-OPTIONS", "SAMEORIGIN");
			context.Items.Add("FrameOptionsHeaderSet", string.Empty);
		}
	}
}
