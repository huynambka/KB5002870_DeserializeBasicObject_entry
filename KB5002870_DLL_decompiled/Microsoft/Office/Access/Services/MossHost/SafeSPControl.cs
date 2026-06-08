using System.Web;

namespace Microsoft.Office.Access.Services.MossHost;

internal class SafeSPControl
{
	internal static SafeSPWeb GetContextWeb(HttpContext httpContext)
	{
		return new SafeSPWeb(httpContext);
	}

	internal static void SetContextWeb(HttpContext context, SafeSPWeb web)
	{
		web.SetContextWeb(context);
	}
}
