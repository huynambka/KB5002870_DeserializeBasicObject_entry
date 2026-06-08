using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Navigation;

namespace Microsoft.SharePoint.Publishing.Internal;

internal abstract class CachedObjectByRequest : ICachedObject, IDisposable, ICacheAble
{
	protected internal Dictionary<PortalSiteMapProvider, PortalSiteMapNode> siteMapNodeCache = new Dictionary<PortalSiteMapProvider, PortalSiteMapNode>();

	protected internal object objectLock = new object();

	public abstract string ParentID { get; }

	public abstract ICachedObject Parent { get; }

	[PoundPercentUnsafe(Message = "Use Path instead.", ID = "A267083D-856E-49E2-AC1D-9B6BBCD4038B")]
	public string Url => Path.DecodedUrl;

	public abstract SPResourcePath Path { get; }

	public abstract Guid UniqueId { get; }

	public abstract Guid ScopeId { get; }

	public abstract string Title { get; }

	public abstract NodeTypes Type { get; }

	public abstract string Description { get; }

	public abstract DateTime LastModifiedDate { get; }

	public abstract string ID { get; }

	public abstract DateTime CreatedDate { get; }

	public virtual string Audience => string.Empty;

	public virtual bool IncludeInGlobalNavigation => true;

	public virtual bool IncludeInCurrentNavigation => true;

	public abstract CachedUserResource TitleResource { get; }

	public long EstimatedSize { get; private set; }

	public string AreaId { get; private set; }

	public Guid WebId { get; private set; }

	public ICachedObjectFactory ObjectFactory { get; private set; }

	internal CachedObjectByRequest(ICachedObjectFactory factory, SPWeb web)
	{
		ObjectFactory = factory;
		AreaId = CachedAreaUtils.GetAreaId(web);
		WebId = web.ID;
	}

	public abstract void Dispose();

	public abstract PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode);

	public virtual bool UserHasRights(SPWeb contextWeb, SPBasePermissions permMask = (SPBasePermissions)1uL)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return ObjectFactory.CacheManager.AclCache?.UserHasRights(ScopeId, permMask, contextWeb) ?? false;
	}

	public virtual SPBasePermissions GetEffectivePermissions(SPWeb contextWeb)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return (SPBasePermissions)(((_003F?)ObjectFactory.CacheManager.AclCache?.GetEffectivePermissions(ScopeId, contextWeb)) ?? 0);
	}

	public PortalSiteMapNode GetNavigationNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode = null, bool useCache = true)
	{
		PortalSiteMapNode value = null;
		if (useCache)
		{
			try
			{
				if (!siteMapNodeCache.TryGetValue(provider, out value))
				{
					lock (objectLock)
					{
						if (!siteMapNodeCache.TryGetValue(provider, out value))
						{
							value = CreateSiteMapNode(provider, webNode);
							siteMapNodeCache[provider] = value;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6369498u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Something went wrong trying to fetch/create a PortalSiteMapNode for ICachedObject at {0}. Error: {1}", Path, ex.Message);
				throw;
			}
		}
		else
		{
			value = CreateSiteMapNode(provider, webNode);
		}
		return value;
	}

	public void AdjustEstimatedSize(object value)
	{
	}

	public void AdjustEstimatedSize(long change, bool updateCacheTotal)
	{
	}

	public CacheReference GetCacheReference()
	{
		return new CacheReference(this, ObjectFactory);
	}
}
