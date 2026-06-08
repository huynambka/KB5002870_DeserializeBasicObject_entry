using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Sharing;

internal abstract class SPSharingStorageProvider
{
	private SPSharingManager m_sharingManager;

	protected virtual SPSharingManager SharingManager => m_sharingManager;

	internal abstract string Name { get; }

	internal abstract bool EnabledForCreateOrUpdate { get; }

	internal abstract bool EnabledForDelete { get; }

	internal abstract bool EnabledForRead { get; }

	internal SPSharingStorageProvider(SPSharingManager sharingManager)
	{
		m_sharingManager = sharingManager;
	}

	internal abstract SPShare GetShareById(ISPShareableByLinkObject sharedObject, Guid shareId, SPWeb systemWeb = null);

	internal abstract SPShare GetShareByAuthKey(ISPShareableByLinkObject sharedObject, string authKey, SPWeb systemWeb = null);

	internal abstract SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null);

	internal abstract SPShareCollection GetSharesByObjectId(SPWeb web, Guid sharedObjectId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null);

	internal abstract SPShareCollection GetSharesByObjectIdsAndSharingPrincipalIds(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null);

	internal abstract SPShareCollection GetSharesByObjectsAndSharingPrincipalIds(SPWeb systemWeb, List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings);

	internal abstract bool TryAddShare(SPShare share, SPWeb systemWeb = null);

	internal abstract bool TryDeleteShare(SPShare share, SPWeb systemWeb = null);

	internal abstract bool TryUpdateShare(SPShare share, SPWeb systemWeb = null);
}
