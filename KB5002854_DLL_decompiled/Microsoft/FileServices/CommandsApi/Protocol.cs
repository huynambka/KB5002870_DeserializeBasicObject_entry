using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.CommandsApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "protocol", RequiredRight = ResourceRight.None, ServerTypeId = "5A87FE33-EA6A-4834-A3FB-48BE81A07EE4", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Protocol
{
	[ClientCallableProperty(Name = "extensions", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public IEnumerable<string> Extensions { get; internal set; }
}
