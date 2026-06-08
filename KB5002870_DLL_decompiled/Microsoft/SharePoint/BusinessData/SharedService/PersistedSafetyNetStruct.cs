using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[Guid("DC81ADA7-49E6-41fb-8667-1818A9E15EA7")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PersistedSafetyNetStruct : SPPersistedObject
{
	[Persisted]
	private ThrottleScope throttleScope;

	[Persisted]
	private ThrottleType throttleType;

	[Persisted]
	private int maxLimit;

	[Persisted]
	private int defaultLimit;

	[Persisted]
	private bool enabled;

	[Persisted]
	private Guid proxyId;

	public PersistedSafetyNetStruct()
	{
	}

	internal PersistedSafetyNetStruct(string name, SPPersistedObject parent, SafetyNetStruct safetyNetStruct)
		: base(name, parent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		throttleScope = safetyNetStruct.ThrottleScope;
		throttleType = safetyNetStruct.ThrottleType;
		maxLimit = safetyNetStruct.MaxLimit;
		defaultLimit = safetyNetStruct.DefaultLimit;
		enabled = safetyNetStruct.Enabled;
		proxyId = safetyNetStruct.ProxyId;
	}

	internal SafetyNetStruct GetSafetyNetStruct()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new SafetyNetStruct(throttleScope, throttleType, maxLimit, defaultLimit, enabled, proxyId);
	}

	internal void Update(SafetyNetStruct safetyNetStruct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		throttleScope = safetyNetStruct.ThrottleScope;
		throttleType = safetyNetStruct.ThrottleType;
		maxLimit = safetyNetStruct.MaxLimit;
		defaultLimit = safetyNetStruct.DefaultLimit;
		enabled = safetyNetStruct.Enabled;
		proxyId = safetyNetStruct.ProxyId;
	}
}
