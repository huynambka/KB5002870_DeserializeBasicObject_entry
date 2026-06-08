using System;
using Cobalt.SerializationElements.VersionToken;

namespace Cobalt;

public static class VersionTokenTypeFactory
{
	public static VersionToken CreateInstance(VersionTokenType value, RootElement arg0)
	{
		return value switch
		{
			VersionTokenType.BsnVersionToken => new BsnVersionToken(arg0), 
			VersionTokenType.MajorMinorVersionToken => new MajorMinorVersionToken(arg0), 
			VersionTokenType.OpaqueVersionToken => new OpaqueVersionToken(arg0), 
			_ => throw new ArgumentException(), 
		};
	}

	public static VersionTokenType GetTypeId(Type type)
	{
		if (type == typeof(BsnVersionToken))
		{
			return VersionTokenType.BsnVersionToken;
		}
		if (type == typeof(MajorMinorVersionToken))
		{
			return VersionTokenType.MajorMinorVersionToken;
		}
		if (type == typeof(OpaqueVersionToken))
		{
			return VersionTokenType.OpaqueVersionToken;
		}
		throw new ArgumentException();
	}

	public static VersionTokenType GetTypeId(VersionToken obj)
	{
		if (obj is BsnVersionToken)
		{
			return VersionTokenType.BsnVersionToken;
		}
		if (obj is MajorMinorVersionToken)
		{
			return VersionTokenType.MajorMinorVersionToken;
		}
		if (obj is OpaqueVersionToken)
		{
			return VersionTokenType.OpaqueVersionToken;
		}
		throw new ArgumentException();
	}

	public static Type EnumToType(VersionTokenType value)
	{
		return value switch
		{
			VersionTokenType.BsnVersionToken => typeof(BsnVersionToken), 
			VersionTokenType.MajorMinorVersionToken => typeof(MajorMinorVersionToken), 
			VersionTokenType.OpaqueVersionToken => typeof(OpaqueVersionToken), 
			_ => throw new ArgumentException(), 
		};
	}
}
