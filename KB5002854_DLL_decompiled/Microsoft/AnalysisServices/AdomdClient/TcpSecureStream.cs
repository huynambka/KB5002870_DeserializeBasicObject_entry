using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net.Sockets;

namespace Microsoft.AnalysisServices.AdomdClient;

internal abstract class TcpSecureStream : TcpStream
{
	protected byte[] outBufferForPackageSize = new byte[4];

	protected byte[] inBufferForPackageSize = new byte[4];

	protected SecurityContext securityContext;

	protected SecurityBufferClass[] securityBuffers;

	protected int maxTokenSize;

	protected int maxEncryptionBufferSize;

	protected StreamSizes streamSizes;

	protected ArraySegment<byte> streamHeaderForWrite;

	protected ArraySegment<byte> streamTrailerForWrite;

	protected List<ArraySegment<byte>> streamEncryptedDataAccumulatorForRead;

	protected List<ArraySegment<byte>> streamEncryptedDataAccumulatorForReadFreeBuffers;

	protected byte[] contiguosEncryptedByteArrayCache;

	protected List<ArraySegment<byte>> streamDecryptedDataForRead;

	protected byte[] dataBufferForRead = new byte[65535];

	protected ushort dataOffsetForRead;

	protected ushort dataSizeForRead;

	protected byte[] tokenBufferForRead;

	protected ushort tokenSizeForRead;

	protected int sequenceNumberForRead;

	protected byte[] tokenBufferForWrite;

	protected int sequenceNumberForWrite;

	internal TcpSecureStream(TcpStream tcpStream, SecurityContext securityContext)
		: base(tcpStream)
	{
		if (securityContext == null)
		{
			throw new ArgumentNullException("securityContext");
		}
		this.securityContext = securityContext;
		try
		{
			switch (this.securityContext.SecurityContextMode)
			{
			case SecurityContextMode.block:
			{
				Sizes sizes = (Sizes)SSPIWrapper.QueryContextAttributes(securityContext, ContextAttribute.Sizes);
				maxTokenSize = Math.Max(sizes.cbSecurityTrailer, sizes.cbMaxSignature);
				maxEncryptionBufferSize = Math.Min(sizes.cbMaxToken, 65535);
				if (maxTokenSize > 65535)
				{
					throw new XmlaStreamException(XmlaSR.TcpStream_MaxSignatureExceedsProtocolLimit);
				}
				tokenBufferForWrite = new byte[maxTokenSize];
				tokenBufferForRead = new byte[maxTokenSize];
				securityBuffers = new SecurityBufferClass[2]
				{
					new SecurityBufferClass(null, BufferType.Data),
					new SecurityBufferClass(tokenBufferForWrite, BufferType.Token)
				};
				break;
			}
			case SecurityContextMode.stream:
			{
				streamSizes = (StreamSizes)SSPIWrapper.QueryContextAttributes(securityContext, ContextAttribute.StreamSizes);
				if (streamSizes.cbMaxMessage > 65535)
				{
					throw new XmlaStreamException(XmlaSR.TcpStream_MaxSignatureExceedsProtocolLimit);
				}
				streamHeaderForWrite = new ArraySegment<byte>(new byte[streamSizes.cbHeader]);
				streamTrailerForWrite = new ArraySegment<byte>(new byte[streamSizes.cbTrailer]);
				streamEncryptedDataAccumulatorForRead = new List<ArraySegment<byte>>();
				streamEncryptedDataAccumulatorForReadFreeBuffers = new List<ArraySegment<byte>>();
				streamDecryptedDataForRead = new List<ArraySegment<byte>>();
				SecurityBufferClass securityBufferClass = new SecurityBufferClass(streamHeaderForWrite.Array, BufferType.Header);
				SecurityBufferClass securityBufferClass2 = new SecurityBufferClass(null, BufferType.Data);
				SecurityBufferClass securityBufferClass3 = new SecurityBufferClass(streamTrailerForWrite.Array, BufferType.Trailer);
				SecurityBufferClass securityBufferClass4 = new SecurityBufferClass(null, BufferType.Empty);
				securityBuffers = new SecurityBufferClass[4] { securityBufferClass, securityBufferClass2, securityBufferClass3, securityBufferClass4 };
				break;
			}
			default:
				throw new XmlaStreamException(string.Concat("SecurityContextMode ", this.securityContext.SecurityContextMode, " not configured!"));
			}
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
		catch (Win32Exception innerException3)
		{
			throw new XmlaStreamException(innerException3);
		}
	}

	public override void Dispose()
	{
		try
		{
			securityContext.Close();
		}
		catch (Win32Exception)
		{
		}
		finally
		{
			base.Dispose();
		}
	}

	protected void Write()
	{
		switch (securityContext.SecurityContextMode)
		{
		case SecurityContextMode.block:
			WriteInBlockMode();
			break;
		case SecurityContextMode.stream:
			WriteInStreamMode();
			break;
		default:
			throw new XmlaStreamException(string.Concat("SecurityContextMode ", securityContext.SecurityContextMode, " not configured!"));
		}
	}

	private void WriteInStreamMode()
	{
		Write(securityBuffers[0].token, securityBuffers[0].offset, securityBuffers[0].size);
		Write(securityBuffers[1].token, securityBuffers[1].offset, securityBuffers[1].size);
		Write(securityBuffers[2].token, securityBuffers[2].offset, securityBuffers[2].size);
	}

	private void WriteInBlockMode()
	{
		int size = securityBuffers[0].size;
		int size2 = securityBuffers[1].size;
		if (securityBuffers[0].type != 1)
		{
			throw new XmlaStreamException(XmlaSR.InternalErrorAndInvalidBufferType);
		}
		if (securityBuffers[1].type != 2)
		{
			throw new XmlaStreamException(XmlaSR.InternalErrorAndInvalidBufferType);
		}
		WriteHeader((ushort)size, (ushort)size2);
		Write(securityBuffers[0].token, securityBuffers[0].offset, size);
		Write(securityBuffers[1].token, securityBuffers[1].offset, size2);
	}

	public override void Skip()
	{
		try
		{
			base.Skip();
			dataSizeForRead = 0;
			dataOffsetForRead = 0;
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
		catch (Win32Exception innerException3)
		{
			throw new XmlaStreamException(innerException3);
		}
	}

	protected void WriteHeader(ushort dataSize, ushort tokenSize)
	{
		outBufferForPackageSize[0] = (byte)(dataSize & 0xFF);
		outBufferForPackageSize[1] = (byte)((dataSize >> 8) & 0xFF);
		outBufferForPackageSize[2] = (byte)(tokenSize & 0xFF);
		outBufferForPackageSize[3] = (byte)((tokenSize >> 8) & 0xFF);
		Write(outBufferForPackageSize, 0, 4);
	}

	protected bool ReadHeader()
	{
		int i = 0;
		int num = 0;
		for (; i < 4; i += num)
		{
			num = Read(inBufferForPackageSize, i, 4 - i);
			if (num == 0)
			{
				if (i == 0)
				{
					return false;
				}
				throw new Exception(XmlaSR.UnknownServerResponseFormat);
			}
		}
		dataSizeForRead = (ushort)(inBufferForPackageSize[0] + (inBufferForPackageSize[1] << 8));
		tokenSizeForRead = (ushort)(inBufferForPackageSize[2] + (inBufferForPackageSize[3] << 8));
		return true;
	}
}
