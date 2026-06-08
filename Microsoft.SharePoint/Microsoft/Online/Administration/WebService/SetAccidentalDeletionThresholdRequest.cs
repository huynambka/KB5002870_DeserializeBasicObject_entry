using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200044C RID: 1100
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetAccidentalDeletionThresholdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetAccidentalDeletionThresholdRequest : Request
	{
		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x001F5C69 File Offset: 0x001F3E69
		// (set) Token: 0x06003047 RID: 12359 RVA: 0x001F5C71 File Offset: 0x001F3E71
		[DataMember]
		public uint AccidentalDeletionThreshold
		{
			get
			{
				return this.AccidentalDeletionThresholdField;
			}
			set
			{
				this.AccidentalDeletionThresholdField = value;
			}
		}

		// Token: 0x040021F5 RID: 8693
		private uint AccidentalDeletionThresholdField;
	}
}
