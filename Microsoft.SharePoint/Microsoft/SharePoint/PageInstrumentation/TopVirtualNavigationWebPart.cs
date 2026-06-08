using System;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038D6 RID: 14550
	internal class TopVirtualNavigationWebPart : VirtualNavigationWebPart
	{
		// Token: 0x1700A957 RID: 43351
		// (get) Token: 0x06021B50 RID: 138064 RVA: 0x00BBECC4 File Offset: 0x00BBCEC4
		public override string Id
		{
			get
			{
				return VirtualNavigationWebPart.TopNavigationWebPartId;
			}
		}

		// Token: 0x1700A958 RID: 43352
		// (get) Token: 0x06021B51 RID: 138065 RVA: 0x00BBECCB File Offset: 0x00BBCECB
		public override string Name
		{
			get
			{
				return "TopNavMenu";
			}
		}

		// Token: 0x1700A959 RID: 43353
		// (get) Token: 0x06021B52 RID: 138066 RVA: 0x00BBECD2 File Offset: 0x00BBCED2
		public override VirtualNavigationWebPart.NavigationDirection Direction
		{
			get
			{
				return VirtualNavigationWebPart.NavigationDirection.TopNavigation;
			}
		}

		// Token: 0x1700A95A RID: 43354
		// (get) Token: 0x06021B53 RID: 138067 RVA: 0x00BBECD5 File Offset: 0x00BBCED5
		public override string ListType
		{
			get
			{
				return "TopNavMenu";
			}
		}

		// Token: 0x06021B54 RID: 138068 RVA: 0x00BBECDC File Offset: 0x00BBCEDC
		public TopVirtualNavigationWebPart(PageImpressionManager piMgr)
		{
			base.PageImpressionManager = piMgr;
		}
	}
}
