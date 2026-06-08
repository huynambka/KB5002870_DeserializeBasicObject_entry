namespace Microsoft.SharePoint.FileSync;

internal class ViewFieldInfo
{
	public static readonly ViewFieldInfo ID = new ViewFieldInfo(SyncRecordField.ID, "ID");

	public static readonly ViewFieldInfo ItemType = new ViewFieldInfo(SyncRecordField.ItemType, "FSObjType");

	public static readonly ViewFieldInfo ResourceID = new ViewFieldInfo(SyncRecordField.ResourceID, "UniqueId", "FileDirRef", "FileRef");

	public static readonly ViewFieldInfo ParentResourceID = new ViewFieldInfo(SyncRecordField.ParentResourceID, "ParentUniqueId");

	public static readonly ViewFieldInfo Path = new ViewFieldInfo(SyncRecordField.Path, "FileRef");

	public static readonly ViewFieldInfo RelationshipName = new ViewFieldInfo(SyncRecordField.RelationshipName, "FileLeafRef");

	public static readonly ViewFieldInfo ETag = new ViewFieldInfo(SyncRecordField.ETag, "UniqueId", "DocConcurrencyNumber");

	public static readonly ViewFieldInfo DateCreated = new ViewFieldInfo(SyncRecordField.DateCreated, "Created");

	public static readonly ViewFieldInfo DateCreatedOnClient = new ViewFieldInfo(SyncRecordField.DateCreatedOnClient, "Created");

	public static readonly ViewFieldInfo DateModified = new ViewFieldInfo(SyncRecordField.DateModified, "Modified");

	public static readonly ViewFieldInfo DateModifiedOnClient = new ViewFieldInfo(SyncRecordField.DateModifiedOnClient, "Modified");

	public static readonly ViewFieldInfo ModifierIdentity = new ViewFieldInfo(SyncRecordField.ModifierIdentity, "OriginatorId");

	public static readonly ViewFieldInfo ProgId = new ViewFieldInfo(SyncRecordField.ProgId, "ProgId", "HTML_x0020_File_x0020_Type");

	public static readonly ViewFieldInfo ItemChildCount = new ViewFieldInfo(SyncRecordField.ItemChildCount, "ItemChildCount");

	public static readonly ViewFieldInfo FolderChildCount = new ViewFieldInfo(SyncRecordField.FolderChildCount, "FolderChildCount");

	public static readonly ViewFieldInfo CobaltInfo = new ViewFieldInfo(SyncRecordField.CobaltInformation, "MetaInfo");

	public static readonly ViewFieldInfo LastBITSCommit = new ViewFieldInfo(SyncRecordField.LastBITSCommit, "MetaInfo");

	public static readonly ViewFieldInfo WriteValidationToken = new ViewFieldInfo(SyncRecordField.WriteValidationToken, "MetaInfo");

	public static readonly ViewFieldInfo TotalSize = new ViewFieldInfo(SyncRecordField.TotalSize, "SMTotalFileStreamSize");

	public static readonly ViewFieldInfo Hash = new ViewFieldInfo(SyncRecordField.Hash, "StreamHash");

	public static readonly ViewFieldInfo VersionToken = new ViewFieldInfo(SyncRecordField.VersionToken, "_UIVersion", "BSN");

	public static readonly ViewFieldInfo DocumentStream = new ViewFieldInfo(SyncRecordField.DocumentStream, "FileRef", "File_x0020_Size", "File_x0020_Type", "StreamHash");

	public static readonly ViewFieldInfo Permissions = new ViewFieldInfo(SyncRecordField.Permissions, "PermMask");

	public static readonly ViewFieldInfo CheckedOutFileInfo = new ViewFieldInfo(SyncRecordField.CheckedOutFileInfo, "CheckedOutUserId", "CheckedOutTitle");

	public static readonly ViewFieldInfo DirtyState = new ViewFieldInfo(SyncRecordField.DirtyState, "_ListSchemaVersion", "_Dirty", "_Parsable");

	public static readonly ViewFieldInfo SharedWithUsers = new ViewFieldInfo(SyncRecordField.SharedWithUsers, "SharedWithUsers");

	public static readonly ViewFieldInfo UnifiedCompliancePolicyUIAction = new ViewFieldInfo(SyncRecordField.UnifiedCompliancePolicyUIAction, "_ip_UnifiedCompliancePolicyUIAction");

	public static readonly ViewFieldInfo Author = new ViewFieldInfo(SyncRecordField.Author, "Author");

	public static readonly ViewFieldInfo AppAuthor = new ViewFieldInfo(SyncRecordField.AppAuthor, "AppAuthor");

	public static readonly ViewFieldInfo DatePictureTaken = new ViewFieldInfo(SyncRecordField.DatePictureTaken, "vti_exif_DatePictureTaken");

	public static readonly ViewFieldInfo IrmState = new ViewFieldInfo(SyncRecordField.IrmState, "MetaInfo");

	public static readonly ViewFieldInfo VirusStatus = new ViewFieldInfo(SyncRecordField.VirusStatus, "_VirusStatus");

	public static readonly ViewFieldInfo SharingLevel = new ViewFieldInfo(SyncRecordField.SharingLevel, "PrincipalCount");

	public static readonly ViewFieldInfo SpecialFolderType = new ViewFieldInfo(SyncRecordField.SpecialFolderType);

	public static readonly ViewFieldInfo MediaServiceFastMetadata = new ViewFieldInfo(SyncRecordField.MediaServiceFastMetadata, "MediaServiceFastMetadata");

	public SyncRecordField Field { get; private set; }

	public string[] FieldNames { get; private set; }

	public ViewFieldInfo(SyncRecordField field, params string[] fieldNames)
	{
		Field = field;
		FieldNames = fieldNames;
	}
}
