namespace Cobalt;

public abstract class ThreadResourceCounter
{
	public abstract ulong CpuTimeInNanosec { get; }

	public abstract ulong ManagedBytes { get; }

	public abstract ulong ManagedLohBytes { get; }

	public abstract ulong NativeBytes { get; }
}
