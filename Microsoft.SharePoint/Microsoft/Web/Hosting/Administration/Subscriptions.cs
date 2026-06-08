using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D07 RID: 3335
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Subscriptions : List<Subscription>
	{
		// Token: 0x06008E95 RID: 36501 RVA: 0x003E21BA File Offset: 0x003E03BA
		public Subscriptions()
		{
		}

		// Token: 0x06008E96 RID: 36502 RVA: 0x003E21C2 File Offset: 0x003E03C2
		public Subscriptions(List<Subscription> subscriptions)
			: base(subscriptions)
		{
		}
	}
}
