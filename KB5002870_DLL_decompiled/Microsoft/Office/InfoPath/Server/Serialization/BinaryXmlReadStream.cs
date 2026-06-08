using System;
using System.IO;
using System.Text;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Serialization;

internal sealed class BinaryXmlReadStream : Stream, IDisposable
{
	private int _uncompressedLength;

	private int _lengthOfToken;

	private int _lengthOfTokenChars;

	private int _lengthOfLastPrefixChars;

	private int _lengthOfLastLocalNameChars;

	private long _virtualPosition;

	private long _positionInStream;

	private int _positionInToken;

	private EnhancedBinaryReader _reader;

	private Encoder _byteEncoder;

	private TokenizedNameTable _tokenTable;

	private byte[] _tokenBytes;

	private char[] _tokenChars;

	private char[] _lastPrefixChars;

	private char[] _lastLocalNameChars;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanTimeout => false;

	public override bool CanWrite => false;

	public override long Length => _uncompressedLength;

	public override long Position
	{
		get
		{
			return _virtualPosition;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override int ReadTimeout
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override int WriteTimeout
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	internal BinaryXmlReadStream(EnhancedBinaryReader reader, TokenizedNameTable tokenTable)
	{
		_reader = reader;
		SetEncoding((BinaryXmlEncoding)reader.ReadByte());
		_uncompressedLength = reader.ReadCompressedInt();
		_tokenTable = tokenTable;
		_tokenBytes = new byte[2048];
		_tokenChars = new char[1024];
		_lastPrefixChars = new char[512];
		_lastLocalNameChars = new char[512];
	}

	public override void Close()
	{
	}

	void IDisposable.Dispose()
	{
		Close();
	}

	public override void Flush()
	{
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		throw new NotSupportedException();
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		throw new NotSupportedException();
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		throw new NotSupportedException();
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
		throw new NotSupportedException();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = 0;
		for (int i = offset; i < offset + count; i++)
		{
			int num2 = ReadByte();
			if (num2 == -1)
			{
				break;
			}
			num++;
			buffer[i] = (byte)num2;
		}
		return num;
	}

	public override int ReadByte()
	{
		if (_virtualPosition >= _uncompressedLength)
		{
			if (_lengthOfToken != 0 && _positionInToken < _lengthOfToken)
			{
				ULS.ShipAssertTag(1831956598u, ULSCat.msoulscat_formservices_runtime, _lengthOfToken == 0 || _positionInToken == _lengthOfToken, "Serialization error: we hit the end of the stream while still in the middle of a token");
			}
			return -1;
		}
		_virtualPosition++;
		if (_positionInToken < _lengthOfToken)
		{
			return _tokenBytes[_positionInToken++];
		}
		_positionInStream++;
		if (_byteEncoder != null)
		{
			return AnalyzeByte(_reader.ReadByte());
		}
		return _reader.ReadByte();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	public override void WriteByte(byte value)
	{
		throw new NotSupportedException();
	}

	private int AnalyzeByte(int read)
	{
		_lengthOfToken = 0;
		_lengthOfTokenChars = 0;
		_positionInToken = 0;
		switch (read)
		{
		case 11:
			WriteXmlnsAtBeginningOfTokenChars();
			_tokenChars[_lengthOfTokenChars++] = '=';
			_tokenChars[_lengthOfTokenChars++] = '\'';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '\'';
			break;
		case 12:
			WriteXmlnsAtBeginningOfTokenChars();
			_tokenChars[_lengthOfTokenChars++] = '=';
			_tokenChars[_lengthOfTokenChars++] = '"';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '"';
			break;
		case 18:
			WriteXmlnsAtBeginningOfTokenChars();
			_tokenChars[_lengthOfTokenChars++] = ':';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '=';
			_tokenChars[_lengthOfTokenChars++] = '\'';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '\'';
			break;
		case 19:
			WriteXmlnsAtBeginningOfTokenChars();
			_tokenChars[_lengthOfTokenChars++] = ':';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '=';
			_tokenChars[_lengthOfTokenChars++] = '"';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '"';
			break;
		case 6:
			_tokenChars[_lengthOfTokenChars++] = '<';
			_tokenChars[_lengthOfTokenChars++] = '/';
			AppendCharsToTokenChars(_lastPrefixChars, _lengthOfLastPrefixChars);
			_tokenChars[_lengthOfTokenChars++] = ':';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '>';
			break;
		case 7:
			_tokenChars[_lengthOfTokenChars++] = '<';
			_tokenChars[_lengthOfTokenChars++] = '/';
			AppendCharsToTokenChars(_lastPrefixChars, _lengthOfLastPrefixChars);
			_tokenChars[_lengthOfTokenChars++] = ':';
			AppendCharsToTokenChars(_lastLocalNameChars, _lengthOfLastLocalNameChars);
			_tokenChars[_lengthOfTokenChars++] = '>';
			break;
		case 5:
			_tokenChars[_lengthOfTokenChars++] = '<';
			_tokenChars[_lengthOfTokenChars++] = '/';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '>';
			_lengthOfLastPrefixChars = 0;
			break;
		case 8:
			_tokenChars[_lengthOfTokenChars++] = '<';
			_tokenChars[_lengthOfTokenChars++] = '/';
			AppendCharsToTokenChars(_lastLocalNameChars, _lengthOfLastLocalNameChars);
			_tokenChars[_lengthOfTokenChars++] = '>';
			_lengthOfLastPrefixChars = 0;
			break;
		case 4:
			_tokenChars[_lengthOfTokenChars++] = '<';
			_tokenChars[_lengthOfTokenChars++] = '/';
			_lengthOfLastPrefixChars = AppendTokenToCharsAndCopyToBuffer(ReadCompressedIntAndUpdatePositionInStream(), _lastPrefixChars);
			_tokenChars[_lengthOfTokenChars++] = ':';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '>';
			break;
		case 17:
			_tokenChars[_lengthOfTokenChars++] = '<';
			_tokenChars[_lengthOfTokenChars++] = '?';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			break;
		case 3:
			_tokenChars[_lengthOfTokenChars++] = '<';
			AppendCharsToTokenChars(_lastPrefixChars, _lengthOfLastPrefixChars);
			_tokenChars[_lengthOfTokenChars++] = ':';
			_lengthOfLastLocalNameChars = AppendTokenToCharsAndCopyToBuffer(ReadCompressedIntAndUpdatePositionInStream(), _lastLocalNameChars);
			break;
		case 2:
			_tokenChars[_lengthOfTokenChars++] = '<';
			_lengthOfLastLocalNameChars = AppendTokenToCharsAndCopyToBuffer(ReadCompressedIntAndUpdatePositionInStream(), _lastLocalNameChars);
			_lengthOfLastPrefixChars = 0;
			break;
		case 1:
			_tokenChars[_lengthOfTokenChars++] = '<';
			_lengthOfLastPrefixChars = AppendTokenToCharsAndCopyToBuffer(ReadCompressedIntAndUpdatePositionInStream(), _lastPrefixChars);
			_tokenChars[_lengthOfTokenChars++] = ':';
			_lengthOfLastLocalNameChars = AppendTokenToCharsAndCopyToBuffer(ReadCompressedIntAndUpdatePositionInStream(), _lastLocalNameChars);
			break;
		case 14:
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '=';
			break;
		case 16:
			AppendCharsToTokenChars(_lastPrefixChars, _lengthOfLastPrefixChars);
			_tokenChars[_lengthOfTokenChars++] = ':';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '=';
			break;
		case 15:
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = ':';
			AppendTokenToTokenChars(ReadCompressedIntAndUpdatePositionInStream());
			_tokenChars[_lengthOfTokenChars++] = '=';
			break;
		default:
			return read;
		}
		_lengthOfToken = _byteEncoder.GetBytes(_tokenChars, 0, _lengthOfTokenChars, _tokenBytes, 0, flush: true);
		return _tokenBytes[_positionInToken++];
	}

	private void WriteXmlnsAtBeginningOfTokenChars()
	{
		_tokenChars[0] = 'x';
		_tokenChars[1] = 'm';
		_tokenChars[2] = 'l';
		_tokenChars[3] = 'n';
		_tokenChars[4] = 's';
		_lengthOfTokenChars = 5;
	}

	private void AppendTokenToTokenChars(int token)
	{
		string text = _tokenTable.Get(token);
		string text2 = text;
		foreach (char c in text2)
		{
			_tokenChars[_lengthOfTokenChars++] = c;
		}
	}

	private int AppendTokenToCharsAndCopyToBuffer(int token, char[] buffer)
	{
		int lengthOfTokenChars = _lengthOfTokenChars;
		AppendTokenToTokenChars(token);
		int num = _lengthOfTokenChars - lengthOfTokenChars;
		for (int i = 0; i < num; i++)
		{
			buffer[i] = _tokenChars[lengthOfTokenChars + i];
		}
		return num;
	}

	private void AppendCharsToTokenChars(char[] buffer, int length)
	{
		for (int i = 0; i < length; i++)
		{
			_tokenChars[_lengthOfTokenChars++] = buffer[i];
		}
	}

	private int ReadCompressedIntAndUpdatePositionInStream()
	{
		long position = _reader.BaseStream.Position;
		int result = _reader.ReadCompressedInt();
		_positionInStream += _reader.BaseStream.Position - position;
		return result;
	}

	private void SetEncoding(BinaryXmlEncoding encoding)
	{
		switch (encoding)
		{
		case BinaryXmlEncoding.ASCII:
			_byteEncoder = Encoding.ASCII.GetEncoder();
			break;
		case BinaryXmlEncoding.UTF8:
			_byteEncoder = Encoding.UTF8.GetEncoder();
			break;
		case BinaryXmlEncoding.UTF7:
			_byteEncoder = Encoding.UTF7.GetEncoder();
			break;
		case BinaryXmlEncoding.UTF32:
			_byteEncoder = Encoding.UTF32.GetEncoder();
			break;
		case BinaryXmlEncoding.UNICODE:
			_byteEncoder = Encoding.Unicode.GetEncoder();
			break;
		case BinaryXmlEncoding.None:
			_byteEncoder = null;
			break;
		default:
			throw new InvalidDataException();
		}
	}
}
