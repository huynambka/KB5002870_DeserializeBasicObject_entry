using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

internal sealed class CachedExceptionData
{
	private Exception originalException;

	private Guid originalCorrelationId;

	private DateTime originalUtcTime;

	public Exception OriginalException => originalException;

	public DateTime OriginalUtcTime => originalUtcTime;

	public Guid OriginalCorrelationId => originalCorrelationId;

	public CachedExceptionData(Exception originalException)
	{
		CommonUtilities.ConfirmNotNull(originalException, "originalException");
		this.originalException = originalException;
		originalUtcTime = DateTime.UtcNow;
		originalCorrelationId = ULS.CorrelationGetVisibleID();
		ULS.SendTraceTag(2377113u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Constructing CachedExceptionData with OriginalUtcTime={0}, OriginalCorrelationId={1}: {2}", OriginalUtcTime, OriginalCorrelationId, OriginalException.ToString());
	}

	public CachedException CreateCachedException()
	{
		ULS.SendTraceTag(2377114u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Constructing CachedException with OriginalUtcTime={0} (LocalTime={1}), OriginalCorrelationId={2}: {3}", OriginalUtcTime, OriginalUtcTime.ToLocalTime(), OriginalCorrelationId, OriginalException.Message);
		return new CachedException(this);
	}
}
