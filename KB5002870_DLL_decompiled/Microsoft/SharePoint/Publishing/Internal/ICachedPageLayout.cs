using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICachedPageLayout : ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	int AnonymousProfileId { get; }

	int AuthenticatedProfileId { get; }
}
