using System.Runtime.InteropServices;

namespace System.IO.Compression;

internal class DeflateStreamZStd : Stream
{
	internal struct BufferIndexer
	{
		internal IntPtr dataPtr;

		internal UIntPtr dataLength;

		internal UIntPtr dataPos;
	}

	private const int defaultCompressionLevel = 3;

	public static uint maxBufferSizeAllowed = 81920u;

	private bool _closed;

	private BufferIndexer _inputBufferIndexer = default(BufferIndexer);

	private BufferIndexer _outputBufferIndexer = default(BufferIndexer);

	private Stream _operationStream;

	private byte[] _operationBuffer;

	private bool _leaveOpen;

	private int _compressionLevel;

	private IntPtr _operationContext;

	private CompressionMode _compressionMode;

	private GCHandle _inputGCPin;

	private GCHandle _outputGCPin;

	private int _bytesRead;

	private int _sourceBytesLeft;

	private ZStandardExternals _ZSTD_Runtime;

	private string _version;

	internal string Version => _version;

	public override bool CanRead
	{
		get
		{
			if (_operationStream == null)
			{
				return false;
			}
			if (_compressionMode == CompressionMode.Decompress)
			{
				return _operationStream.CanRead;
			}
			return false;
		}
	}

	public override bool CanSeek => false;

	public override bool CanWrite
	{
		get
		{
			if (_operationStream == null)
			{
				return false;
			}
			if (_compressionMode == CompressionMode.Compress)
			{
				return _operationStream.CanWrite;
			}
			return false;
		}
	}

	public override long Length
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override long Position
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	private DeflateStreamZStd()
	{
	}

	private DeflateStreamZStd(bool usePreviousLibrary)
	{
		if (usePreviousLibrary)
		{
			_ZSTD_Runtime = ZStandardExternalsPrevious.Instance;
		}
		else
		{
			_ZSTD_Runtime = ZStandardExternalsCurrent.Instance;
		}
		_version = _ZSTD_Runtime.ZSTD_versionNumber().ToString();
	}

	public DeflateStreamZStd(Stream inputStream, CompressionMode compressionMode, bool leaveOpen = false, bool usePreviousLibrary = false)
		: this(usePreviousLibrary)
	{
		_leaveOpen = leaveOpen;
		_compressionMode = compressionMode;
		switch (compressionMode)
		{
		case CompressionMode.Decompress:
			InitDecompressionStream(inputStream);
			break;
		case CompressionMode.Compress:
			InitCompressionStream(inputStream, 3);
			break;
		default:
			throw new InvalidOperationException();
		}
	}

	public DeflateStreamZStd(Stream outputStream, int compressionLevel, bool leaveOpen = false, bool usePreviousLibrary = false)
		: this(usePreviousLibrary)
	{
		_compressionMode = CompressionMode.Compress;
		_leaveOpen = leaveOpen;
		InitCompressionStream(outputStream, compressionLevel);
	}

	private void InitCompressionStream(Stream outputStream, int compressionLevel)
	{
		_compressionLevel = compressionLevel;
		_operationStream = outputStream;
		_operationContext = _ZSTD_Runtime.ZSTD_createCStream();
		CheckZStdSuccess(_ZSTD_Runtime.ZSTD_initCStream(_operationContext, _compressionLevel));
		_outputBufferIndexer.dataLength = (UIntPtr)Math.Min(maxBufferSizeAllowed, (uint)_ZSTD_Runtime.ZSTD_CStreamOutSize());
		_inputBufferIndexer.dataLength = (UIntPtr)Math.Min(maxBufferSizeAllowed, (uint)_ZSTD_Runtime.ZSTD_CStreamInSize());
		_operationBuffer = new byte[checked((int)(uint)_outputBufferIndexer.dataLength)];
	}

	private void InitDecompressionStream(Stream inputStream)
	{
		_operationStream = inputStream;
		_operationContext = _ZSTD_Runtime.ZSTD_createDStream();
		CheckZStdSuccess(_ZSTD_Runtime.ZSTD_initDStream(_operationContext));
		_outputBufferIndexer.dataLength = (UIntPtr)Math.Min(maxBufferSizeAllowed, (uint)_ZSTD_Runtime.ZSTD_DStreamOutSize());
		_inputBufferIndexer.dataLength = (UIntPtr)Math.Min(maxBufferSizeAllowed, (uint)_ZSTD_Runtime.ZSTD_DStreamInSize());
		_operationBuffer = new byte[checked((int)(uint)_outputBufferIndexer.dataLength)];
	}

	private void CheckZStdSuccess(UIntPtr returnedValue)
	{
		if (_ZSTD_Runtime.ZSTD_isError(returnedValue) != 0)
		{
			throw new InvalidOperationException(Marshal.PtrToStringAnsi(_ZSTD_Runtime.ZSTD_getErrorName(returnedValue)));
		}
	}

	public override void Close()
	{
		if (!_closed)
		{
			if (_compressionMode == CompressionMode.Compress)
			{
				FlushZStdStream(finalize: true);
				_operationStream.Flush();
				CheckZStdSuccess(_ZSTD_Runtime.ZSTD_freeCStream(_operationContext));
			}
			else
			{
				CheckZStdSuccess(_ZSTD_Runtime.ZSTD_freeDStream(_operationContext));
			}
			if (!_leaveOpen)
			{
				_operationStream.Close();
			}
			_closed = true;
			base.Close();
		}
	}

	public override void Flush()
	{
		FlushZStdStream(finalize: false);
		_operationStream.Flush();
	}

	private void FlushZStdStream(bool finalize)
	{
		checked
		{
			try
			{
				_outputGCPin = GCHandle.Alloc(_operationBuffer, GCHandleType.Pinned);
				_outputBufferIndexer.dataPtr = Marshal.UnsafeAddrOfPinnedArrayElement((Array)_operationBuffer, 0);
				_outputBufferIndexer.dataPos = UIntPtr.Zero;
				CheckZStdSuccess(_ZSTD_Runtime.ZSTD_flushStream(_operationContext, ref _outputBufferIndexer));
				_operationStream.Write(_operationBuffer, 0, (int)(uint)_outputBufferIndexer.dataPos);
				if (finalize)
				{
					_outputBufferIndexer.dataPos = UIntPtr.Zero;
					CheckZStdSuccess(_ZSTD_Runtime.ZSTD_endStream(_operationContext, ref _outputBufferIndexer));
					_operationStream.Write(_operationBuffer, 0, (int)(uint)_outputBufferIndexer.dataPos);
				}
			}
			finally
			{
				_outputGCPin.Free();
			}
		}
	}

	public override int Read(byte[] array, int offset, int count)
	{
		checked
		{
			try
			{
				_inputGCPin = GCHandle.Alloc(array, GCHandleType.Pinned);
				_outputGCPin = GCHandle.Alloc(_operationBuffer, GCHandleType.Pinned);
				while (true)
				{
					if (_sourceBytesLeft <= 0)
					{
						_bytesRead = (_sourceBytesLeft = _operationStream.Read(_operationBuffer, 0, _operationBuffer.Length));
						if (_bytesRead == 0)
						{
							break;
						}
					}
					while (_sourceBytesLeft > 0)
					{
						_inputBufferIndexer.dataPos = UIntPtr.Zero;
						_inputBufferIndexer.dataLength = (UIntPtr)(ulong)_sourceBytesLeft;
						_inputBufferIndexer.dataPtr = Marshal.UnsafeAddrOfPinnedArrayElement((Array)_operationBuffer, _bytesRead - _sourceBytesLeft);
						_outputBufferIndexer.dataPos = UIntPtr.Zero;
						_outputBufferIndexer.dataLength = (UIntPtr)(ulong)count;
						_outputBufferIndexer.dataPtr = Marshal.UnsafeAddrOfPinnedArrayElement((Array)array, offset);
						CheckZStdSuccess(_ZSTD_Runtime.ZSTD_decompressStream(_operationContext, ref _outputBufferIndexer, ref _inputBufferIndexer));
						count -= (int)(uint)_outputBufferIndexer.dataPos;
						_sourceBytesLeft -= (int)(uint)_inputBufferIndexer.dataPos;
						offset += (int)(uint)_outputBufferIndexer.dataPos;
						if (count <= 0)
						{
							return array.Length - count;
						}
					}
				}
				return array.Length - count;
			}
			finally
			{
				_inputGCPin.Free();
				_outputGCPin.Free();
			}
		}
	}

	public override void Write(byte[] array, int offset, int count)
	{
		checked
		{
			try
			{
				_inputGCPin = GCHandle.Alloc(array, GCHandleType.Pinned);
				_outputGCPin = GCHandle.Alloc(_operationBuffer, GCHandleType.Pinned);
				_outputBufferIndexer.dataPtr = Marshal.UnsafeAddrOfPinnedArrayElement((Array)_operationBuffer, 0);
				while (count > 0)
				{
					_outputBufferIndexer.dataPos = UIntPtr.Zero;
					_inputBufferIndexer.dataPos = UIntPtr.Zero;
					_inputBufferIndexer.dataLength = (UIntPtr)(ulong)((count < (int)(uint)_inputBufferIndexer.dataLength) ? count : ((int)(uint)_inputBufferIndexer.dataLength));
					_inputBufferIndexer.dataPtr = Marshal.UnsafeAddrOfPinnedArrayElement((Array)array, offset);
					CheckZStdSuccess(_ZSTD_Runtime.ZSTD_compressStream(_operationContext, ref _outputBufferIndexer, ref _inputBufferIndexer));
					_operationStream.Write(_operationBuffer, 0, (int)(uint)_outputBufferIndexer.dataPos);
					offset += (int)(uint)_inputBufferIndexer.dataPos;
					count -= (int)(uint)_inputBufferIndexer.dataPos;
				}
			}
			finally
			{
				_inputGCPin.Free();
				_outputGCPin.Free();
			}
		}
	}
}
