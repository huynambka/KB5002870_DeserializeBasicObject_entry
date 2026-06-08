using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class NativeFileActivity : SPSimpleUsageEvent
{
	internal string FileActivity;

	internal string Succeeded;

	internal string SiteSubscriptionId;

	internal string SiteId;

	internal string WebTemplateId;

	internal string UserKey;

	internal string UserAgent;

	internal string DocId;

	internal string FileExt;

	internal string GuidParentId;

	internal string FileSize;

	internal string Level;

	internal string IsDir;

	internal string DocFetchType;

	internal string PutFlags;

	internal string DeleteOp;

	internal string DelFlags;

	internal string MoveFlags;

	internal string ReturnFlags;

	internal string OldUrlAttachmentFlag;

	internal string NewUrlAttachmentFlag;

	internal string HasWebParts;

	internal string UrlIsSuggestion;

	internal string IsCopy;

	internal string InSameFolder;

	internal string IsFetchDocInfo;

	internal string UrlIsAttachment;

	internal string InDocLibrary;

	internal string IsCurrent;

	internal string NativeUserLogin;

	internal string UserAddress;

	internal string FileName;

	internal string DirName;

	internal string Url;

	internal string NewUrl;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("FileActivity", FileActivity);
			dictionary.Add("Succeeded", Succeeded);
			dictionary.Add("SiteSubscriptionId", SiteSubscriptionId);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("WebTemplateId", WebTemplateId);
			dictionary.Add("UserKey", UserKey);
			dictionary.Add("UserAgent", UserAgent);
			dictionary.Add("DocId", DocId);
			dictionary.Add("FileExt", FileExt);
			dictionary.Add("GuidParentId", GuidParentId);
			dictionary.Add("FileSize", FileSize);
			dictionary.Add("Level", Level);
			dictionary.Add("IsDir", IsDir);
			dictionary.Add("DocFetchType", DocFetchType);
			dictionary.Add("PutFlags", PutFlags);
			dictionary.Add("DeleteOp", DeleteOp);
			dictionary.Add("DelFlags", DelFlags);
			dictionary.Add("MoveFlags", MoveFlags);
			dictionary.Add("ReturnFlags", ReturnFlags);
			dictionary.Add("OldUrlAttachmentFlag", OldUrlAttachmentFlag);
			dictionary.Add("NewUrlAttachmentFlag", NewUrlAttachmentFlag);
			dictionary.Add("HasWebParts", HasWebParts);
			dictionary.Add("UrlIsSuggestion", UrlIsSuggestion);
			dictionary.Add("IsCopy", IsCopy);
			dictionary.Add("InSameFolder", InSameFolder);
			dictionary.Add("IsFetchDocInfo", IsFetchDocInfo);
			dictionary.Add("UrlIsAttachment", UrlIsAttachment);
			dictionary.Add("InDocLibrary", InDocLibrary);
			dictionary.Add("IsCurrent", IsCurrent);
			dictionary.Add("NativeUserLogin", NativeUserLogin);
			dictionary.Add("UserAddress", UserAddress);
			dictionary.Add("FileName", FileName);
			dictionary.Add("DirName", DirName);
			dictionary.Add("Url", Url);
			dictionary.Add("NewUrl", NewUrl);
			return dictionary;
		}
	}

	public NativeFileActivity(string pFileActivity, string pSucceeded, string pSiteSubscriptionId, string pSiteId, string pWebTemplateId, string pUserKey, string pUserAgent, string pDocId, string pFileExt, string pGuidParentId, string pFileSize, string pLevel, string pIsDir, string pDocFetchType, string pPutFlags, string pDeleteOp, string pDelFlags, string pMoveFlags, string pReturnFlags, string pOldUrlAttachmentFlag, string pNewUrlAttachmentFlag, string pHasWebParts, string pUrlIsSuggestion, string pIsCopy, string pInSameFolder, string pIsFetchDocInfo, string pUrlIsAttachment, string pInDocLibrary, string pIsCurrent, string pNativeUserLogin, string pUserAddress, string pFileName, string pDirName, string pUrl, string pNewUrl)
	{
		FileActivity = pFileActivity;
		Succeeded = pSucceeded;
		SiteSubscriptionId = pSiteSubscriptionId;
		SiteId = pSiteId;
		WebTemplateId = pWebTemplateId;
		UserKey = pUserKey;
		UserAgent = pUserAgent;
		DocId = pDocId;
		FileExt = pFileExt;
		GuidParentId = pGuidParentId;
		FileSize = pFileSize;
		Level = pLevel;
		IsDir = pIsDir;
		DocFetchType = pDocFetchType;
		PutFlags = pPutFlags;
		DeleteOp = pDeleteOp;
		DelFlags = pDelFlags;
		MoveFlags = pMoveFlags;
		ReturnFlags = pReturnFlags;
		OldUrlAttachmentFlag = pOldUrlAttachmentFlag;
		NewUrlAttachmentFlag = pNewUrlAttachmentFlag;
		HasWebParts = pHasWebParts;
		UrlIsSuggestion = pUrlIsSuggestion;
		IsCopy = pIsCopy;
		InSameFolder = pInSameFolder;
		IsFetchDocInfo = pIsFetchDocInfo;
		UrlIsAttachment = pUrlIsAttachment;
		InDocLibrary = pInDocLibrary;
		IsCurrent = pIsCurrent;
		NativeUserLogin = pNativeUserLogin;
		UserAddress = pUserAddress;
		FileName = pFileName;
		DirName = pDirName;
		Url = pUrl;
		NewUrl = pNewUrl;
	}

	internal NativeFileActivity()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("NativeFileActivity", PropertyDictionary);
	}

	public static void WriteLog(string pFileActivity, string pSucceeded, string pSiteSubscriptionId, string pSiteId, string pWebTemplateId, string pUserKey, string pUserAgent, string pDocId, string pFileExt, string pGuidParentId, string pFileSize, string pLevel, string pIsDir, string pDocFetchType, string pPutFlags, string pDeleteOp, string pDelFlags, string pMoveFlags, string pReturnFlags, string pOldUrlAttachmentFlag, string pNewUrlAttachmentFlag, string pHasWebParts, string pUrlIsSuggestion, string pIsCopy, string pInSameFolder, string pIsFetchDocInfo, string pUrlIsAttachment, string pInDocLibrary, string pIsCurrent, string pNativeUserLogin, string pUserAddress, string pFileName, string pDirName, string pUrl, string pNewUrl)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("FileActivity", pFileActivity);
		dictionary.Add("Succeeded", pSucceeded);
		dictionary.Add("SiteSubscriptionId", pSiteSubscriptionId);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("WebTemplateId", pWebTemplateId);
		dictionary.Add("UserKey", pUserKey);
		dictionary.Add("UserAgent", pUserAgent);
		dictionary.Add("DocId", pDocId);
		dictionary.Add("FileExt", pFileExt);
		dictionary.Add("GuidParentId", pGuidParentId);
		dictionary.Add("FileSize", pFileSize);
		dictionary.Add("Level", pLevel);
		dictionary.Add("IsDir", pIsDir);
		dictionary.Add("DocFetchType", pDocFetchType);
		dictionary.Add("PutFlags", pPutFlags);
		dictionary.Add("DeleteOp", pDeleteOp);
		dictionary.Add("DelFlags", pDelFlags);
		dictionary.Add("MoveFlags", pMoveFlags);
		dictionary.Add("ReturnFlags", pReturnFlags);
		dictionary.Add("OldUrlAttachmentFlag", pOldUrlAttachmentFlag);
		dictionary.Add("NewUrlAttachmentFlag", pNewUrlAttachmentFlag);
		dictionary.Add("HasWebParts", pHasWebParts);
		dictionary.Add("UrlIsSuggestion", pUrlIsSuggestion);
		dictionary.Add("IsCopy", pIsCopy);
		dictionary.Add("InSameFolder", pInSameFolder);
		dictionary.Add("IsFetchDocInfo", pIsFetchDocInfo);
		dictionary.Add("UrlIsAttachment", pUrlIsAttachment);
		dictionary.Add("InDocLibrary", pInDocLibrary);
		dictionary.Add("IsCurrent", pIsCurrent);
		dictionary.Add("NativeUserLogin", pNativeUserLogin);
		dictionary.Add("UserAddress", pUserAddress);
		dictionary.Add("FileName", pFileName);
		dictionary.Add("DirName", pDirName);
		dictionary.Add("Url", pUrl);
		dictionary.Add("NewUrl", pNewUrl);
		SPSimpleUsageEventLog.WriteLog("NativeFileActivity", dictionary);
	}
}
