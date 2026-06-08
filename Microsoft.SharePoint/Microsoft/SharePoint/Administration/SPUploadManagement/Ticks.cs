using System;

namespace Microsoft.SharePoint.Administration.SPUploadManagement
{
	// Token: 0x020002C4 RID: 708
	internal static class Ticks
	{
		// Token: 0x0600233B RID: 9019 RVA: 0x001E8240 File Offset: 0x001E6440
		internal static uint GetTicks32()
		{
			long ticks = DateTime.UtcNow.Ticks;
			if (Ticks.startTicks == 0L)
			{
				Ticks.startTicks = ticks;
			}
			return (uint)((1L + ticks - Ticks.startTicks) & 2147483647L);
		}

		// Token: 0x0600233C RID: 9020 RVA: 0x001E827C File Offset: 0x001E647C
		internal static long GetTicks64()
		{
			long num = Ticks.GetUnixTimestampInMs();
			num += 11644473600000L;
			return num * 10000L;
		}

		// Token: 0x0600233D RID: 9021 RVA: 0x001E82A8 File Offset: 0x001E64A8
		internal static long GetUnixTimestampInMs()
		{
			return (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;
		}

		// Token: 0x0400178E RID: 6030
		private static long startTicks;
	}
}
