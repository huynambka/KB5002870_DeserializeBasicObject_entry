using Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression.SecondaryKey;

namespace Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;

public static class PipelineStagesFactory
{
	public static PipelineStage DeserializeStage(int stage)
	{
		if (stage == 1)
		{
			return new SecondaryKeyPrefixConverter();
		}
		return null;
	}

	public static byte SerializeStage(PipelineStages pipelineStage)
	{
		return (byte)pipelineStage;
	}
}
