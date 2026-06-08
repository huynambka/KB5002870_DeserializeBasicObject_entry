namespace Microsoft.AnalysisServices.Tabular;

internal interface ITxObject
{
	ITxObjectBody Body { get; set; }

	ITxObjectBody CreateBody();

	void NotifyBodyReverted();
}
