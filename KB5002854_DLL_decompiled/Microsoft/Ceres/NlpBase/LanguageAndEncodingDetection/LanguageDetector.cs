namespace Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;

public static class LanguageDetector
{
	public static string[] IdentifyLanguage(byte[] inputText, int byteLength, string languageHint, short verbosity, out string log)
	{
		return LanguageAndEncodingDetectionService.Instance.IdentifyLanguage(inputText, byteLength, languageHint, verbosity, out log);
	}

	public static string[] IdentifyLanguage(byte[] inputText, int byteLength, string languageHint)
	{
		string log;
		return LanguageAndEncodingDetectionService.Instance.IdentifyLanguage(inputText, byteLength, languageHint, 0, out log);
	}

	public static string[] IdentifyLanguage(byte[] inputText, int byteLength)
	{
		return IdentifyLanguage(inputText, byteLength, string.Empty);
	}
}
