using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "embedInfo", RequiredRight = ResourceRight.None, ServerTypeId = "7FD86995-ED00-497D-A907-83B47F9F3A68", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class EmbedInfo
{
	[ClientCallable(Name = "getUrl", RequiredRight = ResourceRight.None)]
	public string GetUrl { get; set; }

	[ClientCallable(Name = "postUrl", RequiredRight = ResourceRight.None)]
	public string PostUrl { get; set; }

	[ClientCallable(Name = "postParameters", RequiredRight = ResourceRight.None)]
	public string PostParameters { get; set; }
}
