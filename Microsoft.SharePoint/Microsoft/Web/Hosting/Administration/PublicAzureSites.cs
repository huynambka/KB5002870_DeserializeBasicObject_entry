using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CFA RID: 3322
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	internal class PublicAzureSites : List<PublicAzureSite>
	{
		// Token: 0x06008E41 RID: 36417 RVA: 0x003E1EF4 File Offset: 0x003E00F4
		public PublicAzureSites()
		{
		}

		// Token: 0x06008E42 RID: 36418 RVA: 0x003E1EFC File Offset: 0x003E00FC
		public PublicAzureSites(List<PublicAzureSite> sites)
			: base(sites)
		{
		}
	}
}
