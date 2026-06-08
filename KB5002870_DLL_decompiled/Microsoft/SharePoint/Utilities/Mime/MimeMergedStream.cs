using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Mime;

internal class MimeMergedStream : MergedStream
{
	private byte[] m_boundaryBytes;

	public MimeMergedStream(string boundary, IEnumerable<MimePart> parts)
	{
		if (string.IsNullOrEmpty(boundary))
		{
			throw new ArgumentNullException("boundary");
		}
		if (parts == null)
		{
			throw new ArgumentNullException("parts");
		}
		m_boundaryBytes = MimeWriter.GetBoundaryBytes(boundary);
		foreach (MimePart part in parts)
		{
			AddMimePart(part);
		}
		ChunkStreamBuilder chunkStreamBuilder = new ChunkStreamBuilder();
		chunkStreamBuilder.Write(m_boundaryBytes);
		chunkStreamBuilder.Write(MimeGlobals.DASHDASH);
		chunkStreamBuilder.Write(MimeGlobals.CRLF);
		AddStream(chunkStreamBuilder.CreateReadonlyStream());
	}

	private void AddMimePart(MimePart part)
	{
		if (part == null)
		{
			throw new ArgumentNullException("part");
		}
		if (string.IsNullOrEmpty(part.ContentId))
		{
			throw new ArgumentException("part.ContentId");
		}
		if (string.IsNullOrEmpty(part.ContentType))
		{
			throw new ArgumentException("part.ContentType");
		}
		if (part.Stream == null)
		{
			throw new ArgumentException("part.Stream");
		}
		ChunkStreamBuilder chunkStreamBuilder = new ChunkStreamBuilder();
		chunkStreamBuilder.Write(m_boundaryBytes);
		chunkStreamBuilder.Write(MimeGlobals.CRLF);
		WriteAsciiString(chunkStreamBuilder, MimeGlobals.ContentIDHeader);
		chunkStreamBuilder.Write(MimeGlobals.COLONSPACE);
		WriteAsciiString(chunkStreamBuilder, part.ContentId);
		chunkStreamBuilder.Write(MimeGlobals.CRLF);
		WriteAsciiString(chunkStreamBuilder, MimeGlobals.ContentTransferEncodingHeader);
		chunkStreamBuilder.Write(MimeGlobals.COLONSPACE);
		WriteAsciiString(chunkStreamBuilder, part.ContentTransferEncoding.ToString().ToLower(CultureInfo.InvariantCulture));
		chunkStreamBuilder.Write(MimeGlobals.CRLF);
		WriteAsciiString(chunkStreamBuilder, MimeGlobals.ContentTypeHeader);
		chunkStreamBuilder.Write(MimeGlobals.COLONSPACE);
		WriteAsciiString(chunkStreamBuilder, part.ContentType);
		chunkStreamBuilder.Write(MimeGlobals.CRLF);
		WriteAsciiString(chunkStreamBuilder, MimeGlobals.ContentLengthHeader);
		chunkStreamBuilder.Write(MimeGlobals.COLONSPACE);
		WriteAsciiString(chunkStreamBuilder, part.Stream.Length.ToString(CultureInfo.InvariantCulture));
		chunkStreamBuilder.Write(MimeGlobals.CRLF);
		chunkStreamBuilder.Write(MimeGlobals.CRLF);
		AddStream(chunkStreamBuilder.CreateReadonlyStream());
		AddStream(part.Stream);
	}

	internal static void WriteAsciiString(ChunkStreamBuilder sb, string str)
	{
		byte[] array = new byte[str.Length];
		for (int i = 0; i < str.Length; i++)
		{
			char c = str[i];
			if (c > 'ÿ')
			{
				throw new ArgumentOutOfRangeException("str");
			}
			array[i] = (byte)c;
		}
		sb.Write(array, 0, array.Length);
	}
}
