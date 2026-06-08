using System.Threading.Tasks;

namespace AngleSharp;

public interface ICancellable<T>
{
	bool IsCompleted { get; }

	bool IsRunning { get; }

	Task<T> Task { get; }

	void Cancel();
}
