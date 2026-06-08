using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class BeginPointChangedEventArgs : EventArgs
{
	private readonly string _mappingID;

	private readonly string _parameterName;

	private readonly string _valuesColumnName;

	public string MappingID => _mappingID;

	public string ParameterName => _parameterName;

	public string ValuesColumnName => _valuesColumnName;

	public BeginPointChangedEventArgs(string mappingID, string parameterName, string valuesColumnName)
	{
		_mappingID = mappingID;
		_parameterName = parameterName;
		_valuesColumnName = valuesColumnName;
	}
}
