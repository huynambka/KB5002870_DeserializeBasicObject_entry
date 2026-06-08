using System;

namespace Microsoft.SharePoint.Utilities;

internal struct CorrelationId
{
	private const long TicksPerMilliSecond = 10000L;

	private long m_Ticks;

	private int m_MachineId;

	private bool m_IsGeneratedFromServer;

	private Guid m_Guid;

	private ushort m_FarmId;

	public DateTime Timestamp => new DateTime(m_Ticks, DateTimeKind.Utc).ToLocalTime();

	public int MachineId => m_MachineId;

	public ushort FarmId => m_FarmId;

	public bool IsGeneratedFromServer => m_IsGeneratedFromServer;

	public Guid Guid => m_Guid;

	public CorrelationId(Guid id)
	{
		m_Guid = id;
		byte[] array = id.ToByteArray();
		m_IsGeneratedFromServer = (array[7] & 0xF) == 0 || (array[7] & 0xF) == 15;
		if (m_IsGeneratedFromServer)
		{
			DateTime utcNow = DateTime.UtcNow;
			long num = (Convert.ToInt64(array[0]) << 36) + (Convert.ToInt64(array[1]) << 28) + (Convert.ToInt64(array[2]) << 20) + (Convert.ToInt64(array[3]) << 12) + (Convert.ToInt64(array[4]) << 4) + (Convert.ToInt64(array[5]) >> 4);
			long num2 = utcNow.Ticks / 10000;
			long num3 = num2 % 17592186044416L;
			long num4 = num2 - num3;
			if (num3 < num)
			{
				num4--;
			}
			m_Ticks = (num4 + num) * 10000;
			m_FarmId = Convert.ToUInt16(((array[5] & 0xF) << 12) + (array[6] << 4) + (array[7] >> 4));
			m_MachineId = (Convert.ToInt32(array[8]) << 12) + (Convert.ToInt32(array[9]) << 4) + (Convert.ToInt32(array[10]) >> 4);
		}
		else
		{
			m_Ticks = 0L;
			m_MachineId = 0;
			m_FarmId = 0;
		}
	}

	public static Guid NewCorrelationGuid(ushort farmId, int machineId, bool markDebug = false)
	{
		byte[] array = Guid.NewGuid().ToByteArray();
		byte[] bytes = BitConverter.GetBytes(DateTime.UtcNow.Ticks / 10000 << 20);
		byte[] bytes2 = BitConverter.GetBytes(machineId << 12);
		byte[] bytes3 = BitConverter.GetBytes(farmId);
		for (int i = 0; i < 5; i++)
		{
			array[i] = bytes[7 - i];
		}
		array[5] = Convert.ToByte(bytes[2] & 0xF0);
		array[5] += Convert.ToByte(bytes3[1] >> 4);
		array[6] = Convert.ToByte((bytes3[1] % 16 << 4) + (bytes3[0] >> 4));
		array[7] = Convert.ToByte(bytes3[0] % 16 << 4);
		if (markDebug)
		{
			array[7] = (byte)(array[7] | 0xF);
		}
		array[8] = bytes2[3];
		array[9] = bytes2[2];
		array[10] = (byte)((array[10] & 0xF) | bytes2[1]);
		return new Guid(array);
	}

	public static bool IsDebugCorrelationId(Guid guid)
	{
		return (guid.ToByteArray()[7] & 0xF) == 15;
	}
}
