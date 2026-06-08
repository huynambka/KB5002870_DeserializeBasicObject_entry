using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000571 RID: 1393
	[DataContract(Name = "StringLengthValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class StringLengthValidationException : PropertyValidationException
	{
		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06003399 RID: 13209 RVA: 0x001F7818 File Offset: 0x001F5A18
		// (set) Token: 0x0600339A RID: 13210 RVA: 0x001F7820 File Offset: 0x001F5A20
		[DataMember]
		public int? MaxLength
		{
			get
			{
				return this.MaxLengthField;
			}
			set
			{
				this.MaxLengthField = value;
			}
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x0600339B RID: 13211 RVA: 0x001F7829 File Offset: 0x001F5A29
		// (set) Token: 0x0600339C RID: 13212 RVA: 0x001F7831 File Offset: 0x001F5A31
		[DataMember]
		public int? MinLength
		{
			get
			{
				return this.MinLengthField;
			}
			set
			{
				this.MinLengthField = value;
			}
		}

		// Token: 0x0400230C RID: 8972
		private int? MaxLengthField;

		// Token: 0x0400230D RID: 8973
		private int? MinLengthField;
	}
}
