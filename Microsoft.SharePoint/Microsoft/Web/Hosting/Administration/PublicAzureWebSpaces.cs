using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CFC RID: 3324
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	internal class PublicAzureWebSpaces : List<PublicAzureWebSpace>
	{
		// Token: 0x06008E4A RID: 36426 RVA: 0x003E1F40 File Offset: 0x003E0140
		public PublicAzureWebSpaces()
		{
		}

		// Token: 0x06008E4B RID: 36427 RVA: 0x003E1F48 File Offset: 0x003E0148
		public PublicAzureWebSpaces(List<PublicAzureWebSpace> webspaces)
			: base(webspaces)
		{
		}
	}
}
