using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "df0c42fe-fc26-4d81-a32e-a40090d1acb7", ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "ContextWebInformation", ValueObject = true)]
internal class SPContextWebInformation
{
	[ClientCallableProperty(SetProperty = false)]
	public string WebFullUrl { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string SiteFullUrl { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FormDigestValue { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public int FormDigestTimeoutSeconds { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string LibraryVersion { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string[] SupportedSchemaVersions { get; internal set; }
}
