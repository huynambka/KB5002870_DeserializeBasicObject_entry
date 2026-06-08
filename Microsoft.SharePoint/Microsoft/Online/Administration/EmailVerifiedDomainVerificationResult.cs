using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200060D RID: 1549
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "EmailVerifiedDomainVerificationResult", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class EmailVerifiedDomainVerificationResult : IExtensibleDataObject
	{
		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x060038EA RID: 14570 RVA: 0x001FA50D File Offset: 0x001F870D
		// (set) Token: 0x060038EB RID: 14571 RVA: 0x001FA515 File Offset: 0x001F8715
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

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x060038EC RID: 14572 RVA: 0x001FA51E File Offset: 0x001F871E
		// (set) Token: 0x060038ED RID: 14573 RVA: 0x001FA526 File Offset: 0x001F8726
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

		// Token: 0x040026BF RID: 9919
		private ExtensionDataObject extensionDataField;

		// Token: 0x040026C0 RID: 9920
		private EmailVerifiedDomainInformation EmailVerifiedInformationField;
	}
}
