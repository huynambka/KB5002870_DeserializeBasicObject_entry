using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils.Com;

namespace Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;

internal sealed class LanguageAndEncodingDetectionService
{
	private const string DllName = "laed.dll";

	private const string Clsid = "010FF796-36F0-49BE-933F-C8FB2874C20E";

	private const string Iid = "ED9A3C1C-4396-46E4-BA6D-98DB5BEC131D";

	private const int MaxLangId = 100;

	private static readonly LanguageAndEncodingDetectionService singleton = new LanguageAndEncodingDetectionService();

	private ILaED langId;

	private readonly object langidMutex = new object();

	private readonly int?[] encodings = new int?[46]
	{
		null, 20127, 65001, 1201, 1200, 12001, 12000, 28591, 1252, 28592,
		1250, 10029, 28593, null, 28603, 1257, 28595, 20866, 1251, 866,
		855, 10007, 21866, 28597, 1253, 28599, 1254, 28598, 38598, 1255,
		null, 28596, 1256, 50222, 51932, 932, 950, 54936, 50229, 51949,
		50225, null, 874, null, 57002, null
	};

	private readonly string[] languages = new string[87]
	{
		"unknown", "af", "ar", "bg", "be", "ca", "cs", "cy", "da", "nl",
		"en", "et", "fi", "fr", "fo", "fy", "gl", "de", "el", "es",
		"eu", "he", "hr", "hu", "id", "is", "it", "ja", "ko", "la",
		"lt", "lv", "nb", "nn", "ms", "pl", "pt", "ro", "ru", "sv",
		"sl", "sk", "sq", "sr", "sw", "th", "tr", "uk", "vi", "zh-tw",
		"zh-cn", "fa", "yi", "br", "eo", "mt", "ga", "kk", "ky", "rm",
		"tl", "se", "hy", "kl", "ur", "ka", "mk", "hi", "lb", "uz",
		"az", "mn", "ha", "ku", "bn", "ta", "bs", "mi", "zu", "ps",
		"wen", "mr", "gu", "kn", "ml", "pa", "te"
	};

	private Dictionary<string, int> languageCodeToId;

	internal static LanguageAndEncodingDetectionService Instance => singleton;

	internal IEnumerable<string> SupportedLanguages => languages.Skip(1);

	private LanguageAndEncodingDetectionService()
	{
	}

	private void Init()
	{
		lock (langidMutex)
		{
			if (langId == null)
			{
				langId = ComLoader.CreateInstanceFromDll<ILaED>("laed.dll", "010FF796-36F0-49BE-933F-C8FB2874C20E", "ED9A3C1C-4396-46E4-BA6D-98DB5BEC131D", (LogCallback)null);
				langId.Init();
			}
			languageCodeToId = languages.ToDictionary((string code) => code.ToUpperInvariant(), (string code) => Array.IndexOf(languages, code));
		}
	}

	internal short LanguageIdFromIsoCode(string language)
	{
		int value = 0;
		if (!string.IsNullOrWhiteSpace(language))
		{
			Init();
			languageCodeToId.TryGetValue(language.ToUpperInvariant(), out value);
		}
		if (value < 0 || value > 100)
		{
			throw new ArgumentOutOfRangeException("language", value, "Language code maps to id that is outside of the legal range");
		}
		return (short)value;
	}

	internal string[] IdentifyLanguage(byte[] inputText, int byteLength, string externalLanguage, short verbosity, out string log)
	{
		if (langId == null)
		{
			Init();
			if (langId == null)
			{
				throw new InvalidOperationException("Failed to load LaED (IdentifyLanguage).");
			}
		}
		short[] array = new short[1];
		short[] array2 = array;
		if (!string.IsNullOrWhiteSpace(externalLanguage))
		{
			array2[0] = LanguageIdFromIsoCode(externalLanguage);
		}
		int logBufferLength = 10000;
		byte[] array3 = new byte[logBufferLength];
		short prime;
		short secondary;
		lock (langidMutex)
		{
			langId.IdentifyLanguage(out prime, out secondary, inputText, byteLength, array2, array2.Length, verbosity, array3, ref logBufferLength);
		}
		if (verbosity == 0 || logBufferLength < 1)
		{
			log = null;
		}
		else
		{
			log = Encoding.UTF8.GetString(array3, 0, logBufferLength);
		}
		List<string> list = new List<string>();
		if (0 < prime && languages.Length > prime)
		{
			list.Add(languages[prime]);
			if (0 < secondary && languages.Length > secondary)
			{
				list.Add(languages[secondary]);
			}
		}
		return list.ToArray();
	}

	internal int? IdentifyEncoding(byte[] inputText, int inputLen)
	{
		if (langId == null)
		{
			Init();
			if (langId == null)
			{
				throw new InvalidOperationException("Failed to load LaED (IdentifyEncoding).");
			}
		}
		if (inputText == null)
		{
			inputLen = 0;
		}
		short encoding;
		lock (langidMutex)
		{
			langId.IdentifyEncoding(out encoding, inputText, inputLen);
		}
		int? result = null;
		if (encoding > 0 && encoding < encodings.Length)
		{
			return encodings[encoding];
		}
		return result;
	}
}
