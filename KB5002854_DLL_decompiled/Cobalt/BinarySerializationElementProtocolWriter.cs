using System;
using System.IO;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BinarySerializationElementProtocolWriter : ProtocolWriter
{
	private readonly AtomBuilder _atomBuilder;

	private readonly CobaltBinaryWriter _writer;

	private BinarySerializationWriter _serializationWriter;

	private readonly Stream _inputStream;

	public Stream Stream
	{
		get
		{
			if (_serializationWriter != null)
			{
				throw new InvalidOperationException("SerializationWriter is active.");
			}
			if (_inputStream != null)
			{
				return _inputStream;
			}
			return _atomBuilder;
		}
	}

	public BinarySerializationElementProtocolWriter(ProtocolVersion protocolVersion, Stream inputStream = null)
	{
		if (inputStream != null)
		{
			_inputStream = inputStream;
			_writer = new CobaltBinaryWriter(_inputStream);
		}
		else
		{
			_atomBuilder = new AtomBuilder();
			_writer = new CobaltBinaryWriter(_atomBuilder);
		}
	}

	public SerializationWriter StartSerializationWriter()
	{
		if (_serializationWriter != null)
		{
			throw new InvalidOperationException("SerializationWriter is already active. Nesting error.");
		}
		_serializationWriter = new BinarySerializationWriter(_writer);
		return _serializationWriter;
	}

	public void FinishSerializationWriter()
	{
		if (_serializationWriter == null)
		{
			throw new InvalidOperationException("SerializationWriter is not active. Nesting error.");
		}
		_serializationWriter = null;
	}

	public override void Start(ProtocolType protocolType)
	{
		_writer.Write(FssHttpCBinaryProtocol.Singleton.VersionWeGenerate);
		_writer.Write(FssHttpCBinaryProtocol.Singleton.OldestVersionWeCanParse);
		_writer.Write(FssHttpCBinaryProtocol.Singleton.GetSignature(protocolType));
		_writer.Flush();
	}

	public override void Flush()
	{
	}

	public override void Finish()
	{
		if (_serializationWriter != null)
		{
			throw new InvalidOperationException("SerializationWriter is active. Nesting error.");
		}
	}

	public override Atom FinishAndGetAtom()
	{
		if (_atomBuilder == null)
		{
			throw new InvalidOperationException("Finish is only valid when used with the default constructor");
		}
		return _atomBuilder.FinishBuild();
	}
}
