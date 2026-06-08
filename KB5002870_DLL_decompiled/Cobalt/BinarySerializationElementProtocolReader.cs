using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BinarySerializationElementProtocolReader : SerializationElementProtocolReader
{
	private readonly CobaltStream _data;

	private readonly CobaltBinaryReader _reader;

	private readonly BinarySerializationReader _serializationReader;

	private readonly QuotaLimits _quotaLimits;

	private readonly ProtocolType _protocolType;

	private readonly ProtocolVersion _protocolVersion;

	public override ProtocolType ProtocolType => _protocolType;

	public override ProtocolVersion ProtocolVersion => _protocolVersion;

	public override QuotaLimits QuotaLimits => _quotaLimits;

	public override SerializationReader SerializationReader => _serializationReader;

	public static BinarySerializationElementProtocolReader CreateInstance(CobaltStream data, QuotaLimits quotaLimits = null, bool nullIfSchemaError = false)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(data);
		ushort protocolVersionNumber = cobaltBinaryReader.ReadUInt16();
		ushort protocolVersionNumberOldestCompatible = cobaltBinaryReader.ReadUInt16();
		ProtocolType protocolType;
		ProtocolVersion protocolVersion;
		switch (cobaltBinaryReader.ReadUInt64())
		{
		case 4400178uL:
			protocolType = ProtocolType.Input;
			protocolVersion = ProtocolVersion.FssHttpC;
			break;
		case 4395554uL:
			protocolType = ProtocolType.Output;
			protocolVersion = ProtocolVersion.FssHttpC;
			break;
		default:
			if (nullIfSchemaError)
			{
				return null;
			}
			throw new ErrorExceptionTag(36766367u, ErrorValue.RequestStreamSchemaError, "Not a Cobalt request/response");
		}
		FssHttpCBinaryProtocol.Singleton.CheckVersionNumbers(protocolVersionNumber, protocolVersionNumberOldestCompatible);
		return new BinarySerializationElementProtocolReader(data, cobaltBinaryReader, quotaLimits, protocolType, protocolVersion);
	}

	private BinarySerializationElementProtocolReader(CobaltStream data, CobaltBinaryReader reader, QuotaLimits quotaLimits, ProtocolType protocolType, ProtocolVersion protocolVersion)
	{
		_data = data;
		_reader = reader;
		_serializationReader = new BinarySerializationReader(_reader);
		_quotaLimits = quotaLimits;
		_protocolType = protocolType;
		_protocolVersion = protocolVersion;
	}
}
