using System;
using System.IO;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal sealed class SyncChange : SyncRecordBase, IEquatable<SyncChange>
{
	public CrudUpdateType CrudUpdateType { get; set; }

	public bool IsReplay { get; set; }

	public string OldETag { get; set; }

	public WriteMode WriteMode { get; set; }

	public WriteStatus WriteStatus { get; set; }

	public SyncView View { get; set; }

	public MemoryStream DocumentContent { get; set; }

	public DateTime DateModified
	{
		get
		{
			if (ContainsField(SyncRecordField.DateModified))
			{
				return (DateTime)base[SyncRecordField.DateModified];
			}
			return DateTime.MinValue;
		}
		set
		{
			base[SyncRecordField.DateModified] = value;
		}
	}

	public long BytesCommitted
	{
		get
		{
			if (m_defaultStream != null)
			{
				return m_defaultStream.Size;
			}
			return 0L;
		}
	}

	public Guid FragmentSessionID
	{
		get
		{
			if (m_defaultStream != null)
			{
				return m_defaultStream.FragmentId;
			}
			return Guid.Empty;
		}
	}

	public long DataSize
	{
		get
		{
			if (m_defaultStream != null)
			{
				return m_defaultStream.Size;
			}
			return 0L;
		}
	}

	public DateTime DateModifiedOnClient
	{
		get
		{
			if (ContainsField(SyncRecordField.DateModifiedOnClient))
			{
				return (DateTime)base[SyncRecordField.DateModifiedOnClient];
			}
			return DateTime.MinValue;
		}
	}

	public DateTime DateCreatedOnClient
	{
		get
		{
			if (ContainsField(SyncRecordField.DateCreatedOnClient))
			{
				return (DateTime)base[SyncRecordField.DateCreatedOnClient];
			}
			return DateTime.MinValue;
		}
	}

	internal PerformanceTrace PerformanceTrace { get; private set; }

	internal bool IsFileCopyChange
	{
		get
		{
			if (base.DefaultStream != null)
			{
				return base.DefaultStream.SourceSegment != null;
			}
			return false;
		}
	}

	internal byte[] ExpectedFinalDataHash
	{
		get
		{
			if (m_defaultStream != null)
			{
				return m_defaultStream.ExpectedFinalDataHash;
			}
			return null;
		}
	}

	public SyncChange()
		: this(SyncView.NotSet)
	{
	}

	public SyncChange(SyncView view)
	{
		View = view;
		base.IsDeleted = false;
		WriteStatus = WriteStatus.Unknown;
		DateModified = DateTime.MinValue;
	}

	public SyncChange(SPList list)
		: this()
	{
		InitFromList(list, initTotalSize: false);
	}

	private SyncChange(SPListItem item, ISyncView view)
		: this()
	{
		if (item == null)
		{
			throw new SyncNotSupportedException("The file or folder doesn't associate with a list item.");
		}
		base.ItemType = ((SPFileSystemObjectType.Folder != item.FileSystemObjectType) ? SyncItemType.Document : SyncItemType.Folder);
		if (base.ItemType != SyncItemType.Folder && base.ItemType != SyncItemType.Document)
		{
			ULS.SendTraceTag(4485442u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncChange: invalid item type[{0}]", base.ItemType);
			throw new SyncServerException("Invalid item type");
		}
		CopyDataFromListItem(item, view);
		base.Key = base.ResourceID;
		base.ParentKey = base.ParentResourceID;
	}

	public SyncChange(ISPFileSyncObject fileSyncObj, ISyncView view, string currentETag)
		: this(fileSyncObj.Item, view)
	{
		base.ETag = currentETag;
	}

	public SyncChange(SPFile file, string currentETag, SPFileBITSStreamInfo bitsStreamInfo, bool isReplay, SyncRequestContext syncRequestContext)
		: this()
	{
		CopyDataFromListItem(file.Item, SyncViews.SkyDriveCrudView.Instance);
		bool flag = (syncRequestContext == null || !syncRequestContext.IsMacBetaClient) && ShouldReturnDummyETag(bitsStreamInfo);
		CopyDataFromBITSStreamInfo(bitsStreamInfo);
		base.ETag = (flag ? (currentETag + ",") : currentETag);
		IsReplay = isReplay;
		if (syncRequestContext != null && syncRequestContext.PerformanceTracer != null)
		{
			PerformanceTrace = syncRequestContext.PerformanceTracer.GetCurrentTrace();
		}
	}

	public bool Equals(SyncChange other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (base.ETag.Equals(other.ETag) && base.InternalID.Equals(other.InternalID) && base.ResourceID.Equals(other.ResourceID))
		{
			return base.ParentResourceID.Equals(other.ResourceID);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = ((base.ETag != null) ? base.ETag.GetHashCode() : 0);
		int num2 = ((!ContainsField(SyncRecordField.ID)) ? base.InternalID.GetHashCode() : 0);
		int num3 = ((base.ResourceID != null) ? base.ResourceID.GetHashCode() : 0);
		int num4 = ((base.ParentResourceID != null) ? base.ParentResourceID.GetHashCode() : 0);
		return num ^ num2 ^ num3 ^ num4;
	}

	private bool ShouldReturnDummyETag(SPFileBITSStreamInfo bitsStreamInfo)
	{
		bool result = false;
		if (!base.DefaultStream.StreamEqualTo(bitsStreamInfo))
		{
			ULS.SendTraceTag(16876947u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Will return dummy ETag.");
			result = true;
		}
		return result;
	}
}
