namespace Cobalt;

public abstract class BlackBoxWriter
{
	private class NilWriterImpl : BlackBoxWriter
	{
		public override BlackBoxVerbosity Verbosity => BlackBoxVerbosity.None;

		public override void AddRecord(BlackBoxRecord record)
		{
		}

		public override void SetVerbosity(BlackBoxVerbosity verbosity)
		{
		}

		public override void SetBlackBoxLength(ulong lengthInBytes)
		{
		}
	}

	public static readonly BlackBoxWriter Nil = new NilWriterImpl();

	public abstract BlackBoxVerbosity Verbosity { get; }

	public abstract void AddRecord(BlackBoxRecord record);

	public bool ShouldWrite(BlackBoxVerbosity requiredVerbosity)
	{
		return requiredVerbosity <= Verbosity;
	}

	public abstract void SetVerbosity(BlackBoxVerbosity verbosity);

	public abstract void SetBlackBoxLength(ulong lengthInBytes);
}
