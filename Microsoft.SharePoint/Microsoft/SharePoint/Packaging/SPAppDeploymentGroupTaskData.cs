using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D83 RID: 7555
	[DataContract]
	internal class SPAppDeploymentGroupTaskData : ITaskData
	{
		// Token: 0x17005A73 RID: 23155
		// (get) Token: 0x06012A77 RID: 76407 RVA: 0x0072509E File Offset: 0x0072329E
		internal IDictionary<Uri, string> AppParts
		{
			get
			{
				if (this.appParts == null)
				{
					this.appParts = new Dictionary<Uri, string>(4);
				}
				return this.appParts;
			}
		}

		// Token: 0x0400C4FC RID: 50428
		[DataMember]
		private Dictionary<Uri, string> appParts;
	}
}
