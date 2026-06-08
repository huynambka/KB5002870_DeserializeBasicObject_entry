using System;

namespace Microsoft.SharePoint.Internal;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
public sealed class SuppressPoundPercentUnsafeRefAttribute : Attribute
{
	public string[] SuppressedIds { get; private set; }

	public SuppressPoundPercentUnsafeRefAttribute(params string[] ids)
	{
		SuppressedIds = ids;
	}
}
