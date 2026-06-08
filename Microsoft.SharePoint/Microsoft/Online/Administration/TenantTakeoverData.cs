using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000608 RID: 1544
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "TenantTakeoverData", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class TenantTakeoverData : IExtensibleDataObject
	{
		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x060038D5 RID: 14549 RVA: 0x001FA45C File Offset: 0x001F865C
		// (set) Token: 0x060038D6 RID: 14550 RVA: 0x001FA464 File Offset: 0x001F8664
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

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x060038D7 RID: 14551 RVA: 0x001FA46D File Offset: 0x001F866D
		// (set) Token: 0x060038D8 RID: 14552 RVA: 0x001FA475 File Offset: 0x001F8675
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

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x060038D9 RID: 14553 RVA: 0x001FA47E File Offset: 0x001F867E
		// (set) Token: 0x060038DA RID: 14554 RVA: 0x001FA486 File Offset: 0x001F8686
		[DataMember]
		public TenantTakeoverStatus TakeoverStatus
		{
			get
			{
				return this.TakeoverStatusField;
			}
			set
			{
				this.TakeoverStatusField = value;
			}
		}

		// Token: 0x040026AB RID: 9899
		private ExtensionDataObject extensionDataField;

		// Token: 0x040026AC RID: 9900
		private EmailVerifiedDomainInformation EmailVerifiedInformationField;

		// Token: 0x040026AD RID: 9901
		private TenantTakeoverStatus TakeoverStatusField;
	}
}
