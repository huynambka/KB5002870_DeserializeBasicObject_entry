namespace Microsoft.AnalysisServices.Tabular;

internal interface ITxObjectBody
{
	ITxObject Owner { get; }

	ITxObjectBody CreatedFrom { get; set; }

	TxSavepoint Savepoint { get; set; }

	void CopyFrom(ITxObjectBody other, CopyContext context);
}
