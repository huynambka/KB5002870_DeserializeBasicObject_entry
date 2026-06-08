using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "ae2d69b3-12fa-4ecb-ba76-bba24d51e83d", ValueObject = true, Name = "RenderListDataParameters")]
public class SPRenderListDataParameters
{
	[ClientCallable]
	public string ViewXml { get; set; }

	[ClientCallable]
	public string OverrideViewXml { get; set; }

	[ClientCallable]
	public string Paging { get; set; }

	[ClientCallable]
	[PoundPercentUnsafe(ID = "dd35d500-1a40-4663-97c2-82a578776bb9", AlternateNotImplemented = true)]
	public string FolderServerRelativeUrl { get; set; }

	[ClientCallable]
	public SPRenderListDataOptions RenderOptions { get; set; }

	[ClientCallable]
	public bool DatesInUtc { get; set; }

	[ClientCallable]
	public bool FirstGroupOnly { get; set; }

	[ClientCallable(IsBeta = true)]
	public bool ExpandGroups { get; set; }

	[ClientCallable(IsBeta = true)]
	public bool ReplaceGroup { get; set; }

	[ClientCallable]
	public bool AllowMultipleValueFilterForTaxonomyFields { get; set; }

	[ClientCallable(IsBeta = true)]
	public string ImageFieldsToTryRewriteToCdnUrls { get; set; }

	[ClientCallable(IsBeta = true)]
	public bool AddRequiredFields { get; set; }

	internal bool DeferredRender { get; set; }

	[ClientCallable(IsBeta = true)]
	public bool ShowStubFiles { get; set; }
}
