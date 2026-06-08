using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F9 RID: 1273
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ContractVersionHeader", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ContractVersionHeader : IExtensibleDataObject
	{
		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x060032A3 RID: 12963 RVA: 0x001F7029 File Offset: 0x001F5229
		// (set) Token: 0x060032A4 RID: 12964 RVA: 0x001F7031 File Offset: 0x001F5231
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

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x060032A5 RID: 12965 RVA: 0x001F703A File Offset: 0x001F523A
		// (set) Token: 0x060032A6 RID: 12966 RVA: 0x001F7042 File Offset: 0x001F5242
		[DataMember]
		public Version BecVersion
		{
			get
			{
				return this.BecVersionField;
			}
			set
			{
				this.BecVersionField = value;
			}
		}

		// Token: 0x040022CD RID: 8909
		private ExtensionDataObject extensionDataField;

		// Token: 0x040022CE RID: 8910
		private Version BecVersionField;
	}
}
