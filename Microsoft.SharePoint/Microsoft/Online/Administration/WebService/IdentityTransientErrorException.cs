using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200056C RID: 1388
	[DebuggerStepThrough]
	[DataContract(Name = "IdentityTransientErrorException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class IdentityTransientErrorException : MsolAdministrationException
	{
		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x0600338C RID: 13196 RVA: 0x001F77AC File Offset: 0x001F59AC
		// (set) Token: 0x0600338D RID: 13197 RVA: 0x001F77B4 File Offset: 0x001F59B4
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

		// Token: 0x04002308 RID: 8968
		private string ErrorTypeField;
	}
}
