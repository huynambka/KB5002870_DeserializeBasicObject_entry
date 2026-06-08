using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
public sealed class SubsetCallableForceNewKeywordAttribute : SubsetCallableAttribute
{
}
