using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200054B RID: 1355
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainUsedInApplicationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class DomainUsedInApplicationException : DomainDataOperationException
	{
		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06003335 RID: 13109 RVA: 0x001F74D9 File Offset: 0x001F56D9
		// (set) Token: 0x06003336 RID: 13110 RVA: 0x001F74E1 File Offset: 0x001F56E1
		[DataMember]
		public Guid AppId
		{
			get
			{
				return this.AppIdField;
			}
			set
			{
				this.AppIdField = value;
			}
		}

		// Token: 0x040022ED RID: 8941
		private Guid AppIdField;
	}
}
