using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using Cobalt.Base.IO;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001135 RID: 4405
	internal static class SPStreamUtils
	{
		// Token: 0x0600B0AA RID: 45226 RVA: 0x00470CFF File Offset: 0x0046EEFF
		public static ILockBytes LockBytesFromStream(Stream s)
		{
			return new LockBytesFromBytes(new BytesFromStream(s));
		}

		// Token: 0x0600B0AB RID: 45227 RVA: 0x00470D0C File Offset: 0x0046EF0C
		public static ILockBytes CreateEmptyLockBytes(long sizeHint)
		{
			SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw(sizeHint);
			spcoordinatedStreamBuffer.SetFullFileFilled();
			return spcoordinatedStreamBuffer.GetLockBytes();
		}

		// Token: 0x0600B0AC RID: 45228 RVA: 0x00470D2C File Offset: 0x0046EF2C
		public static long GetLength(this ILockBytes lockBytes)
		{
			global::System.Runtime.InteropServices.ComTypes.STATSTG statstg;
			lockBytes.Stat(out statstg, (STATFLAG)3);
			return statstg.cbSize;
		}

		// Token: 0x0600B0AD RID: 45229 RVA: 0x00470D4C File Offset: 0x0046EF4C
		internal unsafe static void CopyLockBytes(ILockBytes src, ILockBytes dest)
		{
			byte[] array = new byte[64320];
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			try
			{
				using (SPMonitoredScopeFactory.Create(0U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "CopyLockBytes: Copy"))
				{
					int num = 0;
					uint num2;
					do
					{
						src.ReadAt((long)num, (byte*)(void*)gchandle.AddrOfPinnedObject(), (uint)array.Length, out num2);
						if (num2 > 0U)
						{
							uint num3;
							dest.WriteAt((long)num, (byte*)(void*)gchandle.AddrOfPinnedObject(), num2, out num3);
							num += (int)num3;
						}
					}
					while (num2 > 0U);
				}
			}
			finally
			{
				using (SPMonitoredScopeFactory.Create(0U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "CopyLockBytes: Free buffer"))
				{
					gchandle.Free();
				}
			}
		}
	}
}
