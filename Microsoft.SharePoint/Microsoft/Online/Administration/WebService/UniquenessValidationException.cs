using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200057A RID: 1402
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "UniquenessValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class UniquenessValidationException : PropertyValidationException
	{
		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x060033AA RID: 13226 RVA: 0x001F78A4 File Offset: 0x001F5AA4
		// (set) Token: 0x060033AB RID: 13227 RVA: 0x001F78AC File Offset: 0x001F5AAC
		[DataMember]
		public string[] ConflictingValues
		{
			get
			{
				return this.ConflictingValuesField;
			}
			set
			{
				this.ConflictingValuesField = value;
			}
		}

		// Token: 0x04002310 RID: 8976
		private string[] ConflictingValuesField;
	}
}
