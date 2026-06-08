using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002094 RID: 8340
	internal static class SpotlightUtility
	{
		// Token: 0x060147DD RID: 83933 RVA: 0x007EE2FD File Offset: 0x007EC4FD
		internal static SPSpotlightResult AddToSpotlight(SPView view, int itemId, string folderPath, int afterItemId)
		{
			if (!SPKillSwitch.IsActivated(SpotlightUtility.SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
			{
				return SpotlightUtility.AddToSpotlight(view, itemId, SPResourcePath.FromDecodedUrl(folderPath), afterItemId, 3, false);
			}
			return SpotlightUtility.AddToSpotlightDeprecated(view, itemId, SPResourcePath.FromDecodedUrl(folderPath), afterItemId, 3);
		}

		// Token: 0x060147DE RID: 83934 RVA: 0x007EE338 File Offset: 0x007EC538
		internal static SPSpotlightResult AddToSpotlightDeprecated(SPView view, int itemId, SPResourcePath folderPath, int afterItemId, int maxSpotlightItemsPerFolder)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
			{
				if (maxSpotlightItemsPerFolder > 500 || maxSpotlightItemsPerFolder <= 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddToSpotlightDeprecated", TaggingUtilities.ReserveTag(20718801U), TaggingUtilities.ReserveTag(20718802U), TaggingUtilities.ReserveTag(20718803U), SPLogType.Engagement, null))
				{
					try
					{
						if (!SpotlightUtility.VerifyArguments(view, itemId, folderPath, spreliabilityMonitor, TaggingUtilities.ReserveTag(20718804U), "AddToSpotlightDeprecated"))
						{
							return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.InvalidArgument);
						}
						int num;
						SPFolder spfolder = SpotlightUtility.ParseFolderPath(view, folderPath, out num, spreliabilityMonitor, TaggingUtilities.ReserveTag(20718805U), TaggingUtilities.ReserveTag(20718806U), TaggingUtilities.ReserveTag(20718807U), "AddToSpotlightDeprecated");
						if (spfolder == null)
						{
							return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.FolderDoesNotExist);
						}
						bool flag = false;
						string spotlightInfo = view.SpotlightInfo;
						List<int> list;
						Dictionary<int, string> dictionary;
						if (string.IsNullOrEmpty(spotlightInfo))
						{
							list = new List<int>(1);
							list.Add(itemId);
							dictionary = new Dictionary<int, string>();
							flag = true;
						}
						else
						{
							list = SpotlightUtility.ParseSpotlightFolders(spotlightInfo, num, out dictionary);
							if (list == null)
							{
								list = new List<int>(1);
								list.Add(itemId);
								flag = true;
							}
							else
							{
								list.RemoveAll(new Predicate<int>(itemId.Equals));
								int num2 = 0;
								if (afterItemId >= 0)
								{
									num2 = list.IndexOf(afterItemId) + 1;
								}
								list.Insert(num2, itemId);
							}
						}
						SPSpotlightResultCode spspotlightResultCode;
						string text = SpotlightUtility.PruneSingleSpotlightFolderDeprecated(view, spfolder, num, itemId, list, maxSpotlightItemsPerFolder, out spspotlightResultCode);
						if (string.IsNullOrEmpty(text))
						{
							if (text == null)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718808U), "AddToSpotlightDeprecated: Folder DoesNotExist", null);
							}
							else
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718809U), "AddToSpotlightDeprecated: Item DoesNotExist", null);
							}
							if (!flag)
							{
								view.SpotlightInfo = SpotlightUtility.PruneSpotlightFoldersDeprecated(view, dictionary, false);
								view.Update();
							}
							return SpotlightUtility.RenderSpotlightError(spspotlightResultCode);
						}
						string text2 = SpotlightUtility.PruneSpotlightFoldersDeprecated(view, dictionary, false);
						if (string.IsNullOrEmpty(text2))
						{
							view.SpotlightInfo = '|' + text + '|';
						}
						else
						{
							view.SpotlightInfo = '|' + text + text2;
						}
						view.Update();
						spreliabilityMonitor.Success(null);
						return SpotlightUtility.RenderSpotlightInfo(view, num, spspotlightResultCode);
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20718810U), ex, null);
					}
					catch (Exception ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
					}
				}
			}
			return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.ServerError);
		}

		// Token: 0x060147DF RID: 83935 RVA: 0x007EE5EC File Offset: 0x007EC7EC
		internal static SPSpotlightResult AddToSpotlight(SPView view, int itemId, SPResourcePath folderPath, int afterItemId, int maxSpotlightItemsPerFolder, bool forceDefaultCategory)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
			{
				if (maxSpotlightItemsPerFolder > 500 || maxSpotlightItemsPerFolder <= 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddToSpotlight", TaggingUtilities.ReserveTag(17365006U), TaggingUtilities.ReserveTag(17365007U), TaggingUtilities.ReserveTag(17365008U), SPLogType.Engagement, null))
				{
					try
					{
						if (!SpotlightUtility.VerifyArguments(view, itemId, folderPath, spreliabilityMonitor, TaggingUtilities.ReserveTag(17365009U), "AddToSpotlight"))
						{
							return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.InvalidArgument);
						}
						int num;
						SPFolder spfolder = SpotlightUtility.ParseFolderPath(view, folderPath, out num, spreliabilityMonitor, TaggingUtilities.ReserveTag(17883982U), TaggingUtilities.ReserveTag(17883983U), TaggingUtilities.ReserveTag(17883984U), "AddToSpotlight");
						if (spfolder == null)
						{
							return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.FolderDoesNotExist);
						}
						SpotlightInfo spotlightInfo = new SpotlightInfo(view.SpotlightInfo);
						bool flag;
						Dictionary<int, List<int>> categoryFolderIdsFromSpotlightInfo = SpotlightUtility.GetCategoryFolderIdsFromSpotlightInfo(view, spotlightInfo, forceDefaultCategory, out flag);
						if (!categoryFolderIdsFromSpotlightInfo.ContainsKey(num))
						{
							categoryFolderIdsFromSpotlightInfo[num] = new List<int>(1);
							categoryFolderIdsFromSpotlightInfo[num].Add(itemId);
						}
						else
						{
							categoryFolderIdsFromSpotlightInfo[num].RemoveAll(new Predicate<int>(itemId.Equals));
							int num2 = 0;
							if (afterItemId >= 0)
							{
								num2 = categoryFolderIdsFromSpotlightInfo[num].IndexOf(afterItemId) + 1;
							}
							categoryFolderIdsFromSpotlightInfo[num].Insert(num2, itemId);
						}
						SPSpotlightResultCode spspotlightResultCode;
						List<int> list = SpotlightUtility.PruneSingleSpotlightFolder(view, spfolder, itemId, categoryFolderIdsFromSpotlightInfo[num], maxSpotlightItemsPerFolder, flag, out spspotlightResultCode);
						categoryFolderIdsFromSpotlightInfo[num] = list;
						if (list.Count == 0)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365011U), "AddToSpotlight: Item DoesNotExist", null);
							return SpotlightUtility.RenderSpotlightError(spspotlightResultCode);
						}
						view.SpotlightInfo = spotlightInfo.ToString();
						view.Update();
						spreliabilityMonitor.Success(null);
						return SpotlightUtility.RenderSpotlightInfo(spotlightInfo, num, spspotlightResultCode, flag);
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17365012U), ex, null);
					}
					catch (Exception ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
					}
				}
			}
			return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.ServerError);
		}

		// Token: 0x060147E0 RID: 83936 RVA: 0x007EE840 File Offset: 0x007ECA40
		internal static SPSpotlightResult RemoveFromSpotlight(SPView view, int itemId, string folderPath)
		{
			if (!SPKillSwitch.IsActivated(SpotlightUtility.SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
			{
				return SpotlightUtility.RemoveFromSpotlight(view, itemId, SPResourcePath.FromDecodedUrl(folderPath), 3, false);
			}
			return SpotlightUtility.RemoveFromSpotlightDeprecated(view, itemId, SPResourcePath.FromDecodedUrl(folderPath), 3);
		}

		// Token: 0x060147E1 RID: 83937 RVA: 0x007EE878 File Offset: 0x007ECA78
		internal static SPSpotlightResult RemoveFromSpotlightDeprecated(SPView view, int itemId, SPResourcePath folderPath, int maxSpotlightItemsPerFolder)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemoveFromSpotlightDeprecated", TaggingUtilities.ReserveTag(20718811U), TaggingUtilities.ReserveTag(20718812U), TaggingUtilities.ReserveTag(20718813U), SPLogType.Engagement, null))
				{
					try
					{
						if (!SpotlightUtility.VerifyArguments(view, itemId, folderPath, spreliabilityMonitor, TaggingUtilities.ReserveTag(20718814U), "RemoveFromSpotlightDeprecated"))
						{
							return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.InvalidArgument);
						}
						int num;
						SPFolder spfolder = SpotlightUtility.ParseFolderPath(view, folderPath, out num, spreliabilityMonitor, TaggingUtilities.ReserveTag(20718815U), TaggingUtilities.ReserveTag(20718816U), TaggingUtilities.ReserveTag(20718817U), "RemoveFromSpotlightDeprecated");
						if (spfolder == null)
						{
							return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.FolderDoesNotExist);
						}
						string spotlightInfo = view.SpotlightInfo;
						if (string.IsNullOrEmpty(spotlightInfo))
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718818U), "RemoveFromSpotlightDeprecated: View has no spotlight", null);
							return SpotlightUtility.RenderSpotlightInfo(view, num, SPSpotlightResultCode.ItemNotInSpotlight);
						}
						Dictionary<int, string> dictionary;
						List<int> list = SpotlightUtility.ParseSpotlightFolders(spotlightInfo, num, out dictionary);
						if (list == null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718819U), "RemoveFromSpotlightDeprecated: Folder not in spotlight", null);
							return SpotlightUtility.RenderSpotlightInfo(view, num, SPSpotlightResultCode.ItemNotInSpotlight);
						}
						int num2 = list.RemoveAll(new Predicate<int>(itemId.Equals));
						if (num2 <= 0)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718848U), "RemoveFromSpotlightDeprecated: Item not in spotlight", null);
							return SpotlightUtility.RenderSpotlightInfo(view, num, SPSpotlightResultCode.ItemNotInSpotlight);
						}
						SPSpotlightResultCode spspotlightResultCode;
						string text = SpotlightUtility.PruneSingleSpotlightFolderDeprecated(view, spfolder, num, -1, list, maxSpotlightItemsPerFolder, out spspotlightResultCode);
						if (text == null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718849U), "RemoveFromSpotlightDeprecated: folder DoesNotExist", null);
							view.SpotlightInfo = SpotlightUtility.PruneSpotlightFoldersDeprecated(view, dictionary, false);
							view.Update();
							return SpotlightUtility.RenderSpotlightError(spspotlightResultCode);
						}
						bool flag = text == string.Empty;
						string text2 = SpotlightUtility.PruneSpotlightFoldersDeprecated(view, dictionary, flag);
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
						spreliabilityMonitor.Success(null);
						return SpotlightUtility.RenderSpotlightInfo(view, num, spspotlightResultCode);
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20718850U), ex, null);
					}
					catch (Exception ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
					}
				}
			}
			return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.ServerError);
		}

		// Token: 0x060147E2 RID: 83938 RVA: 0x007EEB54 File Offset: 0x007ECD54
		internal static SPSpotlightResult RemoveFromSpotlight(SPView view, int itemId, SPResourcePath folderPath, int maxSpotlightItemsPerFolder, bool forceDefaultCategory)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemoveFromSpotlight", TaggingUtilities.ReserveTag(17365013U), TaggingUtilities.ReserveTag(17365014U), TaggingUtilities.ReserveTag(17365015U), SPLogType.Engagement, null))
				{
					try
					{
						if (!SpotlightUtility.VerifyArguments(view, itemId, folderPath, spreliabilityMonitor, TaggingUtilities.ReserveTag(17365016U), "RemoveFromSpotlight"))
						{
							return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.InvalidArgument);
						}
						int num;
						SPFolder spfolder = SpotlightUtility.ParseFolderPath(view, folderPath, out num, spreliabilityMonitor, TaggingUtilities.ReserveTag(17883985U), TaggingUtilities.ReserveTag(17883986U), TaggingUtilities.ReserveTag(17883987U), "RemoveFromSpotlight");
						if (spfolder == null)
						{
							return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.FolderDoesNotExist);
						}
						SpotlightInfo spotlightInfo = new SpotlightInfo(view.SpotlightInfo);
						bool flag;
						Dictionary<int, List<int>> categoryFolderIdsFromSpotlightInfo = SpotlightUtility.GetCategoryFolderIdsFromSpotlightInfo(view, spotlightInfo, forceDefaultCategory, out flag);
						if (categoryFolderIdsFromSpotlightInfo.Count == 0)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365017U), "RemoveFromSpotlight: View has no spotlight", null);
							return SpotlightUtility.RenderSpotlightInfo(spotlightInfo, num, SPSpotlightResultCode.ItemNotInSpotlight, flag);
						}
						if (!categoryFolderIdsFromSpotlightInfo.ContainsKey(num))
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365018U), "RemoveFromSpotlight: Folder not in spotlight", null);
							return SpotlightUtility.RenderSpotlightInfo(spotlightInfo, num, SPSpotlightResultCode.ItemNotInSpotlight, flag);
						}
						int num2 = categoryFolderIdsFromSpotlightInfo[num].RemoveAll(new Predicate<int>(itemId.Equals));
						if (num2 <= 0)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365019U), "RemoveFromSpotlight: Item not in spotlight", null);
							return SpotlightUtility.RenderSpotlightInfo(spotlightInfo, num, SPSpotlightResultCode.ItemNotInSpotlight, flag);
						}
						SPSpotlightResultCode spspotlightResultCode;
						List<int> list = SpotlightUtility.PruneSingleSpotlightFolder(view, spfolder, -1, categoryFolderIdsFromSpotlightInfo[num], maxSpotlightItemsPerFolder, flag, out spspotlightResultCode);
						categoryFolderIdsFromSpotlightInfo[num] = list;
						bool flag2 = list.Count == 0;
						SpotlightUtility.PruneSpotlightFolders(view, categoryFolderIdsFromSpotlightInfo, flag2);
						view.SpotlightInfo = spotlightInfo.ToString();
						view.Update();
						spreliabilityMonitor.Success(null);
						return SpotlightUtility.RenderSpotlightInfo(spotlightInfo, num, spspotlightResultCode, flag);
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17365021U), ex, null);
					}
					catch (Exception ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
					}
				}
			}
			return SpotlightUtility.RenderSpotlightError(SPSpotlightResultCode.ServerError);
		}

		// Token: 0x060147E3 RID: 83939 RVA: 0x007EEDC0 File Offset: 0x007ECFC0
		internal static string GenerateSpotlightQueryViewXml(ICollection<int> itemIds, string prefix, string suffix)
		{
			StringBuilder stringBuilder = new StringBuilder(prefix, itemIds.Count * 35);
			foreach (int num in itemIds)
			{
				stringBuilder.Append("<Value Type = \"Integer\">");
				stringBuilder.Append(num);
				stringBuilder.Append("</Value>");
			}
			stringBuilder.Append(suffix);
			return stringBuilder.ToString();
		}

		// Token: 0x060147E4 RID: 83940 RVA: 0x007EEE40 File Offset: 0x007ED040
		internal static List<int> ParseSpotlightFolderItemIds(string viewSpotlightInfo, int folderId, bool recursiveView)
		{
			if (SPKillSwitch.IsActivated(SpotlightUtility.SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
			{
				Dictionary<int, string> dictionary;
				return SpotlightUtility.ParseSpotlightFolders(viewSpotlightInfo, folderId, out dictionary);
			}
			SpotlightInfo spotlightInfo = new SpotlightInfo(viewSpotlightInfo);
			if (recursiveView)
			{
				if (!spotlightInfo.recursiveFolderIds.ContainsKey(folderId))
				{
					return null;
				}
				return spotlightInfo.recursiveFolderIds[folderId];
			}
			else
			{
				if (!spotlightInfo.defaultFolderIds.ContainsKey(folderId))
				{
					return null;
				}
				return spotlightInfo.defaultFolderIds[folderId];
			}
		}

		// Token: 0x060147E5 RID: 83941 RVA: 0x007EEEB0 File Offset: 0x007ED0B0
		internal static bool IsViewRecursive(SPView view)
		{
			return view.Scope == SPViewScope.Recursive || view.Scope == SPViewScope.RecursiveAll;
		}

		// Token: 0x060147E6 RID: 83942 RVA: 0x007EEEC8 File Offset: 0x007ED0C8
		private static SPFolder ParseFolderPath(SPView view, SPResourcePath folderPath, out int folderId, SPReliabilityMonitor monitor, uint badWebPrefixFailureTab, uint folderDNEFailureTag, uint folderInWrongListFailureTag, string label)
		{
			folderId = 0;
			SPFolder spfolder = null;
			if (SPResourcePath.IsNullOrEmpty(folderPath))
			{
				spfolder = view.ParentList.RootFolder;
			}
			else
			{
				try
				{
					spfolder = view.ParentList.ParentWeb.GetFolder(folderPath);
				}
				catch (ArgumentException ex)
				{
					monitor.UnexpectedFailure(badWebPrefixFailureTab, ex, null);
					return null;
				}
			}
			if (spfolder == null || !spfolder.Exists)
			{
				monitor.UnexpectedFailure(folderDNEFailureTag, label + ": folder does not exist", null);
				return null;
			}
			if (spfolder.ParentListId != view.ParentList.ID || spfolder.ParentWeb.Site.ID != view.ParentList.ParentWeb.Site.ID)
			{
				monitor.UnexpectedFailure(folderInWrongListFailureTag, label + ": folder not in current view's list", null);
				return null;
			}
			SPListItem item = spfolder.Item;
			if (item != null)
			{
				folderId = item.ID;
			}
			return spfolder;
		}

		// Token: 0x060147E7 RID: 83943 RVA: 0x007EEFB8 File Offset: 0x007ED1B8
		private static List<int> ParseSpotlightFolders(string viewSpotlightInfo, int targetFolderId, out Dictionary<int, string> otherFolders)
		{
			otherFolders = new Dictionary<int, string>();
			List<int> list = null;
			if (!string.IsNullOrEmpty(viewSpotlightInfo))
			{
				if (!SPKillSwitch.IsActivated(SpotlightUtility.ParseSpotlightFoldersHandleCategoriesGuid, "11/4/2016", "ParseSpotlightFoldersHandleCategories"))
				{
					string[] array = viewSpotlightInfo.Split(new char[] { '$' });
					foreach (string text in array)
					{
						if (!string.IsNullOrEmpty(text) && text[0] == '|')
						{
							viewSpotlightInfo = text;
							break;
						}
					}
				}
				string[] array3 = viewSpotlightInfo.Split(new char[] { '|' });
				foreach (string text2 in array3)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						int num = text2.IndexOf('=');
						int num2;
						if (num > 0 && num + 1 < text2.Length && int.TryParse(text2.Substring(0, num), out num2) && num2 >= 0 && !otherFolders.ContainsKey(num2))
						{
							otherFolders.Add(num2, text2);
						}
					}
				}
			}
			if (otherFolders.ContainsKey(targetFolderId))
			{
				string text3 = otherFolders[targetFolderId];
				int num3 = text3.IndexOf('=');
				if (num3 > 0)
				{
					list = new List<int>();
					string[] array5 = text3.Substring(num3 + 1).Split(new char[] { ';' });
					for (int k = 0; k < array5.Length; k++)
					{
						int num4;
						if (int.TryParse(array5[k], out num4) && num4 >= 0)
						{
							list.Add(num4);
						}
					}
				}
				otherFolders.Remove(targetFolderId);
			}
			return list;
		}

		// Token: 0x060147E8 RID: 83944 RVA: 0x007EF148 File Offset: 0x007ED348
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

		// Token: 0x060147E9 RID: 83945 RVA: 0x007EF248 File Offset: 0x007ED448
		private static ISet<int> GetSpotlightItemIdsFromDatabase(SPView view, ICollection<int> itemIds, int maxItems, SPFolder folder, bool recursiveView)
		{
			string text = "<View><Query><Where><In><FieldRef Name=\"ID\" /><Values>";
			if (recursiveView)
			{
				text = "<View Scope=\"RecursiveAll\"><Query><Where><In><FieldRef Name=\"ID\" /><Values>";
			}
			string text2 = SpotlightUtility.GenerateSpotlightQueryViewXml(itemIds, text, string.Format(CultureInfo.InvariantCulture, "</Values></In></Where></Query><ViewFields><FieldRef Name=\"ID\"/></ViewFields><RowLimit Paged=\"TRUE\">{0}</RowLimit></View>", new object[] { maxItems }));
			SPQuery spquery = new SPQuery();
			spquery.Folder = folder;
			spquery.ViewXml = text2;
			SPListItemCollection items;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				items = view.ParentList.GetItems(spquery);
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				hashSet.Add(splistItem.ID);
			}
			return hashSet;
		}

		// Token: 0x060147EA RID: 83946 RVA: 0x007EF33C File Offset: 0x007ED53C
		private static ISet<int> GetSpotlightFolderIdsFromDatabase(SPView view, IEnumerable<int> itemIds)
		{
			HashSet<int> hashSet = new HashSet<int>();
			HashSet<int> hashSet2 = new HashSet<int>();
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				foreach (int num in itemIds)
				{
					hashSet.Add(num);
					if (hashSet.Count >= 500)
					{
						SpotlightUtility.PerformIncrementalFolderIdQuery(view, 500, hashSet, hashSet2);
						hashSet.Clear();
					}
				}
				if (hashSet.Count > 0)
				{
					SpotlightUtility.PerformIncrementalFolderIdQuery(view, 500, hashSet, hashSet2);
				}
			}
			return hashSet2;
		}

		// Token: 0x060147EB RID: 83947 RVA: 0x007EF3F4 File Offset: 0x007ED5F4
		private static void PerformIncrementalFolderIdQuery(SPView view, int maxItems, ISet<int> queryIds, ISet<int> foundIdSet)
		{
			string text = SpotlightUtility.GenerateSpotlightQueryViewXml(queryIds, "<View><Query><Where><In><FieldRef Name=\"ID\" /><Values>", string.Format(CultureInfo.InvariantCulture, "</Values></In></Where></Query><ViewFields><FieldRef Name=\"ID\"/></ViewFields><RowLimit Paged=\"TRUE\">{0}</RowLimit></View>", new object[] { maxItems }));
			SPQuery spquery = new SPQuery();
			spquery.ViewXml = text;
			SPListItemCollection items = view.ParentList.GetItems(spquery);
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				foundIdSet.Add(splistItem.ID);
			}
		}

		// Token: 0x060147EC RID: 83948 RVA: 0x007EF4A0 File Offset: 0x007ED6A0
		private static string PruneSingleSpotlightFolderDeprecated(SPView view, SPFolder folder, int folderId, int newItemId, List<int> itemIds, int maxSpotlightItemsPerFolder, out SPSpotlightResultCode errorCode)
		{
			string text = string.Empty;
			errorCode = SPSpotlightResultCode.Success;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PruneSingleSpotlightFolderDeprecated", TaggingUtilities.ReserveTag(20718851U), TaggingUtilities.ReserveTag(20718852U), TaggingUtilities.ReserveTag(20718853U), SPLogType.Engagement, null))
			{
				try
				{
					if (itemIds.Count == 0)
					{
						spreliabilityMonitor.Success(null);
						return string.Empty;
					}
					ISet<int> spotlightItemIdsFromDatabase = SpotlightUtility.GetSpotlightItemIdsFromDatabase(view, itemIds, maxSpotlightItemsPerFolder + 1, folder, false);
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
					foreach (int num in itemIds)
					{
						if (spotlightItemIdsFromDatabase.Contains(num) && (!flag || num != newItemId))
						{
							list.Add(num.ToString(CultureInfo.InvariantCulture));
						}
					}
					bool flag2 = false;
					if (list.Count > maxSpotlightItemsPerFolder)
					{
						list.RemoveRange(maxSpotlightItemsPerFolder, list.Count - maxSpotlightItemsPerFolder);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718854U), "PruneSingleSpotlightFolderDeprecated: too many items returned from DB", null);
						flag2 = true;
					}
					else if (errorCode == SPSpotlightResultCode.ItemDoesNotExist)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20718855U), "PruneSingleSpotlightFolderDeprecated: item DoesNotExist", null);
						flag2 = true;
					}
					else if (errorCode == SPSpotlightResultCode.TooManyItems)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20718856U), "PruneSingleSpotlightFolderDeprecated: too many items", null);
						flag2 = true;
					}
					if (list.Count == 0)
					{
						text = string.Empty;
					}
					else
					{
						text = folderId.ToString(CultureInfo.InvariantCulture) + '=' + string.Join(';'.ToString(CultureInfo.InvariantCulture), list.ToArray());
					}
					if (!flag2)
					{
						spreliabilityMonitor.Success(null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					if (errorCode == SPSpotlightResultCode.Success)
					{
						errorCode = SPSpotlightResultCode.ServerError;
					}
					throw;
				}
			}
			return text;
		}

		// Token: 0x060147ED RID: 83949 RVA: 0x007EF6CC File Offset: 0x007ED8CC
		private static List<int> PruneSingleSpotlightFolder(SPView view, SPFolder folder, int newItemId, List<int> itemIds, int maxSpotlightItemsPerFolder, bool recursiveView, out SPSpotlightResultCode errorCode)
		{
			errorCode = SPSpotlightResultCode.Success;
			List<int> list = new List<int>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PruneSingleSpotlightFolder", TaggingUtilities.ReserveTag(17365022U), TaggingUtilities.ReserveTag(17365023U), TaggingUtilities.ReserveTag(17365024U), SPLogType.Engagement, null))
			{
				try
				{
					if (itemIds.Count == 0)
					{
						spreliabilityMonitor.Success(null);
						return list;
					}
					ISet<int> spotlightItemIdsFromDatabase = SpotlightUtility.GetSpotlightItemIdsFromDatabase(view, itemIds, maxSpotlightItemsPerFolder + 1, folder, recursiveView);
					bool flag = spotlightItemIdsFromDatabase.Count > maxSpotlightItemsPerFolder;
					if (newItemId >= 0 && !spotlightItemIdsFromDatabase.Contains(newItemId))
					{
						errorCode = SPSpotlightResultCode.ItemDoesNotExist;
					}
					else if (flag)
					{
						errorCode = SPSpotlightResultCode.TooManyItems;
					}
					foreach (int num in itemIds)
					{
						if (spotlightItemIdsFromDatabase.Contains(num) && (!flag || num != newItemId))
						{
							list.Add(num);
						}
					}
					bool flag2 = false;
					if (list.Count > maxSpotlightItemsPerFolder)
					{
						list.RemoveRange(maxSpotlightItemsPerFolder, list.Count - maxSpotlightItemsPerFolder);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365026U), "PruneSingleSpotlightFolder: too many items returned from DB", null);
						flag2 = true;
					}
					else if (errorCode == SPSpotlightResultCode.ItemDoesNotExist)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17365027U), "PruneSingleSpotlightFolder: item DoesNotExist", null);
						flag2 = true;
					}
					else if (errorCode == SPSpotlightResultCode.TooManyItems)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17365056U), "PruneSingleSpotlightFolder: too many items", null);
						flag2 = true;
					}
					if (!flag2)
					{
						spreliabilityMonitor.Success(null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					if (errorCode == SPSpotlightResultCode.Success)
					{
						errorCode = SPSpotlightResultCode.ServerError;
					}
					throw;
				}
			}
			return list;
		}

		// Token: 0x060147EE RID: 83950 RVA: 0x007EF898 File Offset: 0x007EDA98
		private static string PruneSpotlightFoldersDeprecated(SPView view, Dictionary<int, string> folderIds, bool allowDatabaseQuery)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (folderIds.Count > 0)
			{
				if (!allowDatabaseQuery || folderIds.Count <= 400)
				{
					using (Dictionary<int, string>.KeyCollection.Enumerator enumerator = folderIds.Keys.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							int num = enumerator.Current;
							stringBuilder.Append('|');
							stringBuilder.Append(folderIds[num]);
						}
						goto IL_00D7;
					}
				}
				ISet<int> spotlightFolderIdsFromDatabase = SpotlightUtility.GetSpotlightFolderIdsFromDatabase(view, folderIds.Keys);
				if (folderIds.ContainsKey(0))
				{
					spotlightFolderIdsFromDatabase.Add(0);
				}
				foreach (int num2 in folderIds.Keys)
				{
					if (spotlightFolderIdsFromDatabase.Contains(num2))
					{
						stringBuilder.Append('|');
						stringBuilder.Append(folderIds[num2]);
					}
				}
				IL_00D7:
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('|');
					return stringBuilder.ToString();
				}
			}
			return null;
		}

		// Token: 0x060147EF RID: 83951 RVA: 0x007EF9B4 File Offset: 0x007EDBB4
		private static void PruneSpotlightFolders(SPView view, Dictionary<int, List<int>> folderIds, bool allowDatabaseQuery)
		{
			if (folderIds.Count > 0)
			{
				if (!allowDatabaseQuery || folderIds.Count <= 400)
				{
					return;
				}
				ISet<int> spotlightFolderIdsFromDatabase = SpotlightUtility.GetSpotlightFolderIdsFromDatabase(view, folderIds.Keys);
				if (folderIds.ContainsKey(0))
				{
					spotlightFolderIdsFromDatabase.Add(0);
				}
				foreach (int num in folderIds.Keys)
				{
					if (!spotlightFolderIdsFromDatabase.Contains(num))
					{
						folderIds.Remove(num);
					}
				}
			}
		}

		// Token: 0x060147F0 RID: 83952 RVA: 0x007EFA4C File Offset: 0x007EDC4C
		private static SPSpotlightResult RenderSpotlightInfo(SPView view, int folderId, SPSpotlightResultCode resultCode)
		{
			string spotlightInfo = view.SpotlightInfo;
			if (!string.IsNullOrEmpty(spotlightInfo))
			{
				return new SPSpotlightResult(resultCode, SpotlightUtility.ParseSpotlightFolderItemIds(spotlightInfo, folderId, false));
			}
			return new SPSpotlightResult(resultCode, new List<int>());
		}

		// Token: 0x060147F1 RID: 83953 RVA: 0x007EFA84 File Offset: 0x007EDC84
		private static SPSpotlightResult RenderSpotlightInfo(SpotlightInfo spotlightInfo, int folderId, SPSpotlightResultCode resultCode, bool recursiveView)
		{
			Dictionary<int, List<int>> dictionary = (recursiveView ? spotlightInfo.recursiveFolderIds : spotlightInfo.defaultFolderIds);
			if (dictionary.ContainsKey(folderId))
			{
				return new SPSpotlightResult(resultCode, dictionary[folderId]);
			}
			return new SPSpotlightResult(resultCode, new List<int>());
		}

		// Token: 0x060147F2 RID: 83954 RVA: 0x007EFAC5 File Offset: 0x007EDCC5
		private static SPSpotlightResult RenderSpotlightError(SPSpotlightResultCode resultCode)
		{
			return new SPSpotlightResult(resultCode, null);
		}

		// Token: 0x060147F3 RID: 83955 RVA: 0x007EFACE File Offset: 0x007EDCCE
		private static Dictionary<int, List<int>> GetCategoryFolderIdsFromSpotlightInfo(SPView view, SpotlightInfo spotlightInfo, bool forceDefaultCategory, out bool recursiveView)
		{
			if (!forceDefaultCategory && SpotlightUtility.IsViewRecursive(view))
			{
				recursiveView = true;
				return spotlightInfo.recursiveFolderIds;
			}
			recursiveView = false;
			return spotlightInfo.defaultFolderIds;
		}

		// Token: 0x0400D63E RID: 54846
		internal const int DEFAULT_MAX_SPOTLIGHT_ITEMS_PER_FOLDER = 3;

		// Token: 0x0400D63F RID: 54847
		private const int maxSpotlightFoldersPerQuery = 500;

		// Token: 0x0400D640 RID: 54848
		private const int folderPruningFolderThreshold = 400;

		// Token: 0x0400D641 RID: 54849
		private const char spotlightFolderDelimiter = '|';

		// Token: 0x0400D642 RID: 54850
		private const char spotlightFolderItemSplitter = '=';

		// Token: 0x0400D643 RID: 54851
		private const char spotlightItemDelimiter = ';';

		// Token: 0x0400D644 RID: 54852
		private const char spotlightCategoryDelimiter = '$';

		// Token: 0x0400D645 RID: 54853
		private const string spotlightInfoItemIdsQueryPrefixRecursive = "<View Scope=\"RecursiveAll\"><Query><Where><In><FieldRef Name=\"ID\" /><Values>";

		// Token: 0x0400D646 RID: 54854
		private const string spotlightInfoItemIdsQueryPrefix = "<View><Query><Where><In><FieldRef Name=\"ID\" /><Values>";

		// Token: 0x0400D647 RID: 54855
		private const string spotlightInfoItemIdsQuerySuffix = "</Values></In></Where></Query><ViewFields><FieldRef Name=\"ID\"/></ViewFields><RowLimit Paged=\"TRUE\">{0}</RowLimit></View>";

		// Token: 0x0400D648 RID: 54856
		internal static readonly Guid SpotlightMethodsHandleCategoriesGuid = new Guid("A629378A-2A67-410B-B8B5-63B3B8A9A5A9");

		// Token: 0x0400D649 RID: 54857
		private static readonly Guid ParseSpotlightFoldersHandleCategoriesGuid = new Guid("339ACC20-7FBF-44B8-A621-8FD0A2B18C0B");
	}
}
