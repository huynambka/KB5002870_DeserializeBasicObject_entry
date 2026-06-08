using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{56593357-67A4-41F7-B6D8-CCE2D1013AFE}", ValueObject = true)]
internal sealed class SPInvitationCreationResult
{
	private bool succeeded;

	private Uri invitationLink;

	private string email;

	[ClientCallableProperty(SetProperty = false)]
	internal bool Succeeded
	{
		get
		{
			return succeeded;
		}
		set
		{
			succeeded = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal string Email
	{
		get
		{
			return email;
		}
		set
		{
			email = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal Uri InvitationLink
	{
		get
		{
			return invitationLink;
		}
		set
		{
			invitationLink = value;
		}
	}

	internal SPInvitationCreationResult(bool succeeded, string email)
	{
		this.succeeded = succeeded;
		this.email = email;
	}
}
