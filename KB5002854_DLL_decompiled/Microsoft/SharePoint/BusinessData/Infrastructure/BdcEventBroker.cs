using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SystemSpecific;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal class BdcEventBroker
{
	private static BdcEventBroker value;

	private static object syncRoot = new object();

	private ObjectCacheInvalidationDelegate objectCacheInvalidationNotifier;

	internal int ObjectCacheInvalidationDelegateSubscriptionCount;

	private RelationshipCacheInvalidationDelegate relationshipCacheInvalidationNotifier;

	internal int RelationshipCacheInvalidationDelegateSubscriptionCount;

	private DynamicMetadataObjectCreationDelegate dynamicMetadataObjectCreationNotifier;

	internal int DynamicMetadataObjectCreationDelegateSubscriptionCount;

	private IDictionary<object, OnPreGenerateProxyAssemblyBytes> preGenEventsByScope = new Dictionary<object, OnPreGenerateProxyAssemblyBytes>();

	private IDictionary<object, OnPostGenerateProxyAssemblyBytes> postGenEventsByScope = new Dictionary<object, OnPostGenerateProxyAssemblyBytes>();

	private StsInformationProviderDelegate stsInformationProviderDelegate;

	private StsInformationExpiredDelegate stsInformationExpiredDelegate;

	public static BdcEventBroker Instance
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new BdcEventBroker();
					}
				}
			}
			return value;
		}
	}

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
		ObjectCacheInvalidationDelegateSubscriptionCount++;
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
		RelationshipCacheInvalidationDelegateSubscriptionCount++;
	}

	internal void NotifyRelationshipCacheInvalidation(Type metadataObjectType)
	{
		if (relationshipCacheInvalidationNotifier != null)
		{
			relationshipCacheInvalidationNotifier(metadataObjectType, new EventArgs());
		}
	}

	public void SubscribeMetadataObjectCreation(DynamicMetadataObjectCreationDelegate codeToRun)
	{
		if (dynamicMetadataObjectCreationNotifier == null)
		{
			dynamicMetadataObjectCreationNotifier = codeToRun;
		}
		else
		{
			dynamicMetadataObjectCreationNotifier = (DynamicMetadataObjectCreationDelegate)Delegate.Combine(dynamicMetadataObjectCreationNotifier, codeToRun);
		}
		DynamicMetadataObjectCreationDelegateSubscriptionCount++;
	}

	public void UnsubscribeMetadataObjectCreation(DynamicMetadataObjectCreationDelegate codeToRun)
	{
		if (dynamicMetadataObjectCreationNotifier != null)
		{
			dynamicMetadataObjectCreationNotifier = (DynamicMetadataObjectCreationDelegate)Delegate.Remove(dynamicMetadataObjectCreationNotifier, codeToRun);
		}
		DynamicMetadataObjectCreationDelegateSubscriptionCount--;
	}

	internal void NotifyDynamicMetadataObjectCreation(Type metadatObjectType, object value, object extraArg1, object metadataCatalog)
	{
		if (dynamicMetadataObjectCreationNotifier != null)
		{
			dynamicMetadataObjectCreationNotifier(metadatObjectType, value, extraArg1, metadataCatalog);
		}
	}

	public void SubscribeOnPreGenerateProxyAssembly(OnPreGenerateProxyAssemblyBytes onPreGenerateProxyAssemblyBytesDelegate, object scope)
	{
		lock (syncRoot)
		{
			preGenEventsByScope[scope] = onPreGenerateProxyAssemblyBytesDelegate;
		}
	}

	internal byte[] NotifyOnPreGenerateProxyAssembly(ILobSystemStruct lobSystemStruct, object scope)
	{
		OnPreGenerateProxyAssemblyBytes onPreGenerateProxyAssemblyBytes = null;
		lock (syncRoot)
		{
			preGenEventsByScope.TryGetValue(scope, out onPreGenerateProxyAssemblyBytes);
		}
		return onPreGenerateProxyAssemblyBytes?.Invoke(lobSystemStruct);
	}

	public void SubscribeOnPostGenerateProxyAssembly(OnPostGenerateProxyAssemblyBytes onPostGenerateProxyAssemblyBytesDelegate, object scope)
	{
		lock (syncRoot)
		{
			postGenEventsByScope[scope] = onPostGenerateProxyAssemblyBytesDelegate;
		}
	}

	internal void NotifyOnPostGenerateProxyAssembly(byte[] bytesGenerated, ILobSystemStruct lobSystemStruct, object scope)
	{
		OnPostGenerateProxyAssemblyBytes onPostGenerateProxyAssemblyBytes = null;
		lock (syncRoot)
		{
			postGenEventsByScope.TryGetValue(scope, out onPostGenerateProxyAssemblyBytes);
		}
		onPostGenerateProxyAssemblyBytes?.Invoke(bytesGenerated, lobSystemStruct);
	}

	internal void ReleaseEventsForScope(object scope)
	{
		lock (syncRoot)
		{
			postGenEventsByScope.Remove(scope);
			preGenEventsByScope.Remove(scope);
		}
	}

	public void SubscribeOnRequiresStsInformartion(StsInformationProviderDelegate eventHandler)
	{
		if (eventHandler == null)
		{
			throw new ArgumentNullException("eventHandler");
		}
		bool flag = false;
		if (stsInformationProviderDelegate == null)
		{
			lock (syncRoot)
			{
				if (stsInformationProviderDelegate == null)
				{
					stsInformationProviderDelegate = eventHandler;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			throw new InvalidOperationException();
		}
	}

	public void UnsubscribeOnRequiresStsInformation(StsInformationProviderDelegate eventHandler)
	{
		if (eventHandler == null)
		{
			throw new ArgumentNullException("eventHandler");
		}
		if (stsInformationProviderDelegate != eventHandler)
		{
			throw new InvalidOperationException();
		}
		if (stsInformationProviderDelegate != null)
		{
			lock (syncRoot)
			{
				stsInformationProviderDelegate = null;
			}
		}
	}

	internal StsInformation NotifyOnRequiresStsInformation(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		lock (syncRoot)
		{
			if (stsInformationProviderDelegate == null)
			{
				throw new InvalidOperationException();
			}
			return stsInformationProviderDelegate(entity, lobSystemInstance);
		}
	}

	public void SubscribeOnStsInformationExpiry(StsInformationExpiredDelegate eventHandler)
	{
		if (eventHandler == null)
		{
			throw new ArgumentNullException("eventHandler");
		}
		lock (syncRoot)
		{
			if (stsInformationExpiredDelegate == null)
			{
				stsInformationExpiredDelegate = eventHandler;
			}
			else
			{
				stsInformationExpiredDelegate = (StsInformationExpiredDelegate)Delegate.Combine(stsInformationExpiredDelegate, eventHandler);
			}
		}
	}

	public void UnsubscribeOnStsInformationExpiry(StsInformationExpiredDelegate eventHandler)
	{
		if (eventHandler == null)
		{
			throw new ArgumentNullException("eventHandler");
		}
		lock (syncRoot)
		{
			stsInformationExpiredDelegate = (StsInformationExpiredDelegate)Delegate.Remove(stsInformationExpiredDelegate, eventHandler);
		}
	}

	internal void NotifyOnStsInformationExpiry(StsInformation stsInformation)
	{
		if (stsInformation == null)
		{
			throw new ArgumentNullException("stsInformation");
		}
		lock (syncRoot)
		{
			if (stsInformationExpiredDelegate != null)
			{
				stsInformationExpiredDelegate(stsInformation);
			}
		}
	}
}
