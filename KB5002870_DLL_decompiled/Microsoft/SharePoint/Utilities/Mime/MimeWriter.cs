using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Mime;

internal class MimeWriter
{
	private Stream stream;

	private byte[] boundaryBytes;

	private MimeWriterState state;

	private BufferedWrite bufferedWrite;

	private Stream contentStream;

	internal MimeWriter(Stream stream, string boundary)
	{
		if (stream == null)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperArgumentNull("stream");
		}
		if (boundary == null)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperArgumentNull("boundary");
		}
		this.stream = stream;
		boundaryBytes = GetBoundaryBytes(boundary);
		state = MimeWriterState.Start;
		bufferedWrite = new BufferedWrite();
	}

	internal static byte[] GetBoundaryBytes(string boundary)
	{
		byte[] array = new byte[boundary.Length + MimeGlobals.BoundaryPrefix.Length];
		for (int i = 0; i < MimeGlobals.BoundaryPrefix.Length; i++)
		{
			array[i] = MimeGlobals.BoundaryPrefix[i];
		}
		Encoding.UTF8.GetBytes(boundary, 0, boundary.Length, array, MimeGlobals.BoundaryPrefix.Length);
		return array;
	}

	internal void StartPart()
	{
		MimeWriterState mimeWriterState = state;
		if (mimeWriterState == MimeWriterState.StartPart || mimeWriterState == MimeWriterState.Closed)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new InvalidOperationException(SR.GetString("MimeWriterInvalidStateForStartPart", state.ToString())));
		}
		state = MimeWriterState.StartPart;
		if (contentStream != null)
		{
			contentStream.Flush();
			contentStream = null;
		}
		bufferedWrite.Write(boundaryBytes);
		bufferedWrite.Write(MimeGlobals.CRLF);
	}

	internal void Close()
	{
		MimeWriterState mimeWriterState = state;
		if (mimeWriterState == MimeWriterState.Closed)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new InvalidOperationException(SR.GetString("MimeWriterInvalidStateForClose", state.ToString())));
		}
		state = MimeWriterState.Closed;
		if (contentStream != null)
		{
			contentStream.Flush();
			contentStream = null;
		}
		bufferedWrite.Write(boundaryBytes);
		bufferedWrite.Write(MimeGlobals.DASHDASH);
		bufferedWrite.Write(MimeGlobals.CRLF);
		Flush();
	}

	private void Flush()
	{
		if (bufferedWrite.Length > 0)
		{
			stream.Write(bufferedWrite.GetBuffer(), 0, bufferedWrite.Length);
			bufferedWrite.Reset();
		}
	}

	internal void WriteHeader(string name, string value)
	{
		if (name == null)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperArgumentNull("name");
		}
		if (value == null)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperArgumentNull("value");
		}
		switch (state)
		{
		case MimeWriterState.Start:
		case MimeWriterState.Content:
		case MimeWriterState.Closed:
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new InvalidOperationException(SR.GetString("MimeWriterInvalidStateForHeader", state.ToString())));
		}
		state = MimeWriterState.Header;
		bufferedWrite.Write(name);
		bufferedWrite.Write(MimeGlobals.COLONSPACE);
		bufferedWrite.Write(value);
		bufferedWrite.Write(MimeGlobals.CRLF);
	}

	internal Stream GetContentStream()
	{
		switch (state)
		{
		case MimeWriterState.Start:
		case MimeWriterState.Content:
		case MimeWriterState.Closed:
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new InvalidOperationException(SR.GetString("MimeWriterInvalidStateForContent", state.ToString())));
		default:
			state = MimeWriterState.Content;
			bufferedWrite.Write(MimeGlobals.CRLF);
			Flush();
			contentStream = stream;
			return contentStream;
		}
	}
}
