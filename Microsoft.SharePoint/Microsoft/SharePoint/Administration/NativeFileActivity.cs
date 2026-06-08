using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000081 RID: 129
	internal class NativeFileActivity : SPSimpleUsageEvent
	{
		// Token: 0x0600043A RID: 1082 RVA: 0x0007C1D0 File Offset: 0x0007A3D0
		public NativeFileActivity(string pFileActivity, string pSucceeded, string pSiteSubscriptionId, string pSiteId, string pWebTemplateId, string pUserKey, string pUserAgent, string pDocId, string pFileExt, string pGuidParentId, string pFileSize, string pLevel, string pIsDir, string pDocFetchType, string pPutFlags, string pDeleteOp, string pDelFlags, string pMoveFlags, string pReturnFlags, string pOldUrlAttachmentFlag, string pNewUrlAttachmentFlag, string pHasWebParts, string pUrlIsSuggestion, string pIsCopy, string pInSameFolder, string pIsFetchDocInfo, string pUrlIsAttachment, string pInDocLibrary, string pIsCurrent, string pNativeUserLogin, string pUserAddress, string pFileName, string pDirName, string pUrl, string pNewUrl)
		{
			this.FileActivity = pFileActivity;
			this.Succeeded = pSucceeded;
			this.SiteSubscriptionId = pSiteSubscriptionId;
			this.SiteId = pSiteId;
			this.WebTemplateId = pWebTemplateId;
			this.UserKey = pUserKey;
			this.UserAgent = pUserAgent;
			this.DocId = pDocId;
			this.FileExt = pFileExt;
			this.GuidParentId = pGuidParentId;
			this.FileSize = pFileSize;
			this.Level = pLevel;
			this.IsDir = pIsDir;
			this.DocFetchType = pDocFetchType;
			this.PutFlags = pPutFlags;
			this.DeleteOp = pDeleteOp;
			this.DelFlags = pDelFlags;
			this.MoveFlags = pMoveFlags;
			this.ReturnFlags = pReturnFlags;
			this.OldUrlAttachmentFlag = pOldUrlAttachmentFlag;
			this.NewUrlAttachmentFlag = pNewUrlAttachmentFlag;
			this.HasWebParts = pHasWebParts;
			this.UrlIsSuggestion = pUrlIsSuggestion;
			this.IsCopy = pIsCopy;
			this.InSameFolder = pInSameFolder;
			this.IsFetchDocInfo = pIsFetchDocInfo;
			this.UrlIsAttachment = pUrlIsAttachment;
			this.InDocLibrary = pInDocLibrary;
			this.IsCurrent = pIsCurrent;
			this.NativeUserLogin = pNativeUserLogin;
			this.UserAddress = pUserAddress;
			this.FileName = pFileName;
			this.DirName = pDirName;
			this.Url = pUrl;
			this.NewUrl = pNewUrl;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0007C2F8 File Offset: 0x0007A4F8
		internal NativeFileActivity()
		{
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0007C300 File Offset: 0x0007A500
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "FileActivity", this.FileActivity },
					{ "Succeeded", this.Succeeded },
					{ "SiteSubscriptionId", this.SiteSubscriptionId },
					{ "SiteId", this.SiteId },
					{ "WebTemplateId", this.WebTemplateId },
					{ "UserKey", this.UserKey },
					{ "UserAgent", this.UserAgent },
					{ "DocId", this.DocId },
					{ "FileExt", this.FileExt },
					{ "GuidParentId", this.GuidParentId },
					{ "FileSize", this.FileSize },
					{ "Level", this.Level },
					{ "IsDir", this.IsDir },
					{ "DocFetchType", this.DocFetchType },
					{ "PutFlags", this.PutFlags },
					{ "DeleteOp", this.DeleteOp },
					{ "DelFlags", this.DelFlags },
					{ "MoveFlags", this.MoveFlags },
					{ "ReturnFlags", this.ReturnFlags },
					{ "OldUrlAttachmentFlag", this.OldUrlAttachmentFlag },
					{ "NewUrlAttachmentFlag", this.NewUrlAttachmentFlag },
					{ "HasWebParts", this.HasWebParts },
					{ "UrlIsSuggestion", this.UrlIsSuggestion },
					{ "IsCopy", this.IsCopy },
					{ "InSameFolder", this.InSameFolder },
					{ "IsFetchDocInfo", this.IsFetchDocInfo },
					{ "UrlIsAttachment", this.UrlIsAttachment },
					{ "InDocLibrary", this.InDocLibrary },
					{ "IsCurrent", this.IsCurrent },
					{ "NativeUserLogin", this.NativeUserLogin },
					{ "UserAddress", this.UserAddress },
					{ "FileName", this.FileName },
					{ "DirName", this.DirName },
					{ "Url", this.Url },
					{ "NewUrl", this.NewUrl }
				};
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0007C567 File Offset: 0x0007A767
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("NativeFileActivity", this.PropertyDictionary);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0007C57C File Offset: 0x0007A77C
		public static void WriteLog(string pFileActivity, string pSucceeded, string pSiteSubscriptionId, string pSiteId, string pWebTemplateId, string pUserKey, string pUserAgent, string pDocId, string pFileExt, string pGuidParentId, string pFileSize, string pLevel, string pIsDir, string pDocFetchType, string pPutFlags, string pDeleteOp, string pDelFlags, string pMoveFlags, string pReturnFlags, string pOldUrlAttachmentFlag, string pNewUrlAttachmentFlag, string pHasWebParts, string pUrlIsSuggestion, string pIsCopy, string pInSameFolder, string pIsFetchDocInfo, string pUrlIsAttachment, string pInDocLibrary, string pIsCurrent, string pNativeUserLogin, string pUserAddress, string pFileName, string pDirName, string pUrl, string pNewUrl)
		{
			SPSimpleUsageEventLog.WriteLog("NativeFileActivity", new Dictionary<string, object>
			{
				{ "FileActivity", pFileActivity },
				{ "Succeeded", pSucceeded },
				{ "SiteSubscriptionId", pSiteSubscriptionId },
				{ "SiteId", pSiteId },
				{ "WebTemplateId", pWebTemplateId },
				{ "UserKey", pUserKey },
				{ "UserAgent", pUserAgent },
				{ "DocId", pDocId },
				{ "FileExt", pFileExt },
				{ "GuidParentId", pGuidParentId },
				{ "FileSize", pFileSize },
				{ "Level", pLevel },
				{ "IsDir", pIsDir },
				{ "DocFetchType", pDocFetchType },
				{ "PutFlags", pPutFlags },
				{ "DeleteOp", pDeleteOp },
				{ "DelFlags", pDelFlags },
				{ "MoveFlags", pMoveFlags },
				{ "ReturnFlags", pReturnFlags },
				{ "OldUrlAttachmentFlag", pOldUrlAttachmentFlag },
				{ "NewUrlAttachmentFlag", pNewUrlAttachmentFlag },
				{ "HasWebParts", pHasWebParts },
				{ "UrlIsSuggestion", pUrlIsSuggestion },
				{ "IsCopy", pIsCopy },
				{ "InSameFolder", pInSameFolder },
				{ "IsFetchDocInfo", pIsFetchDocInfo },
				{ "UrlIsAttachment", pUrlIsAttachment },
				{ "InDocLibrary", pInDocLibrary },
				{ "IsCurrent", pIsCurrent },
				{ "NativeUserLogin", pNativeUserLogin },
				{ "UserAddress", pUserAddress },
				{ "FileName", pFileName },
				{ "DirName", pDirName },
				{ "Url", pUrl },
				{ "NewUrl", pNewUrl }
			});
		}

		// Token: 0x04000305 RID: 773
		internal string FileActivity;

		// Token: 0x04000306 RID: 774
		internal string Succeeded;

		// Token: 0x04000307 RID: 775
		internal string SiteSubscriptionId;

		// Token: 0x04000308 RID: 776
		internal string SiteId;

		// Token: 0x04000309 RID: 777
		internal string WebTemplateId;

		// Token: 0x0400030A RID: 778
		internal string UserKey;

		// Token: 0x0400030B RID: 779
		internal string UserAgent;

		// Token: 0x0400030C RID: 780
		internal string DocId;

		// Token: 0x0400030D RID: 781
		internal string FileExt;

		// Token: 0x0400030E RID: 782
		internal string GuidParentId;

		// Token: 0x0400030F RID: 783
		internal string FileSize;

		// Token: 0x04000310 RID: 784
		internal string Level;

		// Token: 0x04000311 RID: 785
		internal string IsDir;

		// Token: 0x04000312 RID: 786
		internal string DocFetchType;

		// Token: 0x04000313 RID: 787
		internal string PutFlags;

		// Token: 0x04000314 RID: 788
		internal string DeleteOp;

		// Token: 0x04000315 RID: 789
		internal string DelFlags;

		// Token: 0x04000316 RID: 790
		internal string MoveFlags;

		// Token: 0x04000317 RID: 791
		internal string ReturnFlags;

		// Token: 0x04000318 RID: 792
		internal string OldUrlAttachmentFlag;

		// Token: 0x04000319 RID: 793
		internal string NewUrlAttachmentFlag;

		// Token: 0x0400031A RID: 794
		internal string HasWebParts;

		// Token: 0x0400031B RID: 795
		internal string UrlIsSuggestion;

		// Token: 0x0400031C RID: 796
		internal string IsCopy;

		// Token: 0x0400031D RID: 797
		internal string InSameFolder;

		// Token: 0x0400031E RID: 798
		internal string IsFetchDocInfo;

		// Token: 0x0400031F RID: 799
		internal string UrlIsAttachment;

		// Token: 0x04000320 RID: 800
		internal string InDocLibrary;

		// Token: 0x04000321 RID: 801
		internal string IsCurrent;

		// Token: 0x04000322 RID: 802
		internal string NativeUserLogin;

		// Token: 0x04000323 RID: 803
		internal string UserAddress;

		// Token: 0x04000324 RID: 804
		internal string FileName;

		// Token: 0x04000325 RID: 805
		internal string DirName;

		// Token: 0x04000326 RID: 806
		internal string Url;

		// Token: 0x04000327 RID: 807
		internal string NewUrl;
	}
}
