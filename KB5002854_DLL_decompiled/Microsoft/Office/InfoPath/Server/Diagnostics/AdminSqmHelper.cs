using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Diagnostics;

internal static class AdminSqmHelper
{
	internal enum Caller
	{
		CommandLine,
		UI,
		ObjectModel
	}

	internal static void Report(Caller callerType, AdminSqmPoints methodName)
	{
		ULS.SendTraceTag(1831959139u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose, "Report Admin OM SQM: caller={0}, method={1}.", (int)callerType, (int)methodName);
	}
}
