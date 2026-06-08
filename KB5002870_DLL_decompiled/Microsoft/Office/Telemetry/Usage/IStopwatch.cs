namespace Microsoft.Office.Telemetry.Usage;

public interface IStopwatch
{
	int AgeInMilliseconds { get; }

	string Id { get; }

	string Start();

	void Stop();
}
