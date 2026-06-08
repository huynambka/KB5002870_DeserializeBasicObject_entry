using Cobalt.Base.IO;
using Cobalt.StreamObjects;

namespace Cobalt;

public class BinaryProtocolReader : ProtocolReader
{
	private readonly CobaltStream _data;

	private readonly CobaltBinaryReader _reader;

	private readonly QuotaLimits _quotaLimits;

	private readonly ProtocolType _protocolType;

	private readonly ProtocolVersion _protocolVersion;

	public StreamObjectParser StreamObjectParser { get; private set; }

	public override ProtocolType ProtocolType => _protocolType;

	public override ProtocolVersion ProtocolVersion => _protocolVersion;

	public override QuotaLimits QuotaLimits => _quotaLimits;

	public static BinaryProtocolReader CreateInstance(CobaltStream data, QuotaLimits quotaLimits = null, bool nullIfSchemaError = false)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(data);
		ushort protocolVersionNumber = cobaltBinaryReader.ReadUInt16();
		ushort protocolVersionNumberOldestCompatible = cobaltBinaryReader.ReadUInt16();
		ProtocolVersion protocolVersion;
		ProtocolType protocolType;
		switch (cobaltBinaryReader.ReadUInt64())
		{
		case 11170778902352744348uL:
			protocolVersion = ProtocolVersion.FssHttpB;
			protocolType = ProtocolType.Input;
			break;
		case 11170778902352744349uL:
			protocolType = ProtocolType.Output;
			protocolVersion = ProtocolVersion.FssHttpB;
			break;
		default:
			if (nullIfSchemaError)
			{
				return null;
			}
			throw new ErrorExceptionTag(19178379u, ErrorValue.RequestStreamSchemaError, "Not a Cobalt request/response");
		}
		FssHttpBinaryProtocolSignatureInfo.Singleton.CheckVersionNumbers(protocolVersionNumber, protocolVersionNumberOldestCompatible);
		return new BinaryProtocolReader(data, cobaltBinaryReader, quotaLimits, protocolType, protocolVersion);
	}

	private BinaryProtocolReader(CobaltStream data, CobaltBinaryReader reader, QuotaLimits quotaLimits, ProtocolType protocolType, ProtocolVersion protocolVersion)
	{
		_data = data;
		_reader = reader;
		_quotaLimits = quotaLimits;
		_protocolType = protocolType;
		_protocolVersion = protocolVersion;
		StreamObjectParser = new StreamObjectParser(reader, (_protocolType == ProtocolType.Input) ? 64u : 98u);
	}
}
