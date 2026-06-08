using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005AD RID: 1453
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "PrincipalIdentifier", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class PrincipalIdentifier : IExtensibleDataObject
	{
		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06003507 RID: 13575 RVA: 0x001F8428 File Offset: 0x001F6628
		// (set) Token: 0x06003508 RID: 13576 RVA: 0x001F8430 File Offset: 0x001F6630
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

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06003509 RID: 13577 RVA: 0x001F8439 File Offset: 0x001F6639
		// (set) Token: 0x0600350A RID: 13578 RVA: 0x001F8441 File Offset: 0x001F6641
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

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x0600350B RID: 13579 RVA: 0x001F844A File Offset: 0x001F664A
		// (set) Token: 0x0600350C RID: 13580 RVA: 0x001F8452 File Offset: 0x001F6652
		[DataMember]
		public string ObjectType
		{
			get
			{
				return this.ObjectTypeField;
			}
			set
			{
				this.ObjectTypeField = value;
			}
		}

		// Token: 0x04002407 RID: 9223
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002408 RID: 9224
		private Guid ObjectIdField;

		// Token: 0x04002409 RID: 9225
		private string ObjectTypeField;
	}
}
