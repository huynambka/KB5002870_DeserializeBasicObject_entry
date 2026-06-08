using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Parameter)]
public sealed class ClientCallableParameterAttribute : Attribute
{
	public string Name { get; set; }

	public RESTfulParameterSource RESTfulParameterSource { get; set; }
}
