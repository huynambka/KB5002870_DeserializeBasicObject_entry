using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D10 RID: 3344
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class WebSpaces : List<WebSpace>
	{
		// Token: 0x06008EC6 RID: 36550 RVA: 0x003E2358 File Offset: 0x003E0558
		public WebSpaces()
		{
		}

		// Token: 0x06008EC7 RID: 36551 RVA: 0x003E2360 File Offset: 0x003E0560
		public WebSpaces(List<WebSpace> webspaces)
			: base(webspaces)
		{
		}
	}
}
