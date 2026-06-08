using System;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class HealthAnalyzerRegistration
{
	internal static void RegisterHealthRules()
	{
		try
		{
			SPHealthAnalyzer.RegisterRules(Assembly.GetExecutingAssembly());
		}
		catch (TypeInitializationException ex)
		{
			ULS.SendTraceTag(1831957353u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Monitorable, ex.ToString());
			throw;
		}
	}
}
