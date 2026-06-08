namespace Microsoft.AnalysisServices.BackEnd;

public sealed class SandboxTransactionProperties
{
	public TransactionRollbackBehavior RollbackBehavior { get; set; }

	public TransactionUIRefreshBehavior UIRefreshBehavior { get; set; }

	public bool SkipNestedSynchronization { get; set; }

	public TransactionCancellability Cancellability { get; set; }

	public string Description { get; set; }

	public string Operation { get; set; }

	public TransactionMaskedOperations MaskOperations { get; set; }

	public TransactionRecalcBehavior RecalcBehavior { get; set; }

	public bool RaiseEvents { get; set; }

	public bool ExternalImpact { get; set; }

	public bool SuppressUIMessages { get; set; }

	public SandboxTransactionProperties()
	{
		RollbackBehavior = TransactionRollbackBehavior.FullRefresh;
		UIRefreshBehavior = TransactionUIRefreshBehavior.OnlyIfSandboxModified;
		Cancellability = TransactionCancellability.OperationDependent;
		MaskOperations = TransactionMaskedOperations.None;
		RecalcBehavior = TransactionRecalcBehavior.Default;
		RaiseEvents = true;
		ExternalImpact = false;
		SkipNestedSynchronization = false;
	}
}
