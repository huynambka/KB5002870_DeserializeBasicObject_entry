using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200048F RID: 1167
	[DataContract(Name = "NavigateGroupResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class NavigateGroupResultsResponse : Response
	{
		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x001F649D File Offset: 0x001F469D
		// (set) Token: 0x06003142 RID: 12610 RVA: 0x001F64A5 File Offset: 0x001F46A5
		[DataMember]
		public ListGroupResults ReturnValue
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

		// Token: 0x04002251 RID: 8785
		private ListGroupResults ReturnValueField;
	}
}
