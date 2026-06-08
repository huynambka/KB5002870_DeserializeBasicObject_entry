using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003071 RID: 12401
	internal class SPChronoMeter
	{
		// Token: 0x17009A67 RID: 39527
		// (get) Token: 0x0601DFFA RID: 122874 RVA: 0x00A5F0A0 File Offset: 0x00A5D2A0
		internal TimeSpan Elapsed
		{
			get
			{
				TimeSpan timeSpan = (this.m_bStopped ? this.m_dtStop : DateTime.Now).Subtract(this.m_dtStart);
				SPChronoMeter.Resolution resolution = this.m_resolution;
				switch (resolution)
				{
				case SPChronoMeter.Resolution.Milliseconds:
					return TimeSpan.FromMilliseconds((double)((long)timeSpan.TotalMilliseconds));
				case SPChronoMeter.Resolution.Seconds:
					return TimeSpan.FromSeconds((double)((long)timeSpan.TotalSeconds));
				case SPChronoMeter.Resolution.Minutes:
					return TimeSpan.FromMinutes((double)((long)timeSpan.TotalMinutes));
				case SPChronoMeter.Resolution.Hours:
					return TimeSpan.FromHours((double)((long)timeSpan.TotalHours));
				default:
					if (resolution == SPChronoMeter.Resolution.Max)
					{
						return timeSpan;
					}
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x0601DFFB RID: 122875 RVA: 0x00A5F139 File Offset: 0x00A5D339
		internal SPChronoMeter()
			: this(SPChronoMeter.Resolution.Max)
		{
		}

		// Token: 0x0601DFFC RID: 122876 RVA: 0x00A5F146 File Offset: 0x00A5D346
		internal SPChronoMeter(SPChronoMeter.Resolution res)
		{
			this.m_resolution = res;
			this.Start();
		}

		// Token: 0x0601DFFD RID: 122877 RVA: 0x00A5F15B File Offset: 0x00A5D35B
		internal void Start()
		{
			this.m_bStopped = false;
			this.m_dtStart = DateTime.Now;
		}

		// Token: 0x0601DFFE RID: 122878 RVA: 0x00A5F16F File Offset: 0x00A5D36F
		internal void Stop()
		{
			this.m_bStopped = true;
			this.m_dtStop = DateTime.Now;
		}

		// Token: 0x04019167 RID: 102759
		private SPChronoMeter.Resolution m_resolution;

		// Token: 0x04019168 RID: 102760
		private DateTime m_dtStart;

		// Token: 0x04019169 RID: 102761
		private DateTime m_dtStop;

		// Token: 0x0401916A RID: 102762
		private bool m_bStopped;

		// Token: 0x02003072 RID: 12402
		internal enum Resolution
		{
			// Token: 0x0401916C RID: 102764
			Max = 2147483647,
			// Token: 0x0401916D RID: 102765
			Milliseconds = 0,
			// Token: 0x0401916E RID: 102766
			Seconds,
			// Token: 0x0401916F RID: 102767
			Minutes,
			// Token: 0x04019170 RID: 102768
			Hours
		}
	}
}
