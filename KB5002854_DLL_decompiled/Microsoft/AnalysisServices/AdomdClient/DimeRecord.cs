using System;
using System.IO;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class DimeRecord
{
	[Flags]
	private enum HeaderFlagsEnum : byte
	{
		BeginOfMessage = 4,
		EndOfMessage = 2,
		ChunkedRecord = 1
	}

	private const int PaddingMultiple = 4;

	private const int FixedHeaderSize = 12;

	private const byte HeaderFlagMask = 7;

	private const byte VersionFlagMask = 248;

	private const byte TypeFlagMask = 240;

	private const byte ReservedFlagMask = 15;

	private const int MaxMetadataLength = 65535;

	private IOModeEnum m_ioMode;

	private Stream m_stream;

	private MemoryStream m_bodyStreamBuffer;

	private bool m_chunked;

	private bool m_firstChunk;

	private bool m_headerWritten;

	private bool m_beginOfMessage;

	private bool m_endOfMessage;

	private bool m_closed;

	private int m_chunkSize;

	private Uri m_id;

	private string m_type;

	private TypeFormatEnum m_typeFormat;

	private byte m_reserved;

	private byte m_version;

	private TransportCapabilities m_Options = new TransportCapabilities();

	private int m_contentLength;

	private int m_bytesReadWritten;

	internal bool CanRead
	{
		get
		{
			if (m_ioMode == IOModeEnum.ReadOnly)
			{
				return !m_closed;
			}
			return false;
		}
	}

	internal bool CanWrite
	{
		get
		{
			if (m_ioMode == IOModeEnum.WriteOnly)
			{
				return !m_closed;
			}
			return false;
		}
	}

	public int ChunkSize => m_chunkSize;

	public bool EndOfMessage
	{
		get
		{
			if (CanWrite)
			{
				throw new InvalidOperationException(XmlaSR.DimeRecord_PropertyOnlyAvailableForReadRecords);
			}
			return m_endOfMessage;
		}
	}

	public string Type => m_type;

	public TransportCapabilities Options
	{
		get
		{
			return m_Options;
		}
		set
		{
			m_Options = value;
		}
	}

	public TypeFormatEnum TypeFormat => m_typeFormat;

	private static int RoundUp(int length)
	{
		return (length + 3) & -4;
	}

	internal DimeRecord(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (!stream.CanRead)
		{
			throw new ArgumentException(XmlaSR.DimeRecord_StreamShouldBeReadable, "stream");
		}
		m_ioMode = IOModeEnum.ReadOnly;
		m_stream = stream;
		m_firstChunk = true;
		ReadHeader();
	}

	internal DimeRecord(Stream stream, Uri id, string type, TypeFormatEnum typeFormat, bool beginOfMessage, int contentLength, int chunkSize)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (!stream.CanWrite)
		{
			throw new ArgumentException(XmlaSR.DimeRecord_StreamShouldBeWriteable, "stream");
		}
		if (contentLength < -1)
		{
			throw new ArgumentException(XmlaSR.DimeRecord_InvalidContentLength, "contentLength");
		}
		SetType(type, typeFormat);
		m_id = id;
		m_contentLength = contentLength;
		m_chunked = contentLength == -1;
		m_firstChunk = m_chunked;
		m_beginOfMessage = beginOfMessage;
		m_stream = stream;
		m_ioMode = IOModeEnum.WriteOnly;
		m_chunkSize = chunkSize;
	}

	public void Close()
	{
		Close(endOfMessage: false);
	}

	internal void Close(bool endOfMessage)
	{
		if (m_closed)
		{
			return;
		}
		m_closed = true;
		if (m_ioMode == IOModeEnum.ReadOnly)
		{
			if (m_bytesReadWritten != m_contentLength)
			{
				byte[] array = new byte[m_contentLength - m_bytesReadWritten];
				while (m_stream.Read(array, 0, array.Length) > 0)
				{
				}
			}
		}
		else if (m_ioMode == IOModeEnum.WriteOnly)
		{
			if (m_chunked)
			{
				WriteChunkedPayload(endOfRecord: true, endOfMessage);
			}
			else if (endOfMessage)
			{
				WriteMessageEndRecord();
			}
		}
	}

	private void ReadHeader()
	{
		byte[] array = new byte[12];
		ForceRead(m_stream, array, 12);
		m_version = (byte)((array[0] & 0xF8) >> 3);
		if (m_version != 1)
		{
			throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_VersionNotSupported(m_version), "");
		}
		HeaderFlagsEnum headerFlagsEnum = (HeaderFlagsEnum)(array[0] & 7);
		m_chunked = (headerFlagsEnum & HeaderFlagsEnum.ChunkedRecord) != 0;
		m_beginOfMessage = (headerFlagsEnum & HeaderFlagsEnum.BeginOfMessage) != 0;
		m_endOfMessage = (headerFlagsEnum & HeaderFlagsEnum.EndOfMessage) != 0;
		if (m_chunked && m_endOfMessage)
		{
			throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_InvalidHeaderFlags(m_beginOfMessage ? 1 : 0, 1, 1), "");
		}
		if ((!m_chunked && !m_endOfMessage) || (!m_firstChunk && m_beginOfMessage))
		{
			throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_OnlySingleRecordMessagesAreSupported, "");
		}
		m_typeFormat = (TypeFormatEnum)((array[1] & 0xF0) >> 4);
		m_reserved = (byte)(array[1] & 0xF);
		int num = (array[2] << 8) + array[3];
		int num2 = (array[4] << 8) + array[5];
		int num3 = (array[6] << 8) + array[7];
		m_contentLength = (array[8] << 24) + (array[9] << 16) + (array[10] << 8) + array[11];
		if (m_firstChunk)
		{
			if (m_typeFormat != TypeFormatEnum.MediaType)
			{
				throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_TypeFormatShouldBeMedia(m_typeFormat.ToString()), "");
			}
			if (num3 <= 0)
			{
				throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_DataTypeShouldBeSpecifiedOnTheFirstChunk, "");
			}
		}
		else
		{
			if (m_typeFormat != TypeFormatEnum.Unchanged)
			{
				throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_TypeFormatShouldBeUnchanged(m_typeFormat.ToString()), "");
			}
			if (num3 != 0)
			{
				throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_DataTypeIsOnlyForTheFirstChunk, "");
			}
			if (num2 != 0)
			{
				throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_IDIsOnlyForFirstChunk, "");
			}
			if (num != 0)
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "Unexpected non-zero options length");
			}
		}
		if (m_reserved != 0)
		{
			throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_ReservedFlagShouldBeZero(m_reserved), "");
		}
		if (num > 0)
		{
			array = new byte[RoundUp(num)];
			ForceRead(m_stream, array, array.Length);
			m_Options.FromBytes(array);
		}
		if (num2 > 0)
		{
			array = new byte[RoundUp(num2)];
			ForceRead(m_stream, array, array.Length);
		}
		if (num3 > 0)
		{
			array = new byte[RoundUp(num3)];
			ForceRead(m_stream, array, array.Length);
			m_type = Encoding.ASCII.GetString(array, 0, num3);
			if (!DataTypes.IsSupportedDataType(m_type))
			{
				throw new AdomdUnknownResponseException(XmlaSR.DimeRecord_DataTypeNotSupported(m_type), "");
			}
		}
		m_firstChunk = false;
	}

	private static void ForceRead(Stream stream, byte[] buffer, int length)
	{
		int num;
		for (int i = 0; i < length; i += num)
		{
			num = stream.Read(buffer, i, length - i);
			if (num == 0)
			{
				throw new IOException(XmlaSR.DimeRecord_UnableToReadFromStream);
			}
		}
	}

	internal int ReadBody(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0 || count < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (m_closed)
		{
			throw new Exception(XmlaSR.DimeRecord_StreamIsClosed);
		}
		if (m_ioMode != IOModeEnum.ReadOnly)
		{
			throw new InvalidOperationException(XmlaSR.DimeRecord_ReadNotAllowed);
		}
		int num = 0;
		int num2 = m_contentLength - m_bytesReadWritten;
		if (m_chunked && num2 == 0)
		{
			do
			{
				ReadHeader();
			}
			while (m_contentLength == 0 && m_chunked);
			num2 = m_contentLength;
			m_bytesReadWritten = 0;
		}
		if (num2 > 0)
		{
			num = m_stream.Read(buffer, offset, (num2 < count) ? num2 : count);
			m_bytesReadWritten += num;
			if (m_bytesReadWritten == m_contentLength)
			{
				ReadPadding(m_stream, m_bytesReadWritten);
			}
		}
		return num;
	}

	private void SetType(string type, TypeFormatEnum typeFormat)
	{
		switch (typeFormat)
		{
		case TypeFormatEnum.Unchanged:
			throw new ArgumentException(XmlaSR.DimeRecord_TypeFormatEnumUnchangedNotAllowed, "typeFormat");
		case TypeFormatEnum.MediaType:
			if (type == null || type.Length == 0)
			{
				throw new ArgumentException(XmlaSR.DimeRecord_MediaTypeNotDefined, "type");
			}
			break;
		case TypeFormatEnum.None:
			if (type != null || type.Length != 0)
			{
				throw new ArgumentException(XmlaSR.DimeRecord_NameMustNotBeDefinedForFormatNone, "type");
			}
			break;
		}
		m_typeFormat = typeFormat;
		m_type = type;
	}

	private void WriteHeader(bool endOfRecord, bool endOfMessage, long contentLength)
	{
		byte[] array = new byte[12];
		byte[] array2 = null;
		byte[] array3 = null;
		int num = 0;
		HeaderFlagsEnum headerFlagsEnum = (HeaderFlagsEnum)0;
		if (m_chunked && !endOfRecord)
		{
			headerFlagsEnum = HeaderFlagsEnum.ChunkedRecord;
		}
		if (m_beginOfMessage)
		{
			headerFlagsEnum |= HeaderFlagsEnum.BeginOfMessage;
			m_beginOfMessage = false;
		}
		if (endOfMessage)
		{
			headerFlagsEnum |= HeaderFlagsEnum.EndOfMessage;
		}
		TypeFormatEnum typeFormatEnum;
		Uri uri;
		string text;
		if (!m_chunked || m_firstChunk)
		{
			typeFormatEnum = m_typeFormat;
			uri = m_id;
			text = m_type;
		}
		else
		{
			typeFormatEnum = TypeFormatEnum.Unchanged;
			uri = null;
			text = null;
		}
		array[0] = (byte)(headerFlagsEnum | (HeaderFlagsEnum)8);
		array[1] = (byte)((byte)typeFormatEnum << 4);
		if (!m_chunked || m_firstChunk)
		{
			array[2] = 0;
			array[3] = 4;
		}
		int num2 = 0;
		if (uri != null && (num2 = uri.AbsoluteUri.Length) > 0)
		{
			num = Encoding.ASCII.GetByteCount(uri.AbsoluteUri);
			if (num > 65535)
			{
				throw new Exception(XmlaSR.DimeRecord_EncodedTypeLengthExceeds8191);
			}
			array3 = new byte[PaddedCount(num)];
			Encoding.ASCII.GetBytes(m_id.AbsoluteUri, 0, num2, array3, 0);
			array[4] = (byte)(num >> 8);
			array[5] = (byte)num;
		}
		if (text != null && text.Length > 0)
		{
			num = Encoding.ASCII.GetByteCount(text);
			if (num > 65535)
			{
				throw new Exception(XmlaSR.DimeRecord_EncodedTypeLengthExceeds8191);
			}
			array2 = new byte[PaddedCount(num)];
			Encoding.ASCII.GetBytes(text, 0, text.Length, array2, 0);
			array[6] = (byte)(num >> 8);
			array[7] = (byte)num;
		}
		if (contentLength > 0)
		{
			array[8] = (byte)((contentLength >> 24) & 0xFF);
			array[9] = (byte)((contentLength >> 16) & 0xFF);
			array[10] = (byte)((contentLength >> 8) & 0xFF);
			array[11] = (byte)(contentLength & 0xFF);
		}
		m_stream.Write(array, 0, 12);
		if (array3 != null && array3.Length > 0)
		{
			m_stream.Write(array3, 0, array3.Length);
		}
		if (!m_chunked || m_firstChunk)
		{
			m_stream.Write(m_Options.GetBytes(), 0, 4);
		}
		if (array2 != null && array2.Length > 0)
		{
			m_stream.Write(array2, 0, array2.Length);
		}
		m_firstChunk = false;
	}

	private static int PaddedCount(int byteCount)
	{
		return byteCount + ((byteCount % 4 > 0) ? (4 - byteCount % 4) : 0);
	}

	private void WriteMessageEndRecord()
	{
		m_stream.WriteByte(2);
		m_stream.WriteByte(0);
		m_stream.WriteByte(128);
		for (int i = 0; i < 9; i++)
		{
			m_stream.WriteByte(0);
		}
	}

	internal void WriteBody(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (count < 0 || offset < 0)
		{
			throw new ArgumentOutOfRangeException(XmlaSR.DimeRecord_OffsetAndCountShouldBePositive);
		}
		if (m_closed)
		{
			throw new InvalidOperationException(XmlaSR.DimeRecord_StreamIsClosed);
		}
		if (m_ioMode != IOModeEnum.WriteOnly)
		{
			throw new InvalidOperationException(XmlaSR.DimeRecord_WriteNotAllowed);
		}
		if (m_chunked)
		{
			if (m_bytesReadWritten + count >= ChunkSize)
			{
				WriteChunkedPayload(endOfRecord: false, endOfMessage: false, buffer, offset, count);
				return;
			}
			if (m_bodyStreamBuffer == null)
			{
				m_bodyStreamBuffer = new MemoryStream((count < 512) ? 512 : count);
			}
			m_bodyStreamBuffer.Write(buffer, offset, count);
			m_bytesReadWritten += count;
			return;
		}
		if (m_bytesReadWritten + count > m_contentLength)
		{
			throw new Exception(XmlaSR.DimeRecord_ContentLengthExceeded);
		}
		if (!m_headerWritten)
		{
			WriteHeader(endOfRecord: false, endOfMessage: false, m_contentLength);
			m_headerWritten = true;
		}
		m_stream.Write(buffer, offset, count);
		m_bytesReadWritten += count;
		if (m_bytesReadWritten == m_contentLength)
		{
			WritePadding(m_stream, m_bytesReadWritten);
		}
	}

	private static void WritePadding(Stream stream, int bytesWritten)
	{
		int num = PaddedCount(bytesWritten) - bytesWritten;
		for (int i = 0; i < num; i++)
		{
			stream.WriteByte(0);
		}
	}

	private static void ReadPadding(Stream stream, int bytesRead)
	{
		int num = PaddedCount(bytesRead) - bytesRead;
		for (int i = 0; i < num; i++)
		{
			stream.ReadByte();
		}
	}

	private void WriteChunkedPayload(bool endOfRecord, bool endOfMessage)
	{
		WriteChunkedPayload(endOfRecord, endOfMessage, null, 0, 0);
	}

	private void WriteChunkedPayload(bool endOfRecord, bool endOfMessage, byte[] bytes, int offset, int count)
	{
		byte[] array = null;
		int num = 0;
		if (m_bodyStreamBuffer != null && m_bodyStreamBuffer.Length > 0)
		{
			array = m_bodyStreamBuffer.GetBuffer();
			m_bodyStreamBuffer = null;
			num = m_bytesReadWritten;
			m_bytesReadWritten = 0;
		}
		WriteHeader(endOfRecord, endOfMessage, count + num);
		if (array != null)
		{
			m_stream.Write(array, 0, num);
		}
		if (bytes != null)
		{
			m_stream.Write(bytes, offset, count);
		}
		WritePadding(m_stream, count + num);
	}
}
