using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.Transformers;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class VerbatimLookUp
{
	private readonly IStringDictionary dictionary;

	private readonly ITransformer transformer;

	public VerbatimLookUp(AssemblyName dictionaryName)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		dictionary = DictionaryLoader.Instance.Get(dictionaryName);
		transformer = TransformerFactory.Instance.Get(dictionary.Properties.Transformation);
	}

	public IEnumerable<KeyValuePair<string, string>> LookUp(string key, IDictionary<string, string> metaData, QueryCompletion.CompletionFilterInfo filterInfo)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(4794583u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "VerbatimLookup: Checking timestamp of prefetch source: {0} against filter: {1}", new object[2]
			{
				this.dictionary.Properties.CreationTime,
				filterInfo.Timestamp
			});
		}
		if (filterInfo.Timestamp > this.dictionary.Properties.CreationTime)
		{
			return Enumerable.Empty<KeyValuePair<string, string>>();
		}
		Dictionary<string, string> dictionary = metaData.ToDictionary((KeyValuePair<string, string> pair) => pair.Key, (KeyValuePair<string, string> pair) => transformer.Normalize(pair.Value));
		IReadOnlyDictionary<string, string> metaData2 = new Dictionary<string, string>(dictionary);
		key = transformer.Normalize(key);
		this.dictionary.TryGetValue(key, metaData2, out var value);
		if (value != null)
		{
			DictionaryMatch val = value.FirstOrDefault();
			if (val != null)
			{
				return val.Attributes;
			}
		}
		return Enumerable.Empty<KeyValuePair<string, string>>();
	}
}
