using System;
using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Application;

internal class AppDomainInitializer : MarshalByRefObject
{
	public AppDomainInitializer()
	{
		ULS.SendTraceTag(17949470u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AppDomainInitializer: Begin warm-up for AppDomain '{0}'; Default={1}", AppDomain.CurrentDomain.FriendlyName, AppDomain.CurrentDomain.IsDefaultAppDomain());
		InitializeFlighting();
		ULS.SendTraceTag(17949471u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AppDomainInitializer: End warm-up for AppDomain '{0}'; Default={1}", AppDomain.CurrentDomain.FriendlyName, AppDomain.CurrentDomain.IsDefaultAppDomain());
	}

	private static void InitializeFlighting()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.Access14AdsHealthCheck);
		if (accessFeature.IsFeatureFlighted())
		{
			ULS.SendTraceTag(17949472u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AppDomainInitializer.InitializeFlighting: Flighting initialized in AppDomain '{0}'", AppDomain.CurrentDomain.FriendlyName);
		}
		stopwatch.Stop();
		ULS.SendTraceTag(17949473u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AppDomainInitializer.InitializeFlighting: Flighting initialized in AppDomain '{0}' in {1} ms", AppDomain.CurrentDomain.FriendlyName, stopwatch.ElapsedMilliseconds);
	}
}
