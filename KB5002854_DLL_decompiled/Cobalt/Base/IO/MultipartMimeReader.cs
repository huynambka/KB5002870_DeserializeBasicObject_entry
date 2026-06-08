using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Text;

namespace Cobalt.Base.IO;

public class MultipartMimeReader
{
	public enum State
	{
		AtStart,
		AtPartHeaders,
		AtPartBody,
		AtEnd
	}

	public const string ContentIdHeader = "content-id";

	private const string ContentTypeHeaderFieldName = "content-type";

	private readonly CobaltStream _stream;

	private readonly byte[] _boundaryBytes;

	private readonly string _startUri;

	private State _state;

	private DelimitedStream _currentPartBodyStream;

	private static readonly byte[] LastBoundarySuffixBytes = new byte[2] { 45, 45 };

	private static readonly byte[] NewLineBytes = new byte[2] { 13, 10 };

	private static readonly char[] HeaderFieldSeparators = new char[1] { ':' };

	public static MultipartMimeReader Create(CobaltStream stream, string boundary)
	{
		return new MultipartMimeReader(stream, boundary, string.Empty);
	}

	public static MultipartMimeReader CreateFromEmbeddedHeaders(CobaltStream stream)
	{
		Dictionary<string, string> dictionary = ReadHeaders(stream);
		if (!dictionary.TryGetValue("content-type", out var value))
		{
			throw new InvalidOperationException("Could not find an embedded Content-Type header.");
		}
		ContentType contentType = new ContentType(value);
		return Create(stream, contentType.Boundary);
	}

	private MultipartMimeReader(CobaltStream stream, string boundary, string startUri)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (boundary == null)
		{
			throw new ArgumentNullException("boundary");
		}
		if (startUri == null)
		{
			throw new ArgumentNullException("startUri");
		}
		_stream = stream;
		_boundaryBytes = Encoding.ASCII.GetBytes($"\r\n--{boundary}");
		_startUri = startUri;
		_state = State.AtPartBody;
	}

	public bool NextPart()
	{
		if (_state == State.AtEnd)
		{
			return false;
		}
		OpenPartBodyInternal();
		_currentPartBodyStream.SeekForward(long.MaxValue);
		_currentPartBodyStream = null;
		checked
		{
			BytesReader bytesReader = new BytesReader(_stream, (ulong)NewLineBytes.Length);
			bytesReader.Next(NewLineBytes.Length);
			if (bytesReader.GetBytes().Length < NewLineBytes.Length)
			{
				throw new ErrorExceptionTag(36729554u, ErrorValue.InvalidSerialization, "Unexpected end of multipart MIME message.");
			}
			if (bytesReader.GetBytes().SequenceEqual(NewLineBytes))
			{
				_state = State.AtPartHeaders;
			}
			else
			{
				if (!bytesReader.GetBytes().SequenceEqual(LastBoundarySuffixBytes))
				{
					throw new ErrorExceptionTag(36729556u, ErrorValue.InvalidSerialization, "Invalid multipart MIME message.");
				}
				_state = State.AtEnd;
				BytesReader bytesReader2 = new BytesReader(_stream, (ulong)NewLineBytes.Length);
				bytesReader2.Next(NewLineBytes.Length);
				if (bytesReader2.GetBytes().Length < NewLineBytes.Length || !bytesReader2.GetBytes().SequenceEqual(NewLineBytes))
				{
					throw new ErrorExceptionTag(36729555u, ErrorValue.InvalidSerialization, "Unexpected end of multipart MIME message (but past last boundary).");
				}
			}
			return _state == State.AtPartHeaders;
		}
	}

	public Dictionary<string, string> ReadPartHeaders()
	{
		if (_state == State.AtEnd)
		{
			throw new InvalidOperationException("At the end of the multipart MIME message. Cannot read further for a part's headers.");
		}
		if (_state != State.AtPartHeaders && _state != State.AtStart)
		{
			throw new InvalidOperationException("Cannot read MIME part headers without first seeking to a MIME part.");
		}
		Dictionary<string, string> result = ReadHeaders(_stream);
		_state = State.AtPartBody;
		return result;
	}

	public CobaltStream OpenPartBody()
	{
		if (_state == State.AtEnd)
		{
			throw new InvalidOperationException("Already reached the end of the multipart MIME message. Cannot read a part body at this point.");
		}
		if (_state != State.AtPartBody)
		{
			throw new InvalidOperationException("The MultipartMimeReader is not positioned at a MIME part body.");
		}
		OpenPartBodyInternal();
		return _currentPartBodyStream;
	}

	private static Dictionary<string, string> ReadHeaders(CobaltStream stream)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		while (!flag)
		{
			DelimitedStream stream2 = new DelimitedStream(stream, NewLineBytes);
			string text = new StreamReader(stream2, Encoding.ASCII).ReadToEnd();
			flag = text == string.Empty;
			if (!flag)
			{
				string[] array = text.Split(HeaderFieldSeparators, 2);
				dictionary.Add(array[0].Trim().ToLowerInvariant(), array[1].Trim());
			}
		}
		return dictionary;
	}

	private void OpenPartBodyInternal()
	{
		if (_currentPartBodyStream == null)
		{
			_currentPartBodyStream = new DelimitedStream(_stream, _boundaryBytes);
		}
	}
}
