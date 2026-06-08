using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D5 RID: 1493
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "TokenClaim", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class TokenClaim : IExtensibleDataObject
	{
		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x060036C1 RID: 14017 RVA: 0x001F92C7 File Offset: 0x001F74C7
		// (set) Token: 0x060036C2 RID: 14018 RVA: 0x001F92CF File Offset: 0x001F74CF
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

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x060036C3 RID: 14019 RVA: 0x001F92D8 File Offset: 0x001F74D8
		// (set) Token: 0x060036C4 RID: 14020 RVA: 0x001F92E0 File Offset: 0x001F74E0
		[DataMember]
		public string TokenName
		{
			get
			{
				return this.TokenNameField;
			}
			set
			{
				this.TokenNameField = value;
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x060036C5 RID: 14021 RVA: 0x001F92E9 File Offset: 0x001F74E9
		// (set) Token: 0x060036C6 RID: 14022 RVA: 0x001F92F1 File Offset: 0x001F74F1
		[DataMember]
		public string Value
		{
			get
			{
				return this.ValueField;
			}
			set
			{
				this.ValueField = value;
			}
		}

		// Token: 0x0400258C RID: 9612
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400258D RID: 9613
		private string TokenNameField;

		// Token: 0x0400258E RID: 9614
		private string ValueField;
	}
}
