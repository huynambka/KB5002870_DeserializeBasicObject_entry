using System;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x02000281 RID: 641
	public static class CombGuidGenerator
	{
		// Token: 0x0600202F RID: 8239 RVA: 0x001D646B File Offset: 0x001D466B
		public static Guid NewGuid()
		{
			return CombGuidGenerator.NewGuid(DateTime.UtcNow);
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x001D6477 File Offset: 0x001D4677
		public static Guid NewGuid(DateTime time)
		{
			return CombGuidGenerator.NewGuid(Guid.NewGuid(), time);
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x001D6484 File Offset: 0x001D4684
		public static DateTime ExtractDateTimeFromCombGuid(Guid guid)
		{
			long ticksFromGuid = CombGuidGenerator.GetTicksFromGuid(guid);
			return new DateTime(ticksFromGuid, DateTimeKind.Utc);
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x001D64A0 File Offset: 0x001D46A0
		public static bool IsCombGuid(Guid guid)
		{
			long ticksFromGuid = CombGuidGenerator.GetTicksFromGuid(guid);
			return DateTime.MinValue.Ticks <= ticksFromGuid && ticksFromGuid <= DateTime.MaxValue.Ticks;
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x001D64DC File Offset: 0x001D46DC
		private static long GetTicksFromGuid(Guid guid)
		{
			byte[] array = guid.ToByteArray();
			byte[] array2 = new byte[8];
			Array.Copy(array, 10, array2, 0, 6);
			Array.Copy(array, 8, array2, 6, 2);
			Array.Reverse(array2);
			return BitConverter.ToInt64(array2, 0);
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x001D651C File Offset: 0x001D471C
		public static Guid NewGuid(Guid guid, DateTime time)
		{
			byte[] array = guid.ToByteArray();
			byte[] bytes = BitConverter.GetBytes(time.Ticks);
			Array.Reverse(bytes);
			Array.Copy(bytes, 0, array, 10, 6);
			Array.Copy(bytes, 6, array, 8, 2);
			return new Guid(array);
		}
	}
}
