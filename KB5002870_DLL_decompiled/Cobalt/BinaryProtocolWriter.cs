using System;
using System.IO;
using Cobalt.Base.IO;

namespace Cobalt;

public class BinaryProtocolWriter : ProtocolWriter
{
	private readonly AtomBuilder _atomBuilder;

	private readonly CobaltBinaryWriter _writer;

	private readonly Stream _inputStream;

	private readonly BinaryProtocolSignatureInfo _binaryProtocolSignatureInfo;

	public Stream Stream
	{
		get
		{
			if (_inputStream != null)
			{
				return _inputStream;
			}
			return _atomBuilder;
		}
	}

	public CobaltBinaryWriter Writer => _writer;

	public BinaryProtocolWriter(ProtocolVersion protocolVersion, Stream inputStream = null)
	{
		if (inputStream != null)
		{
			_inputStream = inputStream;
		}
		else
		{
			_atomBuilder = new AtomBuilder();
			_writer = new CobaltBinaryWriter(_atomBuilder);
		}
		_binaryProtocolSignatureInfo = BinaryProtocolSignatureInfo.Get(protocolVersion);
	}

	public override void Start(ProtocolType protocolType)
	{
		CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(Stream);
		cobaltBinaryWriter.Write(_binaryProtocolSignatureInfo.VersionWeGenerate);
		cobaltBinaryWriter.Write(_binaryProtocolSignatureInfo.OldestVersionWeCanParse);
		cobaltBinaryWriter.Write(_binaryProtocolSignatureInfo.GetSignature(protocolType));
		cobaltBinaryWriter.Flush();
	}

	public override void Flush()
	{
	}

	public override void Finish()
	{
	}

	public override Atom FinishAndGetAtom()
	{
		if (_atomBuilder == null)
		{
			throw new InvalidOperationException("Finish is only valid when used with the default constructor");
		}
		return _atomBuilder.FinishBuild();
	}

	public void AppendAtom(Atom atom)
	{
		if (_inputStream != null)
		{
			atom.CopyTo(_inputStream);
		}
		else
		{
			_atomBuilder.AppendAtom(atom);
		}
	}
}
