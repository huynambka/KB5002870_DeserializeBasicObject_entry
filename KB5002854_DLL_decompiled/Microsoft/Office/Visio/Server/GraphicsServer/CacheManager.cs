using System.Globalization;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class CacheManager
{
	internal static Cache VisioCache => HttpRuntime.Cache;

	internal static string GetRenderedFileKey(DiagramRequest request)
	{
		ULS.SendTraceTag(1647601508u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering CacheManager.GetRenderedFileKey");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Rendered");
		stringBuilder.Append(((BaseRequestContract)request).FileUri.ToString().Trim());
		stringBuilder.Append(((BaseRequestContract)request).PageNumber.ToString(NumberFormatInfo.InvariantInfo).Trim());
		if (!request.IsStaticPage)
		{
			stringBuilder.Append(Thread.CurrentPrincipal.Identity.Name);
		}
		return stringBuilder.ToString().ToUpperInvariant();
	}

	internal static string GetRenderedCacheKey(DiagramRequest request)
	{
		ULS.SendTraceTag(1647601509u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering CacheManager.GetRenderedCacheKey");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Rendered");
		stringBuilder.Append(((BaseRequestContract)request).FileUri.ToString().Trim());
		return stringBuilder.ToString().ToUpperInvariant();
	}

	internal static string GetRenderedImageFileKey(DiagramRequest request)
	{
		ULS.SendTraceTag(1647601510u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering CacheManager.GetRenderedImageFileKey");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RenderedImage");
		stringBuilder.Append(((BaseRequestContract)request).FileUri.ToString().Trim());
		stringBuilder.Append(request.Resolution.ToString(NumberFormatInfo.InvariantInfo).Trim());
		stringBuilder.Append(((BaseRequestContract)request).PageNumber.ToString(NumberFormatInfo.InvariantInfo).Trim());
		if (request.HcSettings != null && request.HcSettings.IsHighContrast)
		{
			stringBuilder.Append(request.HcSettings.BackgroundColor + request.HcSettings.ForegroundColor);
		}
		if (!request.IsStaticPage)
		{
			stringBuilder.Append(Thread.CurrentPrincipal.Identity.Name);
		}
		return stringBuilder.ToString().ToUpperInvariant();
	}

	internal static string GetRenderedImageCacheKey(DiagramRequest request)
	{
		ULS.SendTraceTag(1647601511u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering CacheManager.GetRenderedImageCacheKey");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RenderedImage");
		stringBuilder.Append(((BaseRequestContract)request).FileUri.ToString().Trim());
		if (request.HcSettings != null && request.HcSettings.IsHighContrast)
		{
			stringBuilder.Append(request.HcSettings.BackgroundColor + request.HcSettings.ForegroundColor);
		}
		return stringBuilder.ToString().ToUpperInvariant();
	}

	internal static string GetPublishedFileKey(DiagramRequest request)
	{
		ULS.SendTraceTag(1647601512u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering CacheManager.GetPublishedFileKey");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Published");
		stringBuilder.Append(((BaseRequestContract)request).FileUri.ToString().Trim());
		if (request.HcSettings != null && request.HcSettings.IsHighContrast)
		{
			stringBuilder.Append(request.HcSettings.BackgroundColor + request.HcSettings.ForegroundColor);
		}
		return stringBuilder.ToString().ToUpperInvariant();
	}

	internal static string GetODCKey(string odcFileUrl)
	{
		ULS.SendTraceTag(1647601513u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering CacheManager.GetODCKey");
		return odcFileUrl.Trim().ToUpperInvariant();
	}
}
