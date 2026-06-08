namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverDopCalculationStage
{
	SetMaxDOP,
	SetTraceflag,
	CalculateBasedOnAvailableThreads,
	PostCalculate
}
