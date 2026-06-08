using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{1D940081-60CB-44CB-8415-334EF96369CA}", ValueObject = true, Name = "ProvisionedMigrationQueueInfo")]
[SubsetCallableType]
public class SPProvisionedMigrationQueueInfo
{
	[ClientCallable]
	public Uri JobQueueUri { get; set; }
}
