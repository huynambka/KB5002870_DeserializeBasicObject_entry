using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public interface ILobUri
{
	Guid PartitionId { get; }

	IMetadataCatalog Catalog { get; }

	ILobSystem LobSystem { get; }

	ILobSystemInstance LobSystemInstance { get; }

	IEntity Entity { get; }

	Identity Identity { get; }

	Uri SourceUri { get; }

	void Initialize(IConnectionContext context);
}
