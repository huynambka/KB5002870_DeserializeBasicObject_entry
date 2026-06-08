using System;
using System.Collections.Generic;
using System.ServiceModel.Channels;

namespace Cobalt;

public sealed class ReusableBuffer : IDisposable
{
	public const int DefaultMaxPoolSize = 50;

	public const int DefaultBufferSizeInBytes = 8388608;

	public const int WcfMemoryBufferSize = 80000;

	public const int MaxWcfPoolBuffers = 20;

	private bool _allocatedUsingWcf;

	private static readonly Stack<byte[]> BufferStackPool;

	private static volatile int _countOfInUseBuffers;

	private static volatile int _highWaterMark;

	private bool _isDisposed;

	private static readonly Lazy<BufferManager> WcfBufferManager;

	public byte[] Buffer { get; private set; }

	public static int AvailableBuffers => BufferStackPool.Count;

	public static int HighWaterMark => _highWaterMark;

	public static int MaxPoolSize { get; private set; }

	public static int BufferSizeInBytes { get; private set; }

	public ReusableBuffer(long? maxRequiredSize = null)
	{
		_isDisposed = false;
		AcquireBuffer(maxRequiredSize);
	}

	public void Dispose()
	{
		if (!_isDisposed)
		{
			ReleaseBuffer();
			_isDisposed = true;
		}
	}

	private void AcquireBuffer(long? maxRequiredSize)
	{
		if (maxRequiredSize.HasValue && maxRequiredSize <= 80000)
		{
			Buffer = WcfBufferManager.Value.TakeBuffer(80000);
			_allocatedUsingWcf = true;
			return;
		}
		bool flag = false;
		int num = 0;
		checked
		{
			lock (BufferStackPool)
			{
				if (BufferStackPool.Count == 0)
				{
					Buffer = new byte[BufferSizeInBytes];
					num = BufferStackPool.Count + _countOfInUseBuffers;
					if (num > _highWaterMark)
					{
						_highWaterMark = num;
						flag = true;
					}
				}
				else
				{
					Buffer = BufferStackPool.Pop();
				}
				_countOfInUseBuffers++;
			}
			if (flag)
			{
				Log.WriteTag(22102991u, ComponentId.Memory, Log.Level.Info, "ReusableBuffer: New high watermark: {0}", num);
			}
		}
	}

	private void ReleaseBuffer()
	{
		if (_allocatedUsingWcf)
		{
			WcfBufferManager.Value.ReturnBuffer(Buffer);
			Buffer = null;
			return;
		}
		Array.Clear(Buffer, 0, Buffer.Length);
		bool flag = false;
		int num = 0;
		checked
		{
			lock (BufferStackPool)
			{
				if (BufferStackPool.Count < MaxPoolSize)
				{
					BufferStackPool.Push(Buffer);
					flag = true;
					num = BufferStackPool.Count;
				}
				Buffer = null;
				_countOfInUseBuffers--;
			}
			if (flag)
			{
				Log.WriteTag(22102992u, ComponentId.Memory, Log.Level.VerboseEx, "ReusableBuffer: Pushed released buffer back on to stack. AvailableBuffers {0}", num);
			}
			else
			{
				Log.WriteTag(22102993u, ComponentId.Memory, Log.Level.VerboseEx, "ReusableBuffer: Reached max number of buffers we want to hold on the stack. Buffer will be reclaimed by GC.");
			}
		}
	}

	static ReusableBuffer()
	{
		BufferStackPool = new Stack<byte[]>();
		WcfBufferManager = new Lazy<BufferManager>(() => BufferManager.CreateBufferManager(1600000L, 80000), isThreadSafe: true);
		MaxPoolSize = 50;
		BufferSizeInBytes = 8388608;
		_highWaterMark = 50;
	}
}
