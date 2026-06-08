using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C6 RID: 1478
	[DataContract(Name = "DomainSearchFilter", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DomainSearchFilter : IExtensibleDataObject
	{
		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06003627 RID: 13863 RVA: 0x001F8DAF File Offset: 0x001F6FAF
		// (set) Token: 0x06003628 RID: 13864 RVA: 0x001F8DB7 File Offset: 0x001F6FB7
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

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06003629 RID: 13865 RVA: 0x001F8DC0 File Offset: 0x001F6FC0
		// (set) Token: 0x0600362A RID: 13866 RVA: 0x001F8DC8 File Offset: 0x001F6FC8
		[DataMember]
		public DomainAuthenticationType? Authentication
		{
			get
			{
				return this.AuthenticationField;
			}
			set
			{
				this.AuthenticationField = value;
			}
		}

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x0600362B RID: 13867 RVA: 0x001F8DD1 File Offset: 0x001F6FD1
		// (set) Token: 0x0600362C RID: 13868 RVA: 0x001F8DD9 File Offset: 0x001F6FD9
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

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x0600362D RID: 13869 RVA: 0x001F8DE2 File Offset: 0x001F6FE2
		// (set) Token: 0x0600362E RID: 13870 RVA: 0x001F8DEA File Offset: 0x001F6FEA
		[DataMember]
		public DomainStatus? Status
		{
			get
			{
				return this.StatusField;
			}
			set
			{
				this.StatusField = value;
			}
		}

		// Token: 0x04002526 RID: 9510
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002527 RID: 9511
		private DomainAuthenticationType? AuthenticationField;

		// Token: 0x04002528 RID: 9512
		private DomainCapabilities? CapabilityField;

		// Token: 0x04002529 RID: 9513
		private DomainStatus? StatusField;
	}
}
