using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPFileCollectionAddParameters
{
	private bool m_overwrite;

	private bool m_autoCheckoutOnInvalidData;

	private bool m_checkRequiredFields;

	private string m_strCheckInComment = string.Empty;

	private bool m_bThrowOnVirusFound = true;

	private SPVirusCheckStatus m_vcs;

	private string m_strVirusCheckMessage;

	private Stream m_fileFormatMetaInfo;

	private TimeSpan m_lockTimeout = TimeSpan.Zero;

	private string m_lockId;

	private string m_etagNew;

	private SPFile.SPLockType m_lockType = SPFile.SPLockType.None;

	private bool m_fCreateParentFolder;

	private bool m_requireWebFilePermissions = true;

	private bool m_failIfRequiredCO;

	private bool m_outIgnoredRequiredProperties;

	private bool m_validateReqFields;

	private bool m_syncUpdate;

	private object m_props;

	private Hashtable m_htProps;

	internal static SPFileCollectionAddParameters Empty = new SPFileCollectionAddParameters();

	private long m_FileSizeToSave = -1L;

	private SPFileStreamManager m_spfstmmgr;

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

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPFileStreamManager FileStreamManager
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

	public Hashtable Properties
	{
		get
		{
			return m_htProps;
		}
		set
		{
			m_htProps = value;
			DemoteProperties = true;
		}
	}

	internal bool DemoteProperties { get; private set; }

	internal object PropertiesArray
	{
		get
		{
			if (m_htProps != null)
			{
				m_props = null;
				SPUtility.UpdateArrayFromHashtable(ref m_props, m_htProps);
			}
			return m_props;
		}
		set
		{
			if (DemoteProperties)
			{
				throw new InvalidOperationException("Cannot set both Properties and PropertiesArray");
			}
			m_props = value;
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

	internal SPFile.SPLockType LockType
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

	internal string LockId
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

	internal TimeSpan LockTimeout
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

	internal bool CreateParentFolder
	{
		get
		{
			return m_fCreateParentFolder;
		}
		set
		{
			m_fCreateParentFolder = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public Stream FileFormatMetaInfo
	{
		get
		{
			return m_fileFormatMetaInfo;
		}
		set
		{
			m_fileFormatMetaInfo = value;
		}
	}

	public bool Overwrite
	{
		get
		{
			return m_overwrite;
		}
		set
		{
			m_overwrite = value;
		}
	}

	public bool AutoCheckoutOnInvalidData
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

	public bool CheckRequiredFields
	{
		get
		{
			return m_checkRequiredFields;
		}
		set
		{
			m_checkRequiredFields = value;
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

	public string OutETag
	{
		get
		{
			return m_etagNew;
		}
		internal set
		{
			m_etagNew = value;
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

	internal DateTime LastModifiedTime { get; set; }

	internal DateTime TimeCreated { get; set; }

	internal Guid BITSSessionId { get; set; }

	internal bool PersistBITSStreamInfo { get; set; }

	internal SPFileBITSStreamInfo OutBITSStreamInfo { get; set; }

	internal Guid OriginatorId { get; set; }

	public bool ForceRequiredCheckout { get; set; }
}
