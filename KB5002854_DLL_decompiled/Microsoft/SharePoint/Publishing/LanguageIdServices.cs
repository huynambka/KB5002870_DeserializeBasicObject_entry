using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Languages;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class LanguageIdServices
{
	internal static class NativeMethods
	{
		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiProvideQualifiedComponent(string category, string qualifier, InstallMode mode, [Out] StringBuilder path, ref int pathLength);

		[DllImport("msi.dll")]
		internal static extern InstallUILevel MsiSetInternalUI(InstallUILevel newUILevel, IntPtr windowHandle);

		[DllImport("msi.dll", CharSet = CharSet.Unicode)]
		internal static extern uint MsiEnumComponentQualifiers(string component, uint index, [Out] StringBuilder qualifier, ref int qualifierLength, [Out] StringBuilder applicationData, ref int applicationDataLength);
	}

	private const int ErrorSuccess = 0;

	private const int ErrorMoreData = 234;

	private const int BufferLength = 1024;

	private static readonly List<ICollection<int>> dialectsOfLanguages = new List<ICollection<int>>
	{
		new List<int>
		{
			1033, 3081, 10249, 4105, 9225, 16393, 6153, 8201, 17417, 5129,
			13321, 7177, 11273, 2057, 12297, 15369, 14345, 18441
		},
		new List<int> { 1031, 3079, 5127, 4103, 2055 },
		new List<int>
		{
			1036, 2060, 3084, 5132, 6156, 4108, 11276, 9228, 12300, 15372,
			13324, 14348, 8204, 10252, 7180
		},
		new List<int>
		{
			3082, 11274, 16394, 13322, 9226, 5130, 7178, 12298, 17418, 4106,
			18442, 2058, 19466, 6154, 15370, 10250, 20490, 1034, 21514, 14346,
			8202
		},
		new List<int>
		{
			1025, 5121, 15361, 3073, 2049, 11265, 13313, 12289, 4097, 6145,
			8193, 16385, 10241, 7169, 14337, 9217
		},
		new List<int> { 1049, 2073 },
		new List<int> { 5124, 2052, 4100, 1028, 4122, 2067 },
		new List<int> { 9242, 6170, 11290, 2074 },
		new List<int> { 7194, 12314, 10266, 3098 },
		new List<int> { 1048, 2072 },
		new List<int> { 1047 },
		new List<int> { 1094, 2118 },
		new List<int> { 1053, 2077 },
		new List<int> { 1040, 2064 },
		new List<int> { 1050, 4122 },
		new List<int> { 1043, 2067 },
		new List<int> { 2068 },
		new List<int> { 1041 },
		new List<int> { 1042 },
		new List<int> { 2145 }
	};

	private static readonly List<int> spellersSupported14 = new List<int>
	{
		1025, 1031, 1033, 1034, 1036, 3082, 3084, 10249, 10250, 11273,
		11274, 12297, 12298, 13321, 13322, 14346, 15370, 16393, 16394, 17417,
		17418, 18442, 19466, 20490, 2055, 2057, 2058, 2060, 21514, 3079,
		3081, 4103, 4105, 4106, 4108, 5127, 5129, 5130, 5132, 6153,
		6154, 6156, 7177, 7178, 7180, 8201, 8202, 8204, 9225, 9226,
		10252, 11276, 12300, 13324, 14348, 15369, 15372, 14345, 9228, 1047,
		3098, 2074, 18441, 58378, 58380, 1028, 1040, 1041, 1042, 1043,
		1046, 1054, 2052, 1027, 1069, 1110, 1026, 1029, 1030, 1032,
		1035, 1037, 1038, 1044, 1045, 1048, 1049, 1050, 1051, 1053,
		1055, 1058, 1060, 1061, 1062, 1063, 1081, 1094, 1095, 1097,
		1098, 1099, 1102, 2068, 2070, 3076, 1039, 1052, 1056, 1057,
		1059, 1065, 1066, 1067, 1068, 1071, 1074, 1076, 1077, 1078,
		1079, 1082, 1086, 1087, 1088, 1089, 1090, 1091, 1092, 1093,
		1096, 1100, 1101, 1104, 1106, 1107, 1108, 1111, 1115, 1118,
		1121, 1123, 1124, 1128, 1130, 1132, 1134, 1136, 1153, 1159,
		1160, 2108, 2110, 2117, 2128, 3179, 5146, 8218
	};

	private Dictionary<int, Speller> spellers;

	private List<int> spellers14Lcids;

	private static string proofingCategory = string.Empty;

	private static string ProofingCategory
	{
		get
		{
			if (string.IsNullOrEmpty(proofingCategory))
			{
				proofingCategory = "{EF8E9806-D488-4BE1-8D06-01B401C9DE98}";
			}
			return proofingCategory;
		}
	}

	internal LanguageIdServices()
	{
		ULS.SendTraceTag(3515741u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Initializing language services for spellcheck");
		spellers = new Dictionary<int, Speller>();
		spellers14Lcids = new List<int>();
		checked
		{
			if (!InitializeDictionariesFromFileSystem())
			{
				uint num = 0u;
				NativeMethods.MsiSetInternalUI(InstallUILevel.INSTALLUILEVEL_NONE, IntPtr.Zero);
				uint num2;
				do
				{
					int qualifierLength = 1024;
					StringBuilder stringBuilder = new StringBuilder(qualifierLength);
					int applicationDataLength = 1024;
					StringBuilder applicationData = new StringBuilder(applicationDataLength);
					num2 = NativeMethods.MsiEnumComponentQualifiers(ProofingCategory, num, stringBuilder, ref qualifierLength, applicationData, ref applicationDataLength);
					if (num2 == 234)
					{
						qualifierLength++;
						applicationDataLength++;
						stringBuilder = new StringBuilder(qualifierLength);
						applicationData = new StringBuilder(applicationDataLength);
						num2 = NativeMethods.MsiEnumComponentQualifiers(ProofingCategory, num, stringBuilder, ref qualifierLength, applicationData, ref applicationDataLength);
					}
					if (num2 != 0)
					{
						continue;
					}
					num++;
					int pathLength = 1024;
					StringBuilder stringBuilder2 = new StringBuilder(pathLength);
					num2 = NativeMethods.MsiProvideQualifiedComponent(ProofingCategory, stringBuilder.ToString(), InstallMode.INSTALLMODE_EXISTING, stringBuilder2, ref pathLength);
					if (num2 == 234)
					{
						pathLength++;
						stringBuilder2 = new StringBuilder(pathLength);
						num2 = NativeMethods.MsiProvideQualifiedComponent(ProofingCategory, stringBuilder.ToString(), InstallMode.INSTALLMODE_EXISTING, stringBuilder2, ref pathLength);
					}
					if (num2 != 0)
					{
						continue;
					}
					int lcid = GetLcid(stringBuilder.ToString());
					string text = stringBuilder2.ToString();
					string dllPath = GetDllPath(text);
					if (lcid != -1 && !string.IsNullOrEmpty(dllPath) && !string.IsNullOrEmpty(text))
					{
						try
						{
							spellers.Add(lcid, new Speller(dllPath, text, isV3: true));
						}
						catch (ArgumentException)
						{
						}
					}
				}
				while (num2 == 0);
			}
			ULS.SendTraceTag(3515742u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Adding spellcheck dialects.");
			AddDialects(spellers);
			ULS.SendTraceTag(3515743u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Adding O14 spellers.");
			foreach (int key in spellers.Keys)
			{
				if (spellersSupported14.Contains(key))
				{
					spellers14Lcids.Add(key);
				}
			}
		}
	}

	private bool InitializeDictionariesFromFileSystem()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft Office\\OFFICE16\\PROOF");
			if (!Directory.Exists(text))
			{
				ULS.SendTraceTag(3515744u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Could not find spellcheck dictionaries under {0}", text);
				throw new DirectoryNotFoundException(text);
			}
			ULS.SendTraceTag(3515745u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Scanning {0} for spellcheck dictionaries.", text);
			string[] files = Directory.GetFiles(text, "*.lex");
			foreach (string text2 in files)
			{
				string lexFileName = Path.GetFileName(text2);
				ULS.SendTraceTag(3515746u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Adding spellcheck dictionary: {0}.", lexFileName);
				OfficeLanguage officeLanguage = OfficeLanguages.Current.Where((OfficeLanguage l) => l.SpellingDictionaryFileName.Equals(lexFileName, StringComparison.OrdinalIgnoreCase)).First();
				int lcid = officeLanguage.Lcid;
				ULS.SendTraceTag(3515747u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Spellcheck dictionary lcid established: {0}.", lcid);
				string dllPath = GetDllPath(text2);
				if (lcid != -1 && !string.IsNullOrEmpty(dllPath) && !string.IsNullOrEmpty(text2))
				{
					try
					{
						spellers.Add(lcid, new Speller(dllPath, text2, isV3: true));
					}
					catch (ArgumentException)
					{
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3515776u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Could not initialize spellcheck dictionaries from filesystem: {0}.", ex2.ToString());
			return false;
		}
		return true;
	}

	private static void AddDialects(Dictionary<int, Speller> spellers)
	{
		foreach (ICollection<int> dialectsOfLanguage in dialectsOfLanguages)
		{
			Speller speller = (from d in dialectsOfLanguage
				where spellers.ContainsKey(d)
				select spellers[d]).FirstOrDefault();
			if (speller == null)
			{
				continue;
			}
			foreach (int item in dialectsOfLanguage)
			{
				if (!spellers.ContainsKey(item))
				{
					spellers.Add(item, new Speller(speller.dllName, speller.lexName, speller.isV3));
				}
			}
		}
	}

	internal SpellerType GetSpellerType(int langid)
	{
		Speller speller = null;
		try
		{
			speller = spellers[langid];
		}
		catch (KeyNotFoundException)
		{
			return SpellerType.NotInstalled;
		}
		if (speller == null)
		{
			return SpellerType.NotInstalled;
		}
		if (speller.isV3)
		{
			return SpellerType.V3;
		}
		return SpellerType.Nlg;
	}

	internal ICollection<int> GetInstalledSpellers()
	{
		return spellers.Keys;
	}

	internal ICollection<int> GetInstalledSpellers14()
	{
		return spellers14Lcids;
	}

	internal string GetPathToSpellerDll(int lcid)
	{
		return spellers[lcid].dllName;
	}

	internal string GetPathToSpellerLex(int lcid)
	{
		return spellers[lcid].lexName;
	}

	private static int GetLcid(string qualifier)
	{
		int result = -1;
		Regex regex = new Regex("^\\d+");
		Match match = regex.Match(qualifier);
		if (match.Success)
		{
			result = int.Parse(match.ToString(), NumberFormatInfo.InvariantInfo);
		}
		return result;
	}

	private static string GetDllPath(string pathToLex)
	{
		string text = null;
		Regex regex = new Regex("\\.lex$", RegexOptions.IgnoreCase);
		if (regex.Match(pathToLex).Success)
		{
			text = regex.Replace(pathToLex, ".dll");
			if (!File.Exists(text))
			{
				ULS.SendTraceTag(3515777u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Using shared spellcheck dll for {0}.", pathToLex);
				text = SPUtility.GetCurrentGenericSetupPath("bin\\msspell7.dll");
			}
			else
			{
				ULS.SendTraceTag(3515778u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Using custom spellcheck dll, {1}, for {0}.", pathToLex, text);
			}
		}
		return text;
	}
}
