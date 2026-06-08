using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003363 RID: 13155
	[TargetUpgradableObject(typeof(SPSite))]
	[Phase(-1)]
	internal class SPWebTemplateSequenceForSite : SPWebTemplateSequence
	{
		// Token: 0x17009F80 RID: 40832
		// (get) Token: 0x0601ED9A RID: 126362 RVA: 0x00AA05FA File Offset: 0x00A9E7FA
		internal override SPSite Site
		{
			get
			{
				return base.UpgradableObject as SPSite;
			}
		}

		// Token: 0x17009F81 RID: 40833
		// (get) Token: 0x0601ED9B RID: 126363 RVA: 0x00AA0607 File Offset: 0x00A9E807
		internal override SPWeb Web
		{
			get
			{
				return this.Site.RootWeb;
			}
		}
	}
}
