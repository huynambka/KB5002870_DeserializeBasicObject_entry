using System;

namespace Microsoft.Ceres.SearchCore.FastServer.Operations;

[Serializable]
public class DocSumT
{
	private byte[] _003Cbacking_store_003EQueryBuffer;

	private byte[] _003Cbacking_store_003ERequestBuffer;

	private long _003Cbacking_store_003EGenerationId;

	private TimeSpan _003Cbacking_store_003ETimeout;

	public TimeSpan Timeout
	{
		get
		{
			return _003Cbacking_store_003ETimeout;
		}
		set
		{
			_003Cbacking_store_003ETimeout = value;
		}
	}

	public long GenerationId
	{
		get
		{
			return _003Cbacking_store_003EGenerationId;
		}
		set
		{
			_003Cbacking_store_003EGenerationId = value;
		}
	}

	public byte[] RequestBuffer
	{
		get
		{
			return _003Cbacking_store_003ERequestBuffer;
		}
		set
		{
			_003Cbacking_store_003ERequestBuffer = value;
		}
	}

	public byte[] QueryBuffer
	{
		get
		{
			return _003Cbacking_store_003EQueryBuffer;
		}
		set
		{
			_003Cbacking_store_003EQueryBuffer = value;
		}
	}

	public DocSumT(byte[] queryBuffer, byte[] requestBuffer, long generationId, TimeSpan timeout)
	{
		_003Cbacking_store_003EQueryBuffer = queryBuffer;
		_003Cbacking_store_003ERequestBuffer = requestBuffer;
		_003Cbacking_store_003EGenerationId = generationId;
		_003Cbacking_store_003ETimeout = timeout;
	}
}
