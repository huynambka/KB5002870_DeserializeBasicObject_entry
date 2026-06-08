using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D0D RID: 3341
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Users : List<User>
	{
		// Token: 0x06008EB8 RID: 36536 RVA: 0x003E22E2 File Offset: 0x003E04E2
		public Users()
		{
		}

		// Token: 0x06008EB9 RID: 36537 RVA: 0x003E22EA File Offset: 0x003E04EA
		public Users(List<User> users)
			: base(users)
		{
		}
	}
}
