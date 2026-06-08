using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A1 RID: 1441
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ServicePrincipalExtended", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class ServicePrincipalExtended : ServicePrincipal
	{
		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06003489 RID: 13449 RVA: 0x001F7FFD File Offset: 0x001F61FD
		// (set) Token: 0x0600348A RID: 13450 RVA: 0x001F8005 File Offset: 0x001F6205
		[DataMember]
		public ServicePrincipalCredential[] Credentials
		{
			get
			{
				return this.CredentialsField;
			}
			set
			{
				this.CredentialsField = value;
			}
		}

		// Token: 0x040023B6 RID: 9142
		private ServicePrincipalCredential[] CredentialsField;
	}
}
