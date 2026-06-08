using System;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class DateExtractorFeature : IComparable
{
	internal int id;

	internal int value;

	internal DateExtractorFeature(int id, int value)
	{
		this.id = id;
		this.value = value;
	}

	public int CompareTo(object obj)
	{
		DateExtractorFeature dateExtractorFeature = obj as DateExtractorFeature;
		return id.CompareTo(dateExtractorFeature.id);
	}
}
