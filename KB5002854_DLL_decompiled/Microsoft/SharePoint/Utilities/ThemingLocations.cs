using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;

namespace Microsoft.SharePoint.Utilities;

internal class ThemingLocations
{
	private const string _fsPath = "template\\layouts\\styles";

	private const string _fsPathLoc = "template\\layouts\\{0}\\styles";

	private const string _dbUrl = "~sitecollection/Style Library";

	private const string _themable = "Themable";

	internal const string KEY_OverrideThemesLocation = "__OverrideThemesLocation";

	internal const string KEY_NewThemesLocation = "__NewThemesLocation";

	private static string _fsUrl = "";

	private static string _fsUrlLoc = "";

	internal static ThemingLocation GetFSThemableStylesFolderForLanguage(SPLanguage language, int compatibilityLevel)
	{
		string text = null;
		string text2 = null;
		int lcid = 0;
		string layoutsFolder = SPUtility.GetLayoutsFolder(compatibilityLevel);
		_fsUrl = "/" + layoutsFolder + "/styles";
		_fsUrlLoc = "/" + layoutsFolder + "/{0}/styles";
		if (language == null)
		{
			text = SPUtility.GetVersionedGenericSetupPath(Path.Combine("template\\layouts\\styles", "Themable"), compatibilityLevel);
			text2 = SPUrlUtility.CombineUrl(_fsUrl, "Themable");
		}
		else
		{
			lcid = language.LCID;
			string text3 = lcid.ToString(CultureInfo.InvariantCulture);
			text = SPUtility.GetVersionedGenericSetupPath(Path.Combine(string.Format(CultureInfo.InvariantCulture, "template\\layouts\\{0}\\styles", new object[1] { text3 }), "Themable"), compatibilityLevel);
			text2 = SPUrlUtility.CombineUrl(string.Format(CultureInfo.InvariantCulture, _fsUrlLoc, new object[1] { text3 }), "Themable");
		}
		return new ThemingLocation(text, text2, lcid);
	}

	private static void AddWebLanguagesToCollection(SPWeb web, HashSet<int> langCollection)
	{
		langCollection.Add((int)web.Language);
		foreach (int alternateUILcid in web.AlternateUILcids)
		{
			langCollection.Add(alternateUILcid);
		}
	}

	internal static HashSet<int> GetFilteredLanguagesForWeb(SPWeb web, bool bAllLangsInSPSite)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (bAllLangsInSPSite)
		{
			using SPSite sPSite = web.Site;
			SPWebCollection allWebs = sPSite.AllWebs;
			foreach (SPWeb item in allWebs)
			{
				try
				{
					using (item)
					{
						AddWebLanguagesToCollection(item, hashSet);
					}
				}
				catch (SystemException)
				{
				}
			}
		}
		else
		{
			AddWebLanguagesToCollection(web, hashSet);
		}
		return hashSet;
	}

	internal static IEnumerable<ThemingLocation> GetFSThemableStylesFolders(SPWeb web, bool bAllLangsInSPSite, HashSet<int> languages, int compatibilityLevel)
	{
		HashSet<int> webEnabledLanguages = languages ?? GetFilteredLanguagesForWeb(web, bAllLangsInSPSite);
		yield return GetFSThemableStylesFolderForLanguage(null, compatibilityLevel);
		IEnumerator<SPLanguage> installedLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(compatibilityLevel).GetTypedEnumerator<SPLanguage>();
		while (installedLanguages.MoveNext())
		{
			if (webEnabledLanguages.Contains(installedLanguages.Current.LCID))
			{
				yield return GetFSThemableStylesFolderForLanguage(installedLanguages.Current, compatibilityLevel);
			}
		}
	}

	internal static string GetStyleLibraryUrl(SPSite site)
	{
		return SPUtility.UrlFromPrefixedUrlCore("~sitecollection/Style Library", null, site.ServerRelativeUrl);
	}

	private static ThemingLocation GetDBThemableStylesFolderForLanguage(SPSite site, SPLanguage language)
	{
		string text = null;
		int num = 0;
		if (language == null)
		{
			text = SPUrlUtility.CombineUrl(GetStyleLibraryUrl(site), "Themable");
		}
		else
		{
			num = language.LCID;
			string name = new CultureInfo(num).Name;
			text = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(GetStyleLibraryUrl(site), name), "Themable");
		}
		return new ThemingLocation(null, text, num);
	}

	internal static List<ThemingLocation> GetThemableStylesFolders(SPWeb web, bool includeFileSystem, bool bAllLangsInSPSite, HashSet<int> languages)
	{
		List<ThemingLocation> list = new List<ThemingLocation>(64);
		HashSet<int> hashSet = languages ?? GetFilteredLanguagesForWeb(web, bAllLangsInSPSite);
		list.Add(GetDBThemableStylesFolderForLanguage(web.Site, null));
		HttpContext current = HttpContext.Current;
		if (current != null && current.Items.Contains("__OverrideThemesLocation") && current.Items.Contains("__NewThemesLocation") && current.Items["__OverrideThemesLocation"] is bool && (bool)current.Items["__OverrideThemesLocation"])
		{
			string text = current.Items["__NewThemesLocation"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(new string[1] { "," }, StringSplitOptions.None);
				string[] array2 = array;
				foreach (string url in array2)
				{
					list.Add(new ThemingLocation(null, url, 0));
				}
			}
		}
		IEnumerator<SPLanguage> typedEnumerator = SPLanguageSettings.GetGlobalInstalledLanguages(web.Site.CompatibilityLevel).GetTypedEnumerator<SPLanguage>();
		while (typedEnumerator.MoveNext())
		{
			if (hashSet.Contains(typedEnumerator.Current.LCID))
			{
				list.Add(GetDBThemableStylesFolderForLanguage(web.Site, typedEnumerator.Current));
			}
		}
		if (includeFileSystem)
		{
			list.AddRange(GetFSThemableStylesFolders(web, bAllLangsInSPSite, hashSet, web.Site.CompatibilityLevel));
		}
		return list;
	}
}
