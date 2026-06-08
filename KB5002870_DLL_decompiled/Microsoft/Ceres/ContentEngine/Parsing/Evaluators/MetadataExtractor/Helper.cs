namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal static class Helper
{
	internal static int YearFrom2Digit(int nValue)
	{
		if (nValue < 100)
		{
			nValue = ((nValue >= 30) ? (nValue + 1900) : (nValue + 2000));
		}
		return nValue;
	}
}
