using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "itemActivityStatEntity", RequiredRight = ResourceRight.None, ServerTypeId = "653FBCBA-1A7E-4749-90C4-509F165C3582", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class ItemActivityStatEntity
{
	[ClientCallableProperty(Name = "startDateTime", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public DateTime StartDateTime { get; set; }

	[ClientCallableProperty(Name = "endDateTime", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public DateTime EndDateTime { get; set; }

	[ClientCallableProperty(Name = "totalCount", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public ItemActionStatFacet TotalCount { get; set; }

	internal ItemActivityStatEntity(SPActivityCount activityCount)
	{
		StartDateTime = activityCount.Date;
		EndDateTime = activityCount.Date.AddHours(1.0);
		TotalCount = new ItemActionStatFacet();
		TotalCount.ActionCount = activityCount.Count;
	}
}
