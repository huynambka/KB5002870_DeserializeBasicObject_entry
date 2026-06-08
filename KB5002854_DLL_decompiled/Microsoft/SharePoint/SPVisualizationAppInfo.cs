using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "47684720-7A91-4DB0-828A-50F42E8678BB", ValueObject = true, IsBeta = true, Name = "VisualizationAppInfo")]
internal class SPVisualizationAppInfo
{
	[ClientCallable]
	public Guid Id { get; set; }

	[ClientCallable]
	public Uri RuntimeUri { get; set; }

	[ClientCallable]
	public Uri DesignUri { get; set; }
}
