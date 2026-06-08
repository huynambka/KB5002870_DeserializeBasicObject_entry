using System;
using AbsBlobStore.AllMetrics;

namespace AbsBlobStore;

public class RequestInfo
{
	private HostRequestMetrics _hostRequestMetrics;

	public RequestConditions RequestConditions { get; set; }

	public RequestSummary RequestSummary { get; set; }

	public Guid HostRequestId { get; set; }

	internal HostRequestMetrics HostRequestMetrics
	{
		get
		{
			if (_hostRequestMetrics != null)
			{
				return _hostRequestMetrics;
			}
			_hostRequestMetrics = AbsMetricsProvider.GetRequestMetrics(HostRequestId) ?? new HostRequestMetrics();
			return _hostRequestMetrics;
		}
	}

	public RequestInfo(RequestConditions requestConditions, Guid hostRequestId)
	{
		RequestConditions = requestConditions ?? new RequestConditions();
		HostRequestId = hostRequestId;
		RequestSummary = new RequestSummary();
	}
}
