using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000595 RID: 1429
	[DataContract(Name = "AccountSkuIdentifier", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AccountSkuIdentifier : IExtensibleDataObject
	{
		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06003445 RID: 13381 RVA: 0x001F7DBE File Offset: 0x001F5FBE
		// (set) Token: 0x06003446 RID: 13382 RVA: 0x001F7DC6 File Offset: 0x001F5FC6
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

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06003447 RID: 13383 RVA: 0x001F7DCF File Offset: 0x001F5FCF
		// (set) Token: 0x06003448 RID: 13384 RVA: 0x001F7DD7 File Offset: 0x001F5FD7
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

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06003449 RID: 13385 RVA: 0x001F7DE0 File Offset: 0x001F5FE0
		// (set) Token: 0x0600344A RID: 13386 RVA: 0x001F7DE8 File Offset: 0x001F5FE8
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

		// Token: 0x0400237C RID: 9084
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400237D RID: 9085
		private string AccountNameField;

		// Token: 0x0400237E RID: 9086
		private string SkuPartNumberField;
	}
}
