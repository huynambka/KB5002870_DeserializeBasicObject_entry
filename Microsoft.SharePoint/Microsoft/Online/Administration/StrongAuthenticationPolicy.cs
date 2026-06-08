using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D3 RID: 1491
	[DataContract(Name = "StrongAuthenticationPolicy", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class StrongAuthenticationPolicy : IExtensibleDataObject
	{
		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x060036B1 RID: 14001 RVA: 0x001F9240 File Offset: 0x001F7440
		// (set) Token: 0x060036B2 RID: 14002 RVA: 0x001F9248 File Offset: 0x001F7448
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

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x060036B3 RID: 14003 RVA: 0x001F9251 File Offset: 0x001F7451
		// (set) Token: 0x060036B4 RID: 14004 RVA: 0x001F9259 File Offset: 0x001F7459
		[DataMember]
		public bool Enabled
		{
			get
			{
				return this.EnabledField;
			}
			set
			{
				this.EnabledField = value;
			}
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x060036B5 RID: 14005 RVA: 0x001F9262 File Offset: 0x001F7462
		// (set) Token: 0x060036B6 RID: 14006 RVA: 0x001F926A File Offset: 0x001F746A
		[DataMember]
		public RelyingPartyStrongAuthenticationPolicy[] RelyingPartyStrongAuthenticationPolicy
		{
			get
			{
				return this.RelyingPartyStrongAuthenticationPolicyField;
			}
			set
			{
				this.RelyingPartyStrongAuthenticationPolicyField = value;
			}
		}

		// Token: 0x04002585 RID: 9605
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002586 RID: 9606
		private bool EnabledField;

		// Token: 0x04002587 RID: 9607
		private RelyingPartyStrongAuthenticationPolicy[] RelyingPartyStrongAuthenticationPolicyField;
	}
}
