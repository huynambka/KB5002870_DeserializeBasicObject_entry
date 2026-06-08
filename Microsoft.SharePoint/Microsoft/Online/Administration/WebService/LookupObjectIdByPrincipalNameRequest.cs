using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000428 RID: 1064
	[DebuggerStepThrough]
	[DataContract(Name = "LookupObjectIdByPrincipalNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class LookupObjectIdByPrincipalNameRequest : Request
	{
		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06002FB4 RID: 12212 RVA: 0x001F57A2 File Offset: 0x001F39A2
		// (set) Token: 0x06002FB5 RID: 12213 RVA: 0x001F57AA File Offset: 0x001F39AA
		[DataMember]
		public IdLookupEntry[] NameList
		{
			get
			{
				return this.NameListField;
			}
			set
			{
				this.NameListField = value;
			}
		}

		// Token: 0x040021BE RID: 8638
		private IdLookupEntry[] NameListField;
	}
}
