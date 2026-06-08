using System;
using System.Reflection;
using System.Web.Hosting;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Application;

public class AccessServerPreload : IProcessHostPreloadClient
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
			ULS.SendTraceTag(17698946u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerPreload.Preload: Failed to set the correlation context for Preload. Error message {0}", ex.Message);
		}
		ULS.SendTraceTag(16783321u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerPreload.Preload: Starting in App Domain '{0}'.", AppDomain.CurrentDomain.FriendlyName);
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.Access14AdsHealthCheck);
		if (accessFeature.IsFeatureFlighted())
		{
			WarmupDefaultAppDomain();
			PreloadAds();
		}
		else
		{
			ULS.SendTraceTag(16783322u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerPreload.Preload: Feature not flighted. Skipping execution.");
		}
		ULS.SendTraceTag(16783323u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerPreload.Preload: End.");
		if (flag)
		{
			ULS.CorrelationEnd();
		}
	}

	private static void PreloadAds()
	{
		try
		{
			ULS.SendTraceTag(16783324u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerPreload.PreloadADS: Start");
			_ = AccessServerSession.AdsLoadBalancer;
			ULS.SendTraceTag(16783326u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerPreload.PreloadADS: Successful.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16783327u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerPreload.PreloadADS: Failed with Exception: {0}", ex);
		}
	}

	private static void WarmupDefaultAppDomain()
	{
		ULS.SendTraceTag(17949467u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerPreload.WarmupDefaultAppDomain: Start");
		try
		{
			AppDomain defaultDomain = AppDomains.DefaultDomain;
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			defaultDomain.CreateInstance(executingAssembly.FullName, "Microsoft.Office.Access.Server.Application.AppDomainInitializer");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17949468u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "AccessServerPreload.WarmupDefaultAppDomain: Failed with Exception: {0}", ex);
		}
		ULS.SendTraceTag(17949469u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerPreload.WarmupDefaultAppDomain: End");
	}
}
