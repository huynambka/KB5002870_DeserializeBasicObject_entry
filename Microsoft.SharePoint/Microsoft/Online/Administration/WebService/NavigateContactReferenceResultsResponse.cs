using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004EA RID: 1258
	[DataContract(Name = "NavigateContactReferenceResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateContactReferenceResultsResponse : Response
	{
		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06003274 RID: 12916 RVA: 0x001F6EA1 File Offset: 0x001F50A1
		// (set) Token: 0x06003275 RID: 12917 RVA: 0x001F6EA9 File Offset: 0x001F50A9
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

		// Token: 0x040022BD RID: 8893
		private ListObjectReferenceResults ReturnValueField;
	}
}
