using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Navigation;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICachedObject : IDisposable, ICacheAble
{
	string ParentID { get; }

	ICachedObject Parent { get; }

	[PoundPercentUnsafe(Message = "Use Path instead.", ID = "DBFAB884-F7B6-47EA-A81B-CDFE5E698634")]
	string Url { get; }

	SPResourcePath Path { get; }

	ICachedObjectFactory ObjectFactory { get; }

	Guid UniqueId { get; }

	Guid ScopeId { get; }

	string Title { get; }

	NodeTypes Type { get; }

	string Description { get; }

	Guid WebId { get; }

	DateTime LastModifiedDate { get; }

	string ID { get; }

	DateTime CreatedDate { get; }

	string Audience { get; }

	bool IncludeInCurrentNavigation { get; }

	bool IncludeInGlobalNavigation { get; }

	CachedUserResource TitleResource { get; }

	long EstimatedSize { get; }

	string AreaId { get; }

	bool UserHasRights(SPWeb contextWeb, SPBasePermissions permMask = (SPBasePermissions)1uL);

	SPBasePermissions GetEffectivePermissions(SPWeb contextWeb);

	PortalSiteMapNode GetNavigationNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode = null, bool useCache = true);

	void AdjustEstimatedSize(object value);

	void AdjustEstimatedSize(long change, bool updateCacheTotal);

	CacheReference GetCacheReference();

	PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode);
}
