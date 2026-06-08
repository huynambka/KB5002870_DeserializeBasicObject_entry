using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "SafetyNetStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SafetyNetStruct
{
	[DataMember]
	private ThrottleScope throttleScope;

	[DataMember]
	private ThrottleType throttleType;

	[DataMember]
	private int maxLimit;

	[DataMember]
	private int defaultLimit;

	[DataMember]
	private bool enabled;

	[DataMember]
	private Guid proxyId;

	public ThrottleScope ThrottleScope
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return throttleScope;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			throttleScope = value;
		}
	}

	public ThrottleType ThrottleType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return throttleType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			throttleType = value;
		}
	}

	public int MaxLimit
	{
		get
		{
			return maxLimit;
		}
		set
		{
			maxLimit = value;
		}
	}

	public int DefaultLimit
	{
		get
		{
			return defaultLimit;
		}
		set
		{
			defaultLimit = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			enabled = value;
		}
	}

	public Guid ProxyId => proxyId;

	public SafetyNetStruct(ThrottleScope throttleScope, ThrottleType throttleType, int maxLimit, int defaultLimit, bool enabled, Guid proxyId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.throttleScope = throttleScope;
		this.throttleType = throttleType;
		this.maxLimit = maxLimit;
		this.defaultLimit = defaultLimit;
		this.enabled = enabled;
		this.proxyId = proxyId;
	}

	public override bool Equals(object obj)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!(obj is SafetyNetStruct safetyNetStruct))
		{
			return false;
		}
		if (DefaultLimit == safetyNetStruct.DefaultLimit && ProxyId == safetyNetStruct.ProxyId && MaxLimit == safetyNetStruct.MaxLimit && Enabled == safetyNetStruct.Enabled && ThrottleScope == safetyNetStruct.ThrottleScope)
		{
			return ThrottleType == safetyNetStruct.ThrottleType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		return DefaultLimit.GetHashCode() ^ ProxyId.GetHashCode() ^ MaxLimit.GetHashCode() ^ Enabled.GetHashCode() ^ ((object)ThrottleScope).GetHashCode() ^ ((object)ThrottleType).GetHashCode();
	}
}
