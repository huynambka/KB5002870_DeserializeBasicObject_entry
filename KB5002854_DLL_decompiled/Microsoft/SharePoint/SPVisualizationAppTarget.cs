using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "2A051FDE-94FE-4F02-BA65-1C528BEDEA57", ValueObject = true, IsBeta = true, Name = "VisualizationAppTarget")]
internal enum SPVisualizationAppTarget
{
	RichClient,
	Browser
}
