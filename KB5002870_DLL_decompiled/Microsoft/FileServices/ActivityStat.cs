using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "activityStat", ValueObject = true, RequiredRight = ResourceRight.None, ServerTypeId = "E8789E8B-710D-4A7E-8FDB-A08437A97274", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class ActivityStat
{
	[ClientCallableProperty(Name = "startDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public DateTime StartDateTime { get; set; }

	[ClientCallableProperty(Name = "viewerCount", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public int ViewerCount { get; set; }

	[ClientCallableProperty(Name = "viewCount", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public int ViewCount { get; set; }

	[ClientCallableProperty(Name = "isTrending", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string IsTrending { get; set; }

	[ClientCallableProperty(Name = "interval", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string Interval { get; set; }

	[ClientCallableProperty(Name = "incompleteData", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public IncompleteData IncompleteData { get; set; }

	[ClientCallableProperty(Name = "activities", ExcludeFromDefaultRetrieve = true, RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public List<AnalyticsActivity> Activities { get; set; }

	[ClientCallableInstanceAnnotation("oneDrive", "displayNamesOfFileViewers", "Return if user choose to display name of file viewers.", "oneDrive.activityStat", AlwaysReturn = true)]
	public bool DisplayNamesOfFileViewers { get; set; }
}
