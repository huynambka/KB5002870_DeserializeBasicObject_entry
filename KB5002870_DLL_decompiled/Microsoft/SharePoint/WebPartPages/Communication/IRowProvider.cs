using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartRow instead")]
public interface IRowProvider
{
	event RowProviderInitEventHandler RowProviderInit;

	event RowReadyEventHandler RowReady;
}
