using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "incompleteData", RequiredRight = ResourceRight.None, ServerTypeId = "4184D092-158E-4EC8-BE7D-EDD075B94A5D", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class IncompleteData
{
	[ClientCallableProperty(Name = "missingDataBeforeDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public DateTime MissingDataBeforeDateTime { get; set; }

	[ClientCallableProperty(Name = "wasThrottled", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public bool WasThrottled { get; set; }

	[ClientCallableProperty(Name = "resultsPending", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public bool ResultsPending { get; set; }
}
