using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = false)]
public class SubsetCallableTypeAttribute : SubsetCallableAttribute
{
	public bool ForcePolymorphicForReturnTypes { get; set; }

	public bool Internal { get; set; }
}
