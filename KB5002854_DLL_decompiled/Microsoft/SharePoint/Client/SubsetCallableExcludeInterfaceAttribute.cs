using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class SubsetCallableExcludeInterfaceAttribute : SubsetCallableAttribute
{
	private Type excludeInterface;

	public Type ExcludeInterface
	{
		get
		{
			return excludeInterface;
		}
		set
		{
			excludeInterface = value;
		}
	}

	public SubsetCallableExcludeInterfaceAttribute(SubsetCallableExcludeMemberType reason)
	{
	}
}
