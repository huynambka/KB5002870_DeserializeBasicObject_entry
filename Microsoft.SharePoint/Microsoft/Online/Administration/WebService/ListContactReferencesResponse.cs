using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E9 RID: 1257
	[DataContract(Name = "ListContactReferencesResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListContactReferencesResponse : Response
	{
		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x001F6E88 File Offset: 0x001F5088
		// (set) Token: 0x06003272 RID: 12914 RVA: 0x001F6E90 File Offset: 0x001F5090
		[DataMember]
		public ListObjectReferenceResults ReturnValue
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

		// Token: 0x040022BC RID: 8892
		private ListObjectReferenceResults ReturnValueField;
	}
}
