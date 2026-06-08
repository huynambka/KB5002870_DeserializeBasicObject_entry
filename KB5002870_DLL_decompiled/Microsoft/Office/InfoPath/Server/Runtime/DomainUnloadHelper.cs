using System;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal sealed class DomainUnloadHelper
{
	static DomainUnloadHelper()
	{
		AppDomain.CurrentDomain.DomainUnload += DomainUnloadHandler;
		ULS.SendTraceTag(1831953209u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "IPFS has just come up in AppDomain {0}", AppDomain.CurrentDomain.FriendlyName);
	}

	internal static void EnsureDomainUnloadHandlerAttached()
	{
	}

	private static void DomainUnloadHandler(object sender, EventArgs args)
	{
		if (AppDomain.CurrentDomain.FriendlyName.StartsWith("ConversionAppDomain-", StringComparison.Ordinal))
		{
			ULS.SendTraceTag(1831953249u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Forms Server Conversion AppDomain is unloading.");
		}
		else
		{
			ConverterSqm.ReportSolutionConvertedDataOnAppDomainUnLoad();
		}
	}
}
