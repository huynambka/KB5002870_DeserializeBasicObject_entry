using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IProfileRequestError
{
	string ResultCode { get; }

	string ErrorCode { get; }

	string Message { get; }

	IReadOnlyCollection<string> ExtendedInfo { get; }
}
