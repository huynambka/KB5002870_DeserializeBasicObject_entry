using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class EndPointChangedEventArgs : EventArgs
{
	private readonly string _mappingID;

	private readonly string _consumerParameterName;

	public string MappingID => _mappingID;

	public string ConsumerParameterName => _consumerParameterName;

	public EndPointChangedEventArgs(string mappingID, string consumerParameterName)
	{
		_mappingID = mappingID;
		_consumerParameterName = consumerParameterName;
	}
}
