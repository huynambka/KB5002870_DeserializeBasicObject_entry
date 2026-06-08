namespace Microsoft.AnalysisServices.Tabular;

internal interface IPropertyReader
{
	bool TryReadProperty<T>(string propName, out T propValue);
}
