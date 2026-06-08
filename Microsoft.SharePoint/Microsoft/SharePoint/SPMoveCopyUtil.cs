using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001548 RID: 5448
	[ClientCallableType(Name = "MoveCopyUtil", ServerTypeId = "{C668C5CA-BBDD-435F-8008-502F3180CF20}")]
	public static class SPMoveCopyUtil
	{
		// Token: 0x0600DF28 RID: 57128 RVA: 0x0057F5C4 File Offset: 0x0057D7C4
		private static void CheckValidUrls(SPResourcePath srcPath, SPResourcePath destPath)
		{
			if (SPResourcePath.IsNullOrEmpty(srcPath))
			{
				ULS.SendTraceTag(6133460U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcPath is null or empty");
				throw new ArgumentNullException("srcUrl", SPResource.GetString("SPMoveCopyUtilBlankSource", new object[0]));
			}
			if (SPResourcePath.IsNullOrEmpty(destPath))
			{
				ULS.SendTraceTag(6133461U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destPath is null or empty");
				throw new ArgumentNullException("destUrl", SPResource.GetString("SPMoveCopyUtilBlankDestination", new object[0]));
			}
		}

		// Token: 0x0600DF29 RID: 57129 RVA: 0x0057F644 File Offset: 0x0057D844
		private static void CheckListTemplateAndFileExtension(SPWeb srcWeb, SPWeb destWeb, SPFile srcFile, SPFile destFile)
		{
			if (srcWeb == null || destWeb == null || srcFile == null || destFile == null)
			{
				throw new ArgumentNullException(SPResource.GetString("SPMoveCopyUtilBlankArgument", new object[0]));
			}
			string extension = Path.GetExtension(srcFile.Name);
			string extension2 = Path.GetExtension(destFile.Name);
			if (!extension.Equals(extension2, StringComparison.OrdinalIgnoreCase))
			{
				throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationFileExtensionNotSame", new object[0]));
			}
			SPList list = srcWeb.GetList(srcFile.FullUrl);
			string absoluteParentFolderUrl = SPMoveCopyUtil.GetAbsoluteParentFolderUrl(destWeb, destFile);
			SPList listByFolderUrl = SPMoveCopyUtil.GetListByFolderUrl(destWeb, absoluteParentFolderUrl);
			if (listByFolderUrl.BaseTemplate != list.BaseTemplate)
			{
				throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationListTemplateNotSame", new object[0]));
			}
		}

		// Token: 0x0600DF2A RID: 57130 RVA: 0x0057F6F0 File Offset: 0x0057D8F0
		private static string GetAbsoluteParentFolderUrl(SPWeb web, SPFile file)
		{
			string text = (web.Url.EndsWith("/") ? web.Url : (web.Url + "/"));
			Uri uri;
			try
			{
				uri = new Uri(text);
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(505747652U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - invalid base URL format: {0}. Exception: {1}", new object[] { text, ex.Message });
				throw new SPException(SPResource.GetString("SPMoveCopyUtilInvalidURL", new object[0]), ex);
			}
			string text2 = file.ParentFolder.Url.TrimStart(new char[] { '/' });
			Uri uri2;
			try
			{
				uri2 = new Uri(uri, text2);
			}
			catch (UriFormatException ex2)
			{
				ULS.SendTraceTag(505747651U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - invalid relative URL format: {0}. Exception: {1}", new object[] { text2, ex2.Message });
				throw new SPException(SPResource.GetString("SPMoveCopyUtilInvalidURL", new object[0]), ex2);
			}
			return uri2.AbsoluteUri;
		}

		// Token: 0x0600DF2B RID: 57131 RVA: 0x0057F814 File Offset: 0x0057DA14
		private static SPList GetListByFolderUrl(SPWeb web, string folderUrl)
		{
			if (web == null || string.IsNullOrEmpty(folderUrl))
			{
				ULS.SendTraceTag(505746112U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - One or more arguments are empty.");
				throw new ArgumentNullException(SPResource.GetString("SPMoveCopyUtilBlankArgument", new object[0]));
			}
			SPFolder folder = web.GetFolder(folderUrl);
			if (folder.Exists)
			{
				Guid parentListId = folder.ParentListId;
				return web.Lists[parentListId];
			}
			ULS.SendTraceTag(505749657U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - failed to find list by folder url: {0}", new object[] { folderUrl });
			throw new SPException(SPResource.GetString("SPMoveCopyUtilListOrFolderDoesNotExist", new object[0]));
		}

		// Token: 0x0600DF2C RID: 57132 RVA: 0x0057F8B4 File Offset: 0x0057DAB4
		private static bool CheckAndFixSameUrls(SPResourcePath srcPath, ref SPResourcePath destPath, ISPFileSyncObject destObj, bool isCopy, bool keepBoth)
		{
			if (!srcPath.Equals(destPath, StringComparison.OrdinalIgnoreCase) && !keepBoth)
			{
				return false;
			}
			if ((isCopy || keepBoth) && !SPKillSwitch.IsActivated(SPMoveCopyUtil.allowSPCopyInPlaceKillSwitch, "1/9/2017", "Allow copy in place functionality by changing the destination path to a new unique name"))
			{
				ULS.SendTraceTag(21243275U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.CheckAndFixSameUrls - srcPath and destPath conflict. Attempting to make destPath unique.");
				char[] array = new char[] { '/' };
				string[] array2 = destPath.DecodedUrl.Split(array);
				SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(array2[array2.Length - 1]);
				SPFolder parentFolder = destObj.ParentFolder;
				SPResourcePath spresourcePath2 = SPResourcePath.FromDecodedUrl(string.Empty);
				spresourcePath = parentFolder.GetUniqueFilename(spresourcePath, spresourcePath2, spresourcePath2);
				array2[array2.Length - 1] = spresourcePath.DecodedUrl;
				destPath = SPResourcePath.FromDecodedUrl(string.Join("/", array2));
				return true;
			}
			ULS.SendTraceTag(6133462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcPath {0} conflicts with destPath {1}", new object[] { srcPath.DecodedUrl, destPath.DecodedUrl });
			throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationAlreadyExists", new object[0]), -2130575257);
		}

		// Token: 0x0600DF2D RID: 57133 RVA: 0x0057F9CC File Offset: 0x0057DBCC
		private static void InitSourceAndDestinationFiles(SPResourcePath srcPath, SPResourcePath destPath, bool overwrite, bool keepBoth, out SPSite srcSite, out SPSite destSite, out SPWeb srcWeb, out SPWeb destWeb, out SPFile srcFile, out SPFile destFile)
		{
			bool flag = SPMoveCopyUtil.OpenSourceAndDestinationSites(out srcSite, srcPath, out destSite, destPath);
			if (flag)
			{
				srcWeb = new SPWeb(srcSite, srcPath.DecodedUrl);
				destWeb = new SPWeb(destSite, destPath.DecodedUrl);
				srcFile = srcWeb.GetFile(srcPath);
				destFile = destWeb.GetFile(destPath);
			}
			else
			{
				srcWeb = new SPRemoteWeb(srcPath.DecodedUrl).SPWeb;
				destWeb = new SPRemoteWeb(destPath.DecodedUrl).SPWeb;
				srcFile = srcWeb.GetFile(srcPath);
				destFile = destWeb.GetFile(destPath);
			}
			if (!srcFile.Exists)
			{
				ULS.SendTraceTag(6133463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcUrl does not represent an existing file");
				throw new FileNotFoundException(SPResource.GetString("SPMoveCopyUtilSourceDoesNotExist", new object[0]));
			}
			if (destFile.Exists)
			{
				ULS.SendTraceTag(6133464U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destUrl represents a file that already exists");
				if (!overwrite && !keepBoth && !srcPath.Equals(destPath, StringComparison.OrdinalIgnoreCase))
				{
					throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationAlreadyExists", new object[0]), -2130575257);
				}
			}
		}

		// Token: 0x0600DF2E RID: 57134 RVA: 0x0057FAE4 File Offset: 0x0057DCE4
		private static void InitSourceAndDestinationFolders(SPResourcePath srcPath, SPResourcePath destPath, bool keepBoth, out SPSite srcSite, out SPSite destSite, out SPWeb srcWeb, out SPWeb destWeb, out SPFolder srcFolder, out SPFolder destFolder)
		{
			bool flag = SPMoveCopyUtil.OpenSourceAndDestinationSites(out srcSite, srcPath, out destSite, destPath);
			if (flag)
			{
				srcWeb = new SPWeb(srcSite, srcPath.DecodedUrl);
				destWeb = new SPWeb(destSite, destPath.DecodedUrl);
				srcFolder = srcWeb.GetFolder(srcPath);
				destFolder = destWeb.GetFolder(destPath);
			}
			else
			{
				srcWeb = new SPRemoteWeb(srcPath.DecodedUrl).SPWeb;
				destWeb = new SPRemoteWeb(destPath.DecodedUrl).SPWeb;
				srcFolder = srcWeb.GetFolder(srcPath);
				destFolder = destWeb.GetFolder(destPath);
			}
			if (!srcFolder.Exists)
			{
				ULS.SendTraceTag(6133465U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcUrl does not represent an existing folder");
				throw new FileNotFoundException(SPResource.GetString("SPMoveCopyUtilSourceDoesNotExist", new object[0]));
			}
			if (destFolder.Exists)
			{
				ULS.SendTraceTag(6133466U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destUrl represents a folder that already exists");
				if (!keepBoth && !srcPath.Equals(destPath, StringComparison.OrdinalIgnoreCase))
				{
					throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationAlreadyExists", new object[0]), -2130575257);
				}
			}
		}

		// Token: 0x0600DF2F RID: 57135 RVA: 0x0057FBF8 File Offset: 0x0057DDF8
		internal static void CheckFoldersForLocks(SPFolder srcFolder, Dictionary<Guid, string> fileIDToLockID)
		{
			foreach (object obj in srcFolder.Files)
			{
				SPFile spfile = (SPFile)obj;
				if (spfile.LockType != SPFile.SPLockType.None)
				{
					ULS.SendTraceTag(6133468U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcFile is Locked");
					throw SPFileLockException.MakeGenericException(spfile, (spfile.LockType == SPFile.SPLockType.Exclusive) ? SPFileLockExceptionType.ExclusiveLockExists : SPFileLockExceptionType.SharedLockExists);
				}
				string text = Guid.NewGuid().ToString();
				spfile.Lock(SPFile.SPLockType.Exclusive, text, SPMoveCopyUtil.LockTimeOut);
				fileIDToLockID.Add(spfile.UniqueId, text);
			}
			foreach (object obj2 in srcFolder.SubFolders)
			{
				SPFolder spfolder = (SPFolder)obj2;
				SPMoveCopyUtil.CheckFoldersForLocks(spfolder, fileIDToLockID);
			}
		}

		// Token: 0x0600DF30 RID: 57136 RVA: 0x0057FD00 File Offset: 0x0057DF00
		internal static void UnlockFoldersAndFiles(SPWeb web, Dictionary<Guid, string> fileIDToLockID)
		{
			foreach (KeyValuePair<Guid, string> keyValuePair in fileIDToLockID)
			{
				SPFile spfile = new SPFile(web, keyValuePair.Key);
				try
				{
					spfile.ReleaseLock(keyValuePair.Value);
				}
				catch (Exception)
				{
					ULS.SendTraceTag(6133469U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - Attempted to unlock an already unlocked file");
				}
			}
		}

		// Token: 0x0600DF31 RID: 57137 RVA: 0x0057FD8C File Offset: 0x0057DF8C
		internal static void CopyFolderHelper(SPFolder srcFolder, SPWeb destWeb, SPResourcePath destFolderPath)
		{
			ULS.SendTraceTag(18395977U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.CopyFolderHelper - Copying folder to {0}", new object[] { destFolderPath.DecodedUrl });
			SPFolder folder = destWeb.GetFolder(destFolderPath);
			SPListItem splistItem = null;
			if (!string.IsNullOrEmpty(srcFolder.ProgID))
			{
				SPList parentList = folder.ParentList;
				if (parentList != null)
				{
					ULS.SendTraceTag(19161793U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.CopyFolderHelper - Creating folder with ProgID: {0}", new object[] { srcFolder.ProgID });
					splistItem = parentList.CreateContainerDocument(SPResourcePath.FromDecodedUrl(folder.Name), folder.ParentFolder, srcFolder.ProgID);
				}
			}
			if (splistItem == null)
			{
				folder.ParentFolder.SubFolders.Add(destFolderPath, null);
			}
			foreach (object obj in srcFolder.Files)
			{
				SPFile spfile = (SPFile)obj;
				SPCopy.CopyIntoItem(spfile.Item, SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(destFolderPath.DecodedUrl, spfile.Name)));
			}
			foreach (object obj2 in srcFolder.SubFolders)
			{
				SPFolder spfolder = (SPFolder)obj2;
				SPMoveCopyUtil.CopyFolderHelper(spfolder, destWeb, SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(destFolderPath.DecodedUrl, spfolder.Name)));
			}
		}

		// Token: 0x0600DF32 RID: 57138 RVA: 0x0057FF18 File Offset: 0x0057E118
		internal static bool OpenSourceAndDestinationSites(out SPSite srcSite, SPResourcePath srcPath, out SPSite destSite, SPResourcePath destPath)
		{
			try
			{
				srcSite = new SPSite(srcPath);
			}
			catch (ArgumentOutOfRangeException)
			{
				ULS.SendTraceTag(6133470U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcUrl does not represent a Site");
				throw;
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(6133471U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcUrl does not represent a Site");
				throw;
			}
			try
			{
				destSite = new SPSite(destPath);
			}
			catch (ArgumentOutOfRangeException)
			{
				ULS.SendTraceTag(6133472U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destUrl does not represent a Site");
				throw;
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(6133473U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destUrl does not represent a Site");
				throw;
			}
			return srcSite.ID == destSite.ID;
		}

		// Token: 0x0600DF33 RID: 57139 RVA: 0x0057FFE4 File Offset: 0x0057E1E4
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcUrl must not be null or empty.2) destUrl must not be null or empty.")]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destUrl must not be the same.")]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destUrl must not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcUrl is not contained in a site.")]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcUrl must exist.")]
		public static void MoveFile([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.AbsoluteUrl)] string srcUrl, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.AbsoluteUrl)] [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] string destUrl, bool overwrite, SPMoveCopyOptions options = null)
		{
			SPMoveCopyUtil.MoveCopyFileInternal(SPResourcePath.FromNonCanonicalUrl(srcUrl), SPResourcePath.FromNonCanonicalUrl(destUrl), false, overwrite, options);
		}

		// Token: 0x0600DF34 RID: 57140 RVA: 0x0057FFFA File Offset: 0x0057E1FA
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcPath is not contained in a site.")]
		[ClientCallable(Name = "MoveFileByPath")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcPath must not be null or empty.2) destPath must not be null or empty.")]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destPath must not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcPath must exist.")]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destPath must not be the same.")]
		public static void MoveFile([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPResourcePath srcPath, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] SPResourcePath destPath, bool overwrite, SPMoveCopyOptions options = null)
		{
			SPMoveCopyUtil.MoveCopyFileInternal(srcPath, destPath, false, overwrite, options);
		}

		// Token: 0x0600DF35 RID: 57141 RVA: 0x00580006 File Offset: 0x0057E206
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcUrl is not contained in a site.")]
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcUrl must exist.")]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destUrl must not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcUrl must not be null or empty.2) destUrl must not be null or empty.")]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destUrl must not be the same.")]
		public static void CopyFile([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.AbsoluteUrl)] string srcUrl, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.AbsoluteUrl)] [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] string destUrl, bool overwrite, SPMoveCopyOptions options = null)
		{
			SPMoveCopyUtil.MoveCopyFileInternal(SPResourcePath.FromNonCanonicalUrl(srcUrl), SPResourcePath.FromNonCanonicalUrl(destUrl), true, overwrite, options);
		}

		// Token: 0x0600DF36 RID: 57142 RVA: 0x0058001C File Offset: 0x0057E21C
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcPath is not contained in a site.")]
		[ClientCallable(Name = "CopyFileByPath")]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcPath must not be null or empty.2) destPath must not be null or empty.")]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destPath must not be the same.")]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcPath must exist.")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destPath must not exist.")]
		public static void CopyFile([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPResourcePath srcPath, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] SPResourcePath destPath, bool overwrite, SPMoveCopyOptions options = null)
		{
			SPMoveCopyUtil.MoveCopyFileInternal(srcPath, destPath, true, overwrite, options);
		}

		// Token: 0x0600DF37 RID: 57143 RVA: 0x00580028 File Offset: 0x0057E228
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destUrl must not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcUrl must not be null or empty.2) destUrl must not be null or empty.")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destUrl must not be the same.")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcUrl is not contained in a site.")]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcUrl must exist.")]
		public static void MoveFolder([ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.AbsoluteUrl)] [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string srcUrl, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.AbsoluteUrl)] string destUrl, SPMoveCopyOptions options = null)
		{
			SPMoveCopyUtil.MoveCopyFolderInternal(SPResourcePath.FromNonCanonicalUrl(srcUrl), SPResourcePath.FromNonCanonicalUrl(destUrl), false, options);
		}

		// Token: 0x0600DF38 RID: 57144 RVA: 0x0058003D File Offset: 0x0057E23D
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcPath must not be null or empty.2) destPath must not be null or empty.")]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destPath must not be the same.")]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcPath must exist.")]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destPath must not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcPath is not contained in a site.")]
		[ClientCallable(Name = "MoveFolderByPath")]
		public static void MoveFolder([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath srcPath, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath destPath, SPMoveCopyOptions options = null)
		{
			SPMoveCopyUtil.MoveCopyFolderInternal(srcPath, destPath, false, options);
		}

		// Token: 0x0600DF39 RID: 57145 RVA: 0x00580048 File Offset: 0x0057E248
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destUrl must not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcUrl is not contained in a site.")]
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcUrl must not be null or empty.2) destUrl must not be null or empty.")]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destUrl must not be the same.")]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcUrl must exist.")]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
		public static void CopyFolder([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.AbsoluteUrl)] string srcUrl, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.AbsoluteUrl)] string destUrl, SPMoveCopyOptions options = null)
		{
			SPMoveCopyUtil.MoveCopyFolderInternal(SPResourcePath.FromNonCanonicalUrl(srcUrl), SPResourcePath.FromNonCanonicalUrl(destUrl), true, options);
		}

		// Token: 0x0600DF3A RID: 57146 RVA: 0x0058005D File Offset: 0x0057E25D
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destPath must not be the same.")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcPath is not contained in a site.")]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcPath must not be null or empty.2) destPath must not be null or empty.")]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcPath must exist.")]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destPath must not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
		[ClientCallable(Name = "CopyFolderByPath")]
		public static void CopyFolder([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPResourcePath srcPath, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] SPResourcePath destPath, SPMoveCopyOptions options = null)
		{
			SPMoveCopyUtil.MoveCopyFolderInternal(srcPath, destPath, true, options);
		}

		// Token: 0x0600DF3B RID: 57147 RVA: 0x00580068 File Offset: 0x0057E268
		private static void MoveCopyFileInternal(SPResourcePath srcPath, SPResourcePath destPath, bool isCopy, bool overwrite, SPMoveCopyOptions options)
		{
			SPSite spsite = null;
			SPSite spsite2 = null;
			SPWeb spweb = null;
			SPWeb spweb2 = null;
			SPFile spfile = null;
			SPFile spfile2 = null;
			bool flag = false;
			if (options != null && options.KeepBoth)
			{
				flag = true;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMoveCopyUtil.MoveCopyFileInternal", TaggingUtilities.ReserveTag(6133474U), TaggingUtilities.ReserveTag(6133475U), TaggingUtilities.ReserveTag(6133504U), SPLogType.Engagement, null))
			{
				SPReliabilityMonitor spreliabilityMonitor2 = null;
				SPReliabilityMonitor spreliabilityMonitor3 = null;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				try
				{
					SPMoveCopyUtil.CheckValidUrls(srcPath, destPath);
					SPMoveCopyUtil.InitSourceAndDestinationFiles(srcPath, destPath, overwrite, flag, out spsite, out spsite2, out spweb, out spweb2, out spfile, out spfile2);
					SPMoveCopyUtil.CheckListTemplateAndFileExtension(spweb, spweb2, spfile, spfile2);
					bool flag2 = SPMoveCopyUtil.CheckAndFixSameUrls(srcPath, ref destPath, spfile2, isCopy, flag);
					if (flag2)
					{
						spfile2 = spweb2.GetFile(destPath);
					}
					bool flag3 = spsite.ID == spsite2.ID && spweb.ID == spweb2.ID;
					if (!flag3)
					{
						uint num;
						uint num2;
						uint num3;
						if (isCopy)
						{
							num = TaggingUtilities.ReserveTag(18395978U);
							num2 = TaggingUtilities.ReserveTag(18395979U);
							num3 = TaggingUtilities.ReserveTag(18395980U);
						}
						else
						{
							num = TaggingUtilities.ReserveTag(18395981U);
							num2 = TaggingUtilities.ReserveTag(18395982U);
							num3 = TaggingUtilities.ReserveTag(18395983U);
						}
						dictionary2.Add("DestinationWebId", spweb2.ID);
						spreliabilityMonitor2 = new SPReliabilityMonitor("SPMoveCopyUtil.CopyFileCrossSite", num, num2, num3, SPLogType.Engagement, dictionary2);
						uint num4;
						uint num5;
						uint num6;
						if (SPMoveCopyUtil.DetermineTags(spfile.Item, out num4, out num5, out num6, ref dictionary))
						{
							spreliabilityMonitor3 = new SPReliabilityMonitor("SPMoveCopyUtil.MoveCopyFileSize", num4, num5, num6, SPLogType.Engagement, dictionary);
						}
					}
					if (!isCopy && spfile.LockType != SPFile.SPLockType.None)
					{
						ULS.SendTraceTag(6133506U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcFile is Locked");
						throw SPFileLockException.MakeGenericException(spfile, (spfile.LockType == SPFile.SPLockType.Exclusive) ? SPFileLockExceptionType.ExclusiveLockExists : SPFileLockExceptionType.SharedLockExists);
					}
					if (flag3)
					{
						if (isCopy)
						{
							spfile.CopyTo(destPath, overwrite);
						}
						else
						{
							spfile.MoveTo(destPath, overwrite ? SPMoveOperations.Overwrite : SPMoveOperations.None);
						}
					}
					else
					{
						SPMoveCopyUtil.CheckSourceSize(spfile.Item);
						if (overwrite && spfile2.Exists)
						{
							ULS.SendTraceTag(18395984U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.MoveCopyFileInternal - Destination file exists. Attempting to delete it.");
							spfile2.Delete();
						}
						SPCopy.CopyIntoItem(srcPath, destPath);
						if (!isCopy)
						{
							ULS.SendTraceTag(18395985U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.MoveCopyFileInternal - Cleaning up source item after move.");
							if (spweb2.TenantTagPolicyEnabled)
							{
								try
								{
									SPListItem listItem = spweb2.GetListItem(destPath);
									SPListItem item = spfile.Item;
									if (listItem != null && item != null)
									{
										string complianceTag = item.ComplianceInfo.ComplianceTag;
										if (!string.IsNullOrEmpty(complianceTag))
										{
											listItem.ComplianceInfo.ComplianceTag = item.ComplianceInfo.ComplianceTag;
											listItem.ComplianceInfo.TagPolicyHold = item.ComplianceInfo.TagPolicyHold;
											listItem.ComplianceInfo.TagPolicyRecord = item.ComplianceInfo.TagPolicyRecord;
											listItem.ComplianceInfo.ComplianceTagUserId = item.ComplianceInfo.ComplianceTagUserId;
											listItem.ComplianceInfo.ComplianceTagWrittenTime = item.ComplianceInfo.ComplianceTagWrittenTime;
											listItem.ComplianceInfo.Update();
										}
									}
								}
								catch (SPException ex)
								{
									ULS.SendTraceTag(24126598U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error set compliance tag property to item {0}.  Exception: {1}", new object[]
									{
										destPath,
										ex.ToString()
									});
								}
							}
							spfile.Recycle();
						}
						if (spreliabilityMonitor2 != null)
						{
							spreliabilityMonitor2.Success(dictionary2);
						}
						if (spreliabilityMonitor3 != null)
						{
							spreliabilityMonitor3.Success(dictionary);
						}
					}
					spreliabilityMonitor.Success(null);
				}
				catch (ArgumentNullException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133507U), ex2, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395986U), TaggingUtilities.ReserveTag(18658752U), ex2);
					throw;
				}
				catch (InvalidOperationException ex3)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133508U), ex3, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395987U), TaggingUtilities.ReserveTag(18658753U), ex3);
					throw;
				}
				catch (FileNotFoundException ex4)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133509U), ex4, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395988U), TaggingUtilities.ReserveTag(18658754U), ex4);
					throw;
				}
				catch (ArgumentOutOfRangeException ex5)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133511U), ex5, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395989U), TaggingUtilities.ReserveTag(18658755U), ex5);
					throw;
				}
				catch (SPFileCheckOutException ex6)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133512U), ex6, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395990U), TaggingUtilities.ReserveTag(18658756U), ex6);
					throw;
				}
				catch (SPFileLockException ex7)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133513U), ex7, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395991U), TaggingUtilities.ReserveTag(18658757U), ex7);
					throw;
				}
				catch (SPException ex8)
				{
					int errorCode = ex8.ErrorCode;
					if (errorCode == -2130575257)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6899293U), ex8, null);
						SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395992U), TaggingUtilities.ReserveTag(18658758U), ex8);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133510U), ex8, null);
						SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395993U), TaggingUtilities.ReserveTag(18658759U), ex8);
					}
					throw;
				}
				catch (UnauthorizedAccessException ex9)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18658760U), ex9, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18658761U), TaggingUtilities.ReserveTag(18658762U), ex9);
					throw;
				}
				catch (Exception ex10)
				{
					ULS.SendTraceTag(6133514U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - Unexpected Failure");
					spreliabilityMonitor.UnexpectedFailure(ex10, null);
					SPMoveCopyUtil.LogCrossSiteUnexpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395994U), TaggingUtilities.ReserveTag(18658763U), ex10);
					throw;
				}
				finally
				{
					if (spreliabilityMonitor2 != null)
					{
						spreliabilityMonitor2.Dispose();
					}
					if (spreliabilityMonitor3 != null)
					{
						spreliabilityMonitor3.Dispose();
					}
					SPCopy.CleanupSiteAndWeb(spsite, spweb);
					SPCopy.CleanupSiteAndWeb(spsite2, spweb2);
				}
			}
		}

		// Token: 0x0600DF3C RID: 57148 RVA: 0x0058076C File Offset: 0x0057E96C
		private static bool DetermineTags(SPListItem srcItem, out uint startTag, out uint successTag, out uint failTag, ref Dictionary<string, object> properties)
		{
			startTag = 0U;
			successTag = 0U;
			failTag = 0U;
			if (srcItem == null)
			{
				return false;
			}
			string text = (string)srcItem["File_x0020_Size"];
			if (srcItem.Folder != null)
			{
				text = (string)srcItem["SMTotalSize"];
				properties.Add("isFolder", true);
			}
			else
			{
				properties.Add("isFolder", false);
			}
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			properties.Add("ItemSize", text);
			long num;
			if (long.TryParse(text, out num))
			{
				if (num == 0L)
				{
					startTag = TaggingUtilities.ReserveTag(20063509U);
					successTag = TaggingUtilities.ReserveTag(20063510U);
					failTag = TaggingUtilities.ReserveTag(20063511U);
				}
				else if (num > 0L && num <= 102400L)
				{
					startTag = TaggingUtilities.ReserveTag(20063512U);
					successTag = TaggingUtilities.ReserveTag(20063513U);
					failTag = TaggingUtilities.ReserveTag(20063514U);
				}
				else if (num > 102400L && num <= 512000L)
				{
					startTag = TaggingUtilities.ReserveTag(20063515U);
					successTag = TaggingUtilities.ReserveTag(20063516U);
					failTag = TaggingUtilities.ReserveTag(20063517U);
				}
				else if (num > 512000L && num <= 1048576L)
				{
					startTag = TaggingUtilities.ReserveTag(20063518U);
					successTag = TaggingUtilities.ReserveTag(20063519U);
					failTag = TaggingUtilities.ReserveTag(20063520U);
				}
				else if (num > 1048576L && num <= 10485760L)
				{
					startTag = TaggingUtilities.ReserveTag(20063521U);
					successTag = TaggingUtilities.ReserveTag(20063522U);
					failTag = TaggingUtilities.ReserveTag(20063523U);
				}
				else if (num > 10485760L && num <= 31457280L)
				{
					startTag = TaggingUtilities.ReserveTag(20063552U);
					successTag = TaggingUtilities.ReserveTag(20063553U);
					failTag = TaggingUtilities.ReserveTag(20063554U);
				}
				else if (num > 31457280L && num < 54248800L)
				{
					startTag = TaggingUtilities.ReserveTag(20063555U);
					successTag = TaggingUtilities.ReserveTag(20063556U);
					failTag = TaggingUtilities.ReserveTag(20063557U);
				}
				else
				{
					startTag = TaggingUtilities.ReserveTag(20063558U);
					successTag = TaggingUtilities.ReserveTag(20063559U);
					failTag = TaggingUtilities.ReserveTag(20063560U);
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600DF3D RID: 57149 RVA: 0x005809B4 File Offset: 0x0057EBB4
		internal static void MoveCopyFolderInternal(SPResourcePath srcPath, SPResourcePath destPath, bool isCopy, SPMoveCopyOptions options)
		{
			SPSite spsite = null;
			SPSite spsite2 = null;
			SPWeb spweb = null;
			SPWeb spweb2 = null;
			SPFolder spfolder = null;
			SPFolder spfolder2 = null;
			bool flag = false;
			if (options != null && options.KeepBoth)
			{
				flag = true;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMoveCopyUtil.MoveCopyFolderInternal", TaggingUtilities.ReserveTag(6133515U), TaggingUtilities.ReserveTag(6133516U), TaggingUtilities.ReserveTag(6133517U), SPLogType.Engagement, null))
			{
				SPReliabilityMonitor spreliabilityMonitor2 = null;
				SPReliabilityMonitor spreliabilityMonitor3 = null;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				try
				{
					SPMoveCopyUtil.CheckValidUrls(srcPath, destPath);
					SPMoveCopyUtil.InitSourceAndDestinationFolders(srcPath, destPath, flag, out spsite, out spsite2, out spweb, out spweb2, out spfolder, out spfolder2);
					bool flag2 = SPMoveCopyUtil.CheckAndFixSameUrls(srcPath, ref destPath, spfolder2, isCopy, flag);
					if (flag2)
					{
						spfolder2 = spweb2.GetFolder(destPath);
					}
					bool flag3 = spsite.ID == spsite2.ID && spweb.ID == spweb2.ID;
					if (flag3)
					{
						if (isCopy)
						{
							spfolder.CopyTo(destPath);
							goto IL_022E;
						}
						Dictionary<Guid, string> dictionary3 = new Dictionary<Guid, string>();
						try
						{
							SPMoveCopyUtil.CheckFoldersForLocks(spfolder, dictionary3);
							spfolder.MoveTo(destPath);
							goto IL_022E;
						}
						finally
						{
							SPMoveCopyUtil.UnlockFoldersAndFiles(spweb, dictionary3);
						}
					}
					uint num;
					uint num2;
					uint num3;
					if (isCopy)
					{
						num = TaggingUtilities.ReserveTag(18395995U);
						num2 = TaggingUtilities.ReserveTag(18395996U);
						num3 = TaggingUtilities.ReserveTag(18395997U);
					}
					else
					{
						num = TaggingUtilities.ReserveTag(18395998U);
						num2 = TaggingUtilities.ReserveTag(18395999U);
						num3 = TaggingUtilities.ReserveTag(18396000U);
					}
					dictionary2.Add("DestinationWebId", spweb2.ID);
					spreliabilityMonitor2 = new SPReliabilityMonitor("SPMoveCopyUtil.CopyFolderCrossSite", num, num2, num3, SPLogType.Engagement, dictionary2);
					uint num4;
					uint num5;
					uint num6;
					if (SPMoveCopyUtil.DetermineTags(spfolder.Item, out num4, out num5, out num6, ref dictionary))
					{
						spreliabilityMonitor3 = new SPReliabilityMonitor("SPMoveCopyUtil.MoveCopyFolderSize", num4, num5, num6, SPLogType.Engagement, dictionary);
					}
					SPMoveCopyUtil.CheckSourceSize(spfolder.Item);
					if (isCopy)
					{
						SPMoveCopyUtil.CopyFolderHelper(spfolder, spweb2, SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(spweb2.Url, spfolder2.Url)));
					}
					else
					{
						Dictionary<Guid, string> dictionary4 = new Dictionary<Guid, string>();
						try
						{
							SPMoveCopyUtil.CheckFoldersForLocks(spfolder, dictionary4);
							SPMoveCopyUtil.CopyFolderHelper(spfolder, spweb2, SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(spweb2.Url, spfolder2.Url)));
							spfolder.Delete();
						}
						catch (Exception)
						{
							SPMoveCopyUtil.UnlockFoldersAndFiles(spweb, dictionary4);
							throw;
						}
					}
					if (spreliabilityMonitor2 != null)
					{
						spreliabilityMonitor2.Success(dictionary2);
					}
					if (spreliabilityMonitor3 != null)
					{
						spreliabilityMonitor3.Success(dictionary);
					}
					IL_022E:
					spreliabilityMonitor.Success(null);
				}
				catch (ArgumentNullException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133518U), ex, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396001U), TaggingUtilities.ReserveTag(18658764U), ex);
					throw;
				}
				catch (InvalidOperationException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133519U), ex2, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396002U), TaggingUtilities.ReserveTag(18658765U), ex2);
					throw;
				}
				catch (FileNotFoundException ex3)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133520U), ex3, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396003U), TaggingUtilities.ReserveTag(18658766U), ex3);
				}
				catch (IOException ex4)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133521U), ex4, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396032U), TaggingUtilities.ReserveTag(18658767U), ex4);
					throw;
				}
				catch (ArgumentOutOfRangeException ex5)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133522U), ex5, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396033U), TaggingUtilities.ReserveTag(18658768U), ex5);
					throw;
				}
				catch (SPFileCheckOutException ex6)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133523U), ex6, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396034U), TaggingUtilities.ReserveTag(18658769U), ex6);
					throw;
				}
				catch (SPFileLockException ex7)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133524U), ex7, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396035U), TaggingUtilities.ReserveTag(18658770U), ex7);
					throw;
				}
				catch (SPException ex8)
				{
					int errorCode = ex8.ErrorCode;
					if (errorCode == -2130575257)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6899294U), ex8, null);
						SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396036U), TaggingUtilities.ReserveTag(18658771U), ex8);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6899295U), ex8, null);
						SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396037U), TaggingUtilities.ReserveTag(18658772U), ex8);
					}
					throw;
				}
				catch (UnauthorizedAccessException ex9)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18658773U), ex9, null);
					SPMoveCopyUtil.LogCrossSiteExpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18658774U), TaggingUtilities.ReserveTag(18658775U), ex9);
					throw;
				}
				catch (Exception ex10)
				{
					ULS.SendTraceTag(6133525U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - Unexpected Failure");
					spreliabilityMonitor.UnexpectedFailure(ex10, null);
					SPMoveCopyUtil.LogCrossSiteUnexpectedFailure(spreliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396038U), TaggingUtilities.ReserveTag(18658776U), ex10);
					throw;
				}
				finally
				{
					if (spreliabilityMonitor2 != null)
					{
						spreliabilityMonitor2.Dispose();
					}
					if (spreliabilityMonitor3 != null)
					{
						spreliabilityMonitor3.Dispose();
					}
					SPCopy.CleanupSiteAndWeb(spsite, spweb);
					SPCopy.CleanupSiteAndWeb(spsite2, spweb2);
				}
			}
		}

		// Token: 0x0600DF3E RID: 57150 RVA: 0x00580FF8 File Offset: 0x0057F1F8
		private static void LogCrossSiteExpectedFailure(SPReliabilityMonitor crossSiteMonitor, bool isCopy, uint copyTag, uint moveTag, Exception ex)
		{
			if (crossSiteMonitor != null)
			{
				if (isCopy)
				{
					crossSiteMonitor.ExpectedFailure(copyTag, ex, null);
					return;
				}
				crossSiteMonitor.ExpectedFailure(moveTag, ex, null);
			}
		}

		// Token: 0x0600DF3F RID: 57151 RVA: 0x00581015 File Offset: 0x0057F215
		private static void LogCrossSiteUnexpectedFailure(SPReliabilityMonitor crossSiteMonitor, bool isCopy, uint copyTag, uint moveTag, Exception ex)
		{
			if (crossSiteMonitor != null)
			{
				if (isCopy)
				{
					crossSiteMonitor.UnexpectedFailure(copyTag, ex, null);
					return;
				}
				crossSiteMonitor.UnexpectedFailure(moveTag, ex, null);
			}
		}

		// Token: 0x0600DF40 RID: 57152 RVA: 0x00581034 File Offset: 0x0057F234
		private static void CheckSourceSize(SPListItem srcItem)
		{
			if (srcItem == null)
			{
				ULS.SendTraceTag(18658720U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMoveCopyUtil.CheckSourceSize - ListItem is null.");
				throw new SPException(SPResource.GetString("CopySourceInvalid", new object[0]), -2130575220);
			}
			string text = (string)srcItem["File_x0020_Size"];
			if (srcItem.Folder != null)
			{
				text = (string)srcItem["SMTotalSize"];
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(18658721U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.CheckSourceSize - Total size of item is {0} bytes", new object[] { text });
				long num;
				if (!long.TryParse(text, out num))
				{
					ULS.SendTraceTag(20017606U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMoveCopyUtil.CheckSourceSize - Int64 parsing failed for source file size: " + text);
					throw new InvalidOperationException("Int64 parsing failed for source file size.");
				}
				if (num >= 52428800L)
				{
					ULS.SendTraceTag(18658722U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMoveCopyUtil.CheckSourceSize - Source file size is too big in order to move or copy.");
					throw new InvalidOperationException(SPResource.GetString("FileSizeOverLimit", new object[0]))
					{
						Data = { { "SPResourceString", "FileSizeOverLimit" } }
					};
				}
			}
		}

		// Token: 0x04008C4B RID: 35915
		private const int MaxItemSize = 52428800;

		// Token: 0x04008C4C RID: 35916
		private static TimeSpan LockTimeOut = TimeSpan.FromMinutes(5.0);

		// Token: 0x04008C4D RID: 35917
		private static Guid allowSPCopyInPlaceKillSwitch = new Guid("96057089-eb94-43eb-9d67-238b611ba733");
	}
}
