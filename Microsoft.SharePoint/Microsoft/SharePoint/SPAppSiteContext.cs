using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020006C9 RID: 1737
	[DataContract]
	[ClientCallableType(ServerTypeId = "5D861CDF-2818-4912-AFD3-82CAA1032837", Name = "AppSiteContext", ValueObject = true)]
	public sealed class SPAppSiteContext
	{
		// Token: 0x06004416 RID: 17430 RVA: 0x0021AB4D File Offset: 0x00218D4D
		internal SPAppSiteContext(string siteUrl)
		{
			this.SiteUrl = siteUrl;
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06004417 RID: 17431 RVA: 0x0021AB5C File Offset: 0x00218D5C
		// (set) Token: 0x06004418 RID: 17432 RVA: 0x0021AB64 File Offset: 0x00218D64
		[ClientCallableProperty(SetProperty = false)]
		[DataMember]
		public string SiteUrl { get; private set; }
	}
}
