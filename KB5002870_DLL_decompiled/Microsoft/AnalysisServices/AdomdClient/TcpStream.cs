using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class TcpStream : TransportCapabilitiesAwareXmlaStream
{
	private const int BufferSizeForSkip = 8192;

	protected internal static readonly TraceSwitch TRACESWITCH = new TraceSwitch(typeof(TcpStream).FullName, typeof(TcpStream).FullName, TraceLevel.Off.ToString());

	private static byte[] BufferForSkip = new byte[8192];

	private DimeWriter dimeWriter;

	private DimeReader dimeReader;

	private DimeRecord dimeRecordForWrite;

	private DimeRecord dimeRecordForRead;

	private bool endOfStream = true;

	private int dimeChunkSize;

	private BufferedStream bufferedStream;

	internal TcpStream(BufferedStream bufferedStream, int packetSize, DataType desiredRequestType, DataType desiredResponseType)
		: base(desiredRequestType, desiredResponseType)
	{
		this.bufferedStream = bufferedStream;
		dimeChunkSize = packetSize;
	}

	protected TcpStream(TcpStream originalTcpStream)
		: base(originalTcpStream)
	{
		bufferedStream = originalTcpStream.bufferedStream;
		dimeChunkSize = originalTcpStream.dimeChunkSize;
	}

	public override DataType GetResponseDataType()
	{
		try
		{
			if (endOfStream)
			{
				return DataType.Undetermined;
			}
			if (dimeReader == null)
			{
				dimeReader = new DimeReader(bufferedStream);
				dimeRecordForRead = dimeReader.ReadRecord();
				if (TRACESWITCH.TraceVerbose)
				{
					StackTrace stackTrace = new StackTrace();
					stackTrace.GetFrame(1).GetMethod();
				}
				DetermineNegotiatedOptions();
			}
			if (dimeRecordForRead == null)
			{
				if (TRACESWITCH.TraceVerbose)
				{
					StackTrace stackTrace2 = new StackTrace();
					stackTrace2.GetFrame(1).GetMethod();
				}
				dimeReader.Close();
				dimeReader = null;
				endOfStream = true;
				return DataType.Undetermined;
			}
			DataType dataTypeFromString = DataTypes.GetDataTypeFromString(dimeRecordForRead.Type);
			if (TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace3 = new StackTrace();
				stackTrace3.GetFrame(1).GetMethod();
			}
			if (dataTypeFromString == DataType.Unknown)
			{
				throw new AdomdUnknownResponseException(XmlaSR.Dime_DataTypeNotSupported(dimeRecordForRead.Type), "");
			}
			return dataTypeFromString;
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (SocketException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
	}

	public override void Close()
	{
	}

	public override void Dispose()
	{
		try
		{
			disposed = true;
		}
		finally
		{
			base.Dispose(disposing: true);
		}
	}

	public override void WriteEndOfMessage()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (TRACESWITCH.TraceVerbose)
		{
			StackTrace stackTrace = new StackTrace();
			stackTrace.GetFrame(1).GetMethod();
		}
		try
		{
			if (dimeWriter != null)
			{
				dimeWriter.Close();
				dimeWriter = null;
				endOfStream = false;
				return;
			}
			throw new InvalidOperationException();
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (SocketException innerException2)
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
			if (size <= 0)
			{
				return;
			}
			if (dimeWriter == null)
			{
				dimeWriter = new DimeWriter(bufferedStream);
				dimeWriter.DefaultChunkSize = dimeChunkSize;
				dimeWriter.Options = GetTransportCapabilities();
				dimeRecordForWrite = dimeWriter.CreateRecord(null, DataTypes.GetDataTypeFromEnum(GetRequestDataType()), TypeFormatEnum.MediaType, -1);
				if (TRACESWITCH.TraceVerbose)
				{
					StackTrace stackTrace = new StackTrace();
					stackTrace.GetFrame(1).GetMethod();
				}
			}
			dimeRecordForWrite.WriteBody(buffer, offset, size);
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (SocketException innerException2)
		{
			throw new XmlaStreamException(innerException2);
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
			if (size == 0 || endOfStream)
			{
				return 0;
			}
			if (dimeReader == null)
			{
				dimeReader = new DimeReader(bufferedStream);
				dimeRecordForRead = dimeReader.ReadRecord();
				if (TRACESWITCH.TraceVerbose)
				{
					StackTrace stackTrace = new StackTrace();
					stackTrace.GetFrame(1).GetMethod();
				}
			}
			if (dimeRecordForRead == null)
			{
				if (TRACESWITCH.TraceVerbose)
				{
					StackTrace stackTrace2 = new StackTrace();
					stackTrace2.GetFrame(1).GetMethod();
				}
				dimeReader.Close();
				dimeReader = null;
				endOfStream = true;
				return 0;
			}
			int num = dimeRecordForRead.ReadBody(buffer, offset, size);
			if (TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace3 = new StackTrace();
				stackTrace3.GetFrame(1).GetMethod();
			}
			if (num == 0)
			{
				dimeRecordForRead.Close();
				dimeReader.Close();
				dimeRecordForRead = null;
				dimeReader = null;
				endOfStream = true;
			}
			return num;
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (SocketException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
	}

	public override void Skip()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (dimeReader != null)
		{
			while (0 < Read(BufferForSkip, 0, 8192))
			{
			}
		}
	}

	public override void Flush()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			bufferedStream.Flush();
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (SocketException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
	}

	protected override void DetermineNegotiatedOptions()
	{
		if (!base.NegotiatedOptions)
		{
			TransportCapabilities transportCapabilities = dimeReader.Options.Clone();
			transportCapabilities.ContentTypeNegotiated = true;
			SetTransportCapabilities(transportCapabilities);
		}
	}
}
