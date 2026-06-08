using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
internal class FilterEvents
{
	public const string SetFilter = "SetFilter";

	public const string ClearFilter = "ClearFilter";

	public const string NoFilter = "NoFilter";

	public const string FilterConsumerInit = "FilterConsumerInit";
}
