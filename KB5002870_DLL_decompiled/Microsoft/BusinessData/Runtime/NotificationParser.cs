using System;
using System.Collections.Specialized;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public abstract class NotificationParser
{
	public byte[] NotificationMessage { get; private set; }

	public NameValueCollection NotificationHeaders { get; private set; }

	public abstract Identity ChangedItemIdentity { get; }

	public virtual IEntityInstance ChangedEntityInstance
	{
		get
		{
			Identity changedItemIdentity = ChangedItemIdentity;
			return Entity.FindSpecific(changedItemIdentity, LobSystemInstance);
		}
	}

	protected IEntity Entity { get; private set; }

	protected ILobSystemInstance LobSystemInstance { get; private set; }

	public void Initialize(NameValueCollection headers, byte[] message, IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		if (message == null)
		{
			message = new byte[0];
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		NotificationHeaders = headers;
		NotificationMessage = message;
		Entity = entity;
		LobSystemInstance = lobSystemInstance;
	}
}
