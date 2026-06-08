using System;
using System.ComponentModel;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class LocalCubeStream : ClearTextXmlaStream
{
	private static byte[] bufferForSkip = new byte[1024];

	private string cubeFile;

	private IntPtr hLocalServer;

	private IntPtr hLocalRequest;

	private MsmdlocalWrapper msmdlocalWraper;

	public LocalCubeStream(string cubeFile, MsmdlocalWrapper.OpenFlags settings, int timeout, string password, string serverName)
	{
		try
		{
			this.cubeFile = cubeFile;
			msmdlocalWraper = MsmdlocalWrapper.LocalWrapper;
			hLocalServer = msmdlocalWraper.MSMDOpenLocal(cubeFile, settings, password, serverName);
		}
		catch (Win32Exception innerException)
		{
			msmdlocalWraper = null;
			hLocalServer = IntPtr.Zero;
			throw new XmlaStreamException(XmlaSR.LocalCube_FileNotOpened(cubeFile), innerException);
		}
		catch
		{
			msmdlocalWraper = null;
			hLocalServer = IntPtr.Zero;
			throw;
		}
	}

	public override void Dispose()
	{
		Dispose(disposing: true);
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (msmdlocalWraper != null)
			{
				if (hLocalRequest != IntPtr.Zero)
				{
					try
					{
						msmdlocalWraper.MSMDCloseHandle(hLocalRequest);
					}
					catch (Win32Exception)
					{
					}
					hLocalRequest = IntPtr.Zero;
				}
				if (hLocalServer != IntPtr.Zero)
				{
					try
					{
						msmdlocalWraper.MSMDCloseHandle(hLocalServer);
					}
					catch (Win32Exception)
					{
					}
					hLocalServer = IntPtr.Zero;
				}
				msmdlocalWraper = null;
			}
			disposed = true;
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	~LocalCubeStream()
	{
		Dispose(disposing: false);
	}

	public override void Close()
	{
	}

	public override void WriteEndOfMessage()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (hLocalRequest != IntPtr.Zero)
			{
				msmdlocalWraper.MSMDReceiveResponse(hLocalRequest);
			}
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override int Read(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (size + offset > buffer.Length)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument, "buffer");
		}
		try
		{
			if (hLocalRequest == IntPtr.Zero)
			{
				return 0;
			}
			int bytesRead = 0;
			msmdlocalWraper.MSMDReadDataEx(hLocalRequest, buffer, offset, size, out bytesRead);
			if (bytesRead == 0)
			{
				ResetRequest();
			}
			return bytesRead;
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void Write(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (size + offset > buffer.Length)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument, "buffer");
		}
		try
		{
			if (hLocalRequest == IntPtr.Zero)
			{
				hLocalRequest = msmdlocalWraper.MSMDOpenRequest(hLocalServer, MsmdlocalWrapper.MSMDLOCAL_REQUEST_ENCODING.MSMDLOCAL_REQUEST_DEFAULT, 0u);
				msmdlocalWraper.MSMDSendRequest(hLocalRequest);
			}
			int bytesWritten;
			for (int i = 0; i < size; i += bytesWritten)
			{
				bytesWritten = 0;
				msmdlocalWraper.MSMDWriteDataEx(hLocalRequest, buffer, offset + i, size, out bytesWritten);
			}
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void Skip()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (!(hLocalRequest == IntPtr.Zero))
			{
				while (Read(bufferForSkip, 0, bufferForSkip.Length) > 0)
				{
				}
				ResetRequest();
			}
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void Flush()
	{
	}

	private void ResetRequest()
	{
		if (hLocalRequest != IntPtr.Zero)
		{
			msmdlocalWraper.MSMDCloseHandle(hLocalRequest);
			hLocalRequest = IntPtr.Zero;
		}
	}
}
