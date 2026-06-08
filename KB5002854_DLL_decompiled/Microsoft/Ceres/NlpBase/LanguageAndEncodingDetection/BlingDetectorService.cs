using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using Bling;
using Microsoft.Win32;

namespace Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;

internal sealed class BlingDetectorService
{
	private const string SearchRegistrySubKey = "SOFTWARE\\Microsoft\\Office Server\\16.0\\Search";

	private const string HintInitPrefix = "hint";

	private const string LexiconInitPrefix = "lexicon";

	internal static readonly Dictionary<string, string> LanguageMappings = new Dictionary<string, string>
	{
		{
			"zz",
			string.Empty
		},
		{
			"--",
			string.Empty
		},
		{
			"??",
			string.Empty
		},
		{ "zh", "zh-cn" },
		{ "zh_chs", "zh-cn" },
		{ "zh_cht", "zh-tw" },
		{ "no", "nb" }
	};

	private static readonly Lazy<BlingDetectorService> Lazy = new Lazy<BlingDetectorService>(() => new BlingDetectorService(), LazyThreadSafetyMode.PublicationOnly);

	private static string HintsAndLexiconsPath = string.Empty;

	private readonly List<KeyValuePair<string, string>> hints = new List<KeyValuePair<string, string>>
	{
		new KeyValuePair<string, string>("Country", "Bling.Country.bin"),
		new KeyValuePair<string, string>("CodePage", "Bling.CodePage.bin"),
		new KeyValuePair<string, string>("Tld", "Bling.Tld.bin")
	};

	private readonly List<KeyValuePair<string, string>> lexicons = new List<KeyValuePair<string, string>>
	{
		new KeyValuePair<string, string>("Latin", "Bling.Latin.bin"),
		new KeyValuePair<string, string>("Han", "Bling.Han.bin"),
		new KeyValuePair<string, string>("Hebrew", "Bling.Hebrew.bin"),
		new KeyValuePair<string, string>("Arabic", "Bling.Arabic.bin"),
		new KeyValuePair<string, string>("Cyrillic", "Bling.Cyrillic.bin")
	};

	internal static BlingDetectorService Instance => Lazy.Value;

	internal LanguageDetector Detector { get; private set; }

	private BlingDetectorService()
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0\\Search"))
		{
			HintsAndLexiconsPath = registryKey.GetValue("Native").ToString();
		}
		StringBuilder stringBuilder = new StringBuilder();
		BuildInitString(stringBuilder, "hint", hints);
		BuildInitString(stringBuilder, "lexicon", lexicons);
		Detector = new LanguageDetector(stringBuilder.ToString());
	}

	private static void BuildInitString(StringBuilder init, string initType, List<KeyValuePair<string, string>> files)
	{
		foreach (KeyValuePair<string, string> file in files)
		{
			string fullPath = GetFullPath(file.Value);
			if (fullPath != null)
			{
				init.AppendFormat(CultureInfo.InvariantCulture, "--{0}={1}:\"{2}\" ", new object[3] { initType, file.Key, fullPath });
				continue;
			}
			throw new FileNotFoundException(string.Format(CultureInfo.InvariantCulture, "Can't find {0} file {1} in expected location {2}", new object[3] { initType, file.Value, HintsAndLexiconsPath }));
		}
	}

	private static string GetFullPath(string file)
	{
		string text = Path.Combine(HintsAndLexiconsPath, file);
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}
}
