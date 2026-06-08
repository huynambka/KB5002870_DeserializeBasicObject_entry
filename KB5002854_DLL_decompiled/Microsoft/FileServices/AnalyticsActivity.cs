using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "activity", RequiredRight = ResourceRight.None, ServerTypeId = "D510F7BD-4FE1-4F9B-BBFA-0B7ECC54F61E", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class AnalyticsActivity
{
	[ClientCallableProperty(Name = "activityType", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string ActivityType { get; set; }

	[ClientCallableProperty(Name = "actor", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public IdentitySet Actor { get; set; }

	[ClientCallableProperty(Name = "activityDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public DateTime ActivityDateTime { get; set; }

	[ClientCallableProperty(Name = "location", ExcludeFromDefaultRetrieve = true, RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public PhysicalAddress Location { get; set; }
}
