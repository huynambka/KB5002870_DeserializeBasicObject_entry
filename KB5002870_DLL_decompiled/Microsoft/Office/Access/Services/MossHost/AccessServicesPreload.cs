using System;
using System.Reflection;
using System.Web.Hosting;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.Proxy;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.MossHost;

public class AccessServicesPreload : IProcessHostPreloadClient
{
	public void Preload(string[] parameters)
	{
		bool flag = true;
		try
		{
			ULS.CorrelationStart(default(Guid));
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(17698947u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.Preload: Failed to set the correlation context for Preload. Error message {0}", ex.Message);
		}
		ULS.SendTraceTag(6923683u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.Preload: Starting in App Domain '{0}'.", AppDomain.CurrentDomain.FriendlyName);
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessAdsHealthCheck);
		if (accessFeature.IsFeatureFlighted())
		{
			WarmupDefaultAppDomain();
			PreloadADS();
			PreloadApplicationHostPeer();
		}
		else
		{
			ULS.SendTraceTag(6923716u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.Preload: Feature not flighted. Skipping execution.");
		}
		ULS.SendTraceTag(6923712u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.Preload: End.");
		if (flag)
		{
			ULS.CorrelationEnd();
		}
	}

	private static void PreloadADS()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "PreloadADS");
		try
		{
			ULS.SendTraceTag(6923713u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.PreloadADS: Start");
			_ = AccessServerSession.AdsLoadBalancer;
			ULS.SendTraceTag(6923715u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.PreloadADS: Successful.");
		}
		catch (Exception ex)
		{
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			ULS.SendTraceTag(6923717u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.PreloadADS: Failed with Exception: {0}", ex);
		}
	}

	private static void PreloadApplicationHostPeer()
	{
		ULS.SendTraceTag(7637062u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.PreloadApplicationHostPeer: Start.");
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "PreloadApplicationHostPeer"))
		{
			try
			{
				Microsoft.Office.Access.Services.OM.ApplicationHost.GetApplicationPoolAccountName();
			}
			catch (Exception ex)
			{
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				ULS.SendTraceTag(7637063u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.PreloadApplicationHostPeer: Failed with Exception: {0}", ex);
			}
		}
		ULS.SendTraceTag(7637064u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.PreloadApplicationHostPeer: Successful.");
	}

	private static void WarmupDefaultAppDomain()
	{
		ULS.SendTraceTag(17949526u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.WarmupDefaultAppDomain: Start");
		try
		{
			AppDomain defaultDomain = AppDomains.DefaultDomain;
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			AssemblyName assemblyName = null;
			AssemblyName[] referencedAssemblies = executingAssembly.GetReferencedAssemblies();
			foreach (AssemblyName assemblyName2 in referencedAssemblies)
			{
				ULS.SendTraceTag(17949527u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Current Assembly name: {0}", assemblyName2.Name);
				if (assemblyName2.Name.Equals("Microsoft.Office.Access.Services"))
				{
					assemblyName = assemblyName2;
					break;
				}
			}
			defaultDomain.CreateInstance(assemblyName.FullName, "Microsoft.Office.Access.Services.Proxy.AppDomainInitializer");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17949528u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesPreload.WarmupDefaultAppDomain: Failed with Exception: {0}", ex);
		}
		ULS.SendTraceTag(17949529u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesPreload.WarmupDefaultAppDomain: End");
	}
}
