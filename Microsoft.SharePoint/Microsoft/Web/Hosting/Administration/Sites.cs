using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D03 RID: 3331
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Sites : List<Site>
	{
		// Token: 0x06008E72 RID: 36466 RVA: 0x003E2092 File Offset: 0x003E0292
		public Sites()
		{
		}

		// Token: 0x06008E73 RID: 36467 RVA: 0x003E209A File Offset: 0x003E029A
		public Sites(List<Site> sites)
			: base(sites)
		{
		}
	}
}
