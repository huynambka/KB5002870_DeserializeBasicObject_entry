using System;
using System.IO;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public abstract class ProtocolWriter
{
	public static readonly Guid AlwaysUseMultiPartMimeKillSwitchId = new Guid("97AF02EF-8160-4D6D-B935-F5E3695B1CA1");

	public abstract void Start(ProtocolType protocolType);

	public abstract void Flush();

	public abstract void Finish();

	public abstract Atom FinishAndGetAtom();

	public static ProtocolWriter Create(ProtocolVersion protocolVersion, ProtocolReader.DataFormat dataFormat, Stream outputStream = null)
	{
		return dataFormat switch
		{
			ProtocolReader.DataFormat.Unknown => throw new ArgumentException("Can't create ProtocolWriter with unknown data format"), 
			ProtocolReader.DataFormat.Binary => new BinaryProtocolWriter(protocolVersion, outputStream), 
			_ => new XmlProtocolWriter(dataFormat, outputStream), 
		};
	}

	public static ProtocolWriter Create(ProtocolReader readerUsed, RequestBatch requestBatch, Stream outputStream = null)
	{
		if (readerUsed is BinaryProtocolReader)
		{
			return new BinaryProtocolWriter(readerUsed.ProtocolVersion);
		}
		if (readerUsed is XmlProtocolReader xmlProtocolReader)
		{
			if (KillSwitch.IsActive(AlwaysUseMultiPartMimeKillSwitchId, "12/27/2017", "SNAP_Cobalt_DisableAlwaysUseMultiPartMime"))
			{
				return XmlProtocolWriterBase.CreateWriter(xmlProtocolReader.TheDataFormat, requestBatch, outputStream);
			}
			return XmlProtocolWriterBase.CreateWriter(ProtocolReader.DataFormat.MultiPartMime, requestBatch, outputStream, includeSoapEnvelope: true, null, writeProtocolPreamble: true);
		}
		throw new MissingCodeException();
	}
}
