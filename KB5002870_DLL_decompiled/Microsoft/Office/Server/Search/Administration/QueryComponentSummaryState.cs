namespace Microsoft.Office.Server.Search.Administration;

internal enum QueryComponentSummaryState
{
	SetupTopology,
	Initializing,
	Online,
	NotResponding,
	Disabled,
	Recovering,
	Deleting
}
