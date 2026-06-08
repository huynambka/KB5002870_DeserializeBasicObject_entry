using System;

namespace AngleSharp;

public interface IEventLoopEntry
{
	bool IsRunning { get; }

	DateTime? Started { get; }

	void Cancel();
}
