using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProxySiteMapNode : SPNavigationSiteMapNode
{
	private CacheReference cacheReference;

	public CachedObjectSiteMapNode ReferencedNode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), GetType().Assembly, "ReferencedNode"))
			{
				return null;
			}
			CachedObjectSiteMapNode result = null;
			ICachedObject reference = cacheReference.GetReference(base.PortalProvider.CurrentWeb);
			if (reference != null)
			{
				result = (CachedObjectSiteMapNode)reference.GetNavigationNode(base.WebNode.PortalProvider);
			}
			else
			{
				ULS.SendTraceTag(947156589u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Unable to retrieve the ICachedObject that this ProxySiteMapNode references: {0}. The object was likely deleted.", base.Url);
			}
			return result;
		}
	}

	public override string Audience => ReferencedNode.Audience;

	public override DateTime CreatedDate => ReferencedNode.CreatedDate;

	public override DateTime LastModifiedDate => ReferencedNode.LastModifiedDate;

	internal override Guid ObjId => ReferencedNode?.UniqueId ?? base.ObjId;

	internal override string QuickId => string.Concat(ReferencedNode.UniqueId, ",", base.NodeId);

	public override Guid WebId => ReferencedNode.WebId;

	public override bool IsVisible => ReferencedNode.IsVisible;

	public override string Url
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ReferencedNode.Url;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			base.Url = value;
		}
	}

	public override string InternalUrl => ReferencedNode.InternalUrl;

	public override string Title
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ReferencedNode.Title;
		}
	}

	public override string Description
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ReferencedNode.Description;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			base.Description = value;
		}
	}

	internal ProxySiteMapNode(PortalWebSiteMapNode webNode, SPNavigationNode node, PortalSiteMapNode parentNode, ICachedObject cachedObject)
		: base(webNode, node, parentNode, cachedObject.Type, cachedObject.Url, cachedObject.Title, cachedObject.Description)
	{
		cacheReference = cachedObject.GetCacheReference();
	}

	internal ProxySiteMapNode(PortalWebSiteMapNode webNode, SPNavigationNode node, PortalSiteMapNode parentNode, string objId, NodeTypes objType)
		: base(webNode, node, parentNode, objType, node.Url, node.Title, null)
	{
		cacheReference = new CacheReference(objId, objType, webNode.CachedArea.ObjectFactory);
	}

	public ProxySiteMapNode(PortalWebSiteMapNode webNode, PortalSiteMapNode parentNode, CachedObjectSiteMapNode cachedObjectSiteMapNode)
		: this(webNode, null, parentNode, cachedObjectSiteMapNode?.CachedObject)
	{
	}

	public override bool IsAccessibleToUser(SPWeb contextWeb)
	{
		return ReferencedNode.IsAccessibleToUser(contextWeb);
	}

	public override SiteMapNodeCollection GetNavigationChildren(NodeTypes includedHiddenTypes)
	{
		return ReferencedNode.GetNavigationChildren(includedHiddenTypes);
	}

	public override SiteMapNodeCollection GetNavigationChildren(NodeTypes includedTypes, NodeTypes includedHiddenTypes, OrderingMethod ordering, AutomaticSortingMethod method, bool ascending, int lcid)
	{
		return ReferencedNode.GetNavigationChildren(includedTypes, includedHiddenTypes, ordering, method, ascending, lcid);
	}

	protected internal override bool PopulateNavigationChildren(NodeTypes includedTypes)
	{
		return true;
	}
}
