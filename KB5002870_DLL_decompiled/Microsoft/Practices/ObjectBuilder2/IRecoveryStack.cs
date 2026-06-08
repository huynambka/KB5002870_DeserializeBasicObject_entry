namespace Microsoft.Practices.ObjectBuilder2;

public interface IRecoveryStack
{
	int Count { get; }

	void Add(IRequiresRecovery recovery);

	void ExecuteRecovery();
}
