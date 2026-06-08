using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "AEB0DDA7-3371-4E99-8063-9AFF83BB44E6", IsBeta = true)]
[SubsetCallableType]
internal class SharingResult
{
	[ClientCallableProperty(SetProperty = false)]
	internal string PermissionsPageRelativeUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SPSharingUserCollection UsersWithAccessRequests { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SharingOperationStatusCode StatusCode { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string ErrorMessage { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal List<UserSharingResult> UniquelyPermissionedUsers { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SPGroupCollection GroupsSharedWith { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SPGroup GroupUsersAddedTo { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal List<UserSharingResult> UsersAddedToGroup { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal List<SPInvitationCreationResult> InvitedUsers { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string Name { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string Url { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string IconUrl { get; set; }

	internal ShareMode ShareMode { get; set; }

	internal int NumberOfUsers { get; set; }

	internal int NumberOfGroups { get; set; }

	internal int NumberOfExternalUsers { get; set; }

	internal SharingResult()
	{
		StatusCode = SharingOperationStatusCode.CompletedSuccessfully;
	}

	internal SharingResult(string errorMessage, SharingOperationStatusCode statusCode)
	{
		ErrorMessage = errorMessage;
		StatusCode = statusCode;
	}
}
