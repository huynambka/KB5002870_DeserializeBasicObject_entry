using System;
using System.IO;
using System.Text;
using System.Threading;

namespace BranchCache;

internal class HashGenerator : IDisposable
{
	private const uint ERROR_SUCCESS = 0u;

	private const uint ERROR_GENERICFAILURE = 1u;

	private const uint ERROR_ACCESS_DENIED = 5u;

	private const uint ERROR_IO_PENDING = 997u;

	private const uint PEERDIST_PUBLICATION_OPTIONS_VERSION_1 = 1u;

	private const uint PEERDIST_ERROR_NO_MORE = 4053u;

	private bool _disposed;

	private bool _fActiveInstance;

	private bool _fPeerDistStartupThrow;

	private PeerDistInstanceSafeHandle _hPeerDistInstance;

	private long _minBytesToHash;

	private long _maxHashSize;

	private byte[] _readBuffer;

	public HashGenerator()
	{
		_minBytesToHash = 1024L;
		_maxHashSize = 1126400L;
	}

	public HashGenerator(long minBytesToHash)
	{
		_minBytesToHash = 1024L;
		_maxHashSize = 1126400L;
		if (minBytesToHash > 256)
		{
			_minBytesToHash = minBytesToHash;
		}
	}

	private bool FEnsurePeerDistInstance()
	{
		if (_fActiveInstance)
		{
			return true;
		}
		if (_fPeerDistStartupThrow)
		{
			return false;
		}
		try
		{
			if (PeerDist.Startup(1u, out _hPeerDistInstance) == 0)
			{
				_fActiveInstance = true;
			}
		}
		catch (Exception)
		{
			_fPeerDistStartupThrow = true;
		}
		return _fActiveInstance;
	}

	private void EnsureBuffer()
	{
		if (_readBuffer == null)
		{
			_readBuffer = new byte[65536];
		}
	}

	public PeerDistStatus GetHashingStatus()
	{
		if (!FEnsurePeerDistInstance())
		{
			return PeerDistStatus.PEERDIST_STATUS_DISABLED;
		}
		PeerDistStatus peerDistStatus;
		uint status = PeerDist.GetStatus(_hPeerDistInstance, out peerDistStatus);
		if (status == 0 && PeerDistStatus.PEERDIST_STATUS_AVAILABLE == peerDistStatus)
		{
			return peerDistStatus;
		}
		Dispose();
		return status switch
		{
			0u => peerDistStatus, 
			5u => PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE, 
			_ => PeerDistStatus.PEERDIST_STATUS_DISABLED, 
		};
	}

	public bool GenerateHashForData(Stream inputStream, Stream outputHashStream)
	{
		if (!FEnsurePeerDistInstance())
		{
			return false;
		}
		outputHashStream.SetLength(0L);
		if (inputStream.Length < _minBytesToHash)
		{
			return false;
		}
		int managedThreadId = Thread.CurrentThread.ManagedThreadId;
		UIntPtr uIntPtr = (UIntPtr)(ulong)managedThreadId;
		IntPtr fileHandle = (IntPtr)(-1);
		IntPtr intPtr = PeerDist.CreateCompletionPort(fileHandle, IntPtr.Zero, uIntPtr, 0u);
		if (intPtr == IntPtr.Zero)
		{
			return true;
		}
		UIntPtr hStream = UIntPtr.Zero;
		uint num = 0u;
		try
		{
			byte[] array = BitConverter.GetBytes(managedThreadId);
			byte[] bytes = Encoding.ASCII.GetBytes("BranchCacheCID00");
			int num2 = array.Length;
			Array.Resize(ref array, num2 + bytes.Length);
			Buffer.BlockCopy(bytes, 0, array, num2, bytes.Length);
			bool flag = false;
			peerdist_publication_options_tag puboptions = new peerdist_publication_options_tag();
			puboptions.dwVersion = 1;
			EnsureBuffer();
			num = PeerDist.ServerPublishStream(_hPeerDistInstance, (uint)array.Length, array, (ulong)inputStream.Length, ref puboptions, intPtr, uIntPtr, out hStream);
			flag = true;
			if (num == 0)
			{
				inputStream.Seek(0L, SeekOrigin.Begin);
				do
				{
					uint num3 = (uint)inputStream.Read(_readBuffer, 0, _readBuffer.Length);
					if (num3 == 0)
					{
						num = 0u;
						break;
					}
					num = PeerDist.ServerPublishAddToStreamAndWaitForIoCompletion(_hPeerDistInstance, hStream, _readBuffer, num3, intPtr);
				}
				while (num == 0 || num == 997);
			}
			if (num == 0)
			{
				num = PeerDist.ServerPublishCompleteStreamAndWaitForIoCompletion(_hPeerDistInstance, hStream, intPtr);
			}
			if (num == 0)
			{
				UIntPtr hContentInfo = UIntPtr.Zero;
				num = PeerDist.ServerOpenContentInformation(_hPeerDistInstance, (uint)array.Length, array, 0uL, 0uL, intPtr, uIntPtr, out hContentInfo);
				if (num == 0)
				{
					while (true)
					{
						num = PeerDist.ServerRetrieveContentInformationAndWaitForIoCompletion(_hPeerDistInstance, hContentInfo, _readBuffer, (uint)_readBuffer.Length, intPtr, out var bytesRead);
						switch (num)
						{
						case 4053u:
							num = 0u;
							break;
						case 0u:
							if (outputHashStream.Length <= _maxHashSize)
							{
								goto IL_01b3;
							}
							num = 1u;
							break;
						}
						break;
						IL_01b3:
						outputHashStream.Write(_readBuffer, 0, (int)bytesRead);
					}
					if (hContentInfo != UIntPtr.Zero)
					{
						PeerDist.ServerCloseContentInformation(_hPeerDistInstance, hContentInfo);
					}
				}
			}
			if (flag)
			{
				num = PeerDist.ServerUnpublish(_hPeerDistInstance, (uint)array.Length, array);
			}
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				PeerDist.CloseCompletionPort(intPtr);
			}
			if (hStream != UIntPtr.Zero)
			{
				PeerDist.ServerCloseStreamHandle(_hPeerDistInstance, hStream);
			}
		}
		if (num == 0)
		{
			return outputHashStream.Length > 0;
		}
		return false;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (_fActiveInstance)
			{
				PeerDist.Shutdown(_hPeerDistInstance);
				_hPeerDistInstance.SetHandleAsInvalid();
				_fActiveInstance = false;
			}
			_disposed = true;
		}
	}
}
