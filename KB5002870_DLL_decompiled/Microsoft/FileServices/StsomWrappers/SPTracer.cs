using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPTracer : ISPTracer
{
	public static ISPTracer Instance { get; internal set; }

	static SPTracer()
	{
		Instance = new SPTracer();
	}

	public void LogEvent(object e, SPLogLevel level = (SPLogLevel)4, [CallerMemberName] string memberName = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int lineNumber = 0)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SPLogger.LogEvent(e, level, memberName, filePath, lineNumber);
	}

	public void SendTraceTag(uint tagId, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(tagId, categoryID, level, output, data);
	}
}
