using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004FB RID: 1275
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ServerHeader", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ServerHeader : IExtensibleDataObject
	{
		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x060032B5 RID: 12981 RVA: 0x001F70C1 File Offset: 0x001F52C1
		// (set) Token: 0x060032B6 RID: 12982 RVA: 0x001F70C9 File Offset: 0x001F52C9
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

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x060032B7 RID: 12983 RVA: 0x001F70D2 File Offset: 0x001F52D2
		// (set) Token: 0x060032B8 RID: 12984 RVA: 0x001F70DA File Offset: 0x001F52DA
		[DataMember]
		public string ServerId
		{
			get
			{
				return this.ServerIdField;
			}
			set
			{
				this.ServerIdField = value;
			}
		}

		// Token: 0x040022D5 RID: 8917
		private ExtensionDataObject extensionDataField;

		// Token: 0x040022D6 RID: 8918
		private string ServerIdField;
	}
}
