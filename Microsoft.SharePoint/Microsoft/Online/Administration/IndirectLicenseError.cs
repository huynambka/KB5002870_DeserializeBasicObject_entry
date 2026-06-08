using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B7 RID: 1463
	[DataContract(Name = "IndirectLicenseError", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class IndirectLicenseError : IExtensibleDataObject
	{
		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x060035C3 RID: 13763 RVA: 0x001F8A62 File Offset: 0x001F6C62
		// (set) Token: 0x060035C4 RID: 13764 RVA: 0x001F8A6A File Offset: 0x001F6C6A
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

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x060035C5 RID: 13765 RVA: 0x001F8A73 File Offset: 0x001F6C73
		// (set) Token: 0x060035C6 RID: 13766 RVA: 0x001F8A7B File Offset: 0x001F6C7B
		[DataMember]
		public AccountSkuIdentifier AccountSku
		{
			get
			{
				return this.AccountSkuField;
			}
			set
			{
				this.AccountSkuField = value;
			}
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x060035C7 RID: 13767 RVA: 0x001F8A84 File Offset: 0x001F6C84
		// (set) Token: 0x060035C8 RID: 13768 RVA: 0x001F8A8C File Offset: 0x001F6C8C
		[DataMember]
		public string Error
		{
			get
			{
				return this.ErrorField;
			}
			set
			{
				this.ErrorField = value;
			}
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x060035C9 RID: 13769 RVA: 0x001F8A95 File Offset: 0x001F6C95
		// (set) Token: 0x060035CA RID: 13770 RVA: 0x001F8A9D File Offset: 0x001F6C9D
		[DataMember]
		public Guid ReferencedObjectId
		{
			get
			{
				return this.ReferencedObjectIdField;
			}
			set
			{
				this.ReferencedObjectIdField = value;
			}
		}

		// Token: 0x040024E0 RID: 9440
		private ExtensionDataObject extensionDataField;

		// Token: 0x040024E1 RID: 9441
		private AccountSkuIdentifier AccountSkuField;

		// Token: 0x040024E2 RID: 9442
		private string ErrorField;

		// Token: 0x040024E3 RID: 9443
		private Guid ReferencedObjectIdField;
	}
}
