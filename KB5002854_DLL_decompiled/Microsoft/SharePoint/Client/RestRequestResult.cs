using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client;

internal sealed class RestRequestResult : IDisposable
{
	private string m_contentType;

	private ChunkStreamBuilder m_streamBuilder;

	private Stream m_rawStream;

	private Uri m_location;

	private bool m_disposed;

	public string ContentType => m_contentType;

	public HttpStatusCode? StatusCode { get; set; }

	public string StatusDescriptionOverride { get; set; }

	public NameValueCollection AdditionalHeaders { get; set; }

	public string ETag { get; set; }

	public Uri Location
	{
		get
		{
			return m_location;
		}
		set
		{
			if (value != null && !value.IsAbsoluteUri)
			{
				throw Utility.GetArgumentException("value");
			}
			m_location = value;
		}
	}

	public bool? SuppressEntityBody { get; set; }

	public string ContentDispositionFileNameQuotedString { get; set; }

	public ChunkStreamBuilder StreamBuilder => m_streamBuilder;

	public Stream RawStream => m_rawStream;

	public RestRequestResult(string contentType, ChunkStreamBuilder streamBuilder)
	{
		if (string.IsNullOrEmpty(contentType))
		{
			throw new ArgumentNullException("contentType");
		}
		if (streamBuilder == null)
		{
			throw new ArgumentNullException("streamBuilder");
		}
		m_contentType = contentType;
		m_streamBuilder = streamBuilder;
	}

	public RestRequestResult(string contentType, Stream rawStream)
	{
		if (string.IsNullOrEmpty(contentType))
		{
			throw new ArgumentNullException("contentType");
		}
		if (rawStream == null)
		{
			throw new ArgumentNullException("rawStream");
		}
		m_contentType = contentType;
		m_rawStream = rawStream;
	}

	public ChunkStreamBuilder DetachStreamBuilder()
	{
		ChunkStreamBuilder streamBuilder = m_streamBuilder;
		m_streamBuilder = null;
		return streamBuilder;
	}

	public Stream DetachRawStream()
	{
		Stream rawStream = m_rawStream;
		m_rawStream = null;
		return rawStream;
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			if (m_rawStream != null)
			{
				m_rawStream.Dispose();
				m_rawStream = null;
			}
			if (m_streamBuilder != null)
			{
				m_streamBuilder.Close();
				m_streamBuilder = null;
			}
			m_disposed = true;
		}
	}
}
