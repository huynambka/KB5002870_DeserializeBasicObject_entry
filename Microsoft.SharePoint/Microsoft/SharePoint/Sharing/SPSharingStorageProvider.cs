using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ED2 RID: 7890
	internal abstract class SPSharingStorageProvider
	{
		// Token: 0x17005EB6 RID: 24246
		// (get) Token: 0x060138A2 RID: 80034 RVA: 0x0078E00B File Offset: 0x0078C20B
		protected virtual SPSharingManager SharingManager
		{
			get
			{
				return this.m_sharingManager;
			}
		}

		// Token: 0x060138A3 RID: 80035 RVA: 0x0078E013 File Offset: 0x0078C213
		internal SPSharingStorageProvider(SPSharingManager sharingManager)
		{
			this.m_sharingManager = sharingManager;
		}

		// Token: 0x17005EB7 RID: 24247
		// (get) Token: 0x060138A4 RID: 80036
		internal abstract string Name { get; }

		// Token: 0x17005EB8 RID: 24248
		// (get) Token: 0x060138A5 RID: 80037
		internal abstract bool EnabledForCreateOrUpdate { get; }

		// Token: 0x17005EB9 RID: 24249
		// (get) Token: 0x060138A6 RID: 80038
		internal abstract bool EnabledForDelete { get; }

		// Token: 0x17005EBA RID: 24250
		// (get) Token: 0x060138A7 RID: 80039
		internal abstract bool EnabledForRead { get; }

		// Token: 0x060138A8 RID: 80040
		internal abstract SPShare GetShareById(ISPShareableByLinkObject sharedObject, Guid shareId, SPWeb systemWeb = null);

		// Token: 0x060138A9 RID: 80041
		internal abstract SPShare GetShareByAuthKey(ISPShareableByLinkObject sharedObject, string authKey, SPWeb systemWeb = null);

		// Token: 0x060138AA RID: 80042
		internal abstract SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null);

		// Token: 0x060138AB RID: 80043
		internal abstract SPShareCollection GetSharesByObjectId(SPWeb web, Guid sharedObjectId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null);

		// Token: 0x060138AC RID: 80044
		internal abstract SPShareCollection GetSharesByObjectIdsAndSharingPrincipalIds(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null);

		// Token: 0x060138AD RID: 80045
		internal abstract SPShareCollection GetSharesByObjectsAndSharingPrincipalIds(SPWeb systemWeb, List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings);

		// Token: 0x060138AE RID: 80046
		internal abstract bool TryAddShare(SPShare share, SPWeb systemWeb = null);

		// Token: 0x060138AF RID: 80047
		internal abstract bool TryDeleteShare(SPShare share, SPWeb systemWeb = null);

		// Token: 0x060138B0 RID: 80048
		internal abstract bool TryUpdateShare(SPShare share, SPWeb systemWeb = null);

		// Token: 0x0400CC0F RID: 52239
		private SPSharingManager m_sharingManager;
	}
}
