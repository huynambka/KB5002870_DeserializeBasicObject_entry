using System;

namespace Microsoft.SharePoint;

internal class SPAppPrincipalScopedPermission
{
	public Guid WebId { get; private set; }

	public Guid ListId { get; private set; }

	public SPAppPrincipalPermission Permission { get; private set; }

	internal SPAppPrincipalScopedPermission(Guid webId, Guid listId, SPAppPrincipalPermission permission)
	{
		if (permission == null)
		{
			throw new ArgumentNullException("permission");
		}
		WebId = webId;
		ListId = listId;
		Permission = permission;
	}
}
