using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(Name = "ActivityCapabilities", ServerTypeId = "9B700F82-8575-4600-9A6C-EBDB2F7F2759", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class SPActivityCapabilities
{
	[ClientCallableProperty(Name = "enabled", SetProperty = false)]
	public bool Enabled { get; set; }

	[ClientCallableProperty(Name = "clientActivitiesEnabled", SetProperty = false)]
	public bool ClientActivitiesEnabled { get; set; }
}
