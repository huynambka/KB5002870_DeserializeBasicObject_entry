using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003492 RID: 13458
	internal class ViewFieldInfo
	{
		// Token: 0x0601F65E RID: 128606 RVA: 0x00ACA642 File Offset: 0x00AC8842
		public ViewFieldInfo(SyncRecordField field, params string[] fieldNames)
		{
			this.Field = field;
			this.FieldNames = fieldNames;
		}

		// Token: 0x1700A1EB RID: 41451
		// (get) Token: 0x0601F65F RID: 128607 RVA: 0x00ACA658 File Offset: 0x00AC8858
		// (set) Token: 0x0601F660 RID: 128608 RVA: 0x00ACA660 File Offset: 0x00AC8860
		public SyncRecordField Field { get; private set; }

		// Token: 0x1700A1EC RID: 41452
		// (get) Token: 0x0601F661 RID: 128609 RVA: 0x00ACA669 File Offset: 0x00AC8869
		// (set) Token: 0x0601F662 RID: 128610 RVA: 0x00ACA671 File Offset: 0x00AC8871
		public string[] FieldNames { get; private set; }

		// Token: 0x04019C8A RID: 105610
		public static readonly ViewFieldInfo ID = new ViewFieldInfo(SyncRecordField.ID, new string[] { "ID" });

		// Token: 0x04019C8B RID: 105611
		public static readonly ViewFieldInfo ItemType = new ViewFieldInfo(SyncRecordField.ItemType, new string[] { "FSObjType" });

		// Token: 0x04019C8C RID: 105612
		public static readonly ViewFieldInfo ResourceID = new ViewFieldInfo(SyncRecordField.ResourceID, new string[] { "UniqueId", "FileDirRef", "FileRef" });

		// Token: 0x04019C8D RID: 105613
		public static readonly ViewFieldInfo ParentResourceID = new ViewFieldInfo(SyncRecordField.ParentResourceID, new string[] { "ParentUniqueId" });

		// Token: 0x04019C8E RID: 105614
		public static readonly ViewFieldInfo Path = new ViewFieldInfo(SyncRecordField.Path, new string[] { "FileRef" });

		// Token: 0x04019C8F RID: 105615
		public static readonly ViewFieldInfo RelationshipName = new ViewFieldInfo(SyncRecordField.RelationshipName, new string[] { "FileLeafRef" });

		// Token: 0x04019C90 RID: 105616
		public static readonly ViewFieldInfo ETag = new ViewFieldInfo(SyncRecordField.ETag, new string[] { "UniqueId", "DocConcurrencyNumber" });

		// Token: 0x04019C91 RID: 105617
		public static readonly ViewFieldInfo DateCreated = new ViewFieldInfo(SyncRecordField.DateCreated, new string[] { "Created" });

		// Token: 0x04019C92 RID: 105618
		public static readonly ViewFieldInfo DateCreatedOnClient = new ViewFieldInfo(SyncRecordField.DateCreatedOnClient, new string[] { "Created" });

		// Token: 0x04019C93 RID: 105619
		public static readonly ViewFieldInfo DateModified = new ViewFieldInfo(SyncRecordField.DateModified, new string[] { "Modified" });

		// Token: 0x04019C94 RID: 105620
		public static readonly ViewFieldInfo DateModifiedOnClient = new ViewFieldInfo(SyncRecordField.DateModifiedOnClient, new string[] { "Modified" });

		// Token: 0x04019C95 RID: 105621
		public static readonly ViewFieldInfo ModifierIdentity = new ViewFieldInfo(SyncRecordField.ModifierIdentity, new string[] { "OriginatorId" });

		// Token: 0x04019C96 RID: 105622
		public static readonly ViewFieldInfo ProgId = new ViewFieldInfo(SyncRecordField.ProgId, new string[] { "ProgId", "HTML_x0020_File_x0020_Type" });

		// Token: 0x04019C97 RID: 105623
		public static readonly ViewFieldInfo ItemChildCount = new ViewFieldInfo(SyncRecordField.ItemChildCount, new string[] { "ItemChildCount" });

		// Token: 0x04019C98 RID: 105624
		public static readonly ViewFieldInfo FolderChildCount = new ViewFieldInfo(SyncRecordField.FolderChildCount, new string[] { "FolderChildCount" });

		// Token: 0x04019C99 RID: 105625
		public static readonly ViewFieldInfo CobaltInfo = new ViewFieldInfo(SyncRecordField.CobaltInformation, new string[] { "MetaInfo" });

		// Token: 0x04019C9A RID: 105626
		public static readonly ViewFieldInfo LastBITSCommit = new ViewFieldInfo(SyncRecordField.LastBITSCommit, new string[] { "MetaInfo" });

		// Token: 0x04019C9B RID: 105627
		public static readonly ViewFieldInfo WriteValidationToken = new ViewFieldInfo(SyncRecordField.WriteValidationToken, new string[] { "MetaInfo" });

		// Token: 0x04019C9C RID: 105628
		public static readonly ViewFieldInfo TotalSize = new ViewFieldInfo(SyncRecordField.TotalSize, new string[] { "SMTotalFileStreamSize" });

		// Token: 0x04019C9D RID: 105629
		public static readonly ViewFieldInfo Hash = new ViewFieldInfo(SyncRecordField.Hash, new string[] { "StreamHash" });

		// Token: 0x04019C9E RID: 105630
		public static readonly ViewFieldInfo VersionToken = new ViewFieldInfo(SyncRecordField.VersionToken, new string[] { "_UIVersion", "BSN" });

		// Token: 0x04019C9F RID: 105631
		public static readonly ViewFieldInfo DocumentStream = new ViewFieldInfo(SyncRecordField.DocumentStream, new string[] { "FileRef", "File_x0020_Size", "File_x0020_Type", "StreamHash" });

		// Token: 0x04019CA0 RID: 105632
		public static readonly ViewFieldInfo Permissions = new ViewFieldInfo(SyncRecordField.Permissions, new string[] { "PermMask" });

		// Token: 0x04019CA1 RID: 105633
		public static readonly ViewFieldInfo CheckedOutFileInfo = new ViewFieldInfo(SyncRecordField.CheckedOutFileInfo, new string[] { "CheckedOutUserId", "CheckedOutTitle" });

		// Token: 0x04019CA2 RID: 105634
		public static readonly ViewFieldInfo DirtyState = new ViewFieldInfo(SyncRecordField.DirtyState, new string[] { "_ListSchemaVersion", "_Dirty", "_Parsable" });

		// Token: 0x04019CA3 RID: 105635
		public static readonly ViewFieldInfo SharedWithUsers = new ViewFieldInfo(SyncRecordField.SharedWithUsers, new string[] { "SharedWithUsers" });

		// Token: 0x04019CA4 RID: 105636
		public static readonly ViewFieldInfo UnifiedCompliancePolicyUIAction = new ViewFieldInfo(SyncRecordField.UnifiedCompliancePolicyUIAction, new string[] { "_ip_UnifiedCompliancePolicyUIAction" });

		// Token: 0x04019CA5 RID: 105637
		public static readonly ViewFieldInfo Author = new ViewFieldInfo(SyncRecordField.Author, new string[] { "Author" });

		// Token: 0x04019CA6 RID: 105638
		public static readonly ViewFieldInfo AppAuthor = new ViewFieldInfo(SyncRecordField.AppAuthor, new string[] { "AppAuthor" });

		// Token: 0x04019CA7 RID: 105639
		public static readonly ViewFieldInfo DatePictureTaken = new ViewFieldInfo(SyncRecordField.DatePictureTaken, new string[] { "vti_exif_DatePictureTaken" });

		// Token: 0x04019CA8 RID: 105640
		public static readonly ViewFieldInfo IrmState = new ViewFieldInfo(SyncRecordField.IrmState, new string[] { "MetaInfo" });

		// Token: 0x04019CA9 RID: 105641
		public static readonly ViewFieldInfo VirusStatus = new ViewFieldInfo(SyncRecordField.VirusStatus, new string[] { "_VirusStatus" });

		// Token: 0x04019CAA RID: 105642
		public static readonly ViewFieldInfo SharingLevel = new ViewFieldInfo(SyncRecordField.SharingLevel, new string[] { "PrincipalCount" });

		// Token: 0x04019CAB RID: 105643
		public static readonly ViewFieldInfo SpecialFolderType = new ViewFieldInfo(SyncRecordField.SpecialFolderType, new string[0]);

		// Token: 0x04019CAC RID: 105644
		public static readonly ViewFieldInfo MediaServiceFastMetadata = new ViewFieldInfo(SyncRecordField.MediaServiceFastMetadata, new string[] { "MediaServiceFastMetadata" });
	}
}
