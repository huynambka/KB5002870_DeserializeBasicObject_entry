using System.Collections.Generic;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal static class StemmerConfiguration
{
	private static readonly Dictionary<string, StemmerInfo> isoToWordBreakerStemmerInfo = new Dictionary<string, StemmerInfo>
	{
		{
			"bg",
			new StemmerInfo("MSWB7.dll", "{32c05e09-e77a-4e79-90b6-606f89a26c73}", "Stemmer bg/Std")
		},
		{
			"bn",
			new StemmerInfo("MSWB7.dll", "{8dd561a8-7c51-4bdc-ad76-1dbeea79bfcd}", "Stemmer bn/Std")
		},
		{
			"ca",
			new StemmerInfo("MSWB7.dll", "{d850842f-f246-4322-a1e4-7c983eaf8011}", "Stemmer ca/Std")
		},
		{
			"cs",
			new StemmerInfo("MSWB7.dll", "{f51b7203-9bf9-4c39-b655-18fad8fa8a9a}", "Stemmer cs/Std")
		},
		{
			"da",
			new StemmerInfo("MSWB7.dll", "{950e4995-301b-4613-8042-f041bc34f32b}", "Stemmer da/Std")
		},
		{
			"de",
			new StemmerInfo("MSWB7.dll", "{8a474d89-6e2f-419c-8dd5-9b50edc8c787}", "Stemmer de/Std")
		},
		{
			"el",
			new StemmerInfo("MSWB7.dll", "{26d868ed-ca80-481b-b138-3e8c661161b1}", "Stemmer el/Std")
		},
		{
			"en",
			new StemmerInfo("MSWB7.dll", "{e1e5ef84-c4a6-4e50-8188-99aef3de2659}", "Stemmer en/Std")
		},
		{
			"es",
			new StemmerInfo("MSWB7.dll", "{7ef7eddf-6bea-4d5c-99fb-300fa9f11215}", "Stemmer es/Std")
		},
		{
			"fr",
			new StemmerInfo("MSWB7.dll", "{a6f6669f-9aad-4060-9648-cbf2cff0df7a}", "Stemmer fr/Std")
		},
		{
			"gu",
			new StemmerInfo("MSWB7.dll", "{9eb99dc4-5915-4d5a-ad6b-3a7a7a0fa796}", "Stemmer gu/Std")
		},
		{
			"hi",
			new StemmerInfo("MSWB7.dll", "{e3ea5027-9343-4884-b353-4d2644663e2e}", "Stemmer hi/Std")
		},
		{
			"hr",
			new StemmerInfo("MSWB7.dll", "{17f84c90-e508-4e1f-b24c-2eff850eebb6}", "Stemmer hr/Std")
		},
		{
			"id",
			new StemmerInfo("MSWB7.dll", "{b6477447-b373-47ce-9fba-63fbaba5505a}", "Stemmer id/Std")
		},
		{
			"is",
			new StemmerInfo("MSWB7.dll", "{c0c08e6f-f174-489d-9dcc-044c6fcbd3fc}", "Stemmer is/Std")
		},
		{
			"it",
			new StemmerInfo("MSWB7.dll", "{3315db6d-4d55-4ef2-8288-ea0efd43901f}", "Stemmer it/Std")
		},
		{
			"kn",
			new StemmerInfo("MSWB7.dll", "{0f2da2b3-b4ce-412b-a74b-7ec746b4307f}", "Stemmer kn/Std")
		},
		{
			"ml",
			new StemmerInfo("MSWB7.dll", "{2cb1f188-b116-43d1-b9cd-92e746997301}", "Stemmer ml/Std")
		},
		{
			"mr",
			new StemmerInfo("MSWB7.dll", "{af8c77a1-284b-4477-ac82-11ff39a60035}", "Stemmer mr/Std")
		},
		{
			"ms",
			new StemmerInfo("MSWB7.dll", "{d32a0939-d435-4189-89ff-664a4e187031}", "Stemmer ms/Std")
		},
		{
			"nb",
			new StemmerInfo("MSWB7.dll", "{D8346670-A0A9-414B-9E5C-382711774B55}", "Stemmer nb/Std")
		},
		{
			"nn",
			new StemmerInfo("MSWB7.dll", "{D8346670-A0A9-414B-9E5C-382711774B55}", "Stemmer (nn) nb/Std")
		},
		{
			"nl",
			new StemmerInfo("MSWB7.dll", "{7c83a911-f24b-45f7-92b8-348484c33ba5}", "Stemmer nl/Std")
		},
		{
			"pa",
			new StemmerInfo("MSWB7.dll", "{f7505172-8e37-4678-a7c5-d181a4d20b68}", "Stemmer pa/Std")
		},
		{
			"pl",
			new StemmerInfo("MSWB7.dll", "{6d2d2c1d-5a3c-43c2-96d9-f3878d0a1b69}", "Stemmer pl/Std")
		},
		{
			"pt",
			new StemmerInfo("MSWB7.dll", "{d8c06c28-6f61-4453-ad10-2594de7f5db0}", "Stemmer pt/Std")
		},
		{
			"ro",
			new StemmerInfo("MSWB7.dll", "{133cf1cf-ec14-41c6-91bd-13300a1d3e28}", "Stemmer ro/Std")
		},
		{
			"ru",
			new StemmerInfo("MSWB7.dll", "{d42c8b70-adeb-4b81-a52f-c09f24f77dfa}", "Stemmer ru/Std")
		},
		{
			"sl",
			new StemmerInfo("MSWB7.dll", "{804214db-db30-481d-8c8a-d11c8e24e924}", "Stemmer sl/Std")
		},
		{
			"sr",
			new StemmerInfo("MSWB7.dll", "{28b0bc0c-b0d6-42c4-8278-485ed26aa70b}", "Stemmer sr/Std")
		},
		{
			"sv",
			new StemmerInfo("MSWB7.dll", "{1f58479b-961a-4f6c-ad8b-f7dcf87efe5b}", "Stemmer sv/Std")
		},
		{
			"ta",
			new StemmerInfo("MSWB7.dll", "{5fabc9f0-acaa-4f5b-ac9b-8b8166ad1206}", "Stemmer ta/Std")
		},
		{
			"te",
			new StemmerInfo("MSWB7.dll", "{ef1e811d-dff3-46f8-b394-6b5075fe14d9}", "Stemmer te/Std")
		},
		{
			"uk",
			new StemmerInfo("MSWB7.dll", "{38fc817b-576b-4ddc-aa72-9e8d5424a16d}", "Stemmer uk/Std")
		},
		{
			"ur",
			new StemmerInfo("MSWB7.dll", "{997a7370-0e41-48d1-99c3-21c7c351a257}", "Stemmer ur/Std")
		}
	};

	private static readonly Dictionary<string, StemmerInfo> isoToWordBreakerStemmerInfoSpellingVariants = new Dictionary<string, StemmerInfo>
	{
		{
			"cs",
			new StemmerInfo("MSWB7.dll", "{E79F8866-E432-45a8-AABD-CD28CEEC9796}", "Stemmer cs/SpellingVariants")
		},
		{
			"da",
			new StemmerInfo("MSWB7.dll", "{188F0BB1-F9F6-4ce9-BABD-C8CE1BB4E6BD}", "Stemmer da/SpellingVariants")
		},
		{
			"de",
			new StemmerInfo("MSWB7.dll", "{E54E88AD-5F44-4606-91CA-AC9655A05D71}", "Stemmer de/SpellingVariants")
		},
		{
			"en",
			new StemmerInfo("MSWB7.dll", "{56B987E2-72F7-4261-8F71-99990FB49311}", "Stemmer en/SpellingVariants")
		},
		{
			"es",
			new StemmerInfo("MSWB7.dll", "{1167A5F8-D081-4C90-9D47-D66E8715F3EA}", "Stemmer es/SpellingVariants")
		},
		{
			"fr",
			new StemmerInfo("MSWB7.dll", "{6C7A9B85-ADE0-49C3-A76B-E011368F0132}", "Stemmer fr/SpellingVariants")
		},
		{
			"nl",
			new StemmerInfo("MSWB7.dll", "{CF923CB5-1187-43ab-B053-3E44BED65FFA}", "Stemmer nl/SpellingVariants")
		},
		{
			"pt",
			new StemmerInfo("MSWB7.dll", "{2F7D6DE2-49DB-4942-B7AA-7E61FD3B0417}", "Stemmer pt/SpellingVariants")
		}
	};

	private static readonly Dictionary<string, StemmerInfo> isoToWordBreakerStemmerInfoTrimmedStemmer = new Dictionary<string, StemmerInfo>
	{
		{
			"bg",
			new StemmerInfo("MSWB7.dll", "{0B857D15-0AF3-4CEF-8D62-49EF557C1C16}", "Stemmer bg/Trimmed")
		},
		{
			"ca",
			new StemmerInfo("MSWB7.dll", "{B2EE3EF9-47E4-4244-8227-7EC0D9B9E3A6}", "Stemmer ca/Trimmed")
		},
		{
			"cs",
			new StemmerInfo("MSWB7.dll", "{196AF503-FAC6-4975-90D8-124EEDCFDA23}", "Stemmer cs/Trimmed")
		},
		{
			"da",
			new StemmerInfo("MSWB7.dll", "{8FFDF652-E98A-4454-9A59-2EF4D96A261F}", "Stemmer da/Trimmed")
		},
		{
			"de",
			new StemmerInfo("MSWB7.dll", "{E5EB937A-743B-40DB-9C71-EBEF22B982C1}", "Stemmer de/Trimmed")
		},
		{
			"el",
			new StemmerInfo("MSWB7.dll", "{996BF5A0-AC65-47B0-AA20-6C953E407D3B}", "Stemmer el/Trimmed")
		},
		{
			"en",
			new StemmerInfo("MSWB7.dll", "{AC679F40-8757-42B9-BFB4-EC69971E88C1}", "Stemmer en/Trimmed")
		},
		{
			"es",
			new StemmerInfo("MSWB7.dll", "{A1FB233C-A470-41F6-AEEA-81A63C4A6DBC}", "Stemmer es/Trimmed")
		},
		{
			"fr",
			new StemmerInfo("MSWB7.dll", "{8DA469D1-18DB-4033-A584-6130C5B39D2A}", "Stemmer fr/Trimmed")
		},
		{
			"hi",
			new StemmerInfo("MSWB7.dll", "{35E7349E-4D1A-4D02-A754-87BF65B900E7}", "Stemmer hi/Trimmed")
		},
		{
			"hr",
			new StemmerInfo("MSWB7.dll", "{FF397523-FD23-4FC0-B9A9-D5F692B80602}", "Stemmer hr/Trimmed")
		},
		{
			"it",
			new StemmerInfo("MSWB7.dll", "{5BA938D3-6642-42C8-9405-E0EA24FBAB39}", "Stemmer it/Trimmed")
		},
		{
			"nb",
			new StemmerInfo("MSWB7.dll", "{089AD1B8-FCF1-4F13-B003-A79F6AE9A02D}", "Stemmer nb/Trimmed")
		},
		{
			"nn",
			new StemmerInfo("MSWB7.dll", "{089AD1B8-FCF1-4F13-B003-A79F6AE9A02D}", "Stemmer (nn) nb/Trimmed")
		},
		{
			"nl",
			new StemmerInfo("MSWB7.dll", "{C0E057A1-4B3F-4CBF-B4DD-787D96C1B15F}", "Stemmer nl/Trimmed")
		},
		{
			"pl",
			new StemmerInfo("MSWB7.dll", "{C4C77B54-3519-4861-8F60-57C93880C12A}", "Stemmer pl/Trimmed")
		},
		{
			"pt",
			new StemmerInfo("MSWB7.dll", "{233D5700-9981-43EE-9E3B-C17B0B6DCB81}", "Stemmer pt/Trimmed")
		},
		{
			"ro",
			new StemmerInfo("MSWB7.dll", "{FE72CAE2-3024-408E-AD53-022FF3ADC8A7}", "Stemmer ro/Trimmed")
		},
		{
			"ru",
			new StemmerInfo("MSWB7.dll", "{E36CD1D5-385E-44FF-BA6B-0002D1447389}", "Stemmer ru/Trimmed")
		},
		{
			"sl",
			new StemmerInfo("MSWB7.dll", "{1CB8922A-9820-4BE6-977F-077BF2FBEC9B}", "Stemmer sl/Trimmed")
		},
		{
			"sr",
			new StemmerInfo("MSWB7.dll", "{0A1F138E-67F4-461B-89B7-6E430671B787}", "Stemmer sr/Trimmed")
		},
		{
			"sv",
			new StemmerInfo("MSWB7.dll", "{FB8047DC-C1D3-43A8-8C83-9A534D9E765C}", "Stemmer sv/Trimmed")
		},
		{
			"uk",
			new StemmerInfo("MSWB7.dll", "{1ED872CC-4115-4429-A73E-28320A4F558B}", "Stemmer uk/Trimmed")
		}
	};

	internal static StemmerInfo Get(StemmerId stemmerId)
	{
		return GetStemmerInfo(stemmerId.stemmerType)[stemmerId.language];
	}

	internal static bool Contains(string language, StemmerType stemmerType)
	{
		return GetStemmerInfo(stemmerType).ContainsKey(language);
	}

	internal static bool Contains(StemmerId id)
	{
		return Contains(id.language, id.stemmerType);
	}

	internal static IEnumerable<string> AvailableLanguages(StemmerType stemmerType)
	{
		return GetStemmerInfo(stemmerType).Keys;
	}

	private static Dictionary<string, StemmerInfo> GetStemmerInfo(StemmerType stemmerType)
	{
		return stemmerType switch
		{
			StemmerType.Optimized => isoToWordBreakerStemmerInfoTrimmedStemmer, 
			StemmerType.SpellingVariants => isoToWordBreakerStemmerInfoSpellingVariants, 
			_ => isoToWordBreakerStemmerInfo, 
		};
	}
}
