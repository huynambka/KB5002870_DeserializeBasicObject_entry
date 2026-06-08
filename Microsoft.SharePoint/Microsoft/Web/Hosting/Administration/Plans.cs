using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF8 RID: 3320
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Plans : List<Plan>
	{
		// Token: 0x06008E38 RID: 36408 RVA: 0x003E1EA8 File Offset: 0x003E00A8
		public Plans()
		{
		}

		// Token: 0x06008E39 RID: 36409 RVA: 0x003E1EB0 File Offset: 0x003E00B0
		public Plans(List<Plan> plans)
			: base(plans)
		{
		}
	}
}
