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

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "NewsUtility", ServerTypeId = "e7c27b43-ebf7-40f1-a1c8-ac694c10a0ea", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
public static class SPNewsUtility
{
	private delegate SPNewsItemMetadata RetrieveObjectByUrlMethod(SPSite site, SPWeb web, string url);

	private static class SPNewsUtilityProperties
	{
		internal const string ListTitle = "SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR";

		internal const string ColumnTitleName = "Title";

		internal static readonly SPNewsFieldInfo ColumnCaption = new SPNewsFieldInfo("{46EC1D42-C35C-4B38-B31F-5077B0484E8A}", "NewsCaption", SPFieldType.Note);

		internal static readonly SPNewsFieldInfo ColumnPictureUrl = new SPNewsFieldInfo("{57DB1416-3D80-4F2A-A253-672BB1513717}", "NewsPictureUrl", SPFieldType.URL);

		internal static readonly SPNewsFieldInfo ColumnPictureUrl2 = new SPNewsFieldInfo("{89674E8A-8A32-404E-B883-7E5FCB15326A}", "NewsPictureUrl2", SPFieldType.Note);

		internal static readonly SPNewsFieldInfo ColumnType = new SPNewsFieldInfo("{4E126558-6BB5-450A-BC6A-D422427B4408}", "NewsType", SPFieldType.Integer);

		internal static readonly SPNewsFieldInfo ColumnSiteId = new SPNewsFieldInfo("{72F13E57-CB9B-4811-8377-7FDB30992D1D}", "NewsSiteId", SPFieldType.Guid);

		internal static readonly SPNewsFieldInfo ColumnWebId = new SPNewsFieldInfo("{74C90918-5F50-4FA1-AA62-D2915ED5C2E1}", "NewsWebId", SPFieldType.Guid);

		internal static readonly SPNewsFieldInfo ColumnUniqueId = new SPNewsFieldInfo("{0EC10EA3-B2CE-4359-8EF1-5F2741EC3756}", "NewsUniqueId", SPFieldType.Guid);

		internal static readonly SPNewsFieldInfo ColumnUrl = new SPNewsFieldInfo("{C6792752-263F-48CF-89F8-9366E9F1B24F}", "NewsUrl", SPFieldType.URL);

		internal static readonly SPNewsFieldInfo ColumnUrl2 = new SPNewsFieldInfo("{9776F974-CEC5-4A8F-9D4E-1CB2A158A053}", "NewsUrl2", SPFieldType.Note);

		internal static readonly SPNewsFieldInfo ColumnFileExtension = new SPNewsFieldInfo("{5F47F3A0-C38C-419C-8C90-CF3AFEE3E574}", "NewsFileExtension", SPFieldType.Text);

		internal static readonly SPNewsFieldInfo ColumnProgId = new SPNewsFieldInfo("{7D5D25AA-D376-47EC-81AB-5115D88E3D9C}", "NewsProgId", SPFieldType.Text);

		internal static readonly SPNewsFieldInfo ColumnFlags = new SPNewsFieldInfo("{3FD4F7A4-6680-430F-8D50-6E07FB7D40B1}", "NewsFlags", SPFieldType.Integer);

		internal static readonly SPNewsFieldInfo ColumnBackupPictureUrl = new SPNewsFieldInfo("{9ED497AB-FD1B-40DD-87A5-A936D636481D}", "NewsBackupPictureUrl", SPFieldType.Note);

		internal static readonly SPNewsFieldInfo ColumnPictureAltText = new SPNewsFieldInfo("{DCCDA5D5-5FC8-497C-B5D4-25B027DB2305}", "NewsPictureAltText", SPFieldType.Text);

		internal static readonly SPNewsFieldInfo ColumnProperties = new SPNewsFieldInfo("{8E5DA12D-A6B3-4161-B4FD-015FD55FF96D}", "NewsProperties", SPFieldType.Note);

		internal static readonly SPNewsFieldInfo[] AllNewsCustomColumns3 = new SPNewsFieldInfo[13]
		{
			ColumnCaption, ColumnPictureUrl2, ColumnType, ColumnSiteId, ColumnWebId, ColumnUniqueId, ColumnUrl2, ColumnFileExtension, ColumnProgId, ColumnFlags,
			ColumnBackupPictureUrl, ColumnPictureAltText, ColumnProperties
		};

		internal static readonly SPNewsFieldInfo[] AllNewsCustomColumns2 = new SPNewsFieldInfo[10] { ColumnCaption, ColumnPictureUrl2, ColumnType, ColumnSiteId, ColumnWebId, ColumnUniqueId, ColumnUrl2, ColumnFileExtension, ColumnProgId, ColumnFlags };
	}

	private struct SPNewsFieldInfo
	{
		private const string format = "<Field ID=\"{0}\" Name=\"{1}\" StaticName=\"{1}\" DisplayName=\"{1}\" Type=\"{2}\" Sortable=\"FALSE\" />";

		private string name;

		private SPFieldType type;

		private Guid id;

		internal Guid Id => id;

		internal string Name => name;

		internal SPNewsFieldInfo(string id, string name, SPFieldType type)
		{
			this.id = Guid.Parse(id);
			this.name = name;
			this.type = type;
		}

		internal string ToXml()
		{
			return string.Format(CultureInfo.InvariantCulture, "<Field ID=\"{0}\" Name=\"{1}\" StaticName=\"{1}\" DisplayName=\"{1}\" Type=\"{2}\" Sortable=\"FALSE\" />", new object[3]
			{
				id.ToString(),
				name,
				type.ToString()
			});
		}
	}

	private const int MAX_NEWS_LENGTH = 100;

	private const string DEFAULT_ITEM_TITLE = "A36BC69D43DF4E41950F10FF1ACAD942";

	private const string DEFAULT_ITEM_URL = "https://go.microsoft.com/fwlink/p/?linkid=827067";

	private static readonly Guid RETRIEVE_LISTS_KILL_SWITCH_GUID = new Guid("de8e5afb-bca6-4f94-9fc9-81ff43c0650d");

	private static readonly Guid ENSURE_LIST_KILL_SWITCH_GUID = new Guid("645b100a-ef24-492a-bb88-cbc0af2822a9");

	private static readonly Guid CREATE_OR_UPDATE_KILL_SWITCH_GUID = new Guid("e2fec7ac-13ec-49e1-a2ae-24ca01f9efef");

	private static readonly Guid DELETE_KILL_SWITCH_GUID = new Guid("36828405-5512-43fa-a413-a000f45262c1");

	private static readonly Guid GET_METADATA_KILL_SWITCH_GUID = new Guid("84fd23ca-8fd2-412a-aa1d-7ed7ee291f56");

	private static readonly Guid SUPPORT_POUNTPERCENT_GUID = new Guid("23E69B19-6D6D-4AE1-AB84-7856EB7D3B58");

	private static readonly Guid SUPPORT_EXTRA_FIELDS_GUID = new Guid("e67d43c1-7fa3-4e52-b77f-033ef82debf9");

	private static readonly RetrieveObjectByUrlMethod[] MetadataRetrievalMethods = new RetrieveObjectByUrlMethod[3] { GetListOrFolderByUrl, GetFileOrListItemByUrl, GetFileByWOPIFrameUrl };

	private static bool SupportPoundPercent
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SUPPORT_POUNTPERCENT_GUID, "11/30/2016", "Support PoundPercent for News") && SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash);
			}
			return false;
		}
	}

	internal static SPList EnsureList(SPWeb web, bool allowCreate)
	{
		return EnsureList(web, allowCreate, allowCreateDefaultItem: true);
	}

	private static SPList EnsureList(SPWeb web, bool allowCreate, bool allowCreateDefaultItem)
	{
		if (!SPKillSwitch.IsActivated(ENSURE_LIST_KILL_SWITCH_GUID, "09/08/2016", "SPNewsEnsureListKillSwitch"))
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
			{
				using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.EnsureList", TaggingUtilities.ReserveTag(18686174u), TaggingUtilities.ReserveTag(18686175u), TaggingUtilities.ReserveTag(18686176u)))
				{
					bool allowUnsafeUpdates = false;
					try
					{
						allowUnsafeUpdates = web.AllowUnsafeUpdates;
						web.AllowUnsafeUpdates = true;
						SPList listAndEnsureColumns = GetListAndEnsureColumns(web, allowCreate, allowCreateDefaultItem);
						sPReliabilityMonitor.Success();
						return listAndEnsureColumns;
					}
					catch (FileNotFoundException ex)
					{
						if (allowCreate)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18737187u), ex);
						}
						else
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18737216u), ex);
						}
						throw;
					}
					catch (Exception ex2)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686177u), ex2);
						throw;
					}
					finally
					{
						web.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
			}
			throw new SPExperimentalFeatureException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "CreateOrUpdateNewsItem", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static int CreateOrUpdateNewsItem(SPNewsItem itemData, int afterItemId)
	{
		bool failureLogged = false;
		bool flag = false;
		if (!SPKillSwitch.IsActivated(CREATE_OR_UPDATE_KILL_SWITCH_GUID, "09/08/2016", "SPNewsCreateOrUpdateNewsItemKillSwitch"))
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
			{
				using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.CreateOrUpdateNewsItem", TaggingUtilities.ReserveTag(18737217u), TaggingUtilities.ReserveTag(18737218u), TaggingUtilities.ReserveTag(18737219u)))
				{
					try
					{
						ThrowIfNoContextWeb(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18737220u), "SPNewsUtility.CreateOrUpdateNewsItem", out failureLogged);
						if (itemData == null)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18737221u), "SPNewsUtility.CreateOrUpdateNewsItem: Argument null exception");
							failureLogged = true;
							throw new ArgumentNullException();
						}
						SPList newsList;
						SPListItem sPListItem;
						if (itemData.itemId <= 0)
						{
							SPReliabilityMonitorBase.WriteUsageTag(19988673u, "SPNewsUtility.CreateOrUpdateNewsItem: Create");
							newsList = SPContext.Current.Web.GetNewsList(allowCreate: true);
							sPListItem = newsList.AddItem();
						}
						else
						{
							SPReliabilityMonitorBase.WriteUsageTag(19988674u, "SPNewsUtility.CreateOrUpdateNewsItem: Update");
							flag = true;
							newsList = SPContext.Current.Web.GetNewsList(allowCreate: true);
							try
							{
								sPListItem = newsList.GetItemById(itemData.itemId);
							}
							catch (ArgumentException)
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18737226u), "SPNewsUtility.CreateOrUpdateNewsItem: attempted update on non-existent item");
								failureLogged = true;
								throw new FileNotFoundException();
							}
						}
						sPListItem[SPNewsUtilityProperties.ColumnPictureUrl2.Name] = itemData.pictureUrl;
						sPListItem[SPNewsUtilityProperties.ColumnUrl2.Name] = itemData.url;
						if (!SPKillSwitch.IsActivated(SUPPORT_EXTRA_FIELDS_GUID, "1/25/2017", "SupportExtraFields"))
						{
							sPListItem[SPNewsUtilityProperties.ColumnBackupPictureUrl.Name] = itemData.backupPictureUrl;
							sPListItem[SPNewsUtilityProperties.ColumnPictureAltText.Name] = itemData.pictureAltText;
							sPListItem[SPNewsUtilityProperties.ColumnProperties.Name] = itemData.properties;
						}
						sPListItem[SPNewsUtilityProperties.ColumnCaption.Name] = itemData.caption;
						sPListItem["Title"] = itemData.title;
						sPListItem[SPNewsUtilityProperties.ColumnType.Name] = (int)itemData.newsType;
						sPListItem[SPNewsUtilityProperties.ColumnSiteId.Name] = itemData.siteId;
						sPListItem[SPNewsUtilityProperties.ColumnWebId.Name] = itemData.webId;
						sPListItem[SPNewsUtilityProperties.ColumnUniqueId.Name] = itemData.uniqueId;
						sPListItem[SPNewsUtilityProperties.ColumnFileExtension.Name] = itemData.fileExtension;
						sPListItem[SPNewsUtilityProperties.ColumnProgId.Name] = itemData.progId;
						if (!flag)
						{
							sPListItem[SPNewsUtilityProperties.ColumnFlags.Name] = 0;
						}
						sPListItem.Update();
						int iD = sPListItem.ID;
						if (!flag || afterItemId != 0)
						{
							Exception ex2 = null;
							SPSpotlightResult sPSpotlightResult = AddToSpotlight(newsList, iD, afterItemId);
							switch (sPSpotlightResult.ResultCode)
							{
							case SPSpotlightResultCode.Success:
								sPReliabilityMonitor.Success();
								return iD;
							case SPSpotlightResultCode.TooManyItems:
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19239907u), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.TooManyItems");
								ex2 = new InvalidOperationException();
								break;
							case SPSpotlightResultCode.FolderDoesNotExist:
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239936u), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.FolderDoesNotExist");
								break;
							case SPSpotlightResultCode.ItemDoesNotExist:
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239937u), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.ItemDoesNotExist");
								break;
							case SPSpotlightResultCode.ItemNotInSpotlight:
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239938u), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.ItemNotInSpotlight");
								break;
							case SPSpotlightResultCode.InvalidArgument:
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239939u), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.InvalidArgument");
								break;
							case SPSpotlightResultCode.ServerError:
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19239940u), "SPNewsUtility.CreateOrUpdateNewsItem: SPSpotlightResultCode.ServerError");
								break;
							}
							if (!flag)
							{
								sPListItem.Delete();
							}
							failureLogged = true;
							if (ex2 != null)
							{
								throw ex2;
							}
							throw new SPException();
						}
						sPReliabilityMonitor.Success();
						return iD;
					}
					catch (Exception ex3)
					{
						if (!failureLogged)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18737227u), ex3);
						}
						throw;
					}
				}
			}
			throw new SPExperimentalFeatureException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "DeleteNewsItem", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static void DeleteNewsItem(int itemId)
	{
		bool failureLogged = false;
		if (!SPKillSwitch.IsActivated(DELETE_KILL_SWITCH_GUID, "09/08/2016", "SPNewsUtilityDeleteNewsItemKillSwitch"))
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight))
			{
				using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.DeleteNewsItem", TaggingUtilities.ReserveTag(19249032u), TaggingUtilities.ReserveTag(19249033u), TaggingUtilities.ReserveTag(19249034u)))
				{
					try
					{
						ThrowIfNoContextWeb(sPReliabilityMonitor, TaggingUtilities.ReserveTag(19249035u), "SPNewsUtility.DeleteNewsItem", out failureLogged);
						SPList newsList;
						try
						{
							newsList = SPContext.Current.Web.GetNewsList(allowCreate: false);
						}
						catch (FileNotFoundException)
						{
							try
							{
								EnsureList(SPContext.Current.Web, allowCreate: true, allowCreateDefaultItem: false);
							}
							catch (Exception ex2)
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20027341u), ex2);
								failureLogged = true;
								throw;
							}
							if (!failureLogged)
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20027342u), "SPNewsUtility.DeleteNewsItem: List created, default item not created");
							}
							return;
						}
						if (itemId <= 0)
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19249036u), "SPNewsUtility.DeleteNewsItem: non-positive itemId");
							failureLogged = true;
							throw new ArgumentOutOfRangeException();
						}
						SPListItem itemById;
						try
						{
							itemById = newsList.GetItemById(itemId);
						}
						catch (ArgumentException)
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19249038u), "SPNewsUtility.DeleteNewsItem: attempted delete on non-existent item");
							failureLogged = true;
							RemoveFromSpotlight(newsList, itemId);
							throw new FileNotFoundException();
						}
						itemById.Delete();
						SPSpotlightResult sPSpotlightResult = RemoveFromSpotlight(newsList, itemId);
						switch (sPSpotlightResult.ResultCode)
						{
						case SPSpotlightResultCode.Success:
							sPReliabilityMonitor.Success();
							return;
						case SPSpotlightResultCode.TooManyItems:
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249039u), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.TooManyItems");
							break;
						case SPSpotlightResultCode.FolderDoesNotExist:
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249040u), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.FolderDoesNotExist");
							break;
						case SPSpotlightResultCode.ItemDoesNotExist:
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249041u), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.ItemDoesNotExist");
							break;
						case SPSpotlightResultCode.ItemNotInSpotlight:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19249042u), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.ItemNotInSpotlight");
							break;
						case SPSpotlightResultCode.InvalidArgument:
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249043u), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.InvalidArgument");
							break;
						case SPSpotlightResultCode.ServerError:
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249044u), "SPNewsUtility.DeleteNewsItem: SPSpotlightResultCode.ServerError");
							break;
						}
						failureLogged = true;
						throw new SPException();
					}
					catch (Exception ex4)
					{
						if (!failureLogged)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19249045u), ex4);
						}
						throw;
					}
				}
			}
			throw new SPExperimentalFeatureException();
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "GetMetadataForUrl", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static SPNewsItemMetadata GetMetadataForUrl(string url, bool useContextWeb)
	{
		bool failureLogged = false;
		if (!SPKillSwitch.IsActivated(GET_METADATA_KILL_SWITCH_GUID, "09/08/2016", "SPNewsUtilityGetMetadataForUrlKillSwitch"))
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.GetMetadataForUrl", TaggingUtilities.ReserveTag(18686178u), TaggingUtilities.ReserveTag(18686179u), TaggingUtilities.ReserveTag(18686208u)))
			{
				try
				{
					if (string.IsNullOrEmpty(url))
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686209u), "SPNewsUtility.GetMetadataForUrl: missing url");
						failureLogged = true;
						throw new ArgumentException();
					}
					SPNewsItemMetadata sPNewsItemMetadata = null;
					if (useContextWeb)
					{
						SPUserEngagement.WriteLog("SPNewsUtility_GetMetadataForUrl_USE_CONTEXT_WEB");
						ThrowIfNoContextWeb(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18686210u), "SPNewsUtility.GetMetadataForUrl", out failureLogged);
						sPNewsItemMetadata = TryRetrieveObject(SPContext.Current.Web.Site, SPContext.Current.Web, url);
					}
					else
					{
						using SPSite sPSite = new SPSite(url);
						using SPWeb sPWeb = sPSite.OpenWeb();
						if (ShortcutLink.IsSameSubscriptionAsContext(sPSite))
						{
							SPUserEngagement.WriteLog("SPNewsUtility_GetMetadataForUrl_INTERNAL_URL");
							if (!sPWeb.Exists)
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686211u), string.Format(CultureInfo.InvariantCulture, "Invalid SPWeb: {0}", new object[1] { url }));
								return new SPNewsItemMetadata(url);
							}
							sPNewsItemMetadata = TryRetrieveObject(sPSite, sPWeb, url);
						}
						else
						{
							SPUserEngagement.WriteLog("SPNewsUtility_GetMetadataForUrl_EXTERNAL_URL");
						}
					}
					if (sPNewsItemMetadata == null)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686212u), string.Format(CultureInfo.InvariantCulture, "Could not find sharepoint object at url: {0}", new object[1] { url }));
						return new SPNewsItemMetadata(url);
					}
					sPReliabilityMonitor.Success();
					return sPNewsItemMetadata;
				}
				catch (FileNotFoundException ex)
				{
					if (!failureLogged)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686213u), ex);
					}
					return new SPNewsItemMetadata(url);
				}
				catch (UriFormatException ex2)
				{
					if (!failureLogged)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686214u), ex2);
					}
					return new SPNewsItemMetadata(url);
				}
				catch (Exception ex3)
				{
					if (ex3.HResult != -2147024690)
					{
						if (!failureLogged)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686215u), ex3);
						}
						throw;
					}
					if (!failureLogged)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20480162u), ex3);
					}
					return new SPNewsItemMetadata(url);
				}
			}
		}
		throw new SPExperimentalFeatureException();
	}

	private static SPNewsItemMetadata TryRetrieveObject(SPSite site, SPWeb web, string url)
	{
		if (!SPKillSwitch.IsActivated(RETRIEVE_LISTS_KILL_SWITCH_GUID, "08/16/2016", "SPNewsUtilityRetrieveListsKillSwitch"))
		{
			RetrieveObjectByUrlMethod[] metadataRetrievalMethods = MetadataRetrievalMethods;
			foreach (RetrieveObjectByUrlMethod getMethod in metadataRetrievalMethods)
			{
				SPNewsItemMetadata sPNewsItemMetadata = TryRetrieveObjectUsing(site, web, url, getMethod);
				if (sPNewsItemMetadata != null)
				{
					return sPNewsItemMetadata;
				}
			}
			return null;
		}
		SPNewsItemMetadata sPNewsItemMetadata2 = TryRetrieveObjectUsing(site, web, url, GetFolderByUrl);
		if (sPNewsItemMetadata2 == null)
		{
			sPNewsItemMetadata2 = TryRetrieveObjectUsing(site, web, url, GetFileByUrl);
		}
		return sPNewsItemMetadata2;
	}

	private static SPNewsItemMetadata TryRetrieveObjectUsing(SPSite site, SPWeb web, string url, RetrieveObjectByUrlMethod getMethod)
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

	private static SPNewsItemMetadata GetFolderByUrl(SPSite site, SPWeb web, string url)
	{
		SPFolder sPFolder = ((!SupportPoundPercent) ? web.GetFolder(url) : web.GetFolder(SPResourcePath.FromNonCanonicalUrl(url)));
		if (sPFolder.Exists)
		{
			return new SPNewsItemMetadata(url, site.ID, web.ID, sPFolder.UniqueId, sPFolder.Name, SPNewsItemType.Folder, string.Empty, sPFolder.ProgID);
		}
		return null;
	}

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

	private static SPNewsItemMetadata GetListOrFolderByUrl(SPSite site, SPWeb web, string url)
	{
		SPFolder sPFolder = ((!SupportPoundPercent) ? web.GetFolder(url) : web.GetFolder(SPResourcePath.FromNonCanonicalUrl(url)));
		if (sPFolder.Exists)
		{
			SPList parentList = sPFolder.ParentList;
			Guid uniqueId = parentList.RootFolder.UniqueId;
			if (uniqueId == sPFolder.UniqueId)
			{
				SPNewsItemType newsType = SPNewsItemType.List;
				if (parentList.BaseTemplate == SPListTemplateType.DocumentLibrary || parentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					newsType = SPNewsItemType.DocumentLibrary;
				}
				return new SPNewsItemMetadata(url, site.ID, web.ID, parentList.ID, parentList.Title, newsType, string.Empty, string.Empty);
			}
			return new SPNewsItemMetadata(url, site.ID, web.ID, sPFolder.UniqueId, sPFolder.Name, SPNewsItemType.Folder, string.Empty, sPFolder.ProgID);
		}
		return null;
	}

	private static SPNewsItemMetadata GetFileOrListItemByUrl(SPSite site, SPWeb web, string url)
	{
		SPListItem sPListItem = ((!SupportPoundPercent) ? web.GetListItem(url) : web.GetListItem(SPResourcePath.FromNonCanonicalUrl(url)));
		if (sPListItem != null)
		{
			SPNewsItemMetadata sPNewsItemMetadata = TryGetFileMetadata(sPListItem.File, site, web, url);
			if (sPNewsItemMetadata != null)
			{
				return sPNewsItemMetadata;
			}
			string title = getTitle(sPListItem.Title, sPListItem.Name, sPListItem.DisplayName);
			return new SPNewsItemMetadata(url, site.ID, web.ID, sPListItem.UniqueId, title, SPNewsItemType.ListItem, string.Empty, string.Empty);
		}
		return null;
	}

	private static string getTitle(string title, string name, string displayName)
	{
		if (string.IsNullOrEmpty(title))
		{
			if (string.IsNullOrEmpty(displayName))
			{
				return name;
			}
			return displayName;
		}
		return title;
	}

	private static SPNewsItemMetadata TryGetFileMetadata(SPFile file, SPSite site, SPWeb web, string url)
	{
		if (file != null && file.Exists)
		{
			string title = getTitle(file.Title, file.Name, file.Item.DisplayName);
			string text = Path.GetExtension(file.Url);
			if (!string.IsNullOrEmpty(text))
			{
				text = text.ToUpperInvariant();
			}
			return new SPNewsItemMetadata(url, site.ID, web.ID, file.UniqueId, title, SPNewsItemType.File, text, file.ProgID);
		}
		return null;
	}

	private static SPNewsItemMetadata GetFileByWOPIFrameUrl(SPSite site, SPWeb web, string url)
	{
		SPFile fileByWOPIFrameUrl = web.GetFileByWOPIFrameUrl(url);
		return TryGetFileMetadata(fileByWOPIFrameUrl, site, web, url);
	}

	private static SPList GetListAndEnsureColumns(SPWeb web, bool allowCreate, bool allowCreateDefaultItem)
	{
		//IL_00c9: Expected O, but got Unknown
		bool flag = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.GetListAndEnsureColumns", TaggingUtilities.ReserveTag(18686216u), TaggingUtilities.ReserveTag(18686217u), TaggingUtilities.ReserveTag(18686218u));
		try
		{
			if (web == null || web.Lists == null)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "SPNewsUtility.GetListAndEnsureColumns: Either web or web.Lists is null. Web: {0}", new object[1] { (web == null) ? "[null]" : "[not null]" });
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686219u), message);
				flag = true;
				throw new InvalidOperationException();
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPList sPList = web.Lists.TryGetList("SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR");
				if (sPList == null)
				{
					if (!allowCreate)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686222u), "SPNewsUtility.GetListAndEnsureColumns: News List does not exist and allowCreate=false");
						flag = true;
						throw new FileNotFoundException();
					}
					Guid uniqueId;
					try
					{
						uniqueId = web.Lists.Add("SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR", string.Empty, SPListTemplateType.GenericList);
					}
					catch (MethodInvocationException ex)
					{
						MethodInvocationException ex2 = ex;
						sPList = web.Lists.TryGetList("SPNewsDECREDZRCDTBVSWEQBRBFVCYYRBTWCTR");
						if (sPList == null)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686220u), (Exception)(object)ex2);
							flag = true;
							throw;
						}
						EnsureAllListColumns(sPList);
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686221u), (Exception)(object)ex2);
						return sPList;
					}
					sPList = web.Lists.GetList(uniqueId, fetchMetadata: true);
					EnsureAllListColumns(sPList, isCreate: true);
					if (allowCreateDefaultItem && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.QuickLinksDefaultItem))
					{
						CreateDefaultNewsItem(web, sPList);
					}
				}
				else
				{
					EnsureAllListColumns(sPList);
				}
				sPReliabilityMonitor.Success();
				return sPList;
			}
		}
		catch (Exception ex3)
		{
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686223u), ex3);
			}
			throw;
		}
	}

	private static bool EnsureAllListColumns(SPList list, bool isCreate = false)
	{
		//IL_0095: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.EnsureAllListColumns", TaggingUtilities.ReserveTag(18686224u), TaggingUtilities.ReserveTag(18686225u), TaggingUtilities.ReserveTag(18686226u));
		try
		{
			bool flag = false;
			SPNewsFieldInfo[] array = (SPKillSwitch.IsActivated(SUPPORT_EXTRA_FIELDS_GUID, "1/25/2017", "SupportExtraFields") ? SPNewsUtilityProperties.AllNewsCustomColumns2 : SPNewsUtilityProperties.AllNewsCustomColumns3);
			SPNewsFieldInfo[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				SPNewsFieldInfo sPNewsFieldInfo = array2[i];
				if (!list.Fields.Contains(sPNewsFieldInfo.Id))
				{
					try
					{
						list.Fields.AddFieldAsXml(sPNewsFieldInfo.ToXml());
						flag = true;
					}
					catch (MethodInvocationException ex)
					{
						MethodInvocationException ex2 = ex;
						ULS.SendTraceTag(18686228u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPNewsUtility.EnsureAllListColumns: exception for field: {0}, ex: {1}", sPNewsFieldInfo.Name, ex2);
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
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686229u), "SPNewsUtility.EnsureAllListColumns: list was created.");
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18686230u), "SPNewsUtility.EnsureAllListColumns: columns were fixed.");
				}
				return true;
			}
			sPReliabilityMonitor.Success();
			return false;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18686231u), ex3);
			throw;
		}
	}

	private static void ThrowIfNoContextWeb(SPReliabilityMonitor monitor, uint tag, string monitorPrefix, out bool failureLogged)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "{0}: Either SPContext.Current or SPContext.Current.Web is null. SPContext.Current: {1}", new object[2]
			{
				monitorPrefix,
				(SPContext.Current == null) ? "[null]" : "[not null]"
			});
			monitor.UnexpectedFailure(tag, message);
			failureLogged = true;
			throw new InvalidOperationException();
		}
		failureLogged = false;
	}

	private static void CreateDefaultNewsItem(SPWeb web, SPList newsList)
	{
		bool flag = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPNewsUtility.CreateDefaultNewsItem", TaggingUtilities.ReserveTag(20027343u), TaggingUtilities.ReserveTag(20027344u), TaggingUtilities.ReserveTag(20027345u));
		try
		{
			SPListItem sPListItem = newsList.AddItem();
			sPListItem[SPNewsUtilityProperties.ColumnPictureUrl2.Name] = string.Empty;
			sPListItem[SPNewsUtilityProperties.ColumnUrl2.Name] = "https://go.microsoft.com/fwlink/p/?linkid=827067";
			sPListItem[SPNewsUtilityProperties.ColumnCaption.Name] = string.Empty;
			sPListItem["Title"] = "A36BC69D43DF4E41950F10FF1ACAD942";
			sPListItem[SPNewsUtilityProperties.ColumnType.Name] = 2;
			sPListItem[SPNewsUtilityProperties.ColumnSiteId.Name] = Guid.Empty;
			sPListItem[SPNewsUtilityProperties.ColumnWebId.Name] = Guid.Empty;
			sPListItem[SPNewsUtilityProperties.ColumnUniqueId.Name] = Guid.Empty;
			sPListItem[SPNewsUtilityProperties.ColumnFileExtension.Name] = string.Empty;
			sPListItem[SPNewsUtilityProperties.ColumnProgId.Name] = string.Empty;
			sPListItem[SPNewsUtilityProperties.ColumnFlags.Name] = 1;
			sPListItem.Update();
			SPSpotlightResult sPSpotlightResult = AddToSpotlight(newsList, sPListItem.ID, -1);
			SPSpotlightResultCode resultCode = sPSpotlightResult.ResultCode;
			if (resultCode == SPSpotlightResultCode.Success)
			{
				sPReliabilityMonitor.Success();
				return;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["resultCode"] = resultCode;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20027346u), string.Format(CultureInfo.InvariantCulture, "SPNewsUtility.CreateDefaultNewsItem: AddToSpotlightFailed: {0}", new object[1] { resultCode }), dictionary);
			flag = true;
			sPListItem.Delete();
		}
		catch (Exception ex)
		{
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20027347u), ex);
			}
		}
	}

	private static SPSpotlightResult AddToSpotlight(SPList newsList, int itemId, int afterItemId)
	{
		if (!SPKillSwitch.IsActivated(SpotlightUtility.SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
		{
			return SpotlightUtility.AddToSpotlight(newsList.DefaultView, itemId, null, afterItemId, 100, forceDefaultCategory: true);
		}
		return SpotlightUtility.AddToSpotlightDeprecated(newsList.DefaultView, itemId, null, afterItemId, 100);
	}

	private static SPSpotlightResult RemoveFromSpotlight(SPList newsList, int itemId)
	{
		if (!SPKillSwitch.IsActivated(SpotlightUtility.SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories"))
		{
			return SpotlightUtility.RemoveFromSpotlight(newsList.DefaultView, itemId, null, 100, forceDefaultCategory: true);
		}
		return SpotlightUtility.RemoveFromSpotlightDeprecated(newsList.DefaultView, itemId, null, 100);
	}
}
