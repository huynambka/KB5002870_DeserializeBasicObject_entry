using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPTracer
{
	void LogEvent(object e, SPLogLevel level = (SPLogLevel)4, [CallerMemberName] string memberName = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int lineNumber = 0);

	void SendTraceTag(uint tagId, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data);
}
