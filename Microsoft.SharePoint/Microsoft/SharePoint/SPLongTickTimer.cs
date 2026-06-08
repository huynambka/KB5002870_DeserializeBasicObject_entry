using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DF0 RID: 7664
	internal struct SPLongTickTimer
	{
		// Token: 0x06012ECE RID: 77518 RVA: 0x00748069 File Offset: 0x00746269
		internal SPLongTickTimer(long ticksPerLongTick)
		{
			this.m_ticksPerLongTick = ticksPerLongTick;
		}

		// Token: 0x17005B42 RID: 23362
		// (get) Token: 0x06012ECF RID: 77519 RVA: 0x00748072 File Offset: 0x00746272
		internal long Value
		{
			get
			{
				return SPLongTickTimer.Ticks / this.m_ticksPerLongTick;
			}
		}

		// Token: 0x17005B43 RID: 23363
		// (get) Token: 0x06012ED0 RID: 77520 RVA: 0x00748080 File Offset: 0x00746280
		internal long TicksPerLongTick
		{
			get
			{
				return this.m_ticksPerLongTick;
			}
		}

		// Token: 0x06012ED1 RID: 77521 RVA: 0x00748088 File Offset: 0x00746288
		internal SPLongTickTimer Multiply(int count)
		{
			return new SPLongTickTimer((long)count * this.m_ticksPerLongTick);
		}

		// Token: 0x06012ED2 RID: 77522 RVA: 0x00748098 File Offset: 0x00746298
		internal long TicksSinceValue(long oldValue)
		{
			return (this.Value - oldValue) * this.m_ticksPerLongTick + SPLongTickTimer.Ticks % this.m_ticksPerLongTick;
		}

		// Token: 0x17005B44 RID: 23364
		// (get) Token: 0x06012ED3 RID: 77523 RVA: 0x007480B8 File Offset: 0x007462B8
		private static long Ticks
		{
			get
			{
				return DateTime.UtcNow.Ticks;
			}
		}

		// Token: 0x0400C659 RID: 50777
		private long m_ticksPerLongTick;
	}
}
