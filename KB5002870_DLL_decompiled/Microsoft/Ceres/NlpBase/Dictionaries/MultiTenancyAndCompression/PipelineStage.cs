using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;

namespace Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;

public abstract class PipelineStage
{
	public abstract Encoder GetEncoder(string keyField, IEnumerable<string> secondaryKeyFields);

	public abstract Decoder GetDecoder(INlpResource properties);
}
