using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.FileHandlerApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "driveAppAction", RequiredRight = ResourceRight.None, ServerTypeId = "F5D246FA-51BD-4259-A506-08BD27D2349E", EntityKeyPropertyNames = "DisplayName", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class DriveAppAction
{
	[ClientCallable(Name = "displayName", RequiredRight = ResourceRight.None)]
	public string DisplayName { get; set; }

	[ClientCallable(Name = "icon", RequiredRight = ResourceRight.None)]
	public DisplayIconFacet Icon { get; set; }

	[ClientCallable(Name = "shortDisplayName", RequiredRight = ResourceRight.None)]
	public string ShortDisplayName { get; set; }

	[ClientCallable(Name = "type", RequiredRight = ResourceRight.None)]
	public string Type { get; set; }

	[ClientCallable(Name = "url", RequiredRight = ResourceRight.None)]
	public string Url { get; set; }

	[ClientCallable(Name = "availableOn", RequiredRight = ResourceRight.None)]
	public ActionAvailableFacet AvailableOn { get; internal set; }

	internal DriveAppAction(string url, string type, string[] extensions)
	{
		Url = url;
		Type = type;
		AvailableOn = new ActionAvailableFacet
		{
			ActionAvailableWebFacet = new ActionAvailableWebFacet()
		};
		if (extensions != null)
		{
			AvailableOn.ActionAvailableFileFacet = new ActionAvailableFileFacet
			{
				Extensions = extensions
			};
		}
	}

	internal DriveAppAction(string displayName, string url, string type, AvailableOnFacet availableOn)
	{
		DisplayName = displayName;
		Url = url;
		Type = type;
		if (availableOn != null)
		{
			AvailableOn = new ActionAvailableFacet(availableOn);
		}
	}
}
