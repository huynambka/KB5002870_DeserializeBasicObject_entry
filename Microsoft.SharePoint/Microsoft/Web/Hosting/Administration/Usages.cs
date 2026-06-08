using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D09 RID: 3337
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Usages : List<Usage>
	{
		// Token: 0x06008EA2 RID: 36514 RVA: 0x003E2228 File Offset: 0x003E0428
		public Usages()
		{
		}

		// Token: 0x06008EA3 RID: 36515 RVA: 0x003E2230 File Offset: 0x003E0430
		public Usages(List<Usage> usages)
			: base(usages)
		{
		}
	}
}
