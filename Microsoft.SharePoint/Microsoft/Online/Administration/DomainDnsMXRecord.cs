using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000613 RID: 1555
	[DebuggerStepThrough]
	[DataContract(Name = "DomainDnsMXRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DomainDnsMXRecord : DomainDnsRecord
	{
		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06003912 RID: 14610 RVA: 0x001FA65E File Offset: 0x001F885E
		// (set) Token: 0x06003913 RID: 14611 RVA: 0x001FA666 File Offset: 0x001F8866
		[DataMember]
		public string MailExchange
		{
			get
			{
				return this.MailExchangeField;
			}
			set
			{
				this.MailExchangeField = value;
			}
		}

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06003914 RID: 14612 RVA: 0x001FA66F File Offset: 0x001F886F
		// (set) Token: 0x06003915 RID: 14613 RVA: 0x001FA677 File Offset: 0x001F8877
		[DataMember]
		public int? Preference
		{
			get
			{
				return this.PreferenceField;
			}
			set
			{
				this.PreferenceField = value;
			}
		}

		// Token: 0x040026D0 RID: 9936
		private string MailExchangeField;

		// Token: 0x040026D1 RID: 9937
		private int? PreferenceField;
	}
}
