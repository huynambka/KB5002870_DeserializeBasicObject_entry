using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200044F RID: 1103
	[DataContract(Name = "SetPartnerDapEnabledRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetPartnerDapEnabledRequest : Request
	{
		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06003053 RID: 12371 RVA: 0x001F5CD6 File Offset: 0x001F3ED6
		// (set) Token: 0x06003054 RID: 12372 RVA: 0x001F5CDE File Offset: 0x001F3EDE
		[DataMember]
		public bool DapEnabled
		{
			get
			{
				return this.DapEnabledField;
			}
			set
			{
				this.DapEnabledField = value;
			}
		}

		// Token: 0x040021FA RID: 8698
		private bool DapEnabledField;
	}
}
