using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000509 RID: 1289
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "KeyNotFoundException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class KeyNotFoundException : ObjectNotFoundException
	{
		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x060032DF RID: 13023 RVA: 0x001F721F File Offset: 0x001F541F
		// (set) Token: 0x060032E0 RID: 13024 RVA: 0x001F7227 File Offset: 0x001F5427
		[DataMember]
		public string[] InvalidKeys
		{
			get
			{
				return this.InvalidKeysField;
			}
			set
			{
				this.InvalidKeysField = value;
			}
		}

		// Token: 0x040022E3 RID: 8931
		private string[] InvalidKeysField;
	}
}
