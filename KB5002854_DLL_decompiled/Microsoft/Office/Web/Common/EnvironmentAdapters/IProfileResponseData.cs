using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IProfileResponseData
{
	bool Called { get; }

	bool Success { get; }

	string Message { get; }

	string ServerName { get; }

	long ElapsedMilliseconds { get; }

	IReadOnlyCollection<string> ExtendedInfo { get; }
}
