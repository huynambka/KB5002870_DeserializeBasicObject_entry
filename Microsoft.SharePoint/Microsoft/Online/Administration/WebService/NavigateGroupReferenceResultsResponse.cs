using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000493 RID: 1171
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "NavigateGroupReferenceResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigateGroupReferenceResultsResponse : Response
	{
		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x0600314D RID: 12621 RVA: 0x001F6501 File Offset: 0x001F4701
		// (set) Token: 0x0600314E RID: 12622 RVA: 0x001F6509 File Offset: 0x001F4709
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

		// Token: 0x04002255 RID: 8789
		private ListObjectReferenceResults ReturnValueField;
	}
}
