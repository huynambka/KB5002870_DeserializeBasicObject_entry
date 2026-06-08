using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal sealed class TermFrequencyParameters
{
	public string IndexSystemName { get; set; }

	public Guid TenantId { get; set; }

	public string FullTextIndex { get; set; }

	public bool ReturnOccurrences { get; set; }

	public IList<string> Terms { get; set; }

	public long MinimumFrequency { get; set; }

	public string StartTerm { get; set; }

	public int MaxCount { get; set; }

	public IDictionary<string, object> ExtendedPropertyBag { get; set; }

	public TermFrequencyParameters(string indexSystem, Guid tenantId, string fullTextIndex, bool returnOccurrences, long minimumFrequency, string startTerm, int maxCount, IDictionary<string, object> extendedPropertyBag)
		: this(indexSystem, tenantId, fullTextIndex, returnOccurrences, null, minimumFrequency, startTerm, maxCount, extendedPropertyBag)
	{
	}

	public TermFrequencyParameters(string indexSystem, Guid tenantId, string fullTextIndex, bool returnOccurrences, IList<string> terms, long minimumFrequency = 0L, string startTerm = null, int maxCount = 0, IDictionary<string, object> extendedPropertyBag = null)
	{
		IndexSystemName = indexSystem;
		TenantId = tenantId;
		FullTextIndex = fullTextIndex;
		ReturnOccurrences = returnOccurrences;
		Terms = terms;
		MinimumFrequency = minimumFrequency;
		StartTerm = startTerm;
		MaxCount = maxCount;
		FullTextIndex = FullTextIndex;
		ExtendedPropertyBag = extendedPropertyBag;
	}
}
