using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000492 RID: 1170
	[DataContract(Name = "ListGroupReferencesResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListGroupReferencesResponse : Response
	{
		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x0600314A RID: 12618 RVA: 0x001F64E8 File Offset: 0x001F46E8
		// (set) Token: 0x0600314B RID: 12619 RVA: 0x001F64F0 File Offset: 0x001F46F0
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

		// Token: 0x04002254 RID: 8788
		private ListObjectReferenceResults ReturnValueField;
	}
}
