using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D23 RID: 7459
	internal static class SPMountPointManager
	{
		// Token: 0x06012717 RID: 75543 RVA: 0x00714684 File Offset: 0x00712884
		internal static void CreateMountPoint(SPFolder folder, string name, SPFolder targetFolder)
		{
			if (targetFolder == null)
			{
				ULS.SendTraceTag(6137378U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "Target folder can not be null.");
				throw new ArgumentNullException("targetFolder");
			}
			SPMountPointManager.CreateMountPointInternal(folder, name, targetFolder.ParentWeb.Site.ID, targetFolder.ParentWeb.ID, targetFolder.UniqueId);
		}

		// Token: 0x06012718 RID: 75544 RVA: 0x007146DD File Offset: 0x007128DD
		internal static void CreateMountPoint(SPFolder folder, string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
		{
			SPMountPointManager.CreateMountPointInternal(folder, name, targetSiteId, targetWebId, targetUniqueId);
		}

		// Token: 0x06012719 RID: 75545 RVA: 0x007146EC File Offset: 0x007128EC
		private static void CreateMountPointInternal(SPFolder folder, string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMountPointManager.CreateMountPointInternal", TaggingUtilities.ReserveTag(6137379U), TaggingUtilities.ReserveTag(6137408U), TaggingUtilities.ReserveTag(6137409U), SPLogType.Engagement, null))
			{
				ULS.SendTraceTag(6137410U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Creating a mount point. Folder [{0}] MountPointName [{1}] TargetSiteId [{2}] TargetWebId [{3}] TargeUniqueId [{4}]", new object[]
				{
					(folder == null) ? "NULL" : folder.Url,
					name,
					targetSiteId,
					targetWebId,
					targetUniqueId
				});
				if (folder == null)
				{
					ArgumentNullException ex = new ArgumentNullException("folder");
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137411U), ex, null);
					throw ex;
				}
				if (string.IsNullOrWhiteSpace(name))
				{
					ArgumentNullException ex2 = new ArgumentNullException("name");
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137412U), ex2, null);
					throw ex2;
				}
				SPMountedFolderInfo spmountedFolderInfo;
				if (!SPMountPointManager.TryGetMountedFolderInfo(targetSiteId, targetWebId, targetUniqueId, out spmountedFolderInfo))
				{
					InvalidOperationException ex3 = new InvalidOperationException("Cannot mount target folder.");
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137413U), ex3, null);
					throw ex3;
				}
				try
				{
					if (!name.EndsWith(".url", StringComparison.OrdinalIgnoreCase))
					{
						name += ".url";
					}
					SPMountPointManager.EnsureMountPointSchema(folder.ParentList);
					string text = folder.ParentWeb.Site.PrimaryUri.ToString();
					Uri uri = SPMountPointManager.FormatMountPointRedirectUrl(text, targetSiteId, targetWebId, targetUniqueId);
					string text2 = SPHttpUtility.UrlPathEncode(uri.ToString(), false, true, true);
					string text3 = "[InternetShortcut]\r\nURL=" + text2 + "\r\n";
					string uniqueFilename = folder.GetUniqueFilename(name, string.Empty, string.Empty);
					Hashtable hashtable = new Hashtable();
					hashtable["vti_filesorttype"] = 1;
					SPFile spfile = folder.Files.Add(uniqueFilename, Encoding.UTF8.GetBytes(text3), hashtable);
					SPListItem listItem = spfile.GetListItem(SPMountPointManager.MountPointFields);
					listItem["_mpIsFolder"] = true;
					listItem["_mpSPSiteId"] = targetSiteId;
					listItem["_mpSPWebId"] = targetWebId;
					listItem["_mpItemUniqueId"] = targetUniqueId;
					listItem["_mpLkgUrl"] = spmountedFolderInfo.FolderUrl.ToString();
					listItem.Update();
					ULS.SendTraceTag(6137414U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Mount point created successfully.");
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex4)
				{
					spreliabilityMonitor.UnexpectedFailure(ex4, null);
					throw;
				}
			}
		}

		// Token: 0x0601271A RID: 75546 RVA: 0x0071498C File Offset: 0x00712B8C
		internal static bool IsFolderMountPoint(SPListItem listItem)
		{
			bool flag;
			Guid guid;
			Guid guid2;
			Guid guid3;
			return SPMountPointManager.TryGetMountPointMetadata(listItem, out flag, out guid, out guid2, out guid3) && flag;
		}

		// Token: 0x0601271B RID: 75547 RVA: 0x007149AC File Offset: 0x00712BAC
		internal static bool TryGetMountPointInfo(SPListItem listItem, out SPMountPointInfo mountPointInfo)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMountPointManager.TryGetMountPointInfo", TaggingUtilities.ReserveTag(6137415U), TaggingUtilities.ReserveTag(6137416U), TaggingUtilities.ReserveTag(6137417U), SPLogType.Engagement, null))
			{
				try
				{
					bool flag;
					Guid guid;
					Guid guid2;
					Guid guid3;
					if (SPMountPointManager.TryGetMountPointMetadata(listItem, out flag, out guid, out guid2, out guid3))
					{
						Uri uri = SPMountPointManager.FormatMountPointRedirectUrl(listItem.Web.Site.Url, guid, guid2, guid3);
						string text = listItem.ParentList.ParentWeb.Site.MakeFullUrl(listItem.ParentList.DefaultViewUrl);
						Uri uri2 = SPMountPointManager.FormatMountPointViewUrl(text, guid, guid2, guid3);
						mountPointInfo = new SPMountPointInfo(listItem["BaseName"] as string, guid, guid2, guid3, uri, uri2);
						spreliabilityMonitor.Success(null);
						return true;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
			}
			mountPointInfo = null;
			return false;
		}

		// Token: 0x0601271C RID: 75548 RVA: 0x00714AAC File Offset: 0x00712CAC
		private static bool TryGetMountPointMetadata(SPListItem listItem, out bool targetIsFolderMountPoint, out Guid targetSiteId, out Guid targetWebId, out Guid targetItemUniqueId)
		{
			if (listItem != null)
			{
				try
				{
					if (listItem.FileSystemObjectType == SPFileSystemObjectType.File)
					{
						object value = listItem.GetValue("_mpIsFolder", false);
						object value2 = listItem.GetValue("_mpSPSiteId", false);
						object value3 = listItem.GetValue("_mpSPWebId", false);
						object value4 = listItem.GetValue("_mpItemUniqueId", false);
						if (value4 != null && value3 != null && value4 != null)
						{
							targetIsFolderMountPoint = value != null && (bool)value;
							targetSiteId = new Guid((string)value2);
							targetWebId = new Guid((string)value3);
							targetItemUniqueId = new Guid((string)value4);
							return true;
						}
					}
					goto IL_00D7;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6137418U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "Error occured in TryGetMountPointMetadata. Logging exception and will silently continue.", new object[] { ex });
					goto IL_00D7;
				}
			}
			ULS.SendTraceTag(6137419U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.High, "List item is null.");
			IL_00D7:
			targetIsFolderMountPoint = false;
			targetSiteId = Guid.Empty;
			targetWebId = Guid.Empty;
			targetItemUniqueId = Guid.Empty;
			return false;
		}

		// Token: 0x0601271D RID: 75549 RVA: 0x00714BCC File Offset: 0x00712DCC
		internal static bool TryGetMountedFolderInfo(SPMountPointInfo mountPointInfo, out SPMountedFolderInfo mountedFolderInfo)
		{
			if (mountPointInfo == null)
			{
				mountedFolderInfo = null;
				return false;
			}
			return SPMountPointManager.TryGetMountedFolderInfo(mountPointInfo.SiteId, mountPointInfo.WebId, mountPointInfo.ItemUniqueId, out mountedFolderInfo);
		}

		// Token: 0x0601271E RID: 75550 RVA: 0x00714BF0 File Offset: 0x00712DF0
		private static bool TryGetMountedFolderInfo(SPListItem listItem, out SPMountedFolderInfo mountedFolderInfo)
		{
			bool flag;
			Guid guid;
			Guid guid2;
			Guid guid3;
			if (SPMountPointManager.TryGetMountPointMetadata(listItem, out flag, out guid, out guid2, out guid3) && flag)
			{
				return SPMountPointManager.TryGetMountedFolderInfo(guid, guid2, guid3, out mountedFolderInfo);
			}
			mountedFolderInfo = null;
			return false;
		}

		// Token: 0x0601271F RID: 75551 RVA: 0x00714C20 File Offset: 0x00712E20
		internal static bool TryGetMountedFolderInfo(Guid targetSiteId, Guid targetWebId, Guid targetItemUniqueId, out SPMountedFolderInfo mountedFolderInfo)
		{
			mountedFolderInfo = null;
			SPSite spsite = null;
			SPWeb spweb = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMountPointManager.TryGetMountedFolderInfo", TaggingUtilities.ReserveTag(6137420U), TaggingUtilities.ReserveTag(6137421U), TaggingUtilities.ReserveTag(6137422U), SPLogType.Engagement, null))
			{
				try
				{
					spsite = new SPSite(targetSiteId);
					spweb = spsite.OpenWeb(targetWebId);
					if (spweb != null)
					{
						SPFolder folder = spweb.GetFolder(targetItemUniqueId);
						if (folder != null)
						{
							Uri uri = new Uri(folder.ParentWeb.Url);
							Uri uri2 = new Uri(SPUrlUtility.CombineUrl(folder.ParentWeb.Url, folder.Url));
							Uri uri3 = new Uri(spsite.MakeFullUrl(folder.ParentList.DefaultViewUrl));
							bool flag;
							if (folder.Item != null)
							{
								flag = folder.Item.DoesUserHavePermissions(SPBasePermissions.EditListItems);
							}
							else
							{
								flag = folder.ParentList.DoesUserHavePermissions(SPBasePermissions.EditListItems);
							}
							mountedFolderInfo = new SPMountedFolderInfo(uri, uri2, uri3, (folder.Item != null) ? folder.Item.ID : 0, folder.ParentList.BaseTemplate, flag);
							spreliabilityMonitor.Success(null);
						}
					}
				}
				catch (Exception ex)
				{
					if (ex is FileNotFoundException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137423U), ex, null);
					}
					else if (ex is DirectoryNotFoundException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137424U), ex, null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(ex, null);
					}
				}
				finally
				{
					if (spweb != null)
					{
						spweb.Dispose();
						spweb = null;
					}
					if (spsite != null)
					{
						spsite.Dispose();
						spsite = null;
					}
				}
			}
			return mountedFolderInfo != null;
		}

		// Token: 0x06012720 RID: 75552 RVA: 0x00714DF0 File Offset: 0x00712FF0
		internal static IEnumerable<string> GetMountedFolderUrls(SPList list)
		{
			IEnumerable<string> enumerable = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMountPointManager.GetMountedFolderUrls", TaggingUtilities.ReserveTag(6137425U), TaggingUtilities.ReserveTag(6137426U), TaggingUtilities.ReserveTag(6137427U), SPLogType.Engagement, null))
			{
				try
				{
					enumerable = SPMountPointManager.GetMountedFolderUrlsInternal(list);
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return enumerable;
		}

		// Token: 0x06012721 RID: 75553 RVA: 0x007151C8 File Offset: 0x007133C8
		private static IEnumerable<string> GetMountedFolderUrlsInternal(SPList list)
		{
			if (list == null)
			{
				ULS.SendTraceTag(6137428U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "List can not be null.");
				throw new ArgumentNullException("list");
			}
			if (!SPMountPointManager.ContainsMountPointSchema(list))
			{
				ULS.SendTraceTag(6137429U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.High, "Can not return mounted folders. List do not contain mount point schema ListTitle [{0}] ListUrl [{1}].", new object[]
				{
					list.Title,
					list.ParentWeb.ServerRelativeUrl + list.RootFolder.Url
				});
			}
			else
			{
				string isFolderMountPointInternalName = list.Fields["_mpIsFolder"].InternalName;
				string lastKnownGoodUrlInternalName = list.Fields["_mpLkgUrl"].InternalName;
				SPListItemCollection listItems = list.GetItems(new SPQuery
				{
					Query = "<Where><Eq><FieldRef Name='" + isFolderMountPointInternalName + "'/><Value Type=\"Boolean\">1</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID'/></OrderBy>",
					ViewFields = "<FieldRef Name='" + lastKnownGoodUrlInternalName + "'/>",
					ViewAttributes = "Scope=\"Recursive\"",
					RowLimit = 200U
				});
				foreach (object obj in listItems)
				{
					SPListItem listItem = (SPListItem)obj;
					if (listItem != null && listItem.FileSystemObjectType == SPFileSystemObjectType.File)
					{
						object targetLastKnownGoodUrlObject = listItem.GetValue("_mpLkgUrl", false);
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
			}
			yield break;
		}

		// Token: 0x06012722 RID: 75554 RVA: 0x007151E8 File Offset: 0x007133E8
		internal static bool TryRefreshLastKnownGoodUrl(SPListItem listItem)
		{
			bool flag = false;
			bool flag2;
			Guid guid;
			Guid guid2;
			Guid guid3;
			if (SPMountPointManager.TryGetMountPointMetadata(listItem, out flag2, out guid, out guid2, out guid3) && flag2)
			{
				string text = null;
				SPMountedFolderInfo spmountedFolderInfo;
				if (SPMountPointManager.TryGetMountedFolderInfo(guid, guid2, guid3, out spmountedFolderInfo) && null != spmountedFolderInfo.FolderUrl)
				{
					text = spmountedFolderInfo.FolderUrl.OriginalString;
				}
				string text2 = null;
				object value = listItem.GetValue("_mpLkgUrl", false);
				if (value != null)
				{
					SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue((string)value);
					if (spfieldUrlValue != null)
					{
						text2 = spfieldUrlValue.Url;
					}
				}
				if (string.CompareOrdinal(text2, text) != 0)
				{
					listItem["_mpLkgUrl"] = text;
					listItem.Update();
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06012723 RID: 75555 RVA: 0x0071528C File Offset: 0x0071348C
		private static bool ContainsMountPointSchema(SPList list)
		{
			return list.Fields.ContainsField("_mpIsFolder") && list.Fields.ContainsField("_mpSPSiteId") && list.Fields.ContainsField("_mpSPWebId") && list.Fields.ContainsField("_mpItemUniqueId") && list.Fields.ContainsField("_mpLkgUrl");
		}

		// Token: 0x06012724 RID: 75556 RVA: 0x007153AC File Offset: 0x007135AC
		private static void EnsureMountPointSchema(SPList list)
		{
			if (list == null)
			{
				ULS.SendTraceTag(6137430U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "List can not be null.");
				throw new ArgumentNullException("list");
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				SPMountPointManager.EnsureMetadataField(list, SPFieldType.Boolean.ToString(), "_mpIsFolder", true, true);
				SPMountPointManager.EnsureMetadataField(list, SPFieldType.Guid.ToString(), "_mpSPSiteId", false, true);
				SPMountPointManager.EnsureMetadataField(list, SPFieldType.Guid.ToString(), "_mpSPWebId", false, true);
				SPMountPointManager.EnsureMetadataField(list, SPFieldType.Guid.ToString(), "_mpItemUniqueId", false, true);
				SPMountPointManager.EnsureMetadataField(list, SPFieldType.URL.ToString(), "_mpLkgUrl", false, false);
			});
		}

		// Token: 0x06012725 RID: 75557 RVA: 0x00715400 File Offset: 0x00713600
		private static void EnsureMetadataField(SPList list, string fieldType, string fieldName, bool isIndexed = false, bool isReadOnly = true)
		{
			if (list == null)
			{
				ULS.SendTraceTag(6137431U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "List can not be null.");
				throw new ArgumentNullException("list");
			}
			try
			{
				if (!list.Fields.ContainsField(fieldName))
				{
					ULS.SendTraceTag(6137432U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Adding Field [{0}] Type [{1}] to ListTitle [{2}] ListUrl [{3}].", new object[]
					{
						fieldName,
						fieldType,
						list.Title,
						list.ParentWeb.ServerRelativeUrl + list.RootFolder.Url
					});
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
					ULS.SendTraceTag(6137433U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Field already exists Title [{0}] Type [{1}] in ListTitle [{2}] ListUrl [{3}].", new object[]
					{
						fieldName,
						fieldType,
						list.Title,
						list.ParentWeb.ServerRelativeUrl + list.RootFolder.Url
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6137434U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Unexpected, "Unexpected error occured while ensuring metadata field.", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06012726 RID: 75558 RVA: 0x00715624 File Offset: 0x00713824
		private static Uri FormatMountPointRedirectUrl(string serverUrl, Guid targetSiteId, Guid targetWebId, Guid targetItemUniqueId)
		{
			string text = SPUtility.ContextLayoutsFolder + "/mountpoint.aspx";
			string text2 = SPUrlUtility.CombineUrl(serverUrl, text);
			string text3 = string.Format(CultureInfo.InvariantCulture, "{0}?site={1}&web={2}&item={3}", new object[]
			{
				text2,
				targetSiteId.ToString("N", CultureInfo.InvariantCulture),
				targetWebId.ToString("N", CultureInfo.InvariantCulture),
				targetItemUniqueId.ToString("N", CultureInfo.InvariantCulture)
			});
			return new Uri(text3);
		}

		// Token: 0x06012727 RID: 75559 RVA: 0x007156A8 File Offset: 0x007138A8
		private static Uri FormatMountPointViewUrl(string baseViewUrl, Guid targetSiteId, Guid targetWebId, Guid targetItemUniqueId)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}?RemoteSiteId={1}&RemoteWebId={2}&RemoteFolderId={3}", new object[]
			{
				baseViewUrl,
				targetSiteId.ToString("B", CultureInfo.InvariantCulture),
				targetWebId.ToString("B", CultureInfo.InvariantCulture),
				targetItemUniqueId.ToString("B", CultureInfo.InvariantCulture)
			});
			return new Uri(text);
		}

		// Token: 0x0400C2A8 RID: 49832
		private const int MountedFolderUrlsQueryLimit = 200;

		// Token: 0x0400C2A9 RID: 49833
		private const string IsFolderMountPointFieldName = "_mpIsFolder";

		// Token: 0x0400C2AA RID: 49834
		internal const string MountPointSiteIdFieldName = "_mpSPSiteId";

		// Token: 0x0400C2AB RID: 49835
		internal const string MountPointWebIdFieldName = "_mpSPWebId";

		// Token: 0x0400C2AC RID: 49836
		internal const string MountPointItemUniqueIdFieldName = "_mpItemUniqueId";

		// Token: 0x0400C2AD RID: 49837
		private const string MountPointLastKnownGoodUrlFieldName = "_mpLkgUrl";

		// Token: 0x0400C2AE RID: 49838
		private static readonly string[] MountPointFields = new string[] { "_mpSPSiteId", "_mpSPWebId", "_mpItemUniqueId", "_mpLkgUrl" };
	}
}
