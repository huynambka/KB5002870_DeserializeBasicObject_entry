using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal abstract class SyncRecordBase
{
	protected Dictionary<SyncRecordField, object> m_values = new Dictionary<SyncRecordField, object>();

	protected Dictionary<SyncRecordField, Func<object>> m_LazyInitvalues = new Dictionary<SyncRecordField, Func<object>>();

	protected DocumentStream m_defaultStream;

	protected SPFileBITSStreamInfo m_lastBitsCommitStream;

	protected SPList m_list;

	protected bool m_bDocumentCleanedUp;

	private static Guid s_guidDisableBSNVersionToken = new Guid("e65e6d8f-c86c-435c-b131-cef0076a94d4");

	private string m_Key;

	private Func<object> m_LazyInitializedKey;

	private string m_ParentKey;

	private Func<object> m_LazyInitializedParentKey;

	public object this[SyncRecordField field]
	{
		get
		{
			if (!ContainsField(field))
			{
				InitializeLazyField(field);
				if (!ContainsField(field))
				{
					return null;
				}
			}
			return m_values[field];
		}
		set
		{
			m_values[field] = value;
		}
	}

	public SyncRecordCollection RecordSet { get; protected set; }

	internal string Key
	{
		get
		{
			if (m_Key == null && m_LazyInitializedKey != null)
			{
				m_Key = m_LazyInitializedKey() as string;
			}
			return m_Key;
		}
		set
		{
			m_Key = value;
		}
	}

	protected Func<object> LazyInitializedKey
	{
		set
		{
			m_LazyInitializedKey = value;
		}
	}

	internal string ParentKey
	{
		get
		{
			if (m_ParentKey == null && m_LazyInitializedParentKey != null)
			{
				m_ParentKey = m_LazyInitializedParentKey() as string;
			}
			return m_ParentKey;
		}
		set
		{
			m_ParentKey = value;
		}
	}

	protected Func<object> LazyInitializedParentKey
	{
		set
		{
			m_LazyInitializedParentKey = value;
		}
	}

	internal string InternalPath { get; set; }

	public IEnumerable<SyncRecordBase> Items
	{
		get
		{
			if (SyncItemType.Folder != ItemType)
			{
				ULS.SendTraceTag(4485404u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecordBase.Items: Do not access SyncRecordBase.Items when type is not Folder. ItemType:{0}", ItemType);
				throw new SyncInvalidOperationException("Cannot access SyncRecordBase.Items on a non-Folder");
			}
			if (RecordSet == null)
			{
				throw new SyncInvalidOperationException("Cannot access SyncRecordBase.Items when record is not part of a RecordSet. SyncRecordBase.Items: Do not access SyncRecordBase.Items when record is not part of a RecordSet.  Use SyncRecordBase.AttachToResult to assemble a results set.");
			}
			return RecordSet.GetChildren(Key);
		}
	}

	public int InternalID
	{
		get
		{
			if (ContainsField(SyncRecordField.ID))
			{
				return (int)this[SyncRecordField.ID];
			}
			return -1;
		}
		set
		{
			this[SyncRecordField.ID] = value;
		}
	}

	public int InternalItemChildCount
	{
		get
		{
			if (ContainsField(SyncRecordField.ItemChildCount))
			{
				return (int)this[SyncRecordField.ItemChildCount];
			}
			return -1;
		}
		set
		{
			this[SyncRecordField.ItemChildCount] = value;
		}
	}

	public int InternalFolderChildCount
	{
		get
		{
			if (ContainsField(SyncRecordField.FolderChildCount))
			{
				return (int)this[SyncRecordField.FolderChildCount];
			}
			return -1;
		}
		set
		{
			this[SyncRecordField.FolderChildCount] = value;
		}
	}

	public SyncItemType ItemType
	{
		get
		{
			if (ContainsField(SyncRecordField.ItemType))
			{
				return (SyncItemType)this[SyncRecordField.ItemType];
			}
			return SyncItemType.Unknown;
		}
		set
		{
			this[SyncRecordField.ItemType] = value;
		}
	}

	public string ResourceID
	{
		get
		{
			if (ContainsField(SyncRecordField.ResourceID))
			{
				return (string)this[SyncRecordField.ResourceID];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.ResourceID] = value;
		}
	}

	public string ParentResourceID
	{
		get
		{
			if (ContainsField(SyncRecordField.ParentResourceID))
			{
				return (string)this[SyncRecordField.ParentResourceID];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.ParentResourceID] = value;
		}
	}

	public string ETag
	{
		get
		{
			if (ContainsField(SyncRecordField.ETag))
			{
				return (string)this[SyncRecordField.ETag];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.ETag] = value;
		}
	}

	public string TotalSize
	{
		get
		{
			if (ContainsField(SyncRecordField.TotalSize))
			{
				return (string)this[SyncRecordField.TotalSize];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.TotalSize] = value;
		}
	}

	public SPResourcePath RelationshipName
	{
		get
		{
			if (ContainsField(SyncRecordField.RelationshipName))
			{
				return (SPResourcePath)this[SyncRecordField.RelationshipName];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.RelationshipName] = value;
		}
	}

	public string Path
	{
		get
		{
			if (ContainsField(SyncRecordField.Path))
			{
				return (string)this[SyncRecordField.Path];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.Path] = value;
		}
	}

	internal string Author
	{
		get
		{
			if (ContainsField(SyncRecordField.Author))
			{
				return (string)this[SyncRecordField.Author];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.Author] = value;
		}
	}

	internal string AppAuthor
	{
		get
		{
			if (ContainsField(SyncRecordField.AppAuthor))
			{
				return (string)this[SyncRecordField.AppAuthor];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.AppAuthor] = value;
		}
	}

	internal DateTime DatePictureTaken
	{
		get
		{
			if (ContainsField(SyncRecordField.DatePictureTaken))
			{
				return (DateTime)this[SyncRecordField.DatePictureTaken];
			}
			return DateTime.MinValue;
		}
		set
		{
			this[SyncRecordField.DatePictureTaken] = value;
		}
	}

	internal string UnifiedCompliancePolicyUIAction
	{
		get
		{
			if (ContainsField(SyncRecordField.UnifiedCompliancePolicyUIAction))
			{
				return (string)this[SyncRecordField.UnifiedCompliancePolicyUIAction];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.UnifiedCompliancePolicyUIAction] = value;
		}
	}

	internal string SharedWithUsers
	{
		get
		{
			if (ContainsField(SyncRecordField.SharedWithUsers))
			{
				return (string)this[SyncRecordField.SharedWithUsers];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.SharedWithUsers] = value;
		}
	}

	public bool IsDeleted
	{
		get
		{
			if (ContainsField(SyncRecordField.IsDeleted))
			{
				return (bool)this[SyncRecordField.IsDeleted];
			}
			return false;
		}
		set
		{
			if (value)
			{
				this[SyncRecordField.IsDeleted] = value;
			}
			else
			{
				m_values.Remove(SyncRecordField.IsDeleted);
			}
		}
	}

	public string UniqueKey
	{
		get
		{
			if (!string.IsNullOrEmpty(ResourceID))
			{
				return ResourceID;
			}
			return string.Format(CultureInfo.CurrentCulture, "{0}/{1}", new object[2] { ParentResourceID, RelationshipName });
		}
	}

	public IEnumerable<DocumentStream> DocumentStreams
	{
		get
		{
			if (m_defaultStream != null)
			{
				yield return m_defaultStream;
			}
		}
	}

	public DocumentStream DefaultStream
	{
		get
		{
			return m_defaultStream;
		}
		set
		{
			m_defaultStream = value;
		}
	}

	public SPFileBITSStreamInfo LastBITSCommitStreamInfo
	{
		get
		{
			return m_lastBitsCommitStream;
		}
		set
		{
			m_lastBitsCommitStream = value;
		}
	}

	public Guid OriginatorId
	{
		get
		{
			if (!IsDirty && ContainsField(SyncRecordField.ModifierIdentity))
			{
				object obj = this[SyncRecordField.ModifierIdentity];
				return SyncUtils.OriginatorIdFromModifierIdentity((KeyValuePair<string, string>?)obj);
			}
			return Guid.Empty;
		}
		set
		{
			this[SyncRecordField.ModifierIdentity] = SyncUtils.ModifierIdentityFromOriginatorId(value);
		}
	}

	public byte[] Hash
	{
		get
		{
			if (!IsDirty && ContainsField(SyncRecordField.Hash))
			{
				return (byte[])this[SyncRecordField.Hash];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.Hash] = value;
		}
	}

	public VersionToken VersionToken
	{
		get
		{
			if (!IsDirty && ContainsField(SyncRecordField.VersionToken))
			{
				return (VersionToken)this[SyncRecordField.VersionToken];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.VersionToken] = value;
		}
	}

	public Permissions Permissions
	{
		get
		{
			if (ContainsField(SyncRecordField.Permissions))
			{
				return (Permissions)this[SyncRecordField.Permissions];
			}
			return Permissions.None;
		}
		set
		{
			this[SyncRecordField.Permissions] = value;
		}
	}

	public CheckedOutFileInfo CheckedOutFileInfo
	{
		get
		{
			if (ContainsField(SyncRecordField.CheckedOutFileInfo))
			{
				return (CheckedOutFileInfo)this[SyncRecordField.CheckedOutFileInfo];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.CheckedOutFileInfo] = value;
		}
	}

	public byte[] WriteValidationToken
	{
		get
		{
			if (ContainsField(SyncRecordField.WriteValidationToken))
			{
				return (byte[])this[SyncRecordField.WriteValidationToken];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.WriteValidationToken] = value;
		}
	}

	public bool IsDirty
	{
		get
		{
			if (ContainsField(SyncRecordField.DirtyState))
			{
				return (bool)this[SyncRecordField.DirtyState];
			}
			return false;
		}
		set
		{
			this[SyncRecordField.DirtyState] = value;
		}
	}

	public DocumentIrmState IrmState
	{
		get
		{
			if (ContainsField(SyncRecordField.IrmState))
			{
				return (DocumentIrmState)this[SyncRecordField.IrmState];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.IrmState] = value;
		}
	}

	public SPVirusCheckStatus? VirusStatus
	{
		get
		{
			if (ContainsField(SyncRecordField.VirusStatus))
			{
				return (SPVirusCheckStatus?)this[SyncRecordField.VirusStatus];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.VirusStatus] = value;
		}
	}

	public SharingLevel SharingLevel
	{
		get
		{
			if (ContainsField(SyncRecordField.SharingLevel))
			{
				return (SharingLevel)this[SyncRecordField.SharingLevel];
			}
			return SharingLevel.None;
		}
		set
		{
			this[SyncRecordField.SharingLevel] = value;
		}
	}

	public SpecialFolderType? SpecialFolderType
	{
		get
		{
			if (ContainsField(SyncRecordField.SpecialFolderType))
			{
				return (SpecialFolderType)this[SyncRecordField.SpecialFolderType];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.SpecialFolderType] = value;
		}
	}

	public string MediaServiceFastMetadata
	{
		get
		{
			if (ContainsField(SyncRecordField.MediaServiceFastMetadata))
			{
				return (string)this[SyncRecordField.MediaServiceFastMetadata];
			}
			return null;
		}
		set
		{
			this[SyncRecordField.MediaServiceFastMetadata] = value;
		}
	}

	protected bool ForceRecalculateHash { get; set; }

	protected SyncRequestContext SyncRequestContext { get; set; }

	internal DocumentStream ForceHashRecalc(SPFile file, DocumentStream stm, out string outETag)
	{
		return ForceHashRecalcInternal(file, null, stm, out outETag);
	}

	internal DocumentStream ForceHashRecalcOnETag(SPFile file, string inETag, DocumentStream stm)
	{
		string outETag;
		return ForceHashRecalcInternal(file, inETag, stm, out outETag);
	}

	internal DocumentStream ForceHashRecalcInternal(SPFile file, string inETag, DocumentStream stm, out string outETag)
	{
		string newETag = null;
		string CTagNew = null;
		byte[] xorHash = null;
		long newLen = 0L;
		if (inETag != null && !SyncUtils.CompareETags(inETag, file.ETag, "SyncRecordBase.ForceHashRecalcInternal: Before"))
		{
			throw new SyncException(4001);
		}
		inETag = inETag ?? file.ETag;
		SyncUtils.LogETagExceptionHandler("SyncRecordBase.ForceHashRecalcInternal", inETag, out newETag, ref file, delegate
		{
			file.GenerateAndGetHash(out xorHash, out newETag, out CTagNew, out newLen, force: true);
		});
		if (inETag != null && !SyncUtils.CompareETags(inETag, newETag, "SyncRecordBase.ForceHashRecalcInternal: After"))
		{
			throw new SyncPreconditionFailedException(4001);
		}
		outETag = newETag;
		DocumentStream result = new DocumentStream(stm.Name, stm.MimeType, stm.PreAuthURL, newLen, xorHash, stm.WriteValidationToken);
		ULS.SendTraceTag(5572608u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRecordBase.ForceHashRecalcInternal: ResourceId=[{0}], ETag=[{1}], HashPresent=[{2}]", SyncUtils.ToString(file.UniqueId), outETag, xorHash != null);
		return result;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	protected void InitFromList(SPList list, bool initTotalSize)
	{
		if (list == null)
		{
			throw new SyncArgumentNullException("list");
		}
		m_list = list;
		if (initTotalSize)
		{
			bool includeStorageMetrics = m_list.ParentWeb.IncludeStorageMetrics;
			try
			{
				m_list.ParentWeb.IncludeStorageMetrics = true;
				TotalSize = m_list.RootFolder.StorageMetrics.TotalFileStreamSize.ToString(CultureInfo.InvariantCulture);
			}
			finally
			{
				m_list.ParentWeb.IncludeStorageMetrics = includeStorageMetrics;
			}
		}
		InternalPath = m_list.RootFolderUrl.Trim('/');
		ItemType = SyncItemType.Folder;
		m_LazyInitvalues[SyncRecordField.ParentResourceID] = () => m_list.ID.ToString("n");
		m_LazyInitvalues[SyncRecordField.ResourceID] = () => SyncUtils.ResourceIdFromSPFolder(m_list.RootFolder);
		Path = "/RootFolder";
		RelationshipName = SPResourcePath.FromDecodedUrl("RootFolder");
		m_LazyInitvalues[SyncRecordField.ETag] = m_LazyInitvalues[SyncRecordField.ResourceID];
		this[SyncRecordField.DateCreated] = list.Created;
		this[SyncRecordField.DateModified] = list.LastItemModifiedDate;
		LazyInitializedKey = m_LazyInitvalues[SyncRecordField.ResourceID];
		LazyInitializedParentKey = m_LazyInitvalues[SyncRecordField.ParentResourceID];
		Permissions = PermissionsFromBasePermissions(m_list.EffectiveBasePermissions, SPFileSystemObjectType.Folder);
	}

	public bool ContainsField(SyncRecordField field)
	{
		bool flag = m_values.ContainsKey(field);
		if (!flag)
		{
			InitializeLazyField(field);
			flag = m_values.ContainsKey(field);
		}
		return flag;
	}

	public void AttachToResult(SyncRecordCollection recordSet)
	{
		RecordSet = recordSet;
		RecordSet.Add(this);
	}

	public void ResetDocumentStreams()
	{
		m_defaultStream = null;
	}

	protected void CopyDataFromBITSStreamInfo(SPFileBITSStreamInfo bitsStreamInfo)
	{
		ItemType = SyncItemType.Document;
		RelationshipName = bitsStreamInfo.Name;
		ParentResourceID = SyncUtils.ResourceIdFromUniqueId(bitsStreamInfo.ParentDocId);
		ETag = bitsStreamInfo.FinalETag;
		Key = ResourceID;
		ParentKey = ParentResourceID;
		Hash = bitsStreamInfo.XorHash;
		m_defaultStream = DocumentStream.FromBITS("Binary", bitsStreamInfo);
	}

	internal bool AreEquivalentForSync(SyncRecordBase compareWith)
	{
		if (compareWith == null)
		{
			throw new ArgumentNullException("compareWith", "compareWith");
		}
		if (string.Equals(UniqueKey, compareWith.UniqueKey, StringComparison.OrdinalIgnoreCase) && string.Equals(ResourceID, compareWith.ResourceID, StringComparison.OrdinalIgnoreCase) && string.Equals(ParentResourceID, compareWith.ParentResourceID, StringComparison.OrdinalIgnoreCase) && string.Equals(SPResourcePath.GetDecodedUrlOrDefault(RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(compareWith.RelationshipName), StringComparison.OrdinalIgnoreCase) && string.Equals(ETag, compareWith.ETag, StringComparison.OrdinalIgnoreCase) && IsDeleted == compareWith.IsDeleted)
		{
			if (ItemType != SyncItemType.Document)
			{
				return true;
			}
			return DocumentStream.StreamEquals(DefaultStream, compareWith.DefaultStream);
		}
		return false;
	}

	internal void CopyDataFromListItem(SPListItem item, ISyncView view)
	{
		CopyDataFromListItem(item, view, recalcHashIfRequired: true);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	internal void CopyDataFromListItem(SPListItem item, ISyncView view, bool recalcHashIfRequired)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", "item");
		}
		InternalPath = ((string)item["FileRef"]).Trim('/');
		if (view == null || view.ViewFields == null)
		{
			ULS.SendTraceTag(6690307u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecord.CopyDateFromListItem: view or view.Fields is null");
			if (view == null)
			{
				throw new ArgumentNullException("view", "view");
			}
			throw new ArgumentNullException("view.ViewFields", "view.ViewFields");
		}
		IList<SyncRecordField> list = view.ViewFields.ToList();
		foreach (SyncRecordField item2 in list)
		{
			switch (item2)
			{
			case SyncRecordField.ID:
				InternalID = item.ID;
				break;
			case SyncRecordField.ResourceID:
				ResourceID = SyncUtils.ResourceIdFromUniqueId(item.UniqueId);
				break;
			case SyncRecordField.RelationshipName:
				RelationshipName = item.LeafName;
				break;
			case SyncRecordField.ProgId:
				this[item2] = item.ProgId;
				break;
			case SyncRecordField.ETag:
				ETag = item.ETag;
				break;
			case SyncRecordField.TotalSize:
				try
				{
					TotalSize = (string)item["SMTotalFileStreamSize"];
				}
				catch (ArgumentException)
				{
				}
				break;
			case SyncRecordField.DateCreated:
				this[item2] = SyncUtils.GetUTCDateTimeFromListItem(item, "Created", isAlreadyInUtc: false);
				break;
			case SyncRecordField.DateModified:
				this[item2] = SyncUtils.GetUTCDateTimeFromListItem(item, "Modified", isAlreadyInUtc: false);
				break;
			case SyncRecordField.Path:
			{
				int length = item.ParentList.RootFolderUrl.Length;
				string text2 = ((string)item["FileRef"]).Trim('/');
				if (text2.Length >= length)
				{
					text2 = "/RootFolder/" + text2.Substring(length);
					Path = text2;
				}
				break;
			}
			case SyncRecordField.ItemChildCount:
			{
				string value4 = (string)item["ItemChildCount"];
				InternalItemChildCount = Convert.ToInt32(value4, CultureInfo.InvariantCulture);
				break;
			}
			case SyncRecordField.FolderChildCount:
			{
				string value2 = (string)item["FolderChildCount"];
				InternalFolderChildCount = Convert.ToInt32(value2, CultureInfo.InvariantCulture);
				break;
			}
			case SyncRecordField.ParentResourceID:
			{
				Guid parentUniqueId = item.ParentUniqueId;
				ParentResourceID = SyncUtils.ResourceIdFromUniqueId(parentUniqueId);
				break;
			}
			case SyncRecordField.ItemType:
				ItemType = (SyncItemType)item.FileSystemObjectType;
				if (item.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					ItemType = SyncItemType.Document;
				}
				else if (item.FileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					ItemType = SyncItemType.Folder;
				}
				else
				{
					ItemType = SyncItemType.Unknown;
				}
				break;
			case SyncRecordField.LastBITSCommit:
				if (item.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					m_lastBitsCommitStream = item.LastBITSCommit;
				}
				break;
			case SyncRecordField.DocumentStream:
				if (item.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					m_defaultStream = DocumentStream.FromListItem(item);
					if (recalcHashIfRequired)
					{
						RecalculateHashIfNullOrForced(item);
					}
				}
				break;
			case SyncRecordField.CobaltInformation:
				if (item.Properties.ContainsKey("vti_bitsstubfile") && string.Equals("TRUE", (string)item.Properties["vti_bitsstubfile"], StringComparison.OrdinalIgnoreCase))
				{
					CobaltInformation value5 = new CobaltInformation(initialUploadCompleted: false, partialUploadInProgress: true);
					this[SyncRecordField.CobaltInformation] = value5;
				}
				break;
			case SyncRecordField.ModifierIdentity:
				OriginatorId = item.OriginatorId;
				break;
			case SyncRecordField.Hash:
				if (DefaultStream != null)
				{
					Hash = DefaultStream.XorHash;
				}
				break;
			case SyncRecordField.VersionToken:
				VersionToken = VersionTokenFromListItem(item);
				break;
			case SyncRecordField.Permissions:
				Permissions = PermissionsFromListItem(item);
				break;
			case SyncRecordField.CheckedOutFileInfo:
				if (item.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					SetCheckedOutStateFromListItem(item);
				}
				break;
			case SyncRecordField.WriteValidationToken:
				if (item.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					WriteValidationToken = item.WriteValidationToken;
				}
				break;
			case SyncRecordField.DirtyState:
				IsDirty = !m_bDocumentCleanedUp && item.FileSystemObjectType == SPFileSystemObjectType.File && SyncUtils.EnableListSchemaVersionCheck(item.ParentList) && ((item.ListSchemaVersion.HasValue && item.ListSchemaVersion.Value != item.ParentList.ListSchemaVersion && item.IsParsable) || item.IsDirty);
				break;
			case SyncRecordField.UnifiedCompliancePolicyUIAction:
				UnifiedCompliancePolicyUIAction = item.GetValue("_ip_UnifiedCompliancePolicyUIAction", bThrowException: false) as string;
				break;
			case SyncRecordField.SharedWithUsers:
				if (item.Properties.ContainsKey("SharedWithUsers") && item.Properties["SharedWithUsers"] != null)
				{
					SharedWithUsers = item.Properties["SharedWithUsers"] as string;
				}
				break;
			case SyncRecordField.Author:
				Author = item.GetValue("Author", bThrowException: false) as string;
				break;
			case SyncRecordField.AppAuthor:
				AppAuthor = item.GetValue("AppAuthor", bThrowException: false) as string;
				break;
			case SyncRecordField.DatePictureTaken:
				if (item.Properties.ContainsKey("vti_exif_DatePictureTaken") && item.Properties["vti_exif_DatePictureTaken"] != null)
				{
					DatePictureTaken = (item.Properties["vti_exif_DatePictureTaken"] as DateTime?).GetValueOrDefault().ToUniversalTime();
				}
				break;
			case SyncRecordField.IrmState:
				if (item.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					SetIrmStateFromListItem(item);
				}
				break;
			case SyncRecordField.VirusStatus:
			{
				string value3 = item["_VirusStatus"] as string;
				SPVirusCheckStatus? virusStatus = null;
				if (!string.IsNullOrEmpty(value3))
				{
					virusStatus = (SPVirusCheckStatus?)Enum.Parse(typeof(SPVirusCheckStatus), value3);
				}
				VirusStatus = virusStatus;
				break;
			}
			case SyncRecordField.SharingLevel:
				if (item.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && SyncRequestContext != null && SyncRequestContext.EmitSharingLevel)
				{
					string text = item.GetValue("PrincipalCount", bThrowException: false) as string;
					if (!string.IsNullOrEmpty(text) && !text.Equals("0", StringComparison.InvariantCulture))
					{
						SharingLevel = SharingLevel.Shared;
					}
				}
				break;
			case SyncRecordField.SpecialFolderType:
			{
				if (SPFileSystemObjectType.Folder == item.FileSystemObjectType && item.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && SyncRequestContext != null && SyncRequestContext.EmitSpecialFolders && item.ParentList.SpecialFolderInfo.TryGetValue(item.UniqueId, out var value))
				{
					SpecialFolderType = value;
				}
				break;
			}
			case SyncRecordField.MediaServiceFastMetadata:
				MediaServiceFastMetadata = item.GetValue("MediaServiceFastMetadata", bThrowException: false) as string;
				break;
			default:
				ULS.SendTraceTag(4485411u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncRecord.CopyDataFromListItem: unknown sync record field. field={0}", item2);
				break;
			case SyncRecordField.DateCreatedOnClient:
			case SyncRecordField.DateModifiedOnClient:
				break;
			}
		}
	}

	private void SetIrmStateFromListItem(SPListItem item)
	{
		if (item.EffectiveIndividualIrmEnabled)
		{
			DocumentIrmState documentIrmState = new DocumentIrmState();
			documentIrmState.Enabled = true;
			if (item.DocumentAccessExpireEnabled)
			{
				documentIrmState.DocumentAccessExpireDays = item.DocumentAccessExpireDays;
			}
			int? num2;
			int? num = (num2 = item.Properties["vti_IrmPolicySettingsVersion"] as int?);
			if (num.HasValue)
			{
				documentIrmState.PolicyState = num2.Value;
			}
			IrmState = documentIrmState;
		}
	}

	private void RecalculateHashIfNullOrForced(SPListItem item)
	{
		if (m_defaultStream.XorHash == null || ForceRecalculateHash)
		{
			if (ForceRecalculateHash)
			{
				ULS.SendTraceTag(18093062u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Recalculating hash due to X-ForceRecalculateHash header");
			}
			m_defaultStream = ForceHashRecalc(item.File, m_defaultStream, out var outETag);
			ETag = outETag;
			m_bDocumentCleanedUp = true;
		}
	}

	internal static VersionToken VersionTokenFromListItem(SPListItem item)
	{
		VersionToken versionToken = null;
		try
		{
			if (!SPKillSwitch.IsActivated(s_guidDisableBSNVersionToken, "11/30/2016", "SNAP_DisableBSNVersionToken") && item.ParentList != null && !SPUtility.IsMySiteDocumentLibrary(item.ParentList.BaseTemplate) && item.FileSystemObjectType == SPFileSystemObjectType.File)
			{
				object value = item.GetValue("BSN", bThrowException: false);
				if (value != null)
				{
					ulong bsn = Convert.ToUInt64(value);
					versionToken = new BsnVersionToken(bsn);
				}
			}
		}
		catch
		{
			ULS.SendTraceTag(20812037u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRecord.VersionTokenFromListItem: unable to retrieve BSN from list item.");
		}
		if (versionToken == null)
		{
			try
			{
				int num = (int)item["_UIVersion"];
				uint major = (uint)(num / SPListItem.MAX_MINORVERSION);
				uint minor = (uint)(num % SPListItem.MAX_MINORVERSION);
				versionToken = new MajorMinorVersionToken(major, minor);
			}
			catch
			{
				ULS.SendTraceTag(8759490u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecord.VersionTokenFromListItem: unable to retrieve UIVersion from list item.");
			}
		}
		return versionToken;
	}

	protected Permissions PermissionsFromBasePermissions(SPBasePermissions perms, SPFileSystemObjectType type)
	{
		Permissions permissions = Permissions.None;
		if (perms.HasFlag(SPBasePermissions.OpenItems))
		{
			permissions |= Permissions.Read;
		}
		if (perms.HasFlag(SPBasePermissions.EditListItems))
		{
			permissions |= Permissions.Edit;
		}
		if (perms.HasFlag(SPBasePermissions.AddListItems) && type == SPFileSystemObjectType.Folder)
		{
			permissions |= Permissions.Add;
		}
		if (perms.HasFlag(SPBasePermissions.DeleteListItems))
		{
			permissions |= Permissions.Delete;
		}
		if (perms.HasFlag(SPBasePermissions.ViewListItems))
		{
			permissions |= Permissions.View;
		}
		return permissions;
	}

	protected Permissions PermissionsFromListItem(SPListItem item)
	{
		Permissions permissions = PermissionsFromBasePermissions(item.EffectiveBasePermissions, item.FileSystemObjectType);
		if (item.FileSystemObjectType == SPFileSystemObjectType.File && !permissions.HasFlag(Permissions.Read) && permissions.HasFlag(Permissions.View) && !item.ServerRedirected && (!item.EffectiveBasePermissions.HasFlag(SPBasePermissions.ViewItemsRequiresOpen) || item.EffectiveBasePermissions.HasFlag(SPBasePermissions.OpenItems)))
		{
			permissions |= Permissions.Read;
		}
		SPBasePermissions effectiveBasePermissions = item.EffectiveBasePermissions;
		if (!effectiveBasePermissions.HasFlag(SPBasePermissions.AddAndCustomizePages) && !SyncPolicySettings.CanUploadFilesWithNoExecuteFlag(item.ParentList))
		{
			SPFileExtensionsCollection internalWebFileExtensions = item.ParentList.ParentWeb.Site.WebApplication.InternalWebFileExtensions;
			string extension = string.Empty;
			try
			{
				extension = System.IO.Path.GetExtension(item.Name);
			}
			catch
			{
				ULS.SendTraceTag(18748288u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "File name contains invalid chars. List item Id: {0}", item.UniqueId.ToString());
			}
			if (internalWebFileExtensions.ContainExtension(extension))
			{
				permissions &= ~Permissions.Read;
				permissions &= ~Permissions.Edit;
			}
		}
		return permissions;
	}

	private void SetCheckedOutStateFromListItem(SPListItem item)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.CurrentUser == null)
		{
			return;
		}
		CheckedOutFileInfo = new CheckedOutFileInfo();
		string text = item["CheckedOutUserId"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(text);
		if (!string.IsNullOrEmpty(sPFieldLookupValue.LookupValue))
		{
			int iD = SPContext.Current.Web.CurrentUser.ID;
			CheckedOutFileInfo.CheckedOutState = ((sPFieldLookupValue.LookupValue == iD.ToString(CultureInfo.InvariantCulture)) ? CheckedOutState.Self : CheckedOutState.Other);
			string text2 = item["CheckedOutTitle"] as string;
			if (!string.IsNullOrEmpty(text2))
			{
				sPFieldLookupValue = new SPFieldLookupValue(text2);
				CheckedOutFileInfo.CheckedOutByUser = sPFieldLookupValue.LookupValue;
			}
		}
	}

	private void InitializeLazyField(SyncRecordField field)
	{
		if (m_LazyInitvalues.ContainsKey(field))
		{
			this[field] = m_LazyInitvalues[field]();
		}
	}
}
