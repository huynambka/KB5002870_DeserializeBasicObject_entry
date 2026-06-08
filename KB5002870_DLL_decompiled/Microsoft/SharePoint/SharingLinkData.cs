using System;
using System.Globalization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "28A0779D-8BC1-4F12-8D19-23FD631BEA10", Name = "SharingLinkData", ValueObject = true, IsBeta = true)]
public class SharingLinkData
{
	private Guid m_objectId = Guid.Empty;

	private Guid m_shareId = Guid.Empty;

	private SPSharedObjectType m_objectType;

	private SharingLinkKind m_linkKind;

	private DateTime? m_expirationDateTime;

	private bool m_isAnonymous;

	private bool m_isFormsLink;

	private bool m_isWritable;

	private bool m_isReviewLink;

	private bool m_isSharingLink;

	private bool m_isPasswordProtectedLink;

	private bool m_restrictedShareMembership;

	private bool m_hasExternalGuestInvitees;

	private bool m_isOriginatedFromSharingFlow;

	[ClientCallableProperty]
	public Guid ObjectUniqueId
	{
		get
		{
			return m_objectId;
		}
		set
		{
			m_objectId = value;
		}
	}

	[ClientCallableProperty]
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

	[ClientCallableProperty(IsBeta = true)]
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

	[ClientCallableProperty]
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

	[ClientCallableProperty]
	public bool IsAnonymous
	{
		get
		{
			return m_isAnonymous;
		}
		set
		{
			m_isAnonymous = value;
		}
	}

	[ClientCallableProperty]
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

	[ClientCallableProperty]
	public bool IsSharingLink
	{
		get
		{
			return m_isSharingLink;
		}
		set
		{
			m_isSharingLink = value;
		}
	}

	[ClientCallableProperty]
	public bool IsWritable
	{
		get
		{
			return m_isWritable;
		}
		set
		{
			m_isWritable = value;
		}
	}

	[ClientCallableProperty]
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

	[ClientCallableProperty(IsBeta = true)]
	public bool RequiresPassword
	{
		get
		{
			return m_isPasswordProtectedLink;
		}
		set
		{
			m_isPasswordProtectedLink = value;
		}
	}

	[ClientCallableProperty(IsBeta = true)]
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

	[ClientCallableProperty(IsBeta = true)]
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

	[ClientCallableProperty]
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

	[ClientCallableProperty(IsBeta = true)]
	internal bool IsOriginatedFromSharingFlow
	{
		get
		{
			return m_isOriginatedFromSharingFlow;
		}
		set
		{
			m_isOriginatedFromSharingFlow = value;
		}
	}

	public SharingLinkData()
	{
	}

	public SharingLinkData(Guid objectId, SPSharedObjectType objectType, SharingLinkKind linkKind)
		: this()
	{
		m_objectId = objectId;
		m_objectType = objectType;
		m_linkKind = linkKind;
	}
}
