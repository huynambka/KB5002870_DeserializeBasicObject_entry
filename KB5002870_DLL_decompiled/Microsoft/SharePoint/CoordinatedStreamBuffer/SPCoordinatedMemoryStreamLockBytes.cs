using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedMemoryStreamLockBytes : SPCoordinatedLockBytesBase, ILockBytes, IClose
{
	private SPChunkedStream m_ms;

	internal SPCoordinatedMemoryStreamLockBytes(SPCoordinatedMemoryStream cms)
		: base(cms)
	{
		m_ms = cms;
	}

	internal unsafe override void ReadAtInternal(long offset, byte* data, uint cb, out uint cbRead)
	{
		cbRead = m_ms.ReadAt(offset, data, cb);
	}

	internal unsafe override void WriteAtInternal(long offset, byte* data, uint cb, out uint cbWritten)
	{
		cbWritten = m_ms.WriteAt(offset, data, cb);
	}
}
