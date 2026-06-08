using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x020015B1 RID: 5553
	internal class SPResourcePathComparer : IEqualityComparer<SPResourcePath>
	{
		// Token: 0x0600E298 RID: 58008 RVA: 0x0059431E File Offset: 0x0059251E
		private SPResourcePathComparer(StringComparison stringComparison)
		{
			this.m_stringComparison = stringComparison;
		}

		// Token: 0x17004512 RID: 17682
		// (get) Token: 0x0600E299 RID: 58009 RVA: 0x0059432D File Offset: 0x0059252D
		// (set) Token: 0x0600E29A RID: 58010 RVA: 0x00594334 File Offset: 0x00592534
		public static SPResourcePathComparer Ordinal { get; private set; } = new SPResourcePathComparer(StringComparison.Ordinal);

		// Token: 0x17004513 RID: 17683
		// (get) Token: 0x0600E29B RID: 58011 RVA: 0x0059433C File Offset: 0x0059253C
		// (set) Token: 0x0600E29C RID: 58012 RVA: 0x00594343 File Offset: 0x00592543
		public static SPResourcePathComparer OrdinalIgnoreCase { get; private set; } = new SPResourcePathComparer(StringComparison.OrdinalIgnoreCase);

		// Token: 0x0600E29D RID: 58013 RVA: 0x0059434B File Offset: 0x0059254B
		public bool Equals(SPResourcePath x, SPResourcePath y)
		{
			return SPResourcePath.Equals(x, y, this.m_stringComparison);
		}

		// Token: 0x0600E29E RID: 58014 RVA: 0x0059435A File Offset: 0x0059255A
		public int GetHashCode(SPResourcePath obj)
		{
			return obj.GetHashCode();
		}

		// Token: 0x04008E97 RID: 36503
		private readonly StringComparison m_stringComparison;
	}
}
