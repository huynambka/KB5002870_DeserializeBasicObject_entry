using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;

namespace Microsoft.SharePoint.Publishing;

internal class CachedObject : IComparable, ICachedObject, IDisposable, ICacheAble
{
	protected long estimatedSize;

	protected long sizeChangeSinceUpdate;

	private bool countingMemoryUsage = true;

	protected CachedObjectFactory factory;

	private readonly Guid webId;

	private readonly string areaId;

	protected string id = "";

	protected string parentId;

	protected NodeTypes nodeType;

	protected Guid uniqueId = Guid.Empty;

	protected Guid scopeId = Guid.Empty;

	protected DateTime createdDate;

	protected DateTime lastModifiedDate;

	protected CachedUserResource title;

	protected SPResourcePath path;

	protected CachedUserResource description;

	private int cacheVersion;

	protected internal object objectLock = new object();

	protected internal Dictionary<PortalSiteMapProvider, PortalSiteMapNode> siteMapNodeCache = new Dictionary<PortalSiteMapProvider, PortalSiteMapNode>();

	internal bool CountingMemoryUsage
	{
		get
		{
			return countingMemoryUsage;
		}
		set
		{
			countingMemoryUsage = value;
		}
	}

	public long EstimatedSize => estimatedSize;

	internal int CacheVersion
	{
		get
		{
			return cacheVersion;
		}
		set
		{
			cacheVersion = value;
		}
	}

	public Guid UniqueId => uniqueId;

	public string ID => id;

	public Guid WebId => webId;

	public string AreaId => areaId;

	public string ParentID
	{
		get
		{
			if (parentId == Guid.Empty.ToString())
			{
				return null;
			}
			return parentId;
		}
	}

	public Guid ScopeId => scopeId;

	public DateTime CreatedDate => createdDate;

	public DateTime LastModifiedDate => lastModifiedDate;

	public string Title
	{
		get
		{
			if (title == null)
			{
				return string.Empty;
			}
			return title.Resource;
		}
	}

	public CachedUserResource TitleResource => title;

	[PoundPercentUnsafe(Message = "Use Path instead.", ID = "44047027-1014-4938-8051-BE807CE36546")]
	public string Url => Path.DecodedUrl;

	public SPResourcePath Path => path;

	public string Description
	{
		get
		{
			if (description == null)
			{
				return string.Empty;
			}
			return description.Resource;
		}
	}

	public virtual string Audience => string.Empty;

	public virtual ICachedObject Parent
	{
		get
		{
			if (parentId == null)
			{
				return null;
			}
			return factory.CreateWebFromUrlNoUpperCase(parentId);
		}
	}

	public virtual NodeTypes Type => nodeType;

	public virtual bool IncludeInGlobalNavigation => true;

	public virtual bool IncludeInCurrentNavigation => true;

	public ICachedObjectFactory ObjectFactory => factory;

	public void AdjustEstimatedSize(object value)
	{
		int num = CachedObjectUtils.EstimateSize(value);
		checked
		{
			estimatedSize += num;
			sizeChangeSinceUpdate += num;
		}
	}

	public void AdjustEstimatedSize(long change, bool updateCacheTotal)
	{
		checked
		{
			estimatedSize += change;
			sizeChangeSinceUpdate += change;
			if (updateCacheTotal && countingMemoryUsage)
			{
				factory.AdjustEstimatedCacheSize(sizeChangeSinceUpdate);
				sizeChangeSinceUpdate = 0L;
			}
		}
	}

	internal CachedObject(ICachedObjectFactory factory, SPWeb web, NodeTypes nodeType, string id, string parentId, CachedUserResource title, SPResourcePath path, CachedUserResource description)
	{
		this.factory = factory as CachedObjectFactory;
		this.id = id;
		AdjustEstimatedSize(this.id);
		webId = web.ID;
		AdjustEstimatedSize(webId);
		areaId = CachedAreaUtils.GetAreaId(web);
		AdjustEstimatedSize(areaId);
		this.parentId = parentId;
		AdjustEstimatedSize(parentId);
		this.title = title;
		AdjustEstimatedSize(title);
		this.path = path;
		AdjustEstimatedSize(path);
		this.description = description;
		AdjustEstimatedSize(description);
		this.nodeType = nodeType;
		AdjustEstimatedSize(this.nodeType);
		AdjustEstimatedSize(uniqueId);
		AdjustEstimatedSize(scopeId);
		AdjustEstimatedSize(createdDate);
		AdjustEstimatedSize(lastModifiedDate);
		AdjustEstimatedSize(estimatedSize);
		AdjustEstimatedSize(sizeChangeSinceUpdate);
		cacheVersion = this.factory.FlushCount;
	}

	public CacheReference GetCacheReference()
	{
		return new CacheReference(this, factory);
	}

	public virtual PortalSiteMapNode GetNavigationNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode = null, bool useCache = true)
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
				ULS.SendTraceTag(6369621u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Something went wrong trying to fetch/create a PortalSiteMapNode for ICachedObject at {0}. Error: {1}", Url, ex.Message);
				throw;
			}
		}
		else
		{
			value = CreateSiteMapNode(provider, webNode);
		}
		return value;
	}

	public virtual PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode)
	{
		throw new NotImplementedException();
	}

	public virtual bool UserHasRights(SPWeb contextWeb, SPBasePermissions permMask = (SPBasePermissions)1uL)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (ObjectFactory.CacheManager.AclCache is AclCache aclCache)
		{
			return aclCache.UserHasRights(ScopeId, permMask, contextWeb);
		}
		return false;
	}

	public SPBasePermissions GetEffectivePermissions(SPWeb contextWeb)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!(ObjectFactory.CacheManager.AclCache is AclCache aclCache))
		{
			return (SPBasePermissions)0;
		}
		return aclCache.GetEffectivePermissions(ScopeId, contextWeb);
	}

	public int CompareTo(object obj)
	{
		ICachedObject cachedObject = obj as ICachedObject;
		CommonUtilities.ConfirmNotNull(cachedObject == null, "obj");
		int num = Title.CompareTo(cachedObject.Title);
		if (num == 0)
		{
			num = Url.CompareTo(cachedObject.Url);
		}
		return num;
	}

	public void Dispose()
	{
	}
}
