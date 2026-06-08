using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
public interface ICellProvider
{
	event CellProviderInitEventHandler CellProviderInit;

	event CellReadyEventHandler CellReady;

	void CellConsumerInit(object sender, CellConsumerInitEventArgs cellConsumerInitEventArgs);
}
