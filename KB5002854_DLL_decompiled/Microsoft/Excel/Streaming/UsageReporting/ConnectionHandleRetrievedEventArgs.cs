using System;

namespace Microsoft.Excel.Streaming.UsageReporting;

internal class ConnectionHandleRetrievedEventArgs : EventArgs
{
	public Guid ConnectionHandle { get; set; }

	public Guid ModelHandle { get; set; }

	public string SiteUrl { get; set; }
}
