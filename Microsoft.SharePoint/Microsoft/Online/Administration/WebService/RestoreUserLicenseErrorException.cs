using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200052B RID: 1323
	[DataContract(Name = "RestoreUserLicenseErrorException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RestoreUserLicenseErrorException : DataOperationException
	{
		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06003309 RID: 13065 RVA: 0x001F7373 File Offset: 0x001F5573
		// (set) Token: 0x0600330A RID: 13066 RVA: 0x001F737B File Offset: 0x001F557B
		[DataMember]
		public AccountSkuIdentifier[] Licenses
		{
			get
			{
				return this.LicensesField;
			}
			set
			{
				this.LicensesField = value;
			}
		}

		// Token: 0x040022E7 RID: 8935
		private AccountSkuIdentifier[] LicensesField;
	}
}
