using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003DA RID: 986
	[DataContract(Name = "ListServicePrincipalCredentialsByAppPrincipalIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListServicePrincipalCredentialsByAppPrincipalIdRequest : Request
	{
		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06002E34 RID: 11828 RVA: 0x001F4B09 File Offset: 0x001F2D09
		// (set) Token: 0x06002E35 RID: 11829 RVA: 0x001F4B11 File Offset: 0x001F2D11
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

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06002E36 RID: 11830 RVA: 0x001F4B1A File Offset: 0x001F2D1A
		// (set) Token: 0x06002E37 RID: 11831 RVA: 0x001F4B22 File Offset: 0x001F2D22
		[DataMember]
		public bool? ReturnKeyValues
		{
			get
			{
				return this.ReturnKeyValuesField;
			}
			set
			{
				this.ReturnKeyValuesField = value;
			}
		}

		// Token: 0x04002125 RID: 8485
		private Guid AppPrincipalIdField;

		// Token: 0x04002126 RID: 8486
		private bool? ReturnKeyValuesField;
	}
}
