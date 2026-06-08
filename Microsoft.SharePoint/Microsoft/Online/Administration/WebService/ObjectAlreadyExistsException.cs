using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200051A RID: 1306
	[DebuggerStepThrough]
	[KnownType(typeof(DomainNameConflictException))]
	[KnownType(typeof(DelegationEntryAlreadyExistsException))]
	[KnownType(typeof(GroupAlreadyExistsException))]
	[KnownType(typeof(DomainAlreadyExistsInOldSystemException))]
	[DataContract(Name = "ObjectAlreadyExistsException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[KnownType(typeof(MemberAlreadyExistsException))]
	[KnownType(typeof(UserAlreadyExistsException))]
	[KnownType(typeof(DomainAlreadyExistsException))]
	internal class ObjectAlreadyExistsException : DataOperationException
	{
		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x060032F2 RID: 13042 RVA: 0x001F72B8 File Offset: 0x001F54B8
		// (set) Token: 0x060032F3 RID: 13043 RVA: 0x001F72C0 File Offset: 0x001F54C0
		[DataMember]
		public string ObjectKey
		{
			get
			{
				return this.ObjectKeyField;
			}
			set
			{
				this.ObjectKeyField = value;
			}
		}

		// Token: 0x040022E4 RID: 8932
		private string ObjectKeyField;
	}
}
