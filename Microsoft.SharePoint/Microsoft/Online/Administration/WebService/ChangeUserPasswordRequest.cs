using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200040D RID: 1037
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ChangeUserPasswordRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ChangeUserPasswordRequest : Request
	{
		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06002F1D RID: 12061 RVA: 0x001F52AC File Offset: 0x001F34AC
		// (set) Token: 0x06002F1E RID: 12062 RVA: 0x001F52B4 File Offset: 0x001F34B4
		[DataMember]
		public string CipherValue
		{
			get
			{
				return this.CipherValueField;
			}
			set
			{
				this.CipherValueField = value;
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06002F1F RID: 12063 RVA: 0x001F52BD File Offset: 0x001F34BD
		// (set) Token: 0x06002F20 RID: 12064 RVA: 0x001F52C5 File Offset: 0x001F34C5
		[DataMember]
		public string EncryptionCertSubjectKeyIdentifier
		{
			get
			{
				return this.EncryptionCertSubjectKeyIdentifierField;
			}
			set
			{
				this.EncryptionCertSubjectKeyIdentifierField = value;
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06002F21 RID: 12065 RVA: 0x001F52CE File Offset: 0x001F34CE
		// (set) Token: 0x06002F22 RID: 12066 RVA: 0x001F52D6 File Offset: 0x001F34D6
		[DataMember]
		public int EncryptionVersion
		{
			get
			{
				return this.EncryptionVersionField;
			}
			set
			{
				this.EncryptionVersionField = value;
			}
		}

		// Token: 0x04002180 RID: 8576
		private string CipherValueField;

		// Token: 0x04002181 RID: 8577
		private string EncryptionCertSubjectKeyIdentifierField;

		// Token: 0x04002182 RID: 8578
		private int EncryptionVersionField;
	}
}
