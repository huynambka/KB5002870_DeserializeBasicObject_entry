using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
public class SubsetCallableIncludeInternalMemberAttribute : SubsetCallableAttribute
{
}
