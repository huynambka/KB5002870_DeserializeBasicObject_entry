using System;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

[Serializable]
internal sealed class RemoteConversionResult : IBinarySerializable
{
	private byte[] _convertedStream;

	private ConversionContext _context;

	internal byte[] ConvertedStream => _convertedStream;

	internal ConversionContext Context => _context;

	internal bool HasConvertedStream
	{
		get
		{
			if (_convertedStream != null)
			{
				return _convertedStream.Length > 0;
			}
			return false;
		}
	}

	internal RemoteConversionResult(byte[] convertedStream, ConversionContext context)
	{
		if (convertedStream == null)
		{
			_convertedStream = new byte[0];
		}
		else
		{
			_convertedStream = convertedStream;
		}
		_context = context;
	}

	internal RemoteConversionResult(EnhancedBinaryReader reader)
	{
		_convertedStream = reader.ReadByteArray();
		_context = new NonAdminConversionContext();
		_context.Deserialize(reader);
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteArray(_convertedStream, _convertedStream.Length);
		writer.Write(_context);
	}
}
