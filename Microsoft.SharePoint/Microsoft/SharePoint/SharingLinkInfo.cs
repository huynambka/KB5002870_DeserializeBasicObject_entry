using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E84 RID: 7812
	[ClientCallableType(ServerTypeId = "43647532-53C0-489A-A800-B51F5A3804A2", Name = "SharingLinkInfo", ValueObject = true)]
	public class SharingLinkInfo
	{
		// Token: 0x0601347C RID: 78972 RVA: 0x0076693F File Offset: 0x00764B3F
		public SharingLinkInfo()
		{
			this.m_isActive = true;
		}

		// Token: 0x0601347D RID: 78973 RVA: 0x00766959 File Offset: 0x00764B59
		public SharingLinkInfo(SharingLinkKind linkKind, Guid? shareId = null)
			: this()
		{
			this.m_linkKind = linkKind;
			if (shareId != null)
			{
				this.m_shareId = shareId.Value;
			}
		}

		// Token: 0x0601347E RID: 78974 RVA: 0x00766980 File Offset: 0x00764B80
		public SharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime, Guid? shareId = null)
			: this(linkKind, shareId)
		{
			this.m_expirationDateTime = ((expirationDateTime != null && expirationDateTime < DateTime.MaxValue) ? expirationDateTime : null);
		}

		// Token: 0x0601347F RID: 78975 RVA: 0x007669D3 File Offset: 0x00764BD3
		public SharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime, string url, bool isActive, Guid? shareId = null)
			: this(linkKind, expirationDateTime, shareId)
		{
			this.m_url = url;
			this.m_isActive = isActive;
		}

		// Token: 0x17005D7A RID: 23930
		// (get) Token: 0x06013480 RID: 78976 RVA: 0x007669EE File Offset: 0x00764BEE
		// (set) Token: 0x06013481 RID: 78977 RVA: 0x007669F6 File Offset: 0x00764BF6
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public Guid ShareId
		{
			get
			{
				return this.m_shareId;
			}
			set
			{
				this.m_shareId = value;
			}
		}

		// Token: 0x17005D7B RID: 23931
		// (get) Token: 0x06013482 RID: 78978 RVA: 0x007669FF File Offset: 0x00764BFF
		// (set) Token: 0x06013483 RID: 78979 RVA: 0x00766A07 File Offset: 0x00764C07
		[ClientCallableProperty(SetProperty = false)]
		public SharingLinkKind LinkKind
		{
			get
			{
				return this.m_linkKind;
			}
			set
			{
				this.m_linkKind = value;
			}
		}

		// Token: 0x17005D7C RID: 23932
		// (get) Token: 0x06013484 RID: 78980 RVA: 0x00766A10 File Offset: 0x00764C10
		// (set) Token: 0x06013485 RID: 78981 RVA: 0x00766A4D File Offset: 0x00764C4D
		[ClientCallableProperty(SetProperty = false)]
		public string Expiration
		{
			get
			{
				if (this.m_expirationDateTime == null)
				{
					return string.Empty;
				}
				return this.m_expirationDateTime.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.m_expirationDateTime = null;
					return;
				}
				this.m_expirationDateTime = new DateTime?(SPSharingUtility.ParseExpirationDate(value));
			}
		}

		// Token: 0x17005D7D RID: 23933
		// (get) Token: 0x06013486 RID: 78982 RVA: 0x00766A75 File Offset: 0x00764C75
		// (set) Token: 0x06013487 RID: 78983 RVA: 0x00766A80 File Offset: 0x00764C80
		public DateTime? ExpirationDateTime
		{
			get
			{
				return this.m_expirationDateTime;
			}
			set
			{
				this.m_expirationDateTime = ((value != null && value < DateTime.MaxValue) ? value : null);
			}
		}

		// Token: 0x17005D7E RID: 23934
		// (get) Token: 0x06013488 RID: 78984 RVA: 0x00766ACB File Offset: 0x00764CCB
		// (set) Token: 0x06013489 RID: 78985 RVA: 0x00766AD4 File Offset: 0x00764CD4
		public DateTime? ExpirationModifiedDate
		{
			get
			{
				return this.m_expirationModifiedDate;
			}
			set
			{
				this.m_expirationModifiedDate = ((value != null && value < DateTime.MaxValue) ? value : null);
			}
		}

		// Token: 0x17005D7F RID: 23935
		// (get) Token: 0x0601348A RID: 78986 RVA: 0x00766B1F File Offset: 0x00764D1F
		// (set) Token: 0x0601348B RID: 78987 RVA: 0x00766B27 File Offset: 0x00764D27
		[ClientCallableProperty(SetProperty = false)]
		public string Url
		{
			get
			{
				return this.m_url;
			}
			set
			{
				this.m_url = value;
			}
		}

		// Token: 0x17005D80 RID: 23936
		// (get) Token: 0x0601348C RID: 78988 RVA: 0x00766B30 File Offset: 0x00764D30
		// (set) Token: 0x0601348D RID: 78989 RVA: 0x00766B38 File Offset: 0x00764D38
		[ClientCallableProperty(SetProperty = false)]
		public bool IsActive
		{
			get
			{
				return this.m_isActive;
			}
			set
			{
				this.m_isActive = value;
			}
		}

		// Token: 0x17005D81 RID: 23937
		// (get) Token: 0x0601348E RID: 78990 RVA: 0x00766B41 File Offset: 0x00764D41
		// (set) Token: 0x0601348F RID: 78991 RVA: 0x00766B49 File Offset: 0x00764D49
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool IsUnhealthy { get; internal set; }

		// Token: 0x17005D82 RID: 23938
		// (get) Token: 0x06013490 RID: 78992 RVA: 0x00766B52 File Offset: 0x00764D52
		// (set) Token: 0x06013491 RID: 78993 RVA: 0x00766B5A File Offset: 0x00764D5A
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool AllowsAnonymousAccess
		{
			get
			{
				return this.m_allowsAnonymousAccess;
			}
			set
			{
				this.m_allowsAnonymousAccess = value;
			}
		}

		// Token: 0x17005D83 RID: 23939
		// (get) Token: 0x06013492 RID: 78994 RVA: 0x00766B63 File Offset: 0x00764D63
		// (set) Token: 0x06013493 RID: 78995 RVA: 0x00766B6B File Offset: 0x00764D6B
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool IsEditLink
		{
			get
			{
				return this.m_isEditLink;
			}
			set
			{
				this.m_isEditLink = value;
			}
		}

		// Token: 0x17005D84 RID: 23940
		// (get) Token: 0x06013494 RID: 78996 RVA: 0x00766B74 File Offset: 0x00764D74
		// (set) Token: 0x06013495 RID: 78997 RVA: 0x00766B7C File Offset: 0x00764D7C
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool IsReviewLink
		{
			get
			{
				return this.m_isReviewLink;
			}
			set
			{
				this.m_isReviewLink = value;
			}
		}

		// Token: 0x17005D85 RID: 23941
		// (get) Token: 0x06013496 RID: 78998 RVA: 0x00766B85 File Offset: 0x00764D85
		// (set) Token: 0x06013497 RID: 78999 RVA: 0x00766B8D File Offset: 0x00764D8D
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool IsFormsLink
		{
			get
			{
				return this.m_isFormsLink;
			}
			set
			{
				this.m_isFormsLink = value;
			}
		}

		// Token: 0x17005D86 RID: 23942
		// (get) Token: 0x06013498 RID: 79000 RVA: 0x00766B96 File Offset: 0x00764D96
		// (set) Token: 0x06013499 RID: 79001 RVA: 0x00766B9E File Offset: 0x00764D9E
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool RestrictedShareMembership
		{
			get
			{
				return this.m_restrictedShareMembership;
			}
			set
			{
				this.m_restrictedShareMembership = value;
			}
		}

		// Token: 0x17005D87 RID: 23943
		// (get) Token: 0x0601349A RID: 79002 RVA: 0x00766BA7 File Offset: 0x00764DA7
		// (set) Token: 0x0601349B RID: 79003 RVA: 0x00766BAF File Offset: 0x00764DAF
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool RequiresPassword
		{
			get
			{
				return this.m_requiresPassword;
			}
			set
			{
				this.m_requiresPassword = value;
			}
		}

		// Token: 0x17005D88 RID: 23944
		// (get) Token: 0x0601349C RID: 79004 RVA: 0x00766BB8 File Offset: 0x00764DB8
		// (set) Token: 0x0601349D RID: 79005 RVA: 0x00766BC0 File Offset: 0x00764DC0
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool HasExternalGuestInvitees
		{
			get
			{
				return this.m_hasExternalGuestInvitees;
			}
			set
			{
				this.m_hasExternalGuestInvitees = value;
			}
		}

		// Token: 0x17005D89 RID: 23945
		// (get) Token: 0x0601349E RID: 79006 RVA: 0x00766BC9 File Offset: 0x00764DC9
		// (set) Token: 0x0601349F RID: 79007 RVA: 0x00766BD1 File Offset: 0x00764DD1
		[ClientCallableProperty(SetProperty = false, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal Microsoft.SharePoint.Sharing.Principal CreatedBy
		{
			get
			{
				return this.m_createdBy;
			}
			set
			{
				this.m_createdBy = value;
			}
		}

		// Token: 0x17005D8A RID: 23946
		// (get) Token: 0x060134A0 RID: 79008 RVA: 0x00766BDA File Offset: 0x00764DDA
		// (set) Token: 0x060134A1 RID: 79009 RVA: 0x00766BE2 File Offset: 0x00764DE2
		[ClientCallableProperty(SetProperty = false, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal Microsoft.SharePoint.Sharing.Principal LastModifiedBy
		{
			get
			{
				return this.m_lastModifiedBy;
			}
			set
			{
				this.m_lastModifiedBy = value;
			}
		}

		// Token: 0x17005D8B RID: 23947
		// (get) Token: 0x060134A2 RID: 79010 RVA: 0x00766BEB File Offset: 0x00764DEB
		// (set) Token: 0x060134A3 RID: 79011 RVA: 0x00766BF4 File Offset: 0x00764DF4
		public DateTime? CreatedDate
		{
			get
			{
				return this.m_createdDateTime;
			}
			set
			{
				this.m_createdDateTime = ((value != null && value < DateTime.MaxValue) ? value : null);
			}
		}

		// Token: 0x17005D8C RID: 23948
		// (get) Token: 0x060134A4 RID: 79012 RVA: 0x00766C3F File Offset: 0x00764E3F
		// (set) Token: 0x060134A5 RID: 79013 RVA: 0x00766C48 File Offset: 0x00764E48
		public DateTime? LastModifiedDate
		{
			get
			{
				return this.m_lastModifiedDateTime;
			}
			set
			{
				this.m_lastModifiedDateTime = ((value != null && value < DateTime.MaxValue) ? value : null);
			}
		}

		// Token: 0x17005D8D RID: 23949
		// (get) Token: 0x060134A6 RID: 79014 RVA: 0x00766C94 File Offset: 0x00764E94
		// (set) Token: 0x060134A7 RID: 79015 RVA: 0x00766CD1 File Offset: 0x00764ED1
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public string Created
		{
			get
			{
				if (this.m_createdDateTime == null)
				{
					return string.Empty;
				}
				return this.m_createdDateTime.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.m_createdDateTime = null;
					return;
				}
				this.m_createdDateTime = new DateTime?(SPSharingUtility.ParseExpirationDate(value));
			}
		}

		// Token: 0x17005D8E RID: 23950
		// (get) Token: 0x060134A8 RID: 79016 RVA: 0x00766CFC File Offset: 0x00764EFC
		// (set) Token: 0x060134A9 RID: 79017 RVA: 0x00766D39 File Offset: 0x00764F39
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public string LastModified
		{
			get
			{
				if (this.m_lastModifiedDateTime == null)
				{
					return string.Empty;
				}
				return this.m_lastModifiedDateTime.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.m_lastModifiedDateTime = null;
					return;
				}
				this.m_lastModifiedDateTime = new DateTime?(SPSharingUtility.ParseExpirationDate(value));
			}
		}

		// Token: 0x17005D8F RID: 23951
		// (get) Token: 0x060134AA RID: 79018 RVA: 0x00766D61 File Offset: 0x00764F61
		// (set) Token: 0x060134AB RID: 79019 RVA: 0x00766D69 File Offset: 0x00764F69
		[ClientCallableProperty(SetProperty = false, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal List<LinkInvitation> Invitations
		{
			get
			{
				return this.m_sharingLinkInvitations;
			}
			set
			{
				this.m_sharingLinkInvitations = value;
			}
		}

		// Token: 0x17005D90 RID: 23952
		// (get) Token: 0x060134AC RID: 79020 RVA: 0x00766D72 File Offset: 0x00764F72
		// (set) Token: 0x060134AD RID: 79021 RVA: 0x00766D7A File Offset: 0x00764F7A
		internal SharingLinkStatus SharingLinkStatus { get; set; }

		// Token: 0x17005D91 RID: 23953
		// (get) Token: 0x060134AE RID: 79022 RVA: 0x00766D83 File Offset: 0x00764F83
		// (set) Token: 0x060134AF RID: 79023 RVA: 0x00766D8B File Offset: 0x00764F8B
		internal int SharingGroupId { get; set; }

		// Token: 0x0400C97E RID: 51582
		private Guid m_shareId = Guid.Empty;

		// Token: 0x0400C97F RID: 51583
		private SharingLinkKind m_linkKind;

		// Token: 0x0400C980 RID: 51584
		private DateTime? m_expirationDateTime;

		// Token: 0x0400C981 RID: 51585
		private string m_url;

		// Token: 0x0400C982 RID: 51586
		private bool m_isActive;

		// Token: 0x0400C983 RID: 51587
		private bool m_allowsAnonymousAccess;

		// Token: 0x0400C984 RID: 51588
		private bool m_restrictedShareMembership;

		// Token: 0x0400C985 RID: 51589
		private bool m_isEditLink;

		// Token: 0x0400C986 RID: 51590
		private bool m_isReviewLink;

		// Token: 0x0400C987 RID: 51591
		private bool m_isFormsLink;

		// Token: 0x0400C988 RID: 51592
		private bool m_requiresPassword;

		// Token: 0x0400C989 RID: 51593
		private bool m_hasExternalGuestInvitees;

		// Token: 0x0400C98A RID: 51594
		private DateTime? m_expirationModifiedDate;

		// Token: 0x0400C98B RID: 51595
		private Microsoft.SharePoint.Sharing.Principal m_createdBy;

		// Token: 0x0400C98C RID: 51596
		private DateTime? m_createdDateTime;

		// Token: 0x0400C98D RID: 51597
		private Microsoft.SharePoint.Sharing.Principal m_lastModifiedBy;

		// Token: 0x0400C98E RID: 51598
		private DateTime? m_lastModifiedDateTime;

		// Token: 0x0400C98F RID: 51599
		private List<LinkInvitation> m_sharingLinkInvitations;
	}
}
