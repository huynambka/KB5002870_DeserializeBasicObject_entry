using System;
using System.IO;
using System.Text;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Serialization;

internal sealed class BinaryXmlWriteStream : Stream, IDisposable
{
	private class AllocationBlock
	{
		private AllocationBlock _nextBlock;

		private AllocationBlock _prevBlock;

		private byte[] _buffer;

		private int _bytesAllocated;

		internal AllocationBlock NextBlock => _nextBlock;

		internal AllocationBlock PreviousBlock => _prevBlock;

		internal byte[] Buffer => _buffer;

		internal int BytesAllocated => _bytesAllocated;

		internal AllocationBlock(AllocationBlock prev)
		{
			if (prev != null)
			{
				prev._nextBlock = this;
				_prevBlock = prev;
			}
			_buffer = new byte[1024];
		}

		internal bool WriteByte(byte value)
		{
			if (_bytesAllocated >= 1024)
			{
				return false;
			}
			_buffer[_bytesAllocated++] = value;
			return true;
		}

		internal int RemoveBytes(int count)
		{
			int num = ((count <= _bytesAllocated) ? count : _bytesAllocated);
			_bytesAllocated -= num;
			return num;
		}
	}

	private class WritingTokensHelper : IDisposable
	{
		private BinaryXmlWriteStream _writer;

		private bool _keepLastChar;

		internal WritingTokensHelper(BinaryXmlWriteStream writer, bool keepLastChar)
		{
			_writer = writer;
			_keepLastChar = keepLastChar;
			if (keepLastChar)
			{
				_writer.RememberBytesForLastChar();
			}
			_writer.WritingTokens = true;
		}

		public void Dispose()
		{
			if (_keepLastChar)
			{
				_writer.CommitBytesForLastChar();
			}
			_writer.WritingTokens = false;
		}
	}

	private enum ParseState
	{
		NothingInteresting,
		BeginTag,
		ElementStartTag,
		ElementStartTagQName,
		ElementEndTagQName,
		ElementEndTag,
		NamespaceDeclaration,
		NonTokenizedPrefixAttributeDeclaration,
		NamespaceValue,
		AttributeValue,
		ProcessingInstructionName
	}

	private const int AllocationSize = 1024;

	internal const int MaxTokenizedStringSize = 512;

	private int _length;

	private int _position;

	private int _uncompressedLength;

	private AllocationBlock _firstAllocatedBlock;

	private AllocationBlock _currentAllocatedBlock;

	private int _numCharacters;

	private int _bytesTrackedForCurrentToken;

	private int _numBytesForLastChar;

	private Decoder _byteDecoder;

	private char[] _characters;

	private ParseState _parseState;

	private int _prefixToken;

	private int _lastElementPrefixToken;

	private int _lastStartElementToken;

	private TokenizedNameTable _tokenTable;

	private EnhancedBinaryWriter _binaryWriter;

	private bool _writingTokens;

	private char _attributeOpenQuote;

	private byte[] _bytesForLastChar;

	private bool _compressStream;

	private bool _tooLongForTokenization;

	internal Decoder Decoder
	{
		get
		{
			return _byteDecoder;
		}
		set
		{
			_byteDecoder = value;
			_compressStream = GetEncodingByte(out var encoding);
			if (encoding != BinaryXmlEncoding.UTF8)
			{
				throw new NotSupportedException();
			}
		}
	}

	internal bool WritingTokens
	{
		get
		{
			return _writingTokens;
		}
		set
		{
			_writingTokens = value;
		}
	}

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanTimeout => false;

	public override bool CanWrite => true;

	public override long Length => _length;

	public override long Position
	{
		get
		{
			return _position;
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

	internal BinaryXmlWriteStream(TokenizedNameTable tokenTable)
	{
		_firstAllocatedBlock = new AllocationBlock(null);
		_currentAllocatedBlock = _firstAllocatedBlock;
		_characters = new char[512];
		_bytesForLastChar = new byte[8];
		_prefixToken = -1;
		_lastElementPrefixToken = -1;
		_lastStartElementToken = -1;
		_tokenTable = tokenTable;
		_binaryWriter = new EnhancedBinaryWriter(this);
	}

	internal void RememberBytesForLastChar()
	{
		for (int i = 0; i < _numBytesForLastChar; i++)
		{
			if (_currentAllocatedBlock.BytesAllocated == 0)
			{
				_currentAllocatedBlock = _currentAllocatedBlock.PreviousBlock;
			}
			_bytesForLastChar[_numBytesForLastChar - 1 - i] = _currentAllocatedBlock.Buffer[_currentAllocatedBlock.BytesAllocated - 1];
			_currentAllocatedBlock.RemoveBytes(1);
			_bytesTrackedForCurrentToken--;
			_length--;
			_position--;
		}
	}

	internal void CommitBytesForLastChar()
	{
		for (int i = 0; i < _numBytesForLastChar; i++)
		{
			WriteByte(_bytesForLastChar[i]);
		}
	}

	internal void SerializeToBinaryWriter(EnhancedBinaryWriter writer)
	{
		AllocationBlock allocationBlock = _firstAllocatedBlock;
		if (!GetEncodingByte(out var encoding))
		{
			throw new InvalidDataException();
		}
		writer.Write((byte)encoding);
		writer.WriteCompressedInt(_uncompressedLength);
		while (allocationBlock != null)
		{
			for (int i = 0; i < allocationBlock.BytesAllocated; i++)
			{
				writer.Write(allocationBlock.Buffer[i]);
			}
			allocationBlock = allocationBlock.NextBlock;
		}
	}

	public override void Close()
	{
	}

	void IDisposable.Dispose()
	{
		Close();
		if (_binaryWriter != null)
		{
			((IDisposable)_binaryWriter).Dispose();
		}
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
		throw new NotSupportedException();
	}

	public override int ReadByte()
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		for (int i = offset; i < offset + count; i++)
		{
			WriteByte(buffer[i]);
		}
	}

	public override void WriteByte(byte value)
	{
		if (!_currentAllocatedBlock.WriteByte(value))
		{
			AllocateBlock();
			if (!_currentAllocatedBlock.WriteByte(value))
			{
				throw new InvalidOperationException();
			}
		}
		_length++;
		_position++;
		if (_writingTokens)
		{
			return;
		}
		_bytesTrackedForCurrentToken++;
		_uncompressedLength++;
		_bytesForLastChar[_numBytesForLastChar] = value;
		_numBytesForLastChar++;
		if (_compressStream)
		{
			if (_numCharacters == 512)
			{
				FlushTrackedBytes(_parseState);
				_tooLongForTokenization = true;
			}
			int chars = _byteDecoder.GetChars(_bytesForLastChar, 0, _numBytesForLastChar, _characters, _numCharacters, flush: true);
			if (chars > 0)
			{
				AnalyzeNewCharacter();
			}
		}
	}

	private void AnalyzeNewCharacter()
	{
		_numCharacters++;
		switch (_parseState)
		{
		case ParseState.NothingInteresting:
			if (_characters[0] == '<')
			{
				_parseState = ParseState.BeginTag;
				_prefixToken = -1;
			}
			else
			{
				FlushTrackedBytes(ParseState.NothingInteresting);
			}
			_numCharacters = 0;
			break;
		case ParseState.BeginTag:
			ParseBeginTag();
			break;
		case ParseState.ElementStartTagQName:
		case ParseState.ElementEndTagQName:
			ParsePotentialQName();
			break;
		case ParseState.ElementEndTag:
			if (_characters[0] == '>')
			{
				RemoveTrackedBytesFromBuffer();
				FlushTrackedBytes(ParseState.NothingInteresting);
			}
			else
			{
				_uncompressedLength--;
				RemoveTrackedBytesFromBuffer();
				FlushTrackedBytes(ParseState.ElementEndTag);
			}
			break;
		case ParseState.ElementStartTag:
		case ParseState.NamespaceDeclaration:
		case ParseState.NonTokenizedPrefixAttributeDeclaration:
			ParseForAttributeOrNamespace();
			break;
		case ParseState.NamespaceValue:
		case ParseState.AttributeValue:
			ParseAttributeOrNamespaceValue();
			break;
		case ParseState.ProcessingInstructionName:
			ParseProcessingInstructionName();
			break;
		}
		_numBytesForLastChar = 0;
	}

	private void ParseForAttributeOrNamespace()
	{
		switch (_characters[_numCharacters - 1])
		{
		case '=':
			if (_parseState == ParseState.NamespaceDeclaration)
			{
				_prefixToken = GetTokenForCharacters();
				if (_prefixToken == -1)
				{
					_parseState = ParseState.ElementStartTag;
				}
			}
			else if (IsNamespaceDeclaration())
			{
				_numCharacters = 0;
				_prefixToken = -1;
				_parseState = ParseState.NamespaceDeclaration;
			}
			else
			{
				if (_parseState == ParseState.NonTokenizedPrefixAttributeDeclaration)
				{
					break;
				}
				int tokenForCharacters = GetTokenForCharacters();
				if (tokenForCharacters != -1)
				{
					using (new WritingTokensHelper(this, keepLastChar: false))
					{
						RemoveTrackedBytesFromBuffer();
						if (_prefixToken != -1)
						{
							if (_prefixToken == _lastElementPrefixToken)
							{
								WriteByte(16);
							}
							else
							{
								WriteByte(15);
								_binaryWriter.WriteCompressedInt(_prefixToken);
							}
						}
						else
						{
							WriteByte(14);
						}
						_binaryWriter.WriteCompressedInt(tokenForCharacters);
					}
				}
				else
				{
					FlushTrackedBytes(_parseState);
				}
				_prefixToken = -1;
			}
			break;
		case ':':
			if (IsNamespaceDeclaration())
			{
				_numCharacters = 0;
				_parseState = ParseState.NamespaceDeclaration;
				_prefixToken = -1;
				break;
			}
			_prefixToken = GetTokenForCharacters();
			if (_prefixToken == -1)
			{
				FlushTrackedBytes(ParseState.NonTokenizedPrefixAttributeDeclaration);
			}
			_numCharacters = 0;
			break;
		case '"':
		case '\'':
			_attributeOpenQuote = _characters[_numCharacters - 1];
			_numCharacters = 0;
			_parseState = ((_parseState == ParseState.NamespaceDeclaration) ? ParseState.NamespaceValue : ParseState.AttributeValue);
			break;
		case ' ':
			FlushTrackedBytes(ParseState.ElementStartTag);
			break;
		case '/':
		case '>':
		case '?':
			FlushTrackedBytes(ParseState.NothingInteresting);
			break;
		}
	}

	private void ParseAttributeOrNamespaceValue()
	{
		char c = _characters[_numCharacters - 1];
		if (c == '"' || c == '\'')
		{
			if (_characters[_numCharacters - 1] != _attributeOpenQuote)
			{
				return;
			}
			if (_parseState == ParseState.NamespaceValue)
			{
				int tokenForCharacters = GetTokenForCharacters();
				if (tokenForCharacters != -1)
				{
					using (new WritingTokensHelper(this, _parseState == ParseState.AttributeValue))
					{
						RemoveTrackedBytesFromBuffer();
						if (_prefixToken != -1)
						{
							WriteByte((byte)((_attributeOpenQuote == '\'') ? 18 : 19));
							_binaryWriter.WriteCompressedInt(_prefixToken);
						}
						else
						{
							WriteByte((byte)((_attributeOpenQuote == '\'') ? 11 : 12));
						}
						_binaryWriter.WriteCompressedInt(tokenForCharacters);
					}
				}
			}
			_prefixToken = -1;
			FlushTrackedBytes(ParseState.ElementStartTag);
		}
		else if (_parseState == ParseState.AttributeValue)
		{
			FlushTrackedBytes(ParseState.AttributeValue);
		}
	}

	private bool IsNamespaceDeclaration()
	{
		if (_numCharacters == 6 && _characters[0] == 'x' && _characters[1] == 'm' && _characters[2] == 'l' && _characters[3] == 'n')
		{
			return _characters[4] == 's';
		}
		return false;
	}

	private void ParseBeginTag()
	{
		switch (_characters[0])
		{
		case '?':
			_parseState = ParseState.ProcessingInstructionName;
			_numCharacters = 0;
			break;
		case '/':
			_numCharacters = 0;
			_parseState = ParseState.ElementEndTagQName;
			break;
		default:
			_parseState = ParseState.ElementStartTagQName;
			ParsePotentialQName();
			break;
		}
	}

	private void ParsePotentialQName()
	{
		switch (_characters[_numCharacters - 1])
		{
		case ':':
			_prefixToken = GetTokenForCharacters();
			if (_prefixToken == -1)
			{
				FlushTrackedBytes((_parseState == ParseState.ElementStartTagQName) ? ParseState.ElementStartTag : ParseState.NothingInteresting);
			}
			_numCharacters = 0;
			break;
		case ' ':
		case '/':
		case '>':
		{
			int tokenForCharacters = GetTokenForCharacters();
			bool flag = _parseState == ParseState.ElementStartTagQName;
			if (tokenForCharacters != -1)
			{
				bool flag2 = true;
				using (new WritingTokensHelper(this, flag))
				{
					RemoveTrackedBytesFromBuffer();
					if (_prefixToken != -1)
					{
						if (_prefixToken == _lastElementPrefixToken)
						{
							if (flag)
							{
								WriteByte(3);
							}
							else if (_lastStartElementToken == tokenForCharacters)
							{
								flag2 = false;
								WriteByte(7);
							}
							else
							{
								WriteByte(6);
							}
						}
						else
						{
							WriteByte((byte)(flag ? 1u : 4u));
							_binaryWriter.WriteCompressedInt(_prefixToken);
						}
					}
					else if (flag)
					{
						WriteByte(2);
					}
					else if (_lastStartElementToken == tokenForCharacters)
					{
						flag2 = false;
						WriteByte(8);
					}
					else
					{
						WriteByte(5);
					}
					_lastElementPrefixToken = _prefixToken;
					if (flag)
					{
						_lastStartElementToken = tokenForCharacters;
					}
					if (flag2)
					{
						_binaryWriter.WriteCompressedInt(tokenForCharacters);
					}
				}
			}
			if (flag)
			{
				FlushTrackedBytes((_characters[_numCharacters - 1] == ' ') ? ParseState.ElementStartTag : ParseState.NothingInteresting);
			}
			else
			{
				FlushTrackedBytes((_characters[_numCharacters - 1] != '>') ? ParseState.ElementEndTag : ParseState.NothingInteresting);
			}
			_prefixToken = -1;
			break;
		}
		}
	}

	private void ParseProcessingInstructionName()
	{
		char c = _characters[_numCharacters - 1];
		if (c != ' ' && c != '?')
		{
			return;
		}
		int tokenForCharacters = GetTokenForCharacters();
		if (tokenForCharacters != -1)
		{
			using (new WritingTokensHelper(this, keepLastChar: true))
			{
				RemoveTrackedBytesFromBuffer();
				WriteByte(17);
				_binaryWriter.WriteCompressedInt(tokenForCharacters);
			}
		}
		FlushTrackedBytes((_characters[_numCharacters - 1] == ' ') ? ParseState.ElementStartTag : ParseState.NothingInteresting);
	}

	private void FlushTrackedBytes(ParseState state)
	{
		_tooLongForTokenization = false;
		_bytesTrackedForCurrentToken = 0;
		_numCharacters = 0;
		_parseState = state;
	}

	private void RemoveTrackedBytesFromBuffer()
	{
		_tooLongForTokenization = false;
		_length -= _bytesTrackedForCurrentToken;
		_position -= _bytesTrackedForCurrentToken;
		while (true)
		{
			_bytesTrackedForCurrentToken -= _currentAllocatedBlock.RemoveBytes(_bytesTrackedForCurrentToken);
			if (_bytesTrackedForCurrentToken > 0)
			{
				_currentAllocatedBlock = _currentAllocatedBlock.PreviousBlock;
				continue;
			}
			break;
		}
	}

	private void AllocateBlock()
	{
		if (_currentAllocatedBlock.NextBlock != null)
		{
			_currentAllocatedBlock = _currentAllocatedBlock.NextBlock;
		}
		else
		{
			_currentAllocatedBlock = new AllocationBlock(_currentAllocatedBlock);
		}
	}

	private bool GetEncodingByte(out BinaryXmlEncoding encoding)
	{
		encoding = BinaryXmlEncoding.None;
		if (_byteDecoder.GetType() == Encoding.UTF8.GetDecoder().GetType())
		{
			encoding = BinaryXmlEncoding.UTF8;
		}
		else if (_byteDecoder.GetType() == Encoding.UTF7.GetDecoder().GetType())
		{
			encoding = BinaryXmlEncoding.UTF7;
		}
		else if (_byteDecoder.GetType() == Encoding.UTF32.GetDecoder().GetType())
		{
			encoding = BinaryXmlEncoding.UTF32;
		}
		else if (_byteDecoder.GetType() == Encoding.Unicode.GetDecoder().GetType())
		{
			encoding = BinaryXmlEncoding.UNICODE;
		}
		else
		{
			if (!(_byteDecoder.GetType() == Encoding.ASCII.GetDecoder().GetType()))
			{
				return false;
			}
			encoding = BinaryXmlEncoding.ASCII;
		}
		return true;
	}

	private int GetTokenForCharacters()
	{
		if (_tooLongForTokenization)
		{
			return -1;
		}
		return _tokenTable.GetToken(new string(_characters, 0, _numCharacters - 1));
	}
}
