using System.IO;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal static class EntityInstanceFactory
{
	internal static IIndexableItem Create(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer, Stream cacheStream)
	{
		Util.EnsureNotNull("entityInstanceId", entityInstanceId);
		Util.EnsureNotNull("entity", entity);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		Util.EnsureNotNull("cacheStream", cacheStream);
		SerializedEntityInstance serializedInstance = Util.Deserialize<SerializedEntityInstance>(cacheStream);
		ULS.SendTraceTag(1684634162u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "Loading the inline contents of entity instance : " + entityInstanceId);
		EntityInstanceContent content = new EntityInstanceContent(entityInstanceId, entity, lobSystemInstance, serializedInstance, namingContainer);
		if (!Util.IsContainer(entity))
		{
			ULS.SendTraceTag(1684634163u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "New document created for entity instance : " + entityInstanceId);
			return new Document(entityInstanceId, entity, lobSystemInstance, namingContainer, content);
		}
		IMethodInstance stereoType = Util.GetStereoType(entity, (MethodInstanceType)2, throwIfNotFound: true);
		Container container;
		if (Util.IsSmartContainer(stereoType))
		{
			ULS.SendTraceTag(1684634164u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "New smart container created for entity instance : " + entityInstanceId);
			container = new SmartContainer(entityInstanceId, entity, lobSystemInstance, namingContainer, content);
		}
		else
		{
			ULS.SendTraceTag(1684634165u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "New container created for entity instance : " + entityInstanceId);
			container = new Container(entityInstanceId, entity, lobSystemInstance, namingContainer, content);
		}
		if (container.ChangeLogCrawlRole == ChangeLogCrawlRole.StartNode)
		{
			ULS.SendTraceTag(7700552u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "Container promoted to sync container for entity instance : " + entityInstanceId);
			return Container.PromoteToSyncContainer(container);
		}
		return container;
	}

	internal static IIndexableItem Create(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("entityInstanceId", entityInstanceId);
		Util.EnsureNotNull("entity", entity);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		IMethodInstance stereoType = Util.GetStereoType(entity, (MethodInstanceType)2, throwIfNotFound: true);
		if (!Util.IsContainer(entity))
		{
			ULS.SendTraceTag(1684634166u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "New document created for entity instance : " + entityInstanceId);
			return new Document(entityInstanceId, entity, lobSystemInstance, namingContainer);
		}
		Container container;
		if (Util.IsSmartContainer(stereoType))
		{
			ULS.SendTraceTag(1684634167u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "New smart container created for entity instance : " + entityInstanceId);
			container = new SmartContainer(entityInstanceId, entity, lobSystemInstance, namingContainer);
		}
		else
		{
			ULS.SendTraceTag(1684634168u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "New container created for entity instance : " + entityInstanceId);
			container = new Container(entityInstanceId, entity, lobSystemInstance, namingContainer);
		}
		if (container.ChangeLogCrawlRole == ChangeLogCrawlRole.StartNode)
		{
			ULS.SendTraceTag(656544u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "Container promoted to sync container for entity instance : " + entityInstanceId);
			return Container.PromoteToSyncContainer(container);
		}
		return container;
	}
}
