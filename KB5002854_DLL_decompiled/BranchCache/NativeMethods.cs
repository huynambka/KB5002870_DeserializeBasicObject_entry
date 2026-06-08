using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace BranchCache;

internal static class NativeMethods
{
	[DllImport("PeerDist.dll")]
	internal static extern uint PeerDistStartup(uint dwVersionRequested, out PeerDistInstanceSafeHandle hPeerDist, out uint dwSupportedVersion);

	[DllImport("PeerDist.dll")]
	internal static extern uint PeerDistShutdown(PeerDistInstanceSafeHandle hPeerDist);

	[DllImport("PeerDist.dll")]
	internal static extern uint PeerDistGetStatus(PeerDistInstanceSafeHandle hPeerDist, out uint peerDistStatus);

	[DllImport("PeerDist.dll")]
	internal static extern uint PeerDistServerPublishStream(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier, ulong cbContentLength, [In][MarshalAs(UnmanagedType.LPStruct)] peerdist_publication_options_tag puboptions, IntPtr hCompletionPort, UIntPtr ulCompletionKey, out UIntPtr hStream);

	[DllImport("PeerDist.dll")]
	internal unsafe static extern uint PeerDistServerPublishAddToStream(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, uint numberOfBytes, void* pBuffer, NativeOverlapped* pNativeOverlapped);

	[DllImport("PeerDist.dll")]
	internal static extern uint PeerDistServerCloseStreamHandle(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream);

	[DllImport("PeerDist.dll")]
	internal unsafe static extern uint PeerDistServerPublishCompleteStream(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, NativeOverlapped* pNativeOverlapped);

	[DllImport("PeerDist.dll")]
	internal static extern uint PeerDistServerOpenContentInformation(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier, ulong contentOffset, ulong cbContentLength, IntPtr hCompletionPort, UIntPtr ulCompletionKey, out UIntPtr hContentInfo);

	[DllImport("PeerDist.dll")]
	internal unsafe static extern uint PeerDistServerRetrieveContentInformation(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo, uint cbBufferMax, void* pBuffer, NativeOverlapped* pNativeOverlapped);

	[DllImport("PeerDist.dll")]
	internal static extern uint PeerDistServerCloseContentInformation(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo);

	[DllImport("PeerDist.dll")]
	internal static extern uint PeerDistServerUnpublish(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern IntPtr CreateIoCompletionPort(IntPtr fileHandle, IntPtr existingCompletionPort, UIntPtr completionKey, uint numberOfConcurrentThreads);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CloseHandle(IntPtr hObject);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal unsafe static extern bool GetQueuedCompletionStatus(IntPtr completionPort, out uint lpNumberOfBytes, out UIntPtr lpCompletionKey, out NativeOverlapped* lpOverlapped, uint dwMilliseconds);
}
