using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "shared", RequiredRight = ResourceRight.None, ServerTypeId = "BBC8A6EA-363D-4FD4-8F5E-CF1E2AC62063", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SharedFacet
{
	private static readonly Guid DoNotReturnDefaultSharedDateTimeKillSwitch = Guid.Parse("fde1c521-4e83-4176-8bac-1fe13960afc8");

	[ClientCallable(Name = "sharedBy", RequiredRight = ResourceRight.None)]
	public IdentitySet SharedBy { get; internal set; }

	[ClientCallable(Name = "sharedDateTime", RequiredRight = ResourceRight.None)]
	public DateTime? SharedDateTime { get; internal set; }

	[ClientCallable(Name = "scope", RequiredRight = ResourceRight.None)]
	public string Scope { get; internal set; }

	[ClientCallable(Name = "effectiveRoles", RequiredRight = ResourceRight.None)]
	public List<string> EffectiveRoles { get; internal set; }

	internal SharedFacet()
	{
		if (FeatureHelper.Instance.IsKilled(DoNotReturnDefaultSharedDateTimeKillSwitch, "20180221", "DoNotReturnDefaultSharedDateTimeKillSwitch"))
		{
			SharedDateTime = DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);
		}
	}

	internal SharedFacet(string scope, List<string> effectiveRoles)
	{
		Scope = scope;
		EffectiveRoles = effectiveRoles;
	}
}
