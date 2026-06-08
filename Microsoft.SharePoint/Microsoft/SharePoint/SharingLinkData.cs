using System;
using System.Globalization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E85 RID: 7813
	[ClientCallableType(ServerTypeId = "28A0779D-8BC1-4F12-8D19-23FD631BEA10", Name = "SharingLinkData", ValueObject = true, IsBeta = true)]
	public class SharingLinkData
	{
		// Token: 0x060134B0 RID: 79024 RVA: 0x00766D94 File Offset: 0x00764F94
		public SharingLinkData()
		{
		}

		// Token: 0x060134B1 RID: 79025 RVA: 0x00766DB2 File Offset: 0x00764FB2
		public SharingLinkData(Guid objectId, SPSharedObjectType objectType, SharingLinkKind linkKind)
			: this()
		{
			this.m_objectId = objectId;
			this.m_objectType = objectType;
			this.m_linkKind = linkKind;
		}

		// Token: 0x17005D92 RID: 23954
		// (get) Token: 0x060134B2 RID: 79026 RVA: 0x00766DCF File Offset: 0x00764FCF
		// (set) Token: 0x060134B3 RID: 79027 RVA: 0x00766DD7 File Offset: 0x00764FD7
		[ClientCallableProperty]
		public Guid ObjectUniqueId
		{
			get
			{
				return this.m_objectId;
			}
			set
			{
				this.m_objectId = value;
			}
		}

		// Token: 0x17005D93 RID: 23955
		// (get) Token: 0x060134B4 RID: 79028 RVA: 0x00766DE0 File Offset: 0x00764FE0
		// (set) Token: 0x060134B5 RID: 79029 RVA: 0x00766DE8 File Offset: 0x00764FE8
		[ClientCallableProperty]
		public SPSharedObjectType ObjectType
		{
			get
			{
				return this.m_objectType;
			}
			set
			{
				this.m_objectType = value;
			}
		}

		// Token: 0x17005D94 RID: 23956
		// (get) Token: 0x060134B6 RID: 79030 RVA: 0x00766DF1 File Offset: 0x00764FF1
		// (set) Token: 0x060134B7 RID: 79031 RVA: 0x00766DF9 File Offset: 0x00764FF9
		[ClientCallableProperty(IsBeta = true)]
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

		// Token: 0x17005D95 RID: 23957
		// (get) Token: 0x060134B8 RID: 79032 RVA: 0x00766E02 File Offset: 0x00765002
		// (set) Token: 0x060134B9 RID: 79033 RVA: 0x00766E0A File Offset: 0x0076500A
		[ClientCallableProperty]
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

		// Token: 0x17005D96 RID: 23958
		// (get) Token: 0x060134BA RID: 79034 RVA: 0x00766E13 File Offset: 0x00765013
		// (set) Token: 0x060134BB RID: 79035 RVA: 0x00766E1B File Offset: 0x0076501B
		[ClientCallableProperty]
		public bool IsAnonymous
		{
			get
			{
				return this.m_isAnonymous;
			}
			set
			{
				this.m_isAnonymous = value;
			}
		}

		// Token: 0x17005D97 RID: 23959
		// (get) Token: 0x060134BC RID: 79036 RVA: 0x00766E24 File Offset: 0x00765024
		// (set) Token: 0x060134BD RID: 79037 RVA: 0x00766E2C File Offset: 0x0076502C
		[ClientCallableProperty]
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

		// Token: 0x17005D98 RID: 23960
		// (get) Token: 0x060134BE RID: 79038 RVA: 0x00766E35 File Offset: 0x00765035
		// (set) Token: 0x060134BF RID: 79039 RVA: 0x00766E3D File Offset: 0x0076503D
		[ClientCallableProperty]
		public bool IsSharingLink
		{
			get
			{
				return this.m_isSharingLink;
			}
			set
			{
				this.m_isSharingLink = value;
			}
		}

		// Token: 0x17005D99 RID: 23961
		// (get) Token: 0x060134C0 RID: 79040 RVA: 0x00766E46 File Offset: 0x00765046
		// (set) Token: 0x060134C1 RID: 79041 RVA: 0x00766E4E File Offset: 0x0076504E
		[ClientCallableProperty]
		public bool IsWritable
		{
			get
			{
				return this.m_isWritable;
			}
			set
			{
				this.m_isWritable = value;
			}
		}

		// Token: 0x17005D9A RID: 23962
		// (get) Token: 0x060134C2 RID: 79042 RVA: 0x00766E57 File Offset: 0x00765057
		// (set) Token: 0x060134C3 RID: 79043 RVA: 0x00766E5F File Offset: 0x0076505F
		[ClientCallableProperty]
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

		// Token: 0x17005D9B RID: 23963
		// (get) Token: 0x060134C4 RID: 79044 RVA: 0x00766E68 File Offset: 0x00765068
		// (set) Token: 0x060134C5 RID: 79045 RVA: 0x00766E70 File Offset: 0x00765070
		[ClientCallableProperty(IsBeta = true)]
		public bool RequiresPassword
		{
			get
			{
				return this.m_isPasswordProtectedLink;
			}
			set
			{
				this.m_isPasswordProtectedLink = value;
			}
		}

		// Token: 0x17005D9C RID: 23964
		// (get) Token: 0x060134C6 RID: 79046 RVA: 0x00766E79 File Offset: 0x00765079
		// (set) Token: 0x060134C7 RID: 79047 RVA: 0x00766E81 File Offset: 0x00765081
		[ClientCallableProperty(IsBeta = true)]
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

		// Token: 0x17005D9D RID: 23965
		// (get) Token: 0x060134C8 RID: 79048 RVA: 0x00766E8A File Offset: 0x0076508A
		// (set) Token: 0x060134C9 RID: 79049 RVA: 0x00766E92 File Offset: 0x00765092
		[ClientCallableProperty(IsBeta = true)]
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

		// Token: 0x17005D9E RID: 23966
		// (get) Token: 0x060134CA RID: 79050 RVA: 0x00766E9C File Offset: 0x0076509C
		// (set) Token: 0x060134CB RID: 79051 RVA: 0x00766ED9 File Offset: 0x007650D9
		[ClientCallableProperty]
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

		// Token: 0x17005D9F RID: 23967
		// (get) Token: 0x060134CC RID: 79052 RVA: 0x00766F01 File Offset: 0x00765101
		// (set) Token: 0x060134CD RID: 79053 RVA: 0x00766F0C File Offset: 0x0076510C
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

		// Token: 0x17005DA0 RID: 23968
		// (get) Token: 0x060134CE RID: 79054 RVA: 0x00766F57 File Offset: 0x00765157
		// (set) Token: 0x060134CF RID: 79055 RVA: 0x00766F5F File Offset: 0x0076515F
		[ClientCallableProperty(IsBeta = true)]
		internal bool IsOriginatedFromSharingFlow
		{
			get
			{
				return this.m_isOriginatedFromSharingFlow;
			}
			set
			{
				this.m_isOriginatedFromSharingFlow = value;
			}
		}

		// Token: 0x0400C993 RID: 51603
		private Guid m_objectId = Guid.Empty;

		// Token: 0x0400C994 RID: 51604
		private Guid m_shareId = Guid.Empty;

		// Token: 0x0400C995 RID: 51605
		private SPSharedObjectType m_objectType;

		// Token: 0x0400C996 RID: 51606
		private SharingLinkKind m_linkKind;

		// Token: 0x0400C997 RID: 51607
		private DateTime? m_expirationDateTime;

		// Token: 0x0400C998 RID: 51608
		private bool m_isAnonymous;

		// Token: 0x0400C999 RID: 51609
		private bool m_isFormsLink;

		// Token: 0x0400C99A RID: 51610
		private bool m_isWritable;

		// Token: 0x0400C99B RID: 51611
		private bool m_isReviewLink;

		// Token: 0x0400C99C RID: 51612
		private bool m_isSharingLink;

		// Token: 0x0400C99D RID: 51613
		private bool m_isPasswordProtectedLink;

		// Token: 0x0400C99E RID: 51614
		private bool m_restrictedShareMembership;

		// Token: 0x0400C99F RID: 51615
		private bool m_hasExternalGuestInvitees;

		// Token: 0x0400C9A0 RID: 51616
		private bool m_isOriginatedFromSharingFlow;
	}
}
