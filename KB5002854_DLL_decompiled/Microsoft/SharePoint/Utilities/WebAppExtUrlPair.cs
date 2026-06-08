using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(ServerTypeId = "65AB7214-194D-4DED-B1C9-0A2E01E30C81", Name = "WebAppExtUrlPair", ValueObject = true, IsBeta = true)]
[SubsetCallableType]
public class WebAppExtUrlPair
{
	[ClientCallable]
	public string Ext { get; set; }

	[ClientCallable]
	public string WacUrl { get; set; }
}
