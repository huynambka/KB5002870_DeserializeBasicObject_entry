using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002D5 RID: 725
	[DataContract]
	public class AzureActiveDirectoryAuditRecord : AzureActiveDirectoryBaseAuditRecord
	{
		// Token: 0x0600238F RID: 9103 RVA: 0x001E86F6 File Offset: 0x001E68F6
		public AzureActiveDirectoryAuditRecord()
		{
			base.RecordType = AuditLogRecordType.AzureActiveDirectory;
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002390 RID: 9104 RVA: 0x001E8705 File Offset: 0x001E6905
		// (set) Token: 0x06002391 RID: 9105 RVA: 0x001E870D File Offset: 0x001E690D
		[DataMember(EmitDefaultValue = false)]
		public List<IdentityTypeValuePair> Actor { get; set; }

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x001E8716 File Offset: 0x001E6916
		// (set) Token: 0x06002393 RID: 9107 RVA: 0x001E871E File Offset: 0x001E691E
		[DataMember(EmitDefaultValue = false)]
		public string ActorContextId { get; set; }

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06002394 RID: 9108 RVA: 0x001E8727 File Offset: 0x001E6927
		// (set) Token: 0x06002395 RID: 9109 RVA: 0x001E872F File Offset: 0x001E692F
		[DataMember(EmitDefaultValue = false)]
		public string ActorIpAddress { get; set; }

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x001E8738 File Offset: 0x001E6938
		// (set) Token: 0x06002397 RID: 9111 RVA: 0x001E8740 File Offset: 0x001E6940
		[DataMember(EmitDefaultValue = false)]
		public string InterSystemsId { get; set; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06002398 RID: 9112 RVA: 0x001E8749 File Offset: 0x001E6949
		// (set) Token: 0x06002399 RID: 9113 RVA: 0x001E8751 File Offset: 0x001E6951
		[DataMember(EmitDefaultValue = false)]
		public string IntraSystemId { get; set; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x0600239A RID: 9114 RVA: 0x001E875A File Offset: 0x001E695A
		// (set) Token: 0x0600239B RID: 9115 RVA: 0x001E8762 File Offset: 0x001E6962
		[DataMember(EmitDefaultValue = false)]
		public string SupportTicketId { get; set; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x0600239C RID: 9116 RVA: 0x001E876B File Offset: 0x001E696B
		// (set) Token: 0x0600239D RID: 9117 RVA: 0x001E8773 File Offset: 0x001E6973
		[DataMember(EmitDefaultValue = false)]
		public List<IdentityTypeValuePair> Target { get; set; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x0600239E RID: 9118 RVA: 0x001E877C File Offset: 0x001E697C
		// (set) Token: 0x0600239F RID: 9119 RVA: 0x001E8784 File Offset: 0x001E6984
		[DataMember(EmitDefaultValue = false)]
		public string TargetContextId { get; set; }

		// Token: 0x060023A0 RID: 9120 RVA: 0x001E8790 File Offset: 0x001E6990
		public override void Initialize()
		{
			base.Initialize();
			if (this.Actor != null)
			{
				foreach (IdentityTypeValuePair identityTypeValuePair in this.Actor)
				{
					identityTypeValuePair.Initialize();
				}
			}
			if (this.Target != null)
			{
				foreach (IdentityTypeValuePair identityTypeValuePair2 in this.Target)
				{
					identityTypeValuePair2.Initialize();
				}
			}
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x001E883C File Offset: 0x001E6A3C
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x001E8844 File Offset: 0x001E6A44
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060023A3 RID: 9123 RVA: 0x001E884D File Offset: 0x001E6A4D
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
