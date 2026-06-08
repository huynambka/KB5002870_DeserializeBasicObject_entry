using System;

namespace Microsoft.Vroom.Providers.Substrate;

public class ResourceVisualization
{
	public string Title { get; set; }

	public string PreviewImageUrl { get; set; }

	public string PreviewText { get; set; }

	public string ContainerWebUrl { get; set; }

	public string ContainerDisplayName { get; set; }

	public string ContainerType { get; set; }

	public DateTime LastModifiedDateTime { get; set; }
}
