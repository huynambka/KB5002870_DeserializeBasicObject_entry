using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "124CDC1E-873C-45B1-89B8-08E32540536E", ValueObject = true, IsBeta = true, Name = "VisualizationType")]
internal enum SPVisualizationType
{
	Standard,
	Custom,
	VisualizationApp
}
