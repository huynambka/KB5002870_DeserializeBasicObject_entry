using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021DF RID: 8671
	internal class ThemingLocations
	{
		// Token: 0x06015487 RID: 87175 RVA: 0x00832C94 File Offset: 0x00830E94
		internal static ThemingLocation GetFSThemableStylesFolderForLanguage(SPLanguage language, int compatibilityLevel)
		{
			int num = 0;
			string layoutsFolder = SPUtility.GetLayoutsFolder(compatibilityLevel);
			ThemingLocations._fsUrl = "/" + layoutsFolder + "/styles";
			ThemingLocations._fsUrlLoc = "/" + layoutsFolder + "/{0}/styles";
			string text;
			string text2;
			if (language == null)
			{
				text = SPUtility.GetVersionedGenericSetupPath(Path.Combine("template\\layouts\\styles", "Themable"), compatibilityLevel);
				text2 = SPUrlUtility.CombineUrl(ThemingLocations._fsUrl, "Themable");
			}
			else
			{
				num = language.LCID;
				string text3 = num.ToString(CultureInfo.InvariantCulture);
				text = SPUtility.GetVersionedGenericSetupPath(Path.Combine(string.Format(CultureInfo.InvariantCulture, "template\\layouts\\{0}\\styles", new object[] { text3 }), "Themable"), compatibilityLevel);
				text2 = SPUrlUtility.CombineUrl(string.Format(CultureInfo.InvariantCulture, ThemingLocations._fsUrlLoc, new object[] { text3 }), "Themable");
			}
			return new ThemingLocation(text, text2, num);
		}

		// Token: 0x06015488 RID: 87176 RVA: 0x00832D7C File Offset: 0x00830F7C
		private static void AddWebLanguagesToCollection(SPWeb web, HashSet<int> langCollection)
		{
			langCollection.Add((int)web.Language);
			foreach (int num in web.AlternateUILcids)
			{
				langCollection.Add(num);
			}
		}

		// Token: 0x06015489 RID: 87177 RVA: 0x00832DD8 File Offset: 0x00830FD8
		internal static HashSet<int> GetFilteredLanguagesForWeb(SPWeb web, bool bAllLangsInSPSite)
		{
			HashSet<int> hashSet = new HashSet<int>();
			if (bAllLangsInSPSite)
			{
				using (SPSite site = web.Site)
				{
					SPWebCollection allWebs = site.AllWebs;
					foreach (object obj in allWebs)
					{
						SPWeb spweb = (SPWeb)obj;
						try
						{
							using (spweb)
							{
								ThemingLocations.AddWebLanguagesToCollection(spweb, hashSet);
							}
						}
						catch (SystemException)
						{
						}
					}
					return hashSet;
				}
			}
			ThemingLocations.AddWebLanguagesToCollection(web, hashSet);
			return hashSet;
		}

		// Token: 0x0601548A RID: 87178 RVA: 0x00833020 File Offset: 0x00831220
		internal static IEnumerable<ThemingLocation> GetFSThemableStylesFolders(SPWeb web, bool bAllLangsInSPSite, HashSet<int> languages, int compatibilityLevel)
		{
			HashSet<int> webEnabledLanguages = languages ?? ThemingLocations.GetFilteredLanguagesForWeb(web, bAllLangsInSPSite);
			yield return ThemingLocations.GetFSThemableStylesFolderForLanguage(null, compatibilityLevel);
			IEnumerator<SPLanguage> installedLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(compatibilityLevel).GetTypedEnumerator<SPLanguage>();
			while (installedLanguages.MoveNext())
			{
				if (webEnabledLanguages.Contains(installedLanguages.Current.LCID))
				{
					yield return ThemingLocations.GetFSThemableStylesFolderForLanguage(installedLanguages.Current, compatibilityLevel);
				}
			}
			yield break;
		}

		// Token: 0x0601548B RID: 87179 RVA: 0x00833052 File Offset: 0x00831252
		internal static string GetStyleLibraryUrl(SPSite site)
		{
			return SPUtility.UrlFromPrefixedUrlCore("~sitecollection/Style Library", null, site.ServerRelativeUrl);
		}

		// Token: 0x0601548C RID: 87180 RVA: 0x00833068 File Offset: 0x00831268
		private static ThemingLocation GetDBThemableStylesFolderForLanguage(SPSite site, SPLanguage language)
		{
			int num = 0;
			string text;
			if (language == null)
			{
				text = SPUrlUtility.CombineUrl(ThemingLocations.GetStyleLibraryUrl(site), "Themable");
			}
			else
			{
				num = language.LCID;
				string name = new CultureInfo(num).Name;
				text = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(ThemingLocations.GetStyleLibraryUrl(site), name), "Themable");
			}
			return new ThemingLocation(null, text, num);
		}

		// Token: 0x0601548D RID: 87181 RVA: 0x008330C4 File Offset: 0x008312C4
		internal static List<ThemingLocation> GetThemableStylesFolders(SPWeb web, bool includeFileSystem, bool bAllLangsInSPSite, HashSet<int> languages)
		{
			List<ThemingLocation> list = new List<ThemingLocation>(64);
			HashSet<int> hashSet = languages ?? ThemingLocations.GetFilteredLanguagesForWeb(web, bAllLangsInSPSite);
			list.Add(ThemingLocations.GetDBThemableStylesFolderForLanguage(web.Site, null));
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && httpContext.Items.Contains("__OverrideThemesLocation") && httpContext.Items.Contains("__NewThemesLocation"))
			{
				bool flag = httpContext.Items["__OverrideThemesLocation"] is bool && (bool)httpContext.Items["__OverrideThemesLocation"];
				if (flag)
				{
					string text = httpContext.Items["__NewThemesLocation"] as string;
					if (!string.IsNullOrEmpty(text))
					{
						string[] array = text.Split(new string[] { "," }, StringSplitOptions.None);
						foreach (string text2 in array)
						{
							list.Add(new ThemingLocation(null, text2, 0));
						}
					}
				}
			}
			IEnumerator<SPLanguage> typedEnumerator = SPLanguageSettings.GetGlobalInstalledLanguages(web.Site.CompatibilityLevel).GetTypedEnumerator<SPLanguage>();
			while (typedEnumerator.MoveNext())
			{
				if (hashSet.Contains(typedEnumerator.Current.LCID))
				{
					list.Add(ThemingLocations.GetDBThemableStylesFolderForLanguage(web.Site, typedEnumerator.Current));
				}
			}
			if (includeFileSystem)
			{
				list.AddRange(ThemingLocations.GetFSThemableStylesFolders(web, bAllLangsInSPSite, hashSet, web.Site.CompatibilityLevel));
			}
			return list;
		}

		// Token: 0x0400DD1B RID: 56603
		private const string _fsPath = "template\\layouts\\styles";

		// Token: 0x0400DD1C RID: 56604
		private const string _fsPathLoc = "template\\layouts\\{0}\\styles";

		// Token: 0x0400DD1D RID: 56605
		private const string _dbUrl = "~sitecollection/Style Library";

		// Token: 0x0400DD1E RID: 56606
		private const string _themable = "Themable";

		// Token: 0x0400DD1F RID: 56607
		internal const string KEY_OverrideThemesLocation = "__OverrideThemesLocation";

		// Token: 0x0400DD20 RID: 56608
		internal const string KEY_NewThemesLocation = "__NewThemesLocation";

		// Token: 0x0400DD21 RID: 56609
		private static string _fsUrl = "";

		// Token: 0x0400DD22 RID: 56610
		private static string _fsUrlLoc = "";
	}
}
