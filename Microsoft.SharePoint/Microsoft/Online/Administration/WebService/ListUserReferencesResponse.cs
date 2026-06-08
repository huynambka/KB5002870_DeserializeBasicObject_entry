using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B3 RID: 1203
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListUserReferencesResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ListUserReferencesResponse : Response
	{
		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x060031AD RID: 12717 RVA: 0x001F6821 File Offset: 0x001F4A21
		// (set) Token: 0x060031AE RID: 12718 RVA: 0x001F6829 File Offset: 0x001F4A29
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

		// Token: 0x04002275 RID: 8821
		private ListObjectReferenceResults ReturnValueField;
	}
}
