using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Interfaces;

internal interface ISharePointMonitor : IDisposable
{
	void Success(Dictionary<string, object> properties = null);

	void ExpectedFailure(uint tag, string message, Dictionary<string, object> properties = null);

	void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null);

	void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null);

	void WriteUsageTag(uint tag, string devCommentIgnored, Dictionary<string, object> props);
}
