using System;

namespace Microsoft.Office.Web.ActivityManagement;

public class AddActivityResult
{
	public Guid Id { get; }

	public AddActivityResultStatus Status { get; }

	public string Message { get; }

	public ActivityType ActivityType { get; }

	public AddActivityResult(Guid id, AddActivityResultStatus status, string message, ActivityType activityType)
	{
		Id = id;
		Status = status;
		Message = message;
		ActivityType = activityType;
	}
}
