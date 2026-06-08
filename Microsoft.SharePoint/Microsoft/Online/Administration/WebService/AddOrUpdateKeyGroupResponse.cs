using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000489 RID: 1161
	[DebuggerStepThrough]
	[DataContract(Name = "AddOrUpdateKeyGroupResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddOrUpdateKeyGroupResponse : Response
	{
		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x0600312F RID: 12591 RVA: 0x001F6407 File Offset: 0x001F4607
		// (set) Token: 0x06003130 RID: 12592 RVA: 0x001F640F File Offset: 0x001F460F
		[DataMember]
		public byte[] ReturnValue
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

		// Token: 0x0400224B RID: 8779
		private byte[] ReturnValueField;
	}
}
