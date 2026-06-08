using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace BranchCache
{
	// Token: 0x02001FE0 RID: 8160
	internal static class NativeMethods
	{
		// Token: 0x06014198 RID: 82328
		[DllImport("PeerDist.dll")]
		internal static extern uint PeerDistStartup(uint dwVersionRequested, out PeerDistInstanceSafeHandle hPeerDist, out uint dwSupportedVersion);

		// Token: 0x06014199 RID: 82329
		[DllImport("PeerDist.dll")]
		internal static extern uint PeerDistShutdown(PeerDistInstanceSafeHandle hPeerDist);

		// Token: 0x0601419A RID: 82330
		[DllImport("PeerDist.dll")]
		internal static extern uint PeerDistGetStatus(PeerDistInstanceSafeHandle hPeerDist, out uint peerDistStatus);

		// Token: 0x0601419B RID: 82331
		[DllImport("PeerDist.dll")]
		internal static extern uint PeerDistServerPublishStream(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier, ulong cbContentLength, [MarshalAs(UnmanagedType.LPStruct)] [In] peerdist_publication_options_tag puboptions, IntPtr hCompletionPort, UIntPtr ulCompletionKey, out UIntPtr hStream);

		// Token: 0x0601419C RID: 82332
		[DllImport("PeerDist.dll")]
		internal unsafe static extern uint PeerDistServerPublishAddToStream(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, uint numberOfBytes, void* pBuffer, NativeOverlapped* pNativeOverlapped);

		// Token: 0x0601419D RID: 82333
		[DllImport("PeerDist.dll")]
		internal static extern uint PeerDistServerCloseStreamHandle(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream);

		// Token: 0x0601419E RID: 82334
		[DllImport("PeerDist.dll")]
		internal unsafe static extern uint PeerDistServerPublishCompleteStream(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, NativeOverlapped* pNativeOverlapped);

		// Token: 0x0601419F RID: 82335
		[DllImport("PeerDist.dll")]
		internal static extern uint PeerDistServerOpenContentInformation(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier, ulong contentOffset, ulong cbContentLength, IntPtr hCompletionPort, UIntPtr ulCompletionKey, out UIntPtr hContentInfo);

		// Token: 0x060141A0 RID: 82336
		[DllImport("PeerDist.dll")]
		internal unsafe static extern uint PeerDistServerRetrieveContentInformation(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo, uint cbBufferMax, void* pBuffer, NativeOverlapped* pNativeOverlapped);

		// Token: 0x060141A1 RID: 82337
		[DllImport("PeerDist.dll")]
		internal static extern uint PeerDistServerCloseContentInformation(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo);

		// Token: 0x060141A2 RID: 82338
		[DllImport("PeerDist.dll")]
		internal static extern uint PeerDistServerUnpublish(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier);

		// Token: 0x060141A3 RID: 82339
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern IntPtr CreateIoCompletionPort(IntPtr fileHandle, IntPtr existingCompletionPort, UIntPtr completionKey, uint numberOfConcurrentThreads);

		// Token: 0x060141A4 RID: 82340
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool CloseHandle(IntPtr hObject);

		// Token: 0x060141A5 RID: 82341
		[DllImport("kernel32.dll", SetLastError = true)]
		internal unsafe static extern bool GetQueuedCompletionStatus(IntPtr completionPort, out uint lpNumberOfBytes, out UIntPtr lpCompletionKey, out NativeOverlapped* lpOverlapped, uint dwMilliseconds);
	}
}
