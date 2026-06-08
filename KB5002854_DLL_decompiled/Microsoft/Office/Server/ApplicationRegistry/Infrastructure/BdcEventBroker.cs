using System;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class BdcEventBroker
{
	private static BdcEventBroker value = new BdcEventBroker();

	private ObjectCacheInvalidationDelegate objectCacheInvalidationNotifier;

	private RelationshipCacheInvalidationDelegate relationshipCacheInvalidationNotifier;

	public static BdcEventBroker Instance => value;

	private BdcEventBroker()
	{
	}

	public void SubscribeObjectCacheInvalidation(ObjectCacheInvalidationDelegate bdcEventHandler)
	{
		if (objectCacheInvalidationNotifier == null)
		{
			objectCacheInvalidationNotifier = bdcEventHandler;
		}
		else
		{
			objectCacheInvalidationNotifier = (ObjectCacheInvalidationDelegate)Delegate.Combine(objectCacheInvalidationNotifier, bdcEventHandler);
		}
	}

	internal void NotifyObjectCacheInvalidation(Type metadataObjectType)
	{
		if (objectCacheInvalidationNotifier != null)
		{
			objectCacheInvalidationNotifier(metadataObjectType, new EventArgs());
		}
	}

	public void SubscribeRelationshipCacheInvalidation(RelationshipCacheInvalidationDelegate bdcEventHandler)
	{
		if (relationshipCacheInvalidationNotifier == null)
		{
			relationshipCacheInvalidationNotifier = bdcEventHandler;
		}
		else
		{
			relationshipCacheInvalidationNotifier = (RelationshipCacheInvalidationDelegate)Delegate.Combine(relationshipCacheInvalidationNotifier, bdcEventHandler);
		}
	}

	internal void NotifyRelationshipCacheInvalidation(Type metadataObjectType)
	{
		if (relationshipCacheInvalidationNotifier != null)
		{
			relationshipCacheInvalidationNotifier(metadataObjectType, new EventArgs());
		}
	}
}
