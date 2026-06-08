namespace Microsoft.Ceres.Evaluation.Operators;

public interface IQueueListener
{
	string Source { get; }

	void NewItemOnQueue();
}
