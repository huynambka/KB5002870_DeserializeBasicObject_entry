using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterTimer
{
	private DataAdapterTimer()
	{
	}

	internal static void ReportExecutionTime(long milliseconds)
	{
		SQMDP dpId = ((milliseconds <= 50) ? SQMDP.DATAID_IPFSQUERYRESPONSETIME50 : ((milliseconds <= 100) ? SQMDP.DATAID_IPFSQUERYRESPONSETIME100 : ((milliseconds <= 200) ? SQMDP.DATAID_IPFSQUERYRESPONSETIME200 : ((milliseconds <= 500) ? SQMDP.DATAID_IPFSQUERYRESPONSETIME500 : ((milliseconds <= 1000) ? SQMDP.DATAID_IPFSQUERYRESPONSETIME1000 : ((milliseconds <= 2000) ? SQMDP.DATAID_IPFSQUERYRESPONSETIME2000 : ((milliseconds > 5000) ? SQMDP.DATAID_IPFSQUERYRESPONSETIMEMORETHEN5000 : SQMDP.DATAID_IPFSQUERYRESPONSETIME5000)))))));
		InfoPathSqm.IncrementOne(dpId);
	}
}
