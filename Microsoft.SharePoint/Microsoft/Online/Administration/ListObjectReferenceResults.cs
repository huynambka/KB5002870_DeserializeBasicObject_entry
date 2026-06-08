using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E7 RID: 1511
	[DebuggerStepThrough]
	[DataContract(Name = "ListObjectReferenceResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListObjectReferenceResults : ListResults
	{
		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06003755 RID: 14165 RVA: 0x001F97AA File Offset: 0x001F79AA
		// (set) Token: 0x06003756 RID: 14166 RVA: 0x001F97B2 File Offset: 0x001F79B2
		[DataMember]
		public ReferencedObject[] Results
		{
			get
			{
				return this.ResultsField;
			}
			set
			{
				this.ResultsField = value;
			}
		}

		// Token: 0x040025DD RID: 9693
		private ReferencedObject[] ResultsField;
	}
}
