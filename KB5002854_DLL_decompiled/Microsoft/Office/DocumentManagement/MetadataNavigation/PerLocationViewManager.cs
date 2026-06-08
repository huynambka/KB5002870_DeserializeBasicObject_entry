using System;
using System.Globalization;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal static class PerLocationViewManager
{
	internal static bool IsPlvSupportedOnList(SPList list)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		return (int)list.BaseTemplate != 108;
	}

	internal static string GetSpTreeViewUrlFromFolder(SPFolder folder, SPList list)
	{
		string text = string.Empty;
		SPFolder rootFolder = list.RootFolder;
		while (true)
		{
			text = folder.Name + (string.IsNullOrEmpty(text) ? string.Empty : "/") + text;
			if (folder.Url == rootFolder.Url)
			{
				break;
			}
			folder = folder.ParentFolder;
		}
		return UrlUtility.EnsureTrailingSlash(list.ParentWebUrl) + text;
	}

	internal static NodeViewSettings NvsFromDataPath(string dataPath)
	{
		return NvsFromDataPathInternal(dataPath, fRecurse: false);
	}

	internal static NodeViewSettings NvsFromDataPathRecursive(string dataPath)
	{
		return NvsFromDataPathInternal(dataPath, fRecurse: true);
	}

	private static NodeViewSettings NvsFromDataPathInternal(string dataPath, bool fRecurse)
	{
		MetadataNavigationSettings navigationSettings = MetadataNavigationContext.Current.NavigationSettings;
		if (navigationSettings == null)
		{
			return null;
		}
		MetadataHierarchyDataView.ExtractFieldsFromPath(dataPath, out var _, out var _, out var _, out var fieldIdOut, out var settingsNodeIdOut, out var metaDataNodeIdOut);
		string uniqueNodeId = (metaDataNodeIdOut ?? string.Empty).ToString();
		if (!fRecurse)
		{
			return navigationSettings.LookupNodeSettings(fieldIdOut, uniqueNodeId, settingsNodeIdOut);
		}
		return navigationSettings.LookupNodeSettingsRecursive(fieldIdOut, uniqueNodeId, settingsNodeIdOut);
	}

	internal static string HumanReadablePath(SPList list, Guid fieldId, string uniqueNodeId, string pathDelimiter)
	{
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		string text = list.Title;
		if (fieldId != Guid.Empty)
		{
			MetadataNavigationSettings metadataNavigationSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(list);
			MetadataNavigationHierarchy metadataNavigationHierarchy = metadataNavigationSettings.FindConfiguredHierarchy(fieldId);
			if (!MetadataNavigationContext.Current.IsConfigPageFoldersOnly && MetadataNavigationContext.Current.NavigationSettings != null && MetadataNavigationContext.Current.NavigationSettings.IsEnabled)
			{
				text = text + pathDelimiter + metadataNavigationHierarchy.FieldDisplayName;
			}
			string text2 = string.Empty;
			if (string.IsNullOrEmpty(uniqueNodeId))
			{
				text2 = string.Empty;
			}
			else
			{
				if (fieldId == MetadataNavigationItem.SpecialFieldIdFolder)
				{
					SPFolder folder = list.ParentWeb.GetFolder(new Guid(uniqueNodeId));
					string url = list.RootFolder.Url;
					string url2 = folder.Url;
					if (url != url2)
					{
						url = UrlUtility.EnsureTrailingSlash(url);
						url2 = url2.Substring(url.Length);
						text2 = url2.Replace("/", pathDelimiter);
					}
				}
				else if (metadataNavigationHierarchy.IsTaxonomyField)
				{
					TaxonomySession taxonomySession = new TaxonomySession(list.ParentWeb.Site);
					TaxonomyField taxonomyField = list.Fields[metadataNavigationHierarchy.FieldId] as TaxonomyField;
					TermStore termStore = taxonomySession.TermStores[taxonomyField.SspId];
					TermSet termSet = termStore.GetTermSet(taxonomyField.TermSetId);
					Term term = termSet.GetTerm(new Guid(uniqueNodeId));
					text2 = taxonomyField.GetPathForTerm(term).Replace(";", pathDelimiter);
				}
				else if (metadataNavigationHierarchy.IsContentTypeField)
				{
					SPContentType val = list.ContentTypes[new SPContentTypeId(uniqueNodeId)];
					text2 = val.Name;
				}
				else
				{
					text2 = uniqueNodeId;
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text = text + pathDelimiter + text2;
				}
			}
		}
		return text;
	}

	internal static bool GetParentPath(SPList list, MetadataNavigationHierarchy hierarchy, string nodePath, out string parentPath)
	{
		parentPath = string.Empty;
		try
		{
			if (hierarchy.IsFolderHierarchy)
			{
				SPListItem itemByUniqueId = list.GetItemByUniqueId(new Guid(nodePath));
				parentPath = itemByUniqueId.Folder.ParentFolder.UniqueId.ToString();
			}
			else if (hierarchy.IsTaxonomyField)
			{
				TaxonomySession taxonomySession = new TaxonomySession(list.ParentWeb.Site);
				TaxonomyField taxonomyField = list.Fields[hierarchy.FieldId] as TaxonomyField;
				TermStore termStore = taxonomySession.TermStores[taxonomyField.SspId];
				TermSet termSet = termStore.GetTermSet(taxonomyField.TermSetId);
				Term term = termSet.GetTerm(new Guid(nodePath));
				Term parent = term.Parent;
				if (parent != null)
				{
					parentPath = parent.Id.ToString();
				}
			}
		}
		catch
		{
		}
		return !nodePath.Equals(parentPath, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool NeedToSwitchView(Guid currentViewId, NodeViewSettings nvs)
	{
		if (nvs == null || nvs.Count == 0)
		{
			return false;
		}
		bool flag = nvs.ParentCollection == null || nvs.ParentCollection.IsRootLocation;
		bool flag2 = !flag;
		if (nvs.Contains(currentViewId))
		{
			ConfiguredView configuredView = nvs[currentViewId];
			flag2 = configuredView.Index < 0;
		}
		if (!flag2)
		{
			NodeViewSettings selectedNodeViewSettings = MetadataNavigationContext.Current.SelectedNodeViewSettings;
			if (selectedNodeViewSettings != null)
			{
				flag2 = selectedNodeViewSettings.DefaultViewId != nvs.DefaultViewId;
			}
		}
		if (flag2)
		{
			return nvs.DefaultViewId != Guid.Empty;
		}
		return false;
	}

	internal static string EnsureMdnLocationQueryParameters(string viewUrl)
	{
		MetadataNavigationContext current = MetadataNavigationContext.Current;
		if (string.IsNullOrEmpty(current.SelectedTreeField))
		{
			return viewUrl;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}&TreeField={1}&TreeValue={2}", new object[3]
		{
			viewUrl,
			SPHttpUtility.UrlKeyValueEncode(current.SelectedTreeField),
			SPHttpUtility.UrlKeyValueEncode(current.SelectedTreeFilterValue)
		});
	}

	internal static string GetPlvSettingsUrl()
	{
		MetadataNavigationContext current = MetadataNavigationContext.Current;
		if (((SPSecurableObject)current.List).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}metanavpernode.aspx?List={1}&RootFolder={2}&TreeField={3}&TreeValue={4}", SPUtility.GetWebLayoutsFolder(current.Web), current.ListId, SPHttpUtility.UrlKeyValueEncode(current.FolderUrl), SPHttpUtility.UrlKeyValueEncode(current.SelectedTreeField), SPHttpUtility.UrlKeyValueEncode(current.SelectedTreeFilterValue));
		}
		return string.Empty;
	}
}
