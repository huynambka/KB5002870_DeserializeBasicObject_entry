using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Errors;

internal class PSErrorRouter : IErrorRouter
{
	public ErrorRouterInfo GetErrorRouterInfo(ULSEvent evtId)
	{
		ErrorRouterInfo errorRouterInfo = new ErrorRouterInfo();
		errorRouterInfo.ULSTraceLevel = ULSTraceLevel.Medium;
		errorRouterInfo.SendTrace = true;
		if (evtId != null)
		{
			errorRouterInfo.SendEvent = true;
		}
		else
		{
			errorRouterInfo.SendEvent = false;
		}
		return errorRouterInfo;
	}
}
