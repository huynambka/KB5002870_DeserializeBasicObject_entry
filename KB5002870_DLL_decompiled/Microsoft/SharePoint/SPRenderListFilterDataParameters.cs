using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "5932E072-C4E0-4809-B1C9-88077C4DF471", ValueObject = true, Name = "RenderListFilterDataParameters")]
internal class SPRenderListFilterDataParameters
{
	[ClientCallable]
	public string ViewId { get; set; }

	[ClientCallable]
	public string OverrideScope { get; set; }

	[ClientCallable]
	public string ProcessQStringToCAML { get; set; }

	[ClientCallable]
	public string FieldInternalName { get; set; }

	[ClientCallable]
	public bool ExcludeFieldFilteringHtml { get; set; }
}
