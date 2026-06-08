using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Registration;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

internal sealed class CellStatusUpdate
{
	internal enum State
	{
		InjectedAvailable,
		InjectedUnavailable,
		Retracted
	}

	internal IIndexCellStatus Status { get; set; }

	internal string NodeName { get; set; }

	internal string IndexSystemName { get; set; }

	internal string IndexCellName { get; set; }

	internal State NewState { get; set; }

	public CellStatusUpdate(IIndexCellStatus status, IServiceProperties properties, State newState)
	{
		string nodeName = ((IDictionary<string, object>)properties)["NodeName"].ToString();
		string indexSystemName = ((IDictionary<string, object>)properties)[Constants.IndexSystem].ToString();
		string indexCellName = ((IDictionary<string, object>)properties)[Constants.IndexCell].ToString();
		Status = status;
		NodeName = nodeName;
		IndexSystemName = indexSystemName;
		IndexCellName = indexCellName;
		NewState = newState;
	}

	public override string ToString()
	{
		return string.Concat("Node: ", NodeName, ", IndexSystem: ", IndexSystemName, ", IndexCell: ", IndexCellName, ", New State: ", NewState, ", Service hash: ", ((object)Status).GetHashCode());
	}
}
