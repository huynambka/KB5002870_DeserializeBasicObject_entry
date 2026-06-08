using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security.SandboxLogging;

namespace Microsoft.SharePoint.Utilities;

internal class SandboxLog : ILog
{
	public bool DebugAssertTag(uint tag, string formatString, params object[] args)
	{
		ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, formatString, args);
		return true;
	}

	public bool HandleDebugAssertTag(uint tag, string message)
	{
		ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "{0}", message);
		return true;
	}

	public void HandleShipAssertSzTag(uint tag, string message)
	{
		ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "{0}", message);
	}

	public void HandleShipAssertTag(uint tag)
	{
		ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Ship assert failed");
	}

	public void HandleTraceTag(uint tag, UlsTraceLevel level, string message)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, (ULSTraceLevel)level, "{0}", message);
	}
}
