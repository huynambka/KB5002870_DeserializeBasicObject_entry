using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class MonitoredWrapperPreviewService : IRemotePreviewService
{
	private readonly IRemotePreviewService service;

	public MonitoredWrapperPreviewService(IRemotePreviewService service)
	{
		this.service = service;
	}

	public SPChunkedStream GetPreview(HttpContext httpContext, SPFile spFile, out string mimeType, params string[] args)
	{
		using (new SPMonitoredScope(service.GetType().Name, TraceSeverity.Medium))
		{
			return service.GetPreview(httpContext, spFile, out mimeType, args);
		}
	}
}
