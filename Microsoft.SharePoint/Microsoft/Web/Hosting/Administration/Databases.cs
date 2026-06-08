using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CED RID: 3309
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Databases : List<Database>
	{
		// Token: 0x06008DF9 RID: 36345 RVA: 0x003E1C1F File Offset: 0x003DFE1F
		public Databases()
		{
		}

		// Token: 0x06008DFA RID: 36346 RVA: 0x003E1C27 File Offset: 0x003DFE27
		public Databases(List<Database> databases)
			: base(databases)
		{
		}
	}
}
