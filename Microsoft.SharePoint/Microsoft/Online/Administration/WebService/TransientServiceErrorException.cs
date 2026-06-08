using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000556 RID: 1366
	[DataContract(Name = "TransientServiceErrorException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class TransientServiceErrorException : MsolAdministrationException
	{
		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x0600334C RID: 13132 RVA: 0x001F7597 File Offset: 0x001F5797
		// (set) Token: 0x0600334D RID: 13133 RVA: 0x001F759F File Offset: 0x001F579F
		[DataMember]
		public string ErrorType
		{
			get
			{
				return this.ErrorTypeField;
			}
			set
			{
				this.ErrorTypeField = value;
			}
		}

		// Token: 0x040022F3 RID: 8947
		private string ErrorTypeField;
	}
}
