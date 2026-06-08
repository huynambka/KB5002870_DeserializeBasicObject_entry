using System;

namespace Microsoft.AnalysisServices.BackEnd;

public class TransactionStartEventArgs : EventArgs
{
	public string Description { get; private set; }

	public bool HasDescription => !string.IsNullOrEmpty(Description);

	public GeminiThreadType SourceThreadType { get; private set; }

	public TransactionCancellability GloballyCancellable { get; private set; }

	public TransactionMaskedOperations MaskOperations { get; private set; }

	public TransactionStartEventArgs(string description, TransactionCancellability cancellable, TransactionMaskedOperations maskOperations, GeminiThreadType sourceThreadType)
	{
		Description = description;
		GloballyCancellable = cancellable;
		MaskOperations = maskOperations;
		SourceThreadType = sourceThreadType;
	}
}
