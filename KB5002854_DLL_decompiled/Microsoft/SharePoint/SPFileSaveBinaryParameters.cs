using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPFileSaveBinaryParameters
{
	private string m_strLockIdMatch;

	private string m_strCheckInComment = string.Empty;

	private bool m_bCheckRequiredFields = true;

	private bool m_bCreateVersion;

	private string m_strEtagMatch;

	private Stream m_strmFileFormatMetaInfo;

	private string m_strETagNew;

	private bool m_bThrowOnVirusFound = true;

	private SPVirusCheckStatus m_vcs;

	private string m_strVirusCheckMessage;

	private TimeSpan m_lockTimeout = TimeSpan.Zero;

	private string m_lockId;

	private SPFile.SPLockType m_lockType = SPFile.SPLockType.None;

	private SPFileFragmentPartition m_partToCheck;

	private SPFileFragmentId m_fragIdToCheck;

	private SPFileFragmentPartition[] m_fragpartsToDelete;

	private ISet<string> m_partsToDelete;

	private bool m_refreshLock;

	private bool m_requireWebFilePermissions = true;

	private List<string> m_cellPartsToDelete;

	private bool m_failIfRequiredCO;

	private bool m_outIgnoredRequiredProperties;

	private bool m_validateReqFields;

	private ISPFileStreamManager m_spfstmmgr;

	private bool m_autoCheckoutOnInvalidData = true;

	private bool m_isMigrate;

	private bool m_isPublish;

	private SPUser m_modifiedby;

	private DateTime m_lastModified = DateTime.MinValue;

	private object m_varProps;

	private bool m_syncUpdate;

	private Guid m_newdocid = Guid.Empty;

	private long m_FileSizeToSave = -1L;

	private bool m_isBackgroundSave;

	private bool m_bypassMaxFileSizeCheck;

	private bool m_bypassVirusScan;

	private bool m_bypassQuotaCheck;

	private long m_nextBSN;

	private SPVirusCheckStatus m_newVirusStatus;

	private int m_newVirusVendorId;

	private string m_newVirusInfo;

	private byte[] m_newVirusInfoEx;

	private bool m_useTimeLastModified;

	private DateTime m_timeCreated = DateTime.MinValue;

	private bool m_useTimeCreated;

	private string m_multiAuthEditActivityUserIds;

	private string m_onenoteClientFileId;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal bool PersistBITSStreamInfo { get; set; }

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal Guid BITSSessionId { get; set; }

	internal SPVirusCheckStatus NewVirusStatus
	{
		get
		{
			return m_newVirusStatus;
		}
		set
		{
			m_newVirusStatus = value;
		}
	}

	internal int NewVirusVendorId
	{
		get
		{
			return m_newVirusVendorId;
		}
		set
		{
			m_newVirusVendorId = value;
		}
	}

	internal string NewVirusInfo
	{
		get
		{
			return m_newVirusInfo;
		}
		set
		{
			m_newVirusInfo = value;
		}
	}

	internal byte[] NewVirusInfoEx
	{
		get
		{
			return m_newVirusInfoEx;
		}
		set
		{
			m_newVirusInfoEx = value;
		}
	}

	internal long OutNextBSN
	{
		get
		{
			return m_nextBSN;
		}
		set
		{
			m_nextBSN = value;
		}
	}

	internal bool BypassVirusScan
	{
		get
		{
			return m_bypassVirusScan;
		}
		set
		{
			m_bypassVirusScan = value;
		}
	}

	internal bool BypassMaximumFileSizeCheck
	{
		get
		{
			return m_bypassMaxFileSizeCheck;
		}
		set
		{
			m_bypassMaxFileSizeCheck = value;
		}
	}

	internal bool BypassSiteQuotaCheck
	{
		get
		{
			return m_bypassQuotaCheck;
		}
		set
		{
			SPFarm local = SPFarm.Local;
			if (local == null || !local.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bypassQuotaCheck = value;
		}
	}

	internal bool IsBackgroundSave
	{
		get
		{
			return m_isBackgroundSave;
		}
		set
		{
			m_isBackgroundSave = value;
		}
	}

	public long FileSizeToSave
	{
		get
		{
			return m_FileSizeToSave;
		}
		set
		{
			m_FileSizeToSave = value;
		}
	}

	internal Guid NewDocId
	{
		get
		{
			return m_newdocid;
		}
		set
		{
			m_newdocid = value;
		}
	}

	internal bool SyncUpdate
	{
		get
		{
			return m_syncUpdate;
		}
		set
		{
			m_syncUpdate = value;
		}
	}

	internal object Properties
	{
		get
		{
			return m_varProps;
		}
		set
		{
			m_varProps = value;
		}
	}

	internal DateTime TimeLastModified
	{
		get
		{
			return m_lastModified;
		}
		set
		{
			m_lastModified = value;
		}
	}

	internal DateTime TimeCreated
	{
		get
		{
			return m_timeCreated;
		}
		set
		{
			m_timeCreated = value;
		}
	}

	internal bool UseTimeCreated
	{
		get
		{
			return m_useTimeCreated;
		}
		set
		{
			m_useTimeCreated = value;
		}
	}

	internal string MultiAuthEditActivityUserIds
	{
		get
		{
			return m_multiAuthEditActivityUserIds;
		}
		set
		{
			m_multiAuthEditActivityUserIds = value;
		}
	}

	internal SPUser ModifiedBy
	{
		get
		{
			return m_modifiedby;
		}
		set
		{
			m_modifiedby = value;
		}
	}

	internal bool IsMigrate
	{
		get
		{
			return m_isMigrate;
		}
		set
		{
			m_isMigrate = value;
		}
	}

	internal bool IsPublish
	{
		get
		{
			return m_isPublish;
		}
		set
		{
			m_isPublish = value;
		}
	}

	internal bool AutoCheckoutOnInvalidData
	{
		get
		{
			return m_autoCheckoutOnInvalidData;
		}
		set
		{
			m_autoCheckoutOnInvalidData = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal ISPFileStreamManager FileStreamManager
	{
		get
		{
			return m_spfstmmgr;
		}
		set
		{
			m_spfstmmgr = value;
		}
	}

	internal bool ValidateRequiredFields
	{
		get
		{
			return m_validateReqFields;
		}
		set
		{
			m_validateReqFields = value;
		}
	}

	internal bool OutIgnoredRequiredProperties
	{
		get
		{
			return m_outIgnoredRequiredProperties;
		}
		set
		{
			m_outIgnoredRequiredProperties = value;
		}
	}

	internal SPFileFragmentPartition FragmentPartitionToCheck
	{
		get
		{
			return m_partToCheck;
		}
		set
		{
			m_partToCheck = value;
		}
	}

	internal SPFileFragmentId FragmentIdToCheck
	{
		get
		{
			return m_fragIdToCheck;
		}
		set
		{
			m_fragIdToCheck = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public List<string> CellStoragePartitionsToDelete
	{
		get
		{
			return m_cellPartsToDelete;
		}
		set
		{
			m_cellPartsToDelete = value;
		}
	}

	internal SPFileFragmentPartition[] FragmentPartitionsToDelete
	{
		get
		{
			return m_fragpartsToDelete;
		}
		set
		{
			m_fragpartsToDelete = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public ISet<string> PartitionsToDelete
	{
		get
		{
			return m_partsToDelete;
		}
		set
		{
			m_partsToDelete = value;
		}
	}

	internal bool FailIfRequiredCheckout
	{
		get
		{
			return m_failIfRequiredCO;
		}
		set
		{
			m_failIfRequiredCO = value;
		}
	}

	internal SPFile.SPLockType NewLockType
	{
		get
		{
			return m_lockType;
		}
		set
		{
			m_lockType = value;
		}
	}

	internal string NewLockId
	{
		get
		{
			return m_lockId;
		}
		set
		{
			m_lockId = value;
		}
	}

	internal TimeSpan NewLockTimeout
	{
		get
		{
			return m_lockTimeout;
		}
		set
		{
			m_lockTimeout = value;
		}
	}

	internal bool RefreshLock
	{
		get
		{
			return m_refreshLock;
		}
		set
		{
			m_refreshLock = value;
		}
	}

	public string LockIdMatch
	{
		get
		{
			return m_strLockIdMatch;
		}
		set
		{
			m_strLockIdMatch = value;
		}
	}

	public string CheckInComment
	{
		get
		{
			return m_strCheckInComment;
		}
		set
		{
			m_strCheckInComment = value;
		}
	}

	public bool CheckRequiredFields
	{
		get
		{
			return m_bCheckRequiredFields;
		}
		set
		{
			m_bCheckRequiredFields = value;
		}
	}

	public bool CreateVersion
	{
		get
		{
			return m_bCreateVersion;
		}
		set
		{
			m_bCreateVersion = value;
		}
	}

	public string ETagMatch
	{
		get
		{
			return m_strEtagMatch;
		}
		set
		{
			m_strEtagMatch = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public Stream FileFormatMetaInfo
	{
		get
		{
			return m_strmFileFormatMetaInfo;
		}
		set
		{
			m_strmFileFormatMetaInfo = value;
		}
	}

	public bool ThrowOnVirusFound
	{
		get
		{
			return m_bThrowOnVirusFound;
		}
		set
		{
			m_bThrowOnVirusFound = value;
		}
	}

	public string OutETagNew
	{
		get
		{
			return m_strETagNew;
		}
		internal set
		{
			m_strETagNew = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal SPFileBITSStreamInfo OutBITSStreamInfo { get; set; }

	public SPVirusCheckStatus OutVirusCheckStatus
	{
		get
		{
			return m_vcs;
		}
		internal set
		{
			m_vcs = value;
		}
	}

	public string OutVirusCheckMessage
	{
		get
		{
			return m_strVirusCheckMessage;
		}
		internal set
		{
			m_strVirusCheckMessage = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool RequireWebFilePermissions
	{
		get
		{
			return m_requireWebFilePermissions;
		}
		set
		{
			m_requireWebFilePermissions = value;
		}
	}

	internal bool UseTimeLastModified
	{
		get
		{
			return m_useTimeLastModified;
		}
		set
		{
			m_useTimeLastModified = value;
		}
	}

	internal Guid OriginatorId { get; set; }

	internal string OneNoteClientFileId
	{
		get
		{
			return m_onenoteClientFileId;
		}
		set
		{
			m_onenoteClientFileId = value;
		}
	}
}
