using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartRow instead")]
public interface IRowConsumer
{
	void RowProviderInit(object sender, RowProviderInitEventArgs rowProviderInitEventArgs);

	void RowReady(object sender, RowReadyEventArgs rowReadyEventArgs);
}
