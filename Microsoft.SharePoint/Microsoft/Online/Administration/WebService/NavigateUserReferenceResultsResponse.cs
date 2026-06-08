using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B4 RID: 1204
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "NavigateUserReferenceResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class NavigateUserReferenceResultsResponse : Response
	{
		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x060031B0 RID: 12720 RVA: 0x001F683A File Offset: 0x001F4A3A
		// (set) Token: 0x060031B1 RID: 12721 RVA: 0x001F6842 File Offset: 0x001F4A42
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

		// Token: 0x04002276 RID: 8822
		private ListObjectReferenceResults ReturnValueField;
	}
}
