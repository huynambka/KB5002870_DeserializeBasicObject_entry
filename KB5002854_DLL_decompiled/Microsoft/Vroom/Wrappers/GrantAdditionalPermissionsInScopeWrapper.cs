using System;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(IGrantAdditionalPermissionsInScope))]
internal class GrantAdditionalPermissionsInScopeWrapper : IGrantAdditionalPermissionsInScope, IDisposable
{
	private readonly GrantAdditionalPermissionsInScope underlying;

	public GrantAdditionalPermissionsInScopeWrapper(GrantAdditionalPermissionsInScope underlying)
	{
		this.underlying = underlying;
	}

	public void Dispose()
	{
		underlying.Dispose();
	}
}
