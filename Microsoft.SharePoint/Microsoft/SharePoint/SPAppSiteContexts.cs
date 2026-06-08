using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020006CA RID: 1738
	[DataContract]
	internal sealed class SPAppSiteContexts
	{
		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06004419 RID: 17433 RVA: 0x0021AB6D File Offset: 0x00218D6D
		// (set) Token: 0x0600441A RID: 17434 RVA: 0x0021AB75 File Offset: 0x00218D75
		[ClientCallableProperty(SetProperty = false)]
		[DataMember]
		internal List<SPAppSiteContext> SiteContexts { get; private set; }

		// Token: 0x0600441B RID: 17435 RVA: 0x0021AB7E File Offset: 0x00218D7E
		internal SPAppSiteContexts()
		{
			this.SiteContexts = null;
		}

		// Token: 0x0600441C RID: 17436 RVA: 0x0021AB90 File Offset: 0x00218D90
		internal bool PushSiteContext(string siteUrl)
		{
			bool flag = true;
			if (this.SiteContexts == null)
			{
				this.SiteContexts = new List<SPAppSiteContext>();
			}
			int i = 0;
			while (i < this.SiteContexts.Count)
			{
				if (this.SiteContexts[i].SiteUrl == siteUrl)
				{
					if (i == 0)
					{
						flag = false;
						break;
					}
					this.SiteContexts.RemoveAt(i);
					break;
				}
				else
				{
					i++;
				}
			}
			if (flag)
			{
				SPAppSiteContext spappSiteContext = new SPAppSiteContext(siteUrl);
				this.SiteContexts.Insert(0, spappSiteContext);
				for (i = 5; i < this.SiteContexts.Count; i++)
				{
					this.SiteContexts.RemoveAt(i);
				}
			}
			return flag;
		}

		// Token: 0x04002B56 RID: 11094
		internal const int MaxSiteContextsCount = 5;
	}
}
