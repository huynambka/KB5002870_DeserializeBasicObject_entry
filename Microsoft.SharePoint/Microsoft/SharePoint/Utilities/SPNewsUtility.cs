using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200207F RID: 8319
	[ClientCallableType(Name = "NewsUtility", ServerTypeId = "e7c27b43-ebf7-40f1-a1c8-ac694c10a0ea", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public static class SPNewsUtility
	{
		// Token: 0x06014746 RID: 83782 RVA: 0x007EB799 File Offset: 0x007E9999
		internal static SPList EnsureList(SPWeb web, bool allowCreate)
		{
			return SPNewsUtility.EnsureList(web, allowCreate, true);
		}

		// Token: 0x06014747 RID: 83783 RVA: 0x007EB7A4 File Offset: 0x007E99A4
		private static SPList EnsureList(SPWeb web, bool allowCreate, bool allowCreateDefaultItem)
		{
			if (!SPKillSwitch.IsActivated(SPNewsUtility.ENSURE_LIST_KILL_SWITCH_GUID, "09/08/2016", "SPNewsEnsureListKillSwitch"))
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.EnsureList", TaggingUtilities.ReserveTag(18686174U), TaggingUtilities.ReserveTag(18686175U), TaggingUtilities.ReserveTag(18686176U), SPLogType.Engagement, null))
					{
						bool flag = false;
						try
						{
							flag = web.AllowUnsafeUpdates;
							web.AllowUnsafeUpdates = true;
							SPList listAndEnsureColumns = SPNewsUtility.GetListAndEnsureColumns(web, allowCreate, allowCreateDefaultItem);
							spreliabilityMonitor.Success(null);
							return listAndEnsureColumns;
						}
						catch (FileNotFoundException ex)
						{
							if (allowCreate)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18737187U), ex, null);
							}
							else
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18737216U), ex, null);
							}
							throw;
						}
						catch (Exception ex2)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686177U), ex2, null);
							throw;
						}
						finally
						{
							web.AllowUnsafeUpdates = flag;
						}
					}
				}
				throw new SPExperimentalFeatureException();
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x06014748 RID: 83784 RVA: 0x007EB8D0 File Offset: 0x007E9AD0
		[ClientCallableMethod(Name = "CreateOrUpdateNewsItem", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static int CreateOrUpdateNewsItem(SPNewsItem itemData, int afterItemId)
		{
			bool flag = false;
			bool flag2 = false;
			if (!SPKillSwitch.IsActivated(SPNewsUtility.CREATE_OR_UPDATE_KILL_SWITCH_GUID, "09/08/2016", "SPNewsCreateOrUpdateNewsItemKillSwitch"))
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.CreateOrUpdateNewsItem", TaggingUtilities.ReserveTag(18737217U), TaggingUtilities.ReserveTag(18737218U), TaggingUtilities.ReserveTag(18737219U), SPLogType.Engagement, null))
					{
						try
						{
							SPNewsUtility.ThrowIfNoContextWeb(spreliabilityMonitor, TaggingUtilities.ReserveTag(18737220U), "SPNewsUtility.CreateOrUpdateNewsItem", out flag);
							if (itemData == null)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18737221U), "SPNewsUtility.CreateOrUpdateNewsItem: Argument null exception", null);
								flag = true;
								throw new ArgumentNullException();
							}
							SPList splist;
							SPListItem splistItem;
							if (itemData.itemId <= 0)
							{
								SPReliabilityMonitorBase.WriteUsageTag(19988673U, "SPNewsUtility.CreateOrUpdateNewsItem: Create", null, default(Guid), null, null);
								splist = SPContext.Current.Web.GetNewsList(true);
								splistItem = splist.AddItem();
							}
							else
							{
								SPReliabilityMonitorBase.WriteUsageTag(19988674U, "SPNewsUtility.CreateOrUpdateNewsItem: Update", null, default(Guid), null, null);
								flag2 = true;
								splist = SPContext.Current.Web.GetNewsList(true);
								try
								{
									splistItem = splist.GetItemById(itemData.itemId);
								}
								catch (ArgumentException)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18737226U), "SPNewsUtility.CreateOrUpdateNewsItem: attempted update on non-existent item", null);
									flag = true;
									throw new FileNotFoundException();
								}
							}
							splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnPictureUrl2.Name] = itemData.pictureUrl;
							splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnUrl2.Name] = itemData.url;
							if (!SPKillSwitch.IsActivated(SPNewsUtility.SUPPORT_EXTRA_FIELDS_GUID, "1/25/2017", "SupportExtraFields"))
							{
								splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnBackupPictureUrl.Name] = itemData.backupPictureUrl;
								splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnPictureAltText.Name] = itemData.pictureAltText;
								splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnProperties.Name] = itemData.properties;
							}
							splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnCaption.Name] = itemData.caption;
							splistItem["Title"] = itemData.title;
							splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnType.Name] = (int)itemData.newsType;
							splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnSiteId.Name] = itemData.siteId;
							splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnWebId.Name] = itemData.webId;
							splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnUniqueId.Name] = itemData.uniqueId;
							splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnFileExtension.Name] = itemData.fileExtension;
							splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnProgId.Name] = itemData.progId;
							if (!flag2)
							{
								splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnFlags.Name] = 0;
							}
							splistItem.Update();
							int id = splistItem.ID;
							if (flag2 && afterItemId == 0)
							{
								spreliabilityMonitor.Success(null);
								return id;
							}
							Exception ex = null;
							SPSpotlightResult spspotlightResult = SPNewsUtility.AddToSpotlight(splist, id, afterItemId);
							SPSpotlightResultCode resultCode = spspotlightResult.ResultCode;
							if (resultCode == SPSpotlightResultCode.Success)
							{
								spreliabilityMonitor.Success(null);
								return id;
							}
							if (resultCode == SPSpotlightResultCode.TooManyItems)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19239907U), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.TooManyItems", null);
								ex = new InvalidOperationException();
							}
							else if (resultCode == SPSpotlightResultCode.FolderDoesNotExist)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239936U), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.FolderDoesNotExist", null);
							}
							else if (resultCode == SPSpotlightResultCode.ItemDoesNotExist)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239937U), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.ItemDoesNotExist", null);
							}
							else if (resultCode == SPSpotlightResultCode.ItemNotInSpotlight)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239938U), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.ItemNotInSpotlight", null);
							}
							else if (resultCode == SPSpotlightResultCode.InvalidArgument)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239939U), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.InvalidArgument", null);
							}
							else if (resultCode == SPSpotlightResultCode.ServerError)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239940U), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.ServerError", null);
							}
							if (!flag2)
							{
								splistItem.Delete();
							}
							flag = true;
							if (ex != null)
							{
								throw ex;
							}
							throw new SPException();
						}
						catch (Exception ex2)
						{
							if (!flag)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18737227U), ex2, null);
							}
							throw;
						}
					}
				}
				throw new SPExperimentalFeatureException();
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x06014749 RID: 83785 RVA: 0x007EBD48 File Offset: 0x007E9F48
		[ClientCallableMethod(Name = "DeleteNewsItem", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void DeleteNewsItem(int itemId)
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(SPNewsUtility.DELETE_KILL_SWITCH_GUID, "09/08/2016", "SPNewsUtilityDeleteNewsItemKillSwitch"))
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.DeleteNewsItem", TaggingUtilities.ReserveTag(19249032U), TaggingUtilities.ReserveTag(19249033U), TaggingUtilities.ReserveTag(19249034U), SPLogType.Engagement, null))
					{
						try
						{
							SPNewsUtility.ThrowIfNoContextWeb(spreliabilityMonitor, TaggingUtilities.ReserveTag(19249035U), "SPNewsUtility.DeleteNewsItem", out flag);
							SPList newsList;
							try
							{
								newsList = SPContext.Current.Web.GetNewsList(false);
							}
							catch (FileNotFoundException)
							{
								try
								{
									SPNewsUtility.EnsureList(SPContext.Current.Web, true, false);
								}
								catch (Exception ex)
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20027341U), ex, null);
									flag = true;
									throw;
								}
								if (!flag)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20027342U), "SPNewsUtility.DeleteNewsItem: List created, default item not created", null);
								}
								return;
							}
							if (itemId <= 0)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19249036U), "SPNewsUtility.DeleteNewsItem: non-positive itemId", null);
								flag = true;
								throw new ArgumentOutOfRangeException();
							}
							SPListItem itemById;
							try
							{
								itemById = newsList.GetItemById(itemId);
							}
							catch (ArgumentException)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19249038U), "SPNewsUtility.DeleteNewsItem: attempted delete on non-existent item", null);
								flag = true;
								SPNewsUtility.RemoveFromSpotlight(newsList, itemId);
								throw new FileNotFoundException();
							}
							itemById.Delete();
							SPSpotlightResult spspotlightResult = SPNewsUtility.RemoveFromSpotlight(newsList, itemId);
							SPSpotlightResultCode resultCode = spspotlightResult.ResultCode;
							if (resultCode == SPSpotlightResultCode.Success)
							{
								spreliabilityMonitor.Success(null);
								return;
							}
							if (resultCode == SPSpotlightResultCode.TooManyItems)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249039U), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.TooManyItems", null);
							}
							else if (resultCode == SPSpotlightResultCode.FolderDoesNotExist)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249040U), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.FolderDoesNotExist", null);
							}
							else if (resultCode == SPSpotlightResultCode.ItemDoesNotExist)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249041U), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.ItemDoesNotExist", null);
							}
							else if (resultCode == SPSpotlightResultCode.ItemNotInSpotlight)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19249042U), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.ItemNotInSpotlight", null);
							}
							else if (resultCode == SPSpotlightResultCode.InvalidArgument)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249043U), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.InvalidArgument", null);
							}
							else if (resultCode == SPSpotlightResultCode.ServerError)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249044U), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.ServerError", null);
							}
							flag = true;
							throw new SPException();
						}
						catch (Exception ex2)
						{
							if (!flag)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249045U), ex2, null);
							}
							throw;
						}
					}
				}
				throw new SPExperimentalFeatureException();
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x0601474A RID: 83786 RVA: 0x007EC010 File Offset: 0x007EA210
		[ClientCallableMethod(Name = "GetMetadataForUrl", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static SPNewsItemMetadata GetMetadataForUrl(string url, bool useContextWeb)
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(SPNewsUtility.GET_METADATA_KILL_SWITCH_GUID, "09/08/2016", "SPNewsUtilityGetMetadataForUrlKillSwitch"))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.GetMetadataForUrl", TaggingUtilities.ReserveTag(18686178U), TaggingUtilities.ReserveTag(18686179U), TaggingUtilities.ReserveTag(18686208U), SPLogType.Engagement, null))
				{
					try
					{
						if (string.IsNullOrEmpty(url))
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686209U), "SPNewsUtility.GetMetadataForUrl: missing url", null);
							flag = true;
							throw new ArgumentException();
						}
						SPNewsItemMetadata spnewsItemMetadata = null;
						if (useContextWeb)
						{
							SPUserEngagement.WriteLog("SPNewsUtility_GetMetadataForUrl_USE_CONTEXT_WEB", null);
							SPNewsUtility.ThrowIfNoContextWeb(spreliabilityMonitor, TaggingUtilities.ReserveTag(18686210U), "SPNewsUtility.GetMetadataForUrl", out flag);
							spnewsItemMetadata = SPNewsUtility.TryRetrieveObject(SPContext.Current.Web.Site, SPContext.Current.Web, url);
						}
						else
						{
							using (SPSite spsite = new SPSite(url))
							{
								using (SPWeb spweb = spsite.OpenWeb())
								{
									if (ShortcutLink.IsSameSubscriptionAsContext(spsite))
									{
										SPUserEngagement.WriteLog("SPNewsUtility_GetMetadataForUrl_INTERNAL_URL", null);
										if (!spweb.Exists)
										{
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686211U), string.Format(CultureInfo.InvariantCulture, "Invalid SPWeb: {0}", new object[] { url }), null);
											return new SPNewsItemMetadata(url);
										}
										spnewsItemMetadata = SPNewsUtility.TryRetrieveObject(spsite, spweb, url);
									}
									else
									{
										SPUserEngagement.WriteLog("SPNewsUtility_GetMetadataForUrl_EXTERNAL_URL", null);
									}
								}
							}
						}
						if (spnewsItemMetadata == null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686212U), string.Format(CultureInfo.InvariantCulture, "Could not find sharepoint object at url: {0}", new object[] { url }), null);
							return new SPNewsItemMetadata(url);
						}
						spreliabilityMonitor.Success(null);
						return spnewsItemMetadata;
					}
					catch (FileNotFoundException ex)
					{
						if (!flag)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686213U), ex, null);
						}
						return new SPNewsItemMetadata(url);
					}
					catch (UriFormatException ex2)
					{
						if (!flag)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686214U), ex2, null);
						}
						return new SPNewsItemMetadata(url);
					}
					catch (Exception ex3)
					{
						if (ex3.HResult == -2147024690)
						{
							if (!flag)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20480162U), ex3, null);
							}
							return new SPNewsItemMetadata(url);
						}
						if (!flag)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686215U), ex3, null);
						}
						throw;
					}
				}
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x0601474B RID: 83787 RVA: 0x007EC2F0 File Offset: 0x007EA4F0
		private static SPNewsItemMetadata TryRetrieveObject(SPSite site, SPWeb web, string url)
		{
			if (!SPKillSwitch.IsActivated(SPNewsUtility.RETRIEVE_LISTS_KILL_SWITCH_GUID, "08/16/2016", "SPNewsUtilityRetrieveListsKillSwitch"))
			{
				foreach (SPNewsUtility.RetrieveObjectByUrlMethod retrieveObjectByUrlMethod in SPNewsUtility.MetadataRetrievalMethods)
				{
					SPNewsItemMetadata spnewsItemMetadata = SPNewsUtility.TryRetrieveObjectUsing(site, web, url, retrieveObjectByUrlMethod);
					if (spnewsItemMetadata != null)
					{
						return spnewsItemMetadata;
					}
				}
				return null;
			}
			SPNewsItemMetadata spnewsItemMetadata2 = SPNewsUtility.TryRetrieveObjectUsing(site, web, url, new SPNewsUtility.RetrieveObjectByUrlMethod(SPNewsUtility.GetFolderByUrl));
			if (spnewsItemMetadata2 == null)
			{
				spnewsItemMetadata2 = SPNewsUtility.TryRetrieveObjectUsing(site, web, url, new SPNewsUtility.RetrieveObjectByUrlMethod(SPNewsUtility.GetFileByUrl));
			}
			return spnewsItemMetadata2;
		}

		// Token: 0x0601474C RID: 83788 RVA: 0x007EC378 File Offset: 0x007EA578
		private static SPNewsItemMetadata TryRetrieveObjectUsing(SPSite site, SPWeb web, string url, SPNewsUtility.RetrieveObjectByUrlMethod getMethod)
		{
			try
			{
				return getMethod(site, web, url);
			}
			catch (Exception)
			{
			}
			return null;
		}

		// Token: 0x17006216 RID: 25110
		// (get) Token: 0x0601474D RID: 83789 RVA: 0x007EC3A8 File Offset: 0x007EA5A8
		private static bool SupportPoundPercent
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPNewsUtility.SUPPORT_POUNTPERCENT_GUID, "11/30/2016", "Support PoundPercent for News") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash);
			}
		}

		// Token: 0x0601474E RID: 83790 RVA: 0x007EC3D8 File Offset: 0x007EA5D8
		private static SPNewsItemMetadata GetFolderByUrl(SPSite site, SPWeb web, string url)
		{
			SPFolder spfolder;
			if (SPNewsUtility.SupportPoundPercent)
			{
				spfolder = web.GetFolder(SPResourcePath.FromNonCanonicalUrl(url));
			}
			else
			{
				spfolder = web.GetFolder(url);
			}
			if (spfolder.Exists)
			{
				return new SPNewsItemMetadata(url, site.ID, web.ID, spfolder.UniqueId, spfolder.Name, SPNewsItemType.Folder, string.Empty, spfolder.ProgID);
			}
			return null;
		}

		// Token: 0x0601474F RID: 83791 RVA: 0x007EC438 File Offset: 0x007EA638
		private static SPNewsItemMetadata GetFileByUrl(SPSite site, SPWeb web, string url)
		{
			SPFile fileByUrl = web.GetFileByUrl(url);
			if (fileByUrl.Exists)
			{
				string text = fileByUrl.Title;
				string name = fileByUrl.Name;
				if (string.IsNullOrEmpty(text))
				{
					text = fileByUrl.Item.DisplayName;
					if (string.IsNullOrEmpty(text))
					{
						text = name;
					}
				}
				string text2 = Path.GetExtension(fileByUrl.Url);
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = text2.ToUpperInvariant();
				}
				return new SPNewsItemMetadata(url, site.ID, web.ID, fileByUrl.UniqueId, text, SPNewsItemType.File, text2, fileByUrl.ProgID);
			}
			return null;
		}

		// Token: 0x06014750 RID: 83792 RVA: 0x007EC4C0 File Offset: 0x007EA6C0
		private static SPNewsItemMetadata GetListOrFolderByUrl(SPSite site, SPWeb web, string url)
		{
			SPFolder spfolder;
			if (SPNewsUtility.SupportPoundPercent)
			{
				spfolder = web.GetFolder(SPResourcePath.FromNonCanonicalUrl(url));
			}
			else
			{
				spfolder = web.GetFolder(url);
			}
			if (!spfolder.Exists)
			{
				return null;
			}
			SPList parentList = spfolder.ParentList;
			Guid uniqueId = parentList.RootFolder.UniqueId;
			if (uniqueId == spfolder.UniqueId)
			{
				SPNewsItemType spnewsItemType = SPNewsItemType.List;
				if (parentList.BaseTemplate == SPListTemplateType.DocumentLibrary || parentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					spnewsItemType = SPNewsItemType.DocumentLibrary;
				}
				return new SPNewsItemMetadata(url, site.ID, web.ID, parentList.ID, parentList.Title, spnewsItemType, string.Empty, string.Empty);
			}
			return new SPNewsItemMetadata(url, site.ID, web.ID, spfolder.UniqueId, spfolder.Name, SPNewsItemType.Folder, string.Empty, spfolder.ProgID);
		}

		// Token: 0x06014751 RID: 83793 RVA: 0x007EC588 File Offset: 0x007EA788
		private static SPNewsItemMetadata GetFileOrListItemByUrl(SPSite site, SPWeb web, string url)
		{
			SPListItem splistItem;
			if (SPNewsUtility.SupportPoundPercent)
			{
				splistItem = web.GetListItem(SPResourcePath.FromNonCanonicalUrl(url));
			}
			else
			{
				splistItem = web.GetListItem(url);
			}
			if (splistItem == null)
			{
				return null;
			}
			SPNewsItemMetadata spnewsItemMetadata = SPNewsUtility.TryGetFileMetadata(splistItem.File, site, web, url);
			if (spnewsItemMetadata != null)
			{
				return spnewsItemMetadata;
			}
			string title = SPNewsUtility.getTitle(splistItem.Title, splistItem.Name, splistItem.DisplayName);
			return new SPNewsItemMetadata(url, site.ID, web.ID, splistItem.UniqueId, title, SPNewsItemType.ListItem, string.Empty, string.Empty);
		}

		// Token: 0x06014752 RID: 83794 RVA: 0x007EC608 File Offset: 0x007EA808
		private static string getTitle(string title, string name, string displayName)
		{
			if (!string.IsNullOrEmpty(title))
			{
				return title;
			}
			if (string.IsNullOrEmpty(displayName))
			{
				return name;
			}
			return displayName;
		}

		// Token: 0x06014753 RID: 83795 RVA: 0x007EC620 File Offset: 0x007EA820
		private static SPNewsItemMetadata TryGetFileMetadata(SPFile file, SPSite site, SPWeb web, string url)
		{
			if (file != null && file.Exists)
			{
				string title = SPNewsUtility.getTitle(file.Title, file.Name, file.Item.DisplayName);
				string text = Path.GetExtension(file.Url);
				if (!string.IsNullOrEmpty(text))
				{
					text = text.ToUpperInvariant();
				}
				return new SPNewsItemMetadata(url, site.ID, web.ID, file.UniqueId, title, SPNewsItemType.File, text, file.ProgID);
			}
			return null;
		}

		// Token: 0x06014754 RID: 83796 RVA: 0x007EC694 File Offset: 0x007EA894
		private static SPNewsItemMetadata GetFileByWOPIFrameUrl(SPSite site, SPWeb web, string url)
		{
			SPFile fileByWOPIFrameUrl = web.GetFileByWOPIFrameUrl(url);
			return SPNewsUtility.TryGetFileMetadata(fileByWOPIFrameUrl, site, web, url);
		}

		// Token: 0x06014755 RID: 83797 RVA: 0x007EC6B4 File Offset: 0x007EA8B4
		private static SPList GetListAndEnsureColumns(SPWeb web, bool allowCreate, bool allowCreateDefaultItem)
		{
			bool flag = false;
			SPList splist2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.GetListAndEnsureColumns", TaggingUtilities.ReserveTag(18686216U), TaggingUtilities.ReserveTag(18686217U), TaggingUtilities.ReserveTag(18686218U), SPLogType.Engagement, null))
			{
				try
				{
					if (web == null || web.Lists == null)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "SPNewsUtility.GetListAndEnsureColumns: Either web or web.Lists is null. Web: {0}", new object[] { (web == null) ? "[null]" : "[not null]" });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686219U), text, null);
						flag = true;
						throw new InvalidOperationException();
					}
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						SPList splist = web.Lists.TryGetList("SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR");
						if (splist == null)
						{
							if (!allowCreate)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686222U), "SPNewsUtility.GetListAndEnsureColumns: News List does not exist and allowCreate=false", null);
								flag = true;
								throw new FileNotFoundException();
							}
							Guid guid;
							try
							{
								guid = web.Lists.Add("SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR", string.Empty, SPListTemplateType.GenericList);
							}
							catch (MethodInvocationException ex)
							{
								splist = web.Lists.TryGetList("SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR");
								if (splist == null)
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686220U), ex, null);
									flag = true;
									throw;
								}
								SPNewsUtility.EnsureAllListColumns(splist, false);
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686221U), ex, null);
								return splist;
							}
							splist = web.Lists.GetList(guid, true);
							SPNewsUtility.EnsureAllListColumns(splist, true);
							if (allowCreateDefaultItem && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.QuickLinksDefaultItem))
							{
								SPNewsUtility.CreateDefaultNewsItem(web, splist);
							}
						}
						else
						{
							SPNewsUtility.EnsureAllListColumns(splist, false);
						}
						spreliabilityMonitor.Success(null);
						splist2 = splist;
					}
				}
				catch (Exception ex2)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686223U), ex2, null);
					}
					throw;
				}
			}
			return splist2;
		}

		// Token: 0x06014756 RID: 83798 RVA: 0x007EC8D4 File Offset: 0x007EAAD4
		private static bool EnsureAllListColumns(SPList list, bool isCreate = false)
		{
			bool flag2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.EnsureAllListColumns", TaggingUtilities.ReserveTag(18686224U), TaggingUtilities.ReserveTag(18686225U), TaggingUtilities.ReserveTag(18686226U), SPLogType.Engagement, null))
			{
				try
				{
					bool flag = false;
					SPNewsUtility.SPNewsFieldInfo[] array;
					if (!SPKillSwitch.IsActivated(SPNewsUtility.SUPPORT_EXTRA_FIELDS_GUID, "1/25/2017", "SupportExtraFields"))
					{
						array = SPNewsUtility.SPNewsUtilityProperties.AllNewsCustomColumns3;
					}
					else
					{
						array = SPNewsUtility.SPNewsUtilityProperties.AllNewsCustomColumns2;
					}
					foreach (SPNewsUtility.SPNewsFieldInfo spnewsFieldInfo in array)
					{
						if (!list.Fields.Contains(spnewsFieldInfo.Id))
						{
							try
							{
								list.Fields.AddFieldAsXml(spnewsFieldInfo.ToXml());
								flag = true;
							}
							catch (MethodInvocationException ex)
							{
								ULS.SendTraceTag(18686228U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPNewsUtility.EnsureAllListColumns: exception for field: {0}, ex: {1}", new object[] { spnewsFieldInfo.Name, ex });
							}
						}
					}
					if (!list.Hidden)
					{
						list.Hidden = true;
						flag = true;
					}
					if (flag)
					{
						list.Update();
						if (isCreate)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686229U), "SPNewsUtility.EnsureAllListColumns: list was created.", null);
						}
						else
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686230U), "SPNewsUtility.EnsureAllListColumns: columns were fixed.", null);
						}
						flag2 = true;
					}
					else
					{
						spreliabilityMonitor.Success(null);
						flag2 = false;
					}
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686231U), ex2, null);
					throw;
				}
			}
			return flag2;
		}

		// Token: 0x06014757 RID: 83799 RVA: 0x007ECA84 File Offset: 0x007EAC84
		private static void ThrowIfNoContextWeb(SPReliabilityMonitor monitor, uint tag, string monitorPrefix, out bool failureLogged)
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}: Either SPContext.Current or SPContext.Current.Web is null. SPContext.Current: {1}", new object[]
				{
					monitorPrefix,
					(SPContext.Current == null) ? "[null]" : "[not null]"
				});
				monitor.UnexpectedFailure(tag, text, null);
				failureLogged = true;
				throw new InvalidOperationException();
			}
			failureLogged = false;
		}

		// Token: 0x06014758 RID: 83800 RVA: 0x007ECAEC File Offset: 0x007EACEC
		private static void CreateDefaultNewsItem(SPWeb web, SPList newsList)
		{
			bool flag = false;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.CreateDefaultNewsItem", TaggingUtilities.ReserveTag(20027343U), TaggingUtilities.ReserveTag(20027344U), TaggingUtilities.ReserveTag(20027345U), SPLogType.Engagement, null))
			{
				try
				{
					SPListItem splistItem = newsList.AddItem();
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnPictureUrl2.Name] = string.Empty;
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnUrl2.Name] = "https://go.microsoft.com/fwlink/p/?linkid=827067";
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnCaption.Name] = string.Empty;
					splistItem["Title"] = "A36BC69D43DF4E41950F10FF1ACAD942";
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnType.Name] = 2;
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnSiteId.Name] = Guid.Empty;
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnWebId.Name] = Guid.Empty;
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnUniqueId.Name] = Guid.Empty;
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnFileExtension.Name] = string.Empty;
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnProgId.Name] = string.Empty;
					splistItem[SPNewsUtility.SPNewsUtilityProperties.ColumnFlags.Name] = 1;
					splistItem.Update();
					SPSpotlightResult spspotlightResult = SPNewsUtility.AddToSpotlight(newsList, splistItem.ID, -1);
					SPSpotlightResultCode resultCode = spspotlightResult.ResultCode;
					if (resultCode == SPSpotlightResultCode.Success)
					{
						spreliabilityMonitor.Success(null);
					}
					else
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary["resultCode"] = resultCode;
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20027346U), string.Format(CultureInfo.InvariantCulture, "SPNewsUtility.CreateDefaultNewsItem: AddToSpotlightFailed: {0}", new object[] { resultCode }), dictionary);
						flag = true;
						splistItem.Delete();
					}
				}
				catch (Exception ex)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20027347U), ex, null);
					}
				}
			}
		}

		// Token: 0x06014759 RID: 83801 RVA: 0x007ECD28 File Offset: 0x007EAF28
		private static SPSpotlightResult AddToSpotlight(SPList newsList, int itemId, int afterItemId)
		{
			if (!SPKillSwitch.IsActivated(SpotlightUtility.SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
			{
				return SpotlightUtility.AddToSpotlight(newsList.DefaultView, itemId, null, afterItemId, 100, true);
			}
			return SpotlightUtility.AddToSpotlightDeprecated(newsList.DefaultView, itemId, null, afterItemId, 100);
		}

		// Token: 0x0601475A RID: 83802 RVA: 0x007ECD62 File Offset: 0x007EAF62
		private static SPSpotlightResult RemoveFromSpotlight(SPList newsList, int itemId)
		{
			if (!SPKillSwitch.IsActivated(SpotlightUtility.SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
			{
				return SpotlightUtility.RemoveFromSpotlight(newsList.DefaultView, itemId, null, 100, true);
			}
			return SpotlightUtility.RemoveFromSpotlightDeprecated(newsList.DefaultView, itemId, null, 100);
		}

		// Token: 0x0400D5D7 RID: 54743
		private const int MAX_NEWS_LENGTH = 100;

		// Token: 0x0400D5D8 RID: 54744
		private const string DEFAULT_ITEM_TITLE = "A36BC69D43DF4E41950F10FF1ACAD942";

		// Token: 0x0400D5D9 RID: 54745
		private const string DEFAULT_ITEM_URL = "https://go.microsoft.com/fwlink/p/?linkid=827067";

		// Token: 0x0400D5DA RID: 54746
		private static readonly Guid RETRIEVE_LISTS_KILL_SWITCH_GUID = new Guid("de8e5afb-bca6-4f94-9fc9-81ff43c0650d");

		// Token: 0x0400D5DB RID: 54747
		private static readonly Guid ENSURE_LIST_KILL_SWITCH_GUID = new Guid("645b100a-ef24-492a-bb88-cbc0af2822a9");

		// Token: 0x0400D5DC RID: 54748
		private static readonly Guid CREATE_OR_UPDATE_KILL_SWITCH_GUID = new Guid("e2fec7ac-13ec-49e1-a2ae-24ca01f9efef");

		// Token: 0x0400D5DD RID: 54749
		private static readonly Guid DELETE_KILL_SWITCH_GUID = new Guid("36828405-5512-43fa-a413-a000f45262c1");

		// Token: 0x0400D5DE RID: 54750
		private static readonly Guid GET_METADATA_KILL_SWITCH_GUID = new Guid("84fd23ca-8fd2-412a-aa1d-7ed7ee291f56");

		// Token: 0x0400D5DF RID: 54751
		private static readonly Guid SUPPORT_POUNTPERCENT_GUID = new Guid("23E69B19-6D6D-4AE1-AB84-7856EB7D3B58");

		// Token: 0x0400D5E0 RID: 54752
		private static readonly Guid SUPPORT_EXTRA_FIELDS_GUID = new Guid("e67d43c1-7fa3-4e52-b77f-033ef82debf9");

		// Token: 0x0400D5E1 RID: 54753
		private static readonly SPNewsUtility.RetrieveObjectByUrlMethod[] MetadataRetrievalMethods = new SPNewsUtility.RetrieveObjectByUrlMethod[]
		{
			new SPNewsUtility.RetrieveObjectByUrlMethod(SPNewsUtility.GetListOrFolderByUrl),
			new SPNewsUtility.RetrieveObjectByUrlMethod(SPNewsUtility.GetFileOrListItemByUrl),
			new SPNewsUtility.RetrieveObjectByUrlMethod(SPNewsUtility.GetFileByWOPIFrameUrl)
		};

		// Token: 0x02002080 RID: 8320
		// (Invoke) Token: 0x0601475D RID: 83805
		private delegate SPNewsItemMetadata RetrieveObjectByUrlMethod(SPSite site, SPWeb web, string url);

		// Token: 0x02002081 RID: 8321
		private static class SPNewsUtilityProperties
		{
			// Token: 0x0400D5E2 RID: 54754
			internal const string ListTitle = "SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR";

			// Token: 0x0400D5E3 RID: 54755
			internal const string ColumnTitleName = "Title";

			// Token: 0x0400D5E4 RID: 54756
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnCaption = new SPNewsUtility.SPNewsFieldInfo("{46EC1D42-C35C-4B38-B31F-5077B0484E8A}", "NewsCaption", SPFieldType.Note);

			// Token: 0x0400D5E5 RID: 54757
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnPictureUrl = new SPNewsUtility.SPNewsFieldInfo("{57DB1416-3D80-4F2A-A253-672BB1513717}", "NewsPictureUrl", SPFieldType.URL);

			// Token: 0x0400D5E6 RID: 54758
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnPictureUrl2 = new SPNewsUtility.SPNewsFieldInfo("{89674E8A-8A32-404E-B883-7E5FCB15326A}", "NewsPictureUrl2", SPFieldType.Note);

			// Token: 0x0400D5E7 RID: 54759
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnType = new SPNewsUtility.SPNewsFieldInfo("{4E126558-6BB5-450A-BC6A-D422427B4408}", "NewsType", SPFieldType.Integer);

			// Token: 0x0400D5E8 RID: 54760
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnSiteId = new SPNewsUtility.SPNewsFieldInfo("{72F13E57-CB9B-4811-8377-7FDB30992D1D}", "NewsSiteId", SPFieldType.Guid);

			// Token: 0x0400D5E9 RID: 54761
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnWebId = new SPNewsUtility.SPNewsFieldInfo("{74C90918-5F50-4FA1-AA62-D2915ED5C2E1}", "NewsWebId", SPFieldType.Guid);

			// Token: 0x0400D5EA RID: 54762
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnUniqueId = new SPNewsUtility.SPNewsFieldInfo("{0EC10EA3-B2CE-4359-8EF1-5F2741EC3756}", "NewsUniqueId", SPFieldType.Guid);

			// Token: 0x0400D5EB RID: 54763
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnUrl = new SPNewsUtility.SPNewsFieldInfo("{C6792752-263F-48CF-89F8-9366E9F1B24F}", "NewsUrl", SPFieldType.URL);

			// Token: 0x0400D5EC RID: 54764
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnUrl2 = new SPNewsUtility.SPNewsFieldInfo("{9776F974-CEC5-4A8F-9D4E-1CB2A158A053}", "NewsUrl2", SPFieldType.Note);

			// Token: 0x0400D5ED RID: 54765
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnFileExtension = new SPNewsUtility.SPNewsFieldInfo("{5F47F3A0-C38C-419C-8C90-CF3AFEE3E574}", "NewsFileExtension", SPFieldType.Text);

			// Token: 0x0400D5EE RID: 54766
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnProgId = new SPNewsUtility.SPNewsFieldInfo("{7D5D25AA-D376-47EC-81AB-5115D88E3D9C}", "NewsProgId", SPFieldType.Text);

			// Token: 0x0400D5EF RID: 54767
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnFlags = new SPNewsUtility.SPNewsFieldInfo("{3FD4F7A4-6680-430F-8D50-6E07FB7D40B1}", "NewsFlags", SPFieldType.Integer);

			// Token: 0x0400D5F0 RID: 54768
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnBackupPictureUrl = new SPNewsUtility.SPNewsFieldInfo("{9ED497AB-FD1B-40DD-87A5-A936D636481D}", "NewsBackupPictureUrl", SPFieldType.Note);

			// Token: 0x0400D5F1 RID: 54769
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnPictureAltText = new SPNewsUtility.SPNewsFieldInfo("{DCCDA5D5-5FC8-497C-B5D4-25B027DB2305}", "NewsPictureAltText", SPFieldType.Text);

			// Token: 0x0400D5F2 RID: 54770
			internal static readonly SPNewsUtility.SPNewsFieldInfo ColumnProperties = new SPNewsUtility.SPNewsFieldInfo("{8E5DA12D-A6B3-4161-B4FD-015FD55FF96D}", "NewsProperties", SPFieldType.Note);

			// Token: 0x0400D5F3 RID: 54771
			internal static readonly SPNewsUtility.SPNewsFieldInfo[] AllNewsCustomColumns3 = new SPNewsUtility.SPNewsFieldInfo[]
			{
				SPNewsUtility.SPNewsUtilityProperties.ColumnCaption,
				SPNewsUtility.SPNewsUtilityProperties.ColumnPictureUrl2,
				SPNewsUtility.SPNewsUtilityProperties.ColumnType,
				SPNewsUtility.SPNewsUtilityProperties.ColumnSiteId,
				SPNewsUtility.SPNewsUtilityProperties.ColumnWebId,
				SPNewsUtility.SPNewsUtilityProperties.ColumnUniqueId,
				SPNewsUtility.SPNewsUtilityProperties.ColumnUrl2,
				SPNewsUtility.SPNewsUtilityProperties.ColumnFileExtension,
				SPNewsUtility.SPNewsUtilityProperties.ColumnProgId,
				SPNewsUtility.SPNewsUtilityProperties.ColumnFlags,
				SPNewsUtility.SPNewsUtilityProperties.ColumnBackupPictureUrl,
				SPNewsUtility.SPNewsUtilityProperties.ColumnPictureAltText,
				SPNewsUtility.SPNewsUtilityProperties.ColumnProperties
			};

			// Token: 0x0400D5F4 RID: 54772
			internal static readonly SPNewsUtility.SPNewsFieldInfo[] AllNewsCustomColumns2 = new SPNewsUtility.SPNewsFieldInfo[]
			{
				SPNewsUtility.SPNewsUtilityProperties.ColumnCaption,
				SPNewsUtility.SPNewsUtilityProperties.ColumnPictureUrl2,
				SPNewsUtility.SPNewsUtilityProperties.ColumnType,
				SPNewsUtility.SPNewsUtilityProperties.ColumnSiteId,
				SPNewsUtility.SPNewsUtilityProperties.ColumnWebId,
				SPNewsUtility.SPNewsUtilityProperties.ColumnUniqueId,
				SPNewsUtility.SPNewsUtilityProperties.ColumnUrl2,
				SPNewsUtility.SPNewsUtilityProperties.ColumnFileExtension,
				SPNewsUtility.SPNewsUtilityProperties.ColumnProgId,
				SPNewsUtility.SPNewsUtilityProperties.ColumnFlags
			};
		}

		// Token: 0x02002082 RID: 8322
		private struct SPNewsFieldInfo
		{
			// Token: 0x06014761 RID: 83809 RVA: 0x007ED141 File Offset: 0x007EB341
			internal SPNewsFieldInfo(string id, string name, SPFieldType type)
			{
				this.id = Guid.Parse(id);
				this.name = name;
				this.type = type;
			}

			// Token: 0x06014762 RID: 83810 RVA: 0x007ED160 File Offset: 0x007EB360
			internal string ToXml()
			{
				return string.Format(CultureInfo.InvariantCulture, "<Field ID=\"{0}\" Name=\"{1}\" StaticName=\"{1}\" DisplayName=\"{1}\" Type=\"{2}\" Sortable=\"FALSE\" />", new object[]
				{
					this.id.ToString(),
					this.name,
					this.type.ToString()
				});
			}

			// Token: 0x17006217 RID: 25111
			// (get) Token: 0x06014763 RID: 83811 RVA: 0x007ED1B4 File Offset: 0x007EB3B4
			internal Guid Id
			{
				get
				{
					return this.id;
				}
			}

			// Token: 0x17006218 RID: 25112
			// (get) Token: 0x06014764 RID: 83812 RVA: 0x007ED1BC File Offset: 0x007EB3BC
			internal string Name
			{
				get
				{
					return this.name;
				}
			}

			// Token: 0x0400D5F5 RID: 54773
			private const string format = "<Field ID=\"{0}\" Name=\"{1}\" StaticName=\"{1}\" DisplayName=\"{1}\" Type=\"{2}\" Sortable=\"FALSE\" />";

			// Token: 0x0400D5F6 RID: 54774
			private string name;

			// Token: 0x0400D5F7 RID: 54775
			private SPFieldType type;

			// Token: 0x0400D5F8 RID: 54776
			private Guid id;
		}
	}
}
