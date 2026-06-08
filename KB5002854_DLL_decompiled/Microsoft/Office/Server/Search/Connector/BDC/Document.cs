using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class Document : EntityInstance, IDocument, IIndexableItem, IDisposable
{
	internal Document(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer, EntityInstanceContent content)
		: base(entityInstanceId, entity, lobSystemInstance, namingContainer, content)
	{
	}

	internal Document(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
		: base(entityInstanceId, entity, lobSystemInstance, namingContainer)
	{
	}

	public IDocumentContent GetContent()
	{
		EnsureContent();
		return content;
	}
}
