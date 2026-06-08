using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal class InternalSharingLinkInfo
{
	private SharingLinkKind m_linkKind;

	private string m_url;

	private bool m_isActive;

	private bool m_isDeleted;

	private DateTime? m_expirationDateTime;

	private DateTime? m_expirationModifiedDate;

	private Guid m_shareId;

	private bool m_shareIdIsRecorded;

	private string m_authKey;

	private SPSharedObjectType m_objectType;

	private int m_createdById;

	private int m_lastModifiedById;

	private DateTime? m_createdDate;

	private DateTime? m_lastModifiedDate;

	private ulong m_flags;

	private int m_groupId;

	private int m_roleDefinitionId;

	private bool m_hasLinkClaim;

	private string m_passwordHash;

	private DateTime? m_passwordLastChanged;

	private int m_passwordLastChangedById;

	private List<Invitee> m_invitees;

	private List<int> m_priorAssociatedUsers;

	public SharingLinkKind LinkKind
	{
		get
		{
			return m_linkKind;
		}
		set
		{
			m_linkKind = value;
		}
	}

	public DateTime? ExpirationDateTime
	{
		get
		{
			return m_expirationDateTime;
		}
		set
		{
			m_expirationDateTime = ((value.HasValue && value < DateTime.MaxValue) ? value : ((DateTime?)null));
			m_expirationModifiedDate = DateTime.UtcNow;
		}
	}

	public DateTime? ExpirationModifiedDate
	{
		get
		{
			return m_expirationModifiedDate;
		}
		set
		{
			m_expirationModifiedDate = ((value.HasValue && value < DateTime.MaxValue) ? value : ((DateTime?)null));
		}
	}

	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	public bool IsActive
	{
		get
		{
			return m_isActive;
		}
		set
		{
			m_isActive = value;
		}
	}

	public bool IsDeleted
	{
		get
		{
			return m_isDeleted;
		}
		set
		{
			m_isDeleted = value;
		}
	}

	public Guid ShareId
	{
		get
		{
			return m_shareId;
		}
		set
		{
			m_shareId = value;
		}
	}

	public int GroupId
	{
		get
		{
			return m_groupId;
		}
		set
		{
			m_groupId = value;
		}
	}

	public SPSharedObjectType ObjectType
	{
		get
		{
			return m_objectType;
		}
		set
		{
			m_objectType = value;
		}
	}

	public int CreatedById
	{
		get
		{
			return m_createdById;
		}
		set
		{
			m_createdById = value;
		}
	}

	public int LastModifiedById
	{
		get
		{
			return m_lastModifiedById;
		}
		set
		{
			m_lastModifiedById = value;
		}
	}

	public DateTime? CreatedDate
	{
		get
		{
			return m_createdDate;
		}
		set
		{
			m_createdDate = value;
		}
	}

	public DateTime? LastModifiedDate
	{
		get
		{
			return m_lastModifiedDate;
		}
		set
		{
			m_lastModifiedDate = value;
		}
	}

	public ulong Flags
	{
		get
		{
			return m_flags;
		}
		set
		{
			m_flags = value;
		}
	}

	public int RoleDefinitionId
	{
		get
		{
			return m_roleDefinitionId;
		}
		set
		{
			m_roleDefinitionId = value;
		}
	}

	public bool ShareIdIsRecorded
	{
		get
		{
			return m_shareIdIsRecorded;
		}
		set
		{
			m_shareIdIsRecorded = value;
		}
	}

	public bool HasLinkClaim
	{
		get
		{
			return m_hasLinkClaim;
		}
		set
		{
			m_hasLinkClaim = value;
		}
	}

	internal string AuthKey
	{
		get
		{
			return m_authKey;
		}
		set
		{
			m_authKey = value;
		}
	}

	internal string PasswordHash
	{
		get
		{
			return m_passwordHash;
		}
		set
		{
			m_passwordHash = value;
		}
	}

	internal DateTime? PasswordLastChanged
	{
		get
		{
			return m_passwordLastChanged;
		}
		set
		{
			m_passwordLastChanged = value;
		}
	}

	internal int PasswordLastChangedById
	{
		get
		{
			return m_passwordLastChangedById;
		}
		set
		{
			m_passwordLastChangedById = value;
		}
	}

	internal List<Invitee> Invitees
	{
		get
		{
			return m_invitees;
		}
		set
		{
			m_invitees = value;
		}
	}

	internal List<int> PriorAssociatedUsers
	{
		get
		{
			return m_priorAssociatedUsers;
		}
		set
		{
			m_priorAssociatedUsers = value;
		}
	}

	public InternalSharingLinkInfo()
	{
		m_shareId = Guid.NewGuid();
		m_isActive = true;
	}

	public InternalSharingLinkInfo(SharingLinkKind linkKind)
		: this()
	{
		m_linkKind = linkKind;
	}

	public InternalSharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime)
		: this(linkKind)
	{
		m_expirationDateTime = ((expirationDateTime.HasValue && expirationDateTime < DateTime.MaxValue) ? expirationDateTime : ((DateTime?)null));
		m_expirationModifiedDate = DateTime.UtcNow;
	}

	public InternalSharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime, string url, bool isActive)
		: this(linkKind, expirationDateTime)
	{
		m_url = url;
		m_isActive = isActive;
	}

	internal InternalSharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime, string url, bool isActive, int groupId, Guid shareId, string authKey, int createdById, int lastModifiedById, DateTime? createdDate, DateTime? lastModifiedDate, SPSharedObjectType objectType, SPShareFlags flags, int roleDefinitionId, bool isDeleted, bool hasLinkClaim, string passwordHash, DateTime? passwordLastChanged, int passwordLastChangedById, List<Invitee> invitees, List<int> priorAssociatedUsers)
		: this(linkKind, expirationDateTime, url, isActive)
	{
		m_groupId = groupId;
		m_shareId = shareId;
		m_authKey = authKey;
		m_objectType = objectType;
		m_createdById = createdById;
		m_lastModifiedById = lastModifiedById;
		m_createdDate = createdDate;
		m_lastModifiedDate = lastModifiedDate;
		m_flags = (ulong)flags;
		m_roleDefinitionId = roleDefinitionId;
		m_hasLinkClaim = hasLinkClaim;
		m_passwordHash = passwordHash;
		m_passwordLastChanged = passwordLastChanged;
		m_passwordLastChangedById = passwordLastChangedById;
		m_invitees = invitees;
		m_priorAssociatedUsers = priorAssociatedUsers;
		m_isDeleted = isDeleted;
	}

	internal bool IsSameAuthKey(string authKey)
	{
		if (string.IsNullOrEmpty(AuthKey) && string.IsNullOrEmpty(authKey))
		{
			return true;
		}
		return SPUtility.CryptSafeEquals(AuthKey, authKey);
	}
}
