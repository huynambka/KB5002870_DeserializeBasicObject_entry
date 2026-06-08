using Cobalt.Base.IO;

namespace Cobalt;

public abstract class ProtocolReader
{
	public enum DataFormat
	{
		Xml,
		MultiPartMime,
		Binary,
		Unknown
	}

	public abstract ProtocolType ProtocolType { get; }

	public abstract ProtocolVersion ProtocolVersion { get; }

	public abstract QuotaLimits QuotaLimits { get; }

	public static ProtocolReader Create(CobaltStream data, QuotaLimits quotaLimits = null, bool nullIfSchemaError = false)
	{
		using StreamPin streamPin = new StreamPin(data);
		XmlProtocolReader.IsXmlOrMime(data, out var isXmlOrMime, out var isXml);
		ProtocolReader protocolReader;
		if (isXmlOrMime)
		{
			protocolReader = XmlProtocolReader.CreateInstance(data, (!isXml) ? DataFormat.MultiPartMime : DataFormat.Xml, quotaLimits, nullIfSchemaError: true);
			if (protocolReader != null)
			{
				return protocolReader;
			}
			streamPin.SeekBackToPin();
		}
		protocolReader = BinaryProtocolReader.CreateInstance(data, quotaLimits, nullIfSchemaError: true);
		if (protocolReader != null)
		{
			return protocolReader;
		}
		streamPin.SeekBackToPin();
		protocolReader = BinarySerializationElementProtocolReader.CreateInstance(data, quotaLimits, nullIfSchemaError: true);
		if (protocolReader != null)
		{
			return protocolReader;
		}
		streamPin.SeekBackToPin();
		if (nullIfSchemaError)
		{
			return null;
		}
		throw new ErrorExceptionTag(19178380u, ErrorValue.RequestStreamSchemaError, "Not a Cobalt request/response");
	}

	public void EnsureProtocolType(ProtocolType protocolType)
	{
		if (protocolType != ProtocolType)
		{
			throw new ErrorExceptionTag(19178381u, ErrorValue.RequestStreamSchemaError, (protocolType == ProtocolType.Input) ? "Not a Cobalt request" : "Not a Cobalt response");
		}
	}
}
