using System;

namespace Microsoft.SharePoint.Client;

[ClientCallableType(ServerTypeId = "8a97615e-a7ae-4e30-9934-aedfb947f7e1", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public sealed class PropertyInformation
{
	public bool IsStatic { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Name { get; set; }

	public string OriginalName { get; set; }

	public ODataType PropertyODataType { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool ExcludeFromDefaultRetrieval { get; set; }

	public Type PropertyType { get; set; }

	public Type RESTfulPropertyType { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool ReadOnly { get; set; }

	public bool RequiredForHttpPutRequest { get; set; }

	public object DefaultValue { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string PropertyTypeFullName { get; set; }

	public ResourceRight RequiredRight { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsBeta { get; set; }

	public bool RESTfulUseRawQueryStringValue { get; set; }
}
