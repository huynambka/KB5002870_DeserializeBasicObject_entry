using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004DB RID: 1243
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetAccidentalDeletionInformationResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetAccidentalDeletionInformationResponse : Response
	{
		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06003247 RID: 12871 RVA: 0x001F6D2A File Offset: 0x001F4F2A
		// (set) Token: 0x06003248 RID: 12872 RVA: 0x001F6D32 File Offset: 0x001F4F32
		[DataMember]
		public AccidentalDeletionInformation ReturnValue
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

		// Token: 0x040022AE RID: 8878
		private AccidentalDeletionInformation ReturnValueField;
	}
}
