using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = false)]
public sealed class SubsetCallableTreatAsExternalTypeAttribute : SubsetCallableAttribute
{
}
