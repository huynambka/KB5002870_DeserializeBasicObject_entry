using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "4F32C806-2DDE-4142-9E2B-2E2E082FB9CF", ValueObject = true, IsBeta = true, Name = "VisualizationField")]
internal class SPVisualizationField
{
	[ClientCallable]
	public string InternalName { get; set; }

	[ClientCallable]
	public string Style { get; set; }
}
