using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public static class WordBaseDocumentExtensions
{
	private const string DocmExtension = ".docm";

	private const string OdtExtension = ".odt";

	private const string DocxExtension = ".docx";

	public static bool IsDocmFile(this BaseDocument baseDoc)
	{
		return IsFileWithExtension(baseDoc, ".docm");
	}

	public static bool IsOdtFile(this BaseDocument baseDoc)
	{
		return IsFileWithExtension(baseDoc, ".odt");
	}

	public static bool IsDocxFile(this BaseDocument baseDoc)
	{
		return IsFileWithExtension(baseDoc, ".docx");
	}

	private static bool IsFileWithExtension(BaseDocument baseDoc, string extension)
	{
		return baseDoc.FileExtension.Equals(extension, StringComparison.OrdinalIgnoreCase);
	}

	public static string GetCultureName(this BaseDocument baseDoc)
	{
		string result = null;
		if (baseDoc != null && baseDoc.PinnedUser != null)
		{
			result = baseDoc.PinnedUser.RegionalSettings.DataCulture.Name;
		}
		return result;
	}
}
