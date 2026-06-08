using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal static class WordBreakerConfiguration
{
	internal class WordBreakerConfigException : Exception
	{
		internal WordBreakerConfigException(string message, params object[] arguments)
			: base(string.Format(CultureInfo.InvariantCulture, message, arguments))
		{
		}
	}

	internal static readonly Guid IgnoreCaseInWordBreakerFeature = new Guid("2CF96E3B-285F-47EA-BDF0-AD6053EDAFE3");

	internal static readonly Dictionary<string, WordBreakerInfo> OobConfiguration = new Dictionary<string, WordBreakerInfo>
	{
		{
			"ar",
			new WordBreakerInfo("CMICArabicWordBreaker.dll", new Guid("{04CC0DAE-B6F8-4086-9B92-635F41B538C0}"), "ar", "ar")
		},
		{
			"bn",
			new WordBreakerInfo("MSWB7.dll", new Guid("{1d9b4138-3171-4a01-aa2a-bb935e929280}"), "bn", "bn")
		},
		{
			"bg",
			new WordBreakerInfo("MSWB7.dll", new Guid("{a7f66238-8693-4016-b146-650e93b8797e}"), "bg", "bg")
		},
		{
			"ca",
			new WordBreakerInfo("MSWB7.dll", new Guid("{75eadc14-5867-45a8-8ce0-de646f7bfe51}"), "ca", "ca")
		},
		{
			"cs",
			new WordBreakerInfo("MSWB7.dll", new Guid("{468bfc77-3876-4a47-a6ff-f5f6e8ea7968}"), "cs", "cs")
		},
		{
			"da",
			new WordBreakerInfo("MSWB7.dll", new Guid("{4645f4f2-6359-4d81-bfb5-dafbf89812b4}"), "da", "da")
		},
		{
			"de",
			new WordBreakerInfo("MSWB7.dll", new Guid("{dfa00c33-bf19-482e-a791-3c785b0149b4}"), "de", "de")
		},
		{
			"el",
			new WordBreakerInfo("MSWB7.dll", new Guid("{0f7679e0-1386-493c-af00-dac67b1b16b1}"), "el", "el")
		},
		{
			"en",
			new WordBreakerInfo("MSWB7.dll", new Guid("{9faed859-0b30-4434-ae65-412e14a16fb8}"), "en", "en")
		},
		{
			"es",
			new WordBreakerInfo("MSWB7.dll", new Guid("{0914ea43-45a5-4d15-834f-10199cdf8793}"), "es", "es")
		},
		{
			"et",
			new WordBreakerInfo("MSWB7.dll", new Guid("{DD14498E-8503-46DC-BB94-C35FBE98E60C}"), "et", "et")
		},
		{
			"fi",
			new WordBreakerInfo("MSWB7.dll", new Guid("{08f2f5a6-65ff-44dd-8000-e9343f8fbc07}"), "fi", "fi")
		},
		{
			"fr",
			new WordBreakerInfo("MSWB7.dll", new Guid("{97c2e40b-f712-4084-8dfb-1806c8a87037}"), "fr", "fr")
		},
		{
			"gu",
			new WordBreakerInfo("MSWB7.dll", new Guid("{57ccb731-789e-4c65-8cea-e0cdc399a0e1}"), "gu", "gu")
		},
		{
			"he",
			new WordBreakerInfo("MSWB7.dll", new Guid("{f40e93a1-9670-48c6-b814-1b0566a19ab5}"), "he", "he")
		},
		{
			"hi",
			new WordBreakerInfo("MSWB7.dll", new Guid("{aa5bee8c-8c4f-458a-9ecc-95bc16c74aa6}"), "hi", "hi")
		},
		{
			"hr",
			new WordBreakerInfo("MSWB7.dll", new Guid("{6c59738a-8ed1-4d39-b1cf-d5dc09a5a7ec}"), "hr", "hr")
		},
		{
			"hu",
			new WordBreakerInfo("MSWB7.dll", new Guid("{e1539a26-c204-405a-9afd-a516b849f91b}"), "hu", "hu")
		},
		{
			"is",
			new WordBreakerInfo("MSWB7.dll", new Guid("{78475969-900b-4cc2-9746-b9c3b9e45fc2}"), "is", "is")
		},
		{
			"id",
			new WordBreakerInfo("MSWB7.dll", new Guid("{5e0c37fb-d90f-48ee-89f2-fc9d2e6d330c}"), "id", "id")
		},
		{
			"it",
			new WordBreakerInfo("MSWB7.dll", new Guid("{f1589d2a-d2a3-4c27-ae23-ef5686ffe4f8}"), "it", "it")
		},
		{
			"ja",
			new WordBreakerInfo("MSWB70011.dll", new Guid("{04096682-6ece-4e9e-90c1-52d81f0422ed}"), "ja", "ja")
		},
		{
			"kn",
			new WordBreakerInfo("MSWB7.dll", new Guid("{58974a06-30bb-4800-9715-b3b12a6e2e43}"), "kn", "kn")
		},
		{
			"ko",
			new WordBreakerInfo("korwbrkr.dll", new Guid("{737FC9B5-BC66-4953-B7DB-B79A72A592A5}"), "ko", "ko")
		},
		{
			"lv",
			new WordBreakerInfo("MSWB7.dll", new Guid("{fb37b80e-ce48-40f1-8440-d76748c44db7}"), "lv", "lv")
		},
		{
			"lt",
			new WordBreakerInfo("MSWB7.dll", new Guid("{7130526b-a1ce-4221-b8dc-6413e92a772c}"), "lt", "lt")
		},
		{
			"ms",
			new WordBreakerInfo("MSWB7.dll", new Guid("{3a7d6bb6-f0f9-4b54-855b-2012989e098e}"), "ms", "ms")
		},
		{
			"ml",
			new WordBreakerInfo("MSWB7.dll", new Guid("{fd6a88d5-6e25-4380-ac2d-23f0c40c854b}"), "ml", "ml")
		},
		{
			"mr",
			new WordBreakerInfo("MSWB7.dll", new Guid("{95354b74-5a61-4811-8be7-fac674c7476d}"), "mr", "mr")
		},
		{
			"nb",
			new WordBreakerInfo("MSWB7.dll", new Guid("{2259C480-D589-47E0-94D2-F2E532D24FCC}"), "nb", "nb")
		},
		{
			"nl",
			new WordBreakerInfo("MSWB7.dll", new Guid("{69483c30-a9af-4552-8f84-a0796ad5285b}"), "nl", "nl")
		},
		{
			"nn",
			new WordBreakerInfo("MSWB7.dll", new Guid("{2259C480-D589-47E0-94D2-F2E532D24FCC}"), "nn (nb)", "nn")
		},
		{
			"pa",
			new WordBreakerInfo("MSWB7.dll", new Guid("{8e868f6f-d2c3-416a-b2a4-2993067e4252}"), "pa", "pa")
		},
		{
			"pl",
			new WordBreakerInfo("MSWB7.dll", new Guid("{0d5ebea3-b982-46b9-9378-4c238262c12c}"), "pl", "pl")
		},
		{
			"pt",
			new WordBreakerInfo("MSWB7.dll", new Guid("{77b475a5-3793-4e7f-b809-00420fda7e8b}"), "pt", "pt")
		},
		{
			"ro",
			new WordBreakerInfo("MSWB7.dll", new Guid("{b3b2ed45-b065-4a63-9ee3-2fbaa7c0229b}"), "ro", "ro")
		},
		{
			"ru",
			new WordBreakerInfo("MSWB7.dll", new Guid("{aaa3d3bd-6de7-4317-91a0-d25e7d3babc3}"), "ru", "ru")
		},
		{
			"sr",
			new WordBreakerInfo("MSWB7.dll", new Guid("{ec677e4c-41fe-4ff9-8ca3-a449e63745be}"), "sr", "sr")
		},
		{
			"sk",
			new WordBreakerInfo("MSWB7.dll", new Guid("{5c820763-3d0a-4c2a-88d8-0c2f9ae37c2c}"), "sk", "sk")
		},
		{
			"sl",
			new WordBreakerInfo("MSWB7.dll", new Guid("{fb1374d7-07b3-4c77-a65a-f5fac04b87e7}"), "sl", "sl")
		},
		{
			"sv",
			new WordBreakerInfo("MSWB7.dll", new Guid("{2799d0dd-0ab5-4e6d-b9dd-f2787225de8d}"), "sv", "sv")
		},
		{
			"ta",
			new WordBreakerInfo("MSWB7.dll", new Guid("{2f1ea773-6adb-4e52-ad2e-13c3b04ccdfc}"), "ta", "ta")
		},
		{
			"te",
			new WordBreakerInfo("MSWB7.dll", new Guid("{9630d05d-4f9a-44e4-a7b5-20f7c8c04c99}"), "te", "te")
		},
		{
			"th",
			new WordBreakerInfo("MSWB7001E.dll", new Guid("{F70C0935-6E9F-4ef1-9F06-7876536DB900}"), "th", "th")
		},
		{
			"tr",
			new WordBreakerInfo("MSWB7.dll", new Guid("{54a12380-e78e-4980-bd96-2ef7076b5bb0}"), "tr", "tr")
		},
		{
			"uk",
			new WordBreakerInfo("MSWB7.dll", new Guid("{f7d519cd-2d4b-40f6-b2fc-67fe005fe83a}"), "uk", "uk")
		},
		{
			"ur",
			new WordBreakerInfo("MSWB7.dll", new Guid("{933788fc-63cd-40b2-b3d1-c7503eb1e2dd}"), "ur", "ur")
		},
		{
			"vi",
			new WordBreakerInfo("MSWB7.dll", new Guid("{f5e89069-8a90-4b80-ab15-e92aa29b75ee}"), "vi", "vi")
		},
		{
			"zh-cn",
			new WordBreakerInfo("MSWB70804.dll", new Guid("{E0831C90-BAB0-4ca5-B9BD-EA254B538DAC}"), "zh-cn", "zh-cn")
		},
		{
			"zh-tw",
			new WordBreakerInfo("MSWB70404.dll", new Guid("{E9B1DF65-08F1-438b-8277-EF462B23A792}"), "zh-tw", "zh-tw")
		}
	};

	internal static readonly Dictionary<string, string> IsoToRegistryName = new Dictionary<string, string>
	{
		{
			string.Empty,
			"Language Neutral"
		},
		{ "ar", "Arabic" },
		{ "bn", "Bengali" },
		{ "bg", "Bulgarian" },
		{ "ca", "Catalan" },
		{ "cs", "Czech" },
		{ "da", "Danish" },
		{ "de", "German (Standard)" },
		{ "el", "Greek" },
		{ "en", "English (United States)" },
		{ "en_UK", "English (United Kingdom)" },
		{ "es", "Spanish (Modern Sort)" },
		{ "et", "Estonian" },
		{ "fi", "Finnish" },
		{ "fr", "French (Standard)" },
		{ "gu", "Gujarati" },
		{ "he", "Hebrew" },
		{ "hi", "Hindi" },
		{ "hr", "Croatian" },
		{ "hu", "Hungarian" },
		{ "is", "Icelandic" },
		{ "id", "Indonesian" },
		{ "it", "Italian (Default)" },
		{ "ja", "Japanese" },
		{ "kn", "Kannada" },
		{ "kk", "Kazakh" },
		{ "ko", "Korean" },
		{ "lv", "Latvian" },
		{ "lt", "Lithuanian" },
		{ "ms", "Malay" },
		{ "ml", "Malayalam" },
		{ "mr", "Marathi" },
		{ "nb", "Norwegian" },
		{ "nl", "Dutch (Dutch)" },
		{ "nn", "Norwegian" },
		{ "pa", "Punjabi" },
		{ "pl", "Polish" },
		{ "pt", "Portuguese (Portuguese)" },
		{ "pt_BR", "Portuguese (Brazil)" },
		{ "ro", "Romanian" },
		{ "ru", "Russian" },
		{ "sr", "Serbian (Cyrillic)" },
		{ "sr_Latn", "Serbian (Latin)" },
		{ "sk", "Slovak" },
		{ "sl", "Slovenian" },
		{ "sv", "Swedish" },
		{ "ta", "Tamil" },
		{ "te", "Telugu" },
		{ "th", "Thai" },
		{ "tr", "Turkish" },
		{ "uk", "Ukrainian" },
		{ "ur", "Urdu" },
		{ "vi", "Vietnamese" },
		{ "zh-cn", "Chinese (People's Republic of China)" },
		{ "zh-tw", "Chinese (Taiwan)" },
		{ "zh_HK", "Chinese (Hong Kong S.A.R.)" },
		{ "zh_Hans", "Chinese (Simplified)" },
		{ "zh_Hant", "Chinese (Traditional)" },
		{ "zh_MO", "Chinese (Macao S.A.R.)" },
		{ "zh_SG", "Chinese (Singapore)" }
	};

	internal static string SharePointSearchWbRegistrationRoot => "SOFTWARE\\Microsoft\\Office Server\\16.0\\Search\\Setup\\ContentIndexCommon\\LanguageResources\\Default";

	internal static string WordBreakerPathKeyName => "WBDLLPathOverride";

	internal static string WordBreakerClsIdKeyName => "WBreakerClass";

	internal static string WordBreakerQueryDifferentiationKeyName => "DifferentiateQueryWordbreaker";

	internal static Dictionary<string, WordBreakerInfo> Configuration { get; private set; }

	internal static int NumberOfOobConfigurationInfos { get; private set; }

	internal static int NumberOfMappedConfigurationInfos { get; private set; }

	internal static int NumberOfCustomWordBreakerInfos { get; private set; }

	internal static bool HasQueryWordBreakerConfiguration(string language)
	{
		if (ContainsLanguage(language))
		{
			string languageForQueryConfig = GetLanguageForQueryConfig(language);
			if (ContainsLanguage(languageForQueryConfig))
			{
				return true;
			}
		}
		return false;
	}

	internal static string GetWordBreakerLanguage(string language, string fallback, bool query)
	{
		string text = language;
		if (!ContainsLanguage(language))
		{
			text = fallback;
		}
		if (query)
		{
			string languageForQueryConfig = GetLanguageForQueryConfig(text);
			if (ContainsLanguage(languageForQueryConfig))
			{
				text = languageForQueryConfig;
			}
		}
		return text;
	}

	internal static WordBreakerInfo Get(string language)
	{
		return Configuration[language];
	}

	internal static bool ContainsLanguage(string language)
	{
		if (Configuration != null)
		{
			return Configuration.ContainsKey(language);
		}
		return false;
	}

	internal static IEnumerable<string> AvailableLanguages()
	{
		return Configuration.Keys;
	}

	internal static string GetLanguageForQueryConfig(string language)
	{
		return "Query_" + language;
	}

	internal static void Initialize()
	{
		if (Configuration != null && Configuration.Count > 0)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2168290u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "WordBreakerConfiguration is already initialized.");
			}
			return;
		}
		NumberOfOobConfigurationInfos = 0;
		NumberOfMappedConfigurationInfos = 0;
		NumberOfCustomWordBreakerInfos = 0;
		bool flag = false;
		if (!LoadConfigurationFromRegistry())
		{
			flag = true;
		}
		else if (Configuration == null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2168291u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "WordBreakerConfiguration is using the OOB Configuration (internal error in language mapping).");
			}
			flag = true;
		}
		else if (NumberOfMappedConfigurationInfos + NumberOfCustomWordBreakerInfos > 0)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2127625u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "WordBreakerConfiguration initialized for {0} languages with customizations: {1} are mapped and {2} use custom wordbreakers. {3} use the OOB configuration.", new object[4] { Configuration.Count, NumberOfMappedConfigurationInfos, NumberOfCustomWordBreakerInfos, NumberOfOobConfigurationInfos });
			}
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2127626u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "WordBreakerConfiguration initialized for {0} languages all with the OOB Configuration.", new object[1] { Configuration.Count });
		}
		if (flag)
		{
			if (!KillSwitch.IsActivated(IgnoreCaseInWordBreakerFeature, "11/2/2017", "SOX_IgnoreCaseInWordBreakerFeature"))
			{
				Configuration = new Dictionary<string, WordBreakerInfo>(OobConfiguration, StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				Configuration = new Dictionary<string, WordBreakerInfo>(OobConfiguration);
			}
			NumberOfOobConfigurationInfos = Configuration.Count;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2127627u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "WordBreakerConfiguration initialized with the OOB Configuration ({0} languages)", new object[1] { Configuration.Count });
			}
		}
	}

	internal static bool LoadConfigurationFromRegistry()
	{
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SharePointSearchWbRegistrationRoot);
		if (registryKey == null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2168320u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "Cannot read Office Server LanguageResources registry keys. Switching to embedded configuration.");
			}
			return false;
		}
		if (!KillSwitch.IsActivated(IgnoreCaseInWordBreakerFeature, "11/2/2017", "SOX_IgnoreCaseInWordBreakerFeature"))
		{
			Configuration = new Dictionary<string, WordBreakerInfo>(StringComparer.OrdinalIgnoreCase);
		}
		else
		{
			Configuration = new Dictionary<string, WordBreakerInfo>();
		}
		foreach (string key in OobConfiguration.Keys)
		{
			string text = IsoToRegistryName[key];
			if (text == null)
			{
				continue;
			}
			bool flag = true;
			RegistryKey registryKey2 = registryKey.OpenSubKey(text);
			if (registryKey2 == null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
				{
					ULS.SendTraceTag(2127630u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Cannot read language key for {0} from {1}. Using embedded configuration for {2}.", new object[3] { text, registryKey.Name, key });
				}
			}
			else
			{
				try
				{
					string text2 = ReadRegistryValue(registryKey2, WordBreakerPathKeyName);
					Guid guid = ReadGuidFromRegistry(registryKey2, WordBreakerClsIdKeyName);
					string text3 = "Value is not a valid path to a file";
					string text4;
					try
					{
						string longPath = GetLongPath(text2);
						text4 = Path.GetFileName(longPath);
					}
					catch (IOException ex)
					{
						text3 = ex.Message;
						text4 = null;
					}
					if (text4 == null)
					{
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
						{
							ULS.SendTraceTag(2127631u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Error reading {0}\\WBDLLPathOverride: {1}. Using embedded configuration for {2}.", new object[3] { registryKey2.Name, text3, key });
						}
					}
					else
					{
						WordBreakerInfo wordBreakerInfo = FindOobInfo(guid, text4);
						if (wordBreakerInfo != null)
						{
							if (OobConfiguration[key].ClsId == guid)
							{
								if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
								{
									ULS.SendTraceTag(2127632u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "Unchanged OOB configuration found at {0}. Using embedded configuration for {1}.", new object[2] { registryKey2.Name, key });
								}
							}
							else
							{
								flag = false;
								Configuration.Add(key, wordBreakerInfo);
								NumberOfMappedConfigurationInfos++;
								ULSEvent.eventLinguisticsWordBreakerCustomerMappedConfiguration.Send(ULS.LogSourceName, key, text, wordBreakerInfo.InterfaceName);
							}
						}
						else
						{
							flag = false;
							Configuration.Add(key, new WordBreakerInfo(text2, guid, key, query: false));
							NumberOfCustomWordBreakerInfos++;
							ULSEvent.eventLinguisticsWordBreakerCustomerProvidedWordBreaker.Send(ULS.LogSourceName, key, text, Configuration[key].InterfaceName, text2, guid);
							if (HasRegistryKey(registryKey2, WordBreakerQueryDifferentiationKeyName))
							{
								string languageForQueryConfig = GetLanguageForQueryConfig(key);
								Configuration.Add(languageForQueryConfig, new WordBreakerInfo(text2, guid, languageForQueryConfig, query: true));
								if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
								{
									ULS.SendTraceTag(3220358u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Registering a specific query wordbreaker for {0}: {1} for language code {2}.", new object[3]
									{
										registryKey2.Name,
										Configuration[languageForQueryConfig].InterfaceName,
										key
									});
								}
							}
						}
					}
				}
				catch (WordBreakerConfigException ex2)
				{
					flag = true;
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
					{
						ULS.SendTraceTag(2127633u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Error reading {0}: {1}. Using embedded configuration for {2}.", new object[3] { registryKey2.Name, ex2.Message, key });
					}
				}
			}
			if (flag)
			{
				Configuration.Add(key, OobConfiguration[key]);
				NumberOfOobConfigurationInfos++;
			}
		}
		return true;
	}

	internal static bool HasRegistryKey(RegistryKey parent, string key)
	{
		return parent.GetValueNames().Any((string subKeyName) => subKeyName == key);
	}

	internal static string ReadRegistryValue(RegistryKey parent, string key)
	{
		object value = parent.GetValue(key);
		if (value == null)
		{
			throw new WordBreakerConfigException("Key {0} missing under {1}", key, parent.Name);
		}
		if (RegistryValueKind.String != parent.GetValueKind(key))
		{
			throw new WordBreakerConfigException("Value of {0}\\{1} is not of type REG_SZ.", parent.Name, key);
		}
		string text = (string)value;
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new WordBreakerConfigException("Value of {0}\\{1} is invalid.", parent.Name, key);
		}
		return text;
	}

	internal static Guid ReadGuidFromRegistry(RegistryKey parent, string key)
	{
		string input = ReadRegistryValue(parent, key);
		try
		{
			return Guid.Parse(input);
		}
		catch (Exception ex)
		{
			throw new WordBreakerConfigException("Value of {0} is not a valid GUID ({1}).", parent.OpenSubKey(key), ex.Message);
		}
	}

	internal static WordBreakerInfo FindOobInfo(Guid clsId, string dllPath)
	{
		string fileName = Path.GetFileName(dllPath);
		if (fileName == null)
		{
			return null;
		}
		string dllFileName = fileName.ToUpperInvariant();
		IEnumerable<KeyValuePair<string, WordBreakerInfo>> source = OobConfiguration.Where((KeyValuePair<string, WordBreakerInfo> x) => x.Value.ClsId == clsId && x.Value.DllFileName.ToUpperInvariant() == dllFileName);
		if (source.Count() == 0)
		{
			return null;
		}
		return source.First().Value;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.U4)]
	private static extern int GetLongPathName([MarshalAs(UnmanagedType.LPTStr)] string lpszShortPath, [MarshalAs(UnmanagedType.LPTStr)] StringBuilder lpszLongPath, [MarshalAs(UnmanagedType.U4)] int cchBuffer);

	internal static string GetLongPath(string input)
	{
		StringBuilder stringBuilder = new StringBuilder(10000);
		int longPathName = GetLongPathName(input, stringBuilder, stringBuilder.Capacity);
		int lastWin32Error = Marshal.GetLastWin32Error();
		if (lastWin32Error != 0 && longPathName == 0)
		{
			throw new IOException(string.Format(CultureInfo.InvariantCulture, "Cannot resolve long filename for {0} (error {1})", new object[2] { input, lastWin32Error }));
		}
		return stringBuilder.ToString();
	}

	internal static void InjectConfig(string code, WordBreakerInfo config)
	{
		Configuration[code] = config;
	}
}
