using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class ClientServiceProcessingHandlerAttribute : Attribute
{
}
