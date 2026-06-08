using System;

namespace Microsoft.Ceres.SearchCore.FastServer.Operations;

[Serializable]
public class CommitGeneration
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

	public CommitGeneration(long generationId)
	{
		_003Cbacking_store_003EGenerationId = generationId;
	}
}
