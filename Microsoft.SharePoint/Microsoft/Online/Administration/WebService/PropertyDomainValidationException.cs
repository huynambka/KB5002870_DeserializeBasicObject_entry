using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200057C RID: 1404
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "PropertyDomainValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class PropertyDomainValidationException : PropertyValidationException
	{
		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x060033AE RID: 13230 RVA: 0x001F78C5 File Offset: 0x001F5AC5
		// (set) Token: 0x060033AF RID: 13231 RVA: 0x001F78CD File Offset: 0x001F5ACD
		[DataMember]
		public string ObjectKey
		{
			get
			{
				return this.ObjectKeyField;
			}
			set
			{
				this.ObjectKeyField = value;
			}
		}

		// Token: 0x04002311 RID: 8977
		private string ObjectKeyField;
	}
}
