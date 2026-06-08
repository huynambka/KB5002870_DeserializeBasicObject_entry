using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200055F RID: 1375
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "InvalidUserLicenseOptionException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class InvalidUserLicenseOptionException : InvalidParameterException
	{
		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06003367 RID: 13159 RVA: 0x001F7678 File Offset: 0x001F5878
		// (set) Token: 0x06003368 RID: 13160 RVA: 0x001F7680 File Offset: 0x001F5880
		[DataMember]
		public string AccountName
		{
			get
			{
				return this.AccountNameField;
			}
			set
			{
				this.AccountNameField = value;
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06003369 RID: 13161 RVA: 0x001F7689 File Offset: 0x001F5889
		// (set) Token: 0x0600336A RID: 13162 RVA: 0x001F7691 File Offset: 0x001F5891
		[DataMember]
		public string ServicePlanName
		{
			get
			{
				return this.ServicePlanNameField;
			}
			set
			{
				this.ServicePlanNameField = value;
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x001F769A File Offset: 0x001F589A
		// (set) Token: 0x0600336C RID: 13164 RVA: 0x001F76A2 File Offset: 0x001F58A2
		[DataMember]
		public string SkuPartNumber
		{
			get
			{
				return this.SkuPartNumberField;
			}
			set
			{
				this.SkuPartNumberField = value;
			}
		}

		// Token: 0x040022FC RID: 8956
		private string AccountNameField;

		// Token: 0x040022FD RID: 8957
		private string ServicePlanNameField;

		// Token: 0x040022FE RID: 8958
		private string SkuPartNumberField;
	}
}
