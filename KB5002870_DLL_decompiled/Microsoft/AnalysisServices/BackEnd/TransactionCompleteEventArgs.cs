using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class TransactionCompleteEventArgs : EventArgs
{
	public bool HasModifiedSandbox { get; private set; }

	public bool UIRefresh { get; private set; }

	public bool MetadataDirty { get; private set; }

	public List<PushedDataInfo> PushedDataResults { get; private set; }

	public SandboxTransactionImpact Impact { get; private set; }

	public GeminiThreadType SourceThreadType { get; private set; }

	internal TransactionCompleteEventArgs()
	{
	}

	internal TransactionCompleteEventArgs(bool hasModifiedSandbox, bool uiRefresh, bool metadataDirty, List<PushedDataInfo> pushedDataResults, GeminiThreadType threadType, SandboxTransactionImpact transactionImpact)
	{
		HasModifiedSandbox = hasModifiedSandbox;
		UIRefresh = uiRefresh;
		MetadataDirty = metadataDirty;
		PushedDataResults = pushedDataResults;
		SourceThreadType = threadType;
		Impact = transactionImpact;
	}
}
