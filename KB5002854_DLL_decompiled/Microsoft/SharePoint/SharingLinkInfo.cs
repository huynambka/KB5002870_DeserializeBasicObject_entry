using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "43647532-53C0-489A-A800-B51F5A3804A2", Name = "SharingLinkInfo", ValueObject = true)]
public class SharingLinkInfo
{
	private Guid m_shareId = Guid.Empty;

	private SharingLinkKind m_linkKind;

	private DateTime? m_expirationDateTime;

	private string m_url;

	private bool m_isActive;

	private bool m_allowsAnonymousAccess;

	private bool m_restrictedShareMembership;

	private bool m_isEditLink;

	private bool m_isReviewLink;

	private bool m_isFormsLink;

	private bool m_requiresPassword;

	private bool m_hasExternalGuestInvitees;

	private DateTime? m_expirationModifiedDate;

	private Principal m_createdBy;

	private DateTime? m_createdDateTime;

	private Principal m_lastModifiedBy;

	private DateTime? m_lastModifiedDateTime;

	private List<LinkInvitation> m_sharingLinkInvitations;

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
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

	[ClientCallableProperty(SetProperty = false)]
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

	[ClientCallableProperty(SetProperty = false)]
	public string Expiration
	{
		get
		{
			if (!m_expirationDateTime.HasValue)
			{
				return string.Empty;
			}
			return m_expirationDateTime.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_expirationDateTime = null;
			}
			else
			{
				m_expirationDateTime = SPSharingUtility.ParseExpirationDate(value);
			}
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

	[ClientCallableProperty(SetProperty = false)]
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

	[ClientCallableProperty(SetProperty = false)]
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

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool IsUnhealthy { get; internal set; }

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool AllowsAnonymousAccess
	{
		get
		{
			return m_allowsAnonymousAccess;
		}
		set
		{
			m_allowsAnonymousAccess = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool IsEditLink
	{
		get
		{
			return m_isEditLink;
		}
		set
		{
			m_isEditLink = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool IsReviewLink
	{
		get
		{
			return m_isReviewLink;
		}
		set
		{
			m_isReviewLink = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool IsFormsLink
	{
		get
		{
			return m_isFormsLink;
		}
		set
		{
			m_isFormsLink = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool RestrictedShareMembership
	{
		get
		{
			return m_restrictedShareMembership;
		}
		set
		{
			m_restrictedShareMembership = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool RequiresPassword
	{
		get
		{
			return m_requiresPassword;
		}
		set
		{
			m_requiresPassword = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool HasExternalGuestInvitees
	{
		get
		{
			return m_hasExternalGuestInvitees;
		}
		set
		{
			m_hasExternalGuestInvitees = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal Principal CreatedBy
	{
		get
		{
			return m_createdBy;
		}
		set
		{
			m_createdBy = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal Principal LastModifiedBy
	{
		get
		{
			return m_lastModifiedBy;
		}
		set
		{
			m_lastModifiedBy = value;
		}
	}

	public DateTime? CreatedDate
	{
		get
		{
			return m_createdDateTime;
		}
		set
		{
			m_createdDateTime = ((value.HasValue && value < DateTime.MaxValue) ? value : ((DateTime?)null));
		}
	}

	public DateTime? LastModifiedDate
	{
		get
		{
			return m_lastModifiedDateTime;
		}
		set
		{
			m_lastModifiedDateTime = ((value.HasValue && value < DateTime.MaxValue) ? value : ((DateTime?)null));
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public string Created
	{
		get
		{
			if (!m_createdDateTime.HasValue)
			{
				return string.Empty;
			}
			return m_createdDateTime.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_createdDateTime = null;
			}
			else
			{
				m_createdDateTime = SPSharingUtility.ParseExpirationDate(value);
			}
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public string LastModified
	{
		get
		{
			if (!m_lastModifiedDateTime.HasValue)
			{
				return string.Empty;
			}
			return m_lastModifiedDateTime.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_lastModifiedDateTime = null;
			}
			else
			{
				m_lastModifiedDateTime = SPSharingUtility.ParseExpirationDate(value);
			}
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal List<LinkInvitation> Invitations
	{
		get
		{
			return m_sharingLinkInvitations;
		}
		set
		{
			m_sharingLinkInvitations = value;
		}
	}

	internal SharingLinkStatus SharingLinkStatus { get; set; }

	internal int SharingGroupId { get; set; }

	public SharingLinkInfo()
	{
		m_isActive = true;
	}

	public SharingLinkInfo(SharingLinkKind linkKind, Guid? shareId = null)
		: this()
	{
		m_linkKind = linkKind;
		if (shareId.HasValue)
		{
			m_shareId = shareId.Value;
		}
	}

	public SharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime, Guid? shareId = null)
		: this(linkKind, shareId)
	{
		m_expirationDateTime = ((expirationDateTime.HasValue && expirationDateTime < DateTime.MaxValue) ? expirationDateTime : ((DateTime?)null));
	}

	public SharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime, string url, bool isActive, Guid? shareId = null)
		: this(linkKind, expirationDateTime, shareId)
	{
		m_url = url;
		m_isActive = isActive;
	}
}
