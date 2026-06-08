using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200060E RID: 1550
	[KnownType(typeof(DomainDnsTxtRecord))]
	[KnownType(typeof(DomainDnsCnameRecord))]
	[KnownType(typeof(DomainDnsNullRecord))]
	[KnownType(typeof(DomainDnsMXRecord))]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainDnsRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[KnownType(typeof(DomainDnsSrvRecord))]
	internal class DomainDnsRecord : IExtensibleDataObject
	{
		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x060038EF RID: 14575 RVA: 0x001FA537 File Offset: 0x001F8737
		// (set) Token: 0x060038F0 RID: 14576 RVA: 0x001FA53F File Offset: 0x001F873F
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

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x060038F1 RID: 14577 RVA: 0x001FA548 File Offset: 0x001F8748
		// (set) Token: 0x060038F2 RID: 14578 RVA: 0x001FA550 File Offset: 0x001F8750
		[DataMember]
		public DomainCapabilities? Capability
		{
			get
			{
				return this.CapabilityField;
			}
			set
			{
				this.CapabilityField = value;
			}
		}

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x060038F3 RID: 14579 RVA: 0x001FA559 File Offset: 0x001F8759
		// (set) Token: 0x060038F4 RID: 14580 RVA: 0x001FA561 File Offset: 0x001F8761
		[DataMember]
		public bool? IsOptional
		{
			get
			{
				return this.IsOptionalField;
			}
			set
			{
				this.IsOptionalField = value;
			}
		}

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x060038F5 RID: 14581 RVA: 0x001FA56A File Offset: 0x001F876A
		// (set) Token: 0x060038F6 RID: 14582 RVA: 0x001FA572 File Offset: 0x001F8772
		[DataMember]
		public string Label
		{
			get
			{
				return this.LabelField;
			}
			set
			{
				this.LabelField = value;
			}
		}

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x060038F7 RID: 14583 RVA: 0x001FA57B File Offset: 0x001F877B
		// (set) Token: 0x060038F8 RID: 14584 RVA: 0x001FA583 File Offset: 0x001F8783
		[DataMember]
		public Guid? ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x060038F9 RID: 14585 RVA: 0x001FA58C File Offset: 0x001F878C
		// (set) Token: 0x060038FA RID: 14586 RVA: 0x001FA594 File Offset: 0x001F8794
		[DataMember]
		public int? Ttl
		{
			get
			{
				return this.TtlField;
			}
			set
			{
				this.TtlField = value;
			}
		}

		// Token: 0x040026C1 RID: 9921
		private ExtensionDataObject extensionDataField;

		// Token: 0x040026C2 RID: 9922
		private DomainCapabilities? CapabilityField;

		// Token: 0x040026C3 RID: 9923
		private bool? IsOptionalField;

		// Token: 0x040026C4 RID: 9924
		private string LabelField;

		// Token: 0x040026C5 RID: 9925
		private Guid? ObjectIdField;

		// Token: 0x040026C6 RID: 9926
		private int? TtlField;
	}
}
