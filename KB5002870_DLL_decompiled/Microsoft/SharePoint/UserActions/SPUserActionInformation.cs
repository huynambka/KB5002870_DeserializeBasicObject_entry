using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserActions;

internal class SPUserActionInformation
{
	internal Guid DocId { get; set; }

	internal SPUserActionEntityType EntityType { get; set; }

	internal int EntityId { get; set; }

	internal SPUserActionType Type { get; set; }

	internal DateTime Time { get; set; }

	internal SPPrincipalInfo User { get; set; }

	internal SPUserActionInformation()
	{
	}

	internal SPUserActionInformation(SPUser user)
	{
		User = SPPrincipalInfo.CreateFromSPUser(user);
	}
}
