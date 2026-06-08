using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004FC RID: 1276
	[DebuggerStepThrough]
	[DataContract(Name = "TrackingHeader", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class TrackingHeader : IExtensibleDataObject
	{
		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x060032BA RID: 12986 RVA: 0x001F70EB File Offset: 0x001F52EB
		// (set) Token: 0x060032BB RID: 12987 RVA: 0x001F70F3 File Offset: 0x001F52F3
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

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x060032BC RID: 12988 RVA: 0x001F70FC File Offset: 0x001F52FC
		// (set) Token: 0x060032BD RID: 12989 RVA: 0x001F7104 File Offset: 0x001F5304
		[DataMember]
		public Guid CorrelationId
		{
			get
			{
				return this.CorrelationIdField;
			}
			set
			{
				this.CorrelationIdField = value;
			}
		}

		// Token: 0x040022D7 RID: 8919
		private ExtensionDataObject extensionDataField;

		// Token: 0x040022D8 RID: 8920
		private Guid CorrelationIdField;
	}
}
