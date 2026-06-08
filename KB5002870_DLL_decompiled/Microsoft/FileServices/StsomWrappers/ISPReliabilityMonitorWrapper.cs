using System;
using System.Collections.Generic;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPReliabilityMonitorWrapper : IDisposable
{
	void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null);

	void Success();

	void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null);

	void UnexpectedFailure(string message, Dictionary<string, object> properties = null);

	void UnexpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null);

	void UnexpectedFailure(uint tag, string message, Dictionary<string, object> properties = null);
}
