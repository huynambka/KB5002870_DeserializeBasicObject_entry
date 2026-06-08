using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal static class EntityFactory
{
	internal static IIndexableItem Create(IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		if (Util.HasChangeLog(entity))
		{
			return new SynchronizableEntity(entity, lobSystemInstance, namingContainer);
		}
		return new Entity(entity, lobSystemInstance, namingContainer);
	}
}
