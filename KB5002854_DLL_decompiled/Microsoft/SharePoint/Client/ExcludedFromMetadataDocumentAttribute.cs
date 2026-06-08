using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class)]
public sealed class ExcludedFromMetadataDocumentAttribute : Attribute
{
}
