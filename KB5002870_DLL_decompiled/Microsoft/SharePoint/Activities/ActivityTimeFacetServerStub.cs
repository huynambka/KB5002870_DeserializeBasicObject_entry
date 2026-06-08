using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

internal class ActivityTimeFacetServerStub : Microsoft.SharePoint.Client.ServerStub
{
	protected override bool IgnoreNullPropertiesFromResponse => true;
}
