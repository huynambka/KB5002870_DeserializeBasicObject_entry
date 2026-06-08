using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D1 RID: 977
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetServicePrincipalByAppPrincipalIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetServicePrincipalByAppPrincipalIdRequest : Request
	{
		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06002E09 RID: 11785 RVA: 0x001F49A0 File Offset: 0x001F2BA0
		// (set) Token: 0x06002E0A RID: 11786 RVA: 0x001F49A8 File Offset: 0x001F2BA8
		[DataMember]
		public Guid AppPrincipalId
		{
			get
			{
				return this.AppPrincipalIdField;
			}
			set
			{
				this.AppPrincipalIdField = value;
			}
		}

		// Token: 0x04002114 RID: 8468
		private Guid AppPrincipalIdField;
	}
}
