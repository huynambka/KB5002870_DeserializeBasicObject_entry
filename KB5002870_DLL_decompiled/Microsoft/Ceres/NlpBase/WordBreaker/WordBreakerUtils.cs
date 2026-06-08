using System;
using System.IO;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Win32;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public static class WordBreakerUtils
{
	public enum TokenType
	{
		None,
		Segment,
		Phrase
	}

	private const string UnknownTypeCode = "XXX";

	public static readonly string DefaultTokenAnnotationName = "token";

	public static readonly string DefaultAltTokenAnnotationName = "alttoken";

	private static readonly string[] TypeCodeMap = new string[120]
	{
		"---", "--N", "--D", "--T", "--R", "--U", "--E", "---", "--C", "---",
		"-E-", "-EN", "-ED", "-ET", "-ER", "-EU", "-EE", "-E-", "-EC", "-E-",
		"-A-", "-AN", "-AD", "-AT", "-AR", "-AU", "-AE", "-A-", "-AC", "-A-",
		"-S-", "-SN", "-SD", "-ST", "-SR", "-SU", "-SE", "-S-", "-SC", "-S-",
		"S--", "S-N", "S-D", "S-T", "S-R", "S-U", "S-E", "S--", "S-C", "S--",
		"SE-", "SEN", "SED", "SET", "SER", "SEU", "SEE", "SE-", "SEC", "SE-",
		"SA-", "SAN", "SAD", "SAT", "SAR", "SAU", "SAE", "SA-", "SAC", "SA-",
		"SS-", "SSN", "SSD", "SST", "SSR", "SSU", "SSE", "SS-", "SSC", "SS-",
		"P--", "P-N", "P-D", "P-T", "P-R", "P-U", "P-E", "P--", "P-C", "P--",
		"PE-", "PEN", "PED", "PET", "PER", "PEU", "PEE", "PE-", "PEC", "PE-",
		"PA-", "PAN", "PAD", "PAT", "PAR", "PAU", "PAE", "PA-", "PAC", "PA-",
		"PS-", "PSN", "PSD", "PST", "PSR", "PSU", "PSE", "PS-", "PSC", "PS-"
	};

	internal static string GetWordBreakerDLLLoadingPath()
	{
		string result = string.Empty;
		object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0\\Search", "InstallationPath", string.Empty);
		string value2 = value as string;
		if (string.IsNullOrEmpty(value2))
		{
			value = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Search Foundation for Exchange", "InstallationPath", string.Empty) ?? string.Empty;
			string text = value as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				result = Path.Combine(text, "Native");
			}
			return result;
		}
		string text2 = value as string;
		if (!string.IsNullOrWhiteSpace(text2))
		{
			if (text2[text2.Length - 1] == '\\')
			{
				text2 = Directory.GetParent(text2).ToString();
			}
			result = Path.Combine(Directory.GetParent(text2).ToString(), "bin");
		}
		return result;
	}

	public static string TranslateTypeCode(int type)
	{
		int num = type & 0xFFFF;
		if (num > 9)
		{
			return "XXX";
		}
		int num2 = (type & 0xFF0000) >> 16;
		if (num2 > 3)
		{
			return "XXX";
		}
		num += num2 * 10;
		long num3 = (type & 0xFF000000u) >> 24;
		if (num3 > 2)
		{
			return "XXX";
		}
		num += (int)num3 * 40;
		return TypeCodeMap[num];
	}

	public static TokenType GetTokenType(int typeMask)
	{
		return ((typeMask & 0x3000000) >> 24) switch
		{
			1 => TokenType.Segment, 
			2 => TokenType.Phrase, 
			_ => TokenType.None, 
		};
	}

	public static bool IsNormalized(int typeMask)
	{
		return (typeMask & 0xFF0000) != 0;
	}

	public static void MarkFieldAsWordBroken(IUpdateableTextualField field, string tokenAnnotationName, string altTokenAnnotationName, bool annotateNGramsForTokenSegments)
	{
		field.SetProperty(TextualFieldPropertyCatalog.WordBreaker.TokenAnnotationName, tokenAnnotationName, true);
		field.SetProperty(TextualFieldPropertyCatalog.WordBreaker.AltTokenAnnotationName, altTokenAnnotationName, true);
		field.SetProperty(TextualFieldPropertyCatalog.WordBreaker.Processed, "True", true);
		field.SetProperty(TextualFieldPropertyCatalog.WordBreaker.AnnotateNGramsForTokenSegments, annotateNGramsForTokenSegments ? "True" : "False", true);
	}

	public static void MarkFieldAsWordBroken(IUpdateableTextualField field, string tokenAnnotationName, string altTokenAnnotationName, bool annotateNGramsForTokenSegments, bool prefixAllQueryTerms)
	{
		field.SetProperty(TextualFieldPropertyCatalog.WordBreaker.TokenAnnotationName, tokenAnnotationName, true);
		field.SetProperty(TextualFieldPropertyCatalog.WordBreaker.AltTokenAnnotationName, altTokenAnnotationName, true);
		field.SetProperty(TextualFieldPropertyCatalog.WordBreaker.Processed, "True", true);
		field.SetProperty(TextualFieldPropertyCatalog.WordBreaker.AnnotateNGramsForTokenSegments, annotateNGramsForTokenSegments ? "True" : "False", true);
		field.SetProperty(TextualFieldPropertyCatalog.WordBreaker.PrefixAllQueryTerms, prefixAllQueryTerms ? "True" : "False", true);
	}

	public static string GetTokenNormalization(IAnnotation token, string tokenAnnotation, string altTokenAnnotation)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (token.Name == tokenAnnotation || token.Name == altTokenAnnotation)
		{
			return ((IAnnotationAttributes)token).GetAttribute("normalization");
		}
		return null;
	}

	public static string GetTokenType(IAnnotation token, string tokenAnnotation, string altTokenAnnotation)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (token.Name == tokenAnnotation || token.Name == altTokenAnnotation)
		{
			string attribute = ((IAnnotationAttributes)token).GetAttribute("type");
			if (attribute != null && attribute.Length == 3)
			{
				return attribute;
			}
		}
		return null;
	}
}
