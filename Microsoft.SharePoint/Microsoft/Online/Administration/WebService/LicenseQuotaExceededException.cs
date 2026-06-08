using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200055E RID: 1374
	[DataContract(Name = "LicenseQuotaExceededException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class LicenseQuotaExceededException : InvalidUserLicenseException
	{
		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06003362 RID: 13154 RVA: 0x001F764E File Offset: 0x001F584E
		// (set) Token: 0x06003363 RID: 13155 RVA: 0x001F7656 File Offset: 0x001F5856
		[DataMember]
		public int? ConsumedLicenses
		{
			get
			{
				return this.ConsumedLicensesField;
			}
			set
			{
				this.ConsumedLicensesField = value;
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06003364 RID: 13156 RVA: 0x001F765F File Offset: 0x001F585F
		// (set) Token: 0x06003365 RID: 13157 RVA: 0x001F7667 File Offset: 0x001F5867
		[DataMember]
		public int? TotalLicenses
		{
			get
			{
				return this.TotalLicensesField;
			}
			set
			{
				this.TotalLicensesField = value;
			}
		}

		// Token: 0x040022FA RID: 8954
		private int? ConsumedLicensesField;

		// Token: 0x040022FB RID: 8955
		private int? TotalLicensesField;
	}
}
