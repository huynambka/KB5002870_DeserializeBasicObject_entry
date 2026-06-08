namespace Microsoft.AnalysisServices.Tabular;

public interface ITrace
{
	bool IsStarted { get; }

	Server Parent { get; }

	event TraceEventHandler OnEvent;

	event TraceStoppedEventHandler Stopped;

	void Start();

	void Stop();
}
