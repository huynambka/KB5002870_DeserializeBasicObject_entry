using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public interface IFilterConsumer
{
	event FilterConsumerInitEventHandler FilterConsumerInit;

	void SetFilter(object sender, SetFilterEventArgs setFilterEventArgs);

	void ClearFilter(object sender, EventArgs e);

	void NoFilter(object sender, EventArgs e);
}
