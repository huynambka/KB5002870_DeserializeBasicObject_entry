using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
public interface IListConsumer
{
	void ListProviderInit(object sender, ListProviderInitEventArgs listProviderInitEventArgs);

	void ListReady(object sender, ListReadyEventArgs listReadyEventArgs);

	void PartialListReady(object sender, PartialListReadyEventArgs partialListReadyEventArgs);
}
