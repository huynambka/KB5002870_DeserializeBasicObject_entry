using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPEventContext
{
	private Guid m_receiverId;

	private Guid m_contextType;

	private Guid m_contextEventType;

	private Guid m_contextId;

	private Guid m_contextObjectId;

	private Guid m_contextCollectionId;

	public Guid ReceiverId => m_receiverId;

	public Guid ContextType => m_contextType;

	public Guid ContextEventType => m_contextEventType;

	public Guid ContextId => m_contextId;

	public Guid ContextObjectId => m_contextObjectId;

	public Guid ContextCollectionId => m_contextCollectionId;

	internal SPEventContext(byte[] receiverId, byte[] contextType, byte[] contextEventType, byte[] contextId, byte[] contextObjectId, byte[] contextCollectionId)
	{
		m_receiverId = ((receiverId != null) ? new Guid(receiverId) : Guid.Empty);
		m_contextType = ((contextType != null) ? new Guid(contextType) : Guid.Empty);
		m_contextEventType = ((contextEventType != null) ? new Guid(contextEventType) : Guid.Empty);
		m_contextId = ((contextId != null) ? new Guid(contextId) : Guid.Empty);
		m_contextObjectId = ((contextObjectId != null) ? new Guid(contextObjectId) : Guid.Empty);
		m_contextCollectionId = ((contextCollectionId != null) ? new Guid(contextCollectionId) : Guid.Empty);
	}

	internal SPEventContext(Guid receiverId, Guid contextType, Guid contextEventType, Guid contextId, Guid contextObjectId, Guid contextCollectionId)
	{
		m_receiverId = receiverId;
		m_contextType = contextType;
		m_contextEventType = contextEventType;
		m_contextId = contextId;
		m_contextObjectId = contextObjectId;
		m_contextCollectionId = contextCollectionId;
	}
}
