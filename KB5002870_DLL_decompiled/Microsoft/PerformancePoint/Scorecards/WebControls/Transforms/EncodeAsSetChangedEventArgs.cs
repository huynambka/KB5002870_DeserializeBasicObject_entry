using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class EncodeAsSetChangedEventArgs : EventArgs
{
	private readonly string _mappingID;

	private readonly bool _encodeAsSet;

	public string MappingID => _mappingID;

	public bool EncodeAsSet => _encodeAsSet;

	public EncodeAsSetChangedEventArgs(string mappingID, bool encodeAsSet)
	{
		_mappingID = mappingID;
		_encodeAsSet = encodeAsSet;
	}
}
