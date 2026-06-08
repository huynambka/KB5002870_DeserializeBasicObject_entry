using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
public interface IPPTServer
{
	bool Open(InOpenParams inParams, out OutOpenParams outParams, out IPPTServerDoc pptServerDoc);

	IPPTServerDoc GetOpenServerDoc();

	void ReportUnManagedUnhandledException(IntPtr exceptionPointers);

	bool RunUnitTests();
}
