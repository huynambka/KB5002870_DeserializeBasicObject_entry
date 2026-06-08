using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web.Hosting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Visio.Server;

public class VisioServicesPreload : IProcessHostPreloadClient
{
	public void Preload(string[] parameters)
	{
		try
		{
			ULS.SendTraceTag(7407508u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioServicesPreload.Preload: Start.");
			LoadVisioGraphicsService();
			ULS.SendTraceTag(7407509u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioServicesPreload.Preload: Successful.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7407510u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Unexpected, "VisioServicesPreload.Preload: Failed with Exception: '{0}'.", ex);
		}
	}

	private void LoadVisioGraphicsService()
	{
		ULS.SendTraceTag(7407511u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioServicesPreload.LoadVisioGraphicsService: Start.");
		VisioGraphicsServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<VisioGraphicsServiceInstance>();
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = (VisioGraphicsServiceApplication)(object)((IEnumerable<SPServiceApplication>)((SPServiceInstance)value).Service.Applications).FirstOrDefault();
		string text = $"\\{((SPIisWebServiceApplication)visioGraphicsServiceApplication).IisApplicationName}\\VisioGraphicsService.svc";
		ULS.SendTraceTag(7407512u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioServicesPreload.LoadVisioGraphicsService: VGS Virtual Path: {0}.", text);
		ServiceHostingEnvironment.EnsureServiceAvailable(text);
		ULS.SendTraceTag(7407513u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioServicesPreload.LoadVisioGraphicsService: End.");
	}
}
