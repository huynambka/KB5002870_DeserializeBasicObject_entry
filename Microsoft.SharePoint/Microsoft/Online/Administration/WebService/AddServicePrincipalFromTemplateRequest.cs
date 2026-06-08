using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C8 RID: 968
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddServicePrincipalFromTemplateRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class AddServicePrincipalFromTemplateRequest : Request
	{
		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06002DE2 RID: 11746 RVA: 0x001F4859 File Offset: 0x001F2A59
		// (set) Token: 0x06002DE3 RID: 11747 RVA: 0x001F4861 File Offset: 0x001F2A61
		[DataMember]
		public string ServiceTypeName
		{
			get
			{
				return this.ServiceTypeNameField;
			}
			set
			{
				this.ServiceTypeNameField = value;
			}
		}

		// Token: 0x04002105 RID: 8453
		private string ServiceTypeNameField;
	}
}
