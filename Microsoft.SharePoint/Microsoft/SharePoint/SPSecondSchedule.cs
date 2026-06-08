using System;
using System.Globalization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001618 RID: 5656
	internal class SPSecondSchedule : SPSchedule
	{
		// Token: 0x0600E689 RID: 59017 RVA: 0x005A8A52 File Offset: 0x005A6C52
		public SPSecondSchedule()
		{
			this.m_lSecondInterval = 15;
		}

		// Token: 0x1700465E RID: 18014
		// (get) Token: 0x0600E68A RID: 59018 RVA: 0x005A8A62 File Offset: 0x005A6C62
		// (set) Token: 0x0600E68B RID: 59019 RVA: 0x005A8A6A File Offset: 0x005A6C6A
		public int Interval
		{
			get
			{
				return this.m_lSecondInterval;
			}
			set
			{
				if (value < 0 || value > 59)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lSecondInterval = value;
			}
		}

		// Token: 0x0600E68C RID: 59020 RVA: 0x005A8A88 File Offset: 0x005A6C88
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "every {0} seconds", new object[] { this.m_lSecondInterval });
		}

		// Token: 0x0400910B RID: 37131
		private int m_lSecondInterval;
	}
}
