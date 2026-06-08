using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "physicalAddress", RequiredRight = ResourceRight.None, ServerTypeId = "4E457A6F-5626-42A2-9D16-FE7D785B6F83", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class PhysicalAddress
{
	[ClientCallableProperty(Name = "type", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string Type { get; set; }

	[ClientCallableProperty(Name = "postOfficeBox", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string PostOfficeBox { get; set; }

	[ClientCallableProperty(Name = "street", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string Street { get; set; }

	[ClientCallableProperty(Name = "city", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string City { get; set; }

	[ClientCallableProperty(Name = "state", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string State { get; set; }

	[ClientCallableProperty(Name = "countryOrRegion", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string CountryOrRegion { get; set; }

	[ClientCallableProperty(Name = "postalCode", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string PostalCode { get; set; }
}
