using System;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing;

internal interface IFlushSupportedPage
{
	bool CanUseAfterFlush { get; }

	event Action<HtmlTextWriter> AfterFlushHandlers;
}
