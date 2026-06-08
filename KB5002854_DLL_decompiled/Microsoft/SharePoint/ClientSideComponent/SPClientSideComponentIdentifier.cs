using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent;

[ClientCallableType(Name = "SPClientSideComponentIdentifier", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, ServerTypeId = "{B8E5DEF1-DE2D-403C-AF1B-0F5B87233AA3}")]
public class SPClientSideComponentIdentifier
{
	[ClientCallable(Name = "id")]
	public string Id { get; set; }

	[ClientCallable(Name = "version")]
	public string Version { get; set; }

	[ClientCallable]
	public SPClientSideComponentIdentifier()
	{
	}

	public SPClientSideComponentIdentifier(string id, string version = null)
	{
		Id = id;
		Version = version;
	}
}
