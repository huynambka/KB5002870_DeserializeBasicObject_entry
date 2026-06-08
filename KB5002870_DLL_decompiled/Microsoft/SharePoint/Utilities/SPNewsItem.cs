using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "NewsItem", ServerTypeId = "e56c7408-c249-40f9-8209-e58c234c8403", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPNewsItem : SPNewsItemMetadata
{
	[ClientCallable]
	internal string pictureUrl { get; set; }

	[ClientCallable]
	internal string caption { get; set; }

	[ClientCallable]
	internal int itemId { get; set; }

	[ClientCallable]
	internal string backupPictureUrl { get; set; }

	[ClientCallable]
	internal string pictureAltText { get; set; }

	[ClientCallable]
	internal string properties { get; set; }
}
