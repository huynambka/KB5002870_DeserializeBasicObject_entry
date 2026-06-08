using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class NetTypeMapper
{
	private static readonly Hashtable netTypes;

	private NetTypeMapper()
	{
	}

	static NetTypeMapper()
	{
		netTypes = new Hashtable();
		IncludeStandardTypes();
	}

	private static void IncludeStandardTypes()
	{
		netTypes.Add("string", typeof(string));
		netTypes.Add("boolean", typeof(bool));
		netTypes.Add("decimal", typeof(decimal));
		netTypes.Add("float", typeof(float));
		netTypes.Add("double", typeof(double));
		netTypes.Add("byte", typeof(sbyte));
		netTypes.Add("unsignedByte", typeof(byte));
		netTypes.Add("short", typeof(short));
		netTypes.Add("unsignedShort", typeof(ushort));
		netTypes.Add("int", typeof(int));
		netTypes.Add("unsignedInt", typeof(uint));
		netTypes.Add("long", typeof(long));
		netTypes.Add("unsignedLong", typeof(ulong));
		netTypes.Add("dateTime", typeof(DateTime));
		netTypes.Add("uuid", typeof(Guid));
		netTypes.Add("base64Binary", typeof(byte[]));
	}

	public static Type GetNetType(string xmlType)
	{
		return (Type)netTypes[xmlType];
	}

	public static Type GetNetTypeWithPrefix(string xmlTypeWithPrefix)
	{
		int num = xmlTypeWithPrefix.IndexOf(':');
		string xmlType = ((num == -1) ? xmlTypeWithPrefix : xmlTypeWithPrefix.Substring(num + 1));
		return GetNetType(xmlType);
	}
}
