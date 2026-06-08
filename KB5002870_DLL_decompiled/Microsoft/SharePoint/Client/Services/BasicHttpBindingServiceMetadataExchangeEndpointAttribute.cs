using System;

namespace Microsoft.SharePoint.Client.Services;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class BasicHttpBindingServiceMetadataExchangeEndpointAttribute : Attribute
{
}
