using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "MoveCopyUtil", ServerTypeId = "{C668C5CA-BBDD-435F-8008-502F3180CF20}")]
public static class SPMoveCopyUtil
{
	private const int MaxItemSize = 52428800;

	private static TimeSpan LockTimeOut = TimeSpan.FromMinutes(5.0);

	private static Guid allowSPCopyInPlaceKillSwitch = new Guid("96057089-eb94-43eb-9d67-238b611ba733");

	private static void CheckValidUrls(SPResourcePath srcPath, SPResourcePath destPath)
	{
		if (SPResourcePath.IsNullOrEmpty(srcPath))
		{
			ULS.SendTraceTag(6133460u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcPath is null or empty");
			throw new ArgumentNullException("srcUrl", SPResource.GetString("SPMoveCopyUtilBlankSource"));
		}
		if (SPResourcePath.IsNullOrEmpty(destPath))
		{
			ULS.SendTraceTag(6133461u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destPath is null or empty");
			throw new ArgumentNullException("destUrl", SPResource.GetString("SPMoveCopyUtilBlankDestination"));
		}
	}

	private static void CheckListTemplateAndFileExtension(SPWeb srcWeb, SPWeb destWeb, SPFile srcFile, SPFile destFile)
	{
		if (srcWeb == null || destWeb == null || srcFile == null || destFile == null)
		{
			throw new ArgumentNullException(SPResource.GetString("SPMoveCopyUtilBlankArgument"));
		}
		string extension = Path.GetExtension(srcFile.Name);
		string extension2 = Path.GetExtension(destFile.Name);
		if (!extension.Equals(extension2, StringComparison.OrdinalIgnoreCase))
		{
			throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationFileExtensionNotSame"));
		}
		SPList list = srcWeb.GetList(srcFile.FullUrl);
		string absoluteParentFolderUrl = GetAbsoluteParentFolderUrl(destWeb, destFile);
		SPList listByFolderUrl = GetListByFolderUrl(destWeb, absoluteParentFolderUrl);
		if (listByFolderUrl.BaseTemplate != list.BaseTemplate)
		{
			throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationListTemplateNotSame"));
		}
	}

	private static string GetAbsoluteParentFolderUrl(SPWeb web, SPFile file)
	{
		string text = (web.Url.EndsWith("/") ? web.Url : (web.Url + "/"));
		Uri baseUri;
		try
		{
			baseUri = new Uri(text);
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(505747652u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - invalid base URL format: {0}. Exception: {1}", text, ex.Message);
			throw new SPException(SPResource.GetString("SPMoveCopyUtilInvalidURL"), ex);
		}
		string text2 = file.ParentFolder.Url.TrimStart('/');
		Uri uri;
		try
		{
			uri = new Uri(baseUri, text2);
		}
		catch (UriFormatException ex2)
		{
			ULS.SendTraceTag(505747651u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - invalid relative URL format: {0}. Exception: {1}", text2, ex2.Message);
			throw new SPException(SPResource.GetString("SPMoveCopyUtilInvalidURL"), ex2);
		}
		return uri.AbsoluteUri;
	}

	private static SPList GetListByFolderUrl(SPWeb web, string folderUrl)
	{
		if (web == null || string.IsNullOrEmpty(folderUrl))
		{
			ULS.SendTraceTag(505746112u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - One or more arguments are empty.");
			throw new ArgumentNullException(SPResource.GetString("SPMoveCopyUtilBlankArgument"));
		}
		SPFolder folder = web.GetFolder(folderUrl);
		if (folder.Exists)
		{
			Guid parentListId = folder.ParentListId;
			return web.Lists[parentListId];
		}
		ULS.SendTraceTag(505749657u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - failed to find list by folder url: {0}", folderUrl);
		throw new SPException(SPResource.GetString("SPMoveCopyUtilListOrFolderDoesNotExist"));
	}

	private static bool CheckAndFixSameUrls(SPResourcePath srcPath, ref SPResourcePath destPath, ISPFileSyncObject destObj, bool isCopy, bool keepBoth)
	{
		if (srcPath.Equals(destPath, StringComparison.OrdinalIgnoreCase) || keepBoth)
		{
			if ((isCopy || keepBoth) && !SPKillSwitch.IsActivated(allowSPCopyInPlaceKillSwitch, "1/9/2017", "Allow copy in place functionality by changing the destination path to a new unique name"))
			{
				ULS.SendTraceTag(21243275u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.CheckAndFixSameUrls - srcPath and destPath conflict. Attempting to make destPath unique.");
				char[] separator = new char[1] { '/' };
				string[] array = destPath.DecodedUrl.Split(separator);
				SPResourcePath filename = SPResourcePath.FromDecodedUrl(array[array.Length - 1]);
				SPFolder parentFolder = destObj.ParentFolder;
				SPResourcePath sPResourcePath = SPResourcePath.FromDecodedUrl(string.Empty);
				filename = parentFolder.GetUniqueFilename(filename, sPResourcePath, sPResourcePath);
				array[array.Length - 1] = filename.DecodedUrl;
				destPath = SPResourcePath.FromDecodedUrl(string.Join("/", array));
				return true;
			}
			ULS.SendTraceTag(6133462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcPath {0} conflicts with destPath {1}", srcPath.DecodedUrl, destPath.DecodedUrl);
			throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationAlreadyExists"), -2130575257);
		}
		return false;
	}

	private static void InitSourceAndDestinationFiles(SPResourcePath srcPath, SPResourcePath destPath, bool overwrite, bool keepBoth, out SPSite srcSite, out SPSite destSite, out SPWeb srcWeb, out SPWeb destWeb, out SPFile srcFile, out SPFile destFile)
	{
		if (OpenSourceAndDestinationSites(out srcSite, srcPath, out destSite, destPath))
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
			ULS.SendTraceTag(6133463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcUrl does not represent an existing file");
			throw new FileNotFoundException(SPResource.GetString("SPMoveCopyUtilSourceDoesNotExist"));
		}
		if (destFile.Exists)
		{
			ULS.SendTraceTag(6133464u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destUrl represents a file that already exists");
			if (!overwrite && !keepBoth && !srcPath.Equals(destPath, StringComparison.OrdinalIgnoreCase))
			{
				throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationAlreadyExists"), -2130575257);
			}
		}
	}

	private static void InitSourceAndDestinationFolders(SPResourcePath srcPath, SPResourcePath destPath, bool keepBoth, out SPSite srcSite, out SPSite destSite, out SPWeb srcWeb, out SPWeb destWeb, out SPFolder srcFolder, out SPFolder destFolder)
	{
		if (OpenSourceAndDestinationSites(out srcSite, srcPath, out destSite, destPath))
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
			ULS.SendTraceTag(6133465u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcUrl does not represent an existing folder");
			throw new FileNotFoundException(SPResource.GetString("SPMoveCopyUtilSourceDoesNotExist"));
		}
		if (destFolder.Exists)
		{
			ULS.SendTraceTag(6133466u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destUrl represents a folder that already exists");
			if (!keepBoth && !srcPath.Equals(destPath, StringComparison.OrdinalIgnoreCase))
			{
				throw new SPException(SPResource.GetString("SPMoveCopyUtilDestinationAlreadyExists"), -2130575257);
			}
		}
	}

	internal static void CheckFoldersForLocks(SPFolder srcFolder, Dictionary<Guid, string> fileIDToLockID)
	{
		foreach (SPFile file in srcFolder.Files)
		{
			if (file.LockType != SPFile.SPLockType.None)
			{
				ULS.SendTraceTag(6133468u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcFile is Locked");
				throw SPFileLockException.MakeGenericException(file, (file.LockType != SPFile.SPLockType.Exclusive) ? SPFileLockExceptionType.SharedLockExists : SPFileLockExceptionType.ExclusiveLockExists);
			}
			string text = Guid.NewGuid().ToString();
			file.Lock(SPFile.SPLockType.Exclusive, text, LockTimeOut);
			fileIDToLockID.Add(file.UniqueId, text);
		}
		foreach (SPFolder subFolder in srcFolder.SubFolders)
		{
			CheckFoldersForLocks(subFolder, fileIDToLockID);
		}
	}

	internal static void UnlockFoldersAndFiles(SPWeb web, Dictionary<Guid, string> fileIDToLockID)
	{
		foreach (KeyValuePair<Guid, string> item in fileIDToLockID)
		{
			SPFile sPFile = new SPFile(web, item.Key);
			try
			{
				sPFile.ReleaseLock(item.Value);
			}
			catch (Exception)
			{
				ULS.SendTraceTag(6133469u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - Attempted to unlock an already unlocked file");
			}
		}
	}

	internal static void CopyFolderHelper(SPFolder srcFolder, SPWeb destWeb, SPResourcePath destFolderPath)
	{
		ULS.SendTraceTag(18395977u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.CopyFolderHelper - Copying folder to {0}", destFolderPath.DecodedUrl);
		SPFolder folder = destWeb.GetFolder(destFolderPath);
		SPListItem sPListItem = null;
		if (!string.IsNullOrEmpty(srcFolder.ProgID))
		{
			SPList parentList = folder.ParentList;
			if (parentList != null)
			{
				ULS.SendTraceTag(19161793u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.CopyFolderHelper - Creating folder with ProgID: {0}", srcFolder.ProgID);
				sPListItem = parentList.CreateContainerDocument(SPResourcePath.FromDecodedUrl(folder.Name), folder.ParentFolder, srcFolder.ProgID);
			}
		}
		if (sPListItem == null)
		{
			folder.ParentFolder.SubFolders.Add(destFolderPath, null);
		}
		foreach (SPFile file in srcFolder.Files)
		{
			SPCopy.CopyIntoItem(file.Item, SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(destFolderPath.DecodedUrl, file.Name)));
		}
		foreach (SPFolder subFolder in srcFolder.SubFolders)
		{
			CopyFolderHelper(subFolder, destWeb, SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(destFolderPath.DecodedUrl, subFolder.Name)));
		}
	}

	internal static bool OpenSourceAndDestinationSites(out SPSite srcSite, SPResourcePath srcPath, out SPSite destSite, SPResourcePath destPath)
	{
		try
		{
			srcSite = new SPSite(srcPath);
		}
		catch (ArgumentOutOfRangeException)
		{
			ULS.SendTraceTag(6133470u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcUrl does not represent a Site");
			throw;
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(6133471u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcUrl does not represent a Site");
			throw;
		}
		try
		{
			destSite = new SPSite(destPath);
		}
		catch (ArgumentOutOfRangeException)
		{
			ULS.SendTraceTag(6133472u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destUrl does not represent a Site");
			throw;
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(6133473u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - destUrl does not represent a Site");
			throw;
		}
		return srcSite.ID == destSite.ID;
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcUrl must not be null or empty.2) destUrl must not be null or empty.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destUrl must not be the same.")]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcUrl must exist.")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destUrl must not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcUrl is not contained in a site.")]
	[ClientCallable]
	public static void MoveFile([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.AbsoluteUrl)] string srcUrl, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.AbsoluteUrl)] string destUrl, bool overwrite, SPMoveCopyOptions options = null)
	{
		MoveCopyFileInternal(SPResourcePath.FromNonCanonicalUrl(srcUrl), SPResourcePath.FromNonCanonicalUrl(destUrl), isCopy: false, overwrite, options);
	}

	[ClientCallable(Name = "MoveFileByPath")]
	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcPath must not be null or empty.2) destPath must not be null or empty.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destPath must not be the same.")]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcPath must exist.")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destPath must not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcPath is not contained in a site.")]
	public static void MoveFile([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPResourcePath srcPath, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] SPResourcePath destPath, bool overwrite, SPMoveCopyOptions options = null)
	{
		MoveCopyFileInternal(srcPath, destPath, isCopy: false, overwrite, options);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcUrl must not be null or empty.2) destUrl must not be null or empty.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destUrl must not be the same.")]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcUrl must exist.")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destUrl must not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcUrl is not contained in a site.")]
	[ClientCallable]
	public static void CopyFile([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.AbsoluteUrl)] string srcUrl, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.AbsoluteUrl)] string destUrl, bool overwrite, SPMoveCopyOptions options = null)
	{
		MoveCopyFileInternal(SPResourcePath.FromNonCanonicalUrl(srcUrl), SPResourcePath.FromNonCanonicalUrl(destUrl), isCopy: true, overwrite, options);
	}

	[ClientCallable(Name = "CopyFileByPath")]
	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcPath must not be null or empty.2) destPath must not be null or empty.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destPath must not be the same.")]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcPath must exist.")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destPath must not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcPath is not contained in a site.")]
	public static void CopyFile([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPResourcePath srcPath, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] SPResourcePath destPath, bool overwrite, SPMoveCopyOptions options = null)
	{
		MoveCopyFileInternal(srcPath, destPath, isCopy: true, overwrite, options);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcUrl must not be null or empty.2) destUrl must not be null or empty.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destUrl must not be the same.")]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcUrl must exist.")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destUrl must not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcUrl is not contained in a site.")]
	[ClientCallable]
	public static void MoveFolder([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.AbsoluteUrl)] string srcUrl, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.AbsoluteUrl)] string destUrl, SPMoveCopyOptions options = null)
	{
		MoveCopyFolderInternal(SPResourcePath.FromNonCanonicalUrl(srcUrl), SPResourcePath.FromNonCanonicalUrl(destUrl), isCopy: false, options);
	}

	[ClientCallable(Name = "MoveFolderByPath")]
	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcPath must not be null or empty.2) destPath must not be null or empty.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destPath must not be the same.")]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcPath must exist.")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destPath must not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcPath is not contained in a site.")]
	public static void MoveFolder([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath srcPath, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath destPath, SPMoveCopyOptions options = null)
	{
		MoveCopyFolderInternal(srcPath, destPath, isCopy: false, options);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcUrl must not be null or empty.2) destUrl must not be null or empty.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destUrl must not be the same.")]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcUrl must exist.")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destUrl must not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcUrl is not contained in a site.")]
	[ClientCallable]
	public static void CopyFolder([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.AbsoluteUrl)] string srcUrl, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.AbsoluteUrl)] string destUrl, SPMoveCopyOptions options = null)
	{
		MoveCopyFolderInternal(SPResourcePath.FromNonCanonicalUrl(srcUrl), SPResourcePath.FromNonCanonicalUrl(destUrl), isCopy: true, options);
	}

	[ClientCallable(Name = "CopyFolderByPath")]
	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "1) srcPath must not be null or empty.2) destPath must not be null or empty.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(InvalidOperationException), Condition = "srcUrl and destPath must not be the same.")]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The file at the srcPath must exist.")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(IOException), Condition = "The file at the destPath must not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileCheckOutException), Condition = "The srcFile can not be checked out.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), Condition = "The srcFile can not be locked.")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The srcPath is not contained in a site.")]
	public static void CopyFolder([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPResourcePath srcPath, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] SPResourcePath destPath, SPMoveCopyOptions options = null)
	{
		MoveCopyFolderInternal(srcPath, destPath, isCopy: true, options);
	}

	private static void MoveCopyFileInternal(SPResourcePath srcPath, SPResourcePath destPath, bool isCopy, bool overwrite, SPMoveCopyOptions options)
	{
		SPSite srcSite = null;
		SPSite destSite = null;
		SPWeb srcWeb = null;
		SPWeb destWeb = null;
		SPFile srcFile = null;
		SPFile destFile = null;
		bool flag = false;
		bool keepBoth = false;
		if (options != null && options.KeepBoth)
		{
			keepBoth = true;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMoveCopyUtil.MoveCopyFileInternal", TaggingUtilities.ReserveTag(6133474u), TaggingUtilities.ReserveTag(6133475u), TaggingUtilities.ReserveTag(6133504u));
		SPReliabilityMonitor sPReliabilityMonitor2 = null;
		SPReliabilityMonitor sPReliabilityMonitor3 = null;
		Dictionary<string, object> properties = new Dictionary<string, object>();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		try
		{
			CheckValidUrls(srcPath, destPath);
			InitSourceAndDestinationFiles(srcPath, destPath, overwrite, keepBoth, out srcSite, out destSite, out srcWeb, out destWeb, out srcFile, out destFile);
			CheckListTemplateAndFileExtension(srcWeb, destWeb, srcFile, destFile);
			if (CheckAndFixSameUrls(srcPath, ref destPath, destFile, isCopy, keepBoth))
			{
				destFile = destWeb.GetFile(destPath);
			}
			flag = srcSite.ID == destSite.ID && srcWeb.ID == destWeb.ID;
			if (!flag)
			{
				uint startTag;
				uint successTag;
				uint unexpectedFailureTag;
				if (isCopy)
				{
					startTag = TaggingUtilities.ReserveTag(18395978u);
					successTag = TaggingUtilities.ReserveTag(18395979u);
					unexpectedFailureTag = TaggingUtilities.ReserveTag(18395980u);
				}
				else
				{
					startTag = TaggingUtilities.ReserveTag(18395981u);
					successTag = TaggingUtilities.ReserveTag(18395982u);
					unexpectedFailureTag = TaggingUtilities.ReserveTag(18395983u);
				}
				dictionary.Add("DestinationWebId", destWeb.ID);
				sPReliabilityMonitor2 = new SPReliabilityMonitor("SPMoveCopyUtil.CopyFileCrossSite", startTag, successTag, unexpectedFailureTag, SPLogType.Engagement, dictionary);
				if (DetermineTags(srcFile.Item, out var startTag2, out var successTag2, out var failTag, ref properties))
				{
					sPReliabilityMonitor3 = new SPReliabilityMonitor("SPMoveCopyUtil.MoveCopyFileSize", startTag2, successTag2, failTag, SPLogType.Engagement, properties);
				}
			}
			if (!isCopy && srcFile.LockType != SPFile.SPLockType.None)
			{
				ULS.SendTraceTag(6133506u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - srcFile is Locked");
				throw SPFileLockException.MakeGenericException(srcFile, (srcFile.LockType != SPFile.SPLockType.Exclusive) ? SPFileLockExceptionType.SharedLockExists : SPFileLockExceptionType.ExclusiveLockExists);
			}
			if (flag)
			{
				if (isCopy)
				{
					srcFile.CopyTo(destPath, overwrite);
				}
				else
				{
					srcFile.MoveTo(destPath, overwrite ? SPMoveOperations.Overwrite : SPMoveOperations.None);
				}
			}
			else
			{
				CheckSourceSize(srcFile.Item);
				if (overwrite && destFile.Exists)
				{
					ULS.SendTraceTag(18395984u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.MoveCopyFileInternal - Destination file exists. Attempting to delete it.");
					destFile.Delete();
				}
				SPCopy.CopyIntoItem(srcPath, destPath);
				if (!isCopy)
				{
					ULS.SendTraceTag(18395985u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.MoveCopyFileInternal - Cleaning up source item after move.");
					if (destWeb.TenantTagPolicyEnabled)
					{
						try
						{
							SPListItem listItem = destWeb.GetListItem(destPath);
							SPListItem item = srcFile.Item;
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
							ULS.SendTraceTag(24126598u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error set compliance tag property to item {0}.  Exception: {1}", destPath, ex.ToString());
						}
					}
					srcFile.Recycle();
				}
				sPReliabilityMonitor2?.Success(dictionary);
				sPReliabilityMonitor3?.Success(properties);
			}
			sPReliabilityMonitor.Success();
		}
		catch (ArgumentNullException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133507u), ex2);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395986u), TaggingUtilities.ReserveTag(18658752u), ex2);
			throw;
		}
		catch (InvalidOperationException ex3)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133508u), ex3);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395987u), TaggingUtilities.ReserveTag(18658753u), ex3);
			throw;
		}
		catch (FileNotFoundException ex4)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133509u), ex4);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395988u), TaggingUtilities.ReserveTag(18658754u), ex4);
			throw;
		}
		catch (ArgumentOutOfRangeException ex5)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133511u), ex5);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395989u), TaggingUtilities.ReserveTag(18658755u), ex5);
			throw;
		}
		catch (SPFileCheckOutException ex6)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133512u), ex6);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395990u), TaggingUtilities.ReserveTag(18658756u), ex6);
			throw;
		}
		catch (SPFileLockException ex7)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133513u), ex7);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395991u), TaggingUtilities.ReserveTag(18658757u), ex7);
			throw;
		}
		catch (SPException ex8)
		{
			int errorCode = ex8.ErrorCode;
			if (errorCode == -2130575257)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6899293u), ex8);
				LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395992u), TaggingUtilities.ReserveTag(18658758u), ex8);
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133510u), ex8);
				LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395993u), TaggingUtilities.ReserveTag(18658759u), ex8);
			}
			throw;
		}
		catch (UnauthorizedAccessException ex9)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18658760u), ex9);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18658761u), TaggingUtilities.ReserveTag(18658762u), ex9);
			throw;
		}
		catch (Exception ex10)
		{
			ULS.SendTraceTag(6133514u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - Unexpected Failure");
			sPReliabilityMonitor.UnexpectedFailure(ex10);
			LogCrossSiteUnexpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18395994u), TaggingUtilities.ReserveTag(18658763u), ex10);
			throw;
		}
		finally
		{
			sPReliabilityMonitor2?.Dispose();
			sPReliabilityMonitor3?.Dispose();
			SPCopy.CleanupSiteAndWeb(srcSite, srcWeb);
			SPCopy.CleanupSiteAndWeb(destSite, destWeb);
		}
	}

	private static bool DetermineTags(SPListItem srcItem, out uint startTag, out uint successTag, out uint failTag, ref Dictionary<string, object> properties)
	{
		startTag = 0u;
		successTag = 0u;
		failTag = 0u;
		if (srcItem != null)
		{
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
			if (!string.IsNullOrEmpty(text))
			{
				properties.Add("ItemSize", text);
				if (long.TryParse(text, out var result))
				{
					if (result == 0)
					{
						startTag = TaggingUtilities.ReserveTag(20063509u);
						successTag = TaggingUtilities.ReserveTag(20063510u);
						failTag = TaggingUtilities.ReserveTag(20063511u);
					}
					else if (result > 0 && result <= 102400)
					{
						startTag = TaggingUtilities.ReserveTag(20063512u);
						successTag = TaggingUtilities.ReserveTag(20063513u);
						failTag = TaggingUtilities.ReserveTag(20063514u);
					}
					else if (result > 102400 && result <= 512000)
					{
						startTag = TaggingUtilities.ReserveTag(20063515u);
						successTag = TaggingUtilities.ReserveTag(20063516u);
						failTag = TaggingUtilities.ReserveTag(20063517u);
					}
					else if (result > 512000 && result <= 1048576)
					{
						startTag = TaggingUtilities.ReserveTag(20063518u);
						successTag = TaggingUtilities.ReserveTag(20063519u);
						failTag = TaggingUtilities.ReserveTag(20063520u);
					}
					else if (result > 1048576 && result <= 10485760)
					{
						startTag = TaggingUtilities.ReserveTag(20063521u);
						successTag = TaggingUtilities.ReserveTag(20063522u);
						failTag = TaggingUtilities.ReserveTag(20063523u);
					}
					else if (result > 10485760 && result <= 31457280)
					{
						startTag = TaggingUtilities.ReserveTag(20063552u);
						successTag = TaggingUtilities.ReserveTag(20063553u);
						failTag = TaggingUtilities.ReserveTag(20063554u);
					}
					else if (result > 31457280 && result < 54248800)
					{
						startTag = TaggingUtilities.ReserveTag(20063555u);
						successTag = TaggingUtilities.ReserveTag(20063556u);
						failTag = TaggingUtilities.ReserveTag(20063557u);
					}
					else
					{
						startTag = TaggingUtilities.ReserveTag(20063558u);
						successTag = TaggingUtilities.ReserveTag(20063559u);
						failTag = TaggingUtilities.ReserveTag(20063560u);
					}
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	internal static void MoveCopyFolderInternal(SPResourcePath srcPath, SPResourcePath destPath, bool isCopy, SPMoveCopyOptions options)
	{
		SPSite srcSite = null;
		SPSite destSite = null;
		SPWeb srcWeb = null;
		SPWeb destWeb = null;
		SPFolder srcFolder = null;
		SPFolder destFolder = null;
		bool flag = false;
		bool keepBoth = false;
		if (options != null && options.KeepBoth)
		{
			keepBoth = true;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMoveCopyUtil.MoveCopyFolderInternal", TaggingUtilities.ReserveTag(6133515u), TaggingUtilities.ReserveTag(6133516u), TaggingUtilities.ReserveTag(6133517u));
		SPReliabilityMonitor sPReliabilityMonitor2 = null;
		SPReliabilityMonitor sPReliabilityMonitor3 = null;
		Dictionary<string, object> properties = new Dictionary<string, object>();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		try
		{
			CheckValidUrls(srcPath, destPath);
			InitSourceAndDestinationFolders(srcPath, destPath, keepBoth, out srcSite, out destSite, out srcWeb, out destWeb, out srcFolder, out destFolder);
			if (CheckAndFixSameUrls(srcPath, ref destPath, destFolder, isCopy, keepBoth))
			{
				destFolder = destWeb.GetFolder(destPath);
			}
			if (srcSite.ID == destSite.ID && srcWeb.ID == destWeb.ID)
			{
				if (isCopy)
				{
					srcFolder.CopyTo(destPath);
				}
				else
				{
					Dictionary<Guid, string> fileIDToLockID = new Dictionary<Guid, string>();
					try
					{
						CheckFoldersForLocks(srcFolder, fileIDToLockID);
						srcFolder.MoveTo(destPath);
					}
					finally
					{
						UnlockFoldersAndFiles(srcWeb, fileIDToLockID);
					}
				}
			}
			else
			{
				uint startTag;
				uint successTag;
				uint unexpectedFailureTag;
				if (isCopy)
				{
					startTag = TaggingUtilities.ReserveTag(18395995u);
					successTag = TaggingUtilities.ReserveTag(18395996u);
					unexpectedFailureTag = TaggingUtilities.ReserveTag(18395997u);
				}
				else
				{
					startTag = TaggingUtilities.ReserveTag(18395998u);
					successTag = TaggingUtilities.ReserveTag(18395999u);
					unexpectedFailureTag = TaggingUtilities.ReserveTag(18396000u);
				}
				dictionary.Add("DestinationWebId", destWeb.ID);
				sPReliabilityMonitor2 = new SPReliabilityMonitor("SPMoveCopyUtil.CopyFolderCrossSite", startTag, successTag, unexpectedFailureTag, SPLogType.Engagement, dictionary);
				if (DetermineTags(srcFolder.Item, out var startTag2, out var successTag2, out var failTag, ref properties))
				{
					sPReliabilityMonitor3 = new SPReliabilityMonitor("SPMoveCopyUtil.MoveCopyFolderSize", startTag2, successTag2, failTag, SPLogType.Engagement, properties);
				}
				CheckSourceSize(srcFolder.Item);
				if (isCopy)
				{
					CopyFolderHelper(srcFolder, destWeb, SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(destWeb.Url, destFolder.Url)));
				}
				else
				{
					Dictionary<Guid, string> fileIDToLockID2 = new Dictionary<Guid, string>();
					try
					{
						CheckFoldersForLocks(srcFolder, fileIDToLockID2);
						CopyFolderHelper(srcFolder, destWeb, SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(destWeb.Url, destFolder.Url)));
						srcFolder.Delete();
					}
					catch (Exception)
					{
						UnlockFoldersAndFiles(srcWeb, fileIDToLockID2);
						throw;
					}
				}
				sPReliabilityMonitor2?.Success(dictionary);
				sPReliabilityMonitor3?.Success(properties);
			}
			sPReliabilityMonitor.Success();
		}
		catch (ArgumentNullException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133518u), ex2);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396001u), TaggingUtilities.ReserveTag(18658764u), ex2);
			throw;
		}
		catch (InvalidOperationException ex3)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133519u), ex3);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396002u), TaggingUtilities.ReserveTag(18658765u), ex3);
			throw;
		}
		catch (FileNotFoundException ex4)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133520u), ex4);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396003u), TaggingUtilities.ReserveTag(18658766u), ex4);
		}
		catch (IOException ex5)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133521u), ex5);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396032u), TaggingUtilities.ReserveTag(18658767u), ex5);
			throw;
		}
		catch (ArgumentOutOfRangeException ex6)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133522u), ex6);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396033u), TaggingUtilities.ReserveTag(18658768u), ex6);
			throw;
		}
		catch (SPFileCheckOutException ex7)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133523u), ex7);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396034u), TaggingUtilities.ReserveTag(18658769u), ex7);
			throw;
		}
		catch (SPFileLockException ex8)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6133524u), ex8);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396035u), TaggingUtilities.ReserveTag(18658770u), ex8);
			throw;
		}
		catch (SPException ex9)
		{
			int errorCode = ex9.ErrorCode;
			if (errorCode == -2130575257)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6899294u), ex9);
				LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396036u), TaggingUtilities.ReserveTag(18658771u), ex9);
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6899295u), ex9);
				LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396037u), TaggingUtilities.ReserveTag(18658772u), ex9);
			}
			throw;
		}
		catch (UnauthorizedAccessException ex10)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18658773u), ex10);
			LogCrossSiteExpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18658774u), TaggingUtilities.ReserveTag(18658775u), ex10);
			throw;
		}
		catch (Exception ex11)
		{
			ULS.SendTraceTag(6133525u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil - Unexpected Failure");
			sPReliabilityMonitor.UnexpectedFailure(ex11);
			LogCrossSiteUnexpectedFailure(sPReliabilityMonitor2, isCopy, TaggingUtilities.ReserveTag(18396038u), TaggingUtilities.ReserveTag(18658776u), ex11);
			throw;
		}
		finally
		{
			sPReliabilityMonitor2?.Dispose();
			sPReliabilityMonitor3?.Dispose();
			SPCopy.CleanupSiteAndWeb(srcSite, srcWeb);
			SPCopy.CleanupSiteAndWeb(destSite, destWeb);
		}
	}

	private static void LogCrossSiteExpectedFailure(SPReliabilityMonitor crossSiteMonitor, bool isCopy, uint copyTag, uint moveTag, Exception ex)
	{
		if (crossSiteMonitor != null)
		{
			if (isCopy)
			{
				crossSiteMonitor.ExpectedFailure(copyTag, ex);
			}
			else
			{
				crossSiteMonitor.ExpectedFailure(moveTag, ex);
			}
		}
	}

	private static void LogCrossSiteUnexpectedFailure(SPReliabilityMonitor crossSiteMonitor, bool isCopy, uint copyTag, uint moveTag, Exception ex)
	{
		if (crossSiteMonitor != null)
		{
			if (isCopy)
			{
				crossSiteMonitor.UnexpectedFailure(copyTag, ex);
			}
			else
			{
				crossSiteMonitor.UnexpectedFailure(moveTag, ex);
			}
		}
	}

	private static void CheckSourceSize(SPListItem srcItem)
	{
		if (srcItem == null)
		{
			ULS.SendTraceTag(18658720u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMoveCopyUtil.CheckSourceSize - ListItem is null.");
			throw new SPException(SPResource.GetString("CopySourceInvalid"), -2130575220);
		}
		string text = (string)srcItem["File_x0020_Size"];
		if (srcItem.Folder != null)
		{
			text = (string)srcItem["SMTotalSize"];
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(18658721u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMoveCopyUtil.CheckSourceSize - Total size of item is {0} bytes", text);
			if (!long.TryParse(text, out var result))
			{
				ULS.SendTraceTag(20017606u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMoveCopyUtil.CheckSourceSize - Int64 parsing failed for source file size: " + text);
				throw new InvalidOperationException("Int64 parsing failed for source file size.");
			}
			if (result >= 52428800)
			{
				ULS.SendTraceTag(18658722u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMoveCopyUtil.CheckSourceSize - Source file size is too big in order to move or copy.");
				InvalidOperationException ex = new InvalidOperationException(SPResource.GetString("FileSizeOverLimit"));
				ex.Data.Add("SPResourceString", "FileSizeOverLimit");
				throw ex;
			}
		}
	}
}
