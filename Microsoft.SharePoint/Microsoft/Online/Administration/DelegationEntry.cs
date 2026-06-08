using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A3 RID: 1443
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DelegationEntry", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class DelegationEntry : IExtensibleDataObject
	{
		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x0600348C RID: 13452 RVA: 0x001F8016 File Offset: 0x001F6216
		// (set) Token: 0x0600348D RID: 13453 RVA: 0x001F801E File Offset: 0x001F621E
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x0600348E RID: 13454 RVA: 0x001F8027 File Offset: 0x001F6227
		// (set) Token: 0x0600348F RID: 13455 RVA: 0x001F802F File Offset: 0x001F622F
		[DataMember]
		public Guid ClientAppId
		{
			get
			{
				return this.ClientAppIdField;
			}
			set
			{
				this.ClientAppIdField = value;
			}
		}

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06003490 RID: 13456 RVA: 0x001F8038 File Offset: 0x001F6238
		// (set) Token: 0x06003491 RID: 13457 RVA: 0x001F8040 File Offset: 0x001F6240
		[DataMember]
		public byte[] DelegationScope
		{
			get
			{
				return this.DelegationScopeField;
			}
			set
			{
				this.DelegationScopeField = value;
			}
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x001F8049 File Offset: 0x001F6249
		// (set) Token: 0x06003493 RID: 13459 RVA: 0x001F8051 File Offset: 0x001F6251
		[DataMember]
		public int DelegationType
		{
			get
			{
				return this.DelegationTypeField;
			}
			set
			{
				this.DelegationTypeField = value;
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06003494 RID: 13460 RVA: 0x001F805A File Offset: 0x001F625A
		// (set) Token: 0x06003495 RID: 13461 RVA: 0x001F8062 File Offset: 0x001F6262
		[DataMember]
		public DateTime? EndTime
		{
			get
			{
				return this.EndTimeField;
			}
			set
			{
				this.EndTimeField = value;
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06003496 RID: 13462 RVA: 0x001F806B File Offset: 0x001F626B
		// (set) Token: 0x06003497 RID: 13463 RVA: 0x001F8073 File Offset: 0x001F6273
		[DataMember]
		public Guid ResourceAppId
		{
			get
			{
				return this.ResourceAppIdField;
			}
			set
			{
				this.ResourceAppIdField = value;
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06003498 RID: 13464 RVA: 0x001F807C File Offset: 0x001F627C
		// (set) Token: 0x06003499 RID: 13465 RVA: 0x001F8084 File Offset: 0x001F6284
		[DataMember]
		public byte[] UserIdentifier
		{
			get
			{
				return this.UserIdentifierField;
			}
			set
			{
				this.UserIdentifierField = value;
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x0600349A RID: 13466 RVA: 0x001F808D File Offset: 0x001F628D
		// (set) Token: 0x0600349B RID: 13467 RVA: 0x001F8095 File Offset: 0x001F6295
		[DataMember]
		public int? UserIdentifierType
		{
			get
			{
				return this.UserIdentifierTypeField;
			}
			set
			{
				this.UserIdentifierTypeField = value;
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x0600349C RID: 13468 RVA: 0x001F809E File Offset: 0x001F629E
		// (set) Token: 0x0600349D RID: 13469 RVA: 0x001F80A6 File Offset: 0x001F62A6
		[DataMember]
		public int Version
		{
			get
			{
				return this.VersionField;
			}
			set
			{
				this.VersionField = value;
			}
		}

		// Token: 0x040023BC RID: 9148
		private ExtensionDataObject extensionDataField;

		// Token: 0x040023BD RID: 9149
		private Guid ClientAppIdField;

		// Token: 0x040023BE RID: 9150
		private byte[] DelegationScopeField;

		// Token: 0x040023BF RID: 9151
		private int DelegationTypeField;

		// Token: 0x040023C0 RID: 9152
		private DateTime? EndTimeField;

		// Token: 0x040023C1 RID: 9153
		private Guid ResourceAppIdField;

		// Token: 0x040023C2 RID: 9154
		private byte[] UserIdentifierField;

		// Token: 0x040023C3 RID: 9155
		private int? UserIdentifierTypeField;

		// Token: 0x040023C4 RID: 9156
		private int VersionField;
	}
}
