using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class SubsetCallableAttribute : Attribute
{
}
