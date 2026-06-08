namespace Microsoft.Office.Server.Search.Administration;

internal class CrcComputation
{
	private uint[] g_rgdwRes32 = new uint[256];

	private uint[] g_rgdwRes40 = new uint[256];

	private uint[] g_rgdwRes48 = new uint[256];

	private uint[] g_rgdwRes56 = new uint[256];

	private uint g_dwPoly = 79764919u;

	private void InitResTable(uint[] pdwTable, uint dwDeg, uint cdw)
	{
		uint[] array = new uint[8];
		uint num = 1u;
		for (uint num2 = 0u; num2 < dwDeg; num2++)
		{
			if ((num & 0x80000000u) != 0)
			{
				num <<= 1;
				num ^= g_dwPoly;
			}
			else
			{
				num <<= 1;
			}
		}
		for (uint num3 = 0u; num3 < 8; num3++)
		{
			array[num3] = num;
			if ((num & 0x80000000u) != 0)
			{
				num <<= 1;
				num ^= g_dwPoly;
			}
			else
			{
				num <<= 1;
			}
		}
		for (uint num4 = 0u; num4 < cdw; num4++)
		{
			uint num5 = 0u;
			for (int i = 0; i < 8; i++)
			{
				if (((num4 >> i) & 1) != 0)
				{
					num5 ^= array[i];
				}
			}
			pdwTable[num4] = num5;
		}
	}

	internal uint Crc32(string rgwcData, int dwLen, uint dwCrc)
	{
		for (int num = dwLen - 2; num >= 0; num -= 2)
		{
			uint num2 = g_rgdwRes32[dwCrc & 0xFF] ^ g_rgdwRes40[(dwCrc >> 8) & 0xFF] ^ g_rgdwRes48[(dwCrc >> 16) & 0xFF] ^ g_rgdwRes56[dwCrc >> 24];
			uint num3 = rgwcData[num] + ((uint)rgwcData[num + 1] << 16);
			dwCrc = num3 ^ num2;
		}
		dwCrc ^= g_rgdwRes32[dwCrc & 0xFF] ^ g_rgdwRes40[(dwCrc >> 8) & 0xFF] ^ g_rgdwRes48[(dwCrc >> 16) & 0xFF] ^ g_rgdwRes56[dwCrc >> 24];
		return dwCrc;
	}

	internal void InitInternalTables()
	{
		InitResTable(g_rgdwRes32, 32u, 256u);
		InitResTable(g_rgdwRes40, 40u, 256u);
		InitResTable(g_rgdwRes48, 48u, 256u);
		InitResTable(g_rgdwRes56, 56u, 256u);
	}

	internal uint Crc32(string pbKey)
	{
		uint num = 0u;
		int length = pbKey.Length;
		if (length > 1)
		{
			num = Crc32(pbKey, length / 2 * 2, num);
		}
		if ((length & 1) != 0)
		{
			uint num2 = (uint)(pbKey[length - 1] & 0xFF);
			num = g_rgdwRes32[num >> 24] ^ (num << 8);
			num ^= num2;
			num2 = (uint)(pbKey[length - 1] & 0xFF00) >> 8;
			num = g_rgdwRes32[num >> 24] ^ (num << 8);
			num ^= num2;
		}
		return num ^ (g_rgdwRes32[num & 0xFF] ^ g_rgdwRes40[(num >> 8) & 0xFF] ^ g_rgdwRes48[(num >> 16) & 0xFF] ^ g_rgdwRes56[num >> 24]);
	}
}
