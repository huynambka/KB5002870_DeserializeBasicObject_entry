using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005FC RID: 1532
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "UserInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class UserInformation : IExtensibleDataObject
	{
		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x0600380E RID: 14350 RVA: 0x001F9DC5 File Offset: 0x001F7FC5
		// (set) Token: 0x0600380F RID: 14351 RVA: 0x001F9DCD File Offset: 0x001F7FCD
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

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06003810 RID: 14352 RVA: 0x001F9DD6 File Offset: 0x001F7FD6
		// (set) Token: 0x06003811 RID: 14353 RVA: 0x001F9DDE File Offset: 0x001F7FDE
		[DataMember]
		public Guid ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x0400263B RID: 9787
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400263C RID: 9788
		private Guid ObjectIdField;
	}
}
