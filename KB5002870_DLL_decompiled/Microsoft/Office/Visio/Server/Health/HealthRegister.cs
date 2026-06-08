using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.Visio.Server.Health;

internal static class HealthRegister
{
	internal static void RegisterHealthRules()
	{
		ULS.SendTraceTag(1650667617u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "HealthRegister::RegisterHealthRules()");
		IDictionary<Type, Exception> dictionary = SPHealthAnalyzer.RegisterRules(Assembly.GetExecutingAssembly());
		if (dictionary == null)
		{
			return;
		}
		if (dictionary.Count == 0)
		{
			ULS.SendTraceTag(1650667618u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "HealthRegister::RegisterHealthRules(): Success");
			return;
		}
		foreach (Type key in dictionary.Keys)
		{
			ULS.SendTraceTag(1650667619u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "HealthRegister::RegisterHealthRules: Failed. {0}: {1}", key, dictionary[key].Message);
		}
	}

	internal static void UnRegisterHealthRules()
	{
		ULS.SendTraceTag(1650667620u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "HealthRegister::UnRegisterHealthRules");
		IDictionary<Type, Exception> dictionary = SPHealthAnalyzer.UnregisterRules(Assembly.GetExecutingAssembly());
		if (dictionary == null)
		{
			return;
		}
		if (dictionary.Count == 0)
		{
			ULS.SendTraceTag(1650667621u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "HealthRegister::UnRegisterHealthRules: Success");
			return;
		}
		foreach (Type key in dictionary.Keys)
		{
			ULS.SendTraceTag(1650667622u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "HealthRegister::UnRegisterHealthRules: Failed. {0}: {1}", key, dictionary[key].Message);
		}
	}
}
