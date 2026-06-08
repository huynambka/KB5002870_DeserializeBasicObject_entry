using System;

namespace Microsoft.Ceres.SearchCore.GraphServer.Operations;

[Serializable]
public class Checkpoint
{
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

	public Checkpoint(long generationId)
	{
		_003Cbacking_store_003EGenerationId = generationId;
	}
}
