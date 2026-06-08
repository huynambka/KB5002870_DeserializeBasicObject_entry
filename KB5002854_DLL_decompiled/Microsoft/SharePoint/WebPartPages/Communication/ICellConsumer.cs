using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
public interface ICellConsumer
{
	event CellConsumerInitEventHandler CellConsumerInit;

	void CellProviderInit(object sender, CellProviderInitEventArgs cellProviderInitArgs);

	void CellReady(object sender, CellReadyEventArgs cellReadyArgs);
}
