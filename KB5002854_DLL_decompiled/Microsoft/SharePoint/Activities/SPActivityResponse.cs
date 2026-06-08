using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(Name = "ActivityClientResponse", ServerTypeId = "3356F279-C9C6-430D-AF57-8126E82B8BC5", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class SPActivityResponse
{
	[ClientCallableType]
	public enum SPActivityResponseStatus
	{
		Success,
		UnknownError,
		BadRequest,
		AccessDenied,
		ActivityNotFound,
		ActivityAlreadyExists,
		Disabled,
		InternalError
	}

	[ClientCallable(Name = "status")]
	public SPActivityResponseStatus Status { get; set; }

	[ClientCallable(Name = "message")]
	public string Message { get; set; }

	[ClientCallable(Name = "id")]
	public Guid Id { get; set; }

	[ClientCallable(Name = "serverId")]
	public string ServerId { get; set; }

	internal SPActivityResponse()
	{
		Status = SPActivityResponseStatus.Success;
	}
}
