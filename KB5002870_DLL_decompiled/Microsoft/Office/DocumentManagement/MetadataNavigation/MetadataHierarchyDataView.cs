using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MetadataHierarchyDataView : HierarchicalDataSourceView, IDisposable
{
	internal enum PathSection
	{
		NodeType = 1,
		WebId,
		ListId,
		FieldId,
		MetaDataNodeId,
		SettingsNodeId
	}

	private string viewDataPathName = string.Empty;

	private MetadataHierarchyDataSource dataSource;

	private string nodeType = string.Empty;

	private Guid webId = Guid.Empty;

	private Guid listId = Guid.Empty;

	private Guid fieldId = Guid.Empty;

	private Guid settingsNodeId;

	private object metaDataNodeId;

	private HierarchicalDataSourceView underlyingHierarchyDataView;

	private bool viewPathVarsInitialized;

	internal bool CanUseMetaDataNav
	{
		get
		{
			if (!MetadataNavigationContext.Current.CanUseMetaDataNavOnCurrentListView)
			{
				return listId != MetadataNavigationContext.Current.ListId;
			}
			return true;
		}
	}

	internal MetadataHierarchyDataView(string name, MetadataHierarchyDataSource ds, HierarchicalDataSourceView underlyingDataView)
	{
		viewDataPathName = name;
		dataSource = ds;
		underlyingHierarchyDataView = underlyingDataView;
	}

	internal static bool IsMetadataVirtualViewPath(string viewName)
	{
		string[] array = new string[4] { "ChoiceNode", "FieldNameNode", "FoldersLabelNode", "TaxTermNode" };
		string[] array2 = array;
		foreach (string stringToFind in array2)
		{
			if (ViewPathContains(viewName, stringToFind))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsListViewPath(string viewName)
	{
		return ViewPathContains(viewName, "List");
	}

	internal static bool IsFolderLabelViewPath(string viewName)
	{
		return ViewPathContains(viewName, "FoldersLabelNode");
	}

	internal static bool IsFieldLabelViewPath(string viewName)
	{
		return ViewPathContains(viewName, "FieldNameNode");
	}

	internal static bool IsChoiceValueViewPath(string viewName)
	{
		return ViewPathContains(viewName, "ChoiceNode");
	}

	internal static bool ViewPathContains(string viewName, string stringToFind)
	{
		if (!string.IsNullOrEmpty(viewName))
		{
			return viewName.Contains(stringToFind);
		}
		return false;
	}

	internal static void ExtractFieldsFromPath(string viewName, out string nodeTypeOut, out Guid webIdOut, out Guid listIdOut, out Guid fieldIdOut)
	{
		ExtractFieldsFromPath(viewName, out nodeTypeOut, out webIdOut, out listIdOut, out fieldIdOut, out var _, out var _);
	}

	internal static void ExtractFieldsFromPath(string viewName, out string nodeTypeOut, out Guid webIdOut, out Guid listIdOut, out Guid fieldIdOut, out Guid settingsNodeIdOut, out object metaDataNodeIdOut)
	{
		nodeTypeOut = null;
		webIdOut = Guid.Empty;
		listIdOut = Guid.Empty;
		fieldIdOut = Guid.Empty;
		metaDataNodeIdOut = null;
		settingsNodeIdOut = Guid.Empty;
		if (!string.IsNullOrEmpty(viewName))
		{
			string[] inputArray = viewName.Split(":".ToCharArray());
			nodeTypeOut = TryGetStringFromArray(inputArray, PathSection.NodeType);
			webIdOut = TryGetGuidFromArray(inputArray, PathSection.WebId);
			listIdOut = TryGetGuidFromArray(inputArray, PathSection.ListId);
			fieldIdOut = TryGetGuidFromArray(inputArray, PathSection.FieldId);
			switch (nodeTypeOut)
			{
			case "ChoiceNode":
				metaDataNodeIdOut = TryGetStringFromArray(inputArray, PathSection.MetaDataNodeId);
				break;
			case "ContentTypeNode":
				metaDataNodeIdOut = TryGetStringFromArray(inputArray, PathSection.MetaDataNodeId);
				break;
			case "TaxTermNode":
				metaDataNodeIdOut = TryGetGuidFromArray(inputArray, PathSection.MetaDataNodeId);
				settingsNodeIdOut = TryGetGuidFromArray(inputArray, PathSection.SettingsNodeId);
				break;
			case "FoldersLabelNode":
				metaDataNodeIdOut = TryGetStringFromArray(inputArray, PathSection.MetaDataNodeId);
				break;
			case "FolderNode":
				settingsNodeIdOut = TryGetGuidFromArray(inputArray, PathSection.MetaDataNodeId);
				metaDataNodeIdOut = TryGetStringFromArray(inputArray, PathSection.WebId);
				webIdOut = TryGetGuidFromArray(inputArray, PathSection.ListId);
				listIdOut = TryGetGuidFromArray(inputArray, PathSection.FieldId);
				fieldIdOut = MetadataNavigationItem.SpecialFieldIdFolder;
				break;
			case "ListNode":
				fieldIdOut = Guid.Empty;
				metaDataNodeIdOut = null;
				break;
			default:
				metaDataNodeIdOut = null;
				break;
			}
		}
	}

	private static string TryGetStringFromArray(string[] inputArray, PathSection sectionId)
	{
		if (inputArray.Length <= (int)sectionId)
		{
			return string.Empty;
		}
		return inputArray[(int)sectionId];
	}

	private static Guid TryGetGuidFromArray(string[] inputArray, PathSection sectionId)
	{
		Guid result = Guid.Empty;
		if (inputArray.Length > (int)sectionId && !string.IsNullOrEmpty(inputArray[(int)sectionId]))
		{
			try
			{
				result = new Guid(inputArray[(int)sectionId]);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(1952608358u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Unexpected format for MetadataHierarchyDataView data view path.  Expected Guid: {0}", inputArray[(int)sectionId]);
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override IHierarchicalEnumerable Select()
	{
		return GetHierarchyNodesForView();
	}

	private bool IsSearchCrawlerRequest()
	{
		if (HttpContext.Current != null)
		{
			return SPUtility.IsSearchRequest(HttpContext.Current.Request);
		}
		return false;
	}

	internal MetadataHierarchyDataView GetHierarchicalView(string dataViewPath)
	{
		if (dataSource == null)
		{
			return null;
		}
		return dataSource.GetHierarchicalView(dataViewPath) as MetadataHierarchyDataView;
	}

	private MetadataHierarchyNodes GetHierarchyNodesForView()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		MetadataHierarchyNodes metadataHierarchyNodes = new MetadataHierarchyNodes();
		if (!IsSearchCrawlerRequest())
		{
			EnsureViewPathVarsInitialized();
			SPMonitoredScope val = new SPMonitoredScope("SPTreeView: " + (string.IsNullOrEmpty(nodeType) ? "{Root of tree}" : nodeType), 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				new StaticScopeValue("MetadataHierarchyNode ID", string.IsNullOrEmpty(viewDataPathName) ? "{Root child nodes}" : viewDataPathName, "Identifier used by MetaDataHierarchyDataSource to retrieve child nodes"),
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
			});
			try
			{
				string text = nodeType ?? string.Empty;
				bool flag = false;
				switch (text)
				{
				case "ListNode":
					metadataHierarchyNodes = GetListFieldLabelNodes();
					flag = true;
					break;
				case "FieldNameNode":
					metadataHierarchyNodes = GetFieldLabelRootChildNodes();
					flag = true;
					break;
				case "FoldersLabelNode":
					metadataHierarchyNodes = GetListRootFolderChildNodes();
					flag = true;
					break;
				case "TaxTermNode":
					metadataHierarchyNodes = GetTaxChildNodes();
					flag = true;
					break;
				case "WebTopNode":
					metadataHierarchyNodes = GetReorderedWebChildNodes();
					break;
				case "WebNode":
					metadataHierarchyNodes = GetReorderedWebChildNodes();
					break;
				case "":
					metadataHierarchyNodes = GetReorderedWebChildNodes();
					break;
				default:
					metadataHierarchyNodes = GetUnderlyingViewData();
					break;
				case "ChoiceNode":
				case "ContentTypeNode":
					break;
				}
				MetadataHierarchyNode metadataHierarchyNode = null;
				if (flag && metadataHierarchyNodes.Count > 0)
				{
					metadataHierarchyNode = GetParentListNode();
				}
				foreach (MetadataHierarchyNode item in metadataHierarchyNodes)
				{
					if (metadataHierarchyNode != null)
					{
						item.CopyListNodeData(metadataHierarchyNode);
					}
				}
				if (metadataHierarchyNodes != null && metadataHierarchyNodes.Count > 100)
				{
					ULS.SendTraceTag(1731357551u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Potentially excessive number of children ({0}) in the site hierarchy tree at node of type {1}, at Web ID {2}, List ID {3}, with Field ID {4} and Metadata node ID {5}.", metadataHierarchyNodes.Count.ToString(CultureInfo.InvariantCulture), nodeType, webId, listId, fieldId, metaDataNodeId);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return metadataHierarchyNodes;
	}

	private MetadataHierarchyNode GetParentListNode()
	{
		string dataViewPath = "30:WebTopNode:" + webId;
		MetadataHierarchyDataView hierarchicalView = GetHierarchicalView(dataViewPath);
		if (hierarchicalView != null)
		{
			MetadataHierarchyNodes metadataHierarchyNodes = hierarchicalView.Select() as MetadataHierarchyNodes;
			foreach (MetadataHierarchyNode item in metadataHierarchyNodes)
			{
				if (item.ListId == listId)
				{
					return item;
				}
			}
		}
		return null;
	}

	private void EnsureViewPathVarsInitialized()
	{
		if (!viewPathVarsInitialized)
		{
			ExtractFieldsFromPath(viewDataPathName, out nodeType, out webId, out listId, out fieldId, out settingsNodeId, out metaDataNodeId);
			viewPathVarsInitialized = true;
		}
	}

	private MetadataHierarchyNodes GetListRootFolderChildNodes()
	{
		EnsureViewPathVarsInitialized();
		MetadataHierarchyNodes result = new MetadataHierarchyNodes();
		string text = MetadataHierarchyNodeFieldLabel.DecodeDataPath(metaDataNodeId as string);
		if (!string.IsNullOrEmpty(text))
		{
			MetadataHierarchyDataView hierarchicalView = GetHierarchicalView(text);
			if (hierarchicalView != null)
			{
				result = hierarchicalView.GetUnderlyingViewData();
			}
		}
		return result;
	}

	private MetadataHierarchyNodes GetReorderedWebChildNodes()
	{
		MetadataHierarchyNodes underlyingViewData = GetUnderlyingViewData();
		List<MetadataHierarchyNode> list = new List<MetadataHierarchyNode>(underlyingViewData);
		list.Sort();
		MetadataHierarchyNodes metadataHierarchyNodes = new MetadataHierarchyNodes();
		bool isSingleListMode = MetadataNavigationContext.Current.IsSingleListMode;
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (MetadataHierarchyNode item in list)
		{
			if (isSingleListMode && (!isSingleListMode || !(item.ListId == MetadataNavigationContext.Current.ListId)))
			{
				continue;
			}
			if (item.IsWebType)
			{
				MetadataNavigationContext.Current.AddCachedWebServerRelativeUrl(item.WebId, item.ServerRelativeUrl);
			}
			try
			{
				if (hashSet.Contains(item.WebId))
				{
					continue;
				}
				MetadataNavigationContext.Current.GetCachedWebServerRelativeUrl(item.WebId);
				goto IL_00b9;
			}
			catch (UnauthorizedAccessException)
			{
				hashSet.Add(item.WebId);
			}
			continue;
			IL_00b9:
			metadataHierarchyNodes.Add(item);
		}
		return metadataHierarchyNodes;
	}

	private MetadataHierarchyNodes GetUnderlyingViewData()
	{
		if (underlyingHierarchyDataView != null)
		{
			return MetadataHierarchyNodes.WrapHierarchyNodes(viewDataPathName, underlyingHierarchyDataView.Select());
		}
		return new MetadataHierarchyNodes();
	}

	private MetadataHierarchyNodes GetListFieldLabelNodes()
	{
		EnsureViewPathVarsInitialized();
		MetadataHierarchyNodes metadataHierarchyNodes = new MetadataHierarchyNodes();
		SPWeb webForView = GetWebForView();
		MetadataNavigationSettings metadataNavigationSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(webForView, listId);
		if (metadataNavigationSettings.IsEnabled && CanUseMetaDataNav && !MetadataNavigationContext.Current.IsConfigPageFoldersOnly)
		{
			foreach (MetadataNavigationHierarchy configuredHierarchy in metadataNavigationSettings.ConfiguredHierarchies)
			{
				bool flag = true;
				if (configuredHierarchy.IsFolderHierarchy)
				{
					flag = !MetadataNavigationContext.Current.HideFoldersNode && GetUnderlyingViewData().Count > 0;
				}
				if (flag)
				{
					MetadataHierarchyNodeFieldLabel item = new MetadataHierarchyNodeFieldLabel(configuredHierarchy, webForView.ID, listId, viewDataPathName);
					metadataHierarchyNodes.Add(item);
				}
			}
		}
		else
		{
			metadataHierarchyNodes = GetUnderlyingViewData();
		}
		return metadataHierarchyNodes;
	}

	private SPWeb GetWebForView()
	{
		SPWeb val = SPContext.Current.Web;
		if (webId != val.ID)
		{
			val = SPContext.Current.Site.OpenWeb(webId);
		}
		return val;
	}

	private MetadataHierarchyNodes GetFieldLabelRootChildNodes()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		EnsureViewPathVarsInitialized();
		MetadataHierarchyNodes result = new MetadataHierarchyNodes();
		SPWeb webForView = GetWebForView();
		MetadataNavigationSettings metadataNavigationSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(webForView, listId);
		if (metadataNavigationSettings != null)
		{
			MetadataNavigationHierarchy metadataNavigationHierarchy = metadataNavigationSettings.FindConfiguredHierarchy(fieldId);
			if (metadataNavigationHierarchy != null)
			{
				if (metadataNavigationHierarchy.IsContentTypeField)
				{
					result = GenerateContentTypeNodes(webForView, metadataNavigationHierarchy);
				}
				else if (metadataNavigationHierarchy.IsFolderHierarchy)
				{
					result = GetListRootFolderChildNodes();
				}
				else if (metadataNavigationHierarchy.IsTaxonomyField)
				{
					result = GenerateTaxonomyNodes(metadataNavigationHierarchy);
				}
				else
				{
					SPField val = metadataNavigationHierarchy.TryGetFieldObject(webForView, listId);
					if (val != null && (int)val.Type == 6)
					{
						result = GenerateChoiceFieldNodes((SPFieldChoice)(object)((val is SPFieldChoice) ? val : null), metadataNavigationHierarchy);
					}
				}
			}
		}
		return result;
	}

	private MetadataHierarchyNodes GetTaxChildNodes()
	{
		EnsureViewPathVarsInitialized();
		Guid termId = (Guid)metaDataNodeId;
		MetadataHierarchyNodes metadataHierarchyNodes = new MetadataHierarchyNodes();
		SPWeb webForView = GetWebForView();
		MetadataNavigationSettings metadataNavigationSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(webForView, listId);
		if (metadataNavigationSettings != null)
		{
			MetadataNavigationHierarchy metadataNavigationHierarchy = metadataNavigationSettings.FindConfiguredHierarchy(fieldId);
			if (metadataNavigationHierarchy != null && metadataNavigationHierarchy.IsTaxonomyField && metadataNavigationHierarchy.TryGetFieldObject(webForView, listId) is TaxonomyField taxonomyField)
			{
				try
				{
					TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
					if (taxonomySession != null && taxonomySession.TermStores.Count > 0)
					{
						TermStore termStore = taxonomySession.TermStores[taxonomyField.SspId];
						TermSet termSet = termStore.GetTermSet(taxonomyField.TermSetId);
						Term term = termSet.GetTerm(termId);
						bool hasMoreItemsBefore;
						bool hasMoreItemsAfter;
						TermCollection terms = term.GetTerms(Guid.Empty, int.MaxValue, includingCurrentNode: true, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
						foreach (Term item2 in terms)
						{
							MetadataHierarchyNodeTaxonomy item = new MetadataHierarchyNodeTaxonomy(webId, taxonomyField.SspId, item2, listId, fieldId, metadataNavigationHierarchy, settingsNodeId);
							metadataHierarchyNodes.Add(item);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1667708004u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "MetadataHierarchyDataView.GetTaxChildNodes for field {0} list {1} (web {2}): throws exception: {3}. Stacktrace: {4}.", fieldId, listId, webId, ex.Message, ex.StackTrace);
				}
			}
		}
		return metadataHierarchyNodes;
	}

	private MetadataHierarchyNodes GenerateChoiceFieldNodes(SPFieldChoice choiceField, MetadataNavigationHierarchy hierarchy)
	{
		MetadataHierarchyNodes metadataHierarchyNodes = new MetadataHierarchyNodes();
		StringEnumerator enumerator = ((SPFieldMultiChoice)choiceField).Choices.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				MetadataHierarchyNodeChoiceValue metadataHierarchyNodeChoiceValue = new MetadataHierarchyNodeChoiceValue(webId, listId, hierarchy, current);
				if (!metadataHierarchyNodes.Contains(metadataHierarchyNodeChoiceValue.Path))
				{
					metadataHierarchyNodes.Add(metadataHierarchyNodeChoiceValue);
				}
			}
			return metadataHierarchyNodes;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private MetadataHierarchyNodes GenerateContentTypeNodes(SPWeb web, MetadataNavigationHierarchy hierarchy)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		MetadataHierarchyNodes metadataHierarchyNodes = new MetadataHierarchyNodes();
		SPList val = null;
		if (CommonUtilities.TryGetListByID(web, listId, false, ref val))
		{
			foreach (SPContentType item2 in (SPBaseCollection)val.ContentTypes)
			{
				SPContentType val2 = item2;
				MetadataHierarchyNodeContentTypeValue item = new MetadataHierarchyNodeContentTypeValue(web.ID, listId, hierarchy, val2.Id, val2.Name);
				metadataHierarchyNodes.Add(item);
			}
		}
		return metadataHierarchyNodes;
	}

	private MetadataHierarchyNodes GenerateTaxonomyNodes(MetadataNavigationHierarchy hierarchy)
	{
		MetadataHierarchyNodes metadataHierarchyNodes = new MetadataHierarchyNodes();
		try
		{
			SPList val = null;
			if (CommonUtilities.TryGetListByID(GetWebForView(), listId, false, ref val))
			{
				TaxonomyField taxonomyField = val.Fields[hierarchy.FieldId] as TaxonomyField;
				TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
				if (taxonomySession != null && taxonomySession.TermStores.Count > 0)
				{
					TermStore termStore = taxonomySession.TermStores[taxonomyField.SspId];
					TermSet termSet = termStore.GetTermSet(taxonomyField.TermSetId);
					TermSetItem termSetItem = (Guid.Empty.Equals(taxonomyField.AnchorId) ? ((TermSetItem)termSet) : ((TermSetItem)termSet.GetTerm(taxonomyField.AnchorId)));
					bool hasMoreItemsBefore;
					bool hasMoreItemsAfter;
					TermCollection terms = termSetItem.GetTerms(Guid.Empty, int.MaxValue, includingCurrentNode: true, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
					foreach (Term item2 in terms)
					{
						MetadataHierarchyNodeTaxonomy item = new MetadataHierarchyNodeTaxonomy(webId, taxonomyField.SspId, item2, listId, fieldId, hierarchy, Guid.Empty);
						metadataHierarchyNodes.Add(item);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1667708005u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "MetadataHierarchyDataView.GenerateTaxonomyNodes for field {0} list {1} (web {2}): throws exception: {3}. Stacktrace: {4}.", hierarchy.FieldId, listId, webId, ex.Message, ex.StackTrace);
		}
		return metadataHierarchyNodes;
	}

	public void Dispose()
	{
		if (dataSource != null)
		{
			dataSource.Dispose();
		}
	}
}
