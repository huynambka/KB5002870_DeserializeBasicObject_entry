using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004BF RID: 1215
	[DataContract(Name = "LookupObjectIdByPrincipalNameResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class LookupObjectIdByPrincipalNameResponse : Response
	{
		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x060031D1 RID: 12753 RVA: 0x001F694D File Offset: 0x001F4B4D
		// (set) Token: 0x060031D2 RID: 12754 RVA: 0x001F6955 File Offset: 0x001F4B55
		[DataMember]
		public IdLookupResult[] ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x04002281 RID: 8833
		private IdLookupResult[] ReturnValueField;
	}
}
