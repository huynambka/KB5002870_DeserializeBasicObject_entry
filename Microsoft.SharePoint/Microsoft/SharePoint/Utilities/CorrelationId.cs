using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200207D RID: 8317
	internal struct CorrelationId
	{
		// Token: 0x1700620E RID: 25102
		// (get) Token: 0x06014730 RID: 83760 RVA: 0x007EB300 File Offset: 0x007E9500
		public DateTime Timestamp
		{
			get
			{
				DateTime dateTime = new DateTime(this.m_Ticks, DateTimeKind.Utc);
				return dateTime.ToLocalTime();
			}
		}

		// Token: 0x1700620F RID: 25103
		// (get) Token: 0x06014731 RID: 83761 RVA: 0x007EB322 File Offset: 0x007E9522
		public int MachineId
		{
			get
			{
				return this.m_MachineId;
			}
		}

		// Token: 0x17006210 RID: 25104
		// (get) Token: 0x06014732 RID: 83762 RVA: 0x007EB32A File Offset: 0x007E952A
		public ushort FarmId
		{
			get
			{
				return this.m_FarmId;
			}
		}

		// Token: 0x17006211 RID: 25105
		// (get) Token: 0x06014733 RID: 83763 RVA: 0x007EB332 File Offset: 0x007E9532
		public bool IsGeneratedFromServer
		{
			get
			{
				return this.m_IsGeneratedFromServer;
			}
		}

		// Token: 0x17006212 RID: 25106
		// (get) Token: 0x06014734 RID: 83764 RVA: 0x007EB33A File Offset: 0x007E953A
		public Guid Guid
		{
			get
			{
				return this.m_Guid;
			}
		}

		// Token: 0x06014735 RID: 83765 RVA: 0x007EB344 File Offset: 0x007E9544
		public CorrelationId(Guid id)
		{
			this.m_Guid = id;
			byte[] array = id.ToByteArray();
			this.m_IsGeneratedFromServer = (array[7] & 15) == 0 || (array[7] & 15) == 15;
			if (this.m_IsGeneratedFromServer)
			{
				DateTime utcNow = DateTime.UtcNow;
				long num = (Convert.ToInt64(array[0]) << 36) + (Convert.ToInt64(array[1]) << 28) + (Convert.ToInt64(array[2]) << 20) + (Convert.ToInt64(array[3]) << 12) + (Convert.ToInt64(array[4]) << 4) + (Convert.ToInt64(array[5]) >> 4);
				long num2 = utcNow.Ticks / 10000L;
				long num3 = num2 % 17592186044416L;
				long num4 = num2 - num3;
				if (num3 < num)
				{
					num4 -= 1L;
				}
				this.m_Ticks = (num4 + num) * 10000L;
				this.m_FarmId = Convert.ToUInt16(((int)(array[5] & 15) << 12) + ((int)array[6] << 4) + (array[7] >> 4));
				this.m_MachineId = (Convert.ToInt32(array[8]) << 12) + (Convert.ToInt32(array[9]) << 4) + (Convert.ToInt32(array[10]) >> 4);
				return;
			}
			this.m_Ticks = 0L;
			this.m_MachineId = 0;
			this.m_FarmId = 0;
		}

		// Token: 0x06014736 RID: 83766 RVA: 0x007EB474 File Offset: 0x007E9674
		public static Guid NewCorrelationGuid(ushort farmId, int machineId, bool markDebug = false)
		{
			byte[] array = Guid.NewGuid().ToByteArray();
			byte[] bytes = BitConverter.GetBytes(DateTime.UtcNow.Ticks / 10000L << 20);
			byte[] bytes2 = BitConverter.GetBytes(machineId << 12);
			byte[] bytes3 = BitConverter.GetBytes(farmId);
			for (int i = 0; i < 5; i++)
			{
				array[i] = bytes[7 - i];
			}
			array[5] = Convert.ToByte((int)(bytes[2] & 240));
			byte[] array2 = array;
			int num = 5;
			array2[num] += Convert.ToByte(bytes3[1] >> 4);
			array[6] = Convert.ToByte(((int)(bytes3[1] % 16) << 4) + (bytes3[0] >> 4));
			array[7] = Convert.ToByte((int)(bytes3[0] % 16) << 4);
			if (markDebug)
			{
				array[7] = array[7] | 15;
			}
			array[8] = bytes2[3];
			array[9] = bytes2[2];
			array[10] = (array[10] & 15) | bytes2[1];
			return new Guid(array);
		}

		// Token: 0x06014737 RID: 83767 RVA: 0x007EB564 File Offset: 0x007E9764
		public static bool IsDebugCorrelationId(Guid guid)
		{
			return (guid.ToByteArray()[7] & 15) == 15;
		}

		// Token: 0x0400D5CB RID: 54731
		private const long TicksPerMilliSecond = 10000L;

		// Token: 0x0400D5CC RID: 54732
		private long m_Ticks;

		// Token: 0x0400D5CD RID: 54733
		private int m_MachineId;

		// Token: 0x0400D5CE RID: 54734
		private bool m_IsGeneratedFromServer;

		// Token: 0x0400D5CF RID: 54735
		private Guid m_Guid;

		// Token: 0x0400D5D0 RID: 54736
		private ushort m_FarmId;
	}
}
