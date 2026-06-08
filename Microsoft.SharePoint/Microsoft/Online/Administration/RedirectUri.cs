using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200059B RID: 1435
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RedirectUri", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class RedirectUri : IExtensibleDataObject
	{
		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x0600345C RID: 13404 RVA: 0x001F7E80 File Offset: 0x001F6080
		// (set) Token: 0x0600345D RID: 13405 RVA: 0x001F7E88 File Offset: 0x001F6088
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

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x0600345E RID: 13406 RVA: 0x001F7E91 File Offset: 0x001F6091
		// (set) Token: 0x0600345F RID: 13407 RVA: 0x001F7E99 File Offset: 0x001F6099
		[DataMember]
		public string Address
		{
			get
			{
				return this.AddressField;
			}
			set
			{
				this.AddressField = value;
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06003460 RID: 13408 RVA: 0x001F7EA2 File Offset: 0x001F60A2
		// (set) Token: 0x06003461 RID: 13409 RVA: 0x001F7EAA File Offset: 0x001F60AA
		[DataMember]
		public AddressType AddressType
		{
			get
			{
				return this.AddressTypeField;
			}
			set
			{
				this.AddressTypeField = value;
			}
		}

		// Token: 0x04002391 RID: 9105
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002392 RID: 9106
		private string AddressField;

		// Token: 0x04002393 RID: 9107
		private AddressType AddressTypeField;
	}
}
