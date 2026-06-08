using System;

namespace Microsoft.SharePoint.Administration;

internal class SPWellKnownAppPermission : SPAutoSerializingObject
{
	[Persisted]
	private Guid providerTypeId;

	[Persisted]
	private byte[] permissions;

	internal Guid ProviderTypeId
	{
		get
		{
			return providerTypeId;
		}
		set
		{
			providerTypeId = value;
		}
	}

	internal byte[] Permissions
	{
		get
		{
			return permissions;
		}
		set
		{
			permissions = value;
		}
	}
}
