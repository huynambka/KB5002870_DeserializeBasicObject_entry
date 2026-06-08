using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities;

internal static class SpotlightUtility
{
	internal const int DEFAULT_MAX_SPOTLIGHT_ITEMS_PER_FOLDER = 3;

	private const int maxSpotlightFoldersPerQuery = 500;

	private const int folderPruningFolderThreshold = 400;

	private const char spotlightFolderDelimiter = '|';

	private const char spotlightFolderItemSplitter = '=';

	private const char spotlightItemDelimiter = ';';

	private const char spotlightCategoryDelimiter = '$';

	private const string spotlightInfoItemIdsQueryPrefixRecursive = "<View Scope=\"RecursiveAll\"><Query><Where><In><FieldRef Name=\"ID\" /><Values>";

	private const string spotlightInfoItemIdsQueryPrefix = "<View><Query><Where><In><FieldRef Name=\"ID\" /><Values>";

	private const string spotlightInfoItemIdsQuerySuffix = "</Values></In></Where></Query><ViewFields><FieldRef Name=\"ID\"/></ViewFields><RowLimit Paged=\"TRUE\">{0}</RowLimit></View>";

	internal static readonly Guid SpotlightMethodsHandleCategoriesGuid = new Guid("A629378A-2A67-410B-B8B5-63B3B8A9A5A9");

	private static readonly Guid ParseSpotlightFoldersHandleCategoriesGuid = new Guid("339ACC20-7FBF-44B8-A621-8FD0A2B18C0B");

	internal static SPSpotlightResult AddToSpotlight(SPView view, int itemId, string folderPath, int afterItemId)
	{
		if (!SPKillSwitch.IsActivated(SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
		{
			return AddToSpotlight(view, itemId, SPResourcePath.FromDecodedUrl(folderPath), afterItemId, 3, forceDefaultCategory: false);
		}
		return AddToSpotlightDeprecated(view, itemId, SPResourcePath.FromDecodedUrl(folderPath), afterItemId, 3);
	}

	internal static SPSpotlightResult AddToSpotlightDeprecated(SPView view, int itemId, SPResourcePath folderPath, int afterItemId, int maxSpotlightItemsPerFolder)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
		{
			if (maxSpotlightItemsPerFolder > 500 || maxSpotlightItemsPerFolder <= 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddToSpotlightDeprecated", TaggingUtilities.ReserveTag(20718801u), TaggingUtilities.ReserveTag(20718802u), TaggingUtilities.ReserveTag(20718803u));
			try
			{
				if (!VerifyArguments(view, itemId, folderPath, sPReliabilityMonitor, TaggingUtilities.ReserveTag(20718804u), "AddToSpotlightDeprecated"))
				{
					return RenderSpotlightError(SPSpotlightResultCode.InvalidArgument);
				}
				int folderId;
				SPFolder sPFolder = ParseFolderPath(view, folderPath, out folderId, sPReliabilityMonitor, TaggingUtilities.ReserveTag(20718805u), TaggingUtilities.ReserveTag(20718806u), TaggingUtilities.ReserveTag(20718807u), "AddToSpotlightDeprecated");
				if (sPFolder == null)
				{
					return RenderSpotlightError(SPSpotlightResultCode.FolderDoesNotExist);
				}
				bool flag = false;
				string spotlightInfo = view.SpotlightInfo;
				List<int> list;
				Dictionary<int, string> otherFolders;
				if (string.IsNullOrEmpty(spotlightInfo))
				{
					list = new List<int>(1);
					list.Add(itemId);
					otherFolders = new Dictionary<int, string>();
					flag = true;
				}
				else
				{
					list = ParseSpotlightFolders(spotlightInfo, folderId, out otherFolders);
					if (list == null)
					{
						list = new List<int>(1);
						list.Add(itemId);
						flag = true;
					}
					else
					{
						list.RemoveAll(((int)itemId).Equals);
						int index = 0;
						if (afterItemId >= 0)
						{
							index = list.IndexOf(afterItemId) + 1;
						}
						list.Insert(index, itemId);
					}
				}
				SPSpotlightResultCode errorCode;
				string text = PruneSingleSpotlightFolderDeprecated(view, sPFolder, folderId, itemId, list, maxSpotlightItemsPerFolder, out errorCode);
				if (string.IsNullOrEmpty(text))
				{
					if (text == null)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718808u), "AddToSpotlightDeprecated: Folder DoesNotExist");
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718809u), "AddToSpotlightDeprecated: Item DoesNotExist");
					}
					if (!flag)
					{
						view.SpotlightInfo = PruneSpotlightFoldersDeprecated(view, otherFolders, allowDatabaseQuery: false);
						view.Update();
					}
					return RenderSpotlightError(errorCode);
				}
				string text2 = PruneSpotlightFoldersDeprecated(view, otherFolders, allowDatabaseQuery: false);
				if (string.IsNullOrEmpty(text2))
				{
					view.SpotlightInfo = '|' + text + '|';
				}
				else
				{
					view.SpotlightInfo = '|' + text + text2;
				}
				view.Update();
				sPReliabilityMonitor.Success();
				return RenderSpotlightInfo(view, folderId, errorCode);
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20718810u), ex);
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex2);
			}
		}
		return RenderSpotlightError(SPSpotlightResultCode.ServerError);
	}

	internal static SPSpotlightResult AddToSpotlight(SPView view, int itemId, SPResourcePath folderPath, int afterItemId, int maxSpotlightItemsPerFolder, bool forceDefaultCategory)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
		{
			if (maxSpotlightItemsPerFolder > 500 || maxSpotlightItemsPerFolder <= 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddToSpotlight", TaggingUtilities.ReserveTag(17365006u), TaggingUtilities.ReserveTag(17365007u), TaggingUtilities.ReserveTag(17365008u));
			try
			{
				if (!VerifyArguments(view, itemId, folderPath, sPReliabilityMonitor, TaggingUtilities.ReserveTag(17365009u), "AddToSpotlight"))
				{
					return RenderSpotlightError(SPSpotlightResultCode.InvalidArgument);
				}
				int folderId;
				SPFolder sPFolder = ParseFolderPath(view, folderPath, out folderId, sPReliabilityMonitor, TaggingUtilities.ReserveTag(17883982u), TaggingUtilities.ReserveTag(17883983u), TaggingUtilities.ReserveTag(17883984u), "AddToSpotlight");
				if (sPFolder == null)
				{
					return RenderSpotlightError(SPSpotlightResultCode.FolderDoesNotExist);
				}
				SpotlightInfo spotlightInfo = new SpotlightInfo(view.SpotlightInfo);
				bool recursiveView;
				Dictionary<int, List<int>> categoryFolderIdsFromSpotlightInfo = GetCategoryFolderIdsFromSpotlightInfo(view, spotlightInfo, forceDefaultCategory, out recursiveView);
				if (!categoryFolderIdsFromSpotlightInfo.ContainsKey(folderId))
				{
					categoryFolderIdsFromSpotlightInfo[folderId] = new List<int>(1);
					categoryFolderIdsFromSpotlightInfo[folderId].Add(itemId);
				}
				else
				{
					categoryFolderIdsFromSpotlightInfo[folderId].RemoveAll(((int)itemId).Equals);
					int index = 0;
					if (afterItemId >= 0)
					{
						index = categoryFolderIdsFromSpotlightInfo[folderId].IndexOf(afterItemId) + 1;
					}
					categoryFolderIdsFromSpotlightInfo[folderId].Insert(index, itemId);
				}
				SPSpotlightResultCode errorCode;
				List<int> list = (categoryFolderIdsFromSpotlightInfo[folderId] = PruneSingleSpotlightFolder(view, sPFolder, itemId, categoryFolderIdsFromSpotlightInfo[folderId], maxSpotlightItemsPerFolder, recursiveView, out errorCode));
				if (list.Count == 0)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365011u), "AddToSpotlight: Item DoesNotExist");
					return RenderSpotlightError(errorCode);
				}
				view.SpotlightInfo = spotlightInfo.ToString();
				view.Update();
				sPReliabilityMonitor.Success();
				return RenderSpotlightInfo(spotlightInfo, folderId, errorCode, recursiveView);
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17365012u), ex);
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex2);
			}
		}
		return RenderSpotlightError(SPSpotlightResultCode.ServerError);
	}

	internal static SPSpotlightResult RemoveFromSpotlight(SPView view, int itemId, string folderPath)
	{
		if (!SPKillSwitch.IsActivated(SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
		{
			return RemoveFromSpotlight(view, itemId, SPResourcePath.FromDecodedUrl(folderPath), 3, forceDefaultCategory: false);
		}
		return RemoveFromSpotlightDeprecated(view, itemId, SPResourcePath.FromDecodedUrl(folderPath), 3);
	}

	internal static SPSpotlightResult RemoveFromSpotlightDeprecated(SPView view, int itemId, SPResourcePath folderPath, int maxSpotlightItemsPerFolder)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveFromSpotlightDeprecated", TaggingUtilities.ReserveTag(20718811u), TaggingUtilities.ReserveTag(20718812u), TaggingUtilities.ReserveTag(20718813u));
			try
			{
				if (!VerifyArguments(view, itemId, folderPath, sPReliabilityMonitor, TaggingUtilities.ReserveTag(20718814u), "RemoveFromSpotlightDeprecated"))
				{
					return RenderSpotlightError(SPSpotlightResultCode.InvalidArgument);
				}
				int folderId;
				SPFolder sPFolder = ParseFolderPath(view, folderPath, out folderId, sPReliabilityMonitor, TaggingUtilities.ReserveTag(20718815u), TaggingUtilities.ReserveTag(20718816u), TaggingUtilities.ReserveTag(20718817u), "RemoveFromSpotlightDeprecated");
				if (sPFolder == null)
				{
					return RenderSpotlightError(SPSpotlightResultCode.FolderDoesNotExist);
				}
				string text = null;
				string spotlightInfo = view.SpotlightInfo;
				if (string.IsNullOrEmpty(spotlightInfo))
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718818u), "RemoveFromSpotlightDeprecated: View has no spotlight");
					return RenderSpotlightInfo(view, folderId, SPSpotlightResultCode.ItemNotInSpotlight);
				}
				Dictionary<int, string> otherFolders;
				List<int> list = ParseSpotlightFolders(spotlightInfo, folderId, out otherFolders);
				if (list == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718819u), "RemoveFromSpotlightDeprecated: Folder not in spotlight");
					return RenderSpotlightInfo(view, folderId, SPSpotlightResultCode.ItemNotInSpotlight);
				}
				int num = list.RemoveAll(((int)itemId).Equals);
				if (num <= 0)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718848u), "RemoveFromSpotlightDeprecated: Item not in spotlight");
					return RenderSpotlightInfo(view, folderId, SPSpotlightResultCode.ItemNotInSpotlight);
				}
				text = PruneSingleSpotlightFolderDeprecated(view, sPFolder, folderId, -1, list, maxSpotlightItemsPerFolder, out var errorCode);
				if (text == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718849u), "RemoveFromSpotlightDeprecated: folder DoesNotExist");
					view.SpotlightInfo = PruneSpotlightFoldersDeprecated(view, otherFolders, allowDatabaseQuery: false);
					view.Update();
					return RenderSpotlightError(errorCode);
				}
				bool allowDatabaseQuery = text == string.Empty;
				string text2 = PruneSpotlightFoldersDeprecated(view, otherFolders, allowDatabaseQuery);
				if (string.IsNullOrEmpty(text2))
				{
					if (text == string.Empty)
					{
						view.SpotlightInfo = null;
					}
					else
					{
						view.SpotlightInfo = '|' + text + '|';
					}
				}
				else if (text == string.Empty)
				{
					view.SpotlightInfo = text2;
				}
				else
				{
					view.SpotlightInfo = '|' + text + text2;
				}
				view.Update();
				sPReliabilityMonitor.Success();
				return RenderSpotlightInfo(view, folderId, errorCode);
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20718850u), ex);
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex2);
			}
		}
		return RenderSpotlightError(SPSpotlightResultCode.ServerError);
	}

	internal static SPSpotlightResult RemoveFromSpotlight(SPView view, int itemId, SPResourcePath folderPath, int maxSpotlightItemsPerFolder, bool forceDefaultCategory)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveFromSpotlight", TaggingUtilities.ReserveTag(17365013u), TaggingUtilities.ReserveTag(17365014u), TaggingUtilities.ReserveTag(17365015u));
			try
			{
				if (!VerifyArguments(view, itemId, folderPath, sPReliabilityMonitor, TaggingUtilities.ReserveTag(17365016u), "RemoveFromSpotlight"))
				{
					return RenderSpotlightError(SPSpotlightResultCode.InvalidArgument);
				}
				int folderId;
				SPFolder sPFolder = ParseFolderPath(view, folderPath, out folderId, sPReliabilityMonitor, TaggingUtilities.ReserveTag(17883985u), TaggingUtilities.ReserveTag(17883986u), TaggingUtilities.ReserveTag(17883987u), "RemoveFromSpotlight");
				if (sPFolder == null)
				{
					return RenderSpotlightError(SPSpotlightResultCode.FolderDoesNotExist);
				}
				SpotlightInfo spotlightInfo = new SpotlightInfo(view.SpotlightInfo);
				bool recursiveView;
				Dictionary<int, List<int>> categoryFolderIdsFromSpotlightInfo = GetCategoryFolderIdsFromSpotlightInfo(view, spotlightInfo, forceDefaultCategory, out recursiveView);
				if (categoryFolderIdsFromSpotlightInfo.Count == 0)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365017u), "RemoveFromSpotlight: View has no spotlight");
					return RenderSpotlightInfo(spotlightInfo, folderId, SPSpotlightResultCode.ItemNotInSpotlight, recursiveView);
				}
				if (!categoryFolderIdsFromSpotlightInfo.ContainsKey(folderId))
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365018u), "RemoveFromSpotlight: Folder not in spotlight");
					return RenderSpotlightInfo(spotlightInfo, folderId, SPSpotlightResultCode.ItemNotInSpotlight, recursiveView);
				}
				int num = categoryFolderIdsFromSpotlightInfo[folderId].RemoveAll(((int)itemId).Equals);
				if (num <= 0)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365019u), "RemoveFromSpotlight: Item not in spotlight");
					return RenderSpotlightInfo(spotlightInfo, folderId, SPSpotlightResultCode.ItemNotInSpotlight, recursiveView);
				}
				SPSpotlightResultCode errorCode;
				List<int> list = (categoryFolderIdsFromSpotlightInfo[folderId] = PruneSingleSpotlightFolder(view, sPFolder, -1, categoryFolderIdsFromSpotlightInfo[folderId], maxSpotlightItemsPerFolder, recursiveView, out errorCode));
				bool allowDatabaseQuery = list.Count == 0;
				PruneSpotlightFolders(view, categoryFolderIdsFromSpotlightInfo, allowDatabaseQuery);
				view.SpotlightInfo = spotlightInfo.ToString();
				view.Update();
				sPReliabilityMonitor.Success();
				return RenderSpotlightInfo(spotlightInfo, folderId, errorCode, recursiveView);
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17365021u), ex);
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex2);
			}
		}
		return RenderSpotlightError(SPSpotlightResultCode.ServerError);
	}

	internal static string GenerateSpotlightQueryViewXml(ICollection<int> itemIds, string prefix, string suffix)
	{
		StringBuilder stringBuilder = new StringBuilder(prefix, itemIds.Count * 35);
		foreach (int itemId in itemIds)
		{
			stringBuilder.Append("<Value Type = \"Integer\">");
			stringBuilder.Append(itemId);
			stringBuilder.Append("</Value>");
		}
		stringBuilder.Append(suffix);
		return stringBuilder.ToString();
	}

	internal static List<int> ParseSpotlightFolderItemIds(string viewSpotlightInfo, int folderId, bool recursiveView)
	{
		if (!SPKillSwitch.IsActivated(SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
		{
			SpotlightInfo spotlightInfo = new SpotlightInfo(viewSpotlightInfo);
			if (recursiveView)
			{
				if (!spotlightInfo.recursiveFolderIds.ContainsKey(folderId))
				{
					return null;
				}
				return spotlightInfo.recursiveFolderIds[folderId];
			}
			if (!spotlightInfo.defaultFolderIds.ContainsKey(folderId))
			{
				return null;
			}
			return spotlightInfo.defaultFolderIds[folderId];
		}
		Dictionary<int, string> otherFolders;
		return ParseSpotlightFolders(viewSpotlightInfo, folderId, out otherFolders);
	}

	internal static bool IsViewRecursive(SPView view)
	{
		if (view.Scope != SPViewScope.Recursive)
		{
			return view.Scope == SPViewScope.RecursiveAll;
		}
		return true;
	}

	private static SPFolder ParseFolderPath(SPView view, SPResourcePath folderPath, out int folderId, SPReliabilityMonitor monitor, uint badWebPrefixFailureTab, uint folderDNEFailureTag, uint folderInWrongListFailureTag, string label)
	{
		folderId = 0;
		SPFolder sPFolder = null;
		if (SPResourcePath.IsNullOrEmpty(folderPath))
		{
			sPFolder = view.ParentList.RootFolder;
		}
		else
		{
			try
			{
				sPFolder = view.ParentList.ParentWeb.GetFolder(folderPath);
			}
			catch (ArgumentException ex)
			{
				monitor.UnexpectedFailure(badWebPrefixFailureTab, ex);
				return null;
			}
		}
		if (sPFolder == null || !sPFolder.Exists)
		{
			monitor.UnexpectedFailure(folderDNEFailureTag, label + ": folder does not exist");
			return null;
		}
		if (sPFolder.ParentListId != view.ParentList.ID || sPFolder.ParentWeb.Site.ID != view.ParentList.ParentWeb.Site.ID)
		{
			monitor.UnexpectedFailure(folderInWrongListFailureTag, label + ": folder not in current view's list");
			return null;
		}
		SPListItem item = sPFolder.Item;
		if (item != null)
		{
			folderId = item.ID;
		}
		return sPFolder;
	}

	private static List<int> ParseSpotlightFolders(string viewSpotlightInfo, int targetFolderId, out Dictionary<int, string> otherFolders)
	{
		otherFolders = new Dictionary<int, string>();
		List<int> list = null;
		if (!string.IsNullOrEmpty(viewSpotlightInfo))
		{
			if (!SPKillSwitch.IsActivated(ParseSpotlightFoldersHandleCategoriesGuid, "11/4/2016", "ParseSpotlightFoldersHandleCategories"))
			{
				string[] array = viewSpotlightInfo.Split('$');
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (!string.IsNullOrEmpty(text) && text[0] == '|')
					{
						viewSpotlightInfo = text;
						break;
					}
				}
			}
			string[] array3 = viewSpotlightInfo.Split('|');
			string[] array4 = array3;
			foreach (string text2 in array4)
			{
				if (!string.IsNullOrEmpty(text2))
				{
					int num = text2.IndexOf('=');
					if (num > 0 && num + 1 < text2.Length && int.TryParse(text2.Substring(0, num), out var result) && result >= 0 && !otherFolders.ContainsKey(result))
					{
						otherFolders.Add(result, text2);
					}
				}
			}
		}
		if (otherFolders.ContainsKey(targetFolderId))
		{
			string text3 = otherFolders[targetFolderId];
			int num2 = text3.IndexOf('=');
			if (num2 > 0)
			{
				list = new List<int>();
				string[] array5 = text3.Substring(num2 + 1).Split(';');
				for (int k = 0; k < array5.Length; k++)
				{
					if (int.TryParse(array5[k], out var result2) && result2 >= 0)
					{
						list.Add(result2);
					}
				}
			}
			otherFolders.Remove(targetFolderId);
		}
		return list;
	}

	private static bool VerifyArguments(SPView view, int itemId, SPResourcePath path, SPReliabilityMonitor monitor, uint failureTag, string label)
	{
		string text = ((path == null) ? null : path.DecodedUrl);
		if (view == null || itemId < 0 || (!string.IsNullOrEmpty(text) && text[0] != '/'))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["view"] = ((view == null) ? "null" : view.ID.ToString());
			dictionary["itemId"] = itemId.ToString(CultureInfo.InvariantCulture);
			if (text == null)
			{
				dictionary["folderPath"] = "null";
			}
			else if (text == string.Empty)
			{
				dictionary["folderPath"] = "empty";
			}
			else if (text[0] != '/')
			{
				dictionary["folderPath"] = "no-slash";
			}
			else
			{
				dictionary["folderPath"] = "valid";
			}
			monitor.UnexpectedFailure(failureTag, label + ": Invalid arg", dictionary);
			return false;
		}
		return true;
	}

	private static ISet<int> GetSpotlightItemIdsFromDatabase(SPView view, ICollection<int> itemIds, int maxItems, SPFolder folder, bool recursiveView)
	{
		string prefix = "<View><Query><Where><In><FieldRef Name=\"ID\" /><Values>";
		if (recursiveView)
		{
			prefix = "<View Scope=\"RecursiveAll\"><Query><Where><In><FieldRef Name=\"ID\" /><Values>";
		}
		string viewXml = GenerateSpotlightQueryViewXml(itemIds, prefix, string.Format(CultureInfo.InvariantCulture, "</Values></In></Where></Query><ViewFields><FieldRef Name=\"ID\"/></ViewFields><RowLimit Paged=\"TRUE\">{0}</RowLimit></View>", new object[1] { maxItems }));
		SPQuery sPQuery = new SPQuery();
		sPQuery.Folder = folder;
		sPQuery.ViewXml = viewXml;
		SPListItemCollection items;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			items = view.ParentList.GetItems(sPQuery);
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SPListItem item in items)
		{
			hashSet.Add(item.ID);
		}
		return hashSet;
	}

	private static ISet<int> GetSpotlightFolderIdsFromDatabase(SPView view, IEnumerable<int> itemIds)
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			foreach (int itemId in itemIds)
			{
				hashSet.Add(itemId);
				if (hashSet.Count >= 500)
				{
					PerformIncrementalFolderIdQuery(view, 500, hashSet, hashSet2);
					hashSet.Clear();
				}
			}
			if (hashSet.Count > 0)
			{
				PerformIncrementalFolderIdQuery(view, 500, hashSet, hashSet2);
			}
		}
		return hashSet2;
	}

	private static void PerformIncrementalFolderIdQuery(SPView view, int maxItems, ISet<int> queryIds, ISet<int> foundIdSet)
	{
		string viewXml = GenerateSpotlightQueryViewXml(queryIds, "<View><Query><Where><In><FieldRef Name=\"ID\" /><Values>", string.Format(CultureInfo.InvariantCulture, "</Values></In></Where></Query><ViewFields><FieldRef Name=\"ID\"/></ViewFields><RowLimit Paged=\"TRUE\">{0}</RowLimit></View>", new object[1] { maxItems }));
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewXml = viewXml;
		SPListItemCollection items = view.ParentList.GetItems(sPQuery);
		foreach (SPListItem item in items)
		{
			foundIdSet.Add(item.ID);
		}
	}

	private static string PruneSingleSpotlightFolderDeprecated(SPView view, SPFolder folder, int folderId, int newItemId, List<int> itemIds, int maxSpotlightItemsPerFolder, out SPSpotlightResultCode errorCode)
	{
		string result = string.Empty;
		errorCode = SPSpotlightResultCode.Success;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PruneSingleSpotlightFolderDeprecated", TaggingUtilities.ReserveTag(20718851u), TaggingUtilities.ReserveTag(20718852u), TaggingUtilities.ReserveTag(20718853u)))
		{
			try
			{
				if (itemIds.Count == 0)
				{
					sPReliabilityMonitor.Success();
					return string.Empty;
				}
				ISet<int> spotlightItemIdsFromDatabase = GetSpotlightItemIdsFromDatabase(view, itemIds, maxSpotlightItemsPerFolder + 1, folder, recursiveView: false);
				bool flag = spotlightItemIdsFromDatabase.Count > maxSpotlightItemsPerFolder;
				if (newItemId >= 0 && !spotlightItemIdsFromDatabase.Contains(newItemId))
				{
					errorCode = SPSpotlightResultCode.ItemDoesNotExist;
				}
				else if (flag)
				{
					errorCode = SPSpotlightResultCode.TooManyItems;
				}
				List<string> list = new List<string>();
				foreach (int itemId in itemIds)
				{
					if (spotlightItemIdsFromDatabase.Contains(itemId) && (!flag || itemId != newItemId))
					{
						list.Add(itemId.ToString(CultureInfo.InvariantCulture));
					}
				}
				bool flag2 = false;
				if (list.Count > maxSpotlightItemsPerFolder)
				{
					list.RemoveRange(maxSpotlightItemsPerFolder, list.Count - maxSpotlightItemsPerFolder);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718854u), "PruneSingleSpotlightFolderDeprecated: too many items returned from DB");
					flag2 = true;
				}
				else if (errorCode == SPSpotlightResultCode.ItemDoesNotExist)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718855u), "PruneSingleSpotlightFolderDeprecated: item DoesNotExist");
					flag2 = true;
				}
				else if (errorCode == SPSpotlightResultCode.TooManyItems)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20718856u), "PruneSingleSpotlightFolderDeprecated: too many items");
					flag2 = true;
				}
				result = ((list.Count != 0) ? (folderId.ToString(CultureInfo.InvariantCulture) + '=' + string.Join(';'.ToString(CultureInfo.InvariantCulture), list.ToArray())) : string.Empty);
				if (!flag2)
				{
					sPReliabilityMonitor.Success();
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				if (errorCode == SPSpotlightResultCode.Success)
				{
					errorCode = SPSpotlightResultCode.ServerError;
				}
				throw;
			}
		}
		return result;
	}

	private static List<int> PruneSingleSpotlightFolder(SPView view, SPFolder folder, int newItemId, List<int> itemIds, int maxSpotlightItemsPerFolder, bool recursiveView, out SPSpotlightResultCode errorCode)
	{
		errorCode = SPSpotlightResultCode.Success;
		List<int> list = new List<int>();
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PruneSingleSpotlightFolder", TaggingUtilities.ReserveTag(17365022u), TaggingUtilities.ReserveTag(17365023u), TaggingUtilities.ReserveTag(17365024u)))
		{
			try
			{
				if (itemIds.Count == 0)
				{
					sPReliabilityMonitor.Success();
					return list;
				}
				ISet<int> spotlightItemIdsFromDatabase = GetSpotlightItemIdsFromDatabase(view, itemIds, maxSpotlightItemsPerFolder + 1, folder, recursiveView);
				bool flag = spotlightItemIdsFromDatabase.Count > maxSpotlightItemsPerFolder;
				if (newItemId >= 0 && !spotlightItemIdsFromDatabase.Contains(newItemId))
				{
					errorCode = SPSpotlightResultCode.ItemDoesNotExist;
				}
				else if (flag)
				{
					errorCode = SPSpotlightResultCode.TooManyItems;
				}
				foreach (int itemId in itemIds)
				{
					if (spotlightItemIdsFromDatabase.Contains(itemId) && (!flag || itemId != newItemId))
					{
						list.Add(itemId);
					}
				}
				bool flag2 = false;
				if (list.Count > maxSpotlightItemsPerFolder)
				{
					list.RemoveRange(maxSpotlightItemsPerFolder, list.Count - maxSpotlightItemsPerFolder);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365026u), "PruneSingleSpotlightFolder: too many items returned from DB");
					flag2 = true;
				}
				else if (errorCode == SPSpotlightResultCode.ItemDoesNotExist)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365027u), "PruneSingleSpotlightFolder: item DoesNotExist");
					flag2 = true;
				}
				else if (errorCode == SPSpotlightResultCode.TooManyItems)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17365056u), "PruneSingleSpotlightFolder: too many items");
					flag2 = true;
				}
				if (!flag2)
				{
					sPReliabilityMonitor.Success();
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				if (errorCode == SPSpotlightResultCode.Success)
				{
					errorCode = SPSpotlightResultCode.ServerError;
				}
				throw;
			}
		}
		return list;
	}

	private static string PruneSpotlightFoldersDeprecated(SPView view, Dictionary<int, string> folderIds, bool allowDatabaseQuery)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (folderIds.Count > 0)
		{
			if (!allowDatabaseQuery || folderIds.Count <= 400)
			{
				foreach (int key in folderIds.Keys)
				{
					stringBuilder.Append('|');
					stringBuilder.Append(folderIds[key]);
				}
			}
			else
			{
				ISet<int> spotlightFolderIdsFromDatabase = GetSpotlightFolderIdsFromDatabase(view, folderIds.Keys);
				if (folderIds.ContainsKey(0))
				{
					spotlightFolderIdsFromDatabase.Add(0);
				}
				foreach (int key2 in folderIds.Keys)
				{
					if (spotlightFolderIdsFromDatabase.Contains(key2))
					{
						stringBuilder.Append('|');
						stringBuilder.Append(folderIds[key2]);
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('|');
				return stringBuilder.ToString();
			}
		}
		return null;
	}

	private static void PruneSpotlightFolders(SPView view, Dictionary<int, List<int>> folderIds, bool allowDatabaseQuery)
	{
		if (folderIds.Count <= 0 || !allowDatabaseQuery || folderIds.Count <= 400)
		{
			return;
		}
		ISet<int> spotlightFolderIdsFromDatabase = GetSpotlightFolderIdsFromDatabase(view, folderIds.Keys);
		if (folderIds.ContainsKey(0))
		{
			spotlightFolderIdsFromDatabase.Add(0);
		}
		foreach (int key in folderIds.Keys)
		{
			if (!spotlightFolderIdsFromDatabase.Contains(key))
			{
				folderIds.Remove(key);
			}
		}
	}

	private static SPSpotlightResult RenderSpotlightInfo(SPView view, int folderId, SPSpotlightResultCode resultCode)
	{
		string spotlightInfo = view.SpotlightInfo;
		if (!string.IsNullOrEmpty(spotlightInfo))
		{
			return new SPSpotlightResult(resultCode, ParseSpotlightFolderItemIds(spotlightInfo, folderId, recursiveView: false));
		}
		return new SPSpotlightResult(resultCode, new List<int>());
	}

	private static SPSpotlightResult RenderSpotlightInfo(SpotlightInfo spotlightInfo, int folderId, SPSpotlightResultCode resultCode, bool recursiveView)
	{
		Dictionary<int, List<int>> dictionary = (recursiveView ? spotlightInfo.recursiveFolderIds : spotlightInfo.defaultFolderIds);
		if (dictionary.ContainsKey(folderId))
		{
			return new SPSpotlightResult(resultCode, dictionary[folderId]);
		}
		return new SPSpotlightResult(resultCode, new List<int>());
	}

	private static SPSpotlightResult RenderSpotlightError(SPSpotlightResultCode resultCode)
	{
		return new SPSpotlightResult(resultCode, null);
	}

	private static Dictionary<int, List<int>> GetCategoryFolderIdsFromSpotlightInfo(SPView view, SpotlightInfo spotlightInfo, bool forceDefaultCategory, out bool recursiveView)
	{
		if (!forceDefaultCategory && IsViewRecursive(view))
		{
			recursiveView = true;
			return spotlightInfo.recursiveFolderIds;
		}
		recursiveView = false;
		return spotlightInfo.defaultFolderIds;
	}
}
