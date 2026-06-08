using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace BranchCache
{
	// Token: 0x02001FE1 RID: 8161
	internal static class PeerDist
	{
		// Token: 0x060141A6 RID: 82342 RVA: 0x007C8048 File Offset: 0x007C6248
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static uint Startup(uint dwVersionRequested, out PeerDistInstanceSafeHandle hPeerDist)
		{
			uint num;
			return NativeMethods.PeerDistStartup(dwVersionRequested, out hPeerDist, out num);
		}

		// Token: 0x060141A7 RID: 82343 RVA: 0x007C805E File Offset: 0x007C625E
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static uint Shutdown(PeerDistInstanceSafeHandle hPeerDist)
		{
			return NativeMethods.PeerDistShutdown(hPeerDist);
		}

		// Token: 0x060141A8 RID: 82344 RVA: 0x007C8068 File Offset: 0x007C6268
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static uint GetStatus(PeerDistInstanceSafeHandle hPeerDist, out PeerDistStatus peerDistStatus)
		{
			uint num2;
			uint num = NativeMethods.PeerDistGetStatus(hPeerDist, out num2);
			peerDistStatus = (PeerDistStatus)num2;
			return num;
		}

		// Token: 0x060141A9 RID: 82345 RVA: 0x007C8082 File Offset: 0x007C6282
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static uint ServerPublishStream(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier, ulong cbContentLength, ref peerdist_publication_options_tag puboptions, IntPtr hCompletionPort, UIntPtr ulCompletionKey, out UIntPtr hStream)
		{
			return NativeMethods.PeerDistServerPublishStream(hPeerDist, cbContentIdentifier, contentIdentifier, cbContentLength, puboptions, hCompletionPort, ulCompletionKey, out hStream);
		}

		// Token: 0x060141AA RID: 82346 RVA: 0x007C8096 File Offset: 0x007C6296
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public unsafe static uint ServerPublishAddToStream(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, uint numberOfBytes, void* pBuffer, NativeOverlapped* pNativeOverlapped)
		{
			return NativeMethods.PeerDistServerPublishAddToStream(hPeerDist, hStream, numberOfBytes, pBuffer, pNativeOverlapped);
		}

		// Token: 0x060141AB RID: 82347 RVA: 0x007C80A3 File Offset: 0x007C62A3
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static uint ServerCloseStreamHandle(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream)
		{
			return NativeMethods.PeerDistServerCloseStreamHandle(hPeerDist, hStream);
		}

		// Token: 0x060141AC RID: 82348 RVA: 0x007C80AC File Offset: 0x007C62AC
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public unsafe static uint ServerPublishAddToStreamAndWaitForIoCompletion(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, byte[] buffer, uint numberOfBytes, IntPtr hCompletionPort)
		{
			Overlapped overlapped = new Overlapped();
			NativeOverlapped* ptr = overlapped.Pack(new IOCompletionCallback(PeerDist.ServerPublishStreamCompletionCallback), null);
			uint num;
			try
			{
				try
				{
					fixed (IntPtr* ptr2 = buffer)
					{
						num = PeerDist.ServerPublishAddToStream(hPeerDist, hStream, numberOfBytes, (void*)ptr2, ptr);
						uint num2;
						num = PeerDist.ServerWaitForIoCompletionAndReturnResult(num, hCompletionPort, out num2);
					}
				}
				finally
				{
					IntPtr* ptr2 = null;
				}
			}
			finally
			{
				Overlapped.Free(ptr);
			}
			return num;
		}

		// Token: 0x060141AD RID: 82349 RVA: 0x007C8130 File Offset: 0x007C6330
		private unsafe static uint ServerWaitForIoCompletionAndReturnResult(uint dwErr, IntPtr hCompletionPort, out uint countOfIoBytes)
		{
			countOfIoBytes = 0U;
			if (dwErr != 0U && 997U != dwErr)
			{
				return dwErr;
			}
			UIntPtr uintPtr;
			NativeOverlapped* ptr;
			bool queuedCompletionStatus = NativeMethods.GetQueuedCompletionStatus(hCompletionPort, out countOfIoBytes, out uintPtr, out ptr, 32768U);
			if (!queuedCompletionStatus || ptr == null)
			{
				dwErr = (uint)Marshal.GetLastWin32Error();
			}
			else if (ptr->InternalLow.ToInt32() != 0)
			{
				dwErr = (uint)ptr->InternalLow.ToInt32();
			}
			else
			{
				dwErr = 0U;
			}
			return dwErr;
		}

		// Token: 0x060141AE RID: 82350 RVA: 0x007C818F File Offset: 0x007C638F
		private unsafe static void ServerPublishStreamCompletionCallback(uint errorCode, uint numBytes, NativeOverlapped* pOverlap)
		{
		}

		// Token: 0x060141AF RID: 82351 RVA: 0x007C8191 File Offset: 0x007C6391
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public unsafe static uint ServerPublishCompleteStream(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, NativeOverlapped* pNativeOverlapped)
		{
			return NativeMethods.PeerDistServerPublishCompleteStream(hPeerDist, hStream, pNativeOverlapped);
		}

		// Token: 0x060141B0 RID: 82352 RVA: 0x007C819C File Offset: 0x007C639C
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public unsafe static uint ServerPublishCompleteStreamAndWaitForIoCompletion(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, IntPtr hCompletionPort)
		{
			Overlapped overlapped = new Overlapped();
			NativeOverlapped* ptr = overlapped.Pack(new IOCompletionCallback(PeerDist.ServerPublishStreamCompletionCallback), null);
			uint num;
			try
			{
				num = PeerDist.ServerPublishCompleteStream(hPeerDist, hStream, ptr);
				uint num2;
				num = PeerDist.ServerWaitForIoCompletionAndReturnResult(num, hCompletionPort, out num2);
			}
			finally
			{
				Overlapped.Free(ptr);
			}
			return num;
		}

		// Token: 0x060141B1 RID: 82353 RVA: 0x007C81F0 File Offset: 0x007C63F0
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static uint ServerOpenContentInformation(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier, ulong contentOffset, ulong cbContentLength, IntPtr hCompletionPort, UIntPtr ulCompletionKey, out UIntPtr hContentInfo)
		{
			return NativeMethods.PeerDistServerOpenContentInformation(hPeerDist, cbContentIdentifier, contentIdentifier, contentOffset, cbContentLength, hCompletionPort, ulCompletionKey, out hContentInfo);
		}

		// Token: 0x060141B2 RID: 82354 RVA: 0x007C8203 File Offset: 0x007C6403
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public unsafe static uint ServerRetrieveContentInformation(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo, uint cbBufferMax, void* pBuffer, NativeOverlapped* pNativeOverlapped)
		{
			return NativeMethods.PeerDistServerRetrieveContentInformation(hPeerDist, hContentInfo, cbBufferMax, pBuffer, pNativeOverlapped);
		}

		// Token: 0x060141B3 RID: 82355 RVA: 0x007C8210 File Offset: 0x007C6410
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public unsafe static uint ServerRetrieveContentInformationAndWaitForIoCompletion(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo, byte[] buffer, uint cbBufferMax, IntPtr hCompletionPort, out uint bytesRead)
		{
			Overlapped overlapped = new Overlapped();
			NativeOverlapped* ptr = overlapped.Pack(new IOCompletionCallback(PeerDist.ServerPublishStreamCompletionCallback), null);
			bytesRead = 0U;
			uint num;
			try
			{
				try
				{
					fixed (IntPtr* ptr2 = buffer)
					{
						num = PeerDist.ServerRetrieveContentInformation(hPeerDist, hContentInfo, cbBufferMax, (void*)ptr2, ptr);
						num = PeerDist.ServerWaitForIoCompletionAndReturnResult(num, hCompletionPort, out bytesRead);
					}
				}
				finally
				{
					IntPtr* ptr2 = null;
				}
			}
			finally
			{
				Overlapped.Free(ptr);
			}
			return num;
		}

		// Token: 0x060141B4 RID: 82356 RVA: 0x007C8298 File Offset: 0x007C6498
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static uint ServerCloseContentInformation(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo)
		{
			return NativeMethods.PeerDistServerCloseContentInformation(hPeerDist, hContentInfo);
		}

		// Token: 0x060141B5 RID: 82357 RVA: 0x007C82A1 File Offset: 0x007C64A1
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static uint ServerUnpublish(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier)
		{
			return NativeMethods.PeerDistServerUnpublish(hPeerDist, cbContentIdentifier, contentIdentifier);
		}

		// Token: 0x060141B6 RID: 82358 RVA: 0x007C82AB File Offset: 0x007C64AB
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static IntPtr CreateCompletionPort(IntPtr fileHandle, IntPtr existingCompletionPort, UIntPtr completionKey, uint numberOfConcurrentThreads)
		{
			return NativeMethods.CreateIoCompletionPort(fileHandle, existingCompletionPort, completionKey, numberOfConcurrentThreads);
		}

		// Token: 0x060141B7 RID: 82359 RVA: 0x007C82B6 File Offset: 0x007C64B6
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static bool CloseCompletionPort(IntPtr hCompletionPort)
		{
			return NativeMethods.CloseHandle(hCompletionPort);
		}

		// Token: 0x060141B8 RID: 82360 RVA: 0x007C82BE File Offset: 0x007C64BE
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public unsafe static bool GetCompletionStatus(IntPtr completionPort, out uint lpNumberOfBytes, out UIntPtr lpCompletionKey, out NativeOverlapped* lpOverlapped, uint dwMilliseconds)
		{
			return NativeMethods.GetQueuedCompletionStatus(completionPort, out lpNumberOfBytes, out lpCompletionKey, out lpOverlapped, dwMilliseconds);
		}

		// Token: 0x0400D297 RID: 53911
		private const uint ERROR_SUCCESS = 0U;

		// Token: 0x0400D298 RID: 53912
		private const uint ERROR_IO_PENDING = 997U;

		// Token: 0x0400D299 RID: 53913
		private const uint PEERDIST_PUBLICATION_OPTIONS_VERSION_1 = 1U;

		// Token: 0x0400D29A RID: 53914
		private const uint TIMEOUT = 32768U;
	}
}
