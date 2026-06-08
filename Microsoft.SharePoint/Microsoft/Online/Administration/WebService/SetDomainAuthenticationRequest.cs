using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200046C RID: 1132
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetDomainAuthenticationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetDomainAuthenticationRequest : Request
	{
		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x060030C2 RID: 12482 RVA: 0x001F6077 File Offset: 0x001F4277
		// (set) Token: 0x060030C3 RID: 12483 RVA: 0x001F607F File Offset: 0x001F427F
		[DataMember]
		public DomainAuthenticationType Authentication
		{
			get
			{
				return this.AuthenticationField;
			}
			set
			{
				this.AuthenticationField = value;
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x060030C4 RID: 12484 RVA: 0x001F6088 File Offset: 0x001F4288
		// (set) Token: 0x060030C5 RID: 12485 RVA: 0x001F6090 File Offset: 0x001F4290
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x060030C6 RID: 12486 RVA: 0x001F6099 File Offset: 0x001F4299
		// (set) Token: 0x060030C7 RID: 12487 RVA: 0x001F60A1 File Offset: 0x001F42A1
		[DataMember]
		public DomainFederationSettings FederationSettings
		{
			get
			{
				return this.FederationSettingsField;
			}
			set
			{
				this.FederationSettingsField = value;
			}
		}

		// Token: 0x04002223 RID: 8739
		private DomainAuthenticationType AuthenticationField;

		// Token: 0x04002224 RID: 8740
		private string DomainNameField;

		// Token: 0x04002225 RID: 8741
		private DomainFederationSettings FederationSettingsField;
	}
}
