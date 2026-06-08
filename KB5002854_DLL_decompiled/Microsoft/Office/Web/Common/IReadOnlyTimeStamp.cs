using System;

namespace Microsoft.Office.Web.Common;

public interface IReadOnlyTimeStamp
{
	bool Stamped { get; }

	TimeSpan Age { get; }

	bool HasExpired(int timeoutInSeconds);

	bool HasExpiredMs(int timeoutInMilliseconds);

	IReadOnlyTimeStamp CloneAsReadOnly();
}
