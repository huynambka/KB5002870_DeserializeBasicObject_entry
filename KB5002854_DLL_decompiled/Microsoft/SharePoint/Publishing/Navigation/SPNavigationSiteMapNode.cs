using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPNavigationSiteMapNode : PortalSiteMapNode
{
	internal const string BlankUrlKey = "BlankUrl";

	internal const string DescriptionKey = "Description";

	internal const string DocumentReferenceKey = "DocumentReference";

	internal const string UrlQueryStringKey = "UrlQueryString";

	internal const string UrlFragmentKey = "UrlFragment";

	internal const string NavigationNodeId = "?SPNavigationNodeId=";

	private SPNavigationNode node;

	private Guid objId;

	private int nodeId;

	private bool isExternal;

	private PortalSiteMapNode navigationParent;

	private CacheReference cacheReference;

	private Guid scopeId;

	private SPBasePermissions requiredPermissions;

	private CachedUserResource titleResource;

	private static int newNodeCounter = -1;

	public override string Title
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (titleResource != null)
			{
				if (!base.PortalProvider.EncodeOutput)
				{
					return titleResource.Resource;
				}
				return SPHttpUtility.HtmlEncode(titleResource.Resource);
			}
			return base.Title;
		}
	}

	public override string InternalTitle
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (titleResource != null)
			{
				return titleResource.Resource;
			}
			return base.InternalTitle;
		}
	}

	internal virtual Guid ObjId
	{
		get
		{
			return objId;
		}
		set
		{
			objId = value;
		}
	}

	public int NodeId => nodeId;

	internal override string QuickId => string.Concat(objId, ",", nodeId);

	public bool IsExternal => isExternal;

	internal static SPNavigationSiteMapNode CreateSPNavigationSiteMapNode(PortalWebSiteMapNode webNode, SPNavigationNode node, PortalSiteMapNode parentNode)
	{
		string defaultValue = (string.IsNullOrEmpty(node.Title) ? node.Url : node.Title);
		CachedUserResource title = new CachedUserResource(node.TitleResource, node.Navigation.Web.UICulture, defaultValue);
		string text = (string)node.Properties["Description"];
		if (text == null)
		{
			text = string.Empty;
		}
		NodeTypes nodeTypes = NodeTypes.None;
		string text2 = (string)node.Properties["NodeType"];
		if (text2 != null)
		{
			nodeTypes = (NodeTypes)Enum.Parse(typeof(NodeTypes), text2);
			if ((nodeTypes & NodeTypes.AuthoredLink) > NodeTypes.None && ((SPBaseCollection)node.Children).Count > 0)
			{
				nodeTypes = NodeTypes.None;
			}
		}
		if (nodeTypes == NodeTypes.None)
		{
			nodeTypes = ((node.Parent.Id != 1002 && node.Parent.Id != 1025) ? NodeTypes.AuthoredLinkPlain : NodeTypes.Heading);
		}
		SPNavigationSiteMapNode sPNavigationSiteMapNode = null;
		try
		{
			return new SPNavigationSiteMapNode(webNode, node, parentNode, nodeTypes, node.Url, title, text);
		}
		catch (HttpException)
		{
			return new SPNavigationSiteMapNode(webNode, node, parentNode, nodeTypes, string.Empty, title, text);
		}
	}

	protected SPNavigationSiteMapNode(PortalWebSiteMapNode webNode, SPNavigationNode node, PortalSiteMapNode parentNode, NodeTypes type, string url, string title, string description)
		: base(webNode, ((node != null && webNode.PortalProvider.RequireUniqueKeysForNodes) || (node != null && node.Properties.ContainsKey("BlankUrl") && bool.Parse((string)node.Properties["BlankUrl"]))) ? (webNode.InternalUrl + "?SPNavigationNodeId=" + node.Id) : url, type, url, title, description)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Invalid comparison between Unknown and I4
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Invalid comparison between Unknown and I4
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		isExternal = true;
		cacheReference = null;
		scopeId = Guid.Empty;
		requiredPermissions = (SPBasePermissions)0;
		if (node != null)
		{
			this.node = node;
			objId = webNode.UniqueId;
			nodeId = node.Id;
			isExternal = IsExternalSPNavigationNode(node);
			NameValueCollection nameValueCollection = new NameValueCollection(node.Properties.Count);
			foreach (DictionaryEntry property in node.Properties)
			{
				string text = property.Key as string;
				string value = property.Value.ToString();
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value))
				{
					nameValueCollection[text] = value;
				}
			}
			if (nameValueCollection["CreatedDate"] == null)
			{
				nameValueCollection["CreatedDate"] = node.LastModified.ToString();
				nameValueCollection["LastModifiedDate"] = node.LastModified.ToString();
			}
			string text2 = nameValueCollection["CreatedDate"];
			if (text2 != null)
			{
				createdDate = DateTime.Parse(text2);
			}
			text2 = nameValueCollection["LastModifiedDate"];
			if (text2 != null)
			{
				lastModifiedDate = DateTime.Parse(text2);
			}
			text2 = nameValueCollection["Audience"];
			if (text2 != null)
			{
				audience = text2;
			}
			text2 = nameValueCollection["BlankUrl"];
			if (text2 != null && bool.Parse(text2))
			{
				Url = string.Empty;
				internalUrl = string.Empty;
			}
			base.Attributes = nameValueCollection;
		}
		else
		{
			this.node = null;
			objId = Guid.Empty;
			nodeId = checked(newNodeCounter--);
			isExternal = false;
		}
		navigationParent = parentNode;
		if (node == null || isExternal || (type & (NodeTypes.Area | NodeTypes.Page)) != NodeTypes.None)
		{
			return;
		}
		scopeId = node.TargetSecurityScopeId;
		if (node.IsExternal)
		{
			ICachedObjectFactory objectFactory = CacheManagerFactory.GetManager(node.Navigation.Web.Site).ObjectFactory;
			ICachedObject cachedObject = objectFactory.CreateListItemFromUrl(url, node.Navigation.Web);
			if (cachedObject != null)
			{
				cacheReference = cachedObject.GetCacheReference();
			}
		}
		else if (node.TargetSecurityScopeId == Guid.Empty)
		{
			requiredPermissions = (SPBasePermissions)0;
		}
		else if ((int)node.TargetParentObjectType == 2)
		{
			requiredPermissions = (SPBasePermissions)1;
		}
		else if ((int)node.TargetParentObjectType == 1)
		{
			requiredPermissions = (SPBasePermissions)4096;
		}
		else
		{
			requiredPermissions = (SPBasePermissions)131072;
		}
	}

	internal SPNavigationSiteMapNode(PortalWebSiteMapNode webNode, SPNavigationNode node, PortalSiteMapNode parentNode, NodeTypes type, string url, CachedUserResource title, string description)
		: this(webNode, node, parentNode, type, url, string.Empty, description)
	{
		titleResource = title;
	}

	public override bool IsAccessibleToUser(SPWeb contextWeb)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		if (cacheReference != null)
		{
			ICachedObject reference = cacheReference.GetReference(contextWeb);
			result = base.PortalProvider.UserHasRightsToCachedObject(reference, contextWeb);
		}
		else if (scopeId != Guid.Empty)
		{
			result = base.WebNode.CachedArea.ObjectFactory.CacheManager.AclCache.UserHasRights(scopeId, requiredPermissions, contextWeb);
		}
		return result;
	}

	public override PortalSiteMapNode GetNavigationParent()
	{
		return navigationParent;
	}

	protected internal override bool PopulateNavigationChildren(NodeTypes includedTypes)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		if (navigationChildren == null)
		{
			if (node != null)
			{
				SPNavigationNodeCollection children = node.Children;
				node = null;
				List<PortalSiteMapNode> list = new List<PortalSiteMapNode>((children != null) ? ((SPBaseCollection)children).Count : 0);
				if (children != null)
				{
					SPNavigationNode previousSibling = null;
					foreach (SPNavigationNode item in (SPBaseCollection)children)
					{
						SPNavigationNode val = item;
						PortalSiteMapNode portalSiteMapNode = base.WebNode.ProcessSPNavigationNode(val, previousSibling, this);
						if (portalSiteMapNode != null)
						{
							portalSiteMapNode.PopulateNavigationChildren(includedTypes);
							list.Add(portalSiteMapNode);
						}
						previousSibling = val;
					}
				}
				if (base.WebNode.NavigationOrderingMethod != OrderingMethod.Manual)
				{
					NavigationComparer navigationComparer = base.WebNode.GetNavigationComparer();
					navigationComparer.SortNavigationNodes(list);
				}
				navigationChildren = new SiteMapNodeCollection(list.ToArray());
				node = null;
			}
			else
			{
				navigationChildren = PortalSiteMapProvider.EmptyCollection;
			}
		}
		return true;
	}

	private static string NormalizeUrl(string url, out string queryString, out string fragment)
	{
		fragment = string.Empty;
		queryString = string.Empty;
		if (url == null)
		{
			return url;
		}
		string text = url;
		int num = text.IndexOf('#');
		checked
		{
			if (num != -1)
			{
				fragment = text.Substring(num + 1);
				text = text.Remove(num);
			}
			num = text.IndexOf('?');
			if (num != -1)
			{
				queryString = text.Substring(num + 1);
				text = text.Remove(num);
			}
			return text;
		}
	}

	public static bool IsExternalSPNavigationNode(SPNavigationNode node)
	{
		CommonUtilities.ConfirmNotNull(node, "node");
		CommonUtilities.ConfirmNotNull(node.Properties, "node.Properties");
		if (node.IsExternal)
		{
			return !node.Properties.ContainsKey("DocumentReference");
		}
		return false;
	}

	public static SPNavigationNode UpdateSPNavigationNode(SPNavigationNode node, SPNavigationNode previous, string name, string url, string description, string target, string audience, bool forceCreate)
	{
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(node, "node");
		CommonUtilities.ConfirmNotNull(node.Properties, "node.Properties");
		CommonUtilities.ConfirmNotNull(node.Children, "node.Children");
		CommonUtilities.ConfirmNotNull(node.Navigation, "node.Navigation");
		CommonUtilities.ConfirmNotNull(node.Navigation.Web, "node.Navigation.Web");
		ULS.SendTraceTag(18441346u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UpdateSPNavigationNode: [name: {0}, url: {1}, description: {2}, target: {3}, audience:{4}, forceCreate:{5}]", name, url, description, target, audience, forceCreate);
		string queryString;
		string fragment;
		string text = NormalizeUrl(url, out queryString, out fragment);
		bool flag = string.Compare(node.Url, url, StringComparison.OrdinalIgnoreCase) == 0;
		bool flag2 = string.Compare(node.Url, text, StringComparison.OrdinalIgnoreCase) == 0;
		bool flag3 = IsExternalSPNavigationNode(node);
		ULS.SendTraceTag(18441347u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UpdateSPNavigationNode: [normalizedUrl: {0}, queryString: {1}, fragment: {2}, urlMatched:{3}, normalizedUrlMatched:{4}, isExternal:{5}]", text, queryString, fragment, flag, flag2, flag3);
		if (forceCreate || (!flag && (!flag2 || flag3)))
		{
			NodeTypes nodeType = NodeTypes.None;
			if (node.Properties.ContainsKey("NodeType"))
			{
				nodeType = (NodeTypes)Enum.Parse(typeof(NodeTypes), (string)node.Properties["NodeType"]);
			}
			DateTime dateTime = ((!node.Properties.ContainsKey("CreatedDate")) ? node.LastModified : ((DateTime)node.Properties["CreatedDate"]));
			CommonUtilities.ConfirmNotNull(node.Parent, "node.Parent");
			try
			{
				if (node.Properties["UpdatingNode"] == null || !node.Properties["UpdatingNode"].Equals("True"))
				{
					ULS.SendTraceTag(18441348u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UpdateSPNavigationNode: navigation node URL has changed, so we're going to create a new one and delete the original one.");
					node.Properties["UpdatingNode"] = "True";
					node.Update();
					SPNavigationNodeCollection children = node.Parent.Children;
					SPNavigationNode val = CreateSPNavigationNode(name, url, nodeType, children, node);
					if (val != null)
					{
						val.Properties.Remove("UpdatingNode");
						val.Properties["Description"] = description;
						val.Properties["Target"] = target;
						val.Properties["Audience"] = audience;
						val.Properties["CreatedDate"] = dateTime;
						val.Update();
						val.Properties["LastModifiedDate"] = node.LastModified;
						List<SPNavigationNode> list = new List<SPNavigationNode>(((SPBaseCollection)node.Children).Count);
						foreach (SPNavigationNode item2 in (SPBaseCollection)node.Children)
						{
							SPNavigationNode item = item2;
							list.Add(item);
						}
						foreach (SPNavigationNode item3 in list)
						{
							item3.MoveToLast(val.Children);
						}
						node.Delete();
						val.Update();
						if (previous != null)
						{
							val.Move(children, previous);
						}
						else if (forceCreate)
						{
							val.MoveToFirst(children);
						}
					}
					else
					{
						ULS.SendTraceTag(2212504u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed to create SPNavigationNode.");
					}
					node = val;
				}
			}
			catch (COMException ex)
			{
				ULS.SendTraceTag(2914516u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "An other thread might have updated the node before this thread. Exception: {0}", ex.ToString());
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(2914517u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "We might of been chosen as a deadlock victim, we'll abort updating the nav node. Exception: {0}", ex2.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(18441349u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UpdateSPNavigationNode: navigation node URL did not change, so we're just going to update the properties.");
			if (flag3 && (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PortalSiteMapNodeNullUrlFix) || node.Url != null))
			{
				string text2 = (node.Navigation.Web.Url.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? node.Navigation.Web.Url : (node.Navigation.Web.Url + "/"));
				if (node.Url.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					node.Url = node.Url.Substring(text2.Length);
				}
				text2 = (node.Navigation.Web.ServerRelativeUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? node.Navigation.Web.ServerRelativeUrl : (node.Navigation.Web.ServerRelativeUrl + "/"));
				if (node.Url.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					node.Url = node.Url.Substring(text2.Length);
				}
			}
			ULS.SendTraceTag(18441350u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UpdateSPNavigationNode: existing properties are [title: {0}, description: {1}, target: {2}, audience:{3}, queryString:{4}, fragment:{5}]", node.Title, (string)node.Properties["Description"], (string)node.Properties["Target"], (string)node.Properties["Audience"], (string)node.Properties["UrlQueryString"], (string)node.Properties["UrlFragment"]);
			if (node.Title != name || (string)node.Properties["Description"] != description || (string)node.Properties["Target"] != target || (string)node.Properties["Audience"] != audience || (!flag3 && ((string)node.Properties["UrlQueryString"] != queryString || (string)node.Properties["UrlFragment"] != fragment)))
			{
				ULS.SendTraceTag(18441351u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UpdateSPNavigationNode: about to update properties.");
				node.Title = name;
				node.Properties["Description"] = description;
				node.Properties["Target"] = target;
				node.Properties["Audience"] = audience;
				if (!flag3)
				{
					node.Properties["UrlQueryString"] = queryString;
					node.Properties["UrlFragment"] = fragment;
				}
				else
				{
					node.Properties["UrlQueryString"] = string.Empty;
					node.Properties["UrlFragment"] = string.Empty;
				}
				if (!node.Properties.ContainsKey("CreatedDate"))
				{
					node.Properties["CreatedDate"] = node.LastModified;
				}
				node.Update();
				node.Properties["LastModifiedDate"] = node.LastModified;
				node.Update();
			}
			else if (!node.Properties.ContainsKey("CreatedDate") || !node.Properties.ContainsKey("LastModifiedDate"))
			{
				node.Properties["CreatedDate"] = node.LastModified;
				node.Properties["LastModifiedDate"] = node.LastModified;
				node.Update();
			}
		}
		return node;
	}

	internal static SPNavigationNode UpgradeDraftSPNavigationNode(SPNavigationNode draftNode, SPNavigationNode previous)
	{
		string text = draftNode.Url;
		if (draftNode.Properties.ContainsKey("UrlQueryString"))
		{
			string text2 = (string)draftNode.Properties["UrlQueryString"];
			if (!string.IsNullOrEmpty(text2))
			{
				text = text + "?" + text2;
			}
		}
		if (draftNode.Properties.ContainsKey("UrlFragment"))
		{
			string text3 = (string)draftNode.Properties["UrlFragment"];
			if (!string.IsNullOrEmpty(text3))
			{
				text = text + "#" + text3;
			}
		}
		string description = string.Empty;
		if (draftNode.Properties.ContainsKey("Description"))
		{
			description = (string)draftNode.Properties["Description"];
		}
		string target = string.Empty;
		if (draftNode.Properties.ContainsKey("Target"))
		{
			target = (string)draftNode.Properties["Target"];
		}
		string text4 = string.Empty;
		if (draftNode.Properties.ContainsKey("Audience"))
		{
			text4 = (string)draftNode.Properties["Audience"];
		}
		return UpdateSPNavigationNode(draftNode, previous, draftNode.Title, text, description, target, text4, forceCreate: true);
	}

	public static SPNavigationNode CreateSPNavigationNode(string name, string url, NodeTypes nodeType, SPNavigationNodeCollection collection)
	{
		return CreateSPNavigationNode(name, url, nodeType, collection, null);
	}

	private static SPNavigationNode CreateSPNavigationNode(string name, string url, NodeTypes nodeType, SPNavigationNodeCollection collection, SPNavigationNode oldNode)
	{
		//IL_0137: Expected O, but got Unknown
		//IL_044e: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(url, "url");
		CommonUtilities.ConfirmNotNull(collection, "collection");
		CommonUtilities.ConfirmNotNull(collection.Navigation, "collection.Navigation");
		CommonUtilities.ConfirmNotNull(collection.Navigation.Web, "collection.Navigation.Web");
		SPNavigationNode val = null;
		bool flag = string.IsNullOrEmpty(url);
		string queryString;
		string fragment;
		string text = NormalizeUrl(url, out queryString, out fragment);
		ULS.SendTraceTag(18441352u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateSPNavigationNode: [url: {0}, queryString: {1}, fragment: {2}, normalizedUrl: {3}, nodeType: {4}]", url, queryString, fragment, text, nodeType);
		if (!flag && url.IndexOf("_layouts", StringComparison.OrdinalIgnoreCase) == -1)
		{
			val = new SPNavigationNode(name, url, false);
			try
			{
				collection.AddAsLast(val);
				ULS.SendTraceTag(18441353u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Successfully added navigation node to collection.");
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(946352183u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Failed adding authored link with IsExternal = false: {0}, will try IsExternal = true", ex.Message);
				val = null;
			}
			catch (UriFormatException ex2)
			{
				ULS.SendTraceTag(946352184u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Failed adding authored link with IsExternal = false: {0}, will try IsExternal = true", ex2.Message);
				val = null;
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(946352185u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Failed adding authored link with IsExternal = false: {0}, will try IsExternal = true", ((Exception)(object)ex4).Message);
				val = null;
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(18441354u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateSPNavigationNode: This might might be a draft list item.");
			bool flag2 = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PortalSiteMapNodeNullUrlFix);
			bool flag3 = (!flag2 || !flag) && (text.StartsWith(collection.Navigation.Web.Site.Url, StringComparison.OrdinalIgnoreCase) || text.StartsWith(collection.Navigation.Web.Site.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase));
			string text2 = null;
			if (!flag && flag3)
			{
				if (text.StartsWith(collection.Navigation.Web.Site.Url, StringComparison.OrdinalIgnoreCase))
				{
					text = CommonUtilities.ConcatUrls(collection.Navigation.Web.Site.ServerRelativeUrl, url.Remove(0, collection.Navigation.Web.Site.Url.Length));
				}
				ICachedObjectFactory objectFactory = CacheManagerFactory.GetManager(collection.Navigation.Web.Site).ObjectFactory;
				ICachedObject cachedObject = objectFactory.CreateListItemFromUrl(url, collection.Navigation.Web);
				if (cachedObject != null && cachedObject.UniqueId != Guid.Empty)
				{
					text2 = CreateDocumentReferenceString(cachedObject.WebId.ToString(), cachedObject.UniqueId.ToString());
				}
			}
			bool flag4 = string.IsNullOrEmpty(text2);
			ULS.SendTraceTag(18441355u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateSPNavigationNode: [isExternal: {0}, documentReference: {1}]", flag4, text2);
			if (flag4 && (!flag2 || url != null))
			{
				string text3 = (collection.Navigation.Web.Url.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? collection.Navigation.Web.Url : (collection.Navigation.Web.Url + "/"));
				if (url.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
				{
					url = url.Substring(text3.Length);
				}
				text3 = (collection.Navigation.Web.ServerRelativeUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? collection.Navigation.Web.ServerRelativeUrl : (collection.Navigation.Web.ServerRelativeUrl + "/"));
				if (url.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
				{
					url = url.Substring(text3.Length);
				}
				if (flag2 && nodeType == NodeTypes.Heading && string.IsNullOrEmpty(url.Trim()))
				{
					url = null;
				}
			}
			val = new SPNavigationNode(name, flag4 ? url : text, true);
			try
			{
				collection.AddAsLast(val);
				ULS.SendTraceTag(18441356u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateSPNavigationNode: Successfully added navigation node as an external link to collection.");
				if (flag4)
				{
					queryString = string.Empty;
					fragment = string.Empty;
				}
				else
				{
					val.Properties["DocumentReference"] = text2;
				}
			}
			catch (SPException ex5)
			{
				SPException ex6 = ex5;
				ULS.SendTraceTag(946352225u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Failed adding authored link with IsExternal = false: {0}", ((Exception)(object)ex6).Message);
				val = null;
			}
		}
		if (val != null)
		{
			if (oldNode != null)
			{
				foreach (string key in oldNode.Properties.Keys)
				{
					if (!key.Equals("DocumentReference"))
					{
						val.Properties[key] = oldNode.Properties[key];
					}
				}
			}
			val.Properties["NodeType"] = nodeType.ToString();
			if (nodeType == NodeTypes.Heading)
			{
				val.Properties["BlankUrl"] = string.IsNullOrEmpty(url).ToString(CultureInfo.InvariantCulture);
			}
			if (!string.IsNullOrEmpty(queryString))
			{
				val.Properties["UrlQueryString"] = queryString;
			}
			if (!string.IsNullOrEmpty(fragment))
			{
				val.Properties["UrlFragment"] = fragment;
			}
			val.Update();
		}
		return val;
	}

	internal static string CreateDocumentReferenceString(string webId, string docId)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(webId, "webId");
		CommonUtilities.ConfirmNotNullOrEmptyString(docId, "docId");
		return webId + "," + docId;
	}

	internal static SPNavigationNode HandleJavaScriptNavigationNode(Guid objId, int nodeId, string name, string url, string description, NodeTypes nodeType, string target, string audience, SPNavigationNodeCollection collection, Dictionary<int, SPNavigationNode> oldDictionary)
	{
		SPNavigationNode value = null;
		if (objId != Guid.Empty && nodeId >= 0)
		{
			if (oldDictionary.TryGetValue(nodeId, out value))
			{
				oldDictionary.Remove(nodeId);
				value = value.Navigation.GetNodeById(value.Id);
				ULS.SendTraceTag(18441357u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "HandleJavaScriptNavigationNode: About to update existing navigation node with the following properties [title: {0}, url: {1}, id: {2}]", value.Title, value.Url, value.Id);
				value = UpdateSPNavigationNode(value, null, name, url, description, target, audience, forceCreate: false);
				value.MoveToLast(collection);
			}
		}
		else
		{
			ULS.SendTraceTag(18441358u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "HandleJavaScriptNavigationNode: About to create navigation node with the following properties [name: {0}, url: {1}, nodeType: {2}]", name, url, nodeType);
			value = CreateSPNavigationNode(name, url, nodeType, collection);
			value = UpdateSPNavigationNode(value, null, name, value.Url, description, target, audience, forceCreate: false);
		}
		return value;
	}
}
