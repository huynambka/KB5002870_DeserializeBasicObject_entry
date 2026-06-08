using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPMountPointManager
{
	private const int MountedFolderUrlsQueryLimit = 200;

	private const string IsFolderMountPointFieldName = "_mpIsFolder";

	internal const string MountPointSiteIdFieldName = "_mpSPSiteId";

	internal const string MountPointWebIdFieldName = "_mpSPWebId";

	internal const string MountPointItemUniqueIdFieldName = "_mpItemUniqueId";

	private const string MountPointLastKnownGoodUrlFieldName = "_mpLkgUrl";

	private static readonly string[] MountPointFields = new string[4] { "_mpSPSiteId", "_mpSPWebId", "_mpItemUniqueId", "_mpLkgUrl" };

	internal static void CreateMountPoint(SPFolder folder, string name, SPFolder targetFolder)
	{
		if (targetFolder == null)
		{
			ULS.SendTraceTag(6137378u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "Target folder can not be null.");
			throw new ArgumentNullException("targetFolder");
		}
		CreateMountPointInternal(folder, name, targetFolder.ParentWeb.Site.ID, targetFolder.ParentWeb.ID, targetFolder.UniqueId);
	}

	internal static void CreateMountPoint(SPFolder folder, string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
	{
		CreateMountPointInternal(folder, name, targetSiteId, targetWebId, targetUniqueId);
	}

	private static void CreateMountPointInternal(SPFolder folder, string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMountPointManager.CreateMountPointInternal", TaggingUtilities.ReserveTag(6137379u), TaggingUtilities.ReserveTag(6137408u), TaggingUtilities.ReserveTag(6137409u));
		ULS.SendTraceTag(6137410u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Creating a mount point. Folder [{0}] MountPointName [{1}] TargetSiteId [{2}] TargetWebId [{3}] TargeUniqueId [{4}]", (folder == null) ? "NULL" : folder.Url, name, targetSiteId, targetWebId, targetUniqueId);
		if (folder == null)
		{
			ArgumentNullException ex = new ArgumentNullException("folder");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137411u), ex);
			throw ex;
		}
		if (string.IsNullOrWhiteSpace(name))
		{
			ArgumentNullException ex2 = new ArgumentNullException("name");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137412u), ex2);
			throw ex2;
		}
		if (!TryGetMountedFolderInfo(targetSiteId, targetWebId, targetUniqueId, out var mountedFolderInfo))
		{
			InvalidOperationException ex3 = new InvalidOperationException("Cannot mount target folder.");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137413u), ex3);
			throw ex3;
		}
		try
		{
			if (!name.EndsWith(".url", StringComparison.OrdinalIgnoreCase))
			{
				name += ".url";
			}
			EnsureMountPointSchema(folder.ParentList);
			string serverUrl = folder.ParentWeb.Site.PrimaryUri.ToString();
			Uri uri = FormatMountPointRedirectUrl(serverUrl, targetSiteId, targetWebId, targetUniqueId);
			string text = SPHttpUtility.UrlPathEncode(uri.ToString(), allowHashParameter: false, encodeUnicodeCharacters: true, rfcCompliant: true);
			string s = "[InternetShortcut]\r\nURL=" + text + "\r\n";
			string uniqueFilename = folder.GetUniqueFilename(name, string.Empty, string.Empty);
			Hashtable hashtable = new Hashtable();
			hashtable["vti_filesorttype"] = 1;
			SPFile sPFile = folder.Files.Add(uniqueFilename, Encoding.UTF8.GetBytes(s), hashtable);
			SPListItem listItem = sPFile.GetListItem(MountPointFields);
			listItem["_mpIsFolder"] = true;
			listItem["_mpSPSiteId"] = targetSiteId;
			listItem["_mpSPWebId"] = targetWebId;
			listItem["_mpItemUniqueId"] = targetUniqueId;
			listItem["_mpLkgUrl"] = mountedFolderInfo.FolderUrl.ToString();
			listItem.Update();
			ULS.SendTraceTag(6137414u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Mount point created successfully.");
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex4)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex4);
			throw;
		}
	}

	internal static bool IsFolderMountPoint(SPListItem listItem)
	{
		if (!TryGetMountPointMetadata(listItem, out var targetIsFolderMountPoint, out var _, out var _, out var _))
		{
			return false;
		}
		return targetIsFolderMountPoint;
	}

	internal static bool TryGetMountPointInfo(SPListItem listItem, out SPMountPointInfo mountPointInfo)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMountPointManager.TryGetMountPointInfo", TaggingUtilities.ReserveTag(6137415u), TaggingUtilities.ReserveTag(6137416u), TaggingUtilities.ReserveTag(6137417u)))
		{
			try
			{
				if (TryGetMountPointMetadata(listItem, out var _, out var targetSiteId, out var targetWebId, out var targetItemUniqueId))
				{
					Uri redirectUrl = FormatMountPointRedirectUrl(listItem.Web.Site.Url, targetSiteId, targetWebId, targetItemUniqueId);
					string baseViewUrl = listItem.ParentList.ParentWeb.Site.MakeFullUrl(listItem.ParentList.DefaultViewUrl);
					Uri viewUrl = FormatMountPointViewUrl(baseViewUrl, targetSiteId, targetWebId, targetItemUniqueId);
					mountPointInfo = new SPMountPointInfo(listItem["BaseName"] as string, targetSiteId, targetWebId, targetItemUniqueId, redirectUrl, viewUrl);
					sPReliabilityMonitor.Success();
					return true;
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
			}
		}
		mountPointInfo = null;
		return false;
	}

	private static bool TryGetMountPointMetadata(SPListItem listItem, out bool targetIsFolderMountPoint, out Guid targetSiteId, out Guid targetWebId, out Guid targetItemUniqueId)
	{
		if (listItem != null)
		{
			try
			{
				if (listItem.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					object value = listItem.GetValue("_mpIsFolder", bThrowException: false);
					object value2 = listItem.GetValue("_mpSPSiteId", bThrowException: false);
					object value3 = listItem.GetValue("_mpSPWebId", bThrowException: false);
					object value4 = listItem.GetValue("_mpItemUniqueId", bThrowException: false);
					if (value4 != null && value3 != null && value4 != null)
					{
						targetIsFolderMountPoint = value != null && (bool)value;
						targetSiteId = new Guid((string)value2);
						targetWebId = new Guid((string)value3);
						targetItemUniqueId = new Guid((string)value4);
						return true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6137418u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "Error occured in TryGetMountPointMetadata. Logging exception and will silently continue.", ex);
			}
		}
		else
		{
			ULS.SendTraceTag(6137419u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.High, "List item is null.");
		}
		targetIsFolderMountPoint = false;
		targetSiteId = Guid.Empty;
		targetWebId = Guid.Empty;
		targetItemUniqueId = Guid.Empty;
		return false;
	}

	internal static bool TryGetMountedFolderInfo(SPMountPointInfo mountPointInfo, out SPMountedFolderInfo mountedFolderInfo)
	{
		if (mountPointInfo == null)
		{
			mountedFolderInfo = null;
			return false;
		}
		return TryGetMountedFolderInfo(mountPointInfo.SiteId, mountPointInfo.WebId, mountPointInfo.ItemUniqueId, out mountedFolderInfo);
	}

	private static bool TryGetMountedFolderInfo(SPListItem listItem, out SPMountedFolderInfo mountedFolderInfo)
	{
		if (TryGetMountPointMetadata(listItem, out var targetIsFolderMountPoint, out var targetSiteId, out var targetWebId, out var targetItemUniqueId) && targetIsFolderMountPoint)
		{
			return TryGetMountedFolderInfo(targetSiteId, targetWebId, targetItemUniqueId, out mountedFolderInfo);
		}
		mountedFolderInfo = null;
		return false;
	}

	internal static bool TryGetMountedFolderInfo(Guid targetSiteId, Guid targetWebId, Guid targetItemUniqueId, out SPMountedFolderInfo mountedFolderInfo)
	{
		mountedFolderInfo = null;
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMountPointManager.TryGetMountedFolderInfo", TaggingUtilities.ReserveTag(6137420u), TaggingUtilities.ReserveTag(6137421u), TaggingUtilities.ReserveTag(6137422u)))
		{
			try
			{
				sPSite = new SPSite(targetSiteId);
				sPWeb = sPSite.OpenWeb(targetWebId);
				if (sPWeb != null)
				{
					SPFolder folder = sPWeb.GetFolder(targetItemUniqueId);
					if (folder != null)
					{
						Uri webUrl = new Uri(folder.ParentWeb.Url);
						Uri folderUrl = new Uri(SPUrlUtility.CombineUrl(folder.ParentWeb.Url, folder.Url));
						Uri listViewUrl = new Uri(sPSite.MakeFullUrl(folder.ParentList.DefaultViewUrl));
						bool flag = false;
						mountedFolderInfo = new SPMountedFolderInfo(hasEditPermission: (folder.Item == null) ? folder.ParentList.DoesUserHavePermissions(SPBasePermissions.EditListItems) : folder.Item.DoesUserHavePermissions(SPBasePermissions.EditListItems), webUrl: webUrl, folderUrl: folderUrl, listViewUrl: listViewUrl, itemId: (folder.Item != null) ? folder.Item.ID : 0, listTemplateType: folder.ParentList.BaseTemplate);
						sPReliabilityMonitor.Success();
					}
				}
			}
			catch (Exception ex)
			{
				if (ex is FileNotFoundException)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137423u), ex);
				}
				else if (ex is DirectoryNotFoundException)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137424u), ex);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(ex);
				}
			}
			finally
			{
				if (sPWeb != null)
				{
					sPWeb.Dispose();
					sPWeb = null;
				}
				if (sPSite != null)
				{
					sPSite.Dispose();
					sPSite = null;
				}
			}
		}
		return mountedFolderInfo != null;
	}

	internal static IEnumerable<string> GetMountedFolderUrls(SPList list)
	{
		IEnumerable<string> enumerable = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMountPointManager.GetMountedFolderUrls", TaggingUtilities.ReserveTag(6137425u), TaggingUtilities.ReserveTag(6137426u), TaggingUtilities.ReserveTag(6137427u));
		try
		{
			enumerable = GetMountedFolderUrlsInternal(list);
			sPReliabilityMonitor.Success();
			return enumerable;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	private static IEnumerable<string> GetMountedFolderUrlsInternal(SPList list)
	{
		if (list == null)
		{
			ULS.SendTraceTag(6137428u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "List can not be null.");
			throw new ArgumentNullException("list");
		}
		if (!ContainsMountPointSchema(list))
		{
			ULS.SendTraceTag(6137429u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.High, "Can not return mounted folders. List do not contain mount point schema ListTitle [{0}] ListUrl [{1}].", list.Title, list.ParentWeb.ServerRelativeUrl + list.RootFolder.Url);
			yield break;
		}
		string isFolderMountPointInternalName = list.Fields["_mpIsFolder"].InternalName;
		string lastKnownGoodUrlInternalName = list.Fields["_mpLkgUrl"].InternalName;
		SPListItemCollection listItems = list.GetItems(new SPQuery
		{
			Query = "<Where><Eq><FieldRef Name='" + isFolderMountPointInternalName + "'/><Value Type=\"Boolean\">1</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID'/></OrderBy>",
			ViewFields = "<FieldRef Name='" + lastKnownGoodUrlInternalName + "'/>",
			ViewAttributes = "Scope=\"Recursive\"",
			RowLimit = 200u
		});
		foreach (SPListItem listItem in listItems)
		{
			if (listItem == null || listItem.FileSystemObjectType != SPFileSystemObjectType.File)
			{
				continue;
			}
			object targetLastKnownGoodUrlObject = listItem.GetValue("_mpLkgUrl", bThrowException: false);
			if (targetLastKnownGoodUrlObject != null)
			{
				SPFieldUrlValue targetLastKnownGoodUrlFieldValue = new SPFieldUrlValue((string)targetLastKnownGoodUrlObject);
				if (targetLastKnownGoodUrlFieldValue != null)
				{
					yield return targetLastKnownGoodUrlFieldValue.Url;
				}
			}
		}
	}

	internal static bool TryRefreshLastKnownGoodUrl(SPListItem listItem)
	{
		bool result = false;
		if (TryGetMountPointMetadata(listItem, out var targetIsFolderMountPoint, out var targetSiteId, out var targetWebId, out var targetItemUniqueId) && targetIsFolderMountPoint)
		{
			string text = null;
			if (TryGetMountedFolderInfo(targetSiteId, targetWebId, targetItemUniqueId, out var mountedFolderInfo) && null != mountedFolderInfo.FolderUrl)
			{
				text = mountedFolderInfo.FolderUrl.OriginalString;
			}
			string strA = null;
			object value = listItem.GetValue("_mpLkgUrl", bThrowException: false);
			if (value != null)
			{
				SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue((string)value);
				if (sPFieldUrlValue != null)
				{
					strA = sPFieldUrlValue.Url;
				}
			}
			if (string.CompareOrdinal(strA, text) != 0)
			{
				listItem["_mpLkgUrl"] = text;
				listItem.Update();
				result = true;
			}
		}
		return result;
	}

	private static bool ContainsMountPointSchema(SPList list)
	{
		if (!list.Fields.ContainsField("_mpIsFolder"))
		{
			return false;
		}
		if (!list.Fields.ContainsField("_mpSPSiteId"))
		{
			return false;
		}
		if (!list.Fields.ContainsField("_mpSPWebId"))
		{
			return false;
		}
		if (!list.Fields.ContainsField("_mpItemUniqueId"))
		{
			return false;
		}
		if (!list.Fields.ContainsField("_mpLkgUrl"))
		{
			return false;
		}
		return true;
	}

	private static void EnsureMountPointSchema(SPList list)
	{
		if (list == null)
		{
			ULS.SendTraceTag(6137430u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "List can not be null.");
			throw new ArgumentNullException("list");
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			EnsureMetadataField(list, SPFieldType.Boolean.ToString(), "_mpIsFolder", isIndexed: true);
			EnsureMetadataField(list, SPFieldType.Guid.ToString(), "_mpSPSiteId");
			EnsureMetadataField(list, SPFieldType.Guid.ToString(), "_mpSPWebId");
			EnsureMetadataField(list, SPFieldType.Guid.ToString(), "_mpItemUniqueId");
			EnsureMetadataField(list, SPFieldType.URL.ToString(), "_mpLkgUrl", isIndexed: false, isReadOnly: false);
		});
	}

	private static void EnsureMetadataField(SPList list, string fieldType, string fieldName, bool isIndexed = false, bool isReadOnly = true)
	{
		if (list == null)
		{
			ULS.SendTraceTag(6137431u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "List can not be null.");
			throw new ArgumentNullException("list");
		}
		try
		{
			if (!list.Fields.ContainsField(fieldName))
			{
				ULS.SendTraceTag(6137432u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Adding Field [{0}] Type [{1}] to ListTitle [{2}] ListUrl [{3}].", fieldName, fieldType, list.Title, list.ParentWeb.ServerRelativeUrl + list.RootFolder.Url);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<Field");
				stringBuilder.Append(" DisplayName=\"" + SPHttpUtility.XmlValueEncode(fieldName) + "\"");
				stringBuilder.Append(" Type=\"" + SPHttpUtility.XmlValueEncode(fieldType) + "\"");
				stringBuilder.Append(" Name=\"" + SPHttpUtility.XmlValueEncode(fieldName) + "\"");
				stringBuilder.Append(" Indexed=\"" + (isIndexed ? "TRUE" : "FALSE") + "\"");
				stringBuilder.Append(" Required=\"FALSE\"");
				stringBuilder.Append(" Hidden=\"TRUE\"");
				stringBuilder.Append(" ReadOnlyField=\"" + (isReadOnly ? "TRUE" : "FALSE") + "\"");
				stringBuilder.Append(" ShowInEditForm=\"FALSE\"");
				stringBuilder.Append(" ShowInDisplayForm=\"FALSE\"");
				stringBuilder.Append(" />");
				list.Fields.AddFieldAsXml(stringBuilder.ToString());
			}
			else
			{
				ULS.SendTraceTag(6137433u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Field already exists Title [{0}] Type [{1}] in ListTitle [{2}] ListUrl [{3}].", fieldName, fieldType, list.Title, list.ParentWeb.ServerRelativeUrl + list.RootFolder.Url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6137434u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "Unexpected error occured while ensuring metadata field.", ex);
			throw;
		}
	}

	private static Uri FormatMountPointRedirectUrl(string serverUrl, Guid targetSiteId, Guid targetWebId, Guid targetItemUniqueId)
	{
		string additionalNodes = SPUtility.ContextLayoutsFolder + "/mountpoint.aspx";
		string text = SPUrlUtility.CombineUrl(serverUrl, additionalNodes);
		string uriString = string.Format(CultureInfo.InvariantCulture, "{0}?site={1}&web={2}&item={3}", text, targetSiteId.ToString("N", CultureInfo.InvariantCulture), targetWebId.ToString("N", CultureInfo.InvariantCulture), targetItemUniqueId.ToString("N", CultureInfo.InvariantCulture));
		return new Uri(uriString);
	}

	private static Uri FormatMountPointViewUrl(string baseViewUrl, Guid targetSiteId, Guid targetWebId, Guid targetItemUniqueId)
	{
		string uriString = string.Format(CultureInfo.InvariantCulture, "{0}?RemoteSiteId={1}&RemoteWebId={2}&RemoteFolderId={3}", baseViewUrl, targetSiteId.ToString("B", CultureInfo.InvariantCulture), targetWebId.ToString("B", CultureInfo.InvariantCulture), targetItemUniqueId.ToString("B", CultureInfo.InvariantCulture));
		return new Uri(uriString);
	}
}
