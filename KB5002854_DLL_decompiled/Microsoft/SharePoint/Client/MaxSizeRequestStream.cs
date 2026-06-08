using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client;

internal sealed class MaxSizeRequestStream : ReadonlyWrapStream
{
	private Stream m_underlyingStream;

	private int m_maxSize;

	protected override Stream UnderlyingStream => m_underlyingStream;

	public MaxSizeRequestStream(Stream underlyingStream, int maxSize)
	{
		if (underlyingStream == null)
		{
			throw new ArgumentNullException("underlyingStream");
		}
		if (maxSize <= 0)
		{
			throw new ArgumentOutOfRangeException("maxSize");
		}
		m_underlyingStream = underlyingStream;
		m_maxSize = maxSize;
		base.TotalReadCountAction = CheckTotalReadCount;
		long num = 0L;
		bool flag = false;
		if (underlyingStream.CanSeek)
		{
			try
			{
				num = underlyingStream.Length;
				flag = true;
			}
			catch (NotSupportedException)
			{
			}
			catch (NotImplementedException)
			{
			}
		}
		if (flag && num > m_maxSize)
		{
			throw new InvalidClientQueryException(Resources.GetString("RequestMessageSizeTooBig", m_maxSize));
		}
	}

	private void CheckTotalReadCount(long totalReadCount)
	{
		if (totalReadCount > m_maxSize)
		{
			throw new InvalidClientQueryException(Resources.GetString("RequestMessageSizeTooBig", m_maxSize));
		}
	}
}
