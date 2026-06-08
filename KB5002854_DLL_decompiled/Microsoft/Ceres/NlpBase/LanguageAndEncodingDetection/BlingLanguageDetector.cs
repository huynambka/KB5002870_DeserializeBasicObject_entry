using System;
using System.Collections.Generic;
using System.Text;
using Bling;

namespace Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;

public static class BlingLanguageDetector
{
	public const int DefaultDefinitiveCount = 1;

	private const int DefaultMaybeCount = 0;

	public static IList<string> IdentifyLanguage(byte[] buffer, int lengthOfBytes, string hint, int numLanguages)
	{
		string text = Encoding.UTF8.GetString(buffer, 0, lengthOfBytes);
		return IdentifyLanguage(text, hint, numLanguages);
	}

	public static IList<string> IdentifyLanguage(string text, string hint, int numLanguages)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		if (numLanguages < 1)
		{
			numLanguages = 1;
		}
		LanguageScore[] array = null;
		LanguageScore[] array2 = null;
		LanguageDetector detector = BlingDetectorService.Instance.Detector;
		LanguageScoreboard val = new LanguageScoreboard();
		try
		{
			if (!string.IsNullOrEmpty(hint))
			{
				Hints val2 = new Hints();
				try
				{
					val2.Country = hint;
					val2.CountryWeight = 1;
					detector.ApplyHints(val, val2);
					detector.Detect(val, text);
					detector.GetResults(ref array, numLanguages, ref array2, 0, val, val2);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			else
			{
				detector.Detect(val, text);
				detector.GetResults(ref array, numLanguages, ref array2, 0, val);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (array != null)
		{
			LanguageScore[] array3 = array;
			foreach (LanguageScore val3 in array3)
			{
				string item = val3.Iso639_1_Name;
				if (BlingDetectorService.LanguageMappings.TryGetValue(val3.Iso639_1_Name, out var value))
				{
					if (string.IsNullOrEmpty(value))
					{
						continue;
					}
					item = value;
				}
				list.Add(item);
			}
		}
		return list;
	}

	public static Tuple<IList<KeyValuePair<string, double>>, IList<KeyValuePair<string, double>>> IdentifyLanguageAndScore(string text, string hint, int numLanguages, int numMaybeLanguages = 0, int hintWeight = 1)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		List<KeyValuePair<string, double>> list = new List<KeyValuePair<string, double>>();
		List<KeyValuePair<string, double>> list2 = new List<KeyValuePair<string, double>>();
		if (string.IsNullOrEmpty(text))
		{
			return new Tuple<IList<KeyValuePair<string, double>>, IList<KeyValuePair<string, double>>>(list, list2);
		}
		if (numLanguages < 1)
		{
			numLanguages = 1;
		}
		LanguageScore[] array = null;
		LanguageScore[] array2 = null;
		LanguageDetector detector = BlingDetectorService.Instance.Detector;
		LanguageScoreboard val = new LanguageScoreboard();
		try
		{
			if (!string.IsNullOrEmpty(hint))
			{
				Hints val2 = new Hints();
				try
				{
					val2.Country = hint;
					val2.CountryWeight = hintWeight;
					detector.ApplyHints(val, val2);
					detector.Detect(val, text);
					detector.GetResults(ref array, numLanguages, ref array2, numMaybeLanguages, val, val2);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			else
			{
				detector.Detect(val, text);
				detector.GetResults(ref array, numLanguages, ref array2, numMaybeLanguages, val);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (array != null)
		{
			LanguageScore[] array3 = array;
			foreach (LanguageScore val3 in array3)
			{
				if (BlingDetectorService.LanguageMappings.TryGetValue(val3.Iso639_1_Name, out var value))
				{
					if (string.IsNullOrEmpty(value))
					{
						continue;
					}
					val3.Iso639_1_Name = value;
				}
				list.Add(new KeyValuePair<string, double>(val3.Iso639_1_Name, val3.Score));
			}
		}
		if (numMaybeLanguages > 0 && array2 != null)
		{
			LanguageScore[] array4 = array2;
			foreach (LanguageScore val4 in array4)
			{
				if (BlingDetectorService.LanguageMappings.TryGetValue(val4.Iso639_1_Name, out var value2))
				{
					if (string.IsNullOrEmpty(value2))
					{
						continue;
					}
					val4.Iso639_1_Name = value2;
				}
				list2.Add(new KeyValuePair<string, double>(val4.Iso639_1_Name, val4.Score));
			}
		}
		return new Tuple<IList<KeyValuePair<string, double>>, IList<KeyValuePair<string, double>>>(list, list2);
	}
}
