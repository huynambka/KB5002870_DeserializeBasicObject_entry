using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000615 RID: 1557
	[DataContract(Name = "DomainDnsStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DomainDnsStatus : IExtensibleDataObject
	{
		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x06003917 RID: 14615 RVA: 0x001FA688 File Offset: 0x001F8888
		// (set) Token: 0x06003918 RID: 14616 RVA: 0x001FA690 File Offset: 0x001F8890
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

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x06003919 RID: 14617 RVA: 0x001FA699 File Offset: 0x001F8899
		// (set) Token: 0x0600391A RID: 14618 RVA: 0x001FA6A1 File Offset: 0x001F88A1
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

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x0600391B RID: 14619 RVA: 0x001FA6AA File Offset: 0x001F88AA
		// (set) Token: 0x0600391C RID: 14620 RVA: 0x001FA6B2 File Offset: 0x001F88B2
		[DataMember]
		public Guid? DomainDnsRecordId
		{
			get
			{
				return this.DomainDnsRecordIdField;
			}
			set
			{
				this.DomainDnsRecordIdField = value;
			}
		}

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x0600391D RID: 14621 RVA: 0x001FA6BB File Offset: 0x001F88BB
		// (set) Token: 0x0600391E RID: 14622 RVA: 0x001FA6C3 File Offset: 0x001F88C3
		[DataMember]
		public bool? IsHealthy
		{
			get
			{
				return this.IsHealthyField;
			}
			set
			{
				this.IsHealthyField = value;
			}
		}

		// Token: 0x040026D5 RID: 9941
		private ExtensionDataObject extensionDataField;

		// Token: 0x040026D6 RID: 9942
		private DomainCapabilities? CapabilityField;

		// Token: 0x040026D7 RID: 9943
		private Guid? DomainDnsRecordIdField;

		// Token: 0x040026D8 RID: 9944
		private bool? IsHealthyField;
	}
}
