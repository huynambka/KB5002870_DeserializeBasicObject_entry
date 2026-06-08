using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICachedPage : ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	int CurrentSourcePageVersion { get; }

	int ReconciledSourcePageVersion { get; }

	bool IsMarkedAsInVariationSourceHierarchy { get; }

	bool IsLocked { get; }

	bool IsOnHold { get; }

	bool IsDeleteBlocked { get; }

	bool IsDisconnected { get; }

	string PageLayoutUrl { get; }

	bool IsRecord { get; }

	bool IsDefaultPage { get; }

	int EffectiveAnonymousPageCacheProfileId { get; }

	int EffectiveAuthenticatedPageCacheProfileId { get; }
}
