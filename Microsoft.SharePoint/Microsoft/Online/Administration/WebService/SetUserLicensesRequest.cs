using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200041B RID: 1051
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetUserLicensesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetUserLicensesRequest : Request
	{
		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x001F556F File Offset: 0x001F376F
		// (set) Token: 0x06002F72 RID: 12146 RVA: 0x001F5577 File Offset: 0x001F3777
		[DataMember]
		public AccountSkuIdentifier[] AddLicenses
		{
			get
			{
				return this.AddLicensesField;
			}
			set
			{
				this.AddLicensesField = value;
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06002F73 RID: 12147 RVA: 0x001F5580 File Offset: 0x001F3780
		// (set) Token: 0x06002F74 RID: 12148 RVA: 0x001F5588 File Offset: 0x001F3788
		[DataMember]
		public LicenseOption[] LicenseOptions
		{
			get
			{
				return this.LicenseOptionsField;
			}
			set
			{
				this.LicenseOptionsField = value;
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06002F75 RID: 12149 RVA: 0x001F5591 File Offset: 0x001F3791
		// (set) Token: 0x06002F76 RID: 12150 RVA: 0x001F5599 File Offset: 0x001F3799
		[DataMember]
		public Guid ObjectId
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

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x001F55A2 File Offset: 0x001F37A2
		// (set) Token: 0x06002F78 RID: 12152 RVA: 0x001F55AA File Offset: 0x001F37AA
		[DataMember]
		public AccountSkuIdentifier[] RemoveLicenses
		{
			get
			{
				return this.RemoveLicensesField;
			}
			set
			{
				this.RemoveLicensesField = value;
			}
		}

		// Token: 0x040021A3 RID: 8611
		private AccountSkuIdentifier[] AddLicensesField;

		// Token: 0x040021A4 RID: 8612
		private LicenseOption[] LicenseOptionsField;

		// Token: 0x040021A5 RID: 8613
		private Guid ObjectIdField;

		// Token: 0x040021A6 RID: 8614
		private AccountSkuIdentifier[] RemoveLicensesField;
	}
}
