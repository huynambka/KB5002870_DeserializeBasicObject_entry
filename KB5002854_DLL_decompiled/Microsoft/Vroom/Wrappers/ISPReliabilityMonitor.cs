using System;
using System.Collections.Generic;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPReliabilityMonitor : IDisposable
{
	void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null);

	void Success(Dictionary<string, object> properties = null);

	void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null);

	void UnexpectedFailure(string message, Dictionary<string, object> properties = null);

	void UnexpectedFailure(uint tag, string message, Dictionary<string, object> properties = null);

	void UnexpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null);
}
