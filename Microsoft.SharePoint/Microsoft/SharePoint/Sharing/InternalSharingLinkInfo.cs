using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ECC RID: 7884
	internal class InternalSharingLinkInfo
	{
		// Token: 0x06013846 RID: 79942 RVA: 0x0078BEFA File Offset: 0x0078A0FA
		public InternalSharingLinkInfo()
		{
			this.m_shareId = Guid.NewGuid();
			this.m_isActive = true;
		}

		// Token: 0x06013847 RID: 79943 RVA: 0x0078BF14 File Offset: 0x0078A114
		public InternalSharingLinkInfo(SharingLinkKind linkKind)
			: this()
		{
			this.m_linkKind = linkKind;
		}

		// Token: 0x06013848 RID: 79944 RVA: 0x0078BF24 File Offset: 0x0078A124
		public InternalSharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime)
			: this(linkKind)
		{
			this.m_expirationDateTime = ((expirationDateTime != null && expirationDateTime < DateTime.MaxValue) ? expirationDateTime : null);
			this.m_expirationModifiedDate = new DateTime?(DateTime.UtcNow);
		}

		// Token: 0x06013849 RID: 79945 RVA: 0x0078BF86 File Offset: 0x0078A186
		public InternalSharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime, string url, bool isActive)
			: this(linkKind, expirationDateTime)
		{
			this.m_url = url;
			this.m_isActive = isActive;
		}

		// Token: 0x0601384A RID: 79946 RVA: 0x0078BFA0 File Offset: 0x0078A1A0
		internal InternalSharingLinkInfo(SharingLinkKind linkKind, DateTime? expirationDateTime, string url, bool isActive, int groupId, Guid shareId, string authKey, int createdById, int lastModifiedById, DateTime? createdDate, DateTime? lastModifiedDate, SPSharedObjectType objectType, SPShareFlags flags, int roleDefinitionId, bool isDeleted, bool hasLinkClaim, string passwordHash, DateTime? passwordLastChanged, int passwordLastChangedById, List<Invitee> invitees, List<int> priorAssociatedUsers)
			: this(linkKind, expirationDateTime, url, isActive)
		{
			this.m_groupId = groupId;
			this.m_shareId = shareId;
			this.m_authKey = authKey;
			this.m_objectType = objectType;
			this.m_createdById = createdById;
			this.m_lastModifiedById = lastModifiedById;
			this.m_createdDate = createdDate;
			this.m_lastModifiedDate = lastModifiedDate;
			this.m_flags = (ulong)flags;
			this.m_roleDefinitionId = roleDefinitionId;
			this.m_hasLinkClaim = hasLinkClaim;
			this.m_passwordHash = passwordHash;
			this.m_passwordLastChanged = passwordLastChanged;
			this.m_passwordLastChangedById = passwordLastChangedById;
			this.m_invitees = invitees;
			this.m_priorAssociatedUsers = priorAssociatedUsers;
			this.m_isDeleted = isDeleted;
		}

		// Token: 0x17005E9D RID: 24221
		// (get) Token: 0x0601384B RID: 79947 RVA: 0x0078C040 File Offset: 0x0078A240
		// (set) Token: 0x0601384C RID: 79948 RVA: 0x0078C048 File Offset: 0x0078A248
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

		// Token: 0x17005E9E RID: 24222
		// (get) Token: 0x0601384D RID: 79949 RVA: 0x0078C051 File Offset: 0x0078A251
		// (set) Token: 0x0601384E RID: 79950 RVA: 0x0078C05C File Offset: 0x0078A25C
		public DateTime? ExpirationDateTime
		{
			get
			{
				return this.m_expirationDateTime;
			}
			set
			{
				this.m_expirationDateTime = ((value != null && value < DateTime.MaxValue) ? value : null);
				this.m_expirationModifiedDate = new DateTime?(DateTime.UtcNow);
			}
		}

		// Token: 0x17005E9F RID: 24223
		// (get) Token: 0x0601384F RID: 79951 RVA: 0x0078C0B7 File Offset: 0x0078A2B7
		// (set) Token: 0x06013850 RID: 79952 RVA: 0x0078C0C0 File Offset: 0x0078A2C0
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

		// Token: 0x17005EA0 RID: 24224
		// (get) Token: 0x06013851 RID: 79953 RVA: 0x0078C10B File Offset: 0x0078A30B
		// (set) Token: 0x06013852 RID: 79954 RVA: 0x0078C113 File Offset: 0x0078A313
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

		// Token: 0x17005EA1 RID: 24225
		// (get) Token: 0x06013853 RID: 79955 RVA: 0x0078C11C File Offset: 0x0078A31C
		// (set) Token: 0x06013854 RID: 79956 RVA: 0x0078C124 File Offset: 0x0078A324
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

		// Token: 0x17005EA2 RID: 24226
		// (get) Token: 0x06013855 RID: 79957 RVA: 0x0078C12D File Offset: 0x0078A32D
		// (set) Token: 0x06013856 RID: 79958 RVA: 0x0078C135 File Offset: 0x0078A335
		public bool IsDeleted
		{
			get
			{
				return this.m_isDeleted;
			}
			set
			{
				this.m_isDeleted = value;
			}
		}

		// Token: 0x17005EA3 RID: 24227
		// (get) Token: 0x06013857 RID: 79959 RVA: 0x0078C13E File Offset: 0x0078A33E
		// (set) Token: 0x06013858 RID: 79960 RVA: 0x0078C146 File Offset: 0x0078A346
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

		// Token: 0x17005EA4 RID: 24228
		// (get) Token: 0x06013859 RID: 79961 RVA: 0x0078C14F File Offset: 0x0078A34F
		// (set) Token: 0x0601385A RID: 79962 RVA: 0x0078C157 File Offset: 0x0078A357
		public int GroupId
		{
			get
			{
				return this.m_groupId;
			}
			set
			{
				this.m_groupId = value;
			}
		}

		// Token: 0x17005EA5 RID: 24229
		// (get) Token: 0x0601385B RID: 79963 RVA: 0x0078C160 File Offset: 0x0078A360
		// (set) Token: 0x0601385C RID: 79964 RVA: 0x0078C168 File Offset: 0x0078A368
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

		// Token: 0x17005EA6 RID: 24230
		// (get) Token: 0x0601385D RID: 79965 RVA: 0x0078C171 File Offset: 0x0078A371
		// (set) Token: 0x0601385E RID: 79966 RVA: 0x0078C179 File Offset: 0x0078A379
		public int CreatedById
		{
			get
			{
				return this.m_createdById;
			}
			set
			{
				this.m_createdById = value;
			}
		}

		// Token: 0x17005EA7 RID: 24231
		// (get) Token: 0x0601385F RID: 79967 RVA: 0x0078C182 File Offset: 0x0078A382
		// (set) Token: 0x06013860 RID: 79968 RVA: 0x0078C18A File Offset: 0x0078A38A
		public int LastModifiedById
		{
			get
			{
				return this.m_lastModifiedById;
			}
			set
			{
				this.m_lastModifiedById = value;
			}
		}

		// Token: 0x17005EA8 RID: 24232
		// (get) Token: 0x06013861 RID: 79969 RVA: 0x0078C193 File Offset: 0x0078A393
		// (set) Token: 0x06013862 RID: 79970 RVA: 0x0078C19B File Offset: 0x0078A39B
		public DateTime? CreatedDate
		{
			get
			{
				return this.m_createdDate;
			}
			set
			{
				this.m_createdDate = value;
			}
		}

		// Token: 0x17005EA9 RID: 24233
		// (get) Token: 0x06013863 RID: 79971 RVA: 0x0078C1A4 File Offset: 0x0078A3A4
		// (set) Token: 0x06013864 RID: 79972 RVA: 0x0078C1AC File Offset: 0x0078A3AC
		public DateTime? LastModifiedDate
		{
			get
			{
				return this.m_lastModifiedDate;
			}
			set
			{
				this.m_lastModifiedDate = value;
			}
		}

		// Token: 0x17005EAA RID: 24234
		// (get) Token: 0x06013865 RID: 79973 RVA: 0x0078C1B5 File Offset: 0x0078A3B5
		// (set) Token: 0x06013866 RID: 79974 RVA: 0x0078C1BD File Offset: 0x0078A3BD
		public ulong Flags
		{
			get
			{
				return this.m_flags;
			}
			set
			{
				this.m_flags = value;
			}
		}

		// Token: 0x17005EAB RID: 24235
		// (get) Token: 0x06013867 RID: 79975 RVA: 0x0078C1C6 File Offset: 0x0078A3C6
		// (set) Token: 0x06013868 RID: 79976 RVA: 0x0078C1CE File Offset: 0x0078A3CE
		public int RoleDefinitionId
		{
			get
			{
				return this.m_roleDefinitionId;
			}
			set
			{
				this.m_roleDefinitionId = value;
			}
		}

		// Token: 0x17005EAC RID: 24236
		// (get) Token: 0x06013869 RID: 79977 RVA: 0x0078C1D7 File Offset: 0x0078A3D7
		// (set) Token: 0x0601386A RID: 79978 RVA: 0x0078C1DF File Offset: 0x0078A3DF
		public bool ShareIdIsRecorded
		{
			get
			{
				return this.m_shareIdIsRecorded;
			}
			set
			{
				this.m_shareIdIsRecorded = value;
			}
		}

		// Token: 0x17005EAD RID: 24237
		// (get) Token: 0x0601386B RID: 79979 RVA: 0x0078C1E8 File Offset: 0x0078A3E8
		// (set) Token: 0x0601386C RID: 79980 RVA: 0x0078C1F0 File Offset: 0x0078A3F0
		public bool HasLinkClaim
		{
			get
			{
				return this.m_hasLinkClaim;
			}
			set
			{
				this.m_hasLinkClaim = value;
			}
		}

		// Token: 0x17005EAE RID: 24238
		// (get) Token: 0x0601386D RID: 79981 RVA: 0x0078C1F9 File Offset: 0x0078A3F9
		// (set) Token: 0x0601386E RID: 79982 RVA: 0x0078C201 File Offset: 0x0078A401
		internal string AuthKey
		{
			get
			{
				return this.m_authKey;
			}
			set
			{
				this.m_authKey = value;
			}
		}

		// Token: 0x0601386F RID: 79983 RVA: 0x0078C20A File Offset: 0x0078A40A
		internal bool IsSameAuthKey(string authKey)
		{
			return (string.IsNullOrEmpty(this.AuthKey) && string.IsNullOrEmpty(authKey)) || SPUtility.CryptSafeEquals(this.AuthKey, authKey);
		}

		// Token: 0x17005EAF RID: 24239
		// (get) Token: 0x06013870 RID: 79984 RVA: 0x0078C22F File Offset: 0x0078A42F
		// (set) Token: 0x06013871 RID: 79985 RVA: 0x0078C237 File Offset: 0x0078A437
		internal string PasswordHash
		{
			get
			{
				return this.m_passwordHash;
			}
			set
			{
				this.m_passwordHash = value;
			}
		}

		// Token: 0x17005EB0 RID: 24240
		// (get) Token: 0x06013872 RID: 79986 RVA: 0x0078C240 File Offset: 0x0078A440
		// (set) Token: 0x06013873 RID: 79987 RVA: 0x0078C248 File Offset: 0x0078A448
		internal DateTime? PasswordLastChanged
		{
			get
			{
				return this.m_passwordLastChanged;
			}
			set
			{
				this.m_passwordLastChanged = value;
			}
		}

		// Token: 0x17005EB1 RID: 24241
		// (get) Token: 0x06013874 RID: 79988 RVA: 0x0078C251 File Offset: 0x0078A451
		// (set) Token: 0x06013875 RID: 79989 RVA: 0x0078C259 File Offset: 0x0078A459
		internal int PasswordLastChangedById
		{
			get
			{
				return this.m_passwordLastChangedById;
			}
			set
			{
				this.m_passwordLastChangedById = value;
			}
		}

		// Token: 0x17005EB2 RID: 24242
		// (get) Token: 0x06013876 RID: 79990 RVA: 0x0078C262 File Offset: 0x0078A462
		// (set) Token: 0x06013877 RID: 79991 RVA: 0x0078C26A File Offset: 0x0078A46A
		internal List<Invitee> Invitees
		{
			get
			{
				return this.m_invitees;
			}
			set
			{
				this.m_invitees = value;
			}
		}

		// Token: 0x17005EB3 RID: 24243
		// (get) Token: 0x06013878 RID: 79992 RVA: 0x0078C273 File Offset: 0x0078A473
		// (set) Token: 0x06013879 RID: 79993 RVA: 0x0078C27B File Offset: 0x0078A47B
		internal List<int> PriorAssociatedUsers
		{
			get
			{
				return this.m_priorAssociatedUsers;
			}
			set
			{
				this.m_priorAssociatedUsers = value;
			}
		}

		// Token: 0x0400CBD1 RID: 52177
		private SharingLinkKind m_linkKind;

		// Token: 0x0400CBD2 RID: 52178
		private string m_url;

		// Token: 0x0400CBD3 RID: 52179
		private bool m_isActive;

		// Token: 0x0400CBD4 RID: 52180
		private bool m_isDeleted;

		// Token: 0x0400CBD5 RID: 52181
		private DateTime? m_expirationDateTime;

		// Token: 0x0400CBD6 RID: 52182
		private DateTime? m_expirationModifiedDate;

		// Token: 0x0400CBD7 RID: 52183
		private Guid m_shareId;

		// Token: 0x0400CBD8 RID: 52184
		private bool m_shareIdIsRecorded;

		// Token: 0x0400CBD9 RID: 52185
		private string m_authKey;

		// Token: 0x0400CBDA RID: 52186
		private SPSharedObjectType m_objectType;

		// Token: 0x0400CBDB RID: 52187
		private int m_createdById;

		// Token: 0x0400CBDC RID: 52188
		private int m_lastModifiedById;

		// Token: 0x0400CBDD RID: 52189
		private DateTime? m_createdDate;

		// Token: 0x0400CBDE RID: 52190
		private DateTime? m_lastModifiedDate;

		// Token: 0x0400CBDF RID: 52191
		private ulong m_flags;

		// Token: 0x0400CBE0 RID: 52192
		private int m_groupId;

		// Token: 0x0400CBE1 RID: 52193
		private int m_roleDefinitionId;

		// Token: 0x0400CBE2 RID: 52194
		private bool m_hasLinkClaim;

		// Token: 0x0400CBE3 RID: 52195
		private string m_passwordHash;

		// Token: 0x0400CBE4 RID: 52196
		private DateTime? m_passwordLastChanged;

		// Token: 0x0400CBE5 RID: 52197
		private int m_passwordLastChangedById;

		// Token: 0x0400CBE6 RID: 52198
		private List<Invitee> m_invitees;

		// Token: 0x0400CBE7 RID: 52199
		private List<int> m_priorAssociatedUsers;
	}
}
