using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(ServerTypeId = "{7C07DC97-A102-4e36-BE68-C8CB9D250E40}", Name = "UrlZone", ManagedClientNamespace = "Microsoft.SharePoint.Client", ScriptClientNamespace = "SP")]
[SubsetCallableType]
public enum SPUrlZone
{
	[ClientCallable(Name = "DefaultZone")]
	Default,
	Intranet,
	Internet,
	Custom,
	Extranet
}
