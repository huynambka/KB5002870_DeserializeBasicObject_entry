using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client.Rest;

internal class RestInputStream : ReadonlyWrapStream
{
	private Stream m_underlyingStream;

	private bool m_hasStreamOwnership;

	private long? m_contentLength;

	protected override Stream UnderlyingStream => m_underlyingStream;

	protected override bool OwnUnderlyingStream => m_hasStreamOwnership;

	public override long Length
	{
		get
		{
			try
			{
				if (UnderlyingStream.CanSeek)
				{
					return UnderlyingStream.Length;
				}
				return GetContentLengthOrThrow();
			}
			catch (NotSupportedException)
			{
				return GetContentLengthOrThrow();
			}
			catch (NotImplementedException)
			{
				return GetContentLengthOrThrow();
			}
		}
	}

	public RestInputStream(Stream inputStream, bool hasStreamOwnership, long? length)
	{
		if (inputStream == null)
		{
			throw new ArgumentNullException("inputStream");
		}
		m_underlyingStream = inputStream;
		m_hasStreamOwnership = hasStreamOwnership;
		m_contentLength = length;
	}

	private long GetContentLengthOrThrow()
	{
		if (m_contentLength.HasValue)
		{
			return m_contentLength.Value;
		}
		throw new NotSupportedException();
	}
}
