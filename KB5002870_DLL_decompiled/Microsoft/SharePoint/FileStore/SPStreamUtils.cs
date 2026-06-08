using System.IO;
using System.Runtime.InteropServices;
using Cobalt.Base.IO;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal static class SPStreamUtils
{
	public static ILockBytes LockBytesFromStream(Stream s)
	{
		return new LockBytesFromBytes(new BytesFromStream(s));
	}

	public static ILockBytes CreateEmptyLockBytes(long sizeHint)
	{
		SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw(sizeHint);
		sPCoordinatedStreamBuffer.SetFullFileFilled();
		return sPCoordinatedStreamBuffer.GetLockBytes();
	}

	public static long GetLength(this ILockBytes lockBytes)
	{
		lockBytes.Stat(out var pstatstg, (STATFLAG)3);
		return pstatstg.cbSize;
	}

	internal unsafe static void CopyLockBytes(ILockBytes src, ILockBytes dest)
	{
		byte[] array = new byte[64320];
		GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
		try
		{
			using (SPMonitoredScopeFactory.Create(0u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "CopyLockBytes: Copy"))
			{
				int num = 0;
				uint pcbRead;
				do
				{
					src.ReadAt(num, (byte*)(void*)gCHandle.AddrOfPinnedObject(), (uint)array.Length, out pcbRead);
					if (pcbRead != 0)
					{
						dest.WriteAt(num, (byte*)(void*)gCHandle.AddrOfPinnedObject(), pcbRead, out var pcbWritten);
						num += (int)pcbWritten;
					}
				}
				while (pcbRead != 0);
			}
		}
		finally
		{
			using (SPMonitoredScopeFactory.Create(0u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "CopyLockBytes: Free buffer"))
			{
				gCHandle.Free();
			}
		}
	}
}
