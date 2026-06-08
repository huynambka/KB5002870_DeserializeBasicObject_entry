using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedStreamBufferOnNativeMemory : SPCoordinatedStreamBuffer
{
	private const int E_INVALIDARG = -2147024809;

	private SPCoordinatedNativeBufferStream m_cnbs;

	internal unsafe SPCoordinatedStreamBufferOnNativeMemory(byte* data, int cb)
		: base(cb)
	{
		m_cnbs = new SPCoordinatedNativeBufferStream((IntPtr)data, cb);
	}

	public override void SetLength(long length)
	{
		throw new InvalidOperationException();
	}

	[PreserveSig]
	public unsafe override int FillAtOffsetFromIntPtr(long offset, byte* data, uint length)
	{
		return -2147024809;
	}

	public override void FillAtOffsetFromByteArray(long offset, byte[] rgb, int length, int rgbOffset)
	{
		throw new InvalidOperationException();
	}

	public override void FillFromChunkedByteArray(SPChunkedArray<byte> chunkedarr)
	{
		throw new InvalidOperationException();
	}

	public override Stream GetStream()
	{
		return m_cnbs;
	}

	public override ILockBytes GetLockBytes()
	{
		return m_cnbs.GetLockBytes();
	}
}
