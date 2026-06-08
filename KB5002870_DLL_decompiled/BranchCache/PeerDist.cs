using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace BranchCache;

internal static class PeerDist
{
	private const uint ERROR_SUCCESS = 0u;

	private const uint ERROR_IO_PENDING = 997u;

	private const uint PEERDIST_PUBLICATION_OPTIONS_VERSION_1 = 1u;

	private const uint TIMEOUT = 32768u;

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static uint Startup(uint dwVersionRequested, out PeerDistInstanceSafeHandle hPeerDist)
	{
		uint dwSupportedVersion;
		return NativeMethods.PeerDistStartup(dwVersionRequested, out hPeerDist, out dwSupportedVersion);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static uint Shutdown(PeerDistInstanceSafeHandle hPeerDist)
	{
		return NativeMethods.PeerDistShutdown(hPeerDist);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static uint GetStatus(PeerDistInstanceSafeHandle hPeerDist, out PeerDistStatus peerDistStatus)
	{
		uint peerDistStatus2;
		uint result = NativeMethods.PeerDistGetStatus(hPeerDist, out peerDistStatus2);
		peerDistStatus = (PeerDistStatus)peerDistStatus2;
		return result;
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static uint ServerPublishStream(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier, ulong cbContentLength, ref peerdist_publication_options_tag puboptions, IntPtr hCompletionPort, UIntPtr ulCompletionKey, out UIntPtr hStream)
	{
		return NativeMethods.PeerDistServerPublishStream(hPeerDist, cbContentIdentifier, contentIdentifier, cbContentLength, puboptions, hCompletionPort, ulCompletionKey, out hStream);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public unsafe static uint ServerPublishAddToStream(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, uint numberOfBytes, void* pBuffer, NativeOverlapped* pNativeOverlapped)
	{
		return NativeMethods.PeerDistServerPublishAddToStream(hPeerDist, hStream, numberOfBytes, pBuffer, pNativeOverlapped);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static uint ServerCloseStreamHandle(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream)
	{
		return NativeMethods.PeerDistServerCloseStreamHandle(hPeerDist, hStream);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public unsafe static uint ServerPublishAddToStreamAndWaitForIoCompletion(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, byte[] buffer, uint numberOfBytes, IntPtr hCompletionPort)
	{
		Overlapped overlapped = new Overlapped();
		NativeOverlapped* ptr = overlapped.Pack(ServerPublishStreamCompletionCallback, null);
		try
		{
			fixed (IntPtr* pBuffer = buffer)
			{
				uint dwErr = ServerPublishAddToStream(hPeerDist, hStream, numberOfBytes, pBuffer, ptr);
				uint countOfIoBytes;
				return ServerWaitForIoCompletionAndReturnResult(dwErr, hCompletionPort, out countOfIoBytes);
			}
		}
		finally
		{
			Overlapped.Free(ptr);
		}
	}

	private unsafe static uint ServerWaitForIoCompletionAndReturnResult(uint dwErr, IntPtr hCompletionPort, out uint countOfIoBytes)
	{
		countOfIoBytes = 0u;
		if (dwErr != 0 && 997 != dwErr)
		{
			return dwErr;
		}
		dwErr = ((!NativeMethods.GetQueuedCompletionStatus(hCompletionPort, out countOfIoBytes, out var _, out var lpOverlapped, 32768u) || lpOverlapped == null) ? ((uint)Marshal.GetLastWin32Error()) : ((lpOverlapped->InternalLow.ToInt32() != 0) ? ((uint)lpOverlapped->InternalLow.ToInt32()) : 0u));
		return dwErr;
	}

	private unsafe static void ServerPublishStreamCompletionCallback(uint errorCode, uint numBytes, NativeOverlapped* pOverlap)
	{
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public unsafe static uint ServerPublishCompleteStream(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, NativeOverlapped* pNativeOverlapped)
	{
		return NativeMethods.PeerDistServerPublishCompleteStream(hPeerDist, hStream, pNativeOverlapped);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public unsafe static uint ServerPublishCompleteStreamAndWaitForIoCompletion(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hStream, IntPtr hCompletionPort)
	{
		Overlapped overlapped = new Overlapped();
		NativeOverlapped* ptr = overlapped.Pack(ServerPublishStreamCompletionCallback, null);
		try
		{
			uint dwErr = ServerPublishCompleteStream(hPeerDist, hStream, ptr);
			uint countOfIoBytes;
			return ServerWaitForIoCompletionAndReturnResult(dwErr, hCompletionPort, out countOfIoBytes);
		}
		finally
		{
			Overlapped.Free(ptr);
		}
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static uint ServerOpenContentInformation(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier, ulong contentOffset, ulong cbContentLength, IntPtr hCompletionPort, UIntPtr ulCompletionKey, out UIntPtr hContentInfo)
	{
		return NativeMethods.PeerDistServerOpenContentInformation(hPeerDist, cbContentIdentifier, contentIdentifier, contentOffset, cbContentLength, hCompletionPort, ulCompletionKey, out hContentInfo);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public unsafe static uint ServerRetrieveContentInformation(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo, uint cbBufferMax, void* pBuffer, NativeOverlapped* pNativeOverlapped)
	{
		return NativeMethods.PeerDistServerRetrieveContentInformation(hPeerDist, hContentInfo, cbBufferMax, pBuffer, pNativeOverlapped);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public unsafe static uint ServerRetrieveContentInformationAndWaitForIoCompletion(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo, byte[] buffer, uint cbBufferMax, IntPtr hCompletionPort, out uint bytesRead)
	{
		Overlapped overlapped = new Overlapped();
		NativeOverlapped* ptr = overlapped.Pack(ServerPublishStreamCompletionCallback, null);
		bytesRead = 0u;
		try
		{
			fixed (IntPtr* pBuffer = buffer)
			{
				uint dwErr = ServerRetrieveContentInformation(hPeerDist, hContentInfo, cbBufferMax, pBuffer, ptr);
				return ServerWaitForIoCompletionAndReturnResult(dwErr, hCompletionPort, out bytesRead);
			}
		}
		finally
		{
			Overlapped.Free(ptr);
		}
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static uint ServerCloseContentInformation(PeerDistInstanceSafeHandle hPeerDist, UIntPtr hContentInfo)
	{
		return NativeMethods.PeerDistServerCloseContentInformation(hPeerDist, hContentInfo);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static uint ServerUnpublish(PeerDistInstanceSafeHandle hPeerDist, uint cbContentIdentifier, byte[] contentIdentifier)
	{
		return NativeMethods.PeerDistServerUnpublish(hPeerDist, cbContentIdentifier, contentIdentifier);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static IntPtr CreateCompletionPort(IntPtr fileHandle, IntPtr existingCompletionPort, UIntPtr completionKey, uint numberOfConcurrentThreads)
	{
		return NativeMethods.CreateIoCompletionPort(fileHandle, existingCompletionPort, completionKey, numberOfConcurrentThreads);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public static bool CloseCompletionPort(IntPtr hCompletionPort)
	{
		return NativeMethods.CloseHandle(hCompletionPort);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public unsafe static bool GetCompletionStatus(IntPtr completionPort, out uint lpNumberOfBytes, out UIntPtr lpCompletionKey, out NativeOverlapped* lpOverlapped, uint dwMilliseconds)
	{
		return NativeMethods.GetQueuedCompletionStatus(completionPort, out lpNumberOfBytes, out lpCompletionKey, out lpOverlapped, dwMilliseconds);
	}
}
