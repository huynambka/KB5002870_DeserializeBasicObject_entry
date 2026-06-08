using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C5 RID: 1477
	[DebuggerStepThrough]
	[DataContract(Name = "RightsManagementUserKey", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RightsManagementUserKey : IExtensibleDataObject
	{
		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06003620 RID: 13856 RVA: 0x001F8D74 File Offset: 0x001F6F74
		// (set) Token: 0x06003621 RID: 13857 RVA: 0x001F8D7C File Offset: 0x001F6F7C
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

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06003622 RID: 13858 RVA: 0x001F8D85 File Offset: 0x001F6F85
		// (set) Token: 0x06003623 RID: 13859 RVA: 0x001F8D8D File Offset: 0x001F6F8D
		[DataMember]
		public byte[] Data
		{
			get
			{
				return this.DataField;
			}
			set
			{
				this.DataField = value;
			}
		}

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06003624 RID: 13860 RVA: 0x001F8D96 File Offset: 0x001F6F96
		// (set) Token: 0x06003625 RID: 13861 RVA: 0x001F8D9E File Offset: 0x001F6F9E
		[DataMember]
		public int Version
		{
			get
			{
				return this.VersionField;
			}
			set
			{
				this.VersionField = value;
			}
		}

		// Token: 0x04002523 RID: 9507
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002524 RID: 9508
		private byte[] DataField;

		// Token: 0x04002525 RID: 9509
		private int VersionField;
	}
}
