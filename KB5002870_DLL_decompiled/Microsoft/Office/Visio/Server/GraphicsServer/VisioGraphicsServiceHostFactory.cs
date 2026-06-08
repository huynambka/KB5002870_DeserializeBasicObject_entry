using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Calculation;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Server.Render;
using Microsoft.Office.Visio.Server.SPIntegration;
using Microsoft.Office.Visio.Server.TextServices;
using Microsoft.SharePoint;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

public sealed class VisioGraphicsServiceHostFactory : ServiceHostFactory
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ULS.SendTraceTag(1668560762u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceHostFactory.CreateServiceHost: Creating ServiceHost.");
		ServiceHostBase serviceHostBase = base.CreateServiceHost(constructorString, baseAddresses);
		serviceHostBase.Opening += OnServiceHostOpening;
		serviceHostBase.Closed += OnServiceHostClosed;
		SPServiceHostOperations.Configure(serviceHostBase, (SPServiceAuthenticationMode)0);
		return serviceHostBase;
	}

	private static void OnServiceHostOpening(object sender, EventArgs e)
	{
		try
		{
			Logger.Current = UlsLogger.Instance;
			FormulaBase.Provider = Formula.Provider;
			Renderer.StartSB();
			Microsoft.Office.Visio.Server.TextServices.TextServices.InitVUtils();
			long maxCacheSize = VisioServerContext.Default.ConfigurationManager.ServiceSettings.MaxCacheSize;
			DiskCache.Start(null, checked(maxCacheSize * 1048576));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1946709u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioGraphicsServiceHostFactory.OnServiceHostOpening: Exception={0}", ex);
			throw;
		}
	}

	private static void OnServiceHostClosed(object sender, EventArgs e)
	{
		DiskCache.Shutdown();
		Microsoft.Office.Visio.Server.TextServices.TextServices.UninitVUtils();
		Renderer.StopSB();
	}
}
