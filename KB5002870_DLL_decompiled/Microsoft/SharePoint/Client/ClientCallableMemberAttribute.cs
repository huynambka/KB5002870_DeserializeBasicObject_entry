using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class ClientCallableMemberAttribute : ClientCallableAttribute
{
}
