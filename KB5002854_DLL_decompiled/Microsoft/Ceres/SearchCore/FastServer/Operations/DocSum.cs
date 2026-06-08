using System;

namespace Microsoft.Ceres.SearchCore.FastServer.Operations;

[Serializable]
public class DocSum
{
	private byte[] _003Cbacking_store_003EQueryBuffer;

	private byte[] _003Cbacking_store_003ERequestBuffer;

	private long _003Cbacking_store_003EGenerationId;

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

	public DocSum(byte[] queryBuffer, byte[] requestBuffer, long generationId)
	{
		_003Cbacking_store_003EQueryBuffer = queryBuffer;
		_003Cbacking_store_003ERequestBuffer = requestBuffer;
		_003Cbacking_store_003EGenerationId = generationId;
	}
}
