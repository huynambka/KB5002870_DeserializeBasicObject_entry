using System;
using Cobalt.Base;
using Cobalt.BitTwiddle;

namespace Cobalt;

public struct DisambiguatedTime
{
	public readonly DateTime DateTime;

	public readonly uint Disambiguator;

	public BinaryId ToBinaryId
	{
		get
		{
			byte[] bytes = new byte[12];
			UIntEncoding.GetBigEndianBytes(bytes, 0, DateTime.Ticks);
			UIntEncoding.GetBigEndianBytes(bytes, 8, Disambiguator);
			return new BinaryId(bytes);
		}
	}

	public DisambiguatedTime(DateTime dateTime, uint disambiguator = 0u)
	{
		DateTime = dateTime;
		Disambiguator = disambiguator;
	}

	public DisambiguatedTime(BinaryId binaryId)
	{
		if (binaryId.Length == 12)
		{
			byte[] bytes = binaryId.ToByteArray();
			DateTime = new DateTime(UIntEncoding.GetInt64FromBigEndianBytes(bytes, 0));
			Disambiguator = UIntEncoding.GetUInt32FromBigEndianBytes(bytes, 8);
			return;
		}
		throw new ArgumentException("Not an ExpirationTime");
	}
}
