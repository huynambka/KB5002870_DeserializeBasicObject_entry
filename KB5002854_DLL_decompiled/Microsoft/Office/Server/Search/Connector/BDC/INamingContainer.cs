using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public interface INamingContainer
{
	Guid PropertySet { get; }

	Guid PartitionId { get; }

	void Initialize(Uri uri);

	Uri GetAccessUri(ILobSystem lobSystem);

	Uri GetDisplayUri(ILobSystem lobSystem);

	Uri GetAccessUri(ILobSystemInstance lobSystemInstance);

	Uri GetDisplayUri(ILobSystemInstance lobSystemInstance);

	Uri GetAccessUri(IEntity entity, ILobSystemInstance lobSystemInstance);

	Uri GetDisplayUri(IEntity entity, ILobSystemInstance lobSystemInstance);

	Uri GetAccessUri(IEntityInstance entityInstance);

	Uri GetDisplayUri(IEntityInstance entityInstance, string computedDisplayUri);

	Uri GetAccessUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance);

	Uri GetDisplayUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance);
}
