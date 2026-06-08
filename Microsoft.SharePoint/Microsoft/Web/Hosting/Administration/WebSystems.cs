using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D12 RID: 3346
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class WebSystems : List<WebSystem>
	{
		// Token: 0x06008EDB RID: 36571 RVA: 0x003E240A File Offset: 0x003E060A
		public WebSystems()
		{
		}

		// Token: 0x06008EDC RID: 36572 RVA: 0x003E2412 File Offset: 0x003E0612
		public WebSystems(List<WebSystem> list)
			: base(list)
		{
		}
	}
}
