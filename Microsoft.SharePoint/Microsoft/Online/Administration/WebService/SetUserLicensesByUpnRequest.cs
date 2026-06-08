using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200041C RID: 1052
	[DataContract(Name = "SetUserLicensesByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetUserLicensesByUpnRequest : Request
	{
		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06002F7A RID: 12154 RVA: 0x001F55BB File Offset: 0x001F37BB
		// (set) Token: 0x06002F7B RID: 12155 RVA: 0x001F55C3 File Offset: 0x001F37C3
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

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06002F7C RID: 12156 RVA: 0x001F55CC File Offset: 0x001F37CC
		// (set) Token: 0x06002F7D RID: 12157 RVA: 0x001F55D4 File Offset: 0x001F37D4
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

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06002F7E RID: 12158 RVA: 0x001F55DD File Offset: 0x001F37DD
		// (set) Token: 0x06002F7F RID: 12159 RVA: 0x001F55E5 File Offset: 0x001F37E5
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

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06002F80 RID: 12160 RVA: 0x001F55EE File Offset: 0x001F37EE
		// (set) Token: 0x06002F81 RID: 12161 RVA: 0x001F55F6 File Offset: 0x001F37F6
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x040021A7 RID: 8615
		private AccountSkuIdentifier[] AddLicensesField;

		// Token: 0x040021A8 RID: 8616
		private LicenseOption[] LicenseOptionsField;

		// Token: 0x040021A9 RID: 8617
		private AccountSkuIdentifier[] RemoveLicensesField;

		// Token: 0x040021AA RID: 8618
		private string UserPrincipalNameField;
	}
}
