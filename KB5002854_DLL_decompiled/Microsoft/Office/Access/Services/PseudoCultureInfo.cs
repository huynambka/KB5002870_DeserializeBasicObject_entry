using System.Globalization;

namespace Microsoft.Office.Access.Services;

internal sealed class PseudoCultureInfo : CultureInfo
{
	private const string PseudoTagExtension = ".pseudo";

	private string m_pseudoCultureTag;

	public override string Name => m_pseudoCultureTag;

	internal string ResourceFolder => m_pseudoCultureTag.Replace('_', '.');

	private PseudoCultureInfo(string pseudoCultureTag)
		: base(GetRealCultureTag(pseudoCultureTag))
	{
		m_pseudoCultureTag = pseudoCultureTag;
	}

	internal static string GetCultureTagFromResourceFolder(string resourceFolderName)
	{
		if (!resourceFolderName.Contains("."))
		{
			return resourceFolderName;
		}
		return resourceFolderName.Replace('.', '_');
	}

	internal new static CultureInfo GetCultureInfo(string cultureTag)
	{
		if (cultureTag.Contains("_"))
		{
			return new PseudoCultureInfo(cultureTag);
		}
		return CultureInfo.GetCultureInfo(cultureTag);
	}

	internal static string GetPathFragmentByLcid(CultureInfo uiCulture)
	{
		string text = "/" + uiCulture.LCID.ToString(CultureInfo.InvariantCulture);
		if (uiCulture is PseudoCultureInfo)
		{
			text += ".pseudo";
		}
		return text;
	}

	private static string GetRealCultureTag(string pseudoCultureTag)
	{
		return pseudoCultureTag.Split('_')[0];
	}
}
