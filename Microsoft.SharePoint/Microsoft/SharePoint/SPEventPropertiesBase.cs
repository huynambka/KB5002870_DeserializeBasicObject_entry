using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.RemoteApp;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001366 RID: 4966
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public abstract class SPEventPropertiesBase
	{
		// Token: 0x0600C623 RID: 50723 RVA: 0x004FD325 File Offset: 0x004FB525
		internal SPEventPropertiesBase(bool marshalOnDemand)
		{
			this.m_marshalOnDemand = marshalOnDemand;
		}

		// Token: 0x17003BCA RID: 15306
		// (get) Token: 0x0600C624 RID: 50724 RVA: 0x004FD334 File Offset: 0x004FB534
		// (set) Token: 0x0600C625 RID: 50725 RVA: 0x004FD33C File Offset: 0x004FB53C
		internal bool MarshalOnDemand
		{
			get
			{
				return this.m_marshalOnDemand;
			}
			set
			{
				if (this.m_marshalOnDemand && !value)
				{
					this.MarshalData();
					this.m_marshalOnDemand = false;
					return;
				}
				this.m_marshalOnDemand = value;
			}
		}

		// Token: 0x0600C626 RID: 50726 RVA: 0x004FD35E File Offset: 0x004FB55E
		internal void SetReceiverData(string receiverData)
		{
			this.m_receiverData = receiverData;
		}

		// Token: 0x0600C627 RID: 50727
		internal abstract void MarshalData();

		// Token: 0x17003BCB RID: 15307
		// (get) Token: 0x0600C628 RID: 50728 RVA: 0x004FD367 File Offset: 0x004FB567
		public string ReceiverData
		{
			get
			{
				return this.m_receiverData;
			}
		}

		// Token: 0x17003BCC RID: 15308
		// (get) Token: 0x0600C629 RID: 50729 RVA: 0x004FD36F File Offset: 0x004FB56F
		// (set) Token: 0x0600C62A RID: 50730 RVA: 0x004FD37D File Offset: 0x004FB57D
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("Use Status")]
		public bool Cancel
		{
			get
			{
				return SPEventReceiverStatus.Continue != this.m_status;
			}
			set
			{
				this.m_status = (value ? SPEventReceiverStatus.CancelWithError : SPEventReceiverStatus.Continue);
			}
		}

		// Token: 0x17003BCD RID: 15309
		// (get) Token: 0x0600C62B RID: 50731 RVA: 0x004FD38C File Offset: 0x004FB58C
		// (set) Token: 0x0600C62C RID: 50732 RVA: 0x004FD394 File Offset: 0x004FB594
		public SPEventReceiverStatus Status
		{
			get
			{
				return this.m_status;
			}
			set
			{
				this.m_status = value;
			}
		}

		// Token: 0x17003BCE RID: 15310
		// (get) Token: 0x0600C62D RID: 50733 RVA: 0x004FD39D File Offset: 0x004FB59D
		// (set) Token: 0x0600C62E RID: 50734 RVA: 0x004FD3A5 File Offset: 0x004FB5A5
		public string ErrorMessage
		{
			get
			{
				return this.m_errorMessage;
			}
			set
			{
				this.m_errorMessage = value;
			}
		}

		// Token: 0x17003BCF RID: 15311
		// (get) Token: 0x0600C62F RID: 50735 RVA: 0x004FD3AE File Offset: 0x004FB5AE
		// (set) Token: 0x0600C630 RID: 50736 RVA: 0x004FD3B6 File Offset: 0x004FB5B6
		[Obsolete("Default list forms are committed through asynchronous XmlHttpRequests, so redirect urls specified in this way aren't followed by default.  In order to force a list form to follow a cancelation redirect url, set the list form web part's CSRRenderMode property to CSRRenderMode.ServerRender")]
		[SubsetCallableIncludeObsoleteMember]
		public string RedirectUrl
		{
			get
			{
				return this.m_redirectUrl;
			}
			set
			{
				this.m_redirectUrl = value;
			}
		}

		// Token: 0x17003BD0 RID: 15312
		// (get) Token: 0x0600C631 RID: 50737 RVA: 0x004FD3BF File Offset: 0x004FB5BF
		// (set) Token: 0x0600C632 RID: 50738 RVA: 0x004FD3C7 File Offset: 0x004FB5C7
		internal string Url { get; set; }

		// Token: 0x17003BD1 RID: 15313
		// (get) Token: 0x0600C633 RID: 50739 RVA: 0x004FD3D0 File Offset: 0x004FB5D0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		protected internal SPUserToken EventUserToken
		{
			get
			{
				return this.m_eventUserToken;
			}
		}

		// Token: 0x17003BD2 RID: 15314
		// (get) Token: 0x0600C634 RID: 50740 RVA: 0x004FD3D8 File Offset: 0x004FB5D8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPUserToken OriginatingUserToken
		{
			get
			{
				return this.m_originatingUserToken;
			}
		}

		// Token: 0x17003BD3 RID: 15315
		// (get) Token: 0x0600C635 RID: 50741 RVA: 0x004FD3E0 File Offset: 0x004FB5E0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool TenantTagPolicyEnabled
		{
			get
			{
				return (this.m_CachedSubSettingFlags & 32768UL) != 0UL;
			}
		}

		// Token: 0x17003BD4 RID: 15316
		// (get) Token: 0x0600C636 RID: 50742 RVA: 0x004FD3F6 File Offset: 0x004FB5F6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool TenantHoldEnabled
		{
			get
			{
				return (this.m_CachedSubSettingFlags & 262144UL) != 0UL;
			}
		}

		// Token: 0x0600C637 RID: 50743 RVA: 0x004FD40C File Offset: 0x004FB60C
		internal void SetUserTokens()
		{
			this.m_originatingUserToken = SPSecurity.OriginatingUserToken;
			if (this.m_originatingUserToken == null)
			{
				this.m_originatingUserToken = SPSecurity.GetDefaultUserToken();
			}
		}

		// Token: 0x0600C638 RID: 50744 RVA: 0x004FD42C File Offset: 0x004FB62C
		internal void SetUserTokens(byte[] userTokenBytes)
		{
			this.m_eventUserToken = new SPUserToken(userTokenBytes);
			this.m_originatingUserToken = SPSecurity.OriginatingUserToken;
			if (this.m_originatingUserToken == null)
			{
				this.m_originatingUserToken = this.m_eventUserToken;
			}
		}

		// Token: 0x0600C639 RID: 50745 RVA: 0x004FD45C File Offset: 0x004FB65C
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
				break;
			case (SPEventReceiverType)10:
				return false;
			default:
				switch (type)
				{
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
					break;
				default:
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x0600C63A RID: 50746 RVA: 0x004FD4DC File Offset: 0x004FB6DC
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
				break;
			case (SPRemoteEventType)10:
				return false;
			default:
				switch (type)
				{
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
					break;
				default:
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x17003BD5 RID: 15317
		// (get) Token: 0x0600C63B RID: 50747 RVA: 0x004FD55C File Offset: 0x004FB75C
		// (set) Token: 0x0600C63C RID: 50748 RVA: 0x004FD564 File Offset: 0x004FB764
		public SPEventReceiverType EventType
		{
			get
			{
				return this.m_eventType;
			}
			protected set
			{
				this.m_eventType = value;
			}
		}

		// Token: 0x17003BD6 RID: 15318
		// (get) Token: 0x0600C63D RID: 50749 RVA: 0x004FD56D File Offset: 0x004FB76D
		// (set) Token: 0x0600C63E RID: 50750 RVA: 0x004FD575 File Offset: 0x004FB775
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
			protected internal set
			{
				this.m_siteId = value;
			}
		}

		// Token: 0x17003BD7 RID: 15319
		// (get) Token: 0x0600C63F RID: 50751 RVA: 0x004FD57E File Offset: 0x004FB77E
		// (set) Token: 0x0600C640 RID: 50752 RVA: 0x004FD586 File Offset: 0x004FB786
		internal ulong CachedSubSettingFlags
		{
			get
			{
				return this.m_CachedSubSettingFlags;
			}
			set
			{
				this.m_CachedSubSettingFlags = value;
			}
		}

		// Token: 0x0400804A RID: 32842
		private Guid m_siteId;

		// Token: 0x0400804B RID: 32843
		private string m_receiverData;

		// Token: 0x0400804C RID: 32844
		private SPEventReceiverStatus m_status;

		// Token: 0x0400804D RID: 32845
		private SPEventReceiverType m_eventType;

		// Token: 0x0400804E RID: 32846
		[NonSerialized]
		private string m_redirectUrl;

		// Token: 0x0400804F RID: 32847
		[NonSerialized]
		private bool m_marshalOnDemand;

		// Token: 0x04008050 RID: 32848
		[NonSerialized]
		private string m_errorMessage;

		// Token: 0x04008051 RID: 32849
		[NonSerialized]
		private SPUserToken m_eventUserToken;

		// Token: 0x04008052 RID: 32850
		[NonSerialized]
		private SPUserToken m_originatingUserToken;

		// Token: 0x04008053 RID: 32851
		[NonSerialized]
		private ulong m_CachedSubSettingFlags;
	}
}
