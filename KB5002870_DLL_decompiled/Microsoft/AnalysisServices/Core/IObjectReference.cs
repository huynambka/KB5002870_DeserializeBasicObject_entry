namespace Microsoft.AnalysisServices.Core;

internal interface IObjectReference
{
	bool IsValid { get; }

	string Serialize();
}
