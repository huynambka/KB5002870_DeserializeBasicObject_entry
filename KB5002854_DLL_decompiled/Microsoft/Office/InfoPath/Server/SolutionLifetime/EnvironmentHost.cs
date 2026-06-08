using System.Web;
using Microsoft.Office.InfoPath.Server.Controls;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class EnvironmentHost : Environment
{
	public override bool IsBrowser => true;

	public override bool IsMobile
	{
		get
		{
			if (HttpContext.Current != null)
			{
				return IsRequestFromMobileDevice();
			}
			return false;
		}
	}

	private static bool IsRequestFromMobileDevice()
	{
		HttpRequest request = HttpContext.Current.Request;
		FormServerPageQueryParameters formServerPageQueryParameters = new FormServerPageQueryParameters(request);
		if (request.Browser.IsMobileDevice || formServerPageQueryParameters.OpenIn == OpenIn.Mobile || MobileFormServerPage.IsMobileRendering(HttpContext.Current))
		{
			return true;
		}
		return false;
	}
}
