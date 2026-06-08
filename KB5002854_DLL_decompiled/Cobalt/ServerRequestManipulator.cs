using Cobalt.PerformanceTracing;

namespace Cobalt;

public class ServerRequestManipulator : RequestManipulator
{
	private ThreadTracer _threadTracer;

	private MetricCollector _metricCollector;

	public FileType FileType { get; private set; }

	public ServerRequestManipulator(RequestProcessor next, FileType fileType)
		: base(next)
	{
		FileType = fileType;
	}

	public override void OnBeforeExecuteRequest(Request request)
	{
		if (!(request is NoOpRequest))
		{
			_threadTracer = ThreadTracer.Create(new ThreadTracer.Config(isTracingEnabled: true, PerformanceTraceType.Aggregated, 0uL));
			_metricCollector = new MetricCollector();
		}
		ClientCompatabilityShim.ShimPreRequest(request, FileType);
		if (request.ResponseDataElementCollection.TrackingGroupIds && request.RequestBatch.LastRequestIdTracker.TryGetGroupForRequest(request, out var groupId))
		{
			request.ResponseDataElementCollection.CurrentGroupId = groupId;
		}
	}

	public override void OnAfterExecuteRequest(Request request)
	{
		ClientCompatabilityShim.ShimPostRequest(request, FileType);
		if (_metricCollector != null && _threadTracer != null)
		{
			PropertyBag propertyBag = _metricCollector.PropertyBag;
			PerformanceTrace currentTrace = _threadTracer.GetCurrentTrace();
			request.RequestExecutionDetails = new RequestExecutionDetails
			{
				Metrics = propertyBag,
				PerformanceTrace = currentTrace
			};
		}
		if (_metricCollector != null)
		{
			_metricCollector.Dispose();
		}
		if (_threadTracer != null)
		{
			_threadTracer.Dispose();
		}
		_metricCollector = null;
		_threadTracer = null;
	}
}
