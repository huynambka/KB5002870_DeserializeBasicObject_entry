using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200056A RID: 1386
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RoleUsabilityViolationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RoleUsabilityViolationException : MsolAdministrationException
	{
		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06003388 RID: 13192 RVA: 0x001F778B File Offset: 0x001F598B
		// (set) Token: 0x06003389 RID: 13193 RVA: 0x001F7793 File Offset: 0x001F5993
		[DataMember]
		public Guid? RoleId
		{
			get
			{
				return this.RoleIdField;
			}
			set
			{
				this.RoleIdField = value;
			}
		}

		// Token: 0x04002307 RID: 8967
		private Guid? RoleIdField;
	}
}
