using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
public class SubsetCallableExcludeMemberAttribute : SubsetCallableAttribute
{
	public SubsetCallableExcludeMemberAttribute(SubsetCallableExcludeMemberType reason)
	{
	}
}
