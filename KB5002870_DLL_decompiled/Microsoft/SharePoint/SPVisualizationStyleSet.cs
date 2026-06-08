using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "AB366D26-BE89-4814-B6E6-D9E45AFF97BF", ValueObject = true, IsBeta = true, Name = "VisualizationStyleSet")]
internal class SPVisualizationStyleSet
{
	[ClientCallable]
	public string AspectRatio { get; set; }

	[ClientCallable]
	public string MinHeight { get; set; }

	[ClientCallable]
	public string BackgroundColor { get; set; }

	[ClientCallable]
	public List<SPVisualizationField> Fields { get; set; }
}
