using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;

namespace Cobalt.PerformanceTracing;

public static class PerformanceTraceSerializationUtils
{
	private static readonly uint[] weights = new uint[4] { 1u, 2u, 8u, 128u };

	private static byte EncodeDuration(uint ms)
	{
		checked
		{
			for (uint num = 0u; num < weights.Length; num++)
			{
				if (ms < weights[num] << 6)
				{
					return (byte)((num << 6) | unchecked(ms / weights[num]));
				}
				ms -= weights[num] << 6;
			}
			return byte.MaxValue;
		}
	}

	private static uint DecodeDuration(byte b)
	{
		int num = b >> 6;
		checked
		{
			uint num2 = weights[num] * (byte)(b & 0x3F);
			for (int num3 = num - 1; num3 >= 0; num3--)
			{
				num2 += weights[num3] << 6;
			}
			return num2;
		}
	}

	private static byte EncodeComponentIdv0(ComponentId id)
	{
		checked
		{
			if (id >= ComponentId.Nil && (int)id <= 127)
			{
				return (byte)id;
			}
			if (id >= ComponentId.SharePointIdsStart && id <= (ComponentId)10127u)
			{
				return (byte)(ComponentId.GuidTable | (id - 10000));
			}
			return 1;
		}
	}

	private static ComponentId DecodeComponentIdv0(byte b)
	{
		if ((b & 0x80) != 0)
		{
			return (ComponentId)checked((uint)(10000 + (b & 0x7F)));
		}
		return (ComponentId)b;
	}

	private static byte EncodeComponentIdv1(ComponentId id)
	{
		checked
		{
			if (id >= ComponentId.Nil && (int)id <= 15)
			{
				return (byte)id;
			}
			if (id >= ComponentId.CobaltStart && id <= (ComponentId)211u)
			{
				return (byte)(16 + id - 100);
			}
			if (id >= ComponentId.SharePointIdsStart && id <= (ComponentId)10127u)
			{
				return (byte)(128 + id - 10000);
			}
			return 1;
		}
	}

	private static ComponentId DecodeComponentIdv1(byte b)
	{
		if (b >= 128)
		{
			return (ComponentId)checked((uint)(10000 + (b - 128)));
		}
		if (b >= 16)
		{
			return (ComponentId)checked((uint)(100 + (b - 16)));
		}
		return (ComponentId)b;
	}

	public static byte[] ComponentTotalDurationsToBytes(PerformanceTrace perfTrace, uint minDuration, uint maxComponents)
	{
		if (perfTrace == null)
		{
			return null;
		}
		checked
		{
			try
			{
				List<Tuple<ComponentId, uint>> list = new List<Tuple<ComponentId, uint>>();
				foreach (Tuple<ComponentId, ResourceConsumptionMetrics> totalResourceUsageForComponent in perfTrace.GetTotalResourceUsageForComponents())
				{
					ComponentId item = totalResourceUsageForComponent.Item1;
					uint num = (uint)totalResourceUsageForComponent.Item2.WallClockTimeInMsec();
					if (totalResourceUsageForComponent.Item1 != ComponentId.Nil && num >= minDuration)
					{
						list.Add(new Tuple<ComponentId, uint>(item, num));
					}
				}
				List<byte> list2 = new List<byte>();
				list2.Add(1);
				foreach (Tuple<ComponentId, uint> item2 in list.OrderByDescending((Tuple<ComponentId, uint> x) => x.Item2).Take((int)maxComponents))
				{
					list2.Add(EncodeComponentIdv1(item2.Item1));
					list2.Add(EncodeDuration(item2.Item2));
				}
				int num2 = 0;
				foreach (byte item3 in list2)
				{
					num2 ^= item3;
				}
				list2.Add((byte)(num2 & 0xFF));
				return list2.ToArray();
			}
			catch (Exception ex)
			{
				Log.WriteTag(23647511u, ComponentId.PerformanceTracing, Log.Level.Error, "Error converting performance trace to bytes: {0}", ex);
				return null;
			}
		}
	}

	public static IEnumerable<Tuple<ComponentId, uint>> ComponentTotalDurationsFromBytes(byte[] bytes)
	{
		if (bytes.Length < 2)
		{
			throw new FormatException("Invalid foramt. Input is too short.");
		}
		if (bytes[0] > 1)
		{
			throw new FormatException("Invalid foramt. Version is incorrect.");
		}
		int checksum = 0;
		foreach (byte b in bytes)
		{
			checksum ^= b;
		}
		if (checksum != 0)
		{
			throw new FormatException("Invalid foramt. Checksum test failed.");
		}
		byte version = bytes[0];
		checked
		{
			for (int j = 1; j < bytes.Length - 1; j += 2)
			{
				if (version == 0)
				{
					yield return new Tuple<ComponentId, uint>(DecodeComponentIdv0(bytes[j]), DecodeDuration(bytes[j + 1]));
				}
				else
				{
					yield return new Tuple<ComponentId, uint>(DecodeComponentIdv1(bytes[j]), DecodeDuration(bytes[j + 1]));
				}
			}
		}
	}
}
