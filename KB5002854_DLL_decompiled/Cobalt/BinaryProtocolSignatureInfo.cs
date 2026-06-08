using System;

namespace Cobalt;

public abstract class BinaryProtocolSignatureInfo
{
	public abstract ushort OldestVersionWeCanParse { get; }

	public abstract ushort VersionWeGenerate { get; }

	public static BinaryProtocolSignatureInfo Get(ProtocolVersion protocolVersion)
	{
		return protocolVersion switch
		{
			ProtocolVersion.FssHttpB => FssHttpBinaryProtocolSignatureInfo.Singleton, 
			ProtocolVersion.FssHttpC => FssHttpCBinaryProtocol.Singleton, 
			_ => throw new NotSupportedException(), 
		};
	}

	public abstract ulong GetSignature(ProtocolType protocolType);

	public void CheckVersionNumbers(uint protocolVersionNumber, uint protocolVersionNumberOldestCompatible)
	{
		if (protocolVersionNumberOldestCompatible > protocolVersionNumber)
		{
			throw new ErrorExceptionTag(19178384u, ErrorValue.RequestStreamSchemaError, "Version numbers are inconsistent");
		}
		if (OldestVersionWeCanParse > protocolVersionNumber)
		{
			throw new ErrorExceptionTag(19178385u, ErrorValue.IncompatibleProtocolVersion, "Request version not supported (too old)");
		}
		if (VersionWeGenerate < protocolVersionNumberOldestCompatible)
		{
			throw new ErrorExceptionTag(19178386u, ErrorValue.IncompatibleProtocolVersion, "Request version not supported (too new)");
		}
	}
}
