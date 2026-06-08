using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal interface ISPCoordinatedLockBytesSource : IDisposable
{
	long Length { get; }

	void EnsureOkToRead(SPInterval i);

	void EnsureOkToWrite();

	void Flush();

	void SetLength(long cb);

	ILockBytes GetLockBytes();

	Stream GetStream();

	void RestrictFillInterval(SPInterval i);
}
