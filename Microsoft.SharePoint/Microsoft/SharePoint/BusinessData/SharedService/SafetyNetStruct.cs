using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003753 RID: 14163
	[DataContract(Name = "SafetyNetStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SafetyNetStruct
	{
		// Token: 0x06020C35 RID: 134197 RVA: 0x00B5BB63 File Offset: 0x00B59D63
		public SafetyNetStruct(ThrottleScope throttleScope, ThrottleType throttleType, int maxLimit, int defaultLimit, bool enabled, Guid proxyId)
		{
			this.throttleScope = throttleScope;
			this.throttleType = throttleType;
			this.maxLimit = maxLimit;
			this.defaultLimit = defaultLimit;
			this.enabled = enabled;
			this.proxyId = proxyId;
		}

		// Token: 0x1700A6F3 RID: 42739
		// (get) Token: 0x06020C36 RID: 134198 RVA: 0x00B5BB98 File Offset: 0x00B59D98
		// (set) Token: 0x06020C37 RID: 134199 RVA: 0x00B5BBA0 File Offset: 0x00B59DA0
		public ThrottleScope ThrottleScope
		{
			get
			{
				return this.throttleScope;
			}
			set
			{
				this.throttleScope = value;
			}
		}

		// Token: 0x1700A6F4 RID: 42740
		// (get) Token: 0x06020C38 RID: 134200 RVA: 0x00B5BBA9 File Offset: 0x00B59DA9
		// (set) Token: 0x06020C39 RID: 134201 RVA: 0x00B5BBB1 File Offset: 0x00B59DB1
		public ThrottleType ThrottleType
		{
			get
			{
				return this.throttleType;
			}
			set
			{
				this.throttleType = value;
			}
		}

		// Token: 0x1700A6F5 RID: 42741
		// (get) Token: 0x06020C3A RID: 134202 RVA: 0x00B5BBBA File Offset: 0x00B59DBA
		// (set) Token: 0x06020C3B RID: 134203 RVA: 0x00B5BBC2 File Offset: 0x00B59DC2
		public int MaxLimit
		{
			get
			{
				return this.maxLimit;
			}
			set
			{
				this.maxLimit = value;
			}
		}

		// Token: 0x1700A6F6 RID: 42742
		// (get) Token: 0x06020C3C RID: 134204 RVA: 0x00B5BBCB File Offset: 0x00B59DCB
		// (set) Token: 0x06020C3D RID: 134205 RVA: 0x00B5BBD3 File Offset: 0x00B59DD3
		public int DefaultLimit
		{
			get
			{
				return this.defaultLimit;
			}
			set
			{
				this.defaultLimit = value;
			}
		}

		// Token: 0x1700A6F7 RID: 42743
		// (get) Token: 0x06020C3E RID: 134206 RVA: 0x00B5BBDC File Offset: 0x00B59DDC
		// (set) Token: 0x06020C3F RID: 134207 RVA: 0x00B5BBE4 File Offset: 0x00B59DE4
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				this.enabled = value;
			}
		}

		// Token: 0x1700A6F8 RID: 42744
		// (get) Token: 0x06020C40 RID: 134208 RVA: 0x00B5BBED File Offset: 0x00B59DED
		public Guid ProxyId
		{
			get
			{
				return this.proxyId;
			}
		}

		// Token: 0x06020C41 RID: 134209 RVA: 0x00B5BBF8 File Offset: 0x00B59DF8
		public override bool Equals(object obj)
		{
			SafetyNetStruct safetyNetStruct = obj as SafetyNetStruct;
			return safetyNetStruct != null && (this.DefaultLimit == safetyNetStruct.DefaultLimit && this.ProxyId == safetyNetStruct.ProxyId && this.MaxLimit == safetyNetStruct.MaxLimit && this.Enabled == safetyNetStruct.Enabled && this.ThrottleScope == safetyNetStruct.ThrottleScope) && this.ThrottleType == safetyNetStruct.ThrottleType;
		}

		// Token: 0x06020C42 RID: 134210 RVA: 0x00B5BC6C File Offset: 0x00B59E6C
		public override int GetHashCode()
		{
			return this.DefaultLimit.GetHashCode() ^ this.ProxyId.GetHashCode() ^ this.MaxLimit.GetHashCode() ^ this.Enabled.GetHashCode() ^ this.ThrottleScope.GetHashCode() ^ this.ThrottleType.GetHashCode();
		}

		// Token: 0x0401AAAD RID: 109229
		[DataMember]
		private ThrottleScope throttleScope;

		// Token: 0x0401AAAE RID: 109230
		[DataMember]
		private ThrottleType throttleType;

		// Token: 0x0401AAAF RID: 109231
		[DataMember]
		private int maxLimit;

		// Token: 0x0401AAB0 RID: 109232
		[DataMember]
		private int defaultLimit;

		// Token: 0x0401AAB1 RID: 109233
		[DataMember]
		private bool enabled;

		// Token: 0x0401AAB2 RID: 109234
		[DataMember]
		private Guid proxyId;
	}
}
