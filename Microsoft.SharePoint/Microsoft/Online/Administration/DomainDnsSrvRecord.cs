using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000611 RID: 1553
	[DebuggerStepThrough]
	[DataContract(Name = "DomainDnsSrvRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DomainDnsSrvRecord : DomainDnsRecord
	{
		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06003902 RID: 14594 RVA: 0x001FA5D7 File Offset: 0x001F87D7
		// (set) Token: 0x06003903 RID: 14595 RVA: 0x001FA5DF File Offset: 0x001F87DF
		[DataMember]
		public string NameTarget
		{
			get
			{
				return this.NameTargetField;
			}
			set
			{
				this.NameTargetField = value;
			}
		}

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06003904 RID: 14596 RVA: 0x001FA5E8 File Offset: 0x001F87E8
		// (set) Token: 0x06003905 RID: 14597 RVA: 0x001FA5F0 File Offset: 0x001F87F0
		[DataMember]
		public int? Port
		{
			get
			{
				return this.PortField;
			}
			set
			{
				this.PortField = value;
			}
		}

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06003906 RID: 14598 RVA: 0x001FA5F9 File Offset: 0x001F87F9
		// (set) Token: 0x06003907 RID: 14599 RVA: 0x001FA601 File Offset: 0x001F8801
		[DataMember]
		public int? Priority
		{
			get
			{
				return this.PriorityField;
			}
			set
			{
				this.PriorityField = value;
			}
		}

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06003908 RID: 14600 RVA: 0x001FA60A File Offset: 0x001F880A
		// (set) Token: 0x06003909 RID: 14601 RVA: 0x001FA612 File Offset: 0x001F8812
		[DataMember]
		public string Protocol
		{
			get
			{
				return this.ProtocolField;
			}
			set
			{
				this.ProtocolField = value;
			}
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x0600390A RID: 14602 RVA: 0x001FA61B File Offset: 0x001F881B
		// (set) Token: 0x0600390B RID: 14603 RVA: 0x001FA623 File Offset: 0x001F8823
		[DataMember]
		public string Service
		{
			get
			{
				return this.ServiceField;
			}
			set
			{
				this.ServiceField = value;
			}
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x0600390C RID: 14604 RVA: 0x001FA62C File Offset: 0x001F882C
		// (set) Token: 0x0600390D RID: 14605 RVA: 0x001FA634 File Offset: 0x001F8834
		[DataMember]
		public int? Weight
		{
			get
			{
				return this.WeightField;
			}
			set
			{
				this.WeightField = value;
			}
		}

		// Token: 0x040026C9 RID: 9929
		private string NameTargetField;

		// Token: 0x040026CA RID: 9930
		private int? PortField;

		// Token: 0x040026CB RID: 9931
		private int? PriorityField;

		// Token: 0x040026CC RID: 9932
		private string ProtocolField;

		// Token: 0x040026CD RID: 9933
		private string ServiceField;

		// Token: 0x040026CE RID: 9934
		private int? WeightField;
	}
}
