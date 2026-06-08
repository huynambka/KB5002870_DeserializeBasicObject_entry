using System;

namespace Microsoft.Ceres.SearchCore.GraphServer.Operations;

[Serializable]
public class Query
{
	private byte[] _003Cbacking_store_003EQueryBuffer;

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

	public Query(byte[] queryBuffer, long generationId)
	{
		_003Cbacking_store_003EQueryBuffer = queryBuffer;
		_003Cbacking_store_003EGenerationId = generationId;
	}
}
