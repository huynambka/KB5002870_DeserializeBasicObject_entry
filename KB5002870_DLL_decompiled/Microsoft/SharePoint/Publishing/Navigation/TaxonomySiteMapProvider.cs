using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class TaxonomySiteMapProvider : SiteMapProvider, IEditableSiteMapProvider
{
	private const string RegisterHttpContextVariableKey = "_TaxonomySiteMapProvider.RegisteredKeys";

	private ErrorSiteMapProvider errorSiteMapProvider = new ErrorSiteMapProvider();

	bool IEditableSiteMapProvider.IsEditable
	{
		get
		{
			if (errorSiteMapProvider.ShowingErrorNode)
			{
				return false;
			}
			NavigationTermSet currentNavigationTermSet = GetCurrentNavigationTermSet();
			if (currentNavigationTermSet == null)
			{
				return false;
			}
			SPWeb web = SPContext.Current.Web;
			if (web == null)
			{
				return false;
			}
			return TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(currentNavigationTermSet, web);
		}
	}

	string IEditableSiteMapProvider.EditLinksAlternateAction => null;

	int IEditableSiteMapProvider.MaximumSupportedNodeDepth => 0;

	private static bool EditableSiteMapProviderEditMode
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return false;
			}
			return current.Items["IEditableSiteMapProvider_IsRendering"] as bool? == true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Initialize(string name, NameValueCollection attributes)
	{
		base.Initialize(name, attributes);
		if (string.IsNullOrEmpty(Name))
		{
			throw new ArgumentException(Resources.GetString("TaxonomyNavNoNameForTaxonomySiteMapProvider"), "name");
		}
	}

	EditableAspMenuState IEditableSiteMapProvider.GetMenuState(string startingNodeKey, int maximumDepth, StringCollection customProperties)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(startingNodeKey, "startingNodeKey");
		NavigationTermSet currentNavigationTermSet = GetCurrentNavigationTermSet();
		if (currentNavigationTermSet == null)
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavDragMissingData"));
		}
		NavigationTermSetView view = currentNavigationTermSet.View;
		if (TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(currentNavigationTermSet, SPContext.Current.Web))
		{
			currentNavigationTermSet = currentNavigationTermSet.GetWithNewView(delegate(NavigationTermSetView navigationTermSetView)
			{
				navigationTermSetView.SetAllExclusions(enabled: false);
			});
		}
		else
		{
			if (ClientServiceOperationContext.Current == null)
			{
				throw new UnauthorizedAccessException();
			}
			currentNavigationTermSet = currentNavigationTermSet.GetWithNewView(delegate(NavigationTermSetView navigationTermSetView)
			{
				navigationTermSetView.SetAllExclusions(enabled: true);
			});
		}
		Guid startingNodeId;
		NavigationTermSetItem navigationTermSetItem = FindStartingNodeByKey(currentNavigationTermSet, startingNodeKey, out startingNodeId);
		EditableAspMenuState val = new EditableAspMenuState();
		val.Version = XmlConvert.ToString(DateTime.UtcNow, XmlDateTimeSerializationMode.Utc);
		val.StartingNodeKey = navigationTermSetItem.Id.ToString();
		val.StartingNodeTitle = navigationTermSetItem.Title.Value;
		val.SPSitePrefix = AppendSlashIfMissing(currentNavigationTermSet.View.ServerRelativeSiteUrl);
		val.SPWebPrefix = AppendSlashIfMissing(currentNavigationTermSet.View.ServerRelativeWebUrl);
		if (navigationTermSetItem is NavigationTerm { LinkType: NavigationLinkType.FriendlyUrl } navigationTerm)
		{
			string webRelativeFriendlyUrl = navigationTerm.GetWebRelativeFriendlyUrl();
			val.FriendlyUrlPrefix = AppendSlashIfMissing(SPUtility.ConcatUrls(currentNavigationTermSet.View.ServerRelativeWebUrl, webRelativeFriendlyUrl));
		}
		else
		{
			val.FriendlyUrlPrefix = val.SPWebPrefix;
		}
		if (customProperties != null)
		{
			StringEnumerator enumerator = customProperties.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (!current.StartsWith("Nav_", StringComparison.OrdinalIgnoreCase) && !current.StartsWith("_Nav_", StringComparison.OrdinalIgnoreCase) && !current.StartsWith("_Sys_Facet_", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(2487501u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TaxonomySiteMapProvider.GetMenuState(): Rejecting request because the query included an unsafe custom property name \"{0}\"", current);
						throw new UnauthorizedAccessException();
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		using (TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession))
		{
			BuildEditableMenuNodeList(val.Nodes, navigationTermSetItem, view, taxonomySession, maximumDepth, customProperties);
			return val;
		}
	}

	private static string AppendSlashIfMissing(string url)
	{
		if (url.Length == 0)
		{
			return url;
		}
		if (!url.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return url + "/";
		}
		return url;
	}

	private static NavigationTermSetItem FindStartingNodeByKey(NavigationTermSet termSet, string startingNodeKey, out Guid startingNodeId)
	{
		Guid parsedId = Guid.Parse(startingNodeKey);
		startingNodeId = parsedId;
		NavigationTermSetItem navigationTermSetItem = NavigationHelpers.EnumerateTreeDepthFirst(termSet, (NavigationTermSetItem x) => x.Terms).FirstOrDefault((NavigationTermSetItem t) => t.Id == parsedId);
		if (navigationTermSetItem == null)
		{
			throw new KeyNotFoundException(Resources.GetFormattedString("TaxonomyNavDragMissingStartingNode", startingNodeKey));
		}
		return navigationTermSetItem;
	}

	private void BuildEditableMenuNodeList(IList<EditableAspMenuNode> list, NavigationTermSetItem parentTermOrTermSet, NavigationTermSetView normalView, TaxonomySession taxonomySession, int maximumDepth, StringCollection customProperties)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (maximumDepth <= 0)
		{
			return;
		}
		foreach (NavigationTerm term in parentTermOrTermSet.Terms)
		{
			EditableAspMenuNode val = new EditableAspMenuNode();
			val.NodeType = (EditableAspMenuNodeType)(term.LinkType == NavigationLinkType.FriendlyUrl);
			val.Key = term.Id.ToString();
			val.Title = term.Title.Value;
			if (term.LinkType != NavigationLinkType.FriendlyUrl)
			{
				val.NodeType = (EditableAspMenuNodeType)0;
				val.SimpleUrl = term.SimpleLinkUrl;
				val.AllowHide = false;
			}
			else
			{
				val.NodeType = (EditableAspMenuNodeType)1;
				val.AllowHide = true;
			}
			val.FriendlyUrlSegment = term.FriendlyUrlSegment.Value;
			val.IsHidden = term.GetProviderExcluded(Name);
			NavigationTermSetView copy = term.View.GetCopy();
			copy.SetAllExclusions(enabled: true);
			copy.ExcludeTermsByProvider = false;
			val.IsTrimmed = !copy.IsVisibleInView(term);
			if (customProperties != null)
			{
				Term readerElevatedNavigationTermIfAuthorized = TaxonomyNavigation.GetReaderElevatedNavigationTermIfAuthorized(term, taxonomySession);
				if (readerElevatedNavigationTermIfAuthorized != null)
				{
					StringEnumerator enumerator2 = customProperties.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							string current2 = enumerator2.Current;
							if (val.CustomProperties == null)
							{
								val.CustomProperties = new Dictionary<string, string>(customProperties.Count);
							}
							if (readerElevatedNavigationTermIfAuthorized.LocalCustomProperties.TryGetValue(current2, out var value))
							{
								val.CustomProperties.Add(current2, value);
							}
							else if (readerElevatedNavigationTermIfAuthorized.CustomProperties.TryGetValue(current2, out value))
							{
								val.CustomProperties.Add(current2, value);
							}
						}
					}
					finally
					{
						if (enumerator2 is IDisposable disposable)
						{
							disposable.Dispose();
						}
					}
				}
			}
			if (term.LinkType == NavigationLinkType.FriendlyUrl)
			{
				val.DisallowDelete = true;
			}
			BuildEditableMenuNodeList(val.Nodes, term, normalView, taxonomySession, checked(maximumDepth - 1), customProperties);
			list.Add(val);
		}
	}

	void IEditableSiteMapProvider.SaveUpdatedMenuState(EditableAspMenuState newState)
	{
		ULS.SendTraceTag(3539595u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Saving updated taxonomy navigation menu.");
		TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(SPContext.Current.Web);
		using (TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession))
		{
			NavigationTermSet asEditable = GetCurrentNavigationTermSet().GetAsEditable(taxonomySession);
			TermStore taxonomyTermStore = asEditable.GetTaxonomyTermStore();
			taxonomyTermStore.WorkingLanguage = TaxonomyNavigation.GetNavigationLcidForWeb(SPContext.Current.Web);
			Guid startingNodeId;
			NavigationTermSetItem navigationTermSetItem = FindStartingNodeByKey(asEditable, newState.StartingNodeKey, out startingNodeId);
			Dictionary<string, NavigationTerm> dictionary = new Dictionary<string, NavigationTerm>();
			FindTermsForEditableNodes(dictionary, newState.Nodes, asEditable);
			NavigationTermSetItem parentTermOrTermSet;
			if (navigationTermSetItem.LinkType != NavigationLinkType.Root)
			{
				NavigationTerm term = asEditable.GetTerm(startingNodeId);
				if (term == null)
				{
					throw new KeyNotFoundException(Resources.GetFormattedString("TaxonomyNavDragMissingStartingNode", term.ToString()));
				}
				dictionary.Add(startingNodeId.ToString(), term);
				parentTermOrTermSet = term;
			}
			else
			{
				parentTermOrTermSet = asEditable;
			}
			bool flag = false;
			flag |= ResyncTreePass1(dictionary, newState.Nodes, parentTermOrTermSet);
			if (flag | ResyncTreePass2(dictionary, newState.Nodes, parentTermOrTermSet))
			{
				taxonomyTermStore.CommitAll();
				TaxonomyNavigation.FlushTermSetFromCache(SPContext.Current.Web, asEditable);
				FlushHttpContextVariables();
			}
		}
	}

	private static void FindTermsForEditableNodes(Dictionary<string, NavigationTerm> termByEditableId, List<EditableAspMenuNode> nodes, NavigationTermSet termSet)
	{
		foreach (EditableAspMenuNode node in nodes)
		{
			if (Guid.TryParse(node.Key, out var result))
			{
				NavigationTerm term = termSet.GetTerm(result);
				termByEditableId.Add(node.Key, term);
				FindTermsForEditableNodes(termByEditableId, node.Nodes, termSet);
			}
		}
	}

	private static bool ResyncTreePass1(Dictionary<string, NavigationTerm> termByEditableId, List<EditableAspMenuNode> nodes, NavigationTermSetItem parentTermOrTermSet)
	{
		bool flag = false;
		foreach (EditableAspMenuNode node in nodes)
		{
			NavigationTerm value;
			if (string.IsNullOrEmpty(node.Key))
			{
				if (node.IsDeleted)
				{
					continue;
				}
				value = parentTermOrTermSet.CreateTerm(node.Title, NavigationLinkType.SimpleLink);
				node.Key = value.Id.ToString();
				termByEditableId.Add(node.Key, value);
				flag = true;
			}
			else if (!termByEditableId.TryGetValue(node.Key, out value))
			{
				ULS.SendTraceTag(1406686u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "TaxonomySiteMapProvider: While saving IEditableSiteMapProvider state, unable to find a Term for key=\"{0}\"", node.Key ?? "(null)");
				throw new KeyNotFoundException(Resources.GetFormattedString("TaxonomyNavDragKeyNotFound", node.Title ?? string.Empty, node.Key ?? "(null)"));
			}
			if (parentTermOrTermSet is NavigationTermSet)
			{
				if (value.Parent != null)
				{
					value.Move(parentTermOrTermSet);
					flag = true;
				}
			}
			else if (value.Parent == null || value.Parent.Id != parentTermOrTermSet.Id)
			{
				value.Move(parentTermOrTermSet);
				flag = true;
			}
			flag |= ResyncTreePass1(termByEditableId, node.Nodes, value);
		}
		return flag;
	}

	private bool ResyncTreePass2(Dictionary<string, NavigationTerm> termByEditableId, List<EditableAspMenuNode> nodes, NavigationTermSetItem parentTermOrTermSet)
	{
		bool flag = false;
		string text = string.Empty;
		foreach (EditableAspMenuNode node in nodes)
		{
			if (!termByEditableId.TryGetValue(node.Key, out var value))
			{
				continue;
			}
			if (node.IsDeleted)
			{
				value.Delete();
				flag = true;
				continue;
			}
			if (text.Length != 0)
			{
				text += ":";
			}
			text += value.Id.ToString();
			string text2 = node.Title.Trim();
			if (value.Title.Value != node.Title && value.Title.Value != text2)
			{
				value.Title.Value = text2;
				flag = true;
			}
			if (value.LinkType == NavigationLinkType.SimpleLink && node.SimpleUrl != value.SimpleLinkUrl)
			{
				value.SimpleLinkUrl = node.SimpleUrl;
				flag = true;
			}
			if (node.AllowHide)
			{
				value.SetProviderExcluded(Name, node.IsHidden);
				flag = true;
			}
			flag |= ResyncTreePass2(termByEditableId, node.Nodes, value);
		}
		if (nodes.Count <= 1)
		{
			text = string.Empty;
		}
		TermSetItem taxonomyTermSetItem = parentTermOrTermSet.GetTaxonomyTermSetItem();
		if (!StringComparer.OrdinalIgnoreCase.Equals(text, taxonomyTermSetItem.CustomSortOrder ?? string.Empty))
		{
			taxonomyTermSetItem.CustomSortOrder = text;
			flag = true;
		}
		return flag;
	}

	private NavigationTermSet GetCurrentNavigationTermSet()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return null;
		}
		SPContext current2 = SPContext.Current;
		if (current2 == null)
		{
			return null;
		}
		SPWeb web = current2.Web;
		if (web == null)
		{
			return null;
		}
		string text = null;
		if (!string.IsNullOrEmpty(Name))
		{
			text = "__TaxonomySiteMapProvider.CurrentTermSet." + web.ID.ToString() + "." + Name;
		}
		NavigationTermSet navigationTermSet = null;
		if (text != null)
		{
			navigationTermSet = current.Items[text] as NavigationTermSet;
		}
		if (navigationTermSet == null)
		{
			try
			{
				navigationTermSet = TaxonomyNavigation.GetTermSetForWeb(new CachedAreaLookupBase(web), Name, includeInheritedSettings: true, errorsAsExceptions: true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(98448u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "TaxonomySiteMapProvider: Error loading navigation term set:" + ex.ToString());
				errorSiteMapProvider.ShowErrorNodeForThisRequest(Resources.GetFormattedString("TaxonomyNavMenuErrorPrefix", ex.Message));
				return null;
			}
			if (text != null)
			{
				current.Items[text] = navigationTermSet;
				RegisterHttpContextVariable(text);
			}
		}
		if (navigationTermSet != null)
		{
			bool allExclusionsEnabled = !EditableSiteMapProviderEditMode;
			navigationTermSet = navigationTermSet.GetWithNewView(delegate(NavigationTermSetView view)
			{
				view.SetAllExclusions(allExclusionsEnabled);
			});
		}
		return navigationTermSet;
	}

	private static void RegisterHttpContextVariable(string key)
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException(Resources.GetString("CacheManagerHttpContextIsNull"));
		}
		ULS.SendTraceTag(2213724u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomySiteMapProvider.RegisterHttpContextVariable({0})", key);
		List<string> list = current.Items["_TaxonomySiteMapProvider.RegisteredKeys"] as List<string>;
		if (list == null)
		{
			list = new List<string>(16);
			current.Items["_TaxonomySiteMapProvider.RegisteredKeys"] = list;
		}
		if (!list.Contains(key))
		{
			list.Add(key);
		}
	}

	private static void FlushHttpContextVariables()
	{
		HttpContext current = HttpContext.Current;
		if (current == null || !(current.Items["_TaxonomySiteMapProvider.RegisteredKeys"] is List<string> list))
		{
			return;
		}
		ULS.SendTraceTag(2213725u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "TaxonomySiteMapProvider.FlushHttpContextVariables() is flushing {0} variables", list.Count);
		foreach (string item in list)
		{
			current.Items.Remove(item);
		}
		list.Clear();
	}

	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return null;
		}
		SPWeb web = current.Web;
		if (web == null)
		{
			return null;
		}
		NavigationTermSet currentNavigationTermSet = GetCurrentNavigationTermSet();
		if (currentNavigationTermSet == null)
		{
			return null;
		}
		SiteMapNode shownErrorNode = errorSiteMapProvider.GetShownErrorNode();
		if (shownErrorNode != null)
		{
			return shownErrorNode;
		}
		return FindSiteMapNode(rawUrl, currentNavigationTermSet, web);
	}

	private SiteMapNode FindSiteMapNode(string rawUrl, NavigationTermSet currentTermSet, SPWeb currentWeb)
	{
		CommonUtilities.ConfirmNotNull(currentTermSet, "currentTermSet");
		NavigationTerm navigationTerm = null;
		try
		{
			if (currentTermSet != null)
			{
				NavigationTermSet withNewView = currentTermSet.GetWithNewView(delegate(NavigationTermSetView v)
				{
					v.SetAllExclusions(enabled: false);
				});
				navigationTerm = FindSiteMapTerm(rawUrl, currentWeb, withNewView);
				if (navigationTerm != null)
				{
					navigationTerm = currentTermSet.View.GetNearestTermVisibleInView(navigationTerm);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(98453u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "TaxonomySiteMapProvider: Unhandled exception in FindSiteMapNode(): " + ex.ToString());
		}
		if (navigationTerm != null)
		{
			return GetSiteMapNode(navigationTerm);
		}
		return RootNode;
	}

	private static NavigationTerm FindSiteMapTerm(string rawUrl, SPWeb currentWeb, NavigationTermSet untrimmedTermSet)
	{
		if (!HttpUrlBuilder.TryCreate(rawUrl, out var builder))
		{
			ULS.SendTraceTag(824918u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "TaxonomySiteMapProvider: Unrecognized URL syntax: \"" + rawUrl + "\"");
			return null;
		}
		if (builder.Relativity != HttpUrlRelativity.ServerRelative)
		{
			ULS.SendTraceTag(824919u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "TaxonomySiteMapProvider: Unsupported relative URL syntax: \"" + rawUrl + "\"");
			return null;
		}
		builder.RemoveExtraSlashes();
		checked
		{
			if (NavigationHelpers.TryParseUrlUntilWeb(builder, currentWeb.Site, out var cachedArea, out var segmentIndexAfterWeb) && cachedArea.WebId == untrimmedTermSet.View.WebId)
			{
				int segmentIndexAfterNavNode;
				NavigationTerm navigationTerm = NavigationHelpers.TryParseUrlUntilNavigationTerm(builder, segmentIndexAfterWeb, untrimmedTermSet, out segmentIndexAfterNavNode);
				if (navigationTerm != null && (builder.Path.Segments.Count - segmentIndexAfterNavNode == 0 || !string.IsNullOrEmpty(navigationTerm.CatalogTargetUrl.Value)))
				{
					return navigationTerm;
				}
			}
			Dictionary<string, NavigationTerm> dictionary = new Dictionary<string, NavigationTerm>(StringComparer.OrdinalIgnoreCase);
			foreach (NavigationTerm item in untrimmedTermSet.EnumerateAllTerms())
			{
				if (item.LinkType == NavigationLinkType.SimpleLink && !string.IsNullOrEmpty(item.SimpleLinkUrl))
				{
					string resolvedDisplayUrl = item.GetResolvedDisplayUrl();
					if (resolvedDisplayUrl != null && HttpUrlBuilder.TryCreate(resolvedDisplayUrl, out var builder2) && StringComparer.OrdinalIgnoreCase.Equals(builder.Path.AsString, builder2.Path.AsString) && StringComparer.OrdinalIgnoreCase.Equals(builder2.Host, currentWeb.Site.HostName))
					{
						return item;
					}
				}
				string associatedFolderUrl = item.AssociatedFolderUrl;
				if (!string.IsNullOrEmpty(associatedFolderUrl))
				{
					HttpUrlBuilder resolvedAssociatedFolderUrlBuilder = item.GetResolvedAssociatedFolderUrlBuilder();
					string asString = resolvedAssociatedFolderUrlBuilder.Path.AsString;
					if (!dictionary.ContainsKey(asString))
					{
						dictionary.Add(asString, item);
					}
				}
			}
			if (dictionary.Count > 0)
			{
				while (builder.Path.Segments.Count > 0)
				{
					if (dictionary.TryGetValue(builder.Path.ToString(), out var value))
					{
						return value;
					}
					builder.Path.Segments.RemoveAt(builder.Path.Segments.Count - 1);
				}
			}
			return null;
		}
	}

	public override SiteMapNode FindSiteMapNode(HttpContext context)
	{
		if (context == null)
		{
			return null;
		}
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return null;
		}
		SPWeb web = current.Web;
		if (web == null)
		{
			return null;
		}
		string rawUrl = context.Request.RawUrl;
		NavigationTermSet currentNavigationTermSet = GetCurrentNavigationTermSet();
		if (currentNavigationTermSet == null)
		{
			return null;
		}
		string text = string.Empty;
		if (web.CurrentUser != null && ((SPPrincipal)web.CurrentUser).LoginName != null)
		{
			text = ((SPPrincipal)web.CurrentUser).LoginName;
		}
		string key = string.Join("|", "__TaxonomySiteMapProvider.FindSiteMapNode", Name ?? "", text, rawUrl);
		if (context.Items.Contains(key))
		{
			return context.Items[key] as SiteMapNode;
		}
		SiteMapNode siteMapNode = FindSiteMapNode(rawUrl, currentNavigationTermSet, web);
		context.Items[key] = siteMapNode;
		RegisterHttpContextVariable(key);
		return siteMapNode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNodeFromKey(string key)
	{
		foreach (SiteMapNode item in NavigationHelpers.EnumerateTreeDepthFirst(RootNode, (SiteMapNode n) => n.ChildNodes.Cast<SiteMapNode>()))
		{
			if (item.Key == key)
			{
				return item;
			}
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode siteMapNode)
	{
		TaxonomySiteMapNode taxonomySiteMapNode = (TaxonomySiteMapNode)siteMapNode;
		return new LazySiteMapNodeCollection(delegate
		{
			NavigationTermSetItem navigationTermSetItem = taxonomySiteMapNode.NavigationTermSetItem;
			IList<NavigationTerm> terms = navigationTermSetItem.Terms;
			SiteMapNode[] array = new SiteMapNode[terms.Count];
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				array[i] = GetSiteMapNode(terms[i]);
			}
			return array;
		});
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNode(SiteMapNode siteMapNode)
	{
		TaxonomySiteMapNode taxonomySiteMapNode = (TaxonomySiteMapNode)siteMapNode;
		NavigationTerm navigationTerm = taxonomySiteMapNode.NavigationTerm;
		if (navigationTerm == null)
		{
			return null;
		}
		NavigationTermSetItem termOrTermSet = ((navigationTerm.Parent != null) ? ((NavigationTermSetItem)navigationTerm.Parent) : ((NavigationTermSetItem)navigationTerm.TermSet));
		return GetSiteMapNode(termOrTermSet);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override SiteMapNode GetRootNodeCore()
	{
		SiteMapNode shownErrorNode = errorSiteMapProvider.GetShownErrorNode();
		if (shownErrorNode != null)
		{
			return shownErrorNode;
		}
		NavigationTermSet currentNavigationTermSet = GetCurrentNavigationTermSet();
		shownErrorNode = errorSiteMapProvider.GetShownErrorNode();
		if (shownErrorNode != null)
		{
			return shownErrorNode;
		}
		if (currentNavigationTermSet == null)
		{
			return null;
		}
		return GetSiteMapNode(currentNavigationTermSet);
	}

	private SiteMapNode GetSiteMapNode(NavigationTermSetItem termOrTermSet)
	{
		if (termOrTermSet == null)
		{
			return null;
		}
		return new TaxonomySiteMapNode(this, termOrTermSet);
	}
}
