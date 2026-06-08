using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface, AllowMultiple = false)]
public sealed class SubsetCallableIncludeObsoleteMemberAttribute : SubsetCallableAttribute
{
}
