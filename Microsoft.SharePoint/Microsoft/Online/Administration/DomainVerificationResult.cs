using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200060B RID: 1547
	[DataContract(Name = "DomainVerificationResult", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DomainVerificationResult : IExtensibleDataObject
	{
		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x060038E3 RID: 14563 RVA: 0x001FA4D2 File Offset: 0x001F86D2
		// (set) Token: 0x060038E4 RID: 14564 RVA: 0x001FA4DA File Offset: 0x001F86DA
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

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x060038E5 RID: 14565 RVA: 0x001FA4E3 File Offset: 0x001F86E3
		// (set) Token: 0x060038E6 RID: 14566 RVA: 0x001FA4EB File Offset: 0x001F86EB
		[DataMember]
		public DomainAvailability Availability
		{
			get
			{
				return this.AvailabilityField;
			}
			set
			{
				this.AvailabilityField = value;
			}
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x060038E7 RID: 14567 RVA: 0x001FA4F4 File Offset: 0x001F86F4
		// (set) Token: 0x060038E8 RID: 14568 RVA: 0x001FA4FC File Offset: 0x001F86FC
		[DataMember]
		public EmailVerifiedDomainInformation EmailVerifiedInformation
		{
			get
			{
				return this.EmailVerifiedInformationField;
			}
			set
			{
				this.EmailVerifiedInformationField = value;
			}
		}

		// Token: 0x040026B7 RID: 9911
		private ExtensionDataObject extensionDataField;

		// Token: 0x040026B8 RID: 9912
		private DomainAvailability AvailabilityField;

		// Token: 0x040026B9 RID: 9913
		private EmailVerifiedDomainInformation EmailVerifiedInformationField;
	}
}
