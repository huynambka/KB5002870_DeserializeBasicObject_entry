using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004FD RID: 1277
	[DataContract(Name = "ListPartitionIdsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListPartitionIdsRequest : IExtensibleDataObject
	{
		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x060032BF RID: 12991 RVA: 0x001F7115 File Offset: 0x001F5315
		// (set) Token: 0x060032C0 RID: 12992 RVA: 0x001F711D File Offset: 0x001F531D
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

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x060032C1 RID: 12993 RVA: 0x001F7126 File Offset: 0x001F5326
		// (set) Token: 0x060032C2 RID: 12994 RVA: 0x001F712E File Offset: 0x001F532E
		[DataMember]
		public string[] VerifiedDomains
		{
			get
			{
				return this.VerifiedDomainsField;
			}
			set
			{
				this.VerifiedDomainsField = value;
			}
		}

		// Token: 0x040022D9 RID: 8921
		private ExtensionDataObject extensionDataField;

		// Token: 0x040022DA RID: 8922
		private string[] VerifiedDomainsField;
	}
}
