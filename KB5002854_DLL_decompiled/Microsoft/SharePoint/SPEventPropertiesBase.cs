using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.RemoteApp;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public abstract class SPEventPropertiesBase
{
	private Guid m_siteId;

	private string m_receiverData;

	private SPEventReceiverStatus m_status;

	private SPEventReceiverType m_eventType;

	[NonSerialized]
	private string m_redirectUrl;

	[NonSerialized]
	private bool m_marshalOnDemand;

	[NonSerialized]
	private string m_errorMessage;

	[NonSerialized]
	private SPUserToken m_eventUserToken;

	[NonSerialized]
	private SPUserToken m_originatingUserToken;

	[NonSerialized]
	private ulong m_CachedSubSettingFlags;

	internal bool MarshalOnDemand
	{
		get
		{
			return m_marshalOnDemand;
		}
		set
		{
			if (m_marshalOnDemand && !value)
			{
				MarshalData();
				m_marshalOnDemand = false;
			}
			else
			{
				m_marshalOnDemand = value;
			}
		}
	}

	public string ReceiverData => m_receiverData;

	[Obsolete("Use Status")]
	[SubsetCallableIncludeObsoleteMember]
	public bool Cancel
	{
		get
		{
			return SPEventReceiverStatus.Continue != m_status;
		}
		set
		{
			m_status = (value ? SPEventReceiverStatus.CancelWithError : SPEventReceiverStatus.Continue);
		}
	}

	public SPEventReceiverStatus Status
	{
		get
		{
			return m_status;
		}
		set
		{
			m_status = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return m_errorMessage;
		}
		set
		{
			m_errorMessage = value;
		}
	}

	[Obsolete("Default list forms are committed through asynchronous XmlHttpRequests, so redirect urls specified in this way aren't followed by default.  In order to force a list form to follow a cancelation redirect url, set the list form web part's CSRRenderMode property to CSRRenderMode.ServerRender")]
	[SubsetCallableIncludeObsoleteMember]
	public string RedirectUrl
	{
		get
		{
			return m_redirectUrl;
		}
		set
		{
			m_redirectUrl = value;
		}
	}

	internal string Url { get; set; }

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	protected internal SPUserToken EventUserToken => m_eventUserToken;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPUserToken OriginatingUserToken => m_originatingUserToken;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool TenantTagPolicyEnabled => (m_CachedSubSettingFlags & 0x8000) != 0;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool TenantHoldEnabled => (m_CachedSubSettingFlags & 0x40000) != 0;

	public SPEventReceiverType EventType
	{
		get
		{
			return m_eventType;
		}
		protected set
		{
			m_eventType = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		protected internal set
		{
			m_siteId = value;
		}
	}

	internal ulong CachedSubSettingFlags
	{
		get
		{
			return m_CachedSubSettingFlags;
		}
		set
		{
			m_CachedSubSettingFlags = value;
		}
	}

	internal SPEventPropertiesBase(bool marshalOnDemand)
	{
		m_marshalOnDemand = marshalOnDemand;
	}

	internal void SetReceiverData(string receiverData)
	{
		m_receiverData = receiverData;
	}

	internal abstract void MarshalData();

	internal void SetUserTokens()
	{
		m_originatingUserToken = SPSecurity.OriginatingUserToken;
		if (m_originatingUserToken == null)
		{
			m_originatingUserToken = SPSecurity.GetDefaultUserToken();
		}
	}

	internal void SetUserTokens(byte[] userTokenBytes)
	{
		m_eventUserToken = new SPUserToken(userTokenBytes);
		m_originatingUserToken = SPSecurity.OriginatingUserToken;
		if (m_originatingUserToken == null)
		{
			m_originatingUserToken = m_eventUserToken;
		}
	}

	internal static bool IsEventTypeForItem(SPEventReceiverType type)
	{
		switch (type)
		{
		case SPEventReceiverType.ItemAdding:
		case SPEventReceiverType.ItemUpdating:
		case SPEventReceiverType.ItemDeleting:
		case SPEventReceiverType.ItemCheckingIn:
		case SPEventReceiverType.ItemCheckingOut:
		case SPEventReceiverType.ItemUncheckingOut:
		case SPEventReceiverType.ItemAttachmentAdding:
		case SPEventReceiverType.ItemAttachmentDeleting:
		case SPEventReceiverType.ItemFileMoving:
		case SPEventReceiverType.ItemVersionDeleting:
		case SPEventReceiverType.ItemAdded:
		case SPEventReceiverType.ItemUpdated:
		case SPEventReceiverType.ItemDeleted:
		case SPEventReceiverType.ItemCheckedIn:
		case SPEventReceiverType.ItemCheckedOut:
		case SPEventReceiverType.ItemUncheckedOut:
		case SPEventReceiverType.ItemAttachmentAdded:
		case SPEventReceiverType.ItemAttachmentDeleted:
		case SPEventReceiverType.ItemFileMoved:
		case SPEventReceiverType.ItemFileConverted:
		case SPEventReceiverType.ItemVersionDeleted:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsEventTypeForItem(SPRemoteEventType type)
	{
		switch (type)
		{
		case SPRemoteEventType.ItemAdding:
		case SPRemoteEventType.ItemUpdating:
		case SPRemoteEventType.ItemDeleting:
		case SPRemoteEventType.ItemCheckingIn:
		case SPRemoteEventType.ItemCheckingOut:
		case SPRemoteEventType.ItemUncheckingOut:
		case SPRemoteEventType.ItemAttachmentAdding:
		case SPRemoteEventType.ItemAttachmentDeleting:
		case SPRemoteEventType.ItemFileMoving:
		case SPRemoteEventType.ItemVersionDeleting:
		case SPRemoteEventType.ItemAdded:
		case SPRemoteEventType.ItemUpdated:
		case SPRemoteEventType.ItemDeleted:
		case SPRemoteEventType.ItemCheckedIn:
		case SPRemoteEventType.ItemCheckedOut:
		case SPRemoteEventType.ItemUncheckedOut:
		case SPRemoteEventType.ItemAttachmentAdded:
		case SPRemoteEventType.ItemAttachmentDeleted:
		case SPRemoteEventType.ItemFileMoved:
		case SPRemoteEventType.ItemFileConverted:
		case SPRemoteEventType.ItemVersionDeleted:
			return true;
		default:
			return false;
		}
	}
}
