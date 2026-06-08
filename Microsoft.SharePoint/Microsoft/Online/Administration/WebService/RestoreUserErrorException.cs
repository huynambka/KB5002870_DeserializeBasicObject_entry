using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200052C RID: 1324
	[DataContract(Name = "RestoreUserErrorException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RestoreUserErrorException : DataOperationException
	{
		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x0600330C RID: 13068 RVA: 0x001F738C File Offset: 0x001F558C
		// (set) Token: 0x0600330D RID: 13069 RVA: 0x001F7394 File Offset: 0x001F5594
		[DataMember]
		public RestoreUserError[] RestoreUserErrors
		{
			get
			{
				return this.RestoreUserErrorsField;
			}
			set
			{
				this.RestoreUserErrorsField = value;
			}
		}

		// Token: 0x040022E8 RID: 8936
		private RestoreUserError[] RestoreUserErrorsField;
	}
}
