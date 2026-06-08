using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.CommandsApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "command", RequiredRight = ResourceRight.None, ServerTypeId = "CDBAD92D-417D-44DB-9776-AAB62B33750D", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Command
{
	[ClientCallableProperty(Name = "roles", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public List<string> Roles { get; internal set; }

	[ClientCallableProperty(Name = "scenarios", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public List<Scenario> Scenarios { get; internal set; }

	[ClientCallableProperty(Name = "defaultScope", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string DefaultScope { get; internal set; }

	[ClientCallableProperty(Name = "defaultType", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string DefaultType { get; internal set; }

	[ClientCallableProperty(Name = "defaultLinkDescription", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string DefaultLinkDescription { get; internal set; }

	[ClientCallableProperty(Name = "defaultLinkIconUrl", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string DefaultLinkIconUrl { get; internal set; }

	[ClientCallableProperty(Name = "linkTypes", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public List<string> LinkTypes { get; internal set; }

	[ClientCallableProperty(Name = "scopes", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public List<string> Scopes { get; internal set; }

	[ClientCallableProperty(Name = "dash", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Protocol Dash { get; internal set; }

	[ClientCallableProperty(Name = "glb", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Protocol Glb { get; internal set; }

	[ClientCallableProperty(Name = "hls", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Protocol Hls { get; internal set; }

	[ClientCallableProperty(Name = "html", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Protocol Html { get; internal set; }

	[ClientCallableProperty(Name = "jpg", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Protocol Jpg { get; internal set; }

	[ClientCallableProperty(Name = "pdf", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Protocol Pdf { get; internal set; }

	[ClientCallableProperty(Name = "proofTokenUrl", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string preauthurl { get; internal set; }
}
