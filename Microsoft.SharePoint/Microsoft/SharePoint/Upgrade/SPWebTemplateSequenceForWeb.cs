using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003362 RID: 13154
	[Phase(-1)]
	[TargetUpgradableObject(typeof(SPWeb))]
	internal class SPWebTemplateSequenceForWeb : SPWebTemplateSequence
	{
		// Token: 0x17009F7E RID: 40830
		// (get) Token: 0x0601ED97 RID: 126359 RVA: 0x00AA05D8 File Offset: 0x00A9E7D8
		internal override SPWeb Web
		{
			get
			{
				return base.UpgradableObject as SPWeb;
			}
		}

		// Token: 0x17009F7F RID: 40831
		// (get) Token: 0x0601ED98 RID: 126360 RVA: 0x00AA05E5 File Offset: 0x00A9E7E5
		internal override SPSite Site
		{
			get
			{
				return this.Web.Site;
			}
		}
	}
}
