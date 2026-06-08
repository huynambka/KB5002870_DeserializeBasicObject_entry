using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C0 RID: 1216
	[DebuggerStepThrough]
	[DataContract(Name = "LookupObjectIdByEmailAddressResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class LookupObjectIdByEmailAddressResponse : Response
	{
		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x001F6966 File Offset: 0x001F4B66
		// (set) Token: 0x060031D5 RID: 12757 RVA: 0x001F696E File Offset: 0x001F4B6E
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

		// Token: 0x04002282 RID: 8834
		private IdLookupResult[] ReturnValueField;
	}
}
