using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class IXMLAStream : ClearTextXmlaStream
{
	private const int bufferForSkipSize = 8192;

	private const int memoryStreamInitialSize = 4096;

	private static byte[] bufferForSkip = new byte[8192];

	private MemoryStream writeStream;

	private Stream readStream;

	private XASC iXmlaComClass;

	public IXMLAStream()
	{
		try
		{
			iXmlaComClass = new XASC();
		}
		catch (COMException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void Close()
	{
	}

	public override void Dispose()
	{
		try
		{
			try
			{
				if (writeStream != null)
				{
					writeStream.Close();
					writeStream = null;
				}
				if (readStream != null)
				{
					readStream.Close();
					readStream = null;
				}
			}
			catch (XmlaStreamException)
			{
			}
			catch (COMException)
			{
			}
			catch (IOException)
			{
			}
			disposed = true;
		}
		finally
		{
			base.Dispose(disposing: true);
		}
	}

	public override int Read(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		int num = 0;
		try
		{
			return readStream.Read(buffer, offset, size);
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (COMException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (IOException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
	}

	public override void Write(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (writeStream == null)
			{
				writeStream = new MemoryStream(4096);
			}
			writeStream.Write(buffer, offset, size);
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (COMException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (IOException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
	}

	public override void WriteEndOfMessage()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (writeStream != null)
			{
				writeStream.Position = 0L;
				readStream = StreamInteropHelper.ProcessRequest(iXmlaComClass, writeStream);
			}
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (COMException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (IOException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
	}

	public override void WriteSoapActionHeader(string action)
	{
	}

	public override void Skip()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (readStream != null)
			{
				while (readStream.Read(bufferForSkip, 0, 8192) > 0)
				{
				}
				readStream.Close();
				readStream = null;
			}
			if (writeStream != null)
			{
				writeStream.Close();
				writeStream = null;
			}
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (COMException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (IOException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
	}

	public override void Flush()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
	}
}
