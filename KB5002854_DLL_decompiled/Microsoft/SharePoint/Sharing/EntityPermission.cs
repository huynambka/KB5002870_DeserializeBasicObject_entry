using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "6C146C91-E313-46EC-ADA6-BC22C368327E", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class EntityPermission
{
	private SPUserPermissionResult m_entityPermission;

	[ClientCallableProperty(Name = "inputEntity", SetProperty = false)]
	internal string InputEntity => m_entityPermission.InputEntity;

	[ClientCallableProperty(Name = "resolvedEntity", SetProperty = false)]
	internal string ResolvedEntity => m_entityPermission.ResolvedEntity;

	[ClientCallableProperty(Name = "hasAccess", SetProperty = false)]
	internal bool HasAccess => m_entityPermission.HasAccess;

	[ClientCallableProperty(Name = "role", SetProperty = false)]
	internal Role Role => m_entityPermission.Role;

	internal EntityPermission(SPUserPermissionResult permission)
	{
		if (permission == null)
		{
			throw new ArgumentNullException("Permission cannot be null");
		}
		m_entityPermission = permission;
	}
}
