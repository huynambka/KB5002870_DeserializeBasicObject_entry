using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security.SandboxLogging;

namespace Microsoft.Office.DocumentManagement.VideoSets.Internal.LogUtility;

internal class SandboxLog : ILog
{
	void ILog.HandleTraceTag(uint dwTag, UlsTraceLevel logLevel, string message)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		ULS.SendTraceTag(dwTag, ULSCat.msoulscatUnknown, (ULSTraceLevel)logLevel, "{0}", message);
	}

	bool ILog.HandleDebugAssertTag(uint dwTag, string message)
	{
		return false;
	}

	void ILog.HandleShipAssertSzTag(uint dwTag, string message)
	{
	}

	void ILog.HandleShipAssertTag(uint dwTag)
	{
	}
}
