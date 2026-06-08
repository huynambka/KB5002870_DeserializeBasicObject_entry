using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class SbLogRdm : SbLog
{
	private static object logLockObject = new object();

	internal static void Init()
	{
		if (SbLog.Get() == null)
		{
			lock (logLockObject)
			{
				SbLog.Init((SbLog)(object)new SbLogRdm());
			}
		}
	}

	public override void SbTrace(string msg)
	{
		Logger.Current.LogMessageTag(1844174u, LogCategory.RDM, LogTraceLevel.Verbose, msg);
	}

	public override void SbDebugAssert(string msg)
	{
		Logger.Current.LogMessageTag(1844175u, LogCategory.RDM, LogTraceLevel.Medium, msg);
	}

	public override void SbShipAssert(string msg)
	{
		Logger.Current.LogMessageTag(1844176u, LogCategory.RDM, LogTraceLevel.Medium, msg);
	}

	public override void SbUnhandledException(string msg)
	{
		Logger.Current.LogMessageTag(1844177u, LogCategory.RDM, LogTraceLevel.High, msg);
	}
}
