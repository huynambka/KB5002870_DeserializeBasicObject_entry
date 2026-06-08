using System;
using System.IO;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Web.Common.RequestPipe;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[MessageContract]
internal sealed class StreamConversionResponse : IDisposable
{
	[MessageHeader]
	private int m_result;

	[MessageBodyMember(Order = 1)]
	private Stream m_outputData;

	private bool m_disposed;

	public ConversionResult Result => (ConversionResult)m_result;

	public Stream OutputData => m_outputData;

	public StreamConversionResponse()
	{
	}

	public StreamConversionResponse(ConversionResult error)
	{
		if (error == ConversionResult.Success)
		{
			throw new ArgumentException("Success requires a valid data stream", "error");
		}
		m_result = (int)error;
		m_outputData = new MemoryStream();
	}

	public StreamConversionResponse(Stream data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		m_result = 0;
		m_outputData = data;
	}

	public override string ToString()
	{
		return ConversionResultHelper.ToString(Result);
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			Interlocked.Exchange(ref m_outputData, null)?.Dispose();
			m_disposed = true;
			GC.SuppressFinalize(this);
		}
	}
}
