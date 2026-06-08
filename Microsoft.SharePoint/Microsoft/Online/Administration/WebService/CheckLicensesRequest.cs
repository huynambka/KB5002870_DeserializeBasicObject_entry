using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200041A RID: 1050
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "CheckLicensesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class CheckLicensesRequest : Request
	{
		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06002F68 RID: 12136 RVA: 0x001F5523 File Offset: 0x001F3723
		// (set) Token: 0x06002F69 RID: 12137 RVA: 0x001F552B File Offset: 0x001F372B
		[DataMember]
		public AccountSkuIdentifier[] LicenseAssignment
		{
			get
			{
				return this.LicenseAssignmentField;
			}
			set
			{
				this.LicenseAssignmentField = value;
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06002F6A RID: 12138 RVA: 0x001F5534 File Offset: 0x001F3734
		// (set) Token: 0x06002F6B RID: 12139 RVA: 0x001F553C File Offset: 0x001F373C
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

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06002F6C RID: 12140 RVA: 0x001F5545 File Offset: 0x001F3745
		// (set) Token: 0x06002F6D RID: 12141 RVA: 0x001F554D File Offset: 0x001F374D
		[DataMember]
		public string UsageLocation
		{
			get
			{
				return this.UsageLocationField;
			}
			set
			{
				this.UsageLocationField = value;
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x001F5556 File Offset: 0x001F3756
		// (set) Token: 0x06002F6F RID: 12143 RVA: 0x001F555E File Offset: 0x001F375E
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

		// Token: 0x0400219F RID: 8607
		private AccountSkuIdentifier[] LicenseAssignmentField;

		// Token: 0x040021A0 RID: 8608
		private LicenseOption[] LicenseOptionsField;

		// Token: 0x040021A1 RID: 8609
		private string UsageLocationField;

		// Token: 0x040021A2 RID: 8610
		private string UserPrincipalNameField;
	}
}
