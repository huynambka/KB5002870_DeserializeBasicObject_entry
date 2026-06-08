using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000572 RID: 1394
	[KnownType(typeof(TooManyVerifiedDomainException))]
	[DebuggerStepThrough]
	[KnownType(typeof(TooManyMappedTenantsException))]
	[KnownType(typeof(TooManyUnverifiedDomainException))]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[KnownType(typeof(TooManySearchResultsException))]
	[KnownType(typeof(TooManyApplicationPasswordsException))]
	[DataContract(Name = "ItemCountValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[KnownType(typeof(TooManyUserViewsException))]
	internal class ItemCountValidationException : PropertyValidationException
	{
		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x0600339E RID: 13214 RVA: 0x001F7842 File Offset: 0x001F5A42
		// (set) Token: 0x0600339F RID: 13215 RVA: 0x001F784A File Offset: 0x001F5A4A
		[DataMember]
		public int? MaxCount
		{
			get
			{
				return this.MaxCountField;
			}
			set
			{
				this.MaxCountField = value;
			}
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x060033A0 RID: 13216 RVA: 0x001F7853 File Offset: 0x001F5A53
		// (set) Token: 0x060033A1 RID: 13217 RVA: 0x001F785B File Offset: 0x001F5A5B
		[DataMember]
		public int? MinCount
		{
			get
			{
				return this.MinCountField;
			}
			set
			{
				this.MinCountField = value;
			}
		}

		// Token: 0x0400230E RID: 8974
		private int? MaxCountField;

		// Token: 0x0400230F RID: 8975
		private int? MinCountField;
	}
}
