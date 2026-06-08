using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

internal class PrincipalServerStub : Microsoft.SharePoint.Client.ServerStub
{
	protected override bool IgnoreNullPropertiesFromResponse => true;
}
