using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public interface ISearchTopologyActivationInfo
{
	SearchTopologyActivationMarkers ActivationFailurePoint { get; }

	ISearchTopology ActivatingTopology { get; }

	ISearchTopology PreviousTopology { get; }

	void SetTopologyRollBackInfo(Guid previousTopologyId, Guid activatingTopologyId);

	void SetActivationMarker(SearchTopologyActivationMarkers activationMarker);

	void Clear();
}
