using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "openWithApp", RequiredRight = ResourceRight.None, ServerTypeId = "F0100623-9B56-413E-9D5F-002BBDA7FBAF", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class OpenWithApp
{
	[ClientCallableProperty(Name = "app", RequiredRight = ResourceRight.None, SetProperty = false)]
	public Identity App { get; internal set; }

	[ClientCallableProperty(Name = "viewUrl", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string ViewUrl { get; internal set; }

	[ClientCallableProperty(Name = "editUrl", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string EditUrl { get; internal set; }

	[ClientCallableProperty(Name = "viewPostParameters", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string ViewPostParameters { get; internal set; }

	[ClientCallableProperty(Name = "editPostParameters", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string EditPostParameters { get; internal set; }
}
