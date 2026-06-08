namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal struct ExtractedDate
{
	internal short year;

	internal short month;

	internal short day;

	internal static int Compare(ExtractedDate d1, ExtractedDate d2)
	{
		if (d1.year > d2.year)
		{
			return 1;
		}
		if (d1.year < d2.year)
		{
			return -1;
		}
		if (d1.month > d2.month)
		{
			return 1;
		}
		if (d1.month < d2.month)
		{
			return -1;
		}
		if (d1.day > d2.day)
		{
			return 1;
		}
		if (d1.day < d2.day)
		{
			return -1;
		}
		return 0;
	}
}
