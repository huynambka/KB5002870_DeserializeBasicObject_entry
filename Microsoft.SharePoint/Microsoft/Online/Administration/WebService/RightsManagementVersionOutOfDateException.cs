using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000561 RID: 1377
	[DataContract(Name = "RightsManagementVersionOutOfDateException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RightsManagementVersionOutOfDateException : InvalidParameterException
	{
		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x0600336F RID: 13167 RVA: 0x001F76BB File Offset: 0x001F58BB
		// (set) Token: 0x06003370 RID: 13168 RVA: 0x001F76C3 File Offset: 0x001F58C3
		[DataMember]
		public int CurrentVersion
		{
			get
			{
				return this.CurrentVersionField;
			}
			set
			{
				this.CurrentVersionField = value;
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x001F76CC File Offset: 0x001F58CC
		// (set) Token: 0x06003372 RID: 13170 RVA: 0x001F76D4 File Offset: 0x001F58D4
		[DataMember]
		public int NewVersion
		{
			get
			{
				return this.NewVersionField;
			}
			set
			{
				this.NewVersionField = value;
			}
		}

		// Token: 0x040022FF RID: 8959
		private int CurrentVersionField;

		// Token: 0x04002300 RID: 8960
		private int NewVersionField;
	}
}
