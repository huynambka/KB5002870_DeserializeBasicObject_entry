using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public interface IFilterProvider
{
	event SetFilterEventHandler SetFilter;

	event ClearFilterEventHandler ClearFilter;

	event NoFilterEventHandler NoFilter;

	void FilterConsumerInit(object sender, FilterConsumerInitEventArgs filterConsumerInitEventArgs);
}
