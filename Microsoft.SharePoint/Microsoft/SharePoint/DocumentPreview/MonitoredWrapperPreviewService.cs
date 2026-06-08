using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A06 RID: 6662
	internal class MonitoredWrapperPreviewService : IRemotePreviewService
	{
		// Token: 0x06010C4A RID: 68682 RVA: 0x0067CCD8 File Offset: 0x0067AED8
		public MonitoredWrapperPreviewService(IRemotePreviewService service)
		{
			this.service = service;
		}

		// Token: 0x06010C4B RID: 68683 RVA: 0x0067CCE8 File Offset: 0x0067AEE8
		public SPChunkedStream GetPreview(HttpContext httpContext, SPFile spFile, out string mimeType, params string[] args)
		{
			SPChunkedStream preview;
			using (new SPMonitoredScope(this.service.GetType().Name, TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				preview = this.service.GetPreview(httpContext, spFile, out mimeType, args);
			}
			return preview;
		}

		// Token: 0x0400ABEB RID: 44011
		private readonly IRemotePreviewService service;
	}
}
