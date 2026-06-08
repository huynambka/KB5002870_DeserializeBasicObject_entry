using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IProfileGetUserResponse
{
	IProfileUserData UserData { get; }

	IProfileResponseData ResponseData { get; }

	IReadOnlyCollection<IProfileRequestError> Errors { get; }
}
