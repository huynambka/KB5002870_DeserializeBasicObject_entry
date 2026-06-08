using System;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038D7 RID: 14551
	internal class LeftVirtualNavigationWebPart : VirtualNavigationWebPart
	{
		// Token: 0x1700A95B RID: 43355
		// (get) Token: 0x06021B55 RID: 138069 RVA: 0x00BBECEB File Offset: 0x00BBCEEB
		public override string Id
		{
			get
			{
				return VirtualNavigationWebPart.LeftNavigationWebPartId;
			}
		}

		// Token: 0x1700A95C RID: 43356
		// (get) Token: 0x06021B56 RID: 138070 RVA: 0x00BBECF2 File Offset: 0x00BBCEF2
		public override string Name
		{
			get
			{
				return "QuickLaunchMenu";
			}
		}

		// Token: 0x1700A95D RID: 43357
		// (get) Token: 0x06021B57 RID: 138071 RVA: 0x00BBECF9 File Offset: 0x00BBCEF9
		public override VirtualNavigationWebPart.NavigationDirection Direction
		{
			get
			{
				return VirtualNavigationWebPart.NavigationDirection.LeftNavigation;
			}
		}

		// Token: 0x1700A95E RID: 43358
		// (get) Token: 0x06021B58 RID: 138072 RVA: 0x00BBECFC File Offset: 0x00BBCEFC
		public override string ListType
		{
			get
			{
				return "QuickLaunchMenu";
			}
		}

		// Token: 0x06021B59 RID: 138073 RVA: 0x00BBED03 File Offset: 0x00BBCF03
		public LeftVirtualNavigationWebPart(PageImpressionManager piMgr)
		{
			base.PageImpressionManager = piMgr;
		}
	}
}
