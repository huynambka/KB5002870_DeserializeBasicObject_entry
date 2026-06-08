using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000679 RID: 1657
	internal class SPAppInstallationLocaleSettings
	{
		// Token: 0x06004182 RID: 16770 RVA: 0x0020B78E File Offset: 0x0020998E
		internal SPAppInstallationLocaleSettings(int lcid)
		{
			this.LocaleId = lcid;
			this.CultureNameInvariant = new CultureInfo(lcid).Name;
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06004183 RID: 16771 RVA: 0x0020B7AE File Offset: 0x002099AE
		// (set) Token: 0x06004184 RID: 16772 RVA: 0x0020B7B6 File Offset: 0x002099B6
		internal int LocaleId { get; private set; }

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06004185 RID: 16773 RVA: 0x0020B7BF File Offset: 0x002099BF
		// (set) Token: 0x06004186 RID: 16774 RVA: 0x0020B7C7 File Offset: 0x002099C7
		internal string CultureNameInvariant { get; private set; }

		// Token: 0x06004187 RID: 16775 RVA: 0x0020B7D0 File Offset: 0x002099D0
		private static List<uint> GetLanguagesInstalledOnServer(int compatibilityLevel)
		{
			List<uint> list = new List<uint>();
			foreach (object obj in SPLanguageSettings.GetGlobalInstalledLanguages(compatibilityLevel))
			{
				SPLanguage splanguage = (SPLanguage)obj;
				list.Add((uint)splanguage.LCID);
			}
			return list;
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x0020B838 File Offset: 0x00209A38
		internal bool IsInstalled(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			List<uint> languagesInstalledOnServer = SPAppInstallationLocaleSettings.GetLanguagesInstalledOnServer(web.Site.CompatibilityLevel);
			List<uint> list = new List<uint> { (uint)this.LocaleId };
			uint num;
			return SPLanguageSettings.TryDetermineLanguage(languagesInstalledOnServer.ToArray(), list.ToArray(), LanguageDecisionOptions.NoFuzzyMatching, out num);
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x0020B88C File Offset: 0x00209A8C
		internal bool IsSupportedByApp(ReadOnlyCollection<int> supportedLocales)
		{
			if (supportedLocales == null)
			{
				throw new ArgumentNullException("supportedLocales");
			}
			return supportedLocales.Contains(this.LocaleId);
		}

		// Token: 0x0600418A RID: 16778 RVA: 0x0020B8A8 File Offset: 0x00209AA8
		internal bool TryFindFallbackLanguage(int compatibilityLevel, out uint lcid)
		{
			if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new ArgumentOutOfRangeException("compatibilityLevel");
			}
			lcid = 0U;
			List<uint> languagesInstalledOnServer = SPAppInstallationLocaleSettings.GetLanguagesInstalledOnServer(compatibilityLevel);
			List<uint> list = new List<uint> { (uint)this.LocaleId };
			return SPLanguageSettings.TryDetermineLanguage(languagesInstalledOnServer.ToArray(), list.ToArray(), LanguageDecisionOptions.NoFuzzyMatching, out lcid);
		}

		// Token: 0x0600418B RID: 16779 RVA: 0x0020B8FC File Offset: 0x00209AFC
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
			int num = CultureInfo.InvariantCulture.LCID;
			uint num2;
			if (SPLanguageSettings.TryDetermineLanguage(new uint[] { parentWeb.Language }, new uint[] { parentWeb.RegionalSettings.LocaleId }, LanguageDecisionOptions.NoFuzzyMatching, out num2) && supportedLocales.Contains((int)num2))
			{
				ULS.SendTraceTag(2470620U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Using supported locale {0} for app installation, because it matches both Parent web language and locale.", new object[] { num2 });
				num = (int)parentWeb.RegionalSettings.LocaleId;
			}
			else if (supportedLocales.Count >= 1)
			{
				bool flag = false;
				List<int> list = new List<int>();
				List<uint> list2 = new List<uint>();
				foreach (object obj in SPLanguageSettings.GetGlobalInstalledLanguages(parentWeb.Site.CompatibilityLevel))
				{
					SPLanguage splanguage = (SPLanguage)obj;
					list2.Add((uint)splanguage.LCID);
				}
				foreach (int num3 in supportedLocales)
				{
					uint num4;
					if (SPLanguageSettings.TryDetermineLanguage(new uint[] { parentWeb.Language }, new uint[] { (uint)num3 }, LanguageDecisionOptions.NoFuzzyMatching, out num4))
					{
						ULS.SendTraceTag(2470621U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Using supported locale {0} for app installation, because it matches Parent web language.", new object[] { num3 });
						num = num3;
						flag = true;
						break;
					}
					if (SPLanguageSettings.TryDetermineLanguage(list2.ToArray(), new uint[] { (uint)num3 }, LanguageDecisionOptions.NoFuzzyMatching, out num4))
					{
						list.Add(num3);
					}
				}
				if (!flag)
				{
					if (list.Count <= 0)
					{
						ULS.SendTraceTag(2470623U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "None of the app supported locales are installed on the server.", new object[] { parentWeb.Language });
						throw new SPException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoLanguagePackSupportsAppInstallation", new object[0]), new object[0]));
					}
					ULS.SendTraceTag(2470622U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Using supported locale {0} for app installation, because its language pack is installed on server.", new object[] { list[0] });
					num = list[0];
				}
			}
			else
			{
				ULS.SendTraceTag(2470624U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Using web language {0} for app installation, because app supports no locales.", new object[] { parentWeb.Language });
				num = (int)parentWeb.Language;
			}
			return num;
		}
	}
}
