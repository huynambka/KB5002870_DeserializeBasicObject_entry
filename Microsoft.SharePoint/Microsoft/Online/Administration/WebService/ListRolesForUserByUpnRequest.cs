using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003F8 RID: 1016
	[DataContract(Name = "ListRolesForUserByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListRolesForUserByUpnRequest : Request
	{
		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x001F4E90 File Offset: 0x001F3090
		// (set) Token: 0x06002EA1 RID: 11937 RVA: 0x001F4E98 File Offset: 0x001F3098
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x0400214C RID: 8524
		private string UserPrincipalNameField;
	}
}
