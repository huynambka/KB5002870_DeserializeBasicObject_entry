using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000429 RID: 1065
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "LookupObjectIdByEmailAddressRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class LookupObjectIdByEmailAddressRequest : Request
	{
		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06002FB7 RID: 12215 RVA: 0x001F57BB File Offset: 0x001F39BB
		// (set) Token: 0x06002FB8 RID: 12216 RVA: 0x001F57C3 File Offset: 0x001F39C3
		[DataMember]
		public string[] EmailAddressList
		{
			get
			{
				return this.EmailAddressListField;
			}
			set
			{
				this.EmailAddressListField = value;
			}
		}

		// Token: 0x040021BF RID: 8639
		private string[] EmailAddressListField;
	}
}
