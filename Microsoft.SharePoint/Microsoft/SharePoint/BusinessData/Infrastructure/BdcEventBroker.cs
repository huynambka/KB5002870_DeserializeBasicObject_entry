using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SystemSpecific;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020035F5 RID: 13813
	internal class BdcEventBroker
	{
		// Token: 0x1700A4C8 RID: 42184
		// (get) Token: 0x06020224 RID: 131620 RVA: 0x00B20230 File Offset: 0x00B1E430
		public static BdcEventBroker Instance
		{
			get
			{
				if (BdcEventBroker.value == null)
				{
					lock (BdcEventBroker.syncRoot)
					{
						if (BdcEventBroker.value == null)
						{
							BdcEventBroker.value = new BdcEventBroker();
						}
					}
				}
				return BdcEventBroker.value;
			}
		}

		// Token: 0x06020225 RID: 131621 RVA: 0x00B20288 File Offset: 0x00B1E488
		private BdcEventBroker()
		{
		}

		// Token: 0x06020226 RID: 131622 RVA: 0x00B202A6 File Offset: 0x00B1E4A6
		public void SubscribeObjectCacheInvalidation(ObjectCacheInvalidationDelegate bdcEventHandler)
		{
			if (this.objectCacheInvalidationNotifier == null)
			{
				this.objectCacheInvalidationNotifier = bdcEventHandler;
			}
			else
			{
				this.objectCacheInvalidationNotifier = (ObjectCacheInvalidationDelegate)Delegate.Combine(this.objectCacheInvalidationNotifier, bdcEventHandler);
			}
			this.ObjectCacheInvalidationDelegateSubscriptionCount++;
		}

		// Token: 0x06020227 RID: 131623 RVA: 0x00B202DE File Offset: 0x00B1E4DE
		internal void NotifyObjectCacheInvalidation(Type metadataObjectType)
		{
			if (this.objectCacheInvalidationNotifier != null)
			{
				this.objectCacheInvalidationNotifier(metadataObjectType, new EventArgs());
			}
		}

		// Token: 0x06020228 RID: 131624 RVA: 0x00B202F9 File Offset: 0x00B1E4F9
		public void SubscribeRelationshipCacheInvalidation(RelationshipCacheInvalidationDelegate bdcEventHandler)
		{
			if (this.relationshipCacheInvalidationNotifier == null)
			{
				this.relationshipCacheInvalidationNotifier = bdcEventHandler;
			}
			else
			{
				this.relationshipCacheInvalidationNotifier = (RelationshipCacheInvalidationDelegate)Delegate.Combine(this.relationshipCacheInvalidationNotifier, bdcEventHandler);
			}
			this.RelationshipCacheInvalidationDelegateSubscriptionCount++;
		}

		// Token: 0x06020229 RID: 131625 RVA: 0x00B20331 File Offset: 0x00B1E531
		internal void NotifyRelationshipCacheInvalidation(Type metadataObjectType)
		{
			if (this.relationshipCacheInvalidationNotifier != null)
			{
				this.relationshipCacheInvalidationNotifier(metadataObjectType, new EventArgs());
			}
		}

		// Token: 0x0602022A RID: 131626 RVA: 0x00B2034C File Offset: 0x00B1E54C
		public void SubscribeMetadataObjectCreation(DynamicMetadataObjectCreationDelegate codeToRun)
		{
			if (this.dynamicMetadataObjectCreationNotifier == null)
			{
				this.dynamicMetadataObjectCreationNotifier = codeToRun;
			}
			else
			{
				this.dynamicMetadataObjectCreationNotifier = (DynamicMetadataObjectCreationDelegate)Delegate.Combine(this.dynamicMetadataObjectCreationNotifier, codeToRun);
			}
			this.DynamicMetadataObjectCreationDelegateSubscriptionCount++;
		}

		// Token: 0x0602022B RID: 131627 RVA: 0x00B20384 File Offset: 0x00B1E584
		public void UnsubscribeMetadataObjectCreation(DynamicMetadataObjectCreationDelegate codeToRun)
		{
			if (this.dynamicMetadataObjectCreationNotifier != null)
			{
				this.dynamicMetadataObjectCreationNotifier = (DynamicMetadataObjectCreationDelegate)Delegate.Remove(this.dynamicMetadataObjectCreationNotifier, codeToRun);
			}
			this.DynamicMetadataObjectCreationDelegateSubscriptionCount--;
		}

		// Token: 0x0602022C RID: 131628 RVA: 0x00B203B3 File Offset: 0x00B1E5B3
		internal void NotifyDynamicMetadataObjectCreation(Type metadatObjectType, object value, object extraArg1, object metadataCatalog)
		{
			if (this.dynamicMetadataObjectCreationNotifier != null)
			{
				this.dynamicMetadataObjectCreationNotifier(metadatObjectType, value, extraArg1, metadataCatalog);
			}
		}

		// Token: 0x0602022D RID: 131629 RVA: 0x00B203D0 File Offset: 0x00B1E5D0
		public void SubscribeOnPreGenerateProxyAssembly(OnPreGenerateProxyAssemblyBytes onPreGenerateProxyAssemblyBytesDelegate, object scope)
		{
			lock (BdcEventBroker.syncRoot)
			{
				this.preGenEventsByScope[scope] = onPreGenerateProxyAssemblyBytesDelegate;
			}
		}

		// Token: 0x0602022E RID: 131630 RVA: 0x00B20418 File Offset: 0x00B1E618
		internal byte[] NotifyOnPreGenerateProxyAssembly(ILobSystemStruct lobSystemStruct, object scope)
		{
			OnPreGenerateProxyAssemblyBytes onPreGenerateProxyAssemblyBytes = null;
			lock (BdcEventBroker.syncRoot)
			{
				this.preGenEventsByScope.TryGetValue(scope, out onPreGenerateProxyAssemblyBytes);
			}
			if (onPreGenerateProxyAssemblyBytes != null)
			{
				return onPreGenerateProxyAssemblyBytes(lobSystemStruct);
			}
			return null;
		}

		// Token: 0x0602022F RID: 131631 RVA: 0x00B20470 File Offset: 0x00B1E670
		public void SubscribeOnPostGenerateProxyAssembly(OnPostGenerateProxyAssemblyBytes onPostGenerateProxyAssemblyBytesDelegate, object scope)
		{
			lock (BdcEventBroker.syncRoot)
			{
				this.postGenEventsByScope[scope] = onPostGenerateProxyAssemblyBytesDelegate;
			}
		}

		// Token: 0x06020230 RID: 131632 RVA: 0x00B204B8 File Offset: 0x00B1E6B8
		internal void NotifyOnPostGenerateProxyAssembly(byte[] bytesGenerated, ILobSystemStruct lobSystemStruct, object scope)
		{
			OnPostGenerateProxyAssemblyBytes onPostGenerateProxyAssemblyBytes = null;
			lock (BdcEventBroker.syncRoot)
			{
				this.postGenEventsByScope.TryGetValue(scope, out onPostGenerateProxyAssemblyBytes);
			}
			if (onPostGenerateProxyAssemblyBytes != null)
			{
				onPostGenerateProxyAssemblyBytes(bytesGenerated, lobSystemStruct);
			}
		}

		// Token: 0x06020231 RID: 131633 RVA: 0x00B20510 File Offset: 0x00B1E710
		internal void ReleaseEventsForScope(object scope)
		{
			lock (BdcEventBroker.syncRoot)
			{
				this.postGenEventsByScope.Remove(scope);
				this.preGenEventsByScope.Remove(scope);
			}
		}

		// Token: 0x06020232 RID: 131634 RVA: 0x00B20564 File Offset: 0x00B1E764
		public void SubscribeOnRequiresStsInformartion(StsInformationProviderDelegate eventHandler)
		{
			if (eventHandler == null)
			{
				throw new ArgumentNullException("eventHandler");
			}
			bool flag = false;
			if (this.stsInformationProviderDelegate == null)
			{
				lock (BdcEventBroker.syncRoot)
				{
					if (this.stsInformationProviderDelegate == null)
					{
						this.stsInformationProviderDelegate = eventHandler;
						flag = true;
					}
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06020233 RID: 131635 RVA: 0x00B205D0 File Offset: 0x00B1E7D0
		public void UnsubscribeOnRequiresStsInformation(StsInformationProviderDelegate eventHandler)
		{
			if (eventHandler == null)
			{
				throw new ArgumentNullException("eventHandler");
			}
			if (this.stsInformationProviderDelegate != eventHandler)
			{
				throw new InvalidOperationException();
			}
			if (this.stsInformationProviderDelegate != null)
			{
				lock (BdcEventBroker.syncRoot)
				{
					this.stsInformationProviderDelegate = null;
				}
			}
		}

		// Token: 0x06020234 RID: 131636 RVA: 0x00B2063C File Offset: 0x00B1E83C
		internal StsInformation NotifyOnRequiresStsInformation(IEntity entity, ILobSystemInstance lobSystemInstance)
		{
			StsInformation stsInformation;
			lock (BdcEventBroker.syncRoot)
			{
				if (this.stsInformationProviderDelegate == null)
				{
					throw new InvalidOperationException();
				}
				stsInformation = this.stsInformationProviderDelegate(entity, lobSystemInstance);
			}
			return stsInformation;
		}

		// Token: 0x06020235 RID: 131637 RVA: 0x00B20694 File Offset: 0x00B1E894
		public void SubscribeOnStsInformationExpiry(StsInformationExpiredDelegate eventHandler)
		{
			if (eventHandler == null)
			{
				throw new ArgumentNullException("eventHandler");
			}
			lock (BdcEventBroker.syncRoot)
			{
				if (this.stsInformationExpiredDelegate == null)
				{
					this.stsInformationExpiredDelegate = eventHandler;
				}
				else
				{
					this.stsInformationExpiredDelegate = (StsInformationExpiredDelegate)Delegate.Combine(this.stsInformationExpiredDelegate, eventHandler);
				}
			}
		}

		// Token: 0x06020236 RID: 131638 RVA: 0x00B20704 File Offset: 0x00B1E904
		public void UnsubscribeOnStsInformationExpiry(StsInformationExpiredDelegate eventHandler)
		{
			if (eventHandler == null)
			{
				throw new ArgumentNullException("eventHandler");
			}
			lock (BdcEventBroker.syncRoot)
			{
				this.stsInformationExpiredDelegate = (StsInformationExpiredDelegate)Delegate.Remove(this.stsInformationExpiredDelegate, eventHandler);
			}
		}

		// Token: 0x06020237 RID: 131639 RVA: 0x00B20764 File Offset: 0x00B1E964
		internal void NotifyOnStsInformationExpiry(StsInformation stsInformation)
		{
			if (stsInformation == null)
			{
				throw new ArgumentNullException("stsInformation");
			}
			lock (BdcEventBroker.syncRoot)
			{
				if (this.stsInformationExpiredDelegate != null)
				{
					this.stsInformationExpiredDelegate(stsInformation);
				}
			}
		}

		// Token: 0x0401A494 RID: 107668
		private static BdcEventBroker value;

		// Token: 0x0401A495 RID: 107669
		private static object syncRoot = new object();

		// Token: 0x0401A496 RID: 107670
		private ObjectCacheInvalidationDelegate objectCacheInvalidationNotifier;

		// Token: 0x0401A497 RID: 107671
		internal int ObjectCacheInvalidationDelegateSubscriptionCount;

		// Token: 0x0401A498 RID: 107672
		private RelationshipCacheInvalidationDelegate relationshipCacheInvalidationNotifier;

		// Token: 0x0401A499 RID: 107673
		internal int RelationshipCacheInvalidationDelegateSubscriptionCount;

		// Token: 0x0401A49A RID: 107674
		private DynamicMetadataObjectCreationDelegate dynamicMetadataObjectCreationNotifier;

		// Token: 0x0401A49B RID: 107675
		internal int DynamicMetadataObjectCreationDelegateSubscriptionCount;

		// Token: 0x0401A49C RID: 107676
		private IDictionary<object, OnPreGenerateProxyAssemblyBytes> preGenEventsByScope = new Dictionary<object, OnPreGenerateProxyAssemblyBytes>();

		// Token: 0x0401A49D RID: 107677
		private IDictionary<object, OnPostGenerateProxyAssemblyBytes> postGenEventsByScope = new Dictionary<object, OnPostGenerateProxyAssemblyBytes>();

		// Token: 0x0401A49E RID: 107678
		private StsInformationProviderDelegate stsInformationProviderDelegate;

		// Token: 0x0401A49F RID: 107679
		private StsInformationExpiredDelegate stsInformationExpiredDelegate;
	}
}
