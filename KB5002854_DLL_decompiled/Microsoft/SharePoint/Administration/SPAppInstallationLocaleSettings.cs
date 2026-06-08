using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPAppInstallationLocaleSettings
{
	internal int LocaleId { get; private set; }

	internal string CultureNameInvariant { get; private set; }

	internal SPAppInstallationLocaleSettings(int lcid)
	{
		LocaleId = lcid;
		CultureNameInvariant = new CultureInfo(lcid).Name;
	}

	private static List<uint> GetLanguagesInstalledOnServer(int compatibilityLevel)
	{
		List<uint> list = new List<uint>();
		foreach (SPLanguage globalInstalledLanguage in SPLanguageSettings.GetGlobalInstalledLanguages(compatibilityLevel))
		{
			list.Add((uint)globalInstalledLanguage.LCID);
		}
		return list;
	}

	internal bool IsInstalled(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		List<uint> languagesInstalledOnServer = GetLanguagesInstalledOnServer(web.Site.CompatibilityLevel);
		List<uint> list = new List<uint>();
		list.Add((uint)LocaleId);
		List<uint> list2 = list;
		uint bestMatchedLcid;
		return SPLanguageSettings.TryDetermineLanguage(languagesInstalledOnServer.ToArray(), list2.ToArray(), LanguageDecisionOptions.NoFuzzyMatching, out bestMatchedLcid);
	}

	internal bool IsSupportedByApp(ReadOnlyCollection<int> supportedLocales)
	{
		if (supportedLocales == null)
		{
			throw new ArgumentNullException("supportedLocales");
		}
		return supportedLocales.Contains(LocaleId);
	}

	internal bool TryFindFallbackLanguage(int compatibilityLevel, out uint lcid)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new ArgumentOutOfRangeException("compatibilityLevel");
		}
		lcid = 0u;
		List<uint> languagesInstalledOnServer = GetLanguagesInstalledOnServer(compatibilityLevel);
		List<uint> list = new List<uint>();
		list.Add((uint)LocaleId);
		List<uint> list2 = list;
		return SPLanguageSettings.TryDetermineLanguage(languagesInstalledOnServer.ToArray(), list2.ToArray(), LanguageDecisionOptions.NoFuzzyMatching, out lcid);
	}

	internal static int CalculateEffectiveAppInstallationLocaleLcid(SPWeb parentWeb, ReadOnlyCollection<int> supportedLocales)
	{
		if (supportedLocales == null)
		{
			throw new ArgumentNullException("supportedLocales");
		}
		if (parentWeb == null)
		{
			throw new ArgumentNullException("parentWeb");
		}
		int result = CultureInfo.InvariantCulture.LCID;
		if (SPLanguageSettings.TryDetermineLanguage(new uint[1] { parentWeb.Language }, new uint[1] { parentWeb.RegionalSettings.LocaleId }, LanguageDecisionOptions.NoFuzzyMatching, out var bestMatchedLcid) && supportedLocales.Contains((int)bestMatchedLcid))
		{
			ULS.SendTraceTag(2470620u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Using supported locale {0} for app installation, because it matches both Parent web language and locale.", bestMatchedLcid);
			result = (int)parentWeb.RegionalSettings.LocaleId;
		}
		else if (supportedLocales.Count >= 1)
		{
			bool flag = false;
			List<int> list = new List<int>();
			List<uint> list2 = new List<uint>();
			foreach (SPLanguage globalInstalledLanguage in SPLanguageSettings.GetGlobalInstalledLanguages(parentWeb.Site.CompatibilityLevel))
			{
				list2.Add((uint)globalInstalledLanguage.LCID);
			}
			foreach (int supportedLocale in supportedLocales)
			{
				if (SPLanguageSettings.TryDetermineLanguage(new uint[1] { parentWeb.Language }, new uint[1] { (uint)supportedLocale }, LanguageDecisionOptions.NoFuzzyMatching, out var bestMatchedLcid2))
				{
					ULS.SendTraceTag(2470621u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Using supported locale {0} for app installation, because it matches Parent web language.", supportedLocale);
					result = supportedLocale;
					flag = true;
					break;
				}
				if (SPLanguageSettings.TryDetermineLanguage(list2.ToArray(), new uint[1] { (uint)supportedLocale }, LanguageDecisionOptions.NoFuzzyMatching, out bestMatchedLcid2))
				{
					list.Add(supportedLocale);
				}
			}
			if (!flag)
			{
				if (list.Count <= 0)
				{
					ULS.SendTraceTag(2470623u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "None of the app supported locales are installed on the server.", parentWeb.Language);
					throw new SPException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoLanguagePackSupportsAppInstallation")));
				}
				ULS.SendTraceTag(2470622u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Using supported locale {0} for app installation, because its language pack is installed on server.", list[0]);
				result = list[0];
			}
		}
		else
		{
			ULS.SendTraceTag(2470624u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Using web language {0} for app installation, because app supports no locales.", parentWeb.Language);
			result = (int)parentWeb.Language;
		}
		return result;
	}
}
