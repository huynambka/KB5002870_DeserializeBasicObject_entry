using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common;

public static class BiDiUtils
{
	public enum Category
	{
		LTR,
		RTL,
		Neutral
	}

	private const string UNICODE_DATA_FILENAME = "UnicodeData.txt";

	private static HashSet<int> LTRCharacters;

	private static HashSet<int> RTLCharacters;

	private static HashSet<int> NeutralCharacters;

	static BiDiUtils()
	{
		string embeddedResourceContent = GetEmbeddedResourceContent("UnicodeData.txt");
		LTRCharacters = new HashSet<int>();
		RTLCharacters = new HashSet<int>();
		NeutralCharacters = new HashSet<int>();
		string[] array = embeddedResourceContent.Split('\n');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split(';');
				string text2 = array2[4];
				int item = int.Parse(array2[0], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
				switch (text2)
				{
				case "L":
					LTRCharacters.Add(item);
					break;
				case "R":
					RTLCharacters.Add(item);
					break;
				case "AL":
					RTLCharacters.Add(item);
					break;
				case "ON":
					NeutralCharacters.Add(item);
					break;
				}
			}
		}
	}

	public static bool IsLTRCode(int code)
	{
		return LTRCharacters.Contains(code);
	}

	public static bool IsRTLCode(int code)
	{
		return RTLCharacters.Contains(code);
	}

	public static bool IsNeutralCode(int code)
	{
		return NeutralCharacters.Contains(code);
	}

	public static Category GetStringBiDiCategory(string s)
	{
		for (int i = 0; i < s.Length; i += ((!char.IsSurrogatePair(s, i)) ? 1 : 2))
		{
			int code = char.ConvertToUtf32(s, i);
			if (IsLTRCode(code))
			{
				return Category.LTR;
			}
			if (IsRTLCode(code))
			{
				return Category.RTL;
			}
		}
		return Category.Neutral;
	}

	public static bool DoesCategoryMatchRTL(Category category, RightToLeft rtl)
	{
		if (category != Category.RTL || rtl != RightToLeft.Yes)
		{
			if (category != Category.RTL)
			{
				return rtl != RightToLeft.Yes;
			}
			return false;
		}
		return true;
	}

	public static RightToLeft CategoryToRTL(Category category)
	{
		return category switch
		{
			Category.RTL => RightToLeft.Yes, 
			Category.LTR => RightToLeft.No, 
			_ => RightToLeft.Inherit, 
		};
	}

	private static string GetEmbeddedResourceContent(string resourceFileName)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = string.Format(CultureInfo.InvariantCulture, "{0}.Utils.{1}", executingAssembly.GetName().Name, resourceFileName);
		using StreamReader streamReader = new StreamReader(executingAssembly.GetManifestResourceStream(name));
		return streamReader.ReadToEnd();
	}
}
