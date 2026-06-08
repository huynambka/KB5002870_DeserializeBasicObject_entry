using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A4 RID: 1444
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "KeyGroup", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class KeyGroup : IExtensibleDataObject
	{
		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x0600349F RID: 13471 RVA: 0x001F80B7 File Offset: 0x001F62B7
		// (set) Token: 0x060034A0 RID: 13472 RVA: 0x001F80BF File Offset: 0x001F62BF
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

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x060034A1 RID: 13473 RVA: 0x001F80C8 File Offset: 0x001F62C8
		// (set) Token: 0x060034A2 RID: 13474 RVA: 0x001F80D0 File Offset: 0x001F62D0
		[DataMember]
		public string Description
		{
			get
			{
				return this.DescriptionField;
			}
			set
			{
				this.DescriptionField = value;
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x060034A3 RID: 13475 RVA: 0x001F80D9 File Offset: 0x001F62D9
		// (set) Token: 0x060034A4 RID: 13476 RVA: 0x001F80E1 File Offset: 0x001F62E1
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.DisplayNameField;
			}
			set
			{
				this.DisplayNameField = value;
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x060034A5 RID: 13477 RVA: 0x001F80EA File Offset: 0x001F62EA
		// (set) Token: 0x060034A6 RID: 13478 RVA: 0x001F80F2 File Offset: 0x001F62F2
		[DataMember]
		public Guid KeyGroupId
		{
			get
			{
				return this.KeyGroupIdField;
			}
			set
			{
				this.KeyGroupIdField = value;
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x060034A7 RID: 13479 RVA: 0x001F80FB File Offset: 0x001F62FB
		// (set) Token: 0x060034A8 RID: 13480 RVA: 0x001F8103 File Offset: 0x001F6303
		[DataMember]
		public Key[] Keys
		{
			get
			{
				return this.KeysField;
			}
			set
			{
				this.KeysField = value;
			}
		}

		// Token: 0x040023C5 RID: 9157
		private ExtensionDataObject extensionDataField;

		// Token: 0x040023C6 RID: 9158
		private string DescriptionField;

		// Token: 0x040023C7 RID: 9159
		private string DisplayNameField;

		// Token: 0x040023C8 RID: 9160
		private Guid KeyGroupIdField;

		// Token: 0x040023C9 RID: 9161
		private Key[] KeysField;
	}
}
