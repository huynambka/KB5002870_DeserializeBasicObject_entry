using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D01 RID: 3329
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Servers : List<Server>
	{
		// Token: 0x06008E63 RID: 36451 RVA: 0x003E2013 File Offset: 0x003E0213
		public Servers()
		{
		}

		// Token: 0x06008E64 RID: 36452 RVA: 0x003E201B File Offset: 0x003E021B
		public Servers(List<Server> list)
			: base(list)
		{
		}
	}
}
