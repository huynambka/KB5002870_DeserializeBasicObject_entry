using System;

namespace Microsoft.Excel.Streaming.UsageReporting;

internal class ModelHandleRetrievedEventArgs : EventArgs
{
	public Guid ModelHandle { get; set; }

	public string SiteUrl { get; set; }
}
