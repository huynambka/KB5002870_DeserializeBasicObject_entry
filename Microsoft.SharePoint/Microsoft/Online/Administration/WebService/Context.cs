using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F8 RID: 1272
	[DataContract(Name = "Context", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class Context : IExtensibleDataObject
	{
		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x0600329E RID: 12958 RVA: 0x001F6FFF File Offset: 0x001F51FF
		// (set) Token: 0x0600329F RID: 12959 RVA: 0x001F7007 File Offset: 0x001F5207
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

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x060032A0 RID: 12960 RVA: 0x001F7010 File Offset: 0x001F5210
		// (set) Token: 0x060032A1 RID: 12961 RVA: 0x001F7018 File Offset: 0x001F5218
		[DataMember]
		public byte[] DataBlob
		{
			get
			{
				return this.DataBlobField;
			}
			set
			{
				this.DataBlobField = value;
			}
		}

		// Token: 0x040022CB RID: 8907
		private ExtensionDataObject extensionDataField;

		// Token: 0x040022CC RID: 8908
		private byte[] DataBlobField;
	}
}
