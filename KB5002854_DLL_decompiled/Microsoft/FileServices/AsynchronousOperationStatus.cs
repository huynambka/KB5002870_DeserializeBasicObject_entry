using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "asynchronousOperationStatus", RequiredRight = ResourceRight.None, ServerTypeId = "BE2C9409-1587-46BC-942E-CFD3892E10d7", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class AsynchronousOperationStatus
{
	[ClientCallableProperty(Name = "percentageComplete", RequiredRight = ResourceRight.None, SetProperty = false)]
	public double PercentageComplete { get; set; }

	[ClientCallableProperty(Name = "resourceId", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string ResourceId { get; set; }

	[ClientCallableProperty(Name = "status", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string Status { get; set; }
}
