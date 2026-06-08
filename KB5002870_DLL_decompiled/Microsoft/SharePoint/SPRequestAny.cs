using System;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal sealed class SPRequestAny : IDisposable
{
	private bool ShouldDispose { get; set; }

	public SPRequest Request { get; set; }

	public SPRequestAny(SPRequest request, bool dispose)
	{
		ShouldDispose = dispose;
		Request = request;
	}

	public void Dispose()
	{
		if (ShouldDispose && Request != null)
		{
			Request.Dispose();
			Request = null;
		}
		GC.SuppressFinalize(this);
	}
}
