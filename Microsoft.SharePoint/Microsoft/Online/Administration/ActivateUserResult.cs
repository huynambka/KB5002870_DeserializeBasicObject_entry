using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F6 RID: 1526
	[DataContract(Name = "ActivateUserResult", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ActivateUserResult : IExtensibleDataObject
	{
		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x060037DF RID: 14303 RVA: 0x001F9C38 File Offset: 0x001F7E38
		// (set) Token: 0x060037E0 RID: 14304 RVA: 0x001F9C40 File Offset: 0x001F7E40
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

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x060037E1 RID: 14305 RVA: 0x001F9C49 File Offset: 0x001F7E49
		// (set) Token: 0x060037E2 RID: 14306 RVA: 0x001F9C51 File Offset: 0x001F7E51
		[DataMember]
		public string NewPassword
		{
			get
			{
				return this.NewPasswordField;
			}
			set
			{
				this.NewPasswordField = value;
			}
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x060037E3 RID: 14307 RVA: 0x001F9C5A File Offset: 0x001F7E5A
		// (set) Token: 0x060037E4 RID: 14308 RVA: 0x001F9C62 File Offset: 0x001F7E62
		[DataMember]
		public bool PasswordResetSkipped
		{
			get
			{
				return this.PasswordResetSkippedField;
			}
			set
			{
				this.PasswordResetSkippedField = value;
			}
		}

		// Token: 0x0400261F RID: 9759
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002620 RID: 9760
		private string NewPasswordField;

		// Token: 0x04002621 RID: 9761
		private bool PasswordResetSkippedField;
	}
}
