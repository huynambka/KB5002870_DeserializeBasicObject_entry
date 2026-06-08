using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B3 RID: 1459
	[DebuggerStepThrough]
	[DataContract(Name = "LicenseOption", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class LicenseOption : IExtensibleDataObject
	{
		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x060035A3 RID: 13731 RVA: 0x001F8954 File Offset: 0x001F6B54
		// (set) Token: 0x060035A4 RID: 13732 RVA: 0x001F895C File Offset: 0x001F6B5C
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

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x001F8965 File Offset: 0x001F6B65
		// (set) Token: 0x060035A6 RID: 13734 RVA: 0x001F896D File Offset: 0x001F6B6D
		[DataMember]
		public AccountSkuIdentifier AccountSkuId
		{
			get
			{
				return this.AccountSkuIdField;
			}
			set
			{
				this.AccountSkuIdField = value;
			}
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x060035A7 RID: 13735 RVA: 0x001F8976 File Offset: 0x001F6B76
		// (set) Token: 0x060035A8 RID: 13736 RVA: 0x001F897E File Offset: 0x001F6B7E
		[DataMember]
		public string[] DisabledServicePlans
		{
			get
			{
				return this.DisabledServicePlansField;
			}
			set
			{
				this.DisabledServicePlansField = value;
			}
		}

		// Token: 0x040024D2 RID: 9426
		private ExtensionDataObject extensionDataField;

		// Token: 0x040024D3 RID: 9427
		private AccountSkuIdentifier AccountSkuIdField;

		// Token: 0x040024D4 RID: 9428
		private string[] DisabledServicePlansField;
	}
}
