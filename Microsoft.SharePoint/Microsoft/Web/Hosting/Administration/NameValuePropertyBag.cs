using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF6 RID: 3318
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class NameValuePropertyBag : List<NameValuePair>
	{
		// Token: 0x06008E31 RID: 36401 RVA: 0x003E1E6D File Offset: 0x003E006D
		public NameValuePropertyBag()
		{
		}

		// Token: 0x06008E32 RID: 36402 RVA: 0x003E1E75 File Offset: 0x003E0075
		public NameValuePropertyBag(List<NameValuePair> nameValuePairs)
			: base(nameValuePairs)
		{
		}
	}
}
