using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SitePageCreationInfo", ServerTypeId = "{B9A40AD5-FD75-45C9-9C21-EB9CC4C720AD}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class SitePageCreationInfo
{
	[ClientCallable]
	internal PromotedState PromotedState { get; set; }

	[ClientCallable]
	internal string CanvasContent1 { get; set; }

	[ClientCallable]
	internal string PageLayoutType { get; set; }

	[ClientCallable]
	internal string Name { get; set; }

	[ClientCallable]
	internal string Title { get; set; }

	[ClientCallable]
	internal string LayoutWebpartsContent { get; set; }

	[ClientCallable]
	internal string ContentTypeId { get; set; }

	[ClientCallable]
	internal int SourceItemId { get; set; }

	[ClientCallable]
	internal string WebRelativeFolderPath { get; set; }
}
