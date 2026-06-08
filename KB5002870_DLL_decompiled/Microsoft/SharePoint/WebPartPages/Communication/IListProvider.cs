using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
public interface IListProvider
{
	event ListProviderInitEventHandler ListProviderInit;

	event ListReadyEventHandler ListReady;

	event PartialListReadyEventHandler PartialListReady;
}
